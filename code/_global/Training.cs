// namespace: (global)
// kind: class
// source: dump.cs lines 470636-470855

public class Training // TypeDefIndex: 9138
{
	// Fields
	public const int DAYS_BETWEEN_TRAINING = 7;
	public const int IMPROVEMENTS_PER_DRILL = 5;
	public const int GK_IMPROVEMENTS_PER_DRILL = 1;
	public static int ATTRIBUTE_ALTERATION_CAP; // 0x0
	public static int ATTRIBUTE_TOTAL_CAP; // 0x4
	public const int PHYSICAL_ATTRIBUTE = 0;
	public const int DEFENDING_ATTRIBUTE = 1;
	public const int ATTACKING_ATTRIBUTE = 2;
	public const int GOALKEEPING_ATTRIBUTE = 3;
	public const int SETPIECES_ATTRIBUTE = 4;
	public const int TRAINING_MORNING = 0;
	public const int TRAINING_EARLY_AFTERNOON = 1;
	public const int TRAINING_LATE_AFTERNOON = 2;
	public const int INTENSITY_LOW = 0;
	public const int INTENSITY_MEDIUM = 1;
	public const int INTENSITY_HIGH = 2;
	public static float[] attrIncreases; // 0x8
	public static double[] injuryChances; // 0x10
	public static double[] fitnessMods; // 0x18
	public static int fitnessModsGK; // 0x20
	public static float facilityBoostAmount; // 0x24
	public static float untrainDecreaseAmount; // 0x28
	public static float restIncreaseAmount; // 0x2C
	public static float cohesionWeeklyDecreaseAmount; // 0x30
	public int TotalGameTime; // 0x10
	public static Dictionary<Training.TrainingSession, int> DrillFitnessBoosts; // 0x38
	public static Dictionary<int, double> STARTING_EXTRA_ATTRIBUTE_POINTS; // 0x40
	public static Dictionary<int, double> EXTRA_ATTRIBUTE_POINTS_LEVEL_MULTIPLIER; // 0x48
	public static Dictionary<int, double> BOOST_EXTRA_ATTRIBUTE_POINTS_PER_LEVEL; // 0x50
	public static int DEFENSIVE_DRILL_POSITION_MASK; // 0x58
	public static int ATTACKING_DRILL_POSITION_MASK; // 0x5C
	public static Dictionary<int, int[]> ATTRIBUTE_TRAINING_GROUPS; // 0x60
	public List<int> selectedDrills; // 0x18
	public Dictionary<int, List<int>> selectedDrillsByDay; // 0x20
	public Dictionary<int, float> drillLevel; // 0x28
	public Dictionary<int, float> branchBoostLevels; // 0x30
	public bool[] branchBoostUnlocks; // 0x38
	public double[] extraAttributePointsUnlocked; // 0x40
	private Dictionary<int, float[]> allPlayerAttributes; // 0x48
	private static Training _instance; // 0x68
	private Dictionary<int, List<int>> attributeIncrease; // 0x50

	// Methods

	// RVA: 0x13A5F14 Offset: 0x13A5F14 VA: 0x13A5F14
	public static void AdjustTrainingOnVersion() { }

	// RVA: 0x13A603C Offset: 0x13A603C VA: 0x13A603C
	public static bool ProcessIfNotMatchDay(int time) { }

	// RVA: 0x13A616C Offset: 0x13A616C VA: 0x13A616C
	public static bool Process() { }

	// RVA: 0x13A69B0 Offset: 0x13A69B0 VA: 0x13A69B0
	private static void SqlLogTraining() { }

	// RVA: 0x13A6A10 Offset: 0x13A6A10 VA: 0x13A6A10
	public static byte GetSessionConstant(Training.TrainingSession type) { }

	// RVA: 0x13A6A40 Offset: 0x13A6A40 VA: 0x13A6A40
	public static string GetSessionName(Training.TrainingSession type) { }

	// RVA: 0x13A6BF0 Offset: 0x13A6BF0 VA: 0x13A6BF0
	public static int GetSessionFitnessIncrease(Training.TrainingSession type) { }

