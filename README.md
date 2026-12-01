# Trabalho II — Probabilidade e Estatística (C#)

**Grupo:** Daniel Telecken Schäfer e Cristian Krabbe

Implementação em C# de funções estatísticas reutilizáveis para resolução dos problemas de estimação de parâmetros, testes de hipóteses, erro tipo II, tamanho mínimo de amostra e regressão linear simples.

## Como rodar

O projeto usa **.NET 11.0** e a biblioteca **MathNet.Numerics** (`5.0.0`, baixada automaticamente pelo `dotnet`) para os cálculos das distribuições Normal (Z), t de Student, Qui-quadrado ($\chi^2$) e F de Snedecor. Funciona em Windows e Linux.

1. Instale o .NET 11.0 SDK em: https://dotnet.microsoft.com/download/dotnet/11.0
2. Reabra o terminal na pasta `TrabalhoEstatistica`
3. Rode:

```bash
dotnet run
```

Se você já tiver outra versão do .NET 8+ instalada e preferir não instalar a 11.0, basta trocar `<TargetFramework>` em `TrabalhoEstatistica.csproj` (por exemplo `net8.0` ou `net10.0`) e rodar `dotnet run`.

## Estrutura dos arquivos

- `Models.cs` — `TipoTeste` (`Bilateral`, `UnilateralEsquerda`, `UnilateralDireita`) e os tipos de retorno (`ResultadoIC`, `ResultadoTesteHipotese`, `ResultadoErroTipoII`, `ResultadoTamanhoAmostra`, `ResultadoRegressao`)
- `IntervalosConfianca.cs` — intervalos de confiança para média, proporção e variância
- `TestesHipotese.cs` — testes de hipóteses para 1 e 2 médias, 1 e 2 proporções, 1 variância e homogeneidade de variâncias
- `ErrosEAmostragem.cs` — cálculo do erro tipo II ($\beta$) e tamanho mínimo da amostra ($n$)
- `RegressaoLinear.cs` — regressão linear simples, correlação de Pearson ($r$), $R^2$, previsão e teste para a inclinação ($\beta_1 = 0$)
- `Program.cs` — exemplos executáveis usando os casos vistos em aula

## Seleção automática da distribuição

- **Média (IC e teste):** usa Normal (Z) se o desvio populacional for conhecido ou se $n > 30$; caso contrário, usa t de Student ($gl = n - 1$).
- **Duas médias:** usa Normal (Z) se os desvios populacionais forem conhecidos ou se $n_1 > 30$ e $n_2 > 30$. Para amostras menores com variâncias desconhecidas, aplica automaticamente o teste F no mesmo $\alpha$ para decidir entre t de Student (variâncias homogêneas) e t de Welch (heterogêneas), caso `varianciasIguais` não seja informado.
- **População finita:** em `IntervalosConfianca.Media` e `IntervalosConfianca.Proporcao`, aplica automaticamente o fator de correção quando `tamanhoPopulacaoN` é informado e $N < 20n$.
- **Teste F:** em testes bilaterais, coloca automaticamente a maior variância no numerador ($F \ge 1$).
- **Teste de 1 proporção:** verifica se $np_0 > 5$ e $n(1 - p_0) > 5$ e sinaliza no resultado caso a condição da aproximação Normal não seja atendida.

## Funções disponíveis

### Intervalos de Confiança (`IntervalosConfianca`)

Todas retornam `ResultadoIC(DistribuicaoUsada, EstimativaPontual, MargemErro, LimiteInferior, LimiteSuperior)`.

- `IntervalosConfianca.Media(mediaAmostral, n, nivelConfianca, desvioPopulacional = null, desvioAmostral = null, tamanhoPopulacaoN = null)` — IC para uma média populacional.
- `IntervalosConfianca.Proporcao(sucessos, n, nivelConfianca, tamanhoPopulacaoN = null)` — IC para uma proporção populacional.
- `IntervalosConfianca.Variancia(varianciaAmostral, n, nivelConfianca)` — IC para uma variância populacional ($\chi^2$).

### Testes de Hipóteses (`TestesHipotese`)

Todas aceitam `tipoTeste` (`Bilateral`, `UnilateralEsquerda` ou `UnilateralDireita`) e retornam `ResultadoTesteHipotese(DistribuicaoUsada, H0, H1, EstatisticaTeste, ValorCritico, PValor, RejeitaH0, Conclusao)`.

