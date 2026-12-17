using System.Net.Mail;

namespace ValidacoesTestesUnitarios;

public class ValidadorUsuario
{
    public bool NomeValido(string? nome)
    {
        return !string.IsNullOrWhiteSpace(nome)
            && nome.Trim().Length >= 3;
    }

    public bool EmailValido(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)
            || email != email.Trim()
            || email.Count(c => c == '@') != 1)
            return false;

        try
        {
            var endereco = new MailAddress(email);
            var partes = email.Split('@');
            var usuario = partes[0];
            var dominio = partes[1];
            var etiquetasDominio = dominio.Split('.');

            return endereco.Address == email
                && usuario.Length > 0
                && !usuario.StartsWith(".")
                && !usuario.EndsWith(".")
                && !usuario.Contains("..")
                && dominio.Length > 0
                && etiquetasDominio.Length >= 2
                && etiquetasDominio.All(etiqueta =>
                    etiqueta.Length > 0
                        && etiqueta.All(c => char.IsLetterOrDigit(c) || c == '-')
                    && !etiqueta.StartsWith("-")
                    && !etiqueta.EndsWith("-"))
                && !email.Any(char.IsWhiteSpace);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public bool IdadeValida(int idade)
    {
        return idade >= 18;
    }
}
