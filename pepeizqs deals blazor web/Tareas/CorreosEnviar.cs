#nullable disable

using Herramientas;
using Herramientas.Correos;
using System.Text.Json;

namespace Tareas
{
	public class CorreosEnviar : BackgroundService
	{
		private readonly ILogger<CorreosEnviar> _logger;
		private readonly IServiceScopeFactory _factoria;
		private readonly IDecompiladores _decompilador;
		private readonly IConfiguration _configuracion;

		public CorreosEnviar(ILogger<CorreosEnviar> logger, IServiceScopeFactory factory, IDecompiladores decompilador, IConfiguration configuracion)
		{
			_logger = logger;
			_factoria = factory;
			_decompilador = decompilador;
			_configuracion = configuracion;
		}

		protected override async Task ExecuteAsync(CancellationToken tokenParar)
		{
			using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(20));

			while (await timer.WaitForNextTickAsync(tokenParar))
			{
				string piscinaApp = _configuracion.GetValue<string>("PoolWeb:Contenido");
				string piscinaUsada = Environment.GetEnvironmentVariable("APP_POOL_ID", EnvironmentVariableTarget.Process);

				if (piscinaApp == piscinaUsada)
				{
					try
					{
						TimeSpan siguienteComprobacion = TimeSpan.FromMinutes(1);

						if (await BaseDatos.Admin.Buscar.TareaPosibleUsar("correosEnviar", siguienteComprobacion) == true)
						{
							await BaseDatos.Admin.Actualizar.TareaUso("correosEnviar", DateTime.Now);

							List<BaseDatos.CorreosEnviar.CorreoPendienteEnviar> pendientes = await BaseDatos.CorreosEnviar.Buscar.PendientesEnviar();

							if (pendientes?.Count > 0)
							{
								List<CorreoMinimoFinal> correosMinimosFinal = new List<CorreoMinimoFinal>();
								List<CorreoDeseadoBundleFinal> correosDeseadosBundleFinal = new List<CorreoDeseadoBundleFinal>();

								foreach (var pendiente in pendientes.ToList())
								{
									if (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimo)
									{
										if (correosMinimosFinal.Any(c => c.CorreoHacia == pendiente.CorreoHacia) == false)
										{
											CorreoMinimoFinal correoMinimoFinal = new CorreoMinimoFinal()
											{
												CorreoHacia = pendiente.CorreoHacia,
												Jsons = new List<CorreoMinimoJson>() { JsonSerializer.Deserialize<CorreoMinimoJson>(pendiente.Json) },
												HoraOriginal = pendiente.Fecha
											};

											correosMinimosFinal.Add(correoMinimoFinal);
										}
										else
										{
											correosMinimosFinal.Where(c => c.CorreoHacia == pendiente.CorreoHacia).FirstOrDefault().Jsons.Add(JsonSerializer.Deserialize<CorreoMinimoJson>(pendiente.Json));
										}
									}
									else if (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimos)
									{
										if (string.IsNullOrEmpty(pendiente.Json) == false)
										{
											if (correosMinimosFinal.Any(c => c.CorreoHacia == pendiente.CorreoHacia) == false)
											{
												CorreoMinimoFinal correoMinimoFinal = new CorreoMinimoFinal()
												{
													CorreoHacia = pendiente.CorreoHacia,
													Jsons = new List<CorreoMinimoJson>(),
													HoraOriginal = pendiente.Fecha
												};

												correoMinimoFinal.Jsons.AddRange(JsonSerializer.Deserialize<List<CorreoMinimoJson>>(pendiente.Json));
												correosMinimosFinal.Add(correoMinimoFinal);
											}
											else
											{
												correosMinimosFinal.Where(c => c.CorreoHacia == pendiente.CorreoHacia).FirstOrDefault().Jsons.AddRange(JsonSerializer.Deserialize<List<CorreoMinimoJson>>(pendiente.Json));
											}
										}
									}
									else if (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadoBundle)
									{
										if (correosDeseadosBundleFinal.Any(c => c.CorreoHacia == pendiente.CorreoHacia) == false)
										{
											CorreoDeseadoBundleFinal correoDeseadosBundleFinal = new CorreoDeseadoBundleFinal()
											{
												CorreoHacia = pendiente.CorreoHacia,
												Jsons = new List<CorreoDeseadoBundleJson>() { JsonSerializer.Deserialize<CorreoDeseadoBundleJson>(pendiente.Json) },
												HoraOriginal = pendiente.Fecha
											};

											correosDeseadosBundleFinal.Add(correoDeseadosBundleFinal);
										}
										else
										{
											correosDeseadosBundleFinal.Where(c => c.CorreoHacia == pendiente.CorreoHacia).FirstOrDefault().Jsons.Add(JsonSerializer.Deserialize<CorreoDeseadoBundleJson>(pendiente.Json));
										}
									}
									else if (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadosBundle)
									{
										if (string.IsNullOrEmpty(pendiente.Json) == false)
										{
											if (correosDeseadosBundleFinal.Any(c => c.CorreoHacia == pendiente.CorreoHacia) == false)
											{
												CorreoDeseadoBundleFinal correoDeseadoFinal = new CorreoDeseadoBundleFinal()
												{
													CorreoHacia = pendiente.CorreoHacia,
													Jsons = new List<CorreoDeseadoBundleJson>(),
													HoraOriginal = pendiente.Fecha
												};

												correoDeseadoFinal.Jsons.AddRange(JsonSerializer.Deserialize<List<CorreoDeseadoBundleJson>>(pendiente.Json));
												correosDeseadosBundleFinal.Add(correoDeseadoFinal);
											}
											else
											{
												correosDeseadosBundleFinal.Where(c => c.CorreoHacia == pendiente.CorreoHacia).FirstOrDefault().Jsons.AddRange(JsonSerializer.Deserialize<List<CorreoDeseadoBundleJson>>(pendiente.Json));
											}
										}
									}
									else
									{
										bool enviado = await Herramientas.Correos.Enviar.Ejecutar(_configuracion, pendiente.Html, pendiente.Titulo, pendiente.CorreoHacia);

										if (enviado == true)
										{
											await BaseDatos.CorreosEnviar.Borrar.Ejecutar(pendiente.Id);
										}
										else
										{
											continue;
										}
									}
								}

								#region Minimos Historicos

								foreach (var correoMinimoFinal in correosMinimosFinal)
								{
									if (correoMinimoFinal.Jsons.Count > 1)
									{
										await Herramientas.Correos.DeseadoMinimo.Nuevos(correoMinimoFinal.Jsons, correoMinimoFinal.CorreoHacia, correoMinimoFinal.HoraOriginal);

										foreach (var pendiente2 in pendientes.ToList())
										{
											if (pendiente2.CorreoHacia == correoMinimoFinal.CorreoHacia && (pendiente2.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimo || pendiente2.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimos))
											{
												await BaseDatos.CorreosEnviar.Borrar.Ejecutar(pendiente2.Id);
											}
										}
									}
								}

								pendientes = await BaseDatos.CorreosEnviar.Buscar.PendientesEnviar();

								foreach (var pendiente in pendientes.ToList())
								{
									if (pendiente.Fecha.AddMinutes(15) < DateTime.Now && (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimo || pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.Minimos))
									{
										bool enviado = await Herramientas.Correos.Enviar.Ejecutar(_configuracion, pendiente.Html, pendiente.Titulo, pendiente.CorreoHacia);

										if (enviado == true)
										{
											await BaseDatos.CorreosEnviar.Borrar.Ejecutar(pendiente.Id);
										}
										else
										{
											continue;
										}
									}
								}

								#endregion

								#region Deseados Bundle 

								foreach (var correoDeseadoBundle in correosDeseadosBundleFinal)
								{
									if (correoDeseadoBundle.Jsons.Count > 1)
									{
										await Herramientas.Correos.DeseadoBundle.Nuevos(correoDeseadoBundle.Jsons, correoDeseadoBundle.CorreoHacia, correoDeseadoBundle.HoraOriginal);

										foreach (var pendiente2 in pendientes.ToList())
										{
											if (pendiente2.CorreoHacia == correoDeseadoBundle.CorreoHacia && (pendiente2.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadoBundle || pendiente2.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadosBundle))
											{
												await BaseDatos.CorreosEnviar.Borrar.Ejecutar(pendiente2.Id);
											}
										}
									}
								}

								pendientes = await BaseDatos.CorreosEnviar.Buscar.PendientesEnviar();

								foreach (var pendiente in pendientes.ToList())
								{
									if (pendiente.Fecha.AddMinutes(5) < DateTime.Now && (pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadoBundle || pendiente.Tipo == BaseDatos.CorreosEnviar.CorreoPendienteTipo.DeseadosBundle))
									{
										bool enviado = await Herramientas.Correos.Enviar.Ejecutar(_configuracion, pendiente.Html, pendiente.Titulo, pendiente.CorreoHacia);

										if (enviado == true)
										{
											await BaseDatos.CorreosEnviar.Borrar.Ejecutar(pendiente.Id);
										}
										else
										{
											continue;
										}
									}
								}

								#endregion
							}
						}
					}
					catch (Exception ex)
					{
						BaseDatos.Errores.Insertar.Mensaje("Tarea - Correos Enviar", ex);
					}
				}
			}
		}

		public override async Task StopAsync(CancellationToken stoppingToken)
		{
			await base.StopAsync(stoppingToken);
		}
	}

	public class CorreoMinimoFinal
	{
		public List<CorreoMinimoJson> Jsons { get; set; }
		public string CorreoHacia { get; set; }
		public DateTime HoraOriginal { get; set; }
	}

	public class CorreoDeseadoBundleFinal
	{
		public List<CorreoDeseadoBundleJson> Jsons { get; set; }
		public string CorreoHacia { get; set; }
		public DateTime HoraOriginal { get; set; }
	}
}
