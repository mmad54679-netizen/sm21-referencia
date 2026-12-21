using System;
using System.Collections.Generic;
using System.Linq;

public class GameHealthCheck
{
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public string message;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CTurnOnGameStopper_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<short, short> _003C_003E9__10_0;

		public static Func<IGrouping<short, short>, bool> _003C_003E9__10_1;

		public static Func<IGrouping<short, short>, short> _003C_003E9__10_2;

		public static Func<short, bool> _003C_003E9__25_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CCheckClubsList_003Eb__10_0(short x)
		{
			throw null;
		}

		internal bool _003CCheckClubsList_003Eb__10_1(IGrouping<short, short> group)
		{
			throw null;
		}

		internal short _003CCheckClubsList_003Eb__10_2(IGrouping<short, short> group)
		{
			throw null;
		}

		internal bool _003CCheckLeaguesInSeason_003Eb__25_0(short x)
		{
			throw null;
		}
	}

	private static Dictionary<int, bool> ContinentalPlayoffDrawSuccess;

	private static Dictionary<int, bool> ContinentalGroupStageSuccess;

	private static Dictionary<int, bool> LeaguePlayoffDrawSuccess;

	private static bool SeasonCreatedSuccessfully;

	private static string ErrorMessage;

	private static bool StopGame;

	public static void DailyHealthCheck()
	{
		throw null;
	}

	public static void RunTransfersHealthCheck()
	{
		throw null;
	}

	private static void TurnOnGameStopper(string message)
	{
		throw null;
	}

	public static bool ShouldStopGame()
	{
		throw null;
	}

	private static bool CheckClubsList(List<short> clubs)
	{
		throw null;
	}

	private static bool CheckAllGamesHaveBeenPlayed()
	{
		throw null;
	}

	public static void SetPlayoffSuccessState(int compid, bool success)
	{
		throw null;
	}

	public static void SetGroupStageSuccessState(int compid, bool success)
	{
		throw null;
	}

	private static bool CheckContinentalPlayoffSuccess()
	{
		throw null;
	}

	private static bool CheckContinentalGroupStageSuccess()
	{
		throw null;
	}

	public static bool RunContinentalPlayoffChecks(ContinentalComp comp)
	{
		throw null;
	}

	private static bool CheckPlayoffTeamNums(int numTeams, int compID)
	{
		throw null;
	}

	private static bool CheckELPlayoffTeamNums(int numTeams)
	{
		throw null;
	}

	private static bool CheckCLPlayoffTeamNums(int numTeams)
	{
		throw null;
	}

	public static bool RunContinentalGroupStageChecks(ContinentalComp comp)
	{
		throw null;
	}

	public static bool CheckGroupStageCreatedFully(ContinentalComp comp)
	{
		throw null;
	}

	public static bool RunContinetalKnockoutChecks(ContinentalComp comp)
	{
		throw null;
	}

	public static void SetSeasonSuccessState(bool success)
	{
		throw null;
	}

	private static void CheckSeasonSuccess()
	{
		throw null;
	}

	public static bool CheckLeaguesInSeason(Season season)
	{
		throw null;
	}

	public static void SetLeaguePlayoffSuccessState(int compid, bool success)
	{
		throw null;
	}

	private static void CheckLeaguePlayoffSuccess()
	{
		throw null;
	}

	private static void CheckTransfersSuccess()
	{
		throw null;
	}

	private static void TransfersSquadChecks()
	{
		throw null;
	}

	private static void TransfersSquadChecks(short clubId)
	{
		throw null;
	}

	private static void TransfersObjectsChecks()
	{
		throw null;
	}

	private static void TransfersPlayerChecks()
	{
		throw null;
	}

	public GameHealthCheck()
	{
		throw null;
	}

	static GameHealthCheck()
	{
		throw null;
	}
}
