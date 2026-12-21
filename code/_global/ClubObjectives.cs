// namespace: (global)
// kind: class
// source: dump.cs lines 462437-462491

public class ClubObjectives // TypeDefIndex: 8938
{
	// Fields
	public const double LeaguePercentOfTopClubs = 0.4;
	public const double LeaguePercentOfMidToTopClubs = 0.6;
	public const double LeaguePercentOfLowToTopClubs = 0.8;
	public const int NumLeagueTitleChallengers = 3;
	public static List<ClubObjectivesData> StaticClubObjectives; // 0x0
	public static List<CompClubObjective> StaticCompObjectives; // 0x8
	public static List<FinancialObjective> StaticFinancialObjectives; // 0x10
	public static List<GrowthObjective> StaticGrowthObjectives; // 0x18

	// Methods

	// RVA: 0x148C9F4 Offset: 0x148C9F4 VA: 0x148C9F4
	public static void PopulateStaticClubObjectives() { }

	// RVA: 0x148CEAC Offset: 0x148CEAC VA: 0x148CEAC
	public static OverallObjective SetSeasonObjective() { }

	// RVA: 0x148CFD4 Offset: 0x148CFD4 VA: 0x148CFD4
	public static ClubObjectivesList PopulateClubObjectives(OverallObjective overallObjective) { }

	// RVA: 0x148D4C8 Offset: 0x148D4C8 VA: 0x148D4C8
	public static ClubObjectivesList PopulateCompObjectives(OverallObjective overallObjective, bool midSeason = False) { }

	// RVA: 0x148E6B4 Offset: 0x148E6B4 VA: 0x148E6B4
	private static bool IsTopInContinent(int percent) { }

	// RVA: 0x148DB08 Offset: 0x148DB08 VA: 0x148DB08
	private static ClubObjectivesList PopulateFinancialObjectives() { }

	// RVA: 0x148E0D0 Offset: 0x148E0D0 VA: 0x148E0D0
	private static ClubObjectivesList PopulateClubGrowthObjectives() { }

	// RVA: -1 Offset: -1
	public static void GetNewObjective<T>(T clubObjective) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1925214 Offset: 0x1925214 VA: 0x1925214
	|-ClubObjectives.GetNewObjective<object>
	*/

	// RVA: 0x148EA9C Offset: 0x148EA9C VA: 0x148EA9C
	public static string GetLongObjectiveSeasonID(string seasonid) { }

	// RVA: 0x148ECE0 Offset: 0x148ECE0 VA: 0x148ECE0
	public void .ctor() { }

	// RVA: 0x148ECE8 Offset: 0x148ECE8 VA: 0x148ECE8
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39658 Offset: 0xE39658 VA: 0xE39658
