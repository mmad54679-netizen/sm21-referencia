using System;

public class Matchday
{
	internal enum MatchResult
	{
		Win,
		Lose,
		Draw
	}

	public class TacticsValid
	{
		public bool success;

		public string reason;

		public TacticsValid()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<LiveScoresOutput, int> _003C_003E9__5_0;

		public static Func<GameEvent, int> _003C_003E9__11_0;

		public static Comparison<Goal> _003C_003E9__11_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CSetLiveScoreDataForMatchDay_003Eb__5_0(LiveScoresOutput value)
		{
			throw null;
		}

		internal int _003CSetTodaysFixturesLiveScores_003Eb__11_0(GameEvent x)
		{
			throw null;
		}

		internal int _003CSetTodaysFixturesLiveScores_003Eb__11_1(Goal a, Goal b)
		{
			throw null;
		}
	}

	public static bool BuildUpProcess()
	{
		throw null;
	}

	private static void CreatePreviewMatchMessageIfMatchToday()
	{
		throw null;
	}

	private static void CreatePreviewMatchMessage(Fixture nextFix)
	{
		throw null;
	}

	public static bool Process()
	{
		throw null;
	}

	private static void SetLiveScoreDataForMatchDay(Fixture fixture)
	{
		throw null;
	}

	public static void RunMissedFixtures()
	{
		throw null;
	}

	public static LiveTableOutput AddLiveTableRow(LiveTable row)
	{
		throw null;
	}

	public static LiveTable SetUpLiveTable(bool groupStages = true)
	{
		throw null;
	}

	public static LiveTable SetUpLiveTable()
	{
		throw null;
	}

	public static LiveScoresOutput AddEvent(LiveScores Event)
	{
		throw null;
	}

	public static LiveScores SetTodaysFixturesLiveScores(Fixture fixture, Fixture playerNextfixture)
	{
		throw null;
	}

	private static void addToLiveScores(LiveScoresOutput item)
	{
		throw null;
	}

	private static void addToAllGames(LiveScoresOutput item)
	{
		throw null;
	}

	private static void ScheduleNextMatchReminders()
	{
		throw null;
	}

	public static void ProcessAfterMatchDay()
	{
		throw null;
	}

	public static int EncodeWinningAndUnbeatenStreak(int winning, int unbeaten, int cleansheet)
	{
		throw null;
	}

	public static int[] DecodeWinningStreakAndUnbeatenStreak(int encodedUnbeatenWinStreak)
	{
		throw null;
	}

	private static void UpdateManagerProfile(short usersClubID, short oppClubID, MatchResult result, bool canLevelUp = false)
	{
		throw null;
	}

	public static void AddFixtureClubMessages(Fixture fixture, DateTime fixturetime)
	{
		throw null;
	}

	public static TacticsValid ValidateTactics()
	{
		throw null;
	}

	public static void CheckManagedPlayerAvailability(NextFixtureInfo nextFix)
	{
		throw null;
	}

	public static string GetMatchOutcome(int homeScore, int awayScore, int homePenScore, int awayPenScore, int homeAway)
	{
		throw null;
	}

	public Matchday()
	{
		throw null;
	}
}
