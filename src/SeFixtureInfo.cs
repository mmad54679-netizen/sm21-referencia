using System.Collections.Generic;

public class SeFixtureInfo
{
	public class SeFixtureInfoTeamData
	{
		public short clubDataID;

		public string name;

		public string manager;

		public bool isAI;

		public string kitID;

		public string kitIDAway;

		public string colour;

		public string colourAway;

		public string numberColour;

		public string numberColourAway;

		public cInstructions inst;

		public string formations;

		public int formationID;

		public int direction;

		public SePlayerInfo[] players;

		public SeFixtureInfoTeamData()
		{
			throw null;
		}
	}

	public class SePitchData
	{
		public SePitchSizeData size;

		public float friction;

		public SePitchData()
		{
			throw null;
		}
	}

	public class SePitchPosData
	{
		public float x;

		public float y;

		public SePitchPosData()
		{
			throw null;
		}
	}

	public class SePitchSizeData
	{
		public float x;

		public float y;

		public SePitchSizeData()
		{
			throw null;
		}
	}

	public enum TacticsInstType
	{
		WIDTH,
		MENTALITY,
		TEMPO,
		CREATIVITY,
		PASSING,
		ATT_STYLE,
		FORWARDS,
		WINGERS,
		MIDFIELDERS,
		PRESSING,
		TACKLING,
		BACKLINE,
		CAPTAIN,
		PEN_TAKER,
		L_FREEKICK,
		R_FREEKICK,
		L_CORNER,
		R_CORNER
	}

	public class TacticsOption
	{
		public byte value;

		public bool modded;

		public byte unmoddedValue;

		public TacticsOption(byte val)
		{
			throw null;
		}

		public void ModifyValue(byte newValue)
		{
			throw null;
		}

		public void RevertValue()
		{
			throw null;
		}
	}

	public class TacticsRole
	{
		public int value;

		public bool modded;

		public int unmoddedValue;

		public TacticsRole(int val)
		{
			throw null;
		}

		public void ModifyValue(int newValue)
		{
			throw null;
		}

		public void RevertValue()
		{
			throw null;
		}
	}

	public enum AttributeType
	{
		AERIAL_ABILITY,
		PACE,
		STRENGTH,
		AGGRESSION,
		COMPOSURE,
		CONCENTRATION,
		CREATIVITY,
		LEADERSHIP,
		MOVEMENT,
		POSITIONING,
		COMMAND_OF_AREA,
		DISTRIBUTION,
		HANDLING,
		ONE_ON_ONES,
		SHOT_STOPPING,
		FLAIR,
		MARKING,
		TACKLING,
		FINISHING,
		DRIBBLING,
		LONG_SHOTS,
		CROSSING,
		CONTROL,
		LONG_PASSING,
		PASSING,
		CORNERS,
		FREE_KICKS,
		PENALTIES,
		STAMINA,
		VOLLEYING,
		WORK_RATE,
		FITNESS,
		SAVING_PENALTIES
	}

	public class PlayerAttribute
	{
		public float value;

		public bool modded;

		public float unmoddedValue;

		public PlayerAttribute(float val)
		{
			throw null;
		}

		public void ModifyValue(float newValue)
		{
			throw null;
		}

		public void RevertValue()
		{
			throw null;
		}
	}

	public class SePlayerInfo
	{
		public string foreName;

		public string surName;

		public int pos;

		public int id;

		public int injType;

		public string foot;

		public int rating;

		public int number;

		public float height;

		public float weight;

		public PlayerAttribute aerialAbility;

		public PlayerAttribute pace;

		public PlayerAttribute strength;

		public PlayerAttribute aggression;

		public PlayerAttribute composure;

		public PlayerAttribute concentration;

		public PlayerAttribute creativity;

		public PlayerAttribute leadership;

		public PlayerAttribute movement;

		public PlayerAttribute positioning;

		public PlayerAttribute workRate;

		public PlayerAttribute commandOfArea;

		public PlayerAttribute distribution;

		public PlayerAttribute handling;

		public PlayerAttribute oneOnOnes;

		public PlayerAttribute shotStopping;

		public PlayerAttribute flair;

		public PlayerAttribute marking;

		public PlayerAttribute tackling;

		public PlayerAttribute finishing;

		public PlayerAttribute dribbling;

		public PlayerAttribute longshots;

		public PlayerAttribute crossing;

		public PlayerAttribute control;

		public PlayerAttribute longPassing;

		public PlayerAttribute passing;

		public PlayerAttribute corners;

		public PlayerAttribute freekicks;

		public PlayerAttribute penalties;

		public PlayerAttribute stamina;

		public PlayerAttribute volleying;

		public PlayerAttribute workrate;

		public PlayerAttribute fitness;

		public PlayerAttribute savingPenalties;

		public int skinColour;

		public int hairStyle;

		public int hairColour;

		public int facialHair;

		public bool longSleeves;

		public void RevertAttributeMods()
		{
			throw null;
		}

		public SePlayerInfo()
		{
			throw null;
		}
	}

	public class SeFixtureInfoData
	{
		public int seed;

		public bool extraTime;

		public int historyLength;

		public string tournName;

		public string referee;

		public string stadium;

		public string date;

		public int capacity;

		public int attendance;

		public SePitchData pitch;

		public SePitchPosData pitchEntrance;

		public SeFixtureInfoTeamData home;

		public SeFixtureInfoTeamData away;

		public bool isLeg2;

		public int leg1HomeScore;

		public int leg1AwayScore;

		public bool penalties;

		public SeFixtureInfoData()
		{
			throw null;
		}
	}

	public SeFixtureInfoData fixtureInfo;

	public static List<string> TACTICS_INST_NAME;

	public static List<string> ATTRIBUTE_NAMES;

	public Dictionary<int, SePlayerInfo> testAttributes;

	public SeFixtureInfo()
	{
		throw null;
	}

	static SeFixtureInfo()
	{
		throw null;
	}
}
