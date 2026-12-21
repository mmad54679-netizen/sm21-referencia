using System.Collections.Generic;
using UnityEngine;

public class Tactics : MonoBehaviour
{
	public enum TacticalPos
	{
		UNKNOWN = -1,
		ALL_ROLES,
		GK,
		DC,
		DLR,
		DM,
		DMLR,
		MC,
		MLR,
		AM,
		AMLR,
		FC,
		FLR
	}

	public enum PlayerRoles
	{
		EMPTY = 0,
		KEEPER = 1,
		MODERN_KEEPER = 2,
		GENERAL_DEF = 11,
		STOPPER = 10,
		BALL_PLAYING_DEF = 12,
		FULL_BACK = 13,
		WING_BACK = 14,
		GENERAL_MID = 23,
		BOX_TO_BOX = 22,
		PLAYMAKER = 24,
		BALL_WINNING_MID = 20,
		DEEP_LYING_PLAYMAKER = 21,
		WIDE_MID = 25,
		WINGER = 27,
		ADV_PLAYMAKER = 28,
		SUPPORT_STRIKER = 29,
		GENERAL_FORWARD = 44,
		TARGET_MAN = 40,
		FINISHER = 41,
		WIDE_FORWARD = 42,
		DEEP_LYING_FORWARD = 43
	}

	public enum PosPriority
	{
		TOP = 6,
		EXTREME = 5,
		HIGH = 4,
		AVERAGE = 3,
		LOW = 2,
		VERY_LOW = 1,
		NONE = 0
	}

	public static Dictionary<byte, string> tacklingStyles;

	public static Dictionary<byte, string> passingStyles;

	public static Dictionary<byte, string> tempoStyle;

	public static Dictionary<byte, string> widthStyle;

	public static Dictionary<byte, string> mentalityStyle;

	public static Dictionary<byte, string> attackingStyle;

	public static Dictionary<byte, string> pressingStyle;

	public static Dictionary<byte, string> creativeStyle;

	public static Dictionary<byte, string> forwardsInstruction;

	public static Dictionary<byte, string> midfieldersInstruction;

	public static Dictionary<byte, string> wingersInstruction;

	public static Dictionary<byte, string> backLineStyle;

	public static string[,] formationPositionNames;

	public static Constants.PlayerPosition[,] formationPositions;

	public static Dictionary<TacticalPos, PlayerRoles[]> AvailableRoles;

	public static string GetFormationPositionName(int[] formationValues)
	{
		throw null;
	}

	public static Constants.PlayerPosition GetFormationPosition(int[] formationValues)
	{
		throw null;
	}

	public static float GetRoleThreat(TacticalPos tacticalPos)
	{
		throw null;
	}

	public static TacticalPos GetTacticalPosFromPosition(int[] formationValues)
	{
		throw null;
	}

	public static string GetRoleName(PlayerRoles instruction)
	{
		throw null;
	}

	public static string GetRoleSpriteName(PlayerRoles instruction)
	{
		throw null;
	}

	public static PosPriority GetMarkingPosPriority(TacticalPos yourTacticalPos, TacticalPos oppTacticalPos)
	{
		throw null;
	}

	public Tactics()
	{
		throw null;
	}

	static Tactics()
	{
		throw null;
	}
}
