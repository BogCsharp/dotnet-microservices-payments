using PaymentService.Extensions;
using Microsoft.AspNetCore.Builder;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.AddSwagger();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization(); 
app.UseStaticFiles();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();