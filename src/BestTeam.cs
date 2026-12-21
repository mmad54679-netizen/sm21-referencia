using System;
using System.Collections.Generic;

public class BestTeam
{
	public enum whichStats
	{
		eLeagueMonth,
		eLeagueSeason,
		eContinentalSeason
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__1_0;

		public static Func<KeyValuePair<int, float>, int> _003C_003E9__1_1;

		public static Func<KeyValuePair<int, float>, float> _003C_003E9__1_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal float _003CCreate_003Eb__1_0(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal int _003CCreate_003Eb__1_1(KeyValuePair<int, float> x)
		{
			throw null;
		}

		internal float _003CCreate_003Eb__1_2(KeyValuePair<int, float> y)
		{
			throw null;
		}
	}

	internal static BestTeamDictionary Create(whichStats statsType, List<int> allPlayers, int AppsRequired, int CompId = 0)
	{
		throw null;
	}

	private static bool AddMultiPositionToBestTeam(int multiPos, BestTeamDictionary bestTeamContainer, int playerID, float playerAvg)
	{
		throw null;
	}

	private static int GetPlayerPreferedPosMask(int preferredPos)
	{
		throw null;
	}

	private static List<int> GetMultiPosMask(int multiPos)
	{
		throw null;
	}

	public BestTeam()
	{
		throw null;
	}
}
