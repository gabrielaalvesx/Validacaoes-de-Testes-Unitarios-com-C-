using Xunit;
using ValidacoesTestesUnitarios;

namespace ValidacoesTestesUnitarios.Tests;

public class UnitTest1
{
    private readonly ValidadorUsuario _validador = new();

    [Theory]
    [InlineData("Gabriela", true)]
    [InlineData("Ana", true)]
    [InlineData("Jo", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(" A ", false)]
    [InlineData(null, false)]
    public void DeveValidarNome(string? nome, bool esperado)
    {
        Assert.Equal(esperado, _validador.NomeValido(nome));
    }

    [Theory]
    [InlineData("teste@email.com", true)]
    [InlineData("emailinvalido", false)]
    [InlineData("", false)]
    [InlineData("teste@", false)]
    [InlineData("@email.com", false)]
    [InlineData(" teste@email.com ", false)]
    [InlineData("teste@@email.com", false)]
    [InlineData("teste@ema_il.com", false)]
    [InlineData(".teste@email.com", false)]
    [InlineData("teste..nome@email.com", false)]
    [InlineData("teste@-email.com", false)]
    [InlineData("teste@email-.com", false)]
    [InlineData(null, false)]
    public void DeveValidarEmail(string? email, bool esperado)
    {
        Assert.Equal(esperado, _validador.EmailValido(email));
    }

    [Theory]
    [InlineData(18, true)]
    [InlineData(25, true)]
    [InlineData(17, false)]
    [InlineData(0, false)]
    [InlineData(-5, false)]
    public void DeveValidarIdade(int idade, bool esperado)
    {
        Assert.Equal(esperado, _validador.IdadeValida(idade));
    }
}
