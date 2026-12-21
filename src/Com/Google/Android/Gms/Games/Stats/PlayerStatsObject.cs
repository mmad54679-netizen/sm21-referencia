using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Games.Stats;

public class PlayerStatsObject : JavaObjWrapper, PlayerStats
{
	private const string CLASS_NAME = "com/google/android/gms/games/stats/PlayerStats";

	public static float UNSET_VALUE
	{
		get
		{
			throw null;
		}
	}

	public static int CONTENTS_FILE_DESCRIPTOR
	{
		get
		{
			throw null;
		}
	}

	public static int PARCELABLE_WRITE_RETURN_VALUE
	{
		get
		{
			throw null;
		}
	}

	public PlayerStatsObject(IntPtr ptr)
	{
		throw null;
	}

	public float getAverageSessionLength()
	{
		throw null;
	}

	public float getChurnProbability()
	{
		throw null;
	}

	public int getDaysSinceLastPlayed()
	{
		throw null;
	}

	public int getNumberOfPurchases()
	{
		throw null;
	}

	public int getNumberOfSessions()
	{
		throw null;
	}

	public float getSessionPercentile()
	{
		throw null;
	}

	public float getSpendPercentile()
	{
		throw null;
	}

	public float getSpendProbability()
	{
		throw null;
	}

	public float getHighSpenderProbability()
	{
		throw null;
	}

	public float getTotalSpendNext28Days()
	{
		throw null;
	}
}
