#nullable disable

namespace Herramientas
{
	public static class Bots
	{
		public static List<string> botsUserAgents = [
			"360Spider",
			"AhrefsBot",
			"Amazonbot",
			"Amzon-SearchBot",
			"Applebot",
			"Applebot-Extended",
			"archive.org_bot",
			"ArchiveBot",
			"Baidu",
			"Baiduspider",
			"Barkrowler",
			"Bingbot",
			"BingPreview",
			"Bytespider",
			"CCBot",
			"Chrome-Lighthouse",
			"claudebot",
			"CloudFlare",
			"crawl",
			"DataForSeoBot",
			"Discordbot",
			"DotBot",
			"DuckAssistBot",
			"DuckDuckBot",
			"Ecosia",
			"Exabot",
			"facebook",
			"feedburner",
			"fetcher",
			"Feedfetcher-Google",
			"Feedly",
			"FlipboardBot",
			"Go-http-client",
			"Googlebot",
			"Googlebot-Mobile",
			"Google-Extended",
			"Google-Safety",
			"GoogleAssociationService",
			"Google StoreBot",
			"Google Web Preview",
			"heritrix",
			"ia_archiver",
			"Lighthouse",
			"link",
			"meta-externalagent",
			"meta-webindexer",
			"MJ12bot",
			"MojeekBot",
			"nbot",
			"OpenWebSearchBot",
			"Owler",
			"PerplexityBot",
			"Perplexity-User",
			"PetalBot",
			"Qwantify",
			"Reflectionbot",
			"redditbot",
			"Scrapy",
			"SERankingBacklinksBot",
			"SeznamBot",
			"SemrushBot",
			"sift",
			"Sleepbot",
			"Slurp",
			"Sogou web spider",
			"Sogou+web+spider",
			"spider",
			"TelegramBot",
			"TikTokSpider",
			"Twitterbot",
			"Valve Client",
			"Valve Steam",
			"Yandex",
			"YandexBot",
			"Yeti",
			"zoominfobot"
		];

		public static bool UserAgentEsBot(string userAgent)
		{
			if (string.IsNullOrEmpty(userAgent) == false)
			{
				foreach (var bot in botsUserAgents)
				{
					if (userAgent.ToLower().Contains(bot.ToLower()) == true)
					{
						return true;
					}
				}
			}
			else
			{
				return true;
			}

			return false;
		}
	}
}
