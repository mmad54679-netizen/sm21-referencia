// namespace: (global)
// kind: class
// source: dump.cs lines 455736-455821

public class cSoccerEngine // TypeDefIndex: 8786
{
	// Fields
	public static cSoccerEngine instance; // 0x0
	public SeController seController; // 0x10
	public const float pitchLength = 104;
	public const float pitchWidth = 78;
	public const float pitchHalfLength = 52;
	public const float pitchHalfWidth = 39;
	public const float pitchThirdLength = 34.666668;
	public const float pitchQuarterLength = 26;
	public const float pitchQuarterWidth = 19.5;
	public const float goalDepth = 1.8;
	public const float goalY = 7.32;
	public const float goalZ = 2.44;
	public const float linesmenOffset = 1.5;
	public cPlaces places; // 0x18
	public cMatch match; // 0x20
	public cMatchStats matchStats; // 0x28
	public cReferee referee; // 0x30
	public cMatchSetup matchSetup; // 0x38
	public cInjuries injuries; // 0x40
	public cRand rand; // 0x48
	public static Dictionary<string, float> skillSkews; // 0x8
	private const float KNEE_SLIDE_CHANCE = 1;
	private const float CHEST_SLIDE_CHANCE = 1;
	private const float ARMS_OUT_CHANCE = 1;
	private const float HANDS_OUT_CHANCE = 1;
	private const float POINT_TO_SKY_CHANCE = 1;
	private const float CAN_YOU_HEAR_ME_CHANCE = 0.3;
	private const float AEROPLANE_CHANCE = 1;
	private const float ARMS_DOWN_CHANCE = 1;
	private const float HEART_CHANCE = 0.5;
	private const float HANDS_BEHIND_HEAD_CHANCE = 0.7;
	private const float SHUSH_CHANCE = 0.3;
	private const float TELEPHONE_CHANCE = 0.5;
	private const float SUCK_THUMB_CHANCE = 0.5;
	public Dictionary<cSoccerEngine.celebTypes, float> celebrationChances; // 0x50
	private const float TOTAL_CELEBRATION_CHANCE = 9.8;
	private const float FLOURISH_CHEERING_CHANCE = 1;
	private const float FLOURISH_CLAPPING_CHANCE = 1;
	private const float FLOURISH_FIST_PUMP_CHANCE = 1;
	private const float FLOURISH_FLEX_CHANCE = 1;
	private const float FLOURISH_NUMBER1_CHANCE = 1;
	private const float FLOURISH_KISS_FINGER_CHANCE = 1;
	private const float FLOURISH_MEXICAN_WAVE_CHANCE = 1;
	public Dictionary<cSoccerEngine.flourishTypes, float> flourishChances; // 0x58
	private const float TOTAL_FLOURISH_CHANCE = 7;
	private const float BACKGROUND_FLOURISH_ARMS_UP_CHANCE = 1;
	private const float BACKGROUND_FLOURISH_ARMS_OUT_CHANCE = 1;
	private const float BACKGROUND_FLOURISH_PUMP_CHANCE = 1;
	private const float BACKGROUND_FLOURISH_FIST_PUMP_CHANCE = 1;
	public Dictionary<cSoccerEngine.backgroundFlourishTypes, float> backGroundFlourishChances; // 0x60
	private const float TOTAL_BACKGROUND_FLOURISH_CHANCE = 4;

	// Methods

	// RVA: 0x109BCE4 Offset: 0x109BCE4 VA: 0x109BCE4
	public void .ctor(int seed, SeController seController) { }

	// RVA: 0x109CA50 Offset: 0x109CA50 VA: 0x109CA50
	public cSoccerEngine.celebTypes GetRandomCelebration() { }

	// RVA: 0x109CB74 Offset: 0x109CB74 VA: 0x109CB74
	public cSoccerEngine.flourishTypes GetRandomFlourish() { }

	// RVA: 0x109CC8C Offset: 0x109CC8C VA: 0x109CC8C
	public cSoccerEngine.backgroundFlourishTypes GetRandomBackgroundFlourish() { }

	// RVA: 0x109CDA4 Offset: 0x109CDA4 VA: 0x109CDA4
	public string otherTeam(string homeAway) { }

	// RVA: 0x1092A30 Offset: 0x1092A30 VA: 0x1092A30
	public bool inPenaltyArea(v3d pos, int goalDirection) { }

	// RVA: 0x109CE10 Offset: 0x109CE10 VA: 0x109CE10
	public bool isOnPitch(v3d pos, float delta = 0) { }

	// RVA: 0x109C100 Offset: 0x109C100 VA: 0x109C100
	public void createPlaces() { }

	// RVA: 0x109CE7C Offset: 0x109CE7C VA: 0x109CE7C
	private static void .cctor() { }
}

// Namespace: 
