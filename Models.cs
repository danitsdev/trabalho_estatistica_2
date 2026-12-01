namespace TrabalhoEstatistica;

public enum TipoTeste {
    Bilateral,
    UnilateralEsquerda,
    UnilateralDireita
}

public record ResultadoIC(
    string DistribuicaoUsada,
    double EstimativaPontual,
    double MargemErro,
    double LimiteInferior,
    double LimiteSuperior
) {
    public override string ToString() =>
        $"[{DistribuicaoUsada}] Est = {EstimativaPontual:F4}, ME = {MargemErro:F4}, IC = [{LimiteInferior:F4}; {LimiteSuperior:F4}]";
}

public record ResultadoTesteHipotese(
    string DistribuicaoUsada,
    string H0,
    string H1,
    double EstatisticaTeste,
    string ValorCritico,
    double PValor,
    bool RejeitaH0,
    string Conclusao
) {
    public override string ToString() =>
        $"[{DistribuicaoUsada}] H0: {H0} | H1: {H1} | Est = {EstatisticaTeste:F4} | Crit = {ValorCritico} | p = {PValor:F4} | {Conclusao}";
}

public record ResultadoErroTipoII(
    string RegiaoAceitacao,
    double? LimiteInferiorAceitacao,
    double? LimiteSuperiorAceitacao,
    double ErroTipoII,
    double PoderTeste
) {
    public override string ToString() =>
        $"β = {ErroTipoII:F4}, Poder = {PoderTeste:F4}, Região de aceitação = {RegiaoAceitacao}";
}

public record ResultadoTamanhoAmostra(
    int TamanhoMinimoAmostra,
    double ValorExato,
    double ZAlfa,
    double ZBeta
) {
    public override string ToString() =>
        $"n = {TamanhoMinimoAmostra} (exato: {ValorExato:F4})";
}

public record ResultadoRegressao(
    double InterceptoA,
    double InclinacaoB,
    double CorrelacaoR,
    double R2
) {
    public double Prever(double x) => InterceptoA + InclinacaoB * x;

    public override string ToString() =>
        $"y = {InterceptoA:F4} + ({InclinacaoB:F4})x | r = {CorrelacaoR:F4} | R² = {R2:F4}";
}
