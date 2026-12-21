// namespace: (global)
// kind: class
// source: dump.cs lines 478625-478996

public class Fixture // TypeDefIndex: 9354
{
	// Fields
	public short[] clubId; // 0x10
	public FixtureClub[] fixtureClubs; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE40480 Offset: 0xE40480 VA: 0xE40480
	private DateTime <Time>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE40490 Offset: 0xE40490 VA: 0xE40490
	private int <fixtureID>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE404A0 Offset: 0xE404A0 VA: 0xE404A0
	private bool <isPlayed>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE404B0 Offset: 0xE404B0 VA: 0xE404B0
	private int <dateoffset>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE404C0 Offset: 0xE404C0 VA: 0xE404C0
	private int <countryid>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE404D0 Offset: 0xE404D0 VA: 0xE404D0
	private int <competitiontype>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE404E0 Offset: 0xE404E0 VA: 0xE404E0
	private bool <finalCompetitionFixture>k__BackingField; // 0x3C
	[CompilerGeneratedAttribute] // RVA: 0xE404F0 Offset: 0xE404F0 VA: 0xE404F0
	private int <competitionid>k__BackingField; // 0x40
	public sbyte[] leg1Score; // 0x48
	public byte[] score; // 0x50
	public sbyte[] penalty; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE40500 Offset: 0xE40500 VA: 0xE40500
	private int <stadiumid>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE40510 Offset: 0xE40510 VA: 0xE40510
	private int <attendance>k__BackingField; // 0x64
	public int roundNumber; // 0x68
	public List<Goal> goal; // 0x70
	public List<Assist> assist; // 0x78
	public List<GameEvent> yellow; // 0x80
	public List<GameEvent> red; // 0x88
	public List<Injury> injury; // 0x90
	public List<Sub> sub; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE40520 Offset: 0xE40520 VA: 0xE40520
	private int <manofmatch>k__BackingField; // 0xA0

