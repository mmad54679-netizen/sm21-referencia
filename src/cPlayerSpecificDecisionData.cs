using System.Collections.Generic;

public class cPlayerSpecificDecisionData
{
	public cPlayer player;

	public v3d position;

	public bool alongGround;

	public List<KeyValuePair<string, float>> scoreValues;

	public string rejectReason;

	public bool isBestScore;

	public float radius;

	public List<cScoreArrayData> scoreArrays;

	public cSpaceBallRunOffsetData runOffsetData;

	public List<cDistanceCircleData> distanceCircles;

	public v3d[] ballPoints;

	public int ballPointCount;

	public static cPlayerSpecificDecisionData workingCopy;

	public cPlayerSpecificDecisionData(cPlayer player)
	{
		throw null;
	}

	public static void AddScoreValue(ref float score, string description, float value)
	{
		throw null;
	}

	public static void AddScoreValue(string description, float value)
	{
		throw null;
	}

	public static void MultiplyScoreValue(ref float score, string description, float value, bool canBeZero = false)
	{
		throw null;
	}

	public static void AddRejectReason(string reason)
	{
		throw null;
	}

	public static void AddScoreArray(string description, float[] scoreArray, float computedValue, bool normalisedX = false)
	{
		throw null;
	}

	public static void AddDistanceCircle(float radius, v3d pos, string description)
	{
		throw null;
	}

	static cPlayerSpecificDecisionData()
	{
		throw null;
	}
}
