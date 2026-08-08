using Plinth.Templating;
using EmailTemplateGenerator.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/generate-email", async () =>
{
	var model = new OrderConfirmationModel
	{
		CustomerName = "Иван Петров",
		OrderId = "12345",
		Total = "1500 руб.",
		Items = new List<OrderItem>
		{
			new OrderItem { Name = "Товар 1", Price = "500 руб." },
			new OrderItem { Name = "Товар 2", Price = "1000 руб." }
		}
	};

	var engine = new TemplateEngineBuilder()
		.AddTemplateAssembly(typeof(OrderConfirmationModel).Assembly, new[] { "Views/EmailTemplates" })
		.Build();

	string htmlContent = await engine.RenderAsync("OrderConfirmation", model);

	return Results.Content(htmlContent, "text/html");
});

app.Run();