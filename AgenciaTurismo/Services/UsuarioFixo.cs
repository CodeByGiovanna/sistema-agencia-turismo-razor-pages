namespace AgenciaTurismo.Services;

public static class UsuarioFixo
{
    // credenciais definidas em código, conforme pedido no enunciado
    public const string Login = "admin";
    public const string Senha = "turismo123";

    public static bool Validar(string? login, string? senha) => login == Login && senha == Senha;
}
