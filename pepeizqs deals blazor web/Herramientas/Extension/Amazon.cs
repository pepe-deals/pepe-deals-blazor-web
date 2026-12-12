#nullable disable

using Dapper;
using Microsoft.AspNetCore.Mvc;
using pepeizqs_deals_web.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Herramientas.Extension
{
	public class ImportarAmazon
	{
		public string Token { get; set; }
		public List<AmazonLibreriaJuego> Juegos { get; set; }
	}

	public class AmazonLibreriaJuego
	{
		[JsonPropertyName("id")]
		public string Id { get; set; }

		[JsonPropertyName("title")]
		public string Nombre { get; set; }
	}

	[ApiController]
	[Route("api/amazon")]
	public class AmazonController : ControllerBase
	{
		[HttpPost("importar")]
		public async Task<IActionResult> Importar(ImportarAmazon datos)
		{
			if (string.IsNullOrEmpty(datos.Token) == true || datos.Juegos?.Count is null or 0)
			{
				return BadRequest();
			}

			byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(datos.Token));

			string usuarioId = await Herramientas.Conexiones.Pepedeals.Select(async conexion =>
			{
				return await conexion.QueryFirstOrDefaultAsync<string>("SELECT usuarioId FROM extensionTokens WHERE hash = @hash", new { hash });
			});

			if (string.IsNullOrEmpty(usuarioId) == true)
			{
				return BadRequest();
			}

			await global::BaseDatos.Plataformas.Buscar.Amazon(datos.Juegos);

			Usuario usuario = await global::BaseDatos.Usuarios.Buscar.OpcionesAmazon(usuarioId);

			if (usuario != null)
			{
				usuario.Id = usuarioId;
				usuario.AmazonGames = string.Join(",", datos.Juegos.Select(j => j.Id));
				usuario.AmazonLastImport = DateTime.Now;

				await global::BaseDatos.Usuarios.Actualizar.Amazon(usuario);
			}

			return Ok();
		}
	}
}