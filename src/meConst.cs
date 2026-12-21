using System;

public class meConst
{
	public const float BALL_GRAVITY = 9.81f;

	public const float BALL_FRICTION = 0.2f;

	public const float BALL_AIR_FRICTION = 0.1f;

	public const float BALL_MASS = 0.4f;

	public const float DEG_TO_RAD = (float)Math.PI / 180f;

	public const float SIDE_WALL_X = 3.7f;

	public const float SIDE_WALL_Y = 3.7f;

	public const float SIDE_WALL_LARGE_Y = 8.3f;

	public const int gFixedSeed = 512;

	public const bool DEBUG_USE_FIXED_SEED = false;

	public const bool DEBUG_PRINT = false;

	public const bool DEBUG_USE_DEFAULT_PLAYER_ATTRS = false;

	public const bool DEBUG_USE_DEFAULT_INSTRUCTIONS = false;

	public const bool DEBUG_DONT_SKEW_ATTRS = false;

	public const bool DEBUG_FORCE_GOALDIRECTION = false;

	public const bool DEBUG_TEST_CHARGE = false;

	public const bool IGNORE_FRIENDLY_FILTERS = false;

	public const bool DEBUG_TEST_RUN = false;

	public const float gTimeStep = 0.0333333f;

	public const float gBackTime = 30f;

	public const float HEADER_JUMP_DISTANCE = 0.5f;

	public static readonly float[] JUMP_HEIGHT_LIST;

	public const float STANDING_HEIGHT_MIN = 1.6f;

	public const int RULE_PITCH_MOD_X = 10;

	public const int RULE_PITCH_MOD_Y = 8;

	public const float FACE_BALL_THRESHOLD = 4.2f;

	public const float FACE_BALL_THRESHOLD_SQRD = 17.639997f;

	public const int KEY_postsL = 0;

	public const int KEY_postsR = 1;

	public const int KEY_postsNear = 0;

	public const int KEY_postsFar = 1;

	public const int KEY_postsBar = 2;

	public const int KEY_postsNearCorner = 3;

	public const int KEY_postsFarCorner = 4;

	public const int KEY_bLow = 0;

	public const int KEY_bHigh = 1;

	public const int KEY_bGoal = 2;

	public const string KEY_home = "home";

	public const string KEY_away = "away";

	public static float GetPlayerHeight(SeController.PlayerVisuals currentVisual)
	{
		throw null;
	}

	public meConst()
	{
		throw null;
	}

	static meConst()
	{
		throw null;
	}
}
