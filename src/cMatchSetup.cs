using System.Collections.Generic;

public class cMatchSetup
{
	public class cDimensions
	{
		public v2d pitchmin;

		public v2d pitchmax;

		public v2d penaltyarea;

		public v2d goalarea;

		public float penaltyspot;

		public v3d goal;

		public float post;

		public float centreCircle;

		public float wall;

		public float cornerwall;

		public float penwall;

		public float cornerarc;

		public v3d tunnel;

		public cDimensions()
		{
			throw null;
		}
	}

	public class cKick
	{
		public cRange touch;

		public cRange roll;

		public cRange place;

		public cRange pass;

		public cRange fastPass;

		public cRange strike;

		public cRange drive;

		public cRange head;

		public float maxCurl;

		public cKick()
		{
			throw null;
		}
	}

	public class cTimings
	{
		public float[] goalKickReturn;

		public float[] cornerReturn;

		public float[] throwInReturn;

		public float replayMaxTime;

		public float subStoppageTime;

		public float goalStoppageTime;

		public float redCardStoppageTime;

		public cTimings()
		{
			throw null;
		}
	}

	public class cCornerPos
	{
		public float x;

		public float y;

		public int rel;

		public int plusYDir;

		public cCornerPos(float x, float y, int rel, int plusYDir = -1)
		{
			throw null;
		}
	}

	public class cCornerPlayer
	{
		public int playerNum;

		public List<cCornerPos> pos;

		public cCornerPlayer(int playerNum, List<cCornerPos> pos)
		{
			throw null;
		}
	}

	public class cCorner
	{
		public int takerL;

		public int takerR;

		public List<cCornerPlayer> players;

		public cCorner(int takerL, int takerR, List<cCornerPlayer> players)
		{
			throw null;
		}
	}

	public class cRelPos
	{
		public const int centreSpot = 0;

		public const int penaltySpot = 1;

		public const int frontPost = 2;

		public const int backPost = 3;

		public cRelPos()
		{
			throw null;
		}
	}

	public class cRelDir
	{
		public const int towardRight = 0;

		public const int awayFromBall = 1;

		public const int towardLeft = 2;

		public const int towardBall = 3;

		public cRelDir()
		{
			throw null;
		}
	}

	public cPeriods periods;

	public const int NUM_STARTING_PLAYERS = 11;

	public const int NUM_SUB_PLAYERS = 7;

	public const int NUM_SUBS_PERMITTED = 3;

	public const float CONST_TIMING_KO = 1f;

	public const float CONST_TIMING_HT = 2f;

	public const float CONST_TIMING_FT = 3f;

	public const float CONST_TIMING_ETKO = 4f;

	public const float CONST_TIMING_ETHT = 5f;

	public const float CONST_TIMING_ETFT = 6f;

	public const float CROSS_WEIGHT = 800f;

	public const float CLEAR_WEIGHT = 565f;

	public const float CLEAR_PANIC_WEIGHT = 65f;

	public const float CLEAR_PANIC_CHANCE = 0.3f;

	public const float PASS_WEIGHT = 60f;

	public const float BACKPASS_WEIGHT = 1600f;

	public const float LONGBALL_WEIGHT = 1f;

	public const float SPACEBALL_WEIGHT = 12.5f;

	public const float HOLD_WEIGHT = 20000f;

	public const float STANDOFF_WEIGHT = 200f;

	public const float CATCH_WEIGHT = 1f;

	public const float PUNCH_WEIGHT = 1f;

	public const float DRIBBLE_WEIGHT = 1200f;

	public const float SHOOT_WEIGHT = 1200f;

	public const float HEADER_HEIGHT = 2.5f;

	public const float SKILL_SKEW = 2f;

	public const float MIN_FRESHNESS = 0.82f;

	public const float MAX_FRESHNESS = 0.85f;

	public const float FRESHNESS_UPDATE_TICK = 60f;

	public static float ENERGY_DRIBBLE_THRESHOLD;

	public static float ENERGY_DRIBBLE_IMPACT;

	public static float ENERGY_OFF_BALL_RUN_THRESHOLD;

	public static float ENERGY_TOP_SPEED_IMPACT;

	public static float MODDED_CROSS_WEIGHT;

	public static float MODDED_CLEAR_WEIGHT;

	public static float MODDED_CLEAR_PANIC_WEIGHT;

	public static float MODDED_PASS_WEIGHT;

	public static float MODDED_BACKPASS_WEIGHT;

	public static float MODDED_LONGBALL_WEIGHT;

	public static float MODDED_SPACEBALL_WEIGHT;

	public static float MODDED_HOLD_WEIGHT;

	public static float MODDED_STANDOFF_WEIGHT;

	public static float MODDED_CATCH_WEIGHT;

	public static float MODDED_PUNCH_WEIGHT;

	public static float MODDED_DRIBBLE_WEIGHT;

	public static float MODDED_SHOOT_WEIGHT;

	public static Dictionary<int, string> goalTypes;

	public static Dictionary<string, float> aiDefines;

	public static Dictionary<string, float> movements;

	public cDimensions dimensions;

	public cKick kick;

	public cTimings timings;

	public List<cCorner> corners;

	public List<List<cCornerPos>> cornerDefencePos;

	public static void ModDecisionWeights(Tactics.PlayerRoles role)
	{
		throw null;
	}

	public cMatchSetup()
	{
		throw null;
	}

	static cMatchSetup()
	{
		throw null;
	}
}