	// RVA: 0x13A6CC4 Offset: 0x13A6CC4 VA: 0x13A6CC4
	public static float GetTrainingInjuryPronePercentage() { }

	// RVA: 0x13A6DBC Offset: 0x13A6DBC VA: 0x13A6DBC
	public static float GetCapacityDecrease() { }

	// RVA: 0x13A6E9C Offset: 0x13A6E9C VA: 0x13A6E9C
	public static float GetTrainingIncrease(int playerID, int[] sessionAmounts) { }

	// RVA: 0x13A7400 Offset: 0x13A7400 VA: 0x13A7400
	private static float UseDebugYouthAmount(float amount) { }

	// RVA: 0x13A7530 Offset: 0x13A7530 VA: 0x13A7530
	public static void ApplyTeamChemistryIncrease(float perc, int playerID) { }

	// RVA: 0x13A75B8 Offset: 0x13A75B8 VA: 0x13A75B8
	public static int GetPlayerTrainingChemistryIncrease(float perc, int playerID) { }

	// RVA: 0x13A76A4 Offset: 0x13A76A4 VA: 0x13A76A4
	public static void ApplyLoanedOutPlayerIncrease(int playerID) { }

	// RVA: 0x13A7AD0 Offset: 0x13A7AD0 VA: 0x13A7AD0
	public static void ApplyTeamChemistryDecrease(int playerID) { }

	// RVA: 0x13A7BB4 Offset: 0x13A7BB4 VA: 0x13A7BB4
	public void ApplyTrainingIncrease(float days, int playerID) { }

	// RVA: 0x13A69B4 Offset: 0x13A69B4 VA: 0x13A69B4
	public static bool PromptToRunTraining() { }

	// RVA: 0x13A61F0 Offset: 0x13A61F0 VA: 0x13A61F0
	public static void ProcessMediaResponse() { }

	// RVA: 0x13A7EA4 Offset: 0x13A7EA4 VA: 0x13A7EA4
	public static void ResetTraining() { }

	// RVA: 0x13A652C Offset: 0x13A652C VA: 0x13A652C
	public static Training GetInstance() { }

	// RVA: 0x13A7F80 Offset: 0x13A7F80 VA: 0x13A7F80
	public static void InitTraining() { }

	// RVA: 0x13A6600 Offset: 0x13A6600 VA: 0x13A6600
	public void ProcessTraining(bool debugTraining = False) { }

	// RVA: 0x13A810C Offset: 0x13A810C VA: 0x13A810C
	public static int GetNumTraingingBlobs() { }

	// RVA: 0x13A7E28 Offset: 0x13A7E28 VA: 0x13A7E28
	public static bool CanTrainingBeRun() { }

	// RVA: 0x13A679C Offset: 0x13A679C VA: 0x13A679C
	public void RunTrainingDrills() { }

	// RVA: 0x13A808C Offset: 0x13A808C VA: 0x13A808C
	public static void AddTrainingPlayer(int playerId) { }

	// RVA: 0x13A88BC Offset: 0x13A88BC VA: 0x13A88BC
	public void InitTrainingDrillEffects() { }

	// RVA: 0x13A82FC Offset: 0x13A82FC VA: 0x13A82FC
	public void ProcessTrainingDrills(PlayerSquad allPlayers) { }

	// RVA: 0x13A8E98 Offset: 0x13A8E98 VA: 0x13A8E98
	private void ApplyPhyscialAttributesIncrease(int playerID, int sessionAmount) { }

	// RVA: 0x13A8C7C Offset: 0x13A8C7C VA: 0x13A8C7C
	public static List<int> GetTrainedAttributes() { }

	// RVA: 0x13A9284 Offset: 0x13A9284 VA: 0x13A9284
	public bool CanPlayerAttributeIncrease(int playerId, int attrId) { }

	// RVA: 0x13A948C Offset: 0x13A948C VA: 0x13A948C
	public int GetAttributeAlterationCap() { }

	// RVA: 0x13A8F8C Offset: 0x13A8F8C VA: 0x13A8F8C
	public void IncreasePlayerAttribute(int playerId, int attributeId, int sessionAmount) { }

