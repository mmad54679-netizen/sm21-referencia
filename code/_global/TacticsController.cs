// namespace: (global)
// kind: class
// source: dump.cs lines 502601-502770

public class TacticsController // TypeDefIndex: 9745
{
	// Fields
	public static TacticsController Instance; // 0x0
	private byte formationID; // 0x10
	private byte widthStyle; // 0x11
	private float mentalityValue; // 0x14
	private float backlineValue; // 0x18
	private int captainPlayerID; // 0x1C
	private int captainLineupIndex; // 0x20
	private int penaltyPlayerID; // 0x24
	private int penaltyLineupIndex; // 0x28
	private int freeKickLeftPlayerID; // 0x2C
	private int freeKickLeftLineupIndex; // 0x30
	private int freeKickRightPlayerID; // 0x34
	private int freeKickRightLineupIndex; // 0x38
	private int cornerLeftPlayerID; // 0x3C
	private int cornerLeftLineupIndex; // 0x40
	private int cornerRightPlayerID; // 0x44
	private int cornerRightLineupIndex; // 0x48
	public cTactics MainSceneTactics; // 0x50
	public cPlayerStats[] MatchPlayerStats; // 0x58
	public cTactics MatchTactics; // 0x60
	public cTactics MatchPlayerIdTactics; // 0x68
	public cTactics ModifiedMatchTactics; // 0x70
	public cTactics ModifiedMatchPlayerIdTactics; // 0x78
	public static bool IsMatchTactics; // 0x8
	public List<int> squadPlayers; // 0x80
	private List<int> subPlayers; // 0x88
	private int subsUsed; // 0x90
	private int pendingSubCount; // 0x94
	private List<int> pendingSubs; // 0x98
	public List<TacticsPlayer> TacticsPlayers; // 0xA0
	public TacticsScreen tacticsScreen; // 0xA8
	public TacticsInstructionsScreen tacticsInstructionScreen; // 0xB0
	public static bool ReInitialise; // 0x9
	public static bool TacticsPending; // 0xA
	public NextFixtureInfo NextFixture; // 0xB8

	// Methods

	// RVA: 0x1260818 Offset: 0x1260818 VA: 0x1260818
	public cTactics GetTacticsReference() { }

	// RVA: 0x1260898 Offset: 0x1260898 VA: 0x1260898
	public cTactics GetPlayerIDTactics() { }

	// RVA: 0x1260984 Offset: 0x1260984 VA: 0x1260984
	public static TacticsController GetInstance() { }

	// RVA: 0x1260B14 Offset: 0x1260B14 VA: 0x1260B14
	public void InitMainSceneTactics() { }

	// RVA: 0x12611DC Offset: 0x12611DC VA: 0x12611DC
	public void InitMatchTactics(cTactics matchTactics, cPlayerStats[] playerStats) { }

	// RVA: 0x1262520 Offset: 0x1262520 VA: 0x1262520
	public void UpdateAllPlayersMatchStats() { }

	// RVA: 0x12625B8 Offset: 0x12625B8 VA: 0x12625B8
	public void ConfirmedTactics() { }

	// RVA: 0x12628A0 Offset: 0x12628A0 VA: 0x12628A0
	public void CancelTactics() { }

	// RVA: 0x1262AD8 Offset: 0x1262AD8 VA: 0x1262AD8
	public bool MatchTacticsChanged() { }

	// RVA: 0x1262B74 Offset: 0x1262B74 VA: 0x1262B74
	public float GetTotalTeamCohesion() { }

	// RVA: 0x1262D20 Offset: 0x1262D20 VA: 0x1262D20
	private bool SubsLeft() { }

	// RVA: 0x1262D34 Offset: 0x1262D34 VA: 0x1262D34
	private bool PendingSubsLeft() { }

	// RVA: 0x1262D44 Offset: 0x1262D44 VA: 0x1262D44
	public void SetPlayerYellowCards(int playerID) { }

	// RVA: 0x1262E20 Offset: 0x1262E20 VA: 0x1262E20
	public void SetPlayerToSentOff(int playerID) { }

	// RVA: 0x1262EF8 Offset: 0x1262EF8 VA: 0x1262EF8
	public void SetPlayerInjured(int playerID) { }

	// RVA: 0x1262FD0 Offset: 0x1262FD0 VA: 0x1262FD0
	public void SetFormationID(int formationID) { }

	// RVA: 0x1261028 Offset: 0x1261028 VA: 0x1261028
	private void SetupInstructionRoles() { }

