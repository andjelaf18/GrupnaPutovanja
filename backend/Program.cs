
using Neo4JProjekat.Configurations;
using Neo4JProjekat.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi();
builder.Services.AddScoped<TravellRepository>();
await builder.Services.AddNeo4jAsync();

var app = builder.Build();


app.MapApi();

app.Run();
