// namespace: (global)
// kind: class
// source: dump.cs lines 484272-484401

public class Attributes // TypeDefIndex: 9431
{
	// Fields
	public const int ATTR_MAX_PLAYER_RATING = 40;
	public const int CONST_ATTRIBUTE_MAX_VALUE = 29;
	public const int FOG_OF_WAR_EFFECT_MAX_RATING = 91;
	public static int[] allAttributesKeeper; // 0x0
	public static int[] allAttributesOutfield; // 0x8
	public static Dictionary<int, int> keeperAttributeTypes; // 0x10
	public static Dictionary<int, int> outfieldAttributeTypes; // 0x18
	public static List<int> defenderOnlyAttributes; // 0x20
	public static List<int> attackerOnlyAttributes; // 0x28
	private static Dictionary<int, string> attrConverterBase; // 0x30
	private static Dictionary<int, string> attrConverterOutfield; // 0x38
	private static Dictionary<int, string> attrConverterKeeper; // 0x40
	private static Dictionary<int, int> overallRatingMap; // 0x48
	public static Dictionary<GroupedGKAttributes, byte[]> gkGroupAttributes; // 0x50
	public static Dictionary<GroupedOutfieldAttributes, byte[]> outfieldGroupAttributes; // 0x58
	public static Dictionary<int, double[]> attributesByDescription; // 0x60

	// Methods

	// RVA: 0x1319CB0 Offset: 0x1319CB0 VA: 0x1319CB0
	public static double MapRating(double rating) { }

	// RVA: 0x1319D6C Offset: 0x1319D6C VA: 0x1319D6C
	public static string attributeIdToFullName(int attr, bool isKeeper) { }

	// RVA: 0x1319F50 Offset: 0x1319F50 VA: 0x1319F50
	public static Color32 getAttributeValueColour(int value) { }

	// RVA: 0x131A0F4 Offset: 0x131A0F4 VA: 0x131A0F4
	public static PlayerAttributes GetAttributesForDisplay(int playerid, AttrOpts opts) { }

	// RVA: 0x131A7CC Offset: 0x131A7CC VA: 0x131A7CC
	public static double[] GetAttributesForRadarChart(int playerid) { }

	// RVA: 0x131AA68 Offset: 0x131AA68 VA: 0x131AA68
	public static double GetTechnicalRating(PlayerAttributes attributes, bool isKeeper) { }

	// RVA: 0x131AB68 Offset: 0x131AB68 VA: 0x131AB68
	public static double GetMentalRating(PlayerAttributes attributes, bool isKeeper) { }

	// RVA: 0x131ABF4 Offset: 0x131ABF4 VA: 0x131ABF4
	public static double GetAttackingRating(PlayerAttributes attributes, bool isKeeper) { }

	// RVA: 0x131AD9C Offset: 0x131AD9C VA: 0x131AD9C
	public static double GetDefendingRating(PlayerAttributes attributes, bool isKeeper) { }

	// RVA: 0x131AF44 Offset: 0x131AF44 VA: 0x131AF44
	public static double GetPhysicalRating(PlayerAttributes attributes, bool isKeeper) { }

	// RVA: 0x131AFC4 Offset: 0x131AFC4 VA: 0x131AFC4
	public static List<string> GetRadarChartCategories(bool isKeeper) { }

	// RVA: 0x131B208 Offset: 0x131B208 VA: 0x131B208
	public static PlayerAttributes GetAttributesForPlayerSpotlight(int playerid, AttrOpts opts) { }

	// RVA: 0x131B2AC Offset: 0x131B2AC VA: 0x131B2AC
	public static PlayerAttributes GetAttributesForMatchEngine(int playerid, AttrOpts opts) { }

	// RVA: 0x131A270 Offset: 0x131A270 VA: 0x131A270
	public static PlayerAttributes SetAttributesForPlayer(int playerid, AttrOpts opts) { }

	// RVA: 0x131B6C4 Offset: 0x131B6C4 VA: 0x131B6C4
	public static PlayerAttributes SetAttributesForPlayer(AttrPlayerStruct playerdata, AttrOpts opts) { }

