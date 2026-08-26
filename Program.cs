var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

List<Product> _products = [
    new Product (
        1,
        "Carro hot",
        "Azul",
        "Tem",
        true
    ), 
    new Product (
        2,
        "Moto top",
        "Vermelho",
        "Nooo",
        false
    )
];

app.MapGet("/consultar", () =>
{
    return _products;
});

app.MapGet("/consultar/{id}", (int id) =>
{
    return _products.FirstOrDefault(p => p.Id == id);
});

app.MapGet("/consultar/ativos", () =>
{
    var prods = _products.Where(x => x.IsActive).ToList();
    // Tentar sempre usar ToArray() ao inves de ToList() muito mais rapido
    return prods;
});

app.MapPost("/inserir", (Product p) =>
{
    _products.Add(p);
    return p;
});

app.MapPut("/atualizar", (Product p) =>
{
    var prod = _products.FirstOrDefault(x => x.Id == p.Id);
    if (prod is null) {
        return Results.NotFound("Produto nao encontrado");
    }
    _products.Remove(prod);
    _products.Add(p);
    return Results.Ok(p);
});

app.MapDelete("/remover/{id}", (int id) =>
{
    var p = _products.FirstOrDefault(x => x.Id == id);
    return _products.Remove(p);
});

app.Run();