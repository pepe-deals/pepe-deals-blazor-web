#nullable disable

using Dapper;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Herramientas.Extension
{
	public class ImportarEpic
	{
		public string Token { get; set; }
		public List<EpicLibreriaJuego> Juegos { get; set; }
	}

	public class EpicLibreriaJuego
	{
		[JsonPropertyName("appName")]
		public string AppName { get; set; }

		[JsonPropertyName("namespace")]
		public string Namespace { get; set; }

		[JsonPropertyName("catalogItemId")]
		public string CatalogItemId { get; set; }
	}


	[ApiController]
	[Route("api/epic")]
	public class EpicController : ControllerBase
	{
		[HttpPost("importar")]
		public async Task<IActionResult> Importar(ImportarEpic datos)
		{
			string token = datos.Token;
			byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
			
			string usuarioId = await Herramientas.Conexiones.Pepedeals.Select(async conexion =>
			{
				return await conexion.QueryFirstOrDefaultAsync<string>("SELECT usuarioId FROM extensionTokens WHERE hash = @hash", new { hash });
			});

			if (string.IsNullOrEmpty(usuarioId) == true || datos.Juegos?.Count is null or 0)
			{
				return BadRequest();
			}

			foreach (var juego in datos.Juegos)
			{
				await APIs.EpicGames.Juego.AñadirBaseDatos(juego.AppName, juego.Namespace, juego.CatalogItemId);
			}

			string textoIds = string.Join(",", datos.Juegos.Select(j => j.Namespace));

			await BaseDatos.Usuarios.Actualizar.Opcion("EpicGames", textoIds, usuarioId);
			await BaseDatos.Usuarios.Actualizar.Opcion("EpicGamesLastImport", DateTime.Now, usuarioId);

			return Ok();
		}
	}
}
