#nullable disable

using SkiaSharp;
using System.Security.Cryptography;
using System.Text;

namespace Herramientas.Ficheros
{
	public static class Imagenes
	{
		public static string ServidorExterno(string enlace, int ancho = 0, int alto = 0)
		{
			if (string.IsNullOrEmpty(enlace) == false)
			{
				if (enlace.Contains("https://pepe.deals") == true)
				{
					enlace = enlace.Replace("https://pepe.deals", null);
				}

				//bool añadirServidor = true;

				//if (enlace.Contains("https://hb.imgix.net/") == true)
				//{
				//	añadirServidor = false;
				//}
				//else if (enlace.Contains("https://i.imgur.com/") == true)
				//{
				//	añadirServidor = false;
				//}
    //            else if (enlace.Contains("https://media.greenmangamingbundles.com/") == true)
    //            {
    //                añadirServidor = false;
    //            }

    //            if (añadirServidor == true)
				//{
				//	//enlace = "https://wsrv.nl/?n=-1&output=webp&url=" + enlace;

				//	//if (ancho > 0 && alto > 0)
				//	//{
				//	//	enlace = enlace + "&w=" + ancho + "&h=" + alto + "&dpr=2";
				//	//}
				//}
			}

			return enlace;
		}
	}

	public static class Constructor
	{
		public enum LayoutModo
		{
			Vertical,
			Horizontal
		}

		public enum ImagenModo
		{
			Juego,
			Bundle,
			Web
		}

		private static readonly SKSamplingOptions muestreo = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);

		// Equivalente a: border: 1px solid rgba(255,255,255,.2)
		private const float bordeGrosor = 1f;
		private static readonly SKColor bordeColor = new SKColor(255, 255, 255, 51);
		private static void DibujarConBorde(SKCanvas canvas, SKBitmap bitmap, SKRect destino)
		{
			using SKImage imagenSk = SKImage.FromBitmap(bitmap);
			canvas.DrawImage(imagenSk, destino, muestreo);

			using SKPaint pincel = new SKPaint
			{
				Style = SKPaintStyle.Stroke,
				StrokeWidth = bordeGrosor,
				Color = bordeColor,
				IsAntialias = false
			};

			// El trazo se centra en la línea, así que se mete medio píxel hacia dentro para que el borde quede dentro de la imagen, como en CSS
			SKRect interior = SKRect.Inflate(destino, -bordeGrosor / 2f, -bordeGrosor / 2f);
			canvas.DrawRect(interior, pincel);
		}


		public static async Task<CombinarImagenResultado> Imagen(List<string> imagenesEnlaces, string encabezadoEnlace = null, ImagenModo modoImagen = ImagenModo.Juego)
		{
			LayoutModo modo = LayoutModo.Vertical;

			if (imagenesEnlaces?.Count <= 3)
			{
				modo = LayoutModo.Horizontal;
			}

			if (modoImagen == ImagenModo.Bundle || modoImagen == ImagenModo.Web)
			{
				modo = LayoutModo.Vertical;
			}

			SKBitmap encabezadoImagen = null;
			List<SKBitmap> imagenes = new List<SKBitmap>();

			try
			{
				int encabezadoAncho = 0;
				int encabezadoAltura = 0;
				int encabezadoPadding = 40;
				int encabezadoAlturaMaxima = 150;
				int encabezadoAnchoMaximo = 250;
				int separadorAltura = 2;
				int separadorAncho = 2;

				if (modoImagen == ImagenModo.Bundle)
				{
					encabezadoAlturaMaxima = 75;
					encabezadoAnchoMaximo = 150;
					separadorAltura = 0;
					separadorAncho = 0;
				}
				else if (modoImagen == ImagenModo.Web)
				{
					encabezadoAlturaMaxima = 120;
					encabezadoAnchoMaximo = 120;
					separadorAltura = 0;
					separadorAncho = 0;
				}

				if (string.IsNullOrEmpty(encabezadoEnlace) == false)
				{
					try
					{
						encabezadoImagen = await CargarImagen(encabezadoEnlace);

						if (modo == LayoutModo.Vertical)
						{
							int finalEncabezadoAltura = Math.Min(encabezadoImagen.Height, encabezadoAlturaMaxima);
							int paddingExtra = modoImagen == ImagenModo.Bundle || modoImagen == ImagenModo.Web ? (int)(encabezadoPadding * 1.25) : encabezadoPadding * 2;
							encabezadoAltura = finalEncabezadoAltura + paddingExtra + separadorAltura;
						}
						else
						{
							int finalEncabezadoAncho = Math.Min(encabezadoImagen.Width, encabezadoAnchoMaximo);
							encabezadoAncho = finalEncabezadoAncho + (encabezadoPadding * 2) + separadorAncho;
						}
					}
					catch (Exception ex)
					{
						global::BaseDatos.Errores.Insertar.Mensaje("Error descarga imagen de encabezado", ex.Message);

						return new CombinarImagenResultado
						{
							Exito = false,
							ErrorMensaje = $"Error al descargar imagen de encabezado: {ex.Message}",
							RequestMalo = true
						};
					}
				}

				foreach (string imagenEnlace in imagenesEnlaces)
				{
					try
					{
						imagenes.Add(await CargarImagen(imagenEnlace));
					}
					catch (Exception ex)
					{
						global::BaseDatos.Errores.Insertar.Mensaje("Error descarga imagen", ex.Message);

						return new CombinarImagenResultado
						{
							Exito = false,
							ErrorMensaje = $"Error al descargar imagen de {imagenEnlace}: {ex.Message}",
							RequestMalo = true
						};
					}
				}

				if (imagenes.Count == 0)
				{
					return new CombinarImagenResultado
					{
						Exito = false,
						ErrorMensaje = "No se pudieron descargar las imágenes",
						RequestMalo = true
					};
				}

				int imagenAncho = 300;
				int imagenAltura = 440;
				int padding = 30;
				int columnasPorFila = 4;

				if (modoImagen == ImagenModo.Bundle)
				{
					imagenAncho = 720;
					imagenAltura = 405;
					columnasPorFila = 1;
				}
				else if (modoImagen == ImagenModo.Web)
				{
					imagenAncho = 800;
					imagenAltura = 400;
					columnasPorFila = 1;
				}

				// Con más de 5 imágenes (modo Juego, vertical) la primera va grande a la izquierda y el resto en un grid a su derecha
				bool destacada = modo == LayoutModo.Vertical && modoImagen == ImagenModo.Juego && imagenes.Count > 5;
				int destacadaAncho = 0;
				int destacadaAltura = 0;

				int actualesColumnas = modo == LayoutModo.Horizontal ? Math.Min(imagenes.Count, columnasPorFila) : columnasPorFila;
				int imagenesGrid = destacada ? imagenes.Count - 1 : imagenes.Count;
				int filas = (int)Math.Ceiling((double)imagenesGrid / actualesColumnas);
				int gridAncho = (imagenAncho * actualesColumnas) + (padding * (actualesColumnas + 1));
				int gridAltura = (imagenAltura * filas) + (padding * (filas + 1));

				if (destacada == true)
				{
					// La destacada ocupa la misma altura que el grid de la derecha, manteniendo la proporción de las demás
					destacadaAltura = gridAltura - (padding * 2);
					destacadaAncho = (int)Math.Round(destacadaAltura * (double)imagenAncho / imagenAltura);
					gridAncho += destacadaAncho + padding;
				}

				int totalAncho = modo == LayoutModo.Vertical ? gridAncho : gridAncho + encabezadoAncho;
				int totalAltura = modo == LayoutModo.Vertical ? gridAltura + encabezadoAltura : gridAltura;

				using SKBitmap imagenCombinada = new SKBitmap(totalAncho, totalAltura);
				using SKCanvas canvas = new SKCanvas(imagenCombinada);

				// El degradado original usaba el mismo color de inicio y de fin (#002033), así que es un fondo plano
				canvas.Clear(new SKColor(0, 32, 51, 255));

				if (encabezadoImagen != null)
				{
					if (modo == LayoutModo.Vertical)
					{
						ProcesarEncabezadoVertical(canvas, encabezadoImagen, totalAncho, encabezadoPadding, encabezadoAlturaMaxima);
					}
					else
					{
						ProcesarEncabezadoHorizontal(canvas, encabezadoImagen, gridAltura, encabezadoPadding, encabezadoAnchoMaximo);
					}
				}

				int gridArranqueX = modo == LayoutModo.Horizontal ? encabezadoAncho : 0;
				int gridArranqueY = modo == LayoutModo.Vertical ? encabezadoAltura : 0;

				int xPosicion = gridArranqueX + padding;
				int yPosicion = gridArranqueY + padding;
				int primeraGrid = 0;

				if (destacada == true)
				{
					DibujarConBorde(canvas, imagenes[0], new SKRect(xPosicion, yPosicion, xPosicion + destacadaAncho, yPosicion + destacadaAltura));

					xPosicion += destacadaAncho + padding;
					primeraGrid = 1;
				}

				int xInicioGrid = xPosicion;

				for (int i = primeraGrid; i < imagenes.Count; i++)
				{
					DibujarConBorde(canvas, imagenes[i], new SKRect(xPosicion, yPosicion, xPosicion + imagenAncho, yPosicion + imagenAltura));

					xPosicion += imagenAncho + padding;

					if ((i - primeraGrid + 1) % actualesColumnas == 0)
					{
						xPosicion = xInicioGrid;
						yPosicion += imagenAltura + padding;
					}
				}

				string nombreFichero = $"{Guid.NewGuid()}.jpeg";
				string rutaDirectorio = Path.Combine(AppContext.BaseDirectory, "imagenes", "noticias");

				if (Directory.Exists(rutaDirectorio) == false)
				{
					Directory.CreateDirectory(rutaDirectorio);
				}

				string rutaFichero = Path.Combine(rutaDirectorio, nombreFichero);

				try
				{
					canvas.Flush();

					using SKImage imagenFinal = SKImage.FromBitmap(imagenCombinada);
					using SKData datos = imagenFinal.Encode(SKEncodedImageFormat.Jpeg, 85);

					await File.WriteAllBytesAsync(rutaFichero, datos.ToArray());

					string nombreFicheroWebp = Path.ChangeExtension(nombreFichero, ".webp");
					using SKData datosWebp = imagenFinal.Encode(SKEncodedImageFormat.Webp, 80);

					await File.WriteAllBytesAsync(Path.Combine(rutaDirectorio, nombreFicheroWebp), datosWebp.ToArray());

					return new CombinarImagenResultado
					{
						Exito = true,
						DirectorioFichero = $"/imagenes/noticias/{nombreFichero}"
					};
				}
				catch (Exception ex)
				{
					BaseDatos.Errores.Insertar.Mensaje("Error guardar imagen", ex.Message);

					return new CombinarImagenResultado
					{
						Exito = false,
						ErrorMensaje = $"Error al guardar la imagen: {ex.Message}",
						RequestMalo = false
					};
				}
			}
			catch (Exception ex)
			{
				global::BaseDatos.Errores.Insertar.Mensaje("Error combinar imagenes", ex.Message);

				return new CombinarImagenResultado
				{
					Exito = false,
					ErrorMensaje = $"Error al combinar imágenes: {ex.Message}",
					RequestMalo = false
				};
			}
			finally
			{
				encabezadoImagen?.Dispose();

				foreach (SKBitmap img in imagenes)
				{
					img.Dispose();
				}
			}
		}

