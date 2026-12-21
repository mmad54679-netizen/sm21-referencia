// namespace: (global)
// kind: class
// source: dump.cs lines 475907-476063

public class Cup // TypeDefIndex: 9271
{
	// Fields
	public int AssocID; // 0x10
	public int CupDataID; // 0x14
	public byte NumRounds; // 0x18
	public byte CurrentRound; // 0x19
	public byte CurrentTurnIx; // 0x1A
	public bool DrawIsDue; // 0x1B
	public List<short> InCup; // 0x20
	public List<Turn> Turn; // 0x28
	public DateTime HideCurrentRoundUntil; // 0x30
	public int CupOrderIndex; // 0x38
	public int CupRating; // 0x3C
	public string Name; // 0x40
	public Dictionary<short, short> Honours; // 0x48
	public Dictionary<byte, byte> LeagueTeamsForRound; // 0x50
	public Dictionary<byte, byte> ByesForRound; // 0x58
	public Dictionary<byte, byte> LegsForRound; // 0x60
	public Dictionary<byte, bool> ExtraTimeForRound; // 0x68
	public Dictionary<byte, byte> ContinentalTeamsForRound; // 0x70
	public Dictionary<byte, CupWeekNumInfo> WeekNumsForRound; // 0x78
	public Dictionary<byte, string> RoundNames; // 0x80
	public List<byte> NumTeamsPerRound; // 0x88
	public List<CupTeamsInfo> TeamsLeftToJoin; // 0x90
	public string LogoFilename; // 0x98

	// Methods

	// RVA: 0x16739B0 Offset: 0x16739B0 VA: 0x16739B0
	public static void Initialise(int cupID, int assocID, string seasonID, CupTypeID cupType) { }

	// RVA: 0x1674014 Offset: 0x1674014 VA: 0x1674014
	private static bool ReadCupStructureFromDatabase(int cupID, Cup cup) { }

	// RVA: 0x1675C38 Offset: 0x1675C38 VA: 0x1675C38
	private static int GetStadiumID(int cupDataId, short homeClubId) { }

	// RVA: 0x167484C Offset: 0x167484C VA: 0x167484C
	private static void StartCupWithDatabaseData(Cup cup) { }

	// RVA: 0x16761F0 Offset: 0x16761F0 VA: 0x16761F0
	private static DateTime GetRoundDate(byte roundNum, Cup cup, byte legNum = 1) { }

	// RVA: 0x1676128 Offset: 0x1676128 VA: 0x1676128
	private static void CreateListOfAllTeamsInvolved(Cup cup) { }

	// RVA: 0x1676B50 Offset: 0x1676B50 VA: 0x1676B50
	private static void CreateClubListForKnockoutCup(Cup cup) { }

	// RVA: 0x16765D0 Offset: 0x16765D0 VA: 0x16765D0
	private static void CreateClubListForShield(Cup cup) { }

	// RVA: 0x1677AEC Offset: 0x1677AEC VA: 0x1677AEC
	private static bool AddTeamToCupObject(Cup cup, byte isContinental, byte pos, byte div, short clubID) { }

	// RVA: 0x16764EC Offset: 0x16764EC VA: 0x16764EC
	public static DateTime GetMainCupFirstRoundDate(int associd, int numRounds) { }

	// RVA: 0x1677DD4 Offset: 0x1677DD4 VA: 0x1677DD4
	public static DateTime GetMainCupNextRoundDate(DateTime previousRound) { }

	// RVA: 0x1675D08 Offset: 0x1675D08 VA: 0x1675D08
	public static int GetCupFinalStadiumID(int cupDataID) { }

	// RVA: 0x1677E40 Offset: 0x1677E40 VA: 0x1677E40
	public string GetRoundName(int currentRound = -1) { }

	// RVA: 0x167802C Offset: 0x167802C VA: 0x167802C
	public static int GetNextTurnIx(Cup cup) { }

	// RVA: 0x16780F8 Offset: 0x16780F8 VA: 0x16780F8
	public static int GetLastPlayedTurnIx(Cup cup) { }

	// RVA: 0x16781C4 Offset: 0x16781C4 VA: 0x16781C4
	public static void PostFixture(Fixture fix, DateTime fixturetime) { }

	// RVA: 0x16797E0 Offset: 0x16797E0 VA: 0x16797E0
	public void ValidateAndCorrectIsDrawDue() { }

