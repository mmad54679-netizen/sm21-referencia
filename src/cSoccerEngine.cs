using System.Collections.Generic;

public class cSoccerEngine
{
	public enum specialShotTypes
	{
		NULL,
		OPEN_PLAY,
		FREE_KICK,
		PEN,
		CORNER,
		KICKOFF
	}

	public enum celebTypes
	{
		KNEE_SLIDE,
		CHEST_SLIDE,
		ARMS_DOWN,
		ARMS_OUT,
		HANDS_OUT,
		POINT_TO_SKY,
		CAN_YOU_HEAR_ME,
		AEROPLANE,
		HEART,
		HANDS_BEHIND_HEAD,
		SHUSH,
		TELEPHONE,
		SUCK_THUMB
	}

	public enum flourishTypes
	{
		CHEERING,
		CLAPPING,
		FIST_PUMP,
		FLEX,
		NUMBER1,
		KISS_FINGER,
		MEXICAN_WAVE
	}

	public enum backgroundFlourishTypes
	{
		ARMS_UP,
		ARMS_OUT,
		PUMP,
		FIST_PUMP
	}

	public enum shotTypes
	{
		NULL,
		KICK,
		PLACED,
		DRIVE,
		HEADER,
		CHIP,
		VOLLEY,
		FLYING_VOLLEY,
		OVERHEAD_KICK,
		BACKHEEL,
		DIVING_HEADER,
		NONE
	}

	public enum goalTypes
	{
		OPEN_PLAY = 0,
		PENALTY = 1,
		OWN_GOAL = 4
	}

	public enum runTypes
	{
		SPEED = 1,
		TIME
	}

	public enum kickPlacements
	{
		TO_FEET = 1,
		FRONT_GOAL,
		FRONT_GOALLINE,
		FRONT_DIRECTION,
		FRONT_POINT,
		SHOT
	}

	public enum shotAimWidth
	{
		LEFT,
		MIDDLE,
		RIGHT
	}

	public enum shotAimHeight
	{
		LOW,
		MIDDLE,
		HIGH
	}

	public enum saveMethods
	{
		NULL,
		NO_REACT,
		EASY_MOVE_TO_POSITION,
		DIVE,
		RUN_AND_DIVE,
		NO_REACT_BODY
	}

	public static cSoccerEngine instance;

	public SeController seController;

	public const float pitchLength = 104f;

	public const float pitchWidth = 78f;

	public const float pitchHalfLength = 52f;

	public const float pitchHalfWidth = 39f;

	public const float pitchThirdLength = 34.666668f;

	public const float pitchQuarterLength = 26f;

	public const float pitchQuarterWidth = 19.5f;

	public const float goalDepth = 1.8f;

	public const float goalY = 7.32f;

	public const float goalZ = 2.44f;

	public const float linesmenOffset = 1.5f;

	public cPlaces places;

	public cMatch match;

	public cMatchStats matchStats;

	public cReferee referee;

	public cMatchSetup matchSetup;

	public cInjuries injuries;

	public cRand rand;

	public static Dictionary<string, float> skillSkews;

	private const float KNEE_SLIDE_CHANCE = 1f;

	private const float CHEST_SLIDE_CHANCE = 1f;

	private const float ARMS_OUT_CHANCE = 1f;

	private const float HANDS_OUT_CHANCE = 1f;

	private const float POINT_TO_SKY_CHANCE = 1f;

	private const float CAN_YOU_HEAR_ME_CHANCE = 0.3f;

	private const float AEROPLANE_CHANCE = 1f;

	private const float ARMS_DOWN_CHANCE = 1f;

	private const float HEART_CHANCE = 0.5f;

	private const float HANDS_BEHIND_HEAD_CHANCE = 0.7f;

	private const float SHUSH_CHANCE = 0.3f;

	private const float TELEPHONE_CHANCE = 0.5f;

	private const float SUCK_THUMB_CHANCE = 0.5f;

	public Dictionary<celebTypes, float> celebrationChances;

	private const float TOTAL_CELEBRATION_CHANCE = 9.8f;

	private const float FLOURISH_CHEERING_CHANCE = 1f;

	private const float FLOURISH_CLAPPING_CHANCE = 1f;

	private const float FLOURISH_FIST_PUMP_CHANCE = 1f;

	private const float FLOURISH_FLEX_CHANCE = 1f;

	private const float FLOURISH_NUMBER1_CHANCE = 1f;

	private const float FLOURISH_KISS_FINGER_CHANCE = 1f;

	private const float FLOURISH_MEXICAN_WAVE_CHANCE = 1f;

	public Dictionary<flourishTypes, float> flourishChances;

	private const float TOTAL_FLOURISH_CHANCE = 7f;

	private const float BACKGROUND_FLOURISH_ARMS_UP_CHANCE = 1f;

	private const float BACKGROUND_FLOURISH_ARMS_OUT_CHANCE = 1f;

	private const float BACKGROUND_FLOURISH_PUMP_CHANCE = 1f;

	private const float BACKGROUND_FLOURISH_FIST_PUMP_CHANCE = 1f;

	public Dictionary<backgroundFlourishTypes, float> backGroundFlourishChances;

	private const float TOTAL_BACKGROUND_FLOURISH_CHANCE = 4f;

	public cSoccerEngine(int seed, SeController seController)
	{
		throw null;
	}

	public celebTypes GetRandomCelebration()
	{
		throw null;
	}

	public flourishTypes GetRandomFlourish()
	{
		throw null;
	}

	public backgroundFlourishTypes GetRandomBackgroundFlourish()
	{
		throw null;
	}

	public string otherTeam(string homeAway)
	{
		throw null;
	}

	public bool inPenaltyArea(v3d pos, int goalDirection)
	{
		throw null;
	}

	public bool isOnPitch(v3d pos, float delta = 0f)
	{
		throw null;
	}

	public void createPlaces()
	{
		throw null;
	}

	static cSoccerEngine()
	{
		throw null;
	}
}
