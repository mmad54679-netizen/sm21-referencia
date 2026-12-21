// namespace: (global)
// kind: class
// source: dump.cs lines 464888-465054

public class SQLiteDataService // TypeDefIndex: 8989
{
	// Fields
	private SQLiteConnection dbConnection; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE3F240 Offset: 0xE3F240 VA: 0xE3F240
	private ClubDataTbl <clubDataTbl>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE3F250 Offset: 0xE3F250 VA: 0xE3F250
	private ContinentalCompEntrantDataTbl <continentalCompEntrantDataTbl>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE3F260 Offset: 0xE3F260 VA: 0xE3F260
	private ContinentalCompScheduleTbl <continentalCompScheduleTbl>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE3F270 Offset: 0xE3F270 VA: 0xE3F270
	private CupScheduleTbl <cupScheduleTbl>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE3F280 Offset: 0xE3F280 VA: 0xE3F280
	private LeagueDataTbl <leagueDataTbl>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE3F290 Offset: 0xE3F290 VA: 0xE3F290
	private LeagueScheduleTbl <leagueScheduleTbl>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE3F2A0 Offset: 0xE3F2A0 VA: 0xE3F2A0
	private StadiumBuildingTbl <stadiumBuildingTbl>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE3F2B0 Offset: 0xE3F2B0 VA: 0xE3F2B0
	private StadiumBuildTimesTbl <stadiumBuildTimesTbl>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE3F2C0 Offset: 0xE3F2C0 VA: 0xE3F2C0
	private StadiumPieceCapacitiesTbl <StadiumPieceCapacitiesTbl>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE3F2D0 Offset: 0xE3F2D0 VA: 0xE3F2D0
	private SuperCupEntrantDataTbl <SuperCupEntrantDataTbl>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE3F2E0 Offset: 0xE3F2E0 VA: 0xE3F2E0
	private TransferWindowTbl <transferWindowTbl>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE3F2F0 Offset: 0xE3F2F0 VA: 0xE3F2F0
	private TransferTierTbl <transferTierTbl>k__BackingField; // 0x70

