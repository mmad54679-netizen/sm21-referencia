using System.Collections.Generic;
using UnityEngine;

public class WeatherStaticData : MonoBehaviour
{
	public class WeatherPattern
	{
		public int[] pattern;

		public WeatherPattern(int[] p)
		{
			throw null;
		}
	}

	public static int[] DEFAULT_COLD_N;

	public static int[] DEFAULT_MEDIUM_N;

	public static int[] DEFAULT_HOT_N;

	public static int[] DEFAULT_COLD_S;

	public static int[] DEFAULT_MEDIUM_S;

	public static int[] DEFAULT_HOT_S;

	public static Dictionary<string, WeatherPattern> WEATHER_PER_COUNTRY;

	public WeatherStaticData()
	{
		throw null;
	}

	static WeatherStaticData()
	{
		throw null;
	}
}
