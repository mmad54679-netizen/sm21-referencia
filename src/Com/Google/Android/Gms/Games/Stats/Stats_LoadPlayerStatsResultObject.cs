using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats;

public class Stats_LoadPlayerStatsResultObject : JavaObjWrapper, Stats_LoadPlayerStatsResult, Result
{
	private const string CLASS_NAME = "com/google/android/gms/games/stats/Stats$LoadPlayerStatsResult";

	public Stats_LoadPlayerStatsResultObject(IntPtr ptr)
	{
		throw null;
	}

	public PlayerStats getPlayerStats()
	{
		throw null;
	}

	public Status getStatus()
	{
		throw null;
	}
}
