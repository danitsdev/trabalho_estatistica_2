using MathNet.Numerics.Distributions;

namespace TrabalhoEstatistica;

public static class IntervalosConfianca {
    public static ResultadoIC Media(
        double mediaAmostral,
        int n,
        double nivelConfianca,
        double? desvioPopulacional = null,
        double? desvioAmostral = null,
        int? tamanhoPopulacaoN = null
    ) {
        if (n <= 1) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 1");
        }

        ValidarNivel(nivelConfianca);

        if (desvioPopulacional.HasValue == desvioAmostral.HasValue) {
            throw new ArgumentException("Informe apenas o desvioPopulacional ou apenas o desvioAmostral");
        }

        double desvioUsado = desvioPopulacional ?? desvioAmostral!.Value;
        if (desvioUsado <= 0) {
            throw new ArgumentException("O desvio padrão deve ser maior que 0");
        }

        double alpha = 1.0 - nivelConfianca;
        double probabilidade = 1.0 - (alpha / 2.0);

        double valorCritico;
        string distribuicao;

        if (desvioPopulacional.HasValue || n > 30) {
            distribuicao = "Normal (Z)";
            valorCritico = Normal.InvCDF(0, 1, probabilidade);
        } else {
            distribuicao = $"t de Student (gl = {n - 1})";
            valorCritico = StudentT.InvCDF(0, 1, n - 1, probabilidade);
        }

        double erroPadrao = desvioUsado / Math.Sqrt(n);
        if (DeveAplicarFpc(n, tamanhoPopulacaoN)) {
            erroPadrao *= CalcularFpc(n, tamanhoPopulacaoN!.Value);
            distribuicao += " com FPC (N < 20n)";
        }

        double margemErro = valorCritico * erroPadrao;

        return new ResultadoIC(
            DistribuicaoUsada: distribuicao,
            EstimativaPontual: mediaAmostral,
            MargemErro: margemErro,
            LimiteInferior: mediaAmostral - margemErro,
            LimiteSuperior: mediaAmostral + margemErro
        );
    }

    public static ResultadoIC Proporcao(
        int sucessos,
        int n,
        double nivelConfianca,
        int? tamanhoPopulacaoN = null
    ) {
        if (n <= 0) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 0");
        }

        if (sucessos < 0 || sucessos > n) {
            throw new ArgumentException("O número de sucessos deve estar entre 0 e n");
        }

        ValidarNivel(nivelConfianca);

        double pChapeu = (double)sucessos / n;
        double alpha = 1.0 - nivelConfianca;
        double z = Normal.InvCDF(0, 1, 1.0 - (alpha / 2.0));

        string distribuicao = "Normal (Z)";
        double erroPadrao = Math.Sqrt(pChapeu * (1.0 - pChapeu) / n);

        if (DeveAplicarFpc(n, tamanhoPopulacaoN)) {
            erroPadrao *= CalcularFpc(n, tamanhoPopulacaoN!.Value);
            distribuicao += " com FPC (N < 20n)";
        }

        double margemErro = z * erroPadrao;

        return new ResultadoIC(
            DistribuicaoUsada: distribuicao,
            EstimativaPontual: pChapeu,
            MargemErro: margemErro,
            LimiteInferior: pChapeu - margemErro,
            LimiteSuperior: pChapeu + margemErro
        );
    }

    public static ResultadoIC Variancia(
        double varianciaAmostral,
        int n,
        double nivelConfianca
    ) {
        if (n <= 1) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 1");
        }

        if (varianciaAmostral <= 0) {
            throw new ArgumentException("A variância amostral deve ser maior que 0");
        }

        ValidarNivel(nivelConfianca);

        int gl = n - 1;
        double alpha = 1.0 - nivelConfianca;
        double chi2Superior = ChiSquared.InvCDF(gl, 1.0 - (alpha / 2.0));
        double chi2Inferior = ChiSquared.InvCDF(gl, alpha / 2.0);

        double limiteInferior = (gl * varianciaAmostral) / chi2Superior;
        double limiteSuperior = (gl * varianciaAmostral) / chi2Inferior;

        return new ResultadoIC(
            DistribuicaoUsada: $"Qui-quadrado (gl = {gl})",
            EstimativaPontual: varianciaAmostral,
            MargemErro: (limiteSuperior - limiteInferior) / 2.0,
            LimiteInferior: limiteInferior,
            LimiteSuperior: limiteSuperior
        );
    }

    private static bool DeveAplicarFpc(int n, int? tamanhoPopulacaoN) {
        if (!tamanhoPopulacaoN.HasValue) {
            return false;
        }

        if (tamanhoPopulacaoN.Value < n || tamanhoPopulacaoN.Value <= 1) {
            throw new ArgumentException("O tamanho da população (N) deve ser maior que 1 e maior ou igual a n");
        }

        return tamanhoPopulacaoN.Value < 20 * n;
    }

    private static double CalcularFpc(int n, int tamanhoPopulacaoN) =>
        Math.Sqrt((double)(tamanhoPopulacaoN - n) / (tamanhoPopulacaoN - 1));

    private static void ValidarNivel(double nivel) {
        if (nivel <= 0 || nivel >= 1) {
            throw new ArgumentException("O nível de confiança deve estar entre 0 e 1");
        }
    }
}