	// Properties
	internal ClubDataTbl clubDataTbl { get; set; }
	internal ContinentalCompEntrantDataTbl continentalCompEntrantDataTbl { get; set; }
	internal ContinentalCompScheduleTbl continentalCompScheduleTbl { get; set; }
	internal CupScheduleTbl cupScheduleTbl { get; set; }
	internal LeagueDataTbl leagueDataTbl { get; set; }
	internal LeagueScheduleTbl leagueScheduleTbl { get; set; }
	internal StadiumBuildingTbl stadiumBuildingTbl { get; set; }
	internal StadiumBuildTimesTbl stadiumBuildTimesTbl { get; set; }
	internal StadiumPieceCapacitiesTbl StadiumPieceCapacitiesTbl { get; set; }
	internal SuperCupEntrantDataTbl SuperCupEntrantDataTbl { get; set; }
	internal TransferWindowTbl transferWindowTbl { get; set; }
	internal TransferTierTbl transferTierTbl { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4E924 Offset: 0xE4E924 VA: 0xE4E924
	// RVA: 0x174964C Offset: 0x174964C VA: 0x174964C
	internal ClubDataTbl get_clubDataTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E934 Offset: 0xE4E934 VA: 0xE4E934
	// RVA: 0x1749654 Offset: 0x1749654 VA: 0x1749654
	internal void set_clubDataTbl(ClubDataTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E944 Offset: 0xE4E944 VA: 0xE4E944
	// RVA: 0x174965C Offset: 0x174965C VA: 0x174965C
	internal ContinentalCompEntrantDataTbl get_continentalCompEntrantDataTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E954 Offset: 0xE4E954 VA: 0xE4E954
	// RVA: 0x1749664 Offset: 0x1749664 VA: 0x1749664
	internal void set_continentalCompEntrantDataTbl(ContinentalCompEntrantDataTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E964 Offset: 0xE4E964 VA: 0xE4E964
	// RVA: 0x174966C Offset: 0x174966C VA: 0x174966C
	internal ContinentalCompScheduleTbl get_continentalCompScheduleTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E974 Offset: 0xE4E974 VA: 0xE4E974
	// RVA: 0x1749674 Offset: 0x1749674 VA: 0x1749674
	internal void set_continentalCompScheduleTbl(ContinentalCompScheduleTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E984 Offset: 0xE4E984 VA: 0xE4E984
	// RVA: 0x174967C Offset: 0x174967C VA: 0x174967C
	internal CupScheduleTbl get_cupScheduleTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E994 Offset: 0xE4E994 VA: 0xE4E994
	// RVA: 0x1749684 Offset: 0x1749684 VA: 0x1749684
	internal void set_cupScheduleTbl(CupScheduleTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9A4 Offset: 0xE4E9A4 VA: 0xE4E9A4
	// RVA: 0x174968C Offset: 0x174968C VA: 0x174968C
	internal LeagueDataTbl get_leagueDataTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9B4 Offset: 0xE4E9B4 VA: 0xE4E9B4
	// RVA: 0x1749694 Offset: 0x1749694 VA: 0x1749694
	internal void set_leagueDataTbl(LeagueDataTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9C4 Offset: 0xE4E9C4 VA: 0xE4E9C4
	// RVA: 0x174969C Offset: 0x174969C VA: 0x174969C
	internal LeagueScheduleTbl get_leagueScheduleTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9D4 Offset: 0xE4E9D4 VA: 0xE4E9D4
	// RVA: 0x17496A4 Offset: 0x17496A4 VA: 0x17496A4
	internal void set_leagueScheduleTbl(LeagueScheduleTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9E4 Offset: 0xE4E9E4 VA: 0xE4E9E4
	// RVA: 0x17496AC Offset: 0x17496AC VA: 0x17496AC
	internal StadiumBuildingTbl get_stadiumBuildingTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4E9F4 Offset: 0xE4E9F4 VA: 0xE4E9F4
	// RVA: 0x17496B4 Offset: 0x17496B4 VA: 0x17496B4
	internal void set_stadiumBuildingTbl(StadiumBuildingTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA04 Offset: 0xE4EA04 VA: 0xE4EA04
	// RVA: 0x17496BC Offset: 0x17496BC VA: 0x17496BC
	internal StadiumBuildTimesTbl get_stadiumBuildTimesTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA14 Offset: 0xE4EA14 VA: 0xE4EA14
	// RVA: 0x17496C4 Offset: 0x17496C4 VA: 0x17496C4
	internal void set_stadiumBuildTimesTbl(StadiumBuildTimesTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA24 Offset: 0xE4EA24 VA: 0xE4EA24
	// RVA: 0x17496CC Offset: 0x17496CC VA: 0x17496CC
	internal StadiumPieceCapacitiesTbl get_StadiumPieceCapacitiesTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA34 Offset: 0xE4EA34 VA: 0xE4EA34
	// RVA: 0x17496D4 Offset: 0x17496D4 VA: 0x17496D4
	internal void set_StadiumPieceCapacitiesTbl(StadiumPieceCapacitiesTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA44 Offset: 0xE4EA44 VA: 0xE4EA44
	// RVA: 0x17496DC Offset: 0x17496DC VA: 0x17496DC
	internal SuperCupEntrantDataTbl get_SuperCupEntrantDataTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA54 Offset: 0xE4EA54 VA: 0xE4EA54
	// RVA: 0x17496E4 Offset: 0x17496E4 VA: 0x17496E4
	internal void set_SuperCupEntrantDataTbl(SuperCupEntrantDataTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA64 Offset: 0xE4EA64 VA: 0xE4EA64
	// RVA: 0x17496EC Offset: 0x17496EC VA: 0x17496EC
	internal TransferWindowTbl get_transferWindowTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA74 Offset: 0xE4EA74 VA: 0xE4EA74
	// RVA: 0x17496F4 Offset: 0x17496F4 VA: 0x17496F4
	internal void set_transferWindowTbl(TransferWindowTbl value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA84 Offset: 0xE4EA84 VA: 0xE4EA84
	// RVA: 0x17496FC Offset: 0x17496FC VA: 0x17496FC
	internal TransferTierTbl get_transferTierTbl() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4EA94 Offset: 0xE4EA94 VA: 0xE4EA94
	// RVA: 0x1749704 Offset: 0x1749704 VA: 0x1749704
	internal void set_transferTierTbl(TransferTierTbl value) { }

	// RVA: 0x174970C Offset: 0x174970C VA: 0x174970C
	private bool OpenSQLite(string DatabaseName) { }

	// RVA: 0x1749AA8 Offset: 0x1749AA8 VA: 0x1749AA8
	internal void Persist() { }

	// RVA: 0x1749B80 Offset: 0x1749B80 VA: 0x1749B80
	internal void RestoreAll() { }

	// RVA: 0x1749ADC Offset: 0x1749ADC VA: 0x1749ADC
	internal void Start() { }

	// RVA: 0x1749BB0 Offset: 0x1749BB0 VA: 0x1749BB0
	internal void CloseConnection() { }

	// RVA: 0x1749B2C Offset: 0x1749B2C VA: 0x1749B2C
	public void BeginTransaction() { }

	// RVA: 0x1749B44 Offset: 0x1749B44 VA: 0x1749B44
	public void EndTransaction() { }

	// RVA: 0x1749BDC Offset: 0x1749BDC VA: 0x1749BDC
	public void .ctor() { }
}

// Namespace: 
