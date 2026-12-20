public static class IpsPermitidas
{
	//IPs de Daisycon
	private static readonly HashSet<string> ips = new()
	{
		"80.69.93.119", 
		"80.69.93.124", 
		"85.10.139.157", 
		"90.145.71.210",
		"93.119.12.215", 
		"93.119.12.253", 
		"149.210.191.29"
	};

	public static bool Es(string ip) => ips.Contains(ip);
}

public static class DominiosSospechosos
{
	public static readonly HashSet<string> dominios = new()
	{
		"aocr.org", 
		"binance.com",
		"ghost-rider.com",
		"heapr.com", 
		"iboogie.com", 
		"iconspedia.com", 
		"onelook.com", 
		"polycola.com"
	};
}

public static class PrefijosSospechosos
{
	public static readonly HashSet<string> prefijos = new()
	{
		"1.92.", 
		"101.43.",
		"101.67.",
		"104.",
		"111.119.",
		"112.65.",
		"113.4.",
		"113.44.",
		"114.119.",
		"116.204.",
		"117.34.",
		"119.8.",
		"119.12.",
		"119.13.",
		"121.37.",
		"124.156.",
		"129.146.",
		"129.153.",
		"132.226.",
		"137.131.",
		"140.206.",
		"141.148.",
		"144.24.",
		"145.223.",
		"149.232.",
		"150.40.",
		"150.109.",
		"152.70.",
		"159.138.",
		"161.120.",
		"161.153.",
		"166.88.",
		"170.",
		"172.56.",
		"173.233.",
		"180.153.",
		"185.242.",
		"188.34.",
		"189.",
		"190.92.",
		"192.42.",
		"2.31.",
		"20.83.",
		"213.209.",
		"221.8.",
		"222.141.",
		"23.21.",
		"3.210.",
		"3.212.",
		"3.230.",
		"3.69.",
		"3.86.",
		"32.193.",
		"34.",
		"35.206.",
		"43.",
		"44.",
		"45.",
		"46.250.",
		"47.82.",
		"49.232.",
		"51.91.",
		"52.54.",
		"52.204.",
		"54.",
		"61.84.",
		"79.106.",
		"88.249.",
		"93.123."
	};
}