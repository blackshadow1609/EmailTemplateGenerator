using Plinth.Templating;
using System.Threading.Tasks;
using EmailTemplateGenerator.Models;

namespace EmailTemplateGenerator.Services
{
	public class EmailTemplateService
	{
		public async Task<string> GenerateEmailHtmlAsync(OrderConfirmationModel model)
		{
			var engine = new TemplateEngineBuilder()
				.AddTemplateAssembly(typeof(OrderConfirmationModel).Assembly, new[] { "Views/EmailTemplates" })
				.Build();

			string htmlContent = await engine.RenderAsync("OrderConfirmation", model);

			return htmlContent;
		}
	}
}