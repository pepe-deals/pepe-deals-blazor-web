using SkiaSharp;

namespace Herramientas
{
	public static class ImagenesOptimizador
	{
		private static readonly int[] Tamaños = { 48, 96, 256 };
		private static readonly string[] Sufijos = { "-sm", "-md", "-lg" };
		private static readonly string[] ExtensionesValidas = { ".webp", ".png", ".jpg", ".jpeg" };

		private static readonly SKSamplingOptions muestreo = new SKSamplingOptions(SKCubicResampler.CatmullRom);

		public static void GenerarImagenesResponsive(string rutaBaseDatos)
		{
			try
			{
				var carpetas = new[]
				{
					Path.Combine(rutaBaseDatos, "favicons"),
					Path.Combine(rutaBaseDatos, "imagenes", "bundles"),
					Path.Combine(rutaBaseDatos, "imagenes", "drm"),
					Path.Combine(rutaBaseDatos, "imagenes", "otros"),
					Path.Combine(rutaBaseDatos, "imagenes", "streaming"),
					Path.Combine(rutaBaseDatos, "imagenes", "suscripciones"),
					Path.Combine(rutaBaseDatos, "imagenes", "tiendas"),
					Path.Combine(rutaBaseDatos, "imagenes", "webs")
				};

				int imagenesProcesadas = 0;
				int imagenesYaOptimizadas = 0;

				foreach (var carpeta in carpetas)
				{
					if (Directory.Exists(carpeta) == false)
					{
						continue;
					}

					List<string>? archivos = Directory.GetFiles(carpeta).Where(f => ExtensionesValidas.Contains(Path.GetExtension(f).ToLower())).ToList();

					foreach (var archivo in archivos)
					{
						if (EsImagenRedimensionada(archivo) == true)
						{
							imagenesYaOptimizadas += 1;
							continue;
						}

						if (YaExistenVariantes(archivo) == true)
						{
							imagenesYaOptimizadas += 1;
							continue;
						}

						try
						{
							GenerarVariantes(archivo);
							imagenesProcesadas += 1;
						}
						catch
						{

						}
					}
				}

			}
			catch
			{

			}
		}

		private static bool EsImagenRedimensionada(string archivo)
		{
			var nombre = Path.GetFileNameWithoutExtension(archivo);
			return nombre.EndsWith("-sm") || nombre.EndsWith("-md") || nombre.EndsWith("-lg");
		}

		private static bool YaExistenVariantes(string archivo)
		{
			var directorio = Path.GetDirectoryName(archivo);
			var nombre = Path.GetFileNameWithoutExtension(archivo);

			var sm = Path.Combine(directorio!, $"{nombre}-sm.webp");
			var md = Path.Combine(directorio!, $"{nombre}-md.webp");
			var lg = Path.Combine(directorio!, $"{nombre}-lg.webp");

			bool existenTodas = File.Exists(sm) && File.Exists(md) && File.Exists(lg);

			return existenTodas;
		}

		private static void GenerarVariantes(string rutaOriginal)
		{
			using SKBitmap bitmap = SKBitmap.Decode(rutaOriginal);

			if (bitmap == null)
			{
				throw new InvalidOperationException("No se pudo decodificar la imagen: " + rutaOriginal);
			}

			using SKImage imagen = SKImage.FromBitmap(bitmap);

			var directorio = Path.GetDirectoryName(rutaOriginal);
			var nombre = Path.GetFileNameWithoutExtension(rutaOriginal);

			var origen = new SKRect(0, 0, bitmap.Width, bitmap.Height);

			for (int i = 0; i < Tamaños.Length; i++)
			{
				float escala = (float)Tamaños[i] / Math.Max(bitmap.Width, bitmap.Height);
				int ancho = Math.Max(1, (int)Math.Round(bitmap.Width * escala));
				int alto = Math.Max(1, (int)Math.Round(bitmap.Height * escala));

				using SKBitmap redimensionada = new SKBitmap(ancho, alto);
				using (SKCanvas canvas = new SKCanvas(redimensionada))
				{
					canvas.Clear(SKColors.Transparent);
					canvas.DrawImage(imagen, origen, new SKRect(0, 0, ancho, alto), muestreo);
				}

				var rutaNueva = Path.Combine(directorio!, $"{nombre}{Sufijos[i]}.webp");

				int calidad = Tamaños[i] switch
				{
					48 => 70,   // -sm: más compresión
					96 => 75,   // -md: medio
					256 => 85,  // -lg: mejor calidad
					_ => 80
				};

				using SKImage final = SKImage.FromBitmap(redimensionada);
				using SKData datos = final.Encode(SKEncodedImageFormat.Webp, calidad);

				File.WriteAllBytes(rutaNueva, datos.ToArray());
			}
		}
	}
}