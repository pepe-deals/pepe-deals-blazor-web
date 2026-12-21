using Microsoft.AspNetCore.Mvc;
using Noticias;

namespace Herramientas.Extension
{
	[ApiController]
	[Route("api/extension/noticias")]
	public class NoticiasController : ControllerBase
	{
		[HttpGet]
		public async Task<IActionResult> Get([FromQuery] string idioma = "en")
		{
			List<Noticia> noticias = await BaseDatos.Noticias.Buscar.Actuales(null, 1);

			if (noticias == null)
			{
				return StatusCode(StatusCodes.Status500InternalServerError);
			}

			bool español = string.Equals(idioma, "es", StringComparison.OrdinalIgnoreCase);

			var resultado = noticias.Take(5).Select(n => new
			{
				id = n.Id,
				titulo = español ? n.TituloEs : n.TituloEn,
				enlace = n.Enlace
			});

			return Ok(resultado);
		}
	}
}
