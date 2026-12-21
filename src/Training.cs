using System;
using System.Collections.Generic;

public class Training
{
	public enum TrainingSession
	{
		AVAILABLE,
		LOCKED,
		ATTACKING,
		DEFENDING,
		GOALKEEPING,
		PHYSICAL,
		TECHNICAL,
		TACTICAL
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, bool> _003C_003E9__76_0;

		public static Func<int, string> _003C_003E9__93_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CFillDrillAndBoostLevelData_003Eb__76_0(int i)
		{
			throw null;
		}

		internal string _003C_DebugPlayerRatingCache_003Eb__93_0(int i)
		{
			throw null;
		}
	}

	public const int DAYS_BETWEEN_TRAINING = 7;

	public const int IMPROVEMENTS_PER_DRILL = 5;

	public const int GK_IMPROVEMENTS_PER_DRILL = 1;

	public static int ATTRIBUTE_ALTERATION_CAP;

	public static int ATTRIBUTE_TOTAL_CAP;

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

	public static float[] attrIncreases;

	public static double[] injuryChances;

	public static double[] fitnessMods;

	public static int fitnessModsGK;

	public static float facilityBoostAmount;

	public static float untrainDecreaseAmount;

	public static float restIncreaseAmount;

	public static float cohesionWeeklyDecreaseAmount;

	public int TotalGameTime;

	public static Dictionary<TrainingSession, int> DrillFitnessBoosts;

	public static Dictionary<int, double> STARTING_EXTRA_ATTRIBUTE_POINTS;

	public static Dictionary<int, double> EXTRA_ATTRIBUTE_POINTS_LEVEL_MULTIPLIER;

	public static Dictionary<int, double> BOOST_EXTRA_ATTRIBUTE_POINTS_PER_LEVEL;

	public static int DEFENSIVE_DRILL_POSITION_MASK;

	public static int ATTACKING_DRILL_POSITION_MASK;

	public static Dictionary<int, int[]> ATTRIBUTE_TRAINING_GROUPS;

	public List<int> selectedDrills;

	public Dictionary<int, List<int>> selectedDrillsByDay;

	public Dictionary<int, float> drillLevel;

	public Dictionary<int, float> branchBoostLevels;

	public bool[] branchBoostUnlocks;

	public double[] extraAttributePointsUnlocked;

	private Dictionary<int, float[]> allPlayerAttributes;

	private static Training _instance;

	private Dictionary<int, List<int>> attributeIncrease;

	public static void AdjustTrainingOnVersion()
	{
		throw null;
	}

	public static bool ProcessIfNotMatchDay(int time)
	{
		throw null;
	}

	public static bool Process()
	{
		throw null;
	}

	private static void SqlLogTraining()
	{
		throw null;
	}

	public static byte GetSessionConstant(TrainingSession type)
	{
		throw null;
	}

	public static string GetSessionName(TrainingSession type)
	{
		throw null;
	}

	public static int GetSessionFitnessIncrease(TrainingSession type)
	{
		throw null;
	}

	public static float GetTrainingInjuryPronePercentage()
	{
		throw null;
	}

	public static float GetCapacityDecrease()
	{
		throw null;
	}

	public static float GetTrainingIncrease(int playerID, int[] sessionAmounts)
	{
		throw null;
	}

	private static float UseDebugYouthAmount(float amount)
	{
		throw null;
	}

	public static void ApplyTeamChemistryIncrease(float perc, int playerID)
	{
		throw null;
	}

	public static int GetPlayerTrainingChemistryIncrease(float perc, int playerID)
	{
		throw null;
	}

	public static void ApplyLoanedOutPlayerIncrease(int playerID)
	{
		throw null;
	}

	public static void ApplyTeamChemistryDecrease(int playerID)
	{
		throw null;
	}

	public void ApplyTrainingIncrease(float days, int playerID)
	{
		throw null;
	}

	public static bool PromptToRunTraining()
	{
		throw null;
	}

	public static void ProcessMediaResponse()
	{
		throw null;
	}

	public static void ResetTraining()
	{
		throw null;
	}

	public static Training GetInstance()
	{
		throw null;
	}

	public static void InitTraining()
	{
		throw null;
	}

	public void ProcessTraining(bool debugTraining = false)
	{
		throw null;
	}

	public static int GetNumTraingingBlobs()
	{
		throw null;
	}

	public static bool CanTrainingBeRun()
	{
		throw null;
	}

	public void RunTrainingDrills()
	{
		throw null;
	}

	public static void AddTrainingPlayer(int playerId)
	{
		throw null;
	}

	public void InitTrainingDrillEffects()
	{
		throw null;
	}

	public void ProcessTrainingDrills(PlayerSquad allPlayers)
	{
		throw null;
	}

	private void ApplyPhyscialAttributesIncrease(int playerID, int sessionAmount)
	{
		throw null;
	}

	public static List<int> GetTrainedAttributes()
	{
		throw null;
	}

	public bool CanPlayerAttributeIncrease(int playerId, int attrId)
	{
		throw null;
	}

	public int GetAttributeAlterationCap()
	{
		throw null;
	}

	public void IncreasePlayerAttribute(int playerId, int attributeId, int sessionAmount)
	{
		throw null;
	}

	public Dictionary<int, List<int>> GetPlayerAttributeIncreasesFromTraining()
	{
		throw null;
	}

	public void FillDrillAndBoostLevelData()
	{
		throw null;
	}

	public static int GetOverallDrillIntensity()
	{
		throw null;
	}

	public float GetAttributeIncreaseValue(int drillId, int playerId, int intensity)
	{
		throw null;
	}

	public void SetAttributeIncreaseValue(int drillId, int playerId, int intensity)
	{
		throw null;
	}

	public static List<float[]> GetEndOfMonthIncrease()
	{
		throw null;
	}

	public static float[] GetEndOfMonthIncreaseForPlayer(int playerID)
	{
		throw null;
	}

	public static void AddPlayerToRest(int playerID, int days)
	{
		throw null;
	}

	public static void RemovePlayerFromRest(int playerID)
	{
		throw null;
	}

	public static Dictionary<int, float> GetSetDrillsByAmountForPlayer(int playerID)
	{
		throw null;
	}

	public static Tuple<Dictionary<int, float>, Dictionary<int, float>> GetSetDrillsByAmount()
	{
		throw null;
	}

	public static Dictionary<int, float> AddRemainingSessions(Dictionary<int, float> drillAmounts, int dayofweek)
	{
		throw null;
	}

	public int[] GetDrillAttributes(int drillId)
	{
		throw null;
	}

	public static int GetAttributeTrainingGroupType(int attrId)
	{
		throw null;
	}

	private static void ReduceChangesForDepartedPlayers()
	{
		throw null;
	}

	private static void ChanceOfRandomInjury()
	{
		throw null;
	}

	private static string _debugAttributeGroupName(int attrGroupType)
	{
		throw null;
	}

	public static void _DebugAllPlayerTrainingAttributes()
	{
		throw null;
	}

	private static void _DebugPlayerRatingCache(int playerId)
	{
		throw null;
	}

	private static void _DebugAllPlayers()
	{
		throw null;
	}

	public static void _InitTrainingDebug()
	{
		throw null;
	}

	public static void _RunTrainingDebug()
	{
		throw null;
	}

	public Training()
	{
		throw null;
	}

	static Training()
	{
		throw null;
	}
}
