using Neo4j.Driver;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Razor Pages
builder.Services.AddRazorPages();

// 🔹 Neo4j Driver (INJECTION DE DÉPENDANCES)
builder.Services.AddSingleton<IDriver>(_ =>
    GraphDatabase.Driver(
        "neo4j://127.0.0.1:7687",
        AuthTokens.Basic("neo4j", "rootroot")
    )
);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔹 Redirection vers HomePage
app.MapGet("/", context =>
{
    context.Response.Redirect("/HomePage/Index");
    return Task.CompletedTask;
});

app.MapRazorPages();

app.Run();
