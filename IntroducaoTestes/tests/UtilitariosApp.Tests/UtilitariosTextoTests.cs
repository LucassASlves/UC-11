using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace UtilitariosApp.Tests
{

    public class UtilitariosTextoTests
    {
        [Fact]

        public void ValidarTamanho_ComTextoNoIntervalo_DeveRetornarVerdadeiro()
        {

            // Arrange

            var utilitario = new UtilitariosTexto();
            string texto = "dotnet";
            int min = 2;
            int max = 10;
            // Act
            bool resultado = utilitario.ValidarTamanho(texto, min, max);
            // Assert
            Assert.True(resultado);
        }

        [Fact] // teste negativo
        public void ValidarTamanho_ComTextoMenorQueMinimo_DeveRetornarFalso()
        {
            // Arrange
            var utilitario = new UtilitariosTexto();
            string texto = "futebol";
            int min = 1;
            int max = 15;
            // Act
            bool resultado = utilitario.ValidarTamanho(texto, min, max);
            // Assert

            Assert.False(resultado);
        }
        
        [Theory]// valide todos os casos de borda(edge cases)        
        [InlineData("dotnet", 2, 10, true)]
        [InlineData("neymar", 8,10, false)]
        [InlineData("queijo", 2, 10, true)]
        [InlineData("gol", 8, 10, false)]
        [InlineData("pao", 8, 10, false)]
        [InlineData("teclado", 2, 10, true)]
        [InlineData("goiaba", 8, 10, false)]
        [InlineData("null", 8, 10, false)]

        public void ValidarTamanho_DeveRetornarTotalDePalavra(string texto, int min, int max, bool resultado)
        {
            // Arrange
            var utilitario = new UtilitariosTexto();
            // Act
            var validacao = utilitario.ValidarTamanho(texto, min, max);
            // Assert
            Assert.Equal(resultado, validacao);
        }

        [Theory]      
        
        [InlineData("carro", 1)]
        [InlineData("Jefferson engenheiro", 2)]
        [InlineData("sim", 1)]

        public void ContadorDePalavras_DeveRetornarQuantidadeCorreta(string texto, int total)
        {
            var calculadora = new Calculadora();

            // Act
            var validacao = calculadora.ContadorDePalavras(texto);

            // Assert
            Assert.Equal(resultado, validacao);
        }


    }

}