	// RVA: 0x13A94F4 Offset: 0x13A94F4 VA: 0x13A94F4
	public Dictionary<int, List<int>> GetPlayerAttributeIncreasesFromTraining() { }

	// RVA: 0x13A89F4 Offset: 0x13A89F4 VA: 0x13A89F4
	public void FillDrillAndBoostLevelData() { }

	// RVA: 0x13A9888 Offset: 0x13A9888 VA: 0x13A9888
	public static int GetOverallDrillIntensity() { }

	// RVA: 0x13A9A08 Offset: 0x13A9A08 VA: 0x13A9A08
	public float GetAttributeIncreaseValue(int drillId, int playerId, int intensity) { }

	// RVA: 0x13A9A9C Offset: 0x13A9A9C VA: 0x13A9A9C
	public void SetAttributeIncreaseValue(int drillId, int playerId, int intensity) { }

	// RVA: 0x13AA168 Offset: 0x13AA168 VA: 0x13AA168
	public static List<float[]> GetEndOfMonthIncrease() { }

	// RVA: 0x13AAEA4 Offset: 0x13AAEA4 VA: 0x13AAEA4
	public static float[] GetEndOfMonthIncreaseForPlayer(int playerID) { }

	// RVA: 0x13ABA50 Offset: 0x13ABA50 VA: 0x13ABA50
	public static void AddPlayerToRest(int playerID, int days) { }

	// RVA: 0x13ABBC4 Offset: 0x13ABBC4 VA: 0x13ABBC4
	public static void RemovePlayerFromRest(int playerID) { }

	// RVA: 0x13AB04C Offset: 0x13AB04C VA: 0x13AB04C
	public static Dictionary<int, float> GetSetDrillsByAmountForPlayer(int playerID) { }

	// RVA: 0x13AA494 Offset: 0x13AA494 VA: 0x13AA494
	public static Tuple<Dictionary<int, float>, Dictionary<int, float>> GetSetDrillsByAmount() { }

	// RVA: 0x13ABCB4 Offset: 0x13ABCB4 VA: 0x13ABCB4
	public static Dictionary<int, float> AddRemainingSessions(Dictionary<int, float> drillAmounts, int dayofweek) { }

	// RVA: 0x13A9FA0 Offset: 0x13A9FA0 VA: 0x13A9FA0
	public int[] GetDrillAttributes(int drillId) { }

	// RVA: 0x13AA024 Offset: 0x13AA024 VA: 0x13AA024
	public static int GetAttributeTrainingGroupType(int attrId) { }

	// RVA: 0x13A69A8 Offset: 0x13A69A8 VA: 0x13A69A8
	private static void ReduceChangesForDepartedPlayers() { }

	// RVA: 0x13A69AC Offset: 0x13A69AC VA: 0x13A69AC
	private static void ChanceOfRandomInjury() { }

	// RVA: 0x13AC090 Offset: 0x13AC090 VA: 0x13AC090
	private static string _debugAttributeGroupName(int attrGroupType) { }

	// RVA: 0x13AC0F4 Offset: 0x13AC0F4 VA: 0x13AC0F4
	public static void _DebugAllPlayerTrainingAttributes() { }

	// RVA: 0x13AC2CC Offset: 0x13AC2CC VA: 0x13AC2CC
	private static void _DebugPlayerRatingCache(int playerId) { }

	// RVA: 0x13AC670 Offset: 0x13AC670 VA: 0x13AC670
	private static void _DebugAllPlayers() { }

	// RVA: 0x13AC7D0 Offset: 0x13AC7D0 VA: 0x13AC7D0
	public static void _InitTrainingDebug() { }

	// RVA: 0x13AC838 Offset: 0x13AC838 VA: 0x13AC838
	public static void _RunTrainingDebug() { }

	// RVA: 0x13A7F20 Offset: 0x13A7F20 VA: 0x13A7F20
	public void .ctor() { }

	// RVA: 0x13AC8A4 Offset: 0x13AC8A4 VA: 0x13AC8A4
	private static void .cctor() { }
}

// Namespace: 