	// RVA: 0x16796B0 Offset: 0x16796B0 VA: 0x16796B0
	private static bool AreAllMatchesInCurrentTurnPlayed(Cup cup) { }

	// RVA: 0x16797C8 Offset: 0x16797C8 VA: 0x16797C8
	public static bool IsCurrentRoundSecondLeg(Cup cup) { }

	// RVA: 0x16798C8 Offset: 0x16798C8 VA: 0x16798C8
	public static bool IsRoundSecondLeg(Cup cup, byte turnIx) { }

	// RVA: 0x16799B4 Offset: 0x16799B4 VA: 0x16799B4
	public static byte GetRoundNumFromTurnIx(Cup cup, int index) { }

	// RVA: 0x1679A94 Offset: 0x1679A94 VA: 0x1679A94
	public static byte GetTurnIxFromCupFixture(Cup cup, Fixture fix) { }

	// RVA: 0x1679B90 Offset: 0x1679B90 VA: 0x1679B90
	public static bool IsCurrentRoundMultiLegged(Cup cup) { }

	// RVA: 0x1679BA8 Offset: 0x1679BA8 VA: 0x1679BA8
	public static bool IsRoundMultiLegged(Cup cup, byte roundNum) { }

	// RVA: 0x1679C4C Offset: 0x1679C4C VA: 0x1679C4C
	public static bool DoesCurrentRoundHaveExtraTime(Cup cup) { }

	// RVA: 0x1679C64 Offset: 0x1679C64 VA: 0x1679C64
	public static bool DoesRoundHaveExtraTime(Cup cup, byte roundNum) { }

	// RVA: 0x1679D04 Offset: 0x1679D04 VA: 0x1679D04
	public static DateTime DrawNextRound(int associd, Season season, Cup cup) { }

	// RVA: 0x167A898 Offset: 0x167A898 VA: 0x167A898
	public static List<Cup.CupBallNumberInfo> GetBallNumbers(Cup cup) { }

	// RVA: 0x167A9D4 Offset: 0x167A9D4 VA: 0x167A9D4
	public static string GetImportantBallNumbersString(List<Cup.CupBallNumberInfo> ballNumbers, int clubid) { }

	// RVA: 0x167ADF8 Offset: 0x167ADF8 VA: 0x167ADF8
	public static bool Exists(int associd, int orderIndex) { }

	// RVA: 0x167AF88 Offset: 0x167AF88 VA: 0x167AF88
	public static Cup GetCupFromCompID(int compID) { }

	// RVA: 0x167B090 Offset: 0x167B090 VA: 0x167B090
	public static string GetCupNameFromOrderIndex(int assocId, int orderIndex) { }

	// RVA: 0x167B1EC Offset: 0x167B1EC VA: 0x167B1EC
	public static int GetCupOrderIndex(int compID) { }

	// RVA: 0x167B2FC Offset: 0x167B2FC VA: 0x167B2FC
	public static void RefreshScheduleAfterGameLoad() { }

	// RVA: 0x167B6B4 Offset: 0x167B6B4 VA: 0x167B6B4
	public int GetRoundRating() { }

	// RVA: 0x167B7E0 Offset: 0x167B7E0 VA: 0x167B7E0
	public static void DrawNextRoundIfDue() { }

	// RVA: 0x167A70C Offset: 0x167A70C VA: 0x167A70C
	public static bool IsClubInCup(int cupId, short clubId) { }

	// RVA: 0x1675948 Offset: 0x1675948 VA: 0x1675948
	private static void StartCupOldWay(Cup cup, int associd, CupTypeID cuptype) { }

	// RVA: 0x167BAA8 Offset: 0x167BAA8 VA: 0x167BAA8
	private static void StartMainDomesticCupOldWay(Cup cup, int associd) { }

	// RVA: 0x167CBF4 Offset: 0x167CBF4 VA: 0x167CBF4
	private static void StartSecondDomesticCupOldWay(Cup cup, int associd) { }

	// RVA: 0x167D944 Offset: 0x167D944 VA: 0x167D944
	private static void StartSuperCupOldWay(Cup cup, int associd) { }

	// RVA: 0x1673E14 Offset: 0x1673E14 VA: 0x1673E14
	public void .ctor() { }
}

// Namespace: 
