using MathNet.Numerics.Distributions;

namespace TrabalhoEstatistica;

public static class TestesHipotese {
    public static ResultadoTesteHipotese UmaMedia(
        double mediaAmostral,
        double mediaH0,
        int n,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral,
        double? desvioPopulacional = null,
        double? desvioAmostral = null
    ) {
        if (n <= 1) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 1");
        }

        ValidarSignificancia(nivelSignificancia);

        if (desvioPopulacional.HasValue == desvioAmostral.HasValue) {
            throw new ArgumentException("Informe apenas o desvioPopulacional ou apenas o desvioAmostral");
        }

        double desvioUsado = desvioPopulacional ?? desvioAmostral!.Value;
        if (desvioUsado <= 0) {
            throw new ArgumentException("O desvio padrão deve ser maior que 0");
        }

        double estatistica = (mediaAmostral - mediaH0) / (desvioUsado / Math.Sqrt(n));
        var (h0, h1) = MontarHipoteses("μ", mediaH0.ToString("G"), tipoTeste);

        if (desvioPopulacional.HasValue || n > 30) {
            return FinalizarTesteNormal("Normal (Z)", h0, h1, estatistica, nivelSignificancia, tipoTeste);
        }

        int gl = n - 1;
        return FinalizarTesteT($"t de Student (gl = {gl})", h0, h1, estatistica, gl, nivelSignificancia, tipoTeste);
    }

    public static ResultadoTesteHipotese DuasMedias(
        double media1,
        int n1,
        double media2,
        int n2,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral,
        double diferencaH0 = 0.0,
        double? desvioPopulacional1 = null,
        double? desvioPopulacional2 = null,
        double? desvioAmostral1 = null,
        double? desvioAmostral2 = null,
        bool? varianciasIguais = null
    ) {
        if (n1 <= 1 || n2 <= 1) {
            throw new ArgumentException("Os tamanhos das amostras (n1 e n2) devem ser maiores que 1");
        }

        ValidarSignificancia(nivelSignificancia);

        bool temPopulacionais = desvioPopulacional1.HasValue && desvioPopulacional2.HasValue;
        bool temAmostrais = desvioAmostral1.HasValue && desvioAmostral2.HasValue;

        if (temPopulacionais == temAmostrais) {
            throw new ArgumentException("Informe ambos os desvios populacionais ou ambos os desvios amostrais");
        }

        var (h0, h1) = MontarHipoteses("μ1 - μ2", diferencaH0.ToString("G"), tipoTeste);

        if (temPopulacionais) {
            double s1 = desvioPopulacional1!.Value;
            double s2 = desvioPopulacional2!.Value;
            ValidarDesviosPositivos(s1, s2);

            double erroPadrao = Math.Sqrt((s1 * s1 / n1) + (s2 * s2 / n2));
            double z = ((media1 - media2) - diferencaH0) / erroPadrao;
            return FinalizarTesteNormal("Normal (Z)", h0, h1, z, nivelSignificancia, tipoTeste);
        }

        double sa1 = desvioAmostral1!.Value;
        double sa2 = desvioAmostral2!.Value;
        ValidarDesviosPositivos(sa1, sa2);

        if (n1 > 30 && n2 > 30) {
            double erroPadrao = Math.Sqrt((sa1 * sa1 / n1) + (sa2 * sa2 / n2));
            double z = ((media1 - media2) - diferencaH0) / erroPadrao;
            return FinalizarTesteNormal("Normal (Z)", h0, h1, z, nivelSignificancia, tipoTeste);
        }

        double var1 = sa1 * sa1;
        double var2 = sa2 * sa2;
        bool usarVarianciasIguais = varianciasIguais
            ?? !HomogeneidadeVariancias(var1, n1, var2, n2, nivelSignificancia, TipoTeste.Bilateral).RejeitaH0;

        if (usarVarianciasIguais) {
            int gl = n1 + n2 - 2;
            double sp2 = (((n1 - 1) * var1) + ((n2 - 1) * var2)) / gl;
            double erroPadrao = Math.Sqrt(sp2 * ((1.0 / n1) + (1.0 / n2)));
            double t = ((media1 - media2) - diferencaH0) / erroPadrao;
            return FinalizarTesteT($"t de Student - variâncias homogêneas (gl = {gl})", h0, h1, t, gl, nivelSignificancia, tipoTeste);
        } else {
            double v1 = var1 / n1;
            double v2 = var2 / n2;
            double gl = Math.Pow(v1 + v2, 2) / ((v1 * v1 / (n1 - 1)) + (v2 * v2 / (n2 - 1)));
            double t = ((media1 - media2) - diferencaH0) / Math.Sqrt(v1 + v2);
            return FinalizarTesteT($"t de Student - Welch (gl = {gl:F2})", h0, h1, t, gl, nivelSignificancia, tipoTeste);
        }
    }

    public static ResultadoTesteHipotese UmaProporcao(
        int sucessos,
        int n,
        double proporcaoH0,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (n <= 0) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 0");
        }

        if (sucessos < 0 || sucessos > n) {
            throw new ArgumentException("O número de sucessos deve estar entre 0 e n");
        }

        if (proporcaoH0 <= 0 || proporcaoH0 >= 1) {
            throw new ArgumentException("A proporção sob H0 (p0) deve estar entre 0 e 1");
        }

        ValidarSignificancia(nivelSignificancia);

        double pChapeu = (double)sucessos / n;
        double z = (pChapeu - proporcaoH0) / Math.Sqrt(proporcaoH0 * (1.0 - proporcaoH0) / n);
        var (h0, h1) = MontarHipoteses("p", proporcaoH0.ToString("G"), tipoTeste);

        bool atendeNormal = (n * proporcaoH0 > 5.0) && (n * (1.0 - proporcaoH0) > 5.0);
        string distribuicao = atendeNormal
            ? "Normal (Z)"
            : "Normal (Z) [Aviso: np0 <= 5 ou n(1-p0) <= 5]";

        return FinalizarTesteNormal(distribuicao, h0, h1, z, nivelSignificancia, tipoTeste);
    }

    public static ResultadoTesteHipotese DuasProporcoes(
        int sucessos1,
        int n1,
        int sucessos2,
        int n2,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (n1 <= 0 || n2 <= 0) {
            throw new ArgumentException("Os tamanhos das amostras (n1 e n2) devem ser maiores que 0");
        }

        if (sucessos1 < 0 || sucessos1 > n1 || sucessos2 < 0 || sucessos2 > n2) {
            throw new ArgumentException("O número de sucessos deve estar entre 0 e o respectivo n");
        }

        ValidarSignificancia(nivelSignificancia);

        double p1 = (double)sucessos1 / n1;
        double p2 = (double)sucessos2 / n2;
        double pCombinado = (double)(sucessos1 + sucessos2) / (n1 + n2);

        if (pCombinado <= 0 || pCombinado >= 1) {
            throw new ArgumentException("A proporção combinada não pode ser 0 ou 1");
        }

        double erroPadrao = Math.Sqrt(pCombinado * (1.0 - pCombinado) * ((1.0 / n1) + (1.0 / n2)));
        double z = (p1 - p2) / erroPadrao;
        var (h0, h1) = MontarHipoteses("p1 - p2", "0", tipoTeste);

        return FinalizarTesteNormal("Normal (Z)", h0, h1, z, nivelSignificancia, tipoTeste);
    }

    public static ResultadoTesteHipotese UmaVariancia(
        double varianciaAmostral,
        double varianciaH0,
        int n,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (n <= 1) {
            throw new ArgumentException("O tamanho da amostra (n) deve ser maior que 1");
        }

        if (varianciaAmostral <= 0 || varianciaH0 <= 0) {
            throw new ArgumentException("As variâncias devem ser maiores que 0");
        }

        ValidarSignificancia(nivelSignificancia);

        int gl = n - 1;
        double chi2 = (gl * varianciaAmostral) / varianciaH0;
        double cdf = ChiSquared.CDF(gl, chi2);

        double pValor;
        string valorCritico;
        bool rejeita;

        if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            double critico = ChiSquared.InvCDF(gl, nivelSignificancia);
            valorCritico = $"{critico:F4}";
            pValor = cdf;
            rejeita = chi2 < critico;
        } else if (tipoTeste == TipoTeste.UnilateralDireita) {
            double critico = ChiSquared.InvCDF(gl, 1.0 - nivelSignificancia);
            valorCritico = $"{critico:F4}";
            pValor = 1.0 - cdf;
            rejeita = chi2 > critico;
        } else {
            double critInf = ChiSquared.InvCDF(gl, nivelSignificancia / 2.0);
            double critSup = ChiSquared.InvCDF(gl, 1.0 - (nivelSignificancia / 2.0));
            valorCritico = $"[{critInf:F4}, {critSup:F4}]";
            pValor = Math.Min(1.0, 2.0 * Math.Min(cdf, 1.0 - cdf));
            rejeita = chi2 < critInf || chi2 > critSup;
        }

        var (h0, h1) = MontarHipoteses("σ²", varianciaH0.ToString("G"), tipoTeste);

        return new ResultadoTesteHipotese(
            DistribuicaoUsada: $"Qui-quadrado (gl = {gl})",
            H0: h0,
            H1: h1,
            EstatisticaTeste: chi2,
            ValorCritico: valorCritico,
            PValor: pValor,
            RejeitaH0: rejeita,
            Conclusao: MontarConclusao(rejeita, nivelSignificancia)
        );
    }

    public static ResultadoTesteHipotese HomogeneidadeVariancias(
        double variancia1,
        int n1,
        double variancia2,
        int n2,
        double nivelSignificancia,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (n1 <= 1 || n2 <= 1) {
            throw new ArgumentException("Os tamanhos das amostras (n1 e n2) devem ser maiores que 1");
        }

        if (variancia1 <= 0 || variancia2 <= 0) {
            throw new ArgumentException("As variâncias devem ser maiores que 0");
        }

        ValidarSignificancia(nivelSignificancia);

        if (tipoTeste == TipoTeste.Bilateral && variancia2 > variancia1) {
            (variancia1, variancia2) = (variancia2, variancia1);
            (n1, n2) = (n2, n1);
        }

        int gl1 = n1 - 1;
        int gl2 = n2 - 1;
        double f = variancia1 / variancia2;
        double cdf = FisherSnedecor.CDF(gl1, gl2, f);

        double pValor;
        string valorCritico;
        bool rejeita;

        if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            double critico = FisherSnedecor.InvCDF(gl1, gl2, nivelSignificancia);
            valorCritico = $"{critico:F4}";
            pValor = cdf;
            rejeita = f < critico;
        } else if (tipoTeste == TipoTeste.UnilateralDireita) {
            double critico = FisherSnedecor.InvCDF(gl1, gl2, 1.0 - nivelSignificancia);
            valorCritico = $"{critico:F4}";
            pValor = 1.0 - cdf;
            rejeita = f > critico;
        } else {
            double critSup = FisherSnedecor.InvCDF(gl1, gl2, 1.0 - (nivelSignificancia / 2.0));
            valorCritico = $"{critSup:F4}";
            pValor = Math.Min(1.0, 2.0 * (1.0 - cdf));
            rejeita = f > critSup;
        }

        var (h0, h1) = MontarHipoteses("σ1² / σ2²", "1", tipoTeste);

        return new ResultadoTesteHipotese(
            DistribuicaoUsada: $"F de Snedecor (gl1 = {gl1}, gl2 = {gl2})",
            H0: h0,
            H1: h1,
            EstatisticaTeste: f,
            ValorCritico: valorCritico,
            PValor: pValor,
            RejeitaH0: rejeita,
            Conclusao: MontarConclusao(rejeita, nivelSignificancia)
        );
    }

    private static ResultadoTesteHipotese FinalizarTesteNormal(
        string distribuicao,
        string h0,
        string h1,
        double z,
        double alpha,
        TipoTeste tipoTeste
    ) {
        double cdf = Normal.CDF(0, 1, z);
        string valorCritico;
        double pValor;
        bool rejeita;

        if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            double critico = Normal.InvCDF(0, 1, alpha);
            valorCritico = $"{critico:F4}";
            pValor = cdf;
            rejeita = z < critico;
        } else if (tipoTeste == TipoTeste.UnilateralDireita) {
            double critico = Normal.InvCDF(0, 1, 1.0 - alpha);
            valorCritico = $"{critico:F4}";
            pValor = 1.0 - cdf;
            rejeita = z > critico;
        } else {
            double critico = Normal.InvCDF(0, 1, 1.0 - (alpha / 2.0));
            valorCritico = $"±{critico:F4}";
            pValor = 2.0 * (1.0 - Math.Max(cdf, 1.0 - cdf));
            rejeita = Math.Abs(z) > critico;
        }

        return new ResultadoTesteHipotese(
            DistribuicaoUsada: distribuicao,
            H0: h0,
            H1: h1,
            EstatisticaTeste: z,
            ValorCritico: valorCritico,
            PValor: pValor,
            RejeitaH0: rejeita,
            Conclusao: MontarConclusao(rejeita, alpha)
        );
    }

    internal static ResultadoTesteHipotese FinalizarTesteT(
        string distribuicao,
        string h0,
        string h1,
        double t,
        double gl,
        double alpha,
        TipoTeste tipoTeste
    ) {
        double cdf = StudentT.CDF(0, 1, gl, t);
        string valorCritico;
        double pValor;
        bool rejeita;

        if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            double critico = StudentT.InvCDF(0, 1, gl, alpha);
            valorCritico = $"{critico:F4}";
            pValor = cdf;
            rejeita = t < critico;
        } else if (tipoTeste == TipoTeste.UnilateralDireita) {
            double critico = StudentT.InvCDF(0, 1, gl, 1.0 - alpha);
            valorCritico = $"{critico:F4}";
            pValor = 1.0 - cdf;
            rejeita = t > critico;
        } else {
            double critico = StudentT.InvCDF(0, 1, gl, 1.0 - (alpha / 2.0));
            valorCritico = $"±{critico:F4}";
            pValor = 2.0 * (1.0 - Math.Max(cdf, 1.0 - cdf));
            rejeita = Math.Abs(t) > critico;
        }

        return new ResultadoTesteHipotese(
            DistribuicaoUsada: distribuicao,
            H0: h0,
            H1: h1,
            EstatisticaTeste: t,
            ValorCritico: valorCritico,
            PValor: pValor,
            RejeitaH0: rejeita,
            Conclusao: MontarConclusao(rejeita, alpha)
        );
    }

    internal static (string H0, string H1) MontarHipoteses(string parametro, string valor, TipoTeste tipoTeste) {
        if (tipoTeste == TipoTeste.UnilateralEsquerda) {
            return ($"{parametro} >= {valor}", $"{parametro} < {valor}");
        }

        if (tipoTeste == TipoTeste.UnilateralDireita) {
            return ($"{parametro} <= {valor}", $"{parametro} > {valor}");
        }

        return ($"{parametro} = {valor}", $"{parametro} != {valor}");
    }

    private static string MontarConclusao(bool rejeitaH0, double alpha) =>
        rejeitaH0
            ? $"Rejeita H0 ao nível de significância α = {alpha:G}."
            : $"Não rejeita H0 ao nível de significância α = {alpha:G}.";

    private static void ValidarSignificancia(double alpha) {
        if (alpha <= 0 || alpha >= 1) {
            throw new ArgumentException("O nível de significância (α) deve estar entre 0 e 1");
        }
    }

    private static void ValidarDesviosPositivos(double s1, double s2) {
        if (s1 <= 0 || s2 <= 0) {
            throw new ArgumentException("Os desvios padrão devem ser maiores que 0");
        }
    }
}
