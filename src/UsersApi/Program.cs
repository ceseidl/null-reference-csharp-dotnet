var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<User> users =
[
    new(1, "Ana", "Aninha"),
    new(2, "Bruno", null),
];

app.MapGet("/users/{id}/greeting", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    return Results.Ok(new { message = Greeting.For(user) });
});

app.Run();
