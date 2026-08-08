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

	var assembly = typeof(OrderConfirmationModel).Assembly;
	string resourceName = "EmailTemplateGenerator.Views.EmailTemplates.OrderConfirmation.cshtml";

	using (Stream stream = assembly.GetManifestResourceStream(resourceName))
	{
		if (stream == null)
		{
			return Results.Content($"<h1>ОШИБКА: Ресурс '{resourceName}' не найден в сборке!</h1>", "text/html", System.Text.Encoding.UTF8);
		}

		using (StreamReader reader = new StreamReader(stream))
		{
			string templateContent = await reader.ReadToEndAsync();

			string htmlContent = templateContent
				.Replace("{CustomerName}", model.CustomerName)
				.Replace("{OrderId}", model.OrderId)
				.Replace("{Total}", model.Total);

			string itemsHtml = "";
			foreach (var item in model.Items)
			{
				itemsHtml += $"<tr><td class='item'>{item.Name}</td><td class='item' style='text-align: right;'>{item.Price}</td></tr>";
			}
			
			htmlContent = htmlContent.Replace("{ItemsList}", itemsHtml);

			return Results.Content(htmlContent, "text/html", System.Text.Encoding.UTF8);
		}
	}
});

app.Run();