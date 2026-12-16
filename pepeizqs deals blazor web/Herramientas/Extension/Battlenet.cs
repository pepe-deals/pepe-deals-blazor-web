#nullable disable

using Dapper;
using Microsoft.AspNetCore.Mvc;
using pepeizqs_deals_web.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Herramientas.Extension
{
	public class ImportarBattlenet
	{
		public string Token { get; set; }
		public List<BattlenetLibreriaJuego> Juegos { get; set; }
	}

	public class BattlenetLibreriaJuego
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("title")]
		public string Nombre { get; set; }
	}

	[ApiController]
	[Route("api/battlenet")]
	public class BattlenetController : ControllerBase
	{
		[HttpPost("importar")]
		public async Task<IActionResult> Importar(ImportarBattlenet datos)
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

			await BaseDatos.Plataformas.Buscar.Battlenet(datos.Juegos);

			Usuario usuario = await BaseDatos.Usuarios.Buscar.OpcionesBattlenet(usuarioId);

			if (usuario != null)
			{
				usuario.Id = usuarioId;
				usuario.BattlenetGames = string.Join(",", datos.Juegos.Select(j => j.Id));
				usuario.BattlenetLastImport = DateTime.Now;

				await BaseDatos.Usuarios.Actualizar.Battlenet(usuario);
			}

			return Ok();
		}
	}
}
