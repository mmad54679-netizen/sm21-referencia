// namespace: (global)
// kind: class
// source: dump.cs lines 453323-453393

public class cMatchSetup // TypeDefIndex: 8704
{
	// Fields
	public cPeriods periods; // 0x10
	public const int NUM_STARTING_PLAYERS = 11;
	public const int NUM_SUB_PLAYERS = 7;
	public const int NUM_SUBS_PERMITTED = 3;
	public const float CONST_TIMING_KO = 1;
	public const float CONST_TIMING_HT = 2;
	public const float CONST_TIMING_FT = 3;
	public const float CONST_TIMING_ETKO = 4;
	public const float CONST_TIMING_ETHT = 5;
	public const float CONST_TIMING_ETFT = 6;
	public const float CROSS_WEIGHT = 800;
	public const float CLEAR_WEIGHT = 565;
	public const float CLEAR_PANIC_WEIGHT = 65;
	public const float CLEAR_PANIC_CHANCE = 0.3;
	public const float PASS_WEIGHT = 60;
	public const float BACKPASS_WEIGHT = 1600;
	public const float LONGBALL_WEIGHT = 1;
	public const float SPACEBALL_WEIGHT = 12.5;
	public const float HOLD_WEIGHT = 20000;
	public const float STANDOFF_WEIGHT = 200;
	public const float CATCH_WEIGHT = 1;
	public const float PUNCH_WEIGHT = 1;
	public const float DRIBBLE_WEIGHT = 1200;
	public const float SHOOT_WEIGHT = 1200;
	public const float HEADER_HEIGHT = 2.5;
	public const float SKILL_SKEW = 2;
	public const float MIN_FRESHNESS = 0.82;
	public const float MAX_FRESHNESS = 0.85;
	public const float FRESHNESS_UPDATE_TICK = 60;
	public static float ENERGY_DRIBBLE_THRESHOLD; // 0x0
	public static float ENERGY_DRIBBLE_IMPACT; // 0x4
	public static float ENERGY_OFF_BALL_RUN_THRESHOLD; // 0x8
	public static float ENERGY_TOP_SPEED_IMPACT; // 0xC
	public static float MODDED_CROSS_WEIGHT; // 0x10
	public static float MODDED_CLEAR_WEIGHT; // 0x14
	public static float MODDED_CLEAR_PANIC_WEIGHT; // 0x18
	public static float MODDED_PASS_WEIGHT; // 0x1C
	public static float MODDED_BACKPASS_WEIGHT; // 0x20
	public static float MODDED_LONGBALL_WEIGHT; // 0x24
	public static float MODDED_SPACEBALL_WEIGHT; // 0x28
	public static float MODDED_HOLD_WEIGHT; // 0x2C
	public static float MODDED_STANDOFF_WEIGHT; // 0x30
	public static float MODDED_CATCH_WEIGHT; // 0x34
	public static float MODDED_PUNCH_WEIGHT; // 0x38
	public static float MODDED_DRIBBLE_WEIGHT; // 0x3C
	public static float MODDED_SHOOT_WEIGHT; // 0x40
	public static Dictionary<int, string> goalTypes; // 0x48
	public static Dictionary<string, float> aiDefines; // 0x50
	public static Dictionary<string, float> movements; // 0x58
	public cMatchSetup.cDimensions dimensions; // 0x18
	public cMatchSetup.cKick kick; // 0x20
	public cMatchSetup.cTimings timings; // 0x28
	public List<cMatchSetup.cCorner> corners; // 0x30
	public List<List<cMatchSetup.cCornerPos>> cornerDefencePos; // 0x38

	// Methods

	// RVA: 0x110B590 Offset: 0x110B590 VA: 0x110B590
	public static void ModDecisionWeights(Tactics.PlayerRoles role) { }

	// RVA: 0x110BB1C Offset: 0x110BB1C VA: 0x110BB1C
	public void .ctor() { }

	// RVA: 0x110E2D0 Offset: 0x110E2D0 VA: 0x110E2D0
	private static void .cctor() { }
}

// Namespace: 
