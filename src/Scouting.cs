using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public class Scouting
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__16_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCredits_003Eb__16_0()
		{
			throw null;
		}
	}

	public static void Init()
	{
		throw null;
	}

	public static void RefreshScouts()
	{
		throw null;
	}

	public static void ResetScouts(bool changeAllScouts = true)
	{
		throw null;
	}

	public static ScoutSearch GetScoutSearchById(string id)
	{
		throw null;
	}

	public static int GetAvailableScoutId()
	{
		throw null;
	}

	public static int GetAvailableScoutAmounts()
	{
		throw null;
	}

	public static List<int> GetAvailableSearchNations()
	{
		throw null;
	}

	public static bool CreateScoutCountryReport(int scoutId, ScoutingOptions options)
	{
		throw null;
	}

	public static bool CreateScoutLeagueReport(int scoutId, ScoutingOptions options)
	{
		throw null;
	}

	public static bool CreateScoutClubReport(int scoutId, ScoutingOptions options)
	{
		throw null;
	}

	public static bool CreateScoutPlayerReport(int playerId)
	{
		throw null;
	}

	public static void RecallScout(int scoutId)
	{
		throw null;
	}

	public static int GetInstantReportCost()
	{
		throw null;
	}

	public static void BuyFinishReport(string reportId, int showPlayerModal = 0)
	{
		throw null;
	}

	public static void HandleBuyFinishReportError(string reportId)
	{
		throw null;
	}

	public static void BuyFinishReportCallback(UnityWebRequest response)
	{
		throw null;
	}

	private static void ShowNotEnoughCredits()
	{
		throw null;
	}

	public static ScoutSearchPlayer FindPlayerReportWithinScoutReports(int playerId)
	{
		throw null;
	}

	public static int IsPlayerBeingScouted(int playerId)
	{
		throw null;
	}

	public static int GetScoutAssignmentDuration(int idx)
	{
		throw null;
	}

	public static int GetNumUnviewedScoutReports()
	{
		throw null;
	}

	public static int GetNumUnviewedCountryScoutReports()
	{
		throw null;
	}

	public static int GetNumUnviewedPlayerScoutReports()
	{
		throw null;
	}

	public static int GetNumScoutingBlobs()
	{
		throw null;
	}

	public static void SetAllScoutReportsViewed()
	{
		throw null;
	}

	public static void SetScoutReportViewed(int idx, bool updateBlobs = true)
	{
		throw null;
	}

	public static int EncodeRatingAndPotentialDescriptions(int ratingDesc, int potentialDesc)
	{
		throw null;
	}

	public static int[] DecodeRatingAndPotentialDescriptions(int encodedRatingPotentialDesc)
	{
		throw null;
	}

	public static ScoutSearchPlayer CreateOwnPlayerPotential(int playerID)
	{
		throw null;
	}

	public static ScoutSearchPlayer GetOwnPlayerPotential(int playerID)
	{
		throw null;
	}

	public static int GetScoutPotentialRange()
	{
		throw null;
	}

	public static int GetScoutRatingRange()
	{
		throw null;
	}

	public static int GetScoutReportReturnTime(int level)
	{
		throw null;
	}

	public static int GetNoOfScouts(int level)
	{
		throw null;
	}

	public static int GetNationsSelectable(int level)
	{
		throw null;
	}

	public static int GetPositionsSelectable(int level)
	{
		throw null;
	}

	public static int GetResultsAmount(int level)
	{
		throw null;
	}

	public static bool Process()
	{
		throw null;
	}

	public static bool ProcessUncompleteScoutReports(string scoutReportId = null)
	{
		throw null;
	}

	public static void ProcessExpiredScoutReports()
	{
		throw null;
	}

	public Scouting()
	{
		throw null;
	}
}
