#nullable disable

using Dapper;

namespace BaseDatos.Plataformas
{
	public static class Buscar
	{
		public static async Task InsertarPlataforma(string id, string nombre, string campoJuego, string tablaTemporal, string tablaDescartes)
		{
			try
			{
				string sqlExisteJuego = $"SELECT 1 FROM juegos WHERE {campoJuego} = @id";

				bool yaPuesto = await Herramientas.Conexiones.Pepedeals.Select(async conexion =>
				{
					return await conexion.ExecuteScalarAsync<int?>(sqlExisteJuego, new { id }) != null;
				});

				if (yaPuesto == true)
				{
					return;
				}

				string sqlExisteTemporal = $"SELECT 1 FROM {tablaTemporal} WHERE id = @id";

				bool yaTemporal = await Herramientas.Conexiones.Pepedeals.Select(async conexion =>
				{
					return await conexion.ExecuteScalarAsync<int?>(sqlExisteTemporal, new { id }) != null;
				});

				if (yaTemporal == true)
				{
					return;
				}

				string sqlExisteDescartado = $"SELECT 1 FROM {tablaDescartes} WHERE id = @id";

				bool yaDescartado = await Herramientas.Conexiones.Pepedeals.Select(async conexion =>
				{
					return await conexion.ExecuteScalarAsync<int?>(sqlExisteDescartado, new { id }) != null;
				});

				if (yaDescartado == true)
				{
					return;
				}

				string sqlInsertar = null;

				if (string.IsNullOrEmpty(nombre) == true)
				{
					sqlInsertar = $"INSERT INTO {tablaTemporal} (id) VALUES (@id)";
				}
				else
				{
					sqlInsertar = $"INSERT INTO {tablaTemporal} (id, nombre) VALUES (@id, @nombre)";
				}

				await Herramientas.Conexiones.Pepedeals.RestoOperaciones(async (conexion, sentencia) =>
				{
					return await conexion.ExecuteAsync(sqlInsertar, new { id, nombre }, transaction: sentencia);
				});
			}
			catch (Exception ex)
			{
				BaseDatos.Errores.Insertar.Mensaje("Insertar Plataforma", ex);
			}
		}

		public static async Task Amazon(string id, string nombre = null)
		{
			await InsertarPlataforma(
				id,
				nombre,
				campoJuego: "idAmazon",
				tablaTemporal: "temporalamazonjuegos",
				tablaDescartes: "amazonDescartes"
			);
		}

		public static async Task Amazon(List<Herramientas.Extension.AmazonLibreriaJuego> juegos)
		{
			try
			{
				string json = System.Text.Json.JsonSerializer.Serialize(juegos);

				string sql = @"
					INSERT INTO temporalamazonjuegos (id, nombre)
					SELECT n.id, MAX(n.nombre)
					FROM OPENJSON(@json) WITH (id nvarchar(256) '$.id', nombre nvarchar(max) '$.title') AS n
					WHERE n.id IS NOT NULL
						AND NOT EXISTS (SELECT 1 FROM juegos j WHERE j.idAmazon = n.id)
						AND NOT EXISTS (SELECT 1 FROM temporalamazonjuegos t WHERE t.id = n.id)
						AND NOT EXISTS (SELECT 1 FROM amazonDescartes d WHERE d.id = n.id)
					GROUP BY n.id";

				await Herramientas.Conexiones.Pepedeals.RestoOperaciones(async (conexion, sentencia) =>
				{
					return await conexion.ExecuteAsync(sql, new { json }, transaction: sentencia);
				});
			}
			catch (Exception ex)
			{
				BaseDatos.Errores.Insertar.Mensaje("Insertar Plataforma Amazon", ex);
			}
		}

		public static async Task Epic(string id, string nombre)
		{
			await InsertarPlataforma(
				id,
				nombre,
				campoJuego: "exeEpic",
				tablaTemporal: "temporalepicjuegos",
				tablaDescartes: "epicDescartes"
			);
		}

		public static async Task Ubisoft(string id, string nombre)
		{
			await InsertarPlataforma(
				id,
				nombre,
				campoJuego: "exeUbisoft",
				tablaTemporal: "temporalubisoftjuegos",
				tablaDescartes: "ubisoftDescartes"
			);
		}

		public static async Task EA(string id, string nombre)
		{
			await InsertarPlataforma(
				id,
				nombre,
				campoJuego: "exeEA",
				tablaTemporal: "temporaleajuegos",
				tablaDescartes: "eaDescartes"
			);
		}

		public static async Task EA(List<Herramientas.Extension.AmazonLibreriaJuego> juegos)
		{
			try
			{
				string json = System.Text.Json.JsonSerializer.Serialize(juegos);

				string sql = @"
					INSERT INTO temporaleajuegos (id, nombre)
					SELECT n.id, MAX(n.nombre)
					FROM OPENJSON(@json) WITH (id nvarchar(256) '$.id', nombre nvarchar(max) '$.title') AS n
					WHERE n.id IS NOT NULL
						AND NOT EXISTS (SELECT 1 FROM juegos j WHERE j.exeEA = n.id)
						AND NOT EXISTS (SELECT 1 FROM temporaleajuegos t WHERE t.id = n.id)
						AND NOT EXISTS (SELECT 1 FROM eaDescartes d WHERE d.id = n.id)
					GROUP BY n.id";

				await Herramientas.Conexiones.Pepedeals.RestoOperaciones(async (conexion, sentencia) =>
				{
					return await conexion.ExecuteAsync(sql, new { json }, transaction: sentencia);
				});
			}
			catch (Exception ex)
			{
				BaseDatos.Errores.Insertar.Mensaje("Insertar Plataforma EA", ex);
			}
		}

		public static async Task Battlenet(List<Herramientas.Extension.BattlenetLibreriaJuego> juegos)
		{
			try
			{
				string json = System.Text.Json.JsonSerializer.Serialize(juegos);

				string sql = @"
					INSERT INTO temporalbattlenetjuegos (id, nombre)
					SELECT n.id, MAX(n.nombre)
					FROM OPENJSON(@json) WITH (id nvarchar(256) '$.id', nombre nvarchar(max) '$.title') AS n
					WHERE n.id IS NOT NULL
						AND NOT EXISTS (SELECT 1 FROM juegos j WHERE j.idBattlenet = n.id)
						AND NOT EXISTS (SELECT 1 FROM temporalbattlenetjuegos t WHERE t.id = n.id)
						AND NOT EXISTS (SELECT 1 FROM battlenetDescartes d WHERE d.id = n.id)
					GROUP BY n.id";

				await Herramientas.Conexiones.Pepedeals.RestoOperaciones(async (conexion, sentencia) =>
				{
					return await conexion.ExecuteAsync(sql, new { json }, transaction: sentencia);
				});
			}
			catch (Exception ex)
			{
				BaseDatos.Errores.Insertar.Mensaje("Insertar Plataforma Battle.net", ex);
			}
		}
	}
}
