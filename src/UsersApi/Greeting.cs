public static class Greeting
{
    public static string For(User user)
    {
        var name = user.Nickname ?? user.Name;
        return $"Hello, {name.ToUpper()}!";
    }
}
