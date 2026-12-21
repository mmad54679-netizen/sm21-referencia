// namespace: (global)
// kind: class
// source: dump.cs lines 486812-486863

public class GameTimeConcernsCalculator // TypeDefIndex: 9467
{
	// Fields
	private const float MinutesForFullAppearance = 55;
	private const int MinGamesForTooLittleGameTime = 10;
	private const int MinGamesForTooMuchGameTime = 20;
	private const int RecentNumGames = 5;
	private ExpectedGameTimeRatioByPositionFactory expectedGameTimeByPositionFactory; // 0x10

	// Methods

	// RVA: 0x12D076C Offset: 0x12D076C VA: 0x12D076C
	public void .ctor() { }

	// RVA: 0x12D07D8 Offset: 0x12D07D8 VA: 0x12D07D8
	public bool IsGameTimeTooHighForSquadStatus(int playerID) { }

	// RVA: 0x12D0C14 Offset: 0x12D0C14 VA: 0x12D0C14
	public bool IsGameTimeTooLowForSquadStatus(int playerID) { }

	// RVA: 0x12D09D8 Offset: 0x12D09D8 VA: 0x12D09D8
	public float GetSeasonActualGameTimeRatio(int playerID) { }

	// RVA: 0x12D10E4 Offset: 0x12D10E4 VA: 0x12D10E4
	public bool EnoughGamesForTooLittleGameTime(int playerID) { }

	// RVA: 0x12D1100 Offset: 0x12D1100 VA: 0x12D1100
	public bool EnoughGamesForTooMuchGameTime(int playerID) { }

	// RVA: 0x12D0F04 Offset: 0x12D0F04 VA: 0x12D0F04
	public int GetSeasonPotentialNumGamesSoFar(int playerID) { }

	// RVA: 0x12D0D44 Offset: 0x12D0D44 VA: 0x12D0D44
	public float GetRecentActualGameTimeRatio(int playerID) { }

	// RVA: 0x12D0D00 Offset: 0x12D0D00 VA: 0x12D0D00
	public float GetMinExpectedRatioOfMinutesForPlayer(PlayerData playerData) { }

	// RVA: 0x12D0994 Offset: 0x12D0994 VA: 0x12D0994
	public float GetMaxExpectedRatioOfMinutesForPlayer(PlayerData playerData) { }

	// RVA: 0x12D0AD8 Offset: 0x12D0AD8 VA: 0x12D0AD8
	public ePlayerSquadStatus GetExpectedSquadStatusFromPlayerGameTime(int playerID) { }

	// RVA: 0x12D111C Offset: 0x12D111C VA: 0x12D111C
	private DateTime GetPlayerSeasonStartDate(int playerID) { }

	// RVA: 0x12D130C Offset: 0x12D130C VA: 0x12D130C
	private bool IsCompetitiveMatch(int competitionType) { }
}

// Namespace: 
