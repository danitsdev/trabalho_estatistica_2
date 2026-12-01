namespace TrabalhoEstatistica;

public static class RegressaoLinear {
    public static ResultadoRegressao Ajustar(double[] x, double[] y) {
        if (x.Length != y.Length || x.Length < 2) {
            throw new ArgumentException("Os vetores x e y devem ter o mesmo tamanho e pelo menos 2 pontos");
        }

        double mediaX = x.Average();
        double mediaY = y.Average();

        double somaXY = 0;
        double somaXX = 0;
        double somaYY = 0;

        for (int i = 0; i < x.Length; i++) {
            double dx = x[i] - mediaX;
            double dy = y[i] - mediaY;
            somaXY += dx * dy;
            somaXX += dx * dx;
            somaYY += dy * dy;
        }

        if (somaXX == 0) {
            throw new ArgumentException("Os valores de x não podem ser todos iguais");
        }

        double inclinacaoB = somaXY / somaXX;
        double interceptoA = mediaY - (inclinacaoB * mediaX);
        double correlacaoR = somaYY == 0 ? 0.0 : somaXY / Math.Sqrt(somaXX * somaYY);
        double r2 = somaYY == 0 ? 1.0 : correlacaoR * correlacaoR;

        return new ResultadoRegressao(
            InterceptoA: interceptoA,
            InclinacaoB: inclinacaoB,
            CorrelacaoR: correlacaoR,
            R2: r2
        );
    }

    public static ResultadoTesteHipotese TestarInclinacao(
        double[] x,
        double[] y,
        double nivelSignificancia = 0.05,
        TipoTeste tipoTeste = TipoTeste.Bilateral
    ) {
        if (x.Length != y.Length || x.Length < 3) {
            throw new ArgumentException("Os vetores x e y devem ter o mesmo tamanho e pelo menos 3 pontos");
        }

        if (nivelSignificancia <= 0 || nivelSignificancia >= 1) {
            throw new ArgumentException("O nível de significância (α) deve estar entre 0 e 1");
        }

        var modelo = Ajustar(x, y);
        double mediaX = x.Average();

        double somaXX = 0;
        double sqe = 0;
        for (int i = 0; i < x.Length; i++) {
            double dx = x[i] - mediaX;
            double residuo = y[i] - modelo.Prever(x[i]);
            somaXX += dx * dx;
            sqe += residuo * residuo;
        }

        int gl = x.Length - 2;
        double sb1 = Math.Sqrt((sqe / gl) / somaXX);
        double t = modelo.InclinacaoB / sb1;

        var (h0, h1) = TestesHipotese.MontarHipoteses("β1", "0", tipoTeste);
        return TestesHipotese.FinalizarTesteT($"t de Student (gl = {gl})", h0, h1, t, gl, nivelSignificancia, tipoTeste);
    }
}