- `TestesHipotese.UmaMedia(mediaAmostral, mediaH0, n, nivelSignificancia, tipoTeste, desvioPopulacional = null, desvioAmostral = null)` — teste para uma média.
- `TestesHipotese.DuasMedias(media1, n1, media2, n2, nivelSignificancia, tipoTeste, diferencaH0 = 0, desvioPopulacional1 = null, desvioPopulacional2 = null, desvioAmostral1 = null, desvioAmostral2 = null, varianciasIguais = null)` — comparação entre duas médias.
- `TestesHipotese.UmaProporcao(sucessos, n, proporcaoH0, nivelSignificancia, tipoTeste)` — teste para uma proporção.
- `TestesHipotese.DuasProporcoes(sucessos1, n1, sucessos2, n2, nivelSignificancia, tipoTeste)` — comparação entre duas proporções.
- `TestesHipotese.UmaVariancia(varianciaAmostral, varianciaH0, n, nivelSignificancia, tipoTeste)` — teste para uma variância ($\chi^2$).
- `TestesHipotese.HomogeneidadeVariancias(variancia1, n1, variancia2, n2, nivelSignificancia, tipoTeste)` — teste F para homogeneidade de duas variâncias.

### Erros e Dimensionamento Amostral (`ErrosEAmostragem`)

- `ErrosEAmostragem.CalcularErroTipoII(mediaH0, mediaRealH1, desvioPopulacional, n, nivelSignificancia, tipoTeste)` — retorna `ResultadoErroTipoII(RegiaoAceitacao, LimiteInferiorAceitacao, LimiteSuperiorAceitacao, ErroTipoII, PoderTeste)`.
- `ErrosEAmostragem.CalcularTamanhoAmostra(mediaH0, mediaRealH1, desvioPopulacional, alpha, beta, tipoTeste)` — retorna `ResultadoTamanhoAmostra(TamanhoMinimoAmostra, ValorExato, ZAlfa, ZBeta)`.

### Regressão Linear (`RegressaoLinear`)

- `RegressaoLinear.Ajustar(x, y)` — retorna `ResultadoRegressao(InterceptoA, InclinacaoB, CorrelacaoR, R2)` com método `Prever(x)`.
- `RegressaoLinear.TestarInclinacao(x, y, nivelSignificancia = 0.05, tipoTeste = Bilateral)` — testa $H_0: \beta_1 = 0$ ($gl = n - 2$) e retorna `ResultadoTesteHipotese`.

## Exemplos de uso

```csharp
using TrabalhoEstatistica;

// Intervalos de confiança
var icMediaZ = IntervalosConfianca.Media(346.0, n: 81, nivelConfianca: 0.95, desvioPopulacional: 4.5);
var icMediaT = IntervalosConfianca.Media(25.31, n: 15, nivelConfianca: 0.95, desvioAmostral: 1.59);
var icProp   = IntervalosConfianca.Proporcao(sucessos: 180, n: 300, nivelConfianca: 0.99);
var icPropN  = IntervalosConfianca.Proporcao(sucessos: 45, n: 100, nivelConfianca: 0.95, tamanhoPopulacaoN: 500);
var icVar    = IntervalosConfianca.Variancia(varianciaAmostral: 169.0, n: 16, nivelConfianca: 0.95);

// Testes de hipóteses
var thMedia = TestesHipotese.UmaMedia(0.87, mediaH0: 0.85, n: 8, nivelSignificancia: 0.05, desvioAmostral: 0.01);
var th2Med  = TestesHipotese.DuasMedias(24.5, 12, 21.8, 10, 0.05, desvioAmostral1: 2.1, desvioAmostral2: 2.4);
var thProp  = TestesHipotese.UmaProporcao(530, 1000, proporcaoH0: 0.60, nivelSignificancia: 0.05);
var th2Prop = TestesHipotese.DuasProporcoes(32, 80, 26, 50, nivelSignificancia: 0.05);
var thVar   = TestesHipotese.UmaVariancia(169.0, varianciaH0: 100.0, n: 16, nivelSignificancia: 0.05, tipoTeste: TipoTeste.UnilateralDireita);
var thF     = TestesHipotese.HomogeneidadeVariancias(17.3, 5, 2.5, 5, nivelSignificancia: 0.10);

// Erro tipo II e tamanho da amostra
var beta    = ErrosEAmostragem.CalcularErroTipoII(53.0, 56.0, desvioPopulacional: 4.0, n: 15, nivelSignificancia: 0.05);
var amostra = ErrosEAmostragem.CalcularTamanhoAmostra(127.0, 120.0, desvioPopulacional: 10.0, alpha: 0.05, beta: 0.10, tipoTeste: TipoTeste.UnilateralEsquerda);

// Regressão linear
double[] x = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12];
double[] y = [10.7, 10.9, 10.8, 9.3, 9.5, 10.4, 9.0, 9.3, 7.6, 7.6, 7.9, 7.7];
var reg = RegressaoLinear.Ajustar(x, y);
double previsao = reg.Prever(13);
var thInclinacao = RegressaoLinear.TestarInclinacao(x, y, nivelSignificancia: 0.05);
```
