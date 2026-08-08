using Plinth.Templating;
using EmailTemplateGenerator.Models;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var templateEngine = new TemplateEngineBuilder()
	.AddTemplateAssembly(typeof(OrderConfirmationModel).Assembly, new[] { "Views/EmailTemplates" })
	.Build();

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

	string htmlContent = await templateEngine.RenderAsync("EmailTemplateGenerator.Views.EmailTemplates.OrderConfirmation", model);

	return Results.Content(htmlContent, "text/html", System.Text.Encoding.UTF8);
});

app.Run();