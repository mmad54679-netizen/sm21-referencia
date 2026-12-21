using System;
using Com.Google.Android.Gms.Common.Api;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats;

public class StatsObject : JavaObjWrapper, Stats
{
	private const string CLASS_NAME = "com/google/android/gms/games/stats/Stats";

	public StatsObject(IntPtr ptr)
	{
		throw null;
	}

	public PendingResult<Stats_LoadPlayerStatsResultObject> loadPlayerStats(GoogleApiClient arg_GoogleApiClient_1, bool arg_bool_2)
	{
		throw null;
	}
}
