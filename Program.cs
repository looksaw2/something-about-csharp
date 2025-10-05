using web_learn.Data;
using web_learn.Dtos;
using web_learn.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(connectionString);
var app = builder.Build();

app.MapGamesEndpoints();
await app.MigrateDb();
app.Run();