	// RVA: 0x1263018 Offset: 0x1263018 VA: 0x1263018
	public List<Tactics.PlayerRoles> GetPlayerRoles(int lineupIndex) { }

	// RVA: 0x126314C Offset: 0x126314C VA: 0x126314C
	public List<Tactics.PlayerRoles> GetUpdatedPlayerRoles(int lineupIndex) { }

	// RVA: 0x1263248 Offset: 0x1263248 VA: 0x1263248
	public List<TacticsController.TacticsInstructionRole> GetInstructionRoles(int playerID) { }

	// RVA: 0x12633B0 Offset: 0x12633B0 VA: 0x12633B0
	public void AssignInstructionRole(TacticsController.TacticsInstructionRole role, int lineupIndex) { }

	// RVA: 0x1263780 Offset: 0x1263780 VA: 0x1263780
	public int GetPlayerRoleIndex(int lineupIndex) { }

	// RVA: 0x12637E0 Offset: 0x12637E0 VA: 0x12637E0
	public void SetPlayerRole(int lineupIndex, int roleIndex) { }

	// RVA: 0x1263844 Offset: 0x1263844 VA: 0x1263844
	private byte GetPlayerInstructionIndex(TacticsController.TacticsInstructionRole role) { }

	// RVA: 0x1263928 Offset: 0x1263928 VA: 0x1263928
	private int GetPlayerInstructionID(TacticsController.TacticsInstructionRole role) { }

	// RVA: 0x1263698 Offset: 0x1263698 VA: 0x1263698
	private void SetPlayerInstructionIndex(TacticsController.TacticsInstructionRole role, byte playerIx) { }

	// RVA: 0x12635CC Offset: 0x12635CC VA: 0x12635CC
	private void SetPlayerInstructionID(TacticsController.TacticsInstructionRole role, int playerID) { }

	// RVA: 0x12639F0 Offset: 0x12639F0 VA: 0x12639F0
	private TacticsController.TacticSwapType GetSwapType(TacticsController.TacticsUsage player1Area, TacticsController.TacticsUsage player2Area) { }

	// RVA: 0x1263A9C Offset: 0x1263A9C VA: 0x1263A9C
	public void SwapPlayer(TacticsPlayer player1, TacticsPlayer player2) { }

	// RVA: 0x1263F90 Offset: 0x1263F90 VA: 0x1263F90
	private void AddPlayerToSquad(int addPlayerID, int removePlayerID) { }

	// RVA: 0x1264020 Offset: 0x1264020 VA: 0x1264020
	private void AddPlayerToLineup(int playerID, int lineupIndex) { }

	// RVA: 0x126420C Offset: 0x126420C VA: 0x126420C
	public bool SwapPlayersMatch(TacticsPlayer player1, TacticsPlayer player2) { }

	// RVA: 0x1263E34 Offset: 0x1263E34 VA: 0x1263E34
	private void SwapInstructionRoleIndex(TacticsPlayer player1, TacticsPlayer player2) { }

	// RVA: 0x1263C54 Offset: 0x1263C54 VA: 0x1263C54
	private void SwapInstructionRoles(TacticsPlayer player1, TacticsPlayer player2) { }

	// RVA: 0x126343C Offset: 0x126343C VA: 0x126343C
	private void AddInstructionRole(TacticsController.TacticsInstructionRole role, int playerID) { }

	// RVA: 0x1263E08 Offset: 0x1263E08 VA: 0x1263E08
	private void SwapTacticsArea(TacticsPlayer player1, TacticsPlayer player2) { }

	// RVA: 0x12627BC Offset: 0x12627BC VA: 0x12627BC
	private void SetTacticsAreas() { }

	// RVA: 0x1264740 Offset: 0x1264740 VA: 0x1264740
	public void AutoPickTeam() { }

	// RVA: 0x1264B0C Offset: 0x1264B0C VA: 0x1264B0C
	public static int SwitchPosXFormationData(int posX) { }

	// RVA: 0x1260A44 Offset: 0x1260A44 VA: 0x1260A44
	public void .ctor() { }

	// RVA: 0x1264B24 Offset: 0x1264B24 VA: 0x1264B24
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59E94 Offset: 0xE59E94 VA: 0xE59E94
	// RVA: 0x1264B28 Offset: 0x1264B28 VA: 0x1264B28
	private bool <ConfirmedTactics>b__44_0(int i) { }
}

// Namespace: 
