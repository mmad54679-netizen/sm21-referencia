using System;
using System.Collections.Generic;

public class CoachReport
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__20_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__20_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__20_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__28_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__28_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__28_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__30_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__30_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__30_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CGetSimilarPlayerIDs_003Eb__20_0(KeyValuePair<int, int> kvp)
		{
			throw null;
		}

		internal int _003CGetSimilarPlayerIDs_003Eb__20_1(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CGetSimilarPlayerIDs_003Eb__20_2(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CGetPotentialAbilityRanking_003Eb__28_0(KeyValuePair<int, int> kvp)
		{
			throw null;
		}

		internal int _003CGetPotentialAbilityRanking_003Eb__28_1(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CGetPotentialAbilityRanking_003Eb__28_2(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CGetCurrentAbilityRanking_003Eb__30_0(KeyValuePair<int, int> kvp)
		{
			throw null;
		}

		internal int _003CGetCurrentAbilityRanking_003Eb__30_1(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CGetCurrentAbilityRanking_003Eb__30_2(KeyValuePair<int, int> i)
		{
			throw null;
		}
	}

	public DateTime datestart;

	public DateTime dateend;

	public float CoachingFacilityRating;

	public string currentAbility;

	public int currentRating;

	public string potentialAbility;

	public int[] potentialRatingRange;

	public int potentialRating;

	public string keyPosition;

	public string secondPosition;

	public int[] similarPlayerIDs;

	public bool reportBooastActivated;

	public bool inProgress;

	private double duration;

	public List<ScoutSearchPlayer> results;

	public CoachReport GenerateReport(int playerID)
	{
		throw null;
	}

	public void SetPotentialRating(int playerID, int prediction)
	{
		throw null;
	}

	public void ActivateReportBoost(int playerID)
	{
		throw null;
	}

	public bool IsReportInProgress(int playerID)
	{
		throw null;
	}

	private string GetSecondaryPosition(int playerID)
	{
		throw null;
	}

	private int[] GetSimilarPlayerIDs(int playerID)
	{
		throw null;
	}

	private string GetKeyPosition(int playerID)
	{
		throw null;
	}

	private int[] GetPotentialRatings(int playerID)
	{
		throw null;
	}

	private string GetPotentialAbilityString(int playerID)
	{
		throw null;
	}

	private string GetCurrentAbilityString(int playerID)
	{
		throw null;
	}

	public float GetCoachingFacilityRating()
	{
		throw null;
	}

	private string SetPlayerScoutResultString(bool currentRating, int playerID)
	{
		throw null;
	}

	private string GetWorldClassOrLeagueClassLevelString(int playerID)
	{
		throw null;
	}

	private int GetPotentialAbilityRanking(int playerID)
	{
		throw null;
	}

	private int ConvertPercentileToRanking(int playerRanking)
	{
		throw null;
	}

	private int GetCurrentAbilityRanking(int playerID)
	{
		throw null;
	}

	public static string GetPlayerRatingEstimateDescription(int ratingDesc)
	{
		throw null;
	}

	public static string GetPlayerPotentialEstimateDescription(int potentialDesc)
	{
		throw null;
	}

	public CoachReport()
	{
		throw null;
	}
}
