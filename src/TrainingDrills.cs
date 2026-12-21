using System.Collections.Generic;
using UnityEngine;

public class TrainingDrills
{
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

	public static int[] basicDrills;

	public static int[] goalKeeperDrills;

	public static Dictionary<int, int> unlockableDrills;

	public static Dictionary<int, int[]> drillAttributes;

	public static Dictionary<int, float[]> drillFitnessMod;

	public static Dictionary<int, float> drillInjuryChance;

	public static List<int> attackingDrills;

	public static List<int> defendingDrills;

	public static List<int> physicalDrills;

	public static Dictionary<int, int[]> getDrillAttributes()
	{
		throw null;
	}

	public static float getInjuryChancePerDay(int day)
	{
		throw null;
	}

	public static float getInjuryChance(int drillid, int intensity)
	{
		throw null;
	}

	public static float getFitnessModPerDay(int day)
	{
		throw null;
	}

	public static float getDrillFitnessMod(int drillid, int intensity = 0)
	{
		throw null;
	}

	public static float getDrillInjuryChance(int drillid, int intensity = 0)
	{
		throw null;
	}

	public static string getDrillName(int drillid)
	{
		throw null;
	}

	public static string getDrillNameUntranslated(int drillid)
	{
		throw null;
	}

	public static Sprite GetDrillSprite(int drillid)
	{
		throw null;
	}

	public static int GetDrillType(int drillid)
	{
		throw null;
	}

	public static int Drill2FacilityID(int drillId)
	{
		throw null;
	}

	public static bool IsBasicDrill(int drillid)
	{
		throw null;
	}

	public static bool IsGoalKeeperDrill(int drillid)
	{
		throw null;
	}

	public static int[] getBasicDrills()
	{
		throw null;
	}

	public static Dictionary<int, int> getUnlockableDrills()
	{
		throw null;
	}

	public static bool isDrillUnlocked(int drillid)
	{
		throw null;
	}

	public static int getSlotDrill(int slotid)
	{
		throw null;
	}

	public static void selectDrill(int slotid, int drillid)
	{
		throw null;
	}

	public static void deselectDrill(int slotid)
	{
		throw null;
	}

	public static int getNumAttackDrillsSet()
	{
		throw null;
	}

	public static int getNumDefendingDrillsSet()
	{
		throw null;
	}

	public static int getNumPhysicalDrillsSet()
	{
		throw null;
	}

	public TrainingDrills()
	{
		throw null;
	}

	static TrainingDrills()
	{
		throw null;
	}
}
