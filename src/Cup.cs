using System;
using System.Collections.Generic;

[Serializable]
public class Cup
{
	public class CupBallNumberInfo
	{
		public short clubid;

		public int ballnumber;

		public CupBallNumberInfo()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public Cup cup;

		public Func<short, bool> _003C_003E9__4;

		public Func<short, bool> _003C_003E9__5;

		public Func<short, bool> _003C_003E9__6;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal bool _003CCreateClubListForKnockoutCup_003Eb__0(ChosenLeague x)
		{
			throw null;
		}

		internal bool _003CCreateClubListForKnockoutCup_003Eb__4(short x)
		{
			throw null;
		}

		internal bool _003CCreateClubListForKnockoutCup_003Eb__5(short x)
		{
			throw null;
		}

		internal bool _003CCreateClubListForKnockoutCup_003Eb__6(short x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<CupTeamsInfo, byte> _003C_003E9__29_1;

		public static Func<CupTeamsInfo, byte> _003C_003E9__29_2;

		public static Func<CupTeamsInfo, byte> _003C_003E9__29_3;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CCreateClubListForKnockoutCup_003Eb__29_1(CupTeamsInfo x)
		{
			throw null;
		}

		internal byte _003CCreateClubListForKnockoutCup_003Eb__29_2(CupTeamsInfo x)
		{
			throw null;
		}

		internal byte _003CCreateClubListForKnockoutCup_003Eb__29_3(CupTeamsInfo x)
		{
			throw null;
		}
	}

	public int AssocID;

	public int CupDataID;

	public byte NumRounds;

	public byte CurrentRound;

	public byte CurrentTurnIx;

	public bool DrawIsDue;

	public List<short> InCup;

	public List<Turn> Turn;

	public DateTime HideCurrentRoundUntil;

	public int CupOrderIndex;

	public int CupRating;

	public string Name;

	public Dictionary<short, short> Honours;

	public Dictionary<byte, byte> LeagueTeamsForRound;

	public Dictionary<byte, byte> ByesForRound;

	public Dictionary<byte, byte> LegsForRound;

	public Dictionary<byte, bool> ExtraTimeForRound;

	public Dictionary<byte, byte> ContinentalTeamsForRound;

	public Dictionary<byte, CupWeekNumInfo> WeekNumsForRound;

	public Dictionary<byte, string> RoundNames;

	public List<byte> NumTeamsPerRound;

	public List<CupTeamsInfo> TeamsLeftToJoin;

	public string LogoFilename;

	public static void Initialise(int cupID, int assocID, string seasonID, CupTypeID cupType)
	{
		throw null;
	}

	private static bool ReadCupStructureFromDatabase(int cupID, Cup cup)
	{
		throw null;
	}

	private static int GetStadiumID(int cupDataId, short homeClubId)
	{
		throw null;
	}

	private static void StartCupWithDatabaseData(Cup cup)
	{
		throw null;
	}

	private static DateTime GetRoundDate(byte roundNum, Cup cup, byte legNum = 1)
	{
		throw null;
	}

	private static void CreateListOfAllTeamsInvolved(Cup cup)
	{
		throw null;
	}

	private static void CreateClubListForKnockoutCup(Cup cup)
	{
		throw null;
	}

	private static void CreateClubListForShield(Cup cup)
	{
		throw null;
	}

	private static bool AddTeamToCupObject(Cup cup, byte isContinental, byte pos, byte div, short clubID)
	{
		throw null;
	}

	public static DateTime GetMainCupFirstRoundDate(int associd, int numRounds)
	{
		throw null;
	}

	public static DateTime GetMainCupNextRoundDate(DateTime previousRound)
	{
		throw null;
	}

	public static int GetCupFinalStadiumID(int cupDataID)
	{
		throw null;
	}

	public string GetRoundName(int currentRound = -1)
	{
		throw null;
	}

	public static int GetNextTurnIx(Cup cup)
	{
		throw null;
	}

	public static int GetLastPlayedTurnIx(Cup cup)
	{
		throw null;
	}

	public static void PostFixture(Fixture fix, DateTime fixturetime)
	{
		throw null;
	}

	public void ValidateAndCorrectIsDrawDue()
	{
		throw null;
	}

	private static bool AreAllMatchesInCurrentTurnPlayed(Cup cup)
	{
		throw null;
	}

	public static bool IsCurrentRoundSecondLeg(Cup cup)
	{
		throw null;
	}

	public static bool IsRoundSecondLeg(Cup cup, byte turnIx)
	{
		throw null;
	}

	public static byte GetRoundNumFromTurnIx(Cup cup, int index)
	{
		throw null;
	}

	public static byte GetTurnIxFromCupFixture(Cup cup, Fixture fix)
	{
		throw null;
	}

	public static bool IsCurrentRoundMultiLegged(Cup cup)
	{
		throw null;
	}

	public static bool IsRoundMultiLegged(Cup cup, byte roundNum)
	{
		throw null;
	}

	public static bool DoesCurrentRoundHaveExtraTime(Cup cup)
	{
		throw null;
	}

	public static bool DoesRoundHaveExtraTime(Cup cup, byte roundNum)
	{
		throw null;
	}

	public static DateTime DrawNextRound(int associd, Season season, Cup cup)
	{
		throw null;
	}

	public static List<CupBallNumberInfo> GetBallNumbers(Cup cup)
	{
		throw null;
	}

	public static string GetImportantBallNumbersString(List<CupBallNumberInfo> ballNumbers, int clubid)
	{
		throw null;
	}

	public static bool Exists(int associd, int orderIndex)
	{
		throw null;
	}

	public static Cup GetCupFromCompID(int compID)
	{
		throw null;
	}

	public static string GetCupNameFromOrderIndex(int assocId, int orderIndex)
	{
		throw null;
	}

	public static int GetCupOrderIndex(int compID)
	{
		throw null;
	}

	public static void RefreshScheduleAfterGameLoad()
	{
		throw null;
	}

	public int GetRoundRating()
	{
		throw null;
	}

	public static void DrawNextRoundIfDue()
	{
		throw null;
	}

	public static bool IsClubInCup(int cupId, short clubId)
	{
		throw null;
	}

	private static void StartCupOldWay(Cup cup, int associd, CupTypeID cuptype)
	{
		throw null;
	}

	private static void StartMainDomesticCupOldWay(Cup cup, int associd)
	{
		throw null;
	}

	private static void StartSecondDomesticCupOldWay(Cup cup, int associd)
	{
		throw null;
	}

	private static void StartSuperCupOldWay(Cup cup, int associd)
	{
		throw null;
	}

	public Cup()
	{
		throw null;
	}
}
