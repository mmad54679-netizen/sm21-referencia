// namespace: (global)
// kind: class
// source: dump.cs lines 495726-496078

public class SQLiteService // TypeDefIndex: 9642
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE43F98 Offset: 0xE43F98 VA: 0xE43F98
	private int <SlotNumber>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE43FA8 Offset: 0xE43FA8 VA: 0xE43FA8
	private SQLiteConnection <dbConnection>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE43FB8 Offset: 0xE43FB8 VA: 0xE43FB8
	private GameDisciplinaryEventTbl <gameDisciplinaryEventTbl>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE43FC8 Offset: 0xE43FC8 VA: 0xE43FC8
	private GameInjuryEventTbl <gameInjuryEventTbl>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE43FD8 Offset: 0xE43FD8 VA: 0xE43FD8
	private GameSubEventTbl <gameSubEventTbl>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE43FE8 Offset: 0xE43FE8 VA: 0xE43FE8
	private GameGoalEventTbl <gameGoalEventTbl>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE43FF8 Offset: 0xE43FF8 VA: 0xE43FF8
	private GameAssistEventTbl <gameAssistEventTbl>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE44008 Offset: 0xE44008 VA: 0xE44008
	private FixtureTbl <fixtureTbl>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE44018 Offset: 0xE44018 VA: 0xE44018
	private FixtureClubTbl <fixtureClubTbl>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE44028 Offset: 0xE44028 VA: 0xE44028
	private List<int> <PlayerStaticAdd>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE44038 Offset: 0xE44038 VA: 0xE44038
	private List<int> <PlayerStaticUpdate>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE44048 Offset: 0xE44048 VA: 0xE44048
	private PlayerStaticTbl <playerStaticDataTbl>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE44058 Offset: 0xE44058 VA: 0xE44058
	private CareerItemTbl <careerTbl>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE44068 Offset: 0xE44068 VA: 0xE44068
	private PlayerAwardTbl <playerAwardTbl>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE44078 Offset: 0xE44078 VA: 0xE44078
	private PlayerInjuryTbl <playerInjuryTbl>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE44088 Offset: 0xE44088 VA: 0xE44088
	private PlayerInjuryHistoryTbl <playerInjuryHistoryTbl>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE44098 Offset: 0xE44098 VA: 0xE44098
	private RetiredPlayerTbl <retiredPlayerTbl>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE440A8 Offset: 0xE440A8 VA: 0xE440A8
	private BidTbl <bidTbl>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE440B8 Offset: 0xE440B8 VA: 0xE440B8
	private ContractInfoTbl <contractInfoTbl>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE440C8 Offset: 0xE440C8 VA: 0xE440C8
	private LoanProfileTbl <loanProfileTbl>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE440D8 Offset: 0xE440D8 VA: 0xE440D8
	private RatingBandingGroupTbl <ratingBandingGroupTbl>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE440E8 Offset: 0xE440E8 VA: 0xE440E8
	private SquadProfileTbl <squadProfileTbl>k__BackingField; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE440F8 Offset: 0xE440F8 VA: 0xE440F8
	private TransferHistoryTbl <transferHistoryTbl>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE44108 Offset: 0xE44108 VA: 0xE44108
	private TransferProfileTbl <transferProfileTbl>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE44118 Offset: 0xE44118 VA: 0xE44118
	private FreeAgentTbl <freeAgentTbl>k__BackingField; // 0xD0
	internal BestTeamAwardTbl bestTeamAwardTbl; // 0xD8
	internal TrainingDrillsLogTbl trainingDrillsTbl; // 0xE0

	// Properties
	private int SlotNumber { get; set; }
	private SQLiteConnection dbConnection { get; set; }
	internal GameDisciplinaryEventTbl gameDisciplinaryEventTbl { get; set; }
	internal GameInjuryEventTbl gameInjuryEventTbl { get; set; }
	internal GameSubEventTbl gameSubEventTbl { get; set; }
	internal GameGoalEventTbl gameGoalEventTbl { get; set; }
	internal GameAssistEventTbl gameAssistEventTbl { get; set; }
	internal FixtureTbl fixtureTbl { get; set; }
	internal FixtureClubTbl fixtureClubTbl { get; set; }
	internal List<int> PlayerStaticAdd { get; set; }
	internal List<int> PlayerStaticUpdate { get; set; }
	private PlayerStaticTbl playerStaticDataTbl { get; set; }
	internal CareerItemTbl careerTbl { get; set; }
	internal PlayerAwardTbl playerAwardTbl { get; set; }
	internal PlayerInjuryTbl playerInjuryTbl { get; set; }
	internal PlayerInjuryHistoryTbl playerInjuryHistoryTbl { get; set; }
	internal RetiredPlayerTbl retiredPlayerTbl { get; set; }
	internal BidTbl bidTbl { get; set; }
	internal ContractInfoTbl contractInfoTbl { get; set; }
	internal LoanProfileTbl loanProfileTbl { get; set; }
	internal RatingBandingGroupTbl ratingBandingGroupTbl { get; set; }
	internal SquadProfileTbl squadProfileTbl { get; set; }
	internal TransferHistoryTbl transferHistoryTbl { get; set; }
	internal TransferProfileTbl transferProfileTbl { get; set; }
	internal FreeAgentTbl freeAgentTbl { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE56B14 Offset: 0xE56B14 VA: 0xE56B14
	// RVA: 0x1749BEC Offset: 0x1749BEC VA: 0x1749BEC
	private int get_SlotNumber() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B24 Offset: 0xE56B24 VA: 0xE56B24
	// RVA: 0x1749BF4 Offset: 0x1749BF4 VA: 0x1749BF4
	private void set_SlotNumber(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B34 Offset: 0xE56B34 VA: 0xE56B34
	// RVA: 0x1749BFC Offset: 0x1749BFC VA: 0x1749BFC
	private SQLiteConnection get_dbConnection() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B44 Offset: 0xE56B44 VA: 0xE56B44
	// RVA: 0x1749C04 Offset: 0x1749C04 VA: 0x1749C04
	private void set_dbConnection(SQLiteConnection value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B54 Offset: 0xE56B54 VA: 0xE56B54
	// RVA: 0x1749C0C Offset: 0x1749C0C VA: 0x1749C0C
	internal GameDisciplinaryEventTbl get_gameDisciplinaryEventTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B64 Offset: 0xE56B64 VA: 0xE56B64
	// RVA: 0x1749C14 Offset: 0x1749C14 VA: 0x1749C14
	internal void set_gameDisciplinaryEventTbl(GameDisciplinaryEventTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B74 Offset: 0xE56B74 VA: 0xE56B74
	// RVA: 0x1749C1C Offset: 0x1749C1C VA: 0x1749C1C
	internal GameInjuryEventTbl get_gameInjuryEventTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B84 Offset: 0xE56B84 VA: 0xE56B84
	// RVA: 0x1749C24 Offset: 0x1749C24 VA: 0x1749C24
	internal void set_gameInjuryEventTbl(GameInjuryEventTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56B94 Offset: 0xE56B94 VA: 0xE56B94
	// RVA: 0x1749C2C Offset: 0x1749C2C VA: 0x1749C2C
	internal GameSubEventTbl get_gameSubEventTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BA4 Offset: 0xE56BA4 VA: 0xE56BA4
	// RVA: 0x1749C34 Offset: 0x1749C34 VA: 0x1749C34
	internal void set_gameSubEventTbl(GameSubEventTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BB4 Offset: 0xE56BB4 VA: 0xE56BB4
	// RVA: 0x1749C3C Offset: 0x1749C3C VA: 0x1749C3C
	internal GameGoalEventTbl get_gameGoalEventTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BC4 Offset: 0xE56BC4 VA: 0xE56BC4
	// RVA: 0x1749C44 Offset: 0x1749C44 VA: 0x1749C44
	internal void set_gameGoalEventTbl(GameGoalEventTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BD4 Offset: 0xE56BD4 VA: 0xE56BD4
	// RVA: 0x1749C4C Offset: 0x1749C4C VA: 0x1749C4C
	internal GameAssistEventTbl get_gameAssistEventTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BE4 Offset: 0xE56BE4 VA: 0xE56BE4
	// RVA: 0x1749C54 Offset: 0x1749C54 VA: 0x1749C54
	internal void set_gameAssistEventTbl(GameAssistEventTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56BF4 Offset: 0xE56BF4 VA: 0xE56BF4
	// RVA: 0x1749C5C Offset: 0x1749C5C VA: 0x1749C5C
	internal FixtureTbl get_fixtureTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C04 Offset: 0xE56C04 VA: 0xE56C04
	// RVA: 0x1749C64 Offset: 0x1749C64 VA: 0x1749C64
	internal void set_fixtureTbl(FixtureTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C14 Offset: 0xE56C14 VA: 0xE56C14
	// RVA: 0x1749C6C Offset: 0x1749C6C VA: 0x1749C6C
	internal FixtureClubTbl get_fixtureClubTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C24 Offset: 0xE56C24 VA: 0xE56C24
	// RVA: 0x1749C74 Offset: 0x1749C74 VA: 0x1749C74
	internal void set_fixtureClubTbl(FixtureClubTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C34 Offset: 0xE56C34 VA: 0xE56C34
	// RVA: 0x1749C7C Offset: 0x1749C7C VA: 0x1749C7C
	internal List<int> get_PlayerStaticAdd() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C44 Offset: 0xE56C44 VA: 0xE56C44
	// RVA: 0x1749C84 Offset: 0x1749C84 VA: 0x1749C84
	internal void set_PlayerStaticAdd(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C54 Offset: 0xE56C54 VA: 0xE56C54
	// RVA: 0x1749C8C Offset: 0x1749C8C VA: 0x1749C8C
	internal List<int> get_PlayerStaticUpdate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C64 Offset: 0xE56C64 VA: 0xE56C64
	// RVA: 0x1749C94 Offset: 0x1749C94 VA: 0x1749C94
	internal void set_PlayerStaticUpdate(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C74 Offset: 0xE56C74 VA: 0xE56C74
	// RVA: 0x1749C9C Offset: 0x1749C9C VA: 0x1749C9C
	private PlayerStaticTbl get_playerStaticDataTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C84 Offset: 0xE56C84 VA: 0xE56C84
	// RVA: 0x1749CA4 Offset: 0x1749CA4 VA: 0x1749CA4
	private void set_playerStaticDataTbl(PlayerStaticTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56C94 Offset: 0xE56C94 VA: 0xE56C94
	// RVA: 0x1749CAC Offset: 0x1749CAC VA: 0x1749CAC
	internal CareerItemTbl get_careerTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CA4 Offset: 0xE56CA4 VA: 0xE56CA4
	// RVA: 0x1749CB4 Offset: 0x1749CB4 VA: 0x1749CB4
	internal void set_careerTbl(CareerItemTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CB4 Offset: 0xE56CB4 VA: 0xE56CB4
	// RVA: 0x1749CBC Offset: 0x1749CBC VA: 0x1749CBC
	internal PlayerAwardTbl get_playerAwardTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CC4 Offset: 0xE56CC4 VA: 0xE56CC4
	// RVA: 0x1749CC4 Offset: 0x1749CC4 VA: 0x1749CC4
	internal void set_playerAwardTbl(PlayerAwardTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CD4 Offset: 0xE56CD4 VA: 0xE56CD4
	// RVA: 0x1749CCC Offset: 0x1749CCC VA: 0x1749CCC
	internal PlayerInjuryTbl get_playerInjuryTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CE4 Offset: 0xE56CE4 VA: 0xE56CE4
	// RVA: 0x1749CD4 Offset: 0x1749CD4 VA: 0x1749CD4
	internal void set_playerInjuryTbl(PlayerInjuryTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56CF4 Offset: 0xE56CF4 VA: 0xE56CF4
	// RVA: 0x1749CDC Offset: 0x1749CDC VA: 0x1749CDC
	internal PlayerInjuryHistoryTbl get_playerInjuryHistoryTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D04 Offset: 0xE56D04 VA: 0xE56D04
	// RVA: 0x1749CE4 Offset: 0x1749CE4 VA: 0x1749CE4
	internal void set_playerInjuryHistoryTbl(PlayerInjuryHistoryTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D14 Offset: 0xE56D14 VA: 0xE56D14
	// RVA: 0x1749CEC Offset: 0x1749CEC VA: 0x1749CEC
	internal RetiredPlayerTbl get_retiredPlayerTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D24 Offset: 0xE56D24 VA: 0xE56D24
	// RVA: 0x1749CF4 Offset: 0x1749CF4 VA: 0x1749CF4
	internal void set_retiredPlayerTbl(RetiredPlayerTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D34 Offset: 0xE56D34 VA: 0xE56D34
	// RVA: 0x1749CFC Offset: 0x1749CFC VA: 0x1749CFC
	internal BidTbl get_bidTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D44 Offset: 0xE56D44 VA: 0xE56D44
	// RVA: 0x1749D04 Offset: 0x1749D04 VA: 0x1749D04
	internal void set_bidTbl(BidTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D54 Offset: 0xE56D54 VA: 0xE56D54
	// RVA: 0x1749D0C Offset: 0x1749D0C VA: 0x1749D0C
	internal ContractInfoTbl get_contractInfoTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D64 Offset: 0xE56D64 VA: 0xE56D64
	// RVA: 0x1749D14 Offset: 0x1749D14 VA: 0x1749D14
	internal void set_contractInfoTbl(ContractInfoTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D74 Offset: 0xE56D74 VA: 0xE56D74
	// RVA: 0x1749D1C Offset: 0x1749D1C VA: 0x1749D1C
	internal LoanProfileTbl get_loanProfileTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D84 Offset: 0xE56D84 VA: 0xE56D84
	// RVA: 0x1749D24 Offset: 0x1749D24 VA: 0x1749D24
	internal void set_loanProfileTbl(LoanProfileTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56D94 Offset: 0xE56D94 VA: 0xE56D94
	// RVA: 0x1749D2C Offset: 0x1749D2C VA: 0x1749D2C
	internal RatingBandingGroupTbl get_ratingBandingGroupTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DA4 Offset: 0xE56DA4 VA: 0xE56DA4
	// RVA: 0x1749D34 Offset: 0x1749D34 VA: 0x1749D34
	internal void set_ratingBandingGroupTbl(RatingBandingGroupTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DB4 Offset: 0xE56DB4 VA: 0xE56DB4
	// RVA: 0x1749D3C Offset: 0x1749D3C VA: 0x1749D3C
	internal SquadProfileTbl get_squadProfileTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DC4 Offset: 0xE56DC4 VA: 0xE56DC4
	// RVA: 0x1749D44 Offset: 0x1749D44 VA: 0x1749D44
	internal void set_squadProfileTbl(SquadProfileTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DD4 Offset: 0xE56DD4 VA: 0xE56DD4
	// RVA: 0x1749D4C Offset: 0x1749D4C VA: 0x1749D4C
	internal TransferHistoryTbl get_transferHistoryTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DE4 Offset: 0xE56DE4 VA: 0xE56DE4
	// RVA: 0x1749D54 Offset: 0x1749D54 VA: 0x1749D54
	internal void set_transferHistoryTbl(TransferHistoryTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56DF4 Offset: 0xE56DF4 VA: 0xE56DF4
	// RVA: 0x1749D5C Offset: 0x1749D5C VA: 0x1749D5C
	internal TransferProfileTbl get_transferProfileTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56E04 Offset: 0xE56E04 VA: 0xE56E04
	// RVA: 0x1749D64 Offset: 0x1749D64 VA: 0x1749D64
	internal void set_transferProfileTbl(TransferProfileTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE56E14 Offset: 0xE56E14 VA: 0xE56E14
	// RVA: 0x1749D6C Offset: 0x1749D6C VA: 0x1749D6C
	internal FreeAgentTbl get_freeAgentTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE56E24 Offset: 0xE56E24 VA: 0xE56E24
	// RVA: 0x1749D74 Offset: 0x1749D74 VA: 0x1749D74
	internal void set_freeAgentTbl(FreeAgentTbl value) { }

	// RVA: 0x1749D7C Offset: 0x1749D7C VA: 0x1749D7C
	internal void Start(int slotNumber) { }

	// RVA: 0x174A3D4 Offset: 0x174A3D4 VA: 0x174A3D4
	internal void OpenConnection(int slotNumber) { }

	// RVA: 0x174A49C Offset: 0x174A49C VA: 0x174A49C
	internal void CloseConnection() { }

	// RVA: 0x174A4C8 Offset: 0x174A4C8 VA: 0x174A4C8
	internal void CloseConnectionWithGarbageCollection() { }

	// RVA: 0x174A580 Offset: 0x174A580 VA: 0x174A580
	public void BeginTransaction() { }

	// RVA: 0x174A598 Offset: 0x174A598 VA: 0x174A598
	public void EndTransaction() { }

	// RVA: 0x174A384 Offset: 0x174A384 VA: 0x174A384
	private void CreateDB() { }

	// RVA: 0x174A758 Offset: 0x174A758 VA: 0x174A758
	private void CreateTransferTables() { }

	// RVA: 0x174A650 Offset: 0x174A650 VA: 0x174A650
	private void CreatePlayerTables() { }

	// RVA: 0x174A7F4 Offset: 0x174A7F4 VA: 0x174A7F4
	public void CreateInjuryTbl() { }

	// RVA: 0x174A6CC Offset: 0x174A6CC VA: 0x174A6CC
	internal void CreateFixtureTables() { }

	// RVA: 0x174A810 Offset: 0x174A810 VA: 0x174A810
	private void DeleteFixtureTables() { }

	// RVA: 0x174A8F8 Offset: 0x174A8F8 VA: 0x174A8F8
	public void RemoveAllSingleSeasonData() { }

	// RVA: 0x1749E24 Offset: 0x1749E24 VA: 0x1749E24
	private bool OpenSQLite(string databaseName) { }

	// RVA: 0x174A940 Offset: 0x174A940 VA: 0x174A940
	public void DeleteDB(int slotNumber) { }

	// RVA: 0x174AB40 Offset: 0x174AB40 VA: 0x174AB40
	public void CopyDB(int sourceSlot, int destSlot) { }

	// RVA: 0x174B15C Offset: 0x174B15C VA: 0x174B15C
	public void SaveDBToTemp() { }

	// RVA: 0x174B1D0 Offset: 0x174B1D0 VA: 0x174B1D0
	internal void Persist() { }

	// RVA: 0x174B688 Offset: 0x174B688 VA: 0x174B688
	internal void RestoreAll() { }

	// RVA: 0x174B8A4 Offset: 0x174B8A4 VA: 0x174B8A4
	public void Add(eSQLiteTbl eSqLiteTbl, TransferProfileData transferProfileData, short clubId, bool isOriginal) { }

	// RVA: 0x174B928 Offset: 0x174B928 VA: 0x174B928
	public bool Add(eSQLiteTbl eSqLiteTbl, Transfer _transfer) { }

	// RVA: 0x174B95C Offset: 0x174B95C VA: 0x174B95C
	public void .ctor() { }
}

// Namespace: 
