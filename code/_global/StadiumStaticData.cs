// namespace: (global)
// kind: class
// source: dump.cs lines 470323-470393

public class StadiumStaticData // TypeDefIndex: 9128
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE3F700 Offset: 0xE3F700 VA: 0xE3F700
	private static Dictionary<short, StadiumStaticData.StadiumBuilding> <StadiumList>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE3F710 Offset: 0xE3F710 VA: 0xE3F710
	private static Dictionary<int, StadiumCapacities> <StadiumPieceCapacitiesList>k__BackingField; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE3F720 Offset: 0xE3F720 VA: 0xE3F720
	private static Dictionary<int, StadiumBuildTimes> <StadiumPieceConstructDaysList>k__BackingField; // 0x10
	private static bool isLoaded; // 0x18

	// Properties
	public static Dictionary<short, StadiumStaticData.StadiumBuilding> StadiumList { get; set; }
	public static Dictionary<int, StadiumCapacities> StadiumPieceCapacitiesList { get; set; }
	public static Dictionary<int, StadiumBuildTimes> StadiumPieceConstructDaysList { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4F8BC Offset: 0xE4F8BC VA: 0xE4F8BC
	// RVA: 0x1420F54 Offset: 0x1420F54 VA: 0x1420F54
	public static Dictionary<short, StadiumStaticData.StadiumBuilding> get_StadiumList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F8CC Offset: 0xE4F8CC VA: 0xE4F8CC
	// RVA: 0x1420FBC Offset: 0x1420FBC VA: 0x1420FBC
	public static void set_StadiumList(Dictionary<short, StadiumStaticData.StadiumBuilding> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F8DC Offset: 0xE4F8DC VA: 0xE4F8DC
	// RVA: 0x1421028 Offset: 0x1421028 VA: 0x1421028
	public static Dictionary<int, StadiumCapacities> get_StadiumPieceCapacitiesList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F8EC Offset: 0xE4F8EC VA: 0xE4F8EC
	// RVA: 0x1421090 Offset: 0x1421090 VA: 0x1421090
	public static void set_StadiumPieceCapacitiesList(Dictionary<int, StadiumCapacities> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F8FC Offset: 0xE4F8FC VA: 0xE4F8FC
	// RVA: 0x14210FC Offset: 0x14210FC VA: 0x14210FC
	public static Dictionary<int, StadiumBuildTimes> get_StadiumPieceConstructDaysList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F90C Offset: 0xE4F90C VA: 0xE4F90C
	// RVA: 0x1421164 Offset: 0x1421164 VA: 0x1421164
	public static void set_StadiumPieceConstructDaysList(Dictionary<int, StadiumBuildTimes> value) { }

	// RVA: 0x141103C Offset: 0x141103C VA: 0x141103C
	internal static void Load() { }

	// RVA: 0x14211D0 Offset: 0x14211D0 VA: 0x14211D0
	private static void LoadStadiumList() { }

	// RVA: 0x142156C Offset: 0x142156C VA: 0x142156C
	private static void LoadStadiumCapacitiesList() { }

	// RVA: 0x14218E4 Offset: 0x14218E4 VA: 0x14218E4
	private static void LoadStadiumConstructDaysList() { }

	// RVA: 0x1410890 Offset: 0x1410890 VA: 0x1410890
	public static int GetStadiumPieceCapacity(int level, StadiumGenerator.StadiumPos pos) { }

	// RVA: 0x1417AE4 Offset: 0x1417AE4 VA: 0x1417AE4
	public static int GetStadiumPieceBuildDays(int level, StadiumGenerator.StadiumPos pos) { }

	// RVA: 0x14110D8 Offset: 0x14110D8 VA: 0x14110D8
	public static StadiumStaticData.StadiumBuilding GetFallbackStadium(short clubID) { }

	// RVA: 0x1421C94 Offset: 0x1421C94 VA: 0x1421C94
	public void .ctor() { }

	// RVA: 0x1421C9C Offset: 0x1421C9C VA: 0x1421C9C
	private static void .cctor() { }
}

// Namespace: 
