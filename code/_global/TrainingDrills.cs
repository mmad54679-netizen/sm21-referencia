// namespace: (global)
// kind: class
// source: dump.cs lines 470896-471007

public class TrainingDrills // TypeDefIndex: 9141
{
	// Fields
	public const int DEFENSIVE_DRILL = 0;
	public const int ATTACKING_DRILL = 1;
	public const int PHYSICAL_DRILL = 2;
	public const int BASIC_ATTACKING = 0;
	public const int SET_PIECES = 1;
	public const int TECHNICAL_TRAINING = 2;
	public const int SHOOTING = 3;
	public const int PASSING = 4;
	public const int DRIBBLING = 5;
	public const int BASIC_DEFENDING = 6;
	public const int BASIC_GOALKEEPING = 7;
	public const int POSITIONING = 8;
	public const int TACKLING = 9;
	public const int ART_OF_DEFENDING = 10;
	public const int DEFENDING_CHARACTERISTICS = 11;
	public const int ADVANCED_GOALKEEPING = 12;
	public const int BASIC_PHYSICAL = 13;
	public const int LAPS_OF_THE_PITCH = 14;
	public const int BLEEP_TEST = 15;
	public const int WEIGHTS = 16;
	public const int JUMPING = 17;
	public const int SHUTTLE_RUNS = 18;
	public const int REST = 19;
	public static int[] basicDrills; // 0x0
	public static int[] goalKeeperDrills; // 0x8
	public static Dictionary<int, int> unlockableDrills; // 0x10
	public static Dictionary<int, int[]> drillAttributes; // 0x18
	public static Dictionary<int, float[]> drillFitnessMod; // 0x20
	public static Dictionary<int, float> drillInjuryChance; // 0x28
	public static List<int> attackingDrills; // 0x30
	public static List<int> defendingDrills; // 0x38
	public static List<int> physicalDrills; // 0x40

	// Methods

	// RVA: 0x1636180 Offset: 0x1636180 VA: 0x1636180
	public static Dictionary<int, int[]> getDrillAttributes() { }

	// RVA: 0x16361E8 Offset: 0x16361E8 VA: 0x16361E8
	public static float getInjuryChancePerDay(int day) { }

	// RVA: 0x1636460 Offset: 0x1636460 VA: 0x1636460
	public static float getInjuryChance(int drillid, int intensity) { }

	// RVA: 0x1636560 Offset: 0x1636560 VA: 0x1636560
	public static float getFitnessModPerDay(int day) { }

	// RVA: 0x16366C4 Offset: 0x16366C4 VA: 0x16366C4
	public static float getDrillFitnessMod(int drillid, int intensity = 0) { }

	// RVA: 0x163634C Offset: 0x163634C VA: 0x163634C
	public static float getDrillInjuryChance(int drillid, int intensity = 0) { }

	// RVA: 0x16367D8 Offset: 0x16367D8 VA: 0x16367D8
	public static string getDrillName(int drillid) { }

	// RVA: 0x1636BC4 Offset: 0x1636BC4 VA: 0x1636BC4
	public static string getDrillNameUntranslated(int drillid) { }

	// RVA: 0x1636C28 Offset: 0x1636C28 VA: 0x1636C28
	public static Sprite GetDrillSprite(int drillid) { }

	// RVA: 0x1636C98 Offset: 0x1636C98 VA: 0x1636C98
	public static int GetDrillType(int drillid) { }

	// RVA: 0x1636EB4 Offset: 0x1636EB4 VA: 0x1636EB4
	public static int Drill2FacilityID(int drillId) { }

	// RVA: 0x1636F88 Offset: 0x1636F88 VA: 0x1636F88
	public static bool IsBasicDrill(int drillid) { }

	// RVA: 0x1637010 Offset: 0x1637010 VA: 0x1637010
	public static bool IsGoalKeeperDrill(int drillid) { }

	// RVA: 0x1637098 Offset: 0x1637098 VA: 0x1637098
	public static int[] getBasicDrills() { }

	// RVA: 0x1637100 Offset: 0x1637100 VA: 0x1637100
	public static Dictionary<int, int> getUnlockableDrills() { }

	// RVA: 0x1637168 Offset: 0x1637168 VA: 0x1637168
	public static bool isDrillUnlocked(int drillid) { }

	// RVA: 0x163724C Offset: 0x163724C VA: 0x163724C
	public static int getSlotDrill(int slotid) { }

	// RVA: 0x16372E0 Offset: 0x16372E0 VA: 0x16372E0
	public static void selectDrill(int slotid, int drillid) { }

	// RVA: 0x1637384 Offset: 0x1637384 VA: 0x1637384
	public static void deselectDrill(int slotid) { }

	// RVA: 0x163741C Offset: 0x163741C VA: 0x163741C
	public static int getNumAttackDrillsSet() { }

	// RVA: 0x1637584 Offset: 0x1637584 VA: 0x1637584
	public static int getNumDefendingDrillsSet() { }

	// RVA: 0x16376EC Offset: 0x16376EC VA: 0x16376EC
	public static int getNumPhysicalDrillsSet() { }

	// RVA: 0x1637854 Offset: 0x1637854 VA: 0x1637854
	public void .ctor() { }

	// RVA: 0x163785C Offset: 0x163785C VA: 0x163785C
	private static void .cctor() { }
}

// Namespace: 
