#nullable disable

using Herramientas;
using HtmlAgilityPack;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace APIs.Humble
{
	public static class Bundle
	{
		public static Bundles2.Bundle Generar()
		{
			Bundles2.Bundle bundle = new Bundles2.Bundle()
			{
				BundleTipo = Bundles2.BundleTipo.HumbleBundle,
				Tienda = "Humble Bundle",
				ImagenTienda = "/imagenes/bundles/humblebundle_300x80.webp",
				ImagenIcono = "/imagenes/tiendas/humblestore_icono.webp",
				EnlaceBase = "humblebundle.com",
				Pick = false,
				ImagenesExtra = new List<string> { "/imagenes/bundles/humble_logo1.webp", "/imagenes/bundles/humble_logo2.webp" }
			};

			DateTime fechaEmpieza = DateTime.Now;
			fechaEmpieza = new DateTime(fechaEmpieza.Year, fechaEmpieza.Month, fechaEmpieza.Day, DateTime.Now.Hour, 0, 0);

			bundle.FechaEmpieza = fechaEmpieza;

			DateTime fechaTermina = DateTime.Now;
			fechaTermina = fechaTermina.AddDays(22);
			fechaTermina = new DateTime(fechaTermina.Year, fechaTermina.Month, fechaTermina.Day, 6, 0, 0);

			bundle.FechaTermina = fechaTermina;

			return bundle;
		}

		public static string Referido(string enlace)
		{
			return Tienda.Referido(enlace);
		}

		public static async Task<Bundles2.Bundle> ExtraerDatos(Bundles2.Bundle bundle)
		{
            if (bundle.Enlace != "https://www.humblebundle.com/")
            {
				string html = await Decompiladores.Estandar(bundle.Enlace);

				if (string.IsNullOrEmpty(html) == false)
				{
					HtmlDocument doc = new HtmlDocument();
					doc.LoadHtml(html);

					bundle.Nombre = WebUtility.HtmlDecode(doc.DocumentNode.SelectSingleNode("//h1")?.InnerText.Trim());

					string imagen = doc.DocumentNode.SelectSingleNode("//meta[@property='og:image']")?.GetAttributeValue("content", "");

					bundle.Imagen = imagen;
					bundle.ImagenNoticia = imagen;

					string json = html.Replace("\\\"", "\"");

					MatchCollection tiers = Regex.Matches(json, @"""price"":\{""amount"":([\d.]+),""currencyCode"":""([A-Z]{3})""\},""totalMsrpValue""");

					List<Bundles2.BundleTier> tiers2 = tiers
						.Select(tier => decimal.Parse(tier.Groups[1].Value, CultureInfo.InvariantCulture))
						.Distinct().OrderBy(precio => precio)
						.Select((precio, indice) => new Bundles2.BundleTier
						{
							Posicion = indice + 1,
							Precio = precio.ToString("0.00", CultureInfo.InvariantCulture)
						}).ToList();

					bundle.Tiers = tiers2;

					if (bundle.Tiers.Count == 0)
					{
						Bundles2.BundleTier tierNuevo = new Bundles2.BundleTier
						{
							Posicion = 1,
							Precio = "0.00"
						};

						bundle.Tiers.Add(tierNuevo);
					}
				}
			}

			return bundle;
		}
	}
}
