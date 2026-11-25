public static class Greeting
{
    public static string For(User user)
    {
        return $"Hello, {user.Nickname.ToUpper()}!";
    }
}
