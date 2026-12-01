using MathNet.Numerics.Distributions;

namespace TrabalhoEstatistica;

public static class ErrosEAmostragem {
    public static ResultadoErroTipoII CalcularErroTipoII(
        double mediaH0,
        double mediaRealH1,
        double desvioPopulacional,
        int n,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (n <= 0) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 0");
        }

        if (desvioPopulacional <= 0) {
            throw new ArgumentException("O desvio padrão populacional deve ser maior que 0");
        }

        if (nivelSignificancia <= 0 || nivelSignificancia >= 1) {
            throw new ArgumentException("O nível de significância (α) deve estar entre 0 e 1");
        }

        double erroPadrao = desvioPopulacional / Math.Sqrt(n);

        double? limInf = null;
        double? limSup = null;
        string regiao;
        double beta;

        if (tipoTeste == TipoTeste.UnilateralDireita) {
            double z = Normal.InvCDF(0, 1, 1.0 - nivelSignificancia);
            limSup = mediaH0 + (z * erroPadrao);
            regiao = $"(-∞, {limSup:F4}]";
            beta = Normal.CDF(mediaRealH1, erroPadrao, limSup.Value);
        } else if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            double z = Normal.InvCDF(0, 1, 1.0 - nivelSignificancia);
            limInf = mediaH0 - (z * erroPadrao);
            regiao = $"[{limInf:F4}, +∞)";
            beta = 1.0 - Normal.CDF(mediaRealH1, erroPadrao, limInf.Value);
        } else {
            double z = Normal.InvCDF(0, 1, 1.0 - (nivelSignificancia / 2.0));
            limInf = mediaH0 - (z * erroPadrao);
            limSup = mediaH0 + (z * erroPadrao);
            regiao = $"[{limInf:F4}, {limSup:F4}]";
            beta = Normal.CDF(mediaRealH1, erroPadrao, limSup.Value)
                 - Normal.CDF(mediaRealH1, erroPadrao, limInf.Value);
        }

        return new ResultadoErroTipoII(
            RegiaoAceitacao: regiao,
            LimiteInferiorAceitacao: limInf,
            LimiteSuperiorAceitacao: limSup,
            ErroTipoII: beta,
            PoderTeste: 1.0 - beta
        );
    }

    public static ResultadoTamanhoAmostra CalcularTamanhoAmostra(
        double mediaH0,
        double mediaRealH1,
        double desvioPopulacional,
        double alpha,
        double beta,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (desvioPopulacional <= 0) {
            throw new ArgumentException("O desvio padrão populacional deve ser maior que 0");
        }

        if (alpha <= 0 || alpha >= 1) {
            throw new ArgumentException("O erro tipo I (α) deve estar entre 0 e 1");
        }

        if (beta <= 0 || beta >= 1) {
            throw new ArgumentException("O erro tipo II (β) deve estar entre 0 e 1");
        }

        double diferenca = Math.Abs(mediaRealH1 - mediaH0);
        if (diferenca == 0) {
            throw new ArgumentException("A média sob H1 deve ser diferente da média sob H0");
        }

        double zAlfa = tipoTeste == TipoTeste.Bilateral
            ? Normal.InvCDF(0, 1, 1.0 - (alpha / 2.0))
            : Normal.InvCDF(0, 1, 1.0 - alpha);

        double zBeta = Normal.InvCDF(0, 1, 1.0 - beta);
        double valorExato = Math.Pow((zAlfa + zBeta) * desvioPopulacional / diferenca, 2);

        return new ResultadoTamanhoAmostra(
            TamanhoMinimoAmostra: (int)Math.Ceiling(valorExato),
            ValorExato: valorExato,
            ZAlfa: zAlfa,
            ZBeta: zBeta
        );
    }
}
