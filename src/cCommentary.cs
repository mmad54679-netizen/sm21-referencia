using System.Collections.Generic;
using UnityEngine;

public class cCommentary
{
	public class cSoundData
	{
		public int engineState;

		public int prevEngineState;

		public int action;

		public int prevAction;

		public string teamInPlay;

		public string prevTeamInPlay;

		public string nextTeamInPlay;

		public int playerOnBall;

		public int prevPlayerOnBall;

		public int nextPlayerOnBall;

		public v3d ballStartPos;

		public v3d ballEndPos;

		public v3d ballVel;

		public bool forward;

		public Dictionary<string, object> engineStateInfo;

		public float startTime;

		public float endTime;

		public int gt;

		public int postIdx;

		public cSoundData()
		{
			throw null;
		}
	}

	private enum passFlags
	{
		high = 2,
		toWing = 4,
		toSpace = 8,
		header = 0x10,
		counterAttack = 0x20,
		longPass = 0x40,
		forward = 0x80,
		backward = 0x100,
		square = 0x200,
		movingForward = 0x400,
		intoPenArea = 0x800,
		throughBall = 0x1000,
		infield = 0x2000,
		crossfield = 0x4000,
		onWing = 0x8000,
		underPressure = 0x10000,
		marked = 0x20000,
		oneTwo = 0x40000,
		bothInBox = 0x80000,
		toRunner = 0x100000,
		wonChallenge = 0x400000
	}

	private enum saveFlags
	{
		Dive = 2,
		Catch = 4,
		Bar = 8,
		Post = 0x10,
		High = 0x20,
		Corner = 0x40
	}

	private enum missFlags
	{
		OverBar = 2,
		Wide = 4,
		HitPost = 8,
		HitBar = 0x10,
		NearPost = 0x20,
		NearBar = 0x40,
		Dived = 0x80,
		WrongWay = 0x100,
		Fast = 0x200
	}

	private enum foulFlags
	{
		InArea = 2,
		BoxEdge = 4
	}

	private enum goalFlags
	{
		OffPost = 2,
		OffBar = 4,
		OverKeeper = 8,
		Dived = 0x10,
		Touched = 0x20,
		Corner = 0x40,
		Top = 0x80,
		Fast = 0x100
	}

	private enum shotFlags
	{
		Header = 2,
		LongRange = 4,
		ShortRange = 8,
		NarrowAngle = 0x10,
		ChestDown = 0x20,
		FirstTouch = 0x40,
		GoalCorner = 0x80,
		GoalTop = 0x100,
		Penalty = 0x200
	}

	public float lastMatchTime;

	public cCommentaryRes comRes;

	public cSoccerEngine soccerEngine;

	public bool showingCommentary;

	public SeFixtureInfo fixInfo;

	public Dictionary<string, Color32[]> teamColours;

	public Color32[] ycColours;

	public Color32[] rcColours;

	public bool enabled;

	public bool hasChanges;

	public int gt;

	public bool soundChanges;

	public cSoundData soundData;

	public cCommentary(cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void setCommentary(cMatch match, cState state, int goalType)
	{
		throw null;
	}

	public void setSoundData(cMatch match, cState state, cState state2)
	{
		throw null;
	}

	public cCommentaryRes updateCommentary(float time)
	{
		throw null;
	}

	public string getPlayerName(string team, int playerNum)
	{
		throw null;
	}

	public string getTeamName(string team)
	{
		throw null;
	}

	public int getPassFlags(cMatch match)
	{
		throw null;
	}

	public int getSaveFlags(cMatch match)
	{
		throw null;
	}

	public int getMissFlags(cMatch match)
	{
		throw null;
	}

	public int getFoulFlags(cMatch match)
	{
		throw null;
	}

	public int getGoalFlags(cMatch match)
	{
		throw null;
	}

	public int getShotFlags(cMatch match)
	{
		throw null;
	}

	public void SetupHomeAwayColours(Color home, Color away)
	{
		throw null;
	}

	public string getComment(int flags, cNewComm[] comments)
	{
		throw null;
	}
}