	// Properties
	public DateTime Time { get; set; }
	public int fixtureID { get; set; }
	public bool isPlayed { get; set; }
	public int dateoffset { get; set; }
	public int countryid { get; set; }
	public int competitiontype { get; set; }
	public bool finalCompetitionFixture { get; set; }
	public int competitionid { get; set; }
	public int stadiumid { get; set; }
	public int attendance { get; set; }
	public int manofmatch { get; set; }
	public bool IsPlayed { get; }
	public byte homeScore { get; }
	public byte awayScore { get; }
	public byte homePosession { get; }
	public byte awayPosession { get; }
	public byte homeShotsOnTarget { get; }
	public byte awayShotsOnTarget { get; }
	public short homePenalties { get; }
	public short awayPenalties { get; }
	public short homeClubId { get; }
	public short awayClubId { get; }
	public byte homeFormationId { get; }
	public byte awayFormationId { get; }
	public sbyte homePenalty { get; }
	public sbyte awayPenalty { get; }
	public byte homeActualScore { get; }
	public byte awayActualScore { get; }
	public FixturePlayer[] tm1 { get; }
	public FixturePlayer[] tm2 { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE50A60 Offset: 0xE50A60 VA: 0xE50A60
	// RVA: 0x15AC9B4 Offset: 0x15AC9B4 VA: 0x15AC9B4
	public DateTime get_Time() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50A70 Offset: 0xE50A70 VA: 0xE50A70
	// RVA: 0x15AC9BC Offset: 0x15AC9BC VA: 0x15AC9BC
	public void set_Time(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50A80 Offset: 0xE50A80 VA: 0xE50A80
	// RVA: 0x15AC9C4 Offset: 0x15AC9C4 VA: 0x15AC9C4
	public int get_fixtureID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50A90 Offset: 0xE50A90 VA: 0xE50A90
	// RVA: 0x15AC9CC Offset: 0x15AC9CC VA: 0x15AC9CC
	public void set_fixtureID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AA0 Offset: 0xE50AA0 VA: 0xE50AA0
	// RVA: 0x15AC9D4 Offset: 0x15AC9D4 VA: 0x15AC9D4
	public bool get_isPlayed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AB0 Offset: 0xE50AB0 VA: 0xE50AB0
	// RVA: 0x15AC9DC Offset: 0x15AC9DC VA: 0x15AC9DC
	public void set_isPlayed(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AC0 Offset: 0xE50AC0 VA: 0xE50AC0
	// RVA: 0x15AC9E8 Offset: 0x15AC9E8 VA: 0x15AC9E8
	public int get_dateoffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AD0 Offset: 0xE50AD0 VA: 0xE50AD0
	// RVA: 0x15AC9F0 Offset: 0x15AC9F0 VA: 0x15AC9F0
	public void set_dateoffset(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AE0 Offset: 0xE50AE0 VA: 0xE50AE0
	// RVA: 0x15AC9F8 Offset: 0x15AC9F8 VA: 0x15AC9F8
	public int get_countryid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50AF0 Offset: 0xE50AF0 VA: 0xE50AF0
	// RVA: 0x15ACA00 Offset: 0x15ACA00 VA: 0x15ACA00
	public void set_countryid(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B00 Offset: 0xE50B00 VA: 0xE50B00
	// RVA: 0x15ACA08 Offset: 0x15ACA08 VA: 0x15ACA08
	public int get_competitiontype() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B10 Offset: 0xE50B10 VA: 0xE50B10
	// RVA: 0x15ACA10 Offset: 0x15ACA10 VA: 0x15ACA10
	public void set_competitiontype(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B20 Offset: 0xE50B20 VA: 0xE50B20
	// RVA: 0x15ACA18 Offset: 0x15ACA18 VA: 0x15ACA18
	public bool get_finalCompetitionFixture() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B30 Offset: 0xE50B30 VA: 0xE50B30
	// RVA: 0x15ACA20 Offset: 0x15ACA20 VA: 0x15ACA20
	public void set_finalCompetitionFixture(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B40 Offset: 0xE50B40 VA: 0xE50B40
	// RVA: 0x15ACA2C Offset: 0x15ACA2C VA: 0x15ACA2C
	public int get_competitionid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B50 Offset: 0xE50B50 VA: 0xE50B50
	// RVA: 0x15ACA34 Offset: 0x15ACA34 VA: 0x15ACA34
	public void set_competitionid(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B60 Offset: 0xE50B60 VA: 0xE50B60
	// RVA: 0x15ACA3C Offset: 0x15ACA3C VA: 0x15ACA3C
	public int get_stadiumid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B70 Offset: 0xE50B70 VA: 0xE50B70
	// RVA: 0x15ACA44 Offset: 0x15ACA44 VA: 0x15ACA44
	public void set_stadiumid(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B80 Offset: 0xE50B80 VA: 0xE50B80
	// RVA: 0x15ACA4C Offset: 0x15ACA4C VA: 0x15ACA4C
	public int get_attendance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50B90 Offset: 0xE50B90 VA: 0xE50B90
	// RVA: 0x15ACA54 Offset: 0x15ACA54 VA: 0x15ACA54
	public void set_attendance(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50BA0 Offset: 0xE50BA0 VA: 0xE50BA0
	// RVA: 0x15ACA5C Offset: 0x15ACA5C VA: 0x15ACA5C
	public int get_manofmatch() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50BB0 Offset: 0xE50BB0 VA: 0xE50BB0
	// RVA: 0x15ACA64 Offset: 0x15ACA64 VA: 0x15ACA64
	public void set_manofmatch(int value) { }

	// RVA: 0x15ACA6C Offset: 0x15ACA6C VA: 0x15ACA6C
	public void .ctor() { }

	// RVA: 0x15ACB60 Offset: 0x15ACB60 VA: 0x15ACB60
	public void InitPreMatch() { }

	// RVA: 0x15ACCD8 Offset: 0x15ACCD8 VA: 0x15ACCD8
	internal void CreateEventLists() { }

	// RVA: 0x15ACB84 Offset: 0x15ACB84 VA: 0x15ACB84
	internal void CreateClubs() { }

	// RVA: 0x15ACE6C Offset: 0x15ACE6C VA: 0x15ACE6C
	public void .ctor(Fixture fixture) { }

	// RVA: 0x15AD084 Offset: 0x15AD084 VA: 0x15AD084
	public static bool op_Equality(Fixture f1, Fixture f2) { }

	// RVA: 0x15AD0A0 Offset: 0x15AD0A0 VA: 0x15AD0A0
	public static bool op_Inequality(Fixture f1, Fixture f2) { }

	// RVA: 0x15AD0D4 Offset: 0x15AD0D4 VA: 0x15AD0D4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x15AD21C Offset: 0x15AD21C VA: 0x15AD21C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x15AD298 Offset: 0x15AD298 VA: 0x15AD298
	public int goalsForPlayer(int playerID) { }

	// RVA: 0x15AD348 Offset: 0x15AD348 VA: 0x15AD348
	public int MinsForPlayer(int playerID) { }

	// RVA: 0x15AD3F8 Offset: 0x15AD3F8 VA: 0x15AD3F8
	public int PerformanceForPlayer(int playerID) { }

	// RVA: 0x15AD4A0 Offset: 0x15AD4A0 VA: 0x15AD4A0
	public void addAssist(int _playerId, int _time, int _type) { }

	// RVA: 0x15AD544 Offset: 0x15AD544 VA: 0x15AD544
	public void addGoal(Goal _Goal) { }

	// RVA: 0x15AD5AC Offset: 0x15AD5AC VA: 0x15AD5AC
	public int addGoal(int _PlayerId, int _Time, int _Type) { }

	// RVA: 0x15AD664 Offset: 0x15AD664 VA: 0x15AD664
	public void addInjury(int _playerId, int _time, int _length, int _type) { }

	// RVA: 0x15AD70C Offset: 0x15AD70C VA: 0x15AD70C
	public void addSub(int _playerOffId, int _playerOnId, int _time) { }

	// RVA: 0x15AD7B0 Offset: 0x15AD7B0 VA: 0x15AD7B0
	public void addYellow(int _playerId, int _time) { }

	// RVA: 0x15AD844 Offset: 0x15AD844 VA: 0x15AD844
	public int countYellowForPlayer(int _playerId) { }

	// RVA: 0x15AD950 Offset: 0x15AD950 VA: 0x15AD950
	public void addRed(int _playerId, int _time) { }

	// RVA: 0x15ADABC Offset: 0x15ADABC VA: 0x15ADABC
	public bool get_IsPlayed() { }

	// RVA: 0x15ADAC4 Offset: 0x15ADAC4 VA: 0x15ADAC4
	public bool IsForClub(short _clubid) { }

	// RVA: 0x15ADB10 Offset: 0x15ADB10 VA: 0x15ADB10
	public static byte GetFavouritesValue(short clubid) { }

	// RVA: 0x15ADCE0 Offset: 0x15ADCE0 VA: 0x15ADCE0
	public static byte GetFavouritesBasedOnValue(short ManagedClubID, short clubID2) { }

	// RVA: 0x15ADD10 Offset: 0x15ADD10 VA: 0x15ADD10
	public static bool IsFixtureForClub(Fixture fixture, int clubid) { }

	// RVA: 0x15ADD70 Offset: 0x15ADD70 VA: 0x15ADD70
	public static bool IsLeague(Fixture fixture) { }

	// RVA: 0x15ADD90 Offset: 0x15ADD90 VA: 0x15ADD90
	public static bool IsBigMatch(Fixture fixture) { }

	// RVA: 0x15AE060 Offset: 0x15AE060 VA: 0x15AE060
	public float GetPlayerShareOfMatch(int playerID) { }

	// RVA: 0x15AE478 Offset: 0x15AE478 VA: 0x15AE478
	public void UpdateClubStats(int _HorA, byte _Posession, byte _ShotsOnGoal, byte _ShotsOnTarget, byte _Corners) { }

	// RVA: 0x15AE4CC Offset: 0x15AE4CC VA: 0x15AE4CC
	public void setPosession(byte _Home, byte _Away) { }

	// RVA: 0x15AE528 Offset: 0x15AE528 VA: 0x15AE528
	public void setClubIds(short _HomeClub, short _AwayClub) { }

	// RVA: 0x15AE64C Offset: 0x15AE64C VA: 0x15AE64C
	public void setPenalties(sbyte _home, sbyte _away) { }

	// RVA: 0x15AE698 Offset: 0x15AE698 VA: 0x15AE698
	public void setleg1Score(sbyte _home, sbyte _away) { }

	// RVA: 0x15AE6E4 Offset: 0x15AE6E4 VA: 0x15AE6E4
	public byte get_homeScore() { }

	// RVA: 0x15AE718 Offset: 0x15AE718 VA: 0x15AE718
	public byte get_awayScore() { }

	// RVA: 0x15AE750 Offset: 0x15AE750 VA: 0x15AE750
	public void Score(int _Which, byte _Score) { }

	// RVA: 0x15AE78C Offset: 0x15AE78C VA: 0x15AE78C
	public void HomeScore(byte _x) { }

	// RVA: 0x15AE7C0 Offset: 0x15AE7C0 VA: 0x15AE7C0
	public void AwayScore(byte _x) { }

	// RVA: 0x15AE7F8 Offset: 0x15AE7F8 VA: 0x15AE7F8
	public byte get_homePosession() { }

	// RVA: 0x15AE834 Offset: 0x15AE834 VA: 0x15AE834
	public byte get_awayPosession() { }

	// RVA: 0x15AE874 Offset: 0x15AE874 VA: 0x15AE874
	public byte get_homeShotsOnTarget() { }

	// RVA: 0x15AE8B0 Offset: 0x15AE8B0 VA: 0x15AE8B0
	public byte get_awayShotsOnTarget() { }

	// RVA: 0x15AE8F0 Offset: 0x15AE8F0 VA: 0x15AE8F0
	public short get_homePenalties() { }

	// RVA: 0x15AE924 Offset: 0x15AE924 VA: 0x15AE924
	public short get_awayPenalties() { }

	// RVA: 0x15AE95C Offset: 0x15AE95C VA: 0x15AE95C
	public void HomeClubId(short _Id) { }

	// RVA: 0x15AE990 Offset: 0x15AE990 VA: 0x15AE990
	public void AwayClubId(short _Id) { }

	// RVA: 0x15AE9C8 Offset: 0x15AE9C8 VA: 0x15AE9C8
	public short clubid(int _Which) { }

	// RVA: 0x15ACE00 Offset: 0x15ACE00 VA: 0x15ACE00
	public short get_homeClubId() { }

	// RVA: 0x15ACE34 Offset: 0x15ACE34 VA: 0x15ACE34
	public short get_awayClubId() { }

	// RVA: 0x15AEA04 Offset: 0x15AEA04 VA: 0x15AEA04
	public byte get_homeFormationId() { }

	// RVA: 0x15AEA40 Offset: 0x15AEA40 VA: 0x15AEA40
	public byte get_awayFormationId() { }

	// RVA: 0x15AEA80 Offset: 0x15AEA80 VA: 0x15AEA80
	public void FormationId(int _Which, byte _formationId) { }

	// RVA: 0x15AEAC4 Offset: 0x15AEAC4 VA: 0x15AEAC4
	public sbyte get_homePenalty() { }

	// RVA: 0x15AEAF8 Offset: 0x15AEAF8 VA: 0x15AEAF8
	public sbyte get_awayPenalty() { }

	// RVA: 0x15AEB30 Offset: 0x15AEB30 VA: 0x15AEB30
	public byte get_homeActualScore() { }

	// RVA: 0x15AEBC0 Offset: 0x15AEBC0 VA: 0x15AEBC0
	public byte get_awayActualScore() { }

	// RVA: 0x15AEC50 Offset: 0x15AEC50 VA: 0x15AEC50
	public FixturePlayer[] get_tm1() { }

	// RVA: 0x15AEC8C Offset: 0x15AEC8C VA: 0x15AEC8C
	public FixturePlayer[] get_tm2() { }

	// RVA: 0x15AECCC Offset: 0x15AECCC VA: 0x15AECCC
	public void addToSQL() { }

	// RVA: 0x15AE0F8 Offset: 0x15AE0F8 VA: 0x15AE0F8
	public void RestoreClubsFromSQL() { }

	// RVA: 0x15AEF7C Offset: 0x15AEF7C VA: 0x15AEF7C
	public void RestoreFromSQL() { }

	// RVA: 0x15AF100 Offset: 0x15AF100 VA: 0x15AF100
	public void PersistSQL() { }

	// RVA: 0x15AEE94 Offset: 0x15AEE94 VA: 0x15AEE94
	public void ClearSQL() { }

	// RVA: 0x15AF120 Offset: 0x15AF120 VA: 0x15AF120
	public void DebugForceResult() { }

	// RVA: 0x15AF2F4 Offset: 0x15AF2F4 VA: 0x15AF2F4
	private bool WasPlayerSentOff(int playerId) { }

	// RVA: 0x15AF404 Offset: 0x15AF404 VA: 0x15AF404
	private bool WasPlayerInjured(int playerId) { }

	// RVA: 0x15AF40C Offset: 0x15AF40C VA: 0x15AF40C
	public FixtureHelper GetFixtureHelper() { }

	// RVA: 0x15AF414 Offset: 0x15AF414 VA: 0x15AF414
	public void PostMatch(DateTime fixturetime) { }

	// RVA: 0x15B182C Offset: 0x15B182C VA: 0x15B182C
	private void ReduceMatchBans() { }

	// RVA: 0x15B1CEC Offset: 0x15B1CEC VA: 0x15B1CEC
	public void PreFixture(DateTime fixturetime, bool replay = False) { }
}

// Namespace: 