		private static readonly HttpClient clienteImagenes = CrearCliente();

		private static HttpClient CrearCliente()
		{
			var cliente = new HttpClient(new HttpClientHandler
			{
				AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate | System.Net.DecompressionMethods.Brotli
			});
			cliente.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:157.0) Gecko/20100101 Firefox/157.0");
			cliente.DefaultRequestHeaders.Accept.ParseAdd("image/webp,image/png,image/jpeg,image/gif;q=0.9");
			return cliente;
		}

		public static class PeticionInterna
		{
			public static string Clave { get; set; }

			public static bool Es(HttpContext contexto)
			{
				string recibida = contexto.Request.Headers["X-Interno"].ToString();

				if (string.IsNullOrEmpty(Clave) == true || string.IsNullOrEmpty(recibida) == true)
				{
					return false;
				}

				return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(recibida), Encoding.UTF8.GetBytes(Clave));
			}
		}

		public static async Task<SKBitmap> CargarImagen(string enlace)
		{
			string relativa = enlace;

			if (relativa.StartsWith("https://pepe.deals") == true)
			{
				relativa = relativa.Substring("https://pepe.deals".Length);
			}

			if (relativa.StartsWith("/imagenes/") == true && relativa.Contains("..") == false)
			{
				string rutaRelativa = relativa.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

				foreach (string baseRuta in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
				{
					string ruta = Path.Combine(baseRuta, rutaRelativa);

					if (File.Exists(ruta) == true)
					{
						SKBitmap local = SKBitmap.Decode(ruta);

						if (local == null)
						{
							throw new InvalidOperationException("No se pudo decodificar la imagen: " + ruta);
						}

						return local;
					}
				}
			}

			if (Uri.TryCreate(enlace, UriKind.Absolute, out Uri absoluta) == false)
			{
				absoluta = new Uri(new Uri("https://pepe.deals"), enlace);
			}

			using var peticion = new HttpRequestMessage(HttpMethod.Get, absoluta);

			if (absoluta.Host == "pepe.deals")
			{
				peticion.Headers.Add("X-Interno", PeticionInterna.Clave);
			}

			using var respuesta = await clienteImagenes.SendAsync(peticion);
			respuesta.EnsureSuccessStatusCode();

			byte[] bytes = await respuesta.Content.ReadAsByteArrayAsync();
			SKBitmap remota = SKBitmap.Decode(bytes);

			if (remota == null)
			{
				throw new InvalidOperationException("No se pudo decodificar la imagen: " + enlace);
			}

			return remota;
		}

		private static void ProcesarEncabezadoVertical(SKCanvas canvas, SKBitmap encabezadoImagen, int totalAncho, int padding, int alturaMaxima)
		{
			int encabezadoMaximoAncho = totalAncho - (padding * 2);
			double ratio = (double)encabezadoImagen.Width / encabezadoImagen.Height;

			int nuevoEncabezadoAncho = encabezadoMaximoAncho;
			int nuevoEncabezadoAltura = (int)(encabezadoMaximoAncho / ratio);

			if (nuevoEncabezadoAltura > alturaMaxima)
			{
				nuevoEncabezadoAltura = alturaMaxima;
				nuevoEncabezadoAncho = (int)(alturaMaxima * ratio);
			}

			int offsetX = (totalAncho - nuevoEncabezadoAncho) / 2;
			int offsetY = padding;

			using SKImage imagenSk = SKImage.FromBitmap(encabezadoImagen);
			canvas.DrawImage(imagenSk, new SKRect(offsetX, offsetY, offsetX + nuevoEncabezadoAncho, offsetY + nuevoEncabezadoAltura), muestreo);
		}

		private static void ProcesarEncabezadoHorizontal(SKCanvas canvas, SKBitmap encabezadoImagen, int gridAltura, int padding, int anchoMaximo)
		{
			int encabezadoMaximaAltura = gridAltura - (padding * 2);
			double ratio = (double)encabezadoImagen.Width / encabezadoImagen.Height;

			int nuevoEncabezadoAncho = (int)(encabezadoMaximaAltura * ratio);
			int nuevoEncabezadoAltura = encabezadoMaximaAltura;

			if (nuevoEncabezadoAncho > anchoMaximo)
			{
				nuevoEncabezadoAncho = anchoMaximo;
				nuevoEncabezadoAltura = (int)(anchoMaximo / ratio);
			}

			int offsetX = padding;
			int offsetY = (gridAltura - nuevoEncabezadoAltura) / 2;

			using SKImage imagenSk = SKImage.FromBitmap(encabezadoImagen);
			canvas.DrawImage(imagenSk, new SKRect(offsetX, offsetY, offsetX + nuevoEncabezadoAncho, offsetY + nuevoEncabezadoAltura), muestreo);
		}
	}

	public class CombinarImagenResultado
	{
		public bool Exito { get; set; }
		public string ErrorMensaje { get; set; } = string.Empty;
		public bool RequestMalo { get; set; }
		public string DirectorioFichero { get; set; }
	}
}
