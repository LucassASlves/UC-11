    using UtilitariosApp;


namespace UtilitariosApp.Tests
{
    public class CalculadoraTests
    {
        [Fact]
        public void Somar_DeveRetornarASomaCorreta()
        {
            var calculadora = new Calculadora();
            int resultado = calculadora.Somar(5, 7);
            var resultadoZerado = calculadora.Somar(0, 0);


            Assert.Equal(12, resultado);
            Assert.Equal(0, resultadoZerado);
        }

        [Fact]
        public void Multiplicar_DeveRetornarOProdutoCorreto()
        {
            var calculadora = new Calculadora();
            int resultado = calculadora.Multiplicar(3, 3);
            var resultadoZerado = calculadora.Multiplicar(0, 5);

            Assert.Equal(9, resultado);
            Assert.Equal(0, resultadoZerado);
        }

        [Fact]
        public void Dividir_DeveRetornarOResultadoInteiroDaDvisaoArrendodadoParaCima()
        {
            var calculadora = new Calculadora();
            int resultado = calculadora.Dividir(5, 3);

            Assert.Equal(2, resultado);

        }

        [Fact]
        public void Dividir_AoDividirPorZero_DeveRetornarDividendo()
        {
            var calculadora = new Calculadora();
            var resultado = calculadora.Dividir(5, 0);
            Assert.Equal(5, resultado);
        }

        [Fact]
        public void Subrair_DeveRetornarASubtracao()
        {
            Calculadora c1 = new Calculadora();
            var resultado = c1.SubtrairPositivoOuZero(6, 2);
            Assert.Equal(4, resultado);
        }

        [Fact]
        public void Subtrair_AoSubtrairValorMaiorDeMenor_ResultadoEZero()
        {
            Calculadora c1 = new Calculadora();

            var resultado = c1.SubtrairPositivoOuZero(2, 6); // 2 - 6 = -4, resultado esperado é zero, pois o método deve retornar zero ou um valor positivo
            Assert.Equal(0, resultado);
        }


        [Theory]
        [InlineData(10, 3, 1000)]
        [InlineData(5, 2, 25)]
        [InlineData(5, 3, 125)]
        [InlineData(2, 5, 32)]
        [InlineData(2, -2, 0.25)]
        [InlineData(2, 0, 1)]
        [InlineData(-32, 0, 1)]
        [InlineData(15, 1, 15)]
        [InlineData(-15, 1, -15)]

        public void PotenciaDeUmNumero_DeveRetornarAPotencia(int a, int b, double result)
        {
            Calculadora c1 = new Calculadora();
            var resultado = c1.PotenciaDeUmNumero(a, b);
            Assert.Equal(result, resultado);
        }

        [Fact]
        public void PotenciaDeUmNumero_DeveRetornarDivisaoSucessiva()
        {
            Calculadora c1 = new Calculadora();
            var resultado = c1.PotenciaDeUmNumero(2, -2);
            Assert.Equal(0.25, resultado);
        }

        [Fact]
        public void PotenciaDeUmNumero_ElevadoAZero_DeveSerZero()
        {
            Calculadora c1 = new Calculadora();
            var resultado = c1.PotenciaDeUmNumero(2, 0);
            Assert.Equal(1, resultado);
        }

        [Fact]
        public void PotenciaDeUmNumero_ElevadoAUm_DeveSeSerONumero()
        {
            Calculadora c1 = new Calculadora();
            var resultado = c1.PotenciaDeUmNumero(7, 1);
            Assert.Equal(7, resultado);

        }

        
        [Theory]
        [InlineData(4, 2)]
        [InlineData(16, 4)]
        [InlineData(25, 5)]
        [InlineData(100, 10)]

        public void Raiz_DeveRetornarARaizQuadradaCorreta(int valor, double resultado)
        {
            var calculadora = new Calculadora();
            double raizCalculada = calculadora.Raiz(valor);
            Assert.Equal(resultado, raizCalculada);
        }

        [Fact]
        public void Raiz_DeUmNumeroNegativo_DeveLancarArgumentException()
        {
            var c1 = new Calculadora();
            int numero = -4;

            Assert.Throws<ArgumentException>(() => c1.Raiz(numero));

        }
    }
}