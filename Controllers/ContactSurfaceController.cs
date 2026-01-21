using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Website.Controllers;
using Umbraco_13_Practice.Models;

namespace Umbraco_13_Practice.Controllers
{
	/// <summary>
	/// Umbraco Surface Controller para manejar el formulario de contacto
	/// Los Surface Controllers en Umbraco manejan automáticamente el enrutamiento
	/// siguiendo la convención: /Umbraco/Surface/{ControllerName}/{ActionName}
	/// </summary>
	public class ContactSurfaceController : SurfaceController
	{
		private readonly ILogger<ContactSurfaceController> _logger;

		public ContactSurfaceController(
			IUmbracoContextAccessor umbracoContextAccessor, 
			IUmbracoDatabaseFactory databaseFactory, 
			ServiceContext services, 
			AppCaches appCaches, 
			IProfilingLogger profilingLogger, 
			IPublishedUrlProvider publishedUrlProvider,
			ILogger<ContactSurfaceController> logger) 
			: base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
		{
			_logger = logger;
		}

		/// <summary>
		/// POST: Procesar el formulario de contacto
		/// </summary>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Submit(ContactFormModel model)
		{
			//_logger.LogInformation("=== ContactSurface POST Submit Called ===");
			//_logger.LogInformation($"ModelState.IsValid: {ModelState.IsValid}");
			//_logger.LogInformation($"Name: {model?.Name}");
			//_logger.LogInformation($"Email: {model?.Email}");

			// Si el modelo no es válido, retornamos la misma página con los errores
			if (!ModelState.IsValid)
			{
				_logger.LogError("ModelState is INVALID - Returning form with errors");
				foreach (var modelState in ModelState.Values)
				{
					foreach (var error in modelState.Errors)
					{
						_logger.LogError($"  Validation Error: {error.ErrorMessage}");
					}
				}
				return CurrentUmbracoPage();
			}

			// El formulario es válido
			//_logger.LogInformation($"✓ Form VALID - Processing contact from {model.Name} ({model.Email})");
			
			// TODO: Aquí iría la lógica para enviar email o guardar en BD
			// _logger.LogInformation($"Contact message: {model.Message}");
			
			// Establecer la bandera de éxito en TempData
			TempData["ContactSuccess"] = true;
			//_logger.LogInformation("✓ Contact processed successfully - Redirecting");
			
			// Redirigir a la página actual de Umbraco
			return RedirectToCurrentUmbracoPage();
		}
	}
}