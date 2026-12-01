using TrabalhoEstatistica;

Console.WriteLine("A) Intervalos de Confiança");

var icMediaZ = IntervalosConfianca.Media(
    mediaAmostral: 346.0,
    n: 81,
    nivelConfianca: 0.95,
    desvioPopulacional: 4.5
);
Console.WriteLine($"Média (Z): {icMediaZ}");

var icMediaT = IntervalosConfianca.Media(
    mediaAmostral: 25.31,
    n: 15,
    nivelConfianca: 0.95,
    desvioAmostral: 1.59
);
Console.WriteLine($"Média (t): {icMediaT}");

var icMediaFpc = IntervalosConfianca.Media(
    mediaAmostral: 50.0,
    n: 40,
    nivelConfianca: 0.95,
    desvioAmostral: 8.0,
    tamanhoPopulacaoN: 200
);
Console.WriteLine($"Média com FPC: {icMediaFpc}");

var icProporcao = IntervalosConfianca.Proporcao(
    sucessos: 180,
    n: 300,
    nivelConfianca: 0.99
);
Console.WriteLine($"Proporção: {icProporcao}");

var icProporcaoFpc = IntervalosConfianca.Proporcao(
    sucessos: 45,
    n: 100,
    nivelConfianca: 0.95,
    tamanhoPopulacaoN: 500
);
Console.WriteLine($"Proporção com FPC: {icProporcaoFpc}");

var icVariancia = IntervalosConfianca.Variancia(
    varianciaAmostral: 169.0,
    n: 16,
    nivelConfianca: 0.95
);
Console.WriteLine($"Variância: {icVariancia}");

Console.WriteLine("\nB) Testes de Hipóteses");

var thUmaMediaT = TestesHipotese.UmaMedia(
    mediaAmostral: 0.87,
    mediaH0: 0.85,
    n: 8,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral,
    desvioAmostral: 0.01
);
Console.WriteLine($"1 Média (t): {thUmaMediaT}");

var thDuasMediasZ = TestesHipotese.DuasMedias(
    media1: 82.0,
    n1: 40,
    media2: 78.0,
    n2: 35,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral,
    desvioPopulacional1: 10.0,
    desvioPopulacional2: 12.0
);
Console.WriteLine($"2 Médias (conhecidas): {thDuasMediasZ}");

var thDuasMediasT = TestesHipotese.DuasMedias(
    media1: 24.5,
    n1: 12,
    media2: 21.8,
    n2: 10,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral,
    desvioAmostral1: 2.1,
    desvioAmostral2: 2.4
);
Console.WriteLine($"2 Médias (desconhecidas): {thDuasMediasT}");

var thUmaProporcao = TestesHipotese.UmaProporcao(
    sucessos: 530,
    n: 1000,
    proporcaoH0: 0.60,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral
);
Console.WriteLine($"1 Proporção: {thUmaProporcao}");

var thDuasProporcoes = TestesHipotese.DuasProporcoes(
    sucessos1: 32,
    n1: 80,
    sucessos2: 26,
    n2: 50,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral
);
Console.WriteLine($"2 Proporções: {thDuasProporcoes}");

var thUmaVariancia = TestesHipotese.UmaVariancia(
    varianciaAmostral: 169.0,
    varianciaH0: 100.0,
    n: 16,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.UnilateralDireita
);
Console.WriteLine($"1 Variância: {thUmaVariancia}");

var thTesteF = TestesHipotese.HomogeneidadeVariancias(
    variancia1: 17.3,
    n1: 5,
    variancia2: 2.5,
    n2: 5,
    nivelSignificancia: 0.10,
    tipoTeste: TipoTeste.Bilateral
);
Console.WriteLine($"Teste F: {thTesteF}");

Console.WriteLine("\nC) Erro Tipo II e Tamanho da Amostra");

var erroTipoII = ErrosEAmostragem.CalcularErroTipoII(
    mediaH0: 53.0,
    mediaRealH1: 56.0,
    desvioPopulacional: 4.0,
    n: 15,
    nivelSignificancia: 0.05,
    tipoTeste: TipoTeste.Bilateral
);
Console.WriteLine($"Erro Tipo II: {erroTipoII}");

var tamanhoAmostra = ErrosEAmostragem.CalcularTamanhoAmostra(
    mediaH0: 127.0,
    mediaRealH1: 120.0,
    desvioPopulacional: 10.0,
    alpha: 0.05,
    beta: 0.10,
    tipoTeste: TipoTeste.UnilateralEsquerda
);
Console.WriteLine($"Tamanho da amostra: {tamanhoAmostra}");

Console.WriteLine("\nD) Regressão Linear");

double[] x = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
double[] y = [10.7, 10.9, 10.8, 9.3, 9.5, 10.4, 9.0, 9.3, 7.6, 7.6, 7.9, 7.7];
var regressao = RegressaoLinear.Ajustar(x, y);
Console.WriteLine($"Ajuste: {regressao} | Previsão(13) = {regressao.Prever(13):F4}");

var thInclinacao = RegressaoLinear.TestarInclinacao(x, y, nivelSignificancia: 0.05);
Console.WriteLine($"Teste de inclinação: {thInclinacao}");
