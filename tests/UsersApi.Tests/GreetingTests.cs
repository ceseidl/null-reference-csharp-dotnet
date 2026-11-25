public class GreetingTests
{
    [Fact]
    public void User_without_nickname_is_greeted_by_name()
    {
        var bruno = new User(2, "Bruno", null);

        var message = Greeting.For(bruno);

        Assert.Equal("Hello, BRUNO!", message);
    }
}