	// RVA: 0x131C450 Offset: 0x131C450 VA: 0x131C450
	public static float[] FogOfWarifyAttributes(int playerid, double playerRating, bool isKeeper, float[] attributes) { }

	// RVA: 0x131C5C4 Offset: 0x131C5C4 VA: 0x131C5C4
	public static List<int> GetAttributesAffectedByFogOfWar(int playerid, double playerRating, bool isKeeper, Nullable<float> revealAttributesEffect, float[] attributes) { }

	// RVA: 0x131B350 Offset: 0x131B350 VA: 0x131B350
	public static AttrPlayerStruct GetPlayerDataObj(int pid, AttrOpts opts) { }

	// RVA: 0x131BBA4 Offset: 0x131BBA4 VA: 0x131BBA4
	public static float[] GetGroupedPlayerAttributes(double[] attributes, double rating, int[] hiddenAttributes, int playerDesc, int age, int potential, bool showAttDef = False, bool fogOfWar = True) { }

	// RVA: 0x131D4C4 Offset: 0x131D4C4 VA: 0x131D4C4
	public static float attributeOutOf100(double value) { }

	// RVA: 0x131D4D4 Offset: 0x131D4D4 VA: 0x131D4D4
	public static double attributeOutOf20(float value) { }

	// RVA: 0x131CB7C Offset: 0x131CB7C VA: 0x131CB7C
	private static float[] GroupGKAttributes(double[] attributes, double rating, int[] hiddenAttributes, int age, int potential, bool showAttDef = False, bool fogOfWar = True) { }

	// RVA: 0x131CFA4 Offset: 0x131CFA4 VA: 0x131CFA4
	private static float[] GroupOutfieldAttributes(double[] attributes, double rating, int[] hiddenAttributes, int desc, int age, int potential, bool showAttDef = False, bool fogOfWar = True) { }

	// RVA: 0x131D4E4 Offset: 0x131D4E4 VA: 0x131D4E4
	private static double GetGKOverallRating(double[] attributes, double attacking, double defending, double rating, int age, int potential) { }

	// RVA: 0x131D5F8 Offset: 0x131D5F8 VA: 0x131D5F8
	private static double GetOutfieldOverallRating(double[] attributes, double attacking, double defending, double rating, int desc, int age, int potential) { }

	// RVA: 0x131BCB0 Offset: 0x131BCB0 VA: 0x131BCB0
	private static List<int[]> GetAttributeVotesOrderArray(string attrsstr) { }

	// RVA: 0x131BF24 Offset: 0x131BF24 VA: 0x131BF24
	public static int GetPlayerDescriptionFromPosition(int position) { }

	// RVA: 0x131C054 Offset: 0x131C054 VA: 0x131C054
	private static void SetAttributesByDescription(AttrPlayerStruct playerdata, AttrOpts opts) { }

	// RVA: 0x131D70C Offset: 0x131D70C VA: 0x131D70C
	public static int GetNumberOfVotedAttributesToUse(int playerrating, int desc) { }

	// RVA: 0x131D864 Offset: 0x131D864 VA: 0x131D864
	private static void SetAttribute(double[] attributes, int attrid, double attrrank, AttrPlayerStruct playerdata, int numberOfTopAttributes, int[] attrVoteOrder, bool doNotRound) { }

	// RVA: 0x131E540 Offset: 0x131E540 VA: 0x131E540
	private static double SkewAttributeOnRating(double rating, int maxdeduction) { }

	// RVA: 0x131E60C Offset: 0x131E60C VA: 0x131E60C
	private static double SkewAttributeOnRating(double rating, int maxdeduction, double start, double end) { }

	// RVA: 0x131E5F0 Offset: 0x131E5F0 VA: 0x131E5F0
	private static double SkewAttributeOnAge(int start, int end, double detriment) { }

	// RVA: 0x131E648 Offset: 0x131E648 VA: 0x131E648
	public void .ctor() { }

	// RVA: 0x131E650 Offset: 0x131E650 VA: 0x131E650
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39F78 Offset: 0xE39F78 VA: 0xE39F78
