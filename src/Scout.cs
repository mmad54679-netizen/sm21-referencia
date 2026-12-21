using System;
using System.Collections.Generic;

public class Scout
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ScoutSearchPlayer, int> _003C_003E9__26_0;

		public static Func<ScoutSearchPlayer, int> _003C_003E9__26_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CProcessCountryAssignment_003Eb__26_0(ScoutSearchPlayer player)
		{
			throw null;
		}

		internal int _003CProcessCountryAssignment_003Eb__26_1(ScoutSearchPlayer player)
		{
			throw null;
		}
	}

	public int id;

	protected int ratingForesightMonths;

	protected int ratingMarginOfError;

	protected int potentialMarginOfError;

	protected int startingMaxRating;

	protected int startingMinRating;

	protected int squadMaxRating;

	protected int squadMinRating;

	protected int youthMaxRating;

	protected int maxContractLength;

	public static readonly Dictionary<ScoutAssignmentTypes, ScoutAssignmentTypeDefaults> scoutAssignmentTypeDefaults;

	public Scout(int id = -1)
	{
		throw null;
	}

	public string GetName()
	{
		throw null;
	}

	public int GetCurrentAssignmentIndex()
	{
		throw null;
	}

	public ScoutSearch GetCurrentSearch()
	{
		throw null;
	}

	public int GetNumberOfActiveCoachAssignments()
	{
		throw null;
	}

	public int CreateCountryScoutReport(ScoutAssignmentTypes type, ScoutingOptions options)
	{
		throw null;
	}

	public int CreatePlayerScoutReport(int playerId)
	{
		throw null;
	}

	public bool RecallScout(bool addClubMessage = true)
	{
		throw null;
	}

	public void ProcessAssignment(bool paid = false)
	{
		throw null;
	}

	public ScoutSearchPlayer ProcessCoachAssignment(int playerID)
	{
		throw null;
	}

	public void ProcessPlayerAssignment(int idx, bool paid = false)
	{
		throw null;
	}

	public ScoutSearchPlayer ProcessCoachReportAssignment(int playerID)
	{
		throw null;
	}

	public static void DeleteCoachReports()
	{
		throw null;
	}

	private bool PlayerIsMatchForReport(int playerId, ScoutSearch scoutReport)
	{
		throw null;
	}

	private int GetMaxContractLength(Constants.SearchEnquiry searchReq)
	{
		throw null;
	}

	public bool IsPlayerInRatingRange(int clubAverage, int playerRating)
	{
		throw null;
	}

	public void ProcessCountryAssignment(int idx)
	{
		throw null;
	}

	public void RevealScoutReportPlayerAttributes(int idx, bool paid = false)
	{
		throw null;
	}

	public void CalculateScoutSkills(bool paid = false)
	{
		throw null;
	}

	public void CalculateCoachSkills(bool paid = false)
	{
		throw null;
	}

	public void CalculateClubRatingBoundaries()
	{
		throw null;
	}

	public ScoutSearchPlayer AnalysePlayer(int playerId, int[] preferredAttributes = null)
	{
		throw null;
	}

	public void SetPotentialRange(ScoutSearchPlayer player, int potential)
	{
		throw null;
	}

	private void SetRatingRange(ScoutSearchPlayer player, int rating)
	{
		throw null;
	}

	public int GetRatingEstimate(int playerRating)
	{
		throw null;
	}

	public int GetPotentialEstimate(int playerRating, int playerPotential, int playerPosition, int playerAge)
	{
		throw null;
	}

	public int GetPlayerRecommendation(int ratingEstimate, int potentialEstimate, int playerAge)
	{
		throw null;
	}

	public int[] GetDetailedPlayerRecommendation(int ratingEstimate, int potentialEstimate, int playerAge)
	{
		throw null;
	}

	public static int GetPlayerRatingRelativeStrength(int ratingEstimate, int catMinRating, int catMaxRating)
	{
		throw null;
	}

	public bool PlayerHasRequiredAttributes(int playerId, int[] preferredAttributes, PlayerAttributes attributes = null)
	{
		throw null;
	}

	public int GetMaxPotentialEstimate(int rating, int position, int age)
	{
		throw null;
	}

	public static void Init()
	{
		throw null;
	}

	public static void CreateAnyMissingScouts()
	{
		throw null;
	}

	public static int CreateScout()
	{
		throw null;
	}

	public static int FindScoutReportById(string reportId)
	{
		throw null;
	}

	public static void DeleteScoutReport(string reportId)
	{
		throw null;
	}

	public static float GetTotalAssignmentDuration(int scoutId, int[] items, ScoutAssignmentTypes type)
	{
		throw null;
	}

	public static int GetNumberOfScouts()
	{
		throw null;
	}

	public int[] GetAvailableSearchContinents()
	{
		throw null;
	}

	public int GetAvailableNumSearchableRoles()
	{
		throw null;
	}

	public int GetAvailableNumSearchablePositions()
	{
		throw null;
	}

	public int GetAvailableNumSearchableCountries()
	{
		throw null;
	}

	public int GetAvailableNumSearchableAttributes()
	{
		throw null;
	}

	public int GetAssignmentDuration(ScoutAssignmentTypes type)
	{
		throw null;
	}

	public int GetAssignmentNumberOfPlayersFound(ScoutAssignmentTypes type)
	{
		throw null;
	}

	public float GetJudgingPlayerAbilityScore(int Facility)
	{
		throw null;
	}

	public float GetJudgingPlayerPotentialScore(int Facility)
	{
		throw null;
	}

	public float GetJudgingPlayerAttributesScore()
	{
		throw null;
	}

	static Scout()
	{
		throw null;
	}
}
