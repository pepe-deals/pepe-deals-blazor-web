#nullable disable

using Dapper;
using Microsoft.AspNetCore.Mvc;
using pepeizqs_deals_web.Data;
using System.Security.Cryptography;
using System.Text;

namespace Herramientas.Extension
{
	public class ImportarEA
	{
		public string Token { get; set; }
		public List<AmazonLibreriaJuego> Juegos { get; set; }
	}

	[ApiController]
	[Route("api/ea")]
	public class EAController : ControllerBase
	{
		[HttpPost("importar")]
		public async Task<IActionResult> Importar(ImportarEA datos)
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

			await BaseDatos.Plataformas.Buscar.EA(datos.Juegos);

			Usuario usuario = await BaseDatos.Usuarios.Buscar.OpcionesEA(usuarioId);

			if (usuario != null)
			{
				usuario.Id = usuarioId;
				usuario.EaGames = string.Join(",", datos.Juegos.Select(j => j.Id));
				usuario.EaLastImport = DateTime.Now;

				await BaseDatos.Usuarios.Actualizar.EA(usuario);
			}

			return Ok();
		}
	}
}
