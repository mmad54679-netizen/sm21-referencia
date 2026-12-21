using System.Collections.Generic;

public class cRot
{
	public List<cRotSection> sections;

	public int numSections;

	public float stop;

	public int flag;

	public const float maxSpeed = 6f;

	public const float maxAcc = 60f;

	public float debugAng1;

	public cRot()
	{
		throw null;
	}

	public cRot(float ang, float vel = 0f, float acc = 0f, float stopTime = 0f)
	{
		throw null;
	}

	public void addSection(float ang, float vel, float acc, float t, float stop = 0f)
	{
		throw null;
	}

	public cRot copy(cRot oldData = null)
	{
		throw null;
	}

	public bool chopStart(float interval)
	{
		throw null;
	}

	public void chopEnd(float interval)
	{
		throw null;
	}

	public static float clamp(float angle)
	{
		throw null;
	}

	public static float fastest(float ang, float v0, float acc = 60f)
	{
		throw null;
	}

	public static bool insideArc(float ang, float ang0, float ang1)
	{
		throw null;
	}

	public static float clampToArc(float ang, float ang0, float ang1)
	{
		throw null;
	}

	public static bool arcOverlap(float a0, float a1, float b0, float b1)
	{
		throw null;
	}

	public static bool arcIntersection(float[] a, float[] b)
	{
		throw null;
	}

	public static float vectorToAngle(v3d start, v3d end)
	{
		throw null;
	}

	public static v3d angleToVector(float angle)
	{
		throw null;
	}

	public static float pitchAngle(float angle, float goalDirection)
	{
		throw null;
	}

	public float turnTimeArc(float ang, float ang0, float ang1, float v0, ref float targetAngle, float vMax = 6f, float acc = 60f)
	{
		throw null;
	}

	public static float turnTime(float ang, float ang1, float v0, float vMax = 6f, float acc = 60f, float dir = 0f)
	{
		throw null;
	}

	public static float turnDist(float ang, float v0, float t, float dir, float vMax = 6f, float acc = 60f)
	{
		throw null;
	}

	public static float[] turnDistArc(float ang, float v0, float t, float vMax = 6f, float acc = 60f)
	{
		throw null;
	}

	public static cRot moveTo(float ang, float ang1, float v0, float v1, float dir = 0f, float vMax = 6f, float acc = 60f)
	{
		throw null;
	}

	public static cRot moveToTime(float ang, float ang1, float v0, float t, float dir = 0f, float acc = 60f, float maxAccel = 120f)
	{
		throw null;
	}

	public float angle(float t = 0f)
	{
		throw null;
	}

	public float angvel(float t = 0f)
	{
		throw null;
	}

	public static cRot rotFromRun(cRun run, float ang, float timeLimit = 5f)
	{
		throw null;
	}

	public static cRot rotFromRun(cNewRun run, float ang, float timeLimit = 5f)
	{
		throw null;
	}

	public static cRot constRot(float ang, float vel, float stop)
	{
		throw null;
	}

	public void combine(cRot rot)
	{
		throw null;
	}

	public static cRot append(cPlayer player, float destAng, float speed, float acc, int transition = 1, float time = 1f, float maxAccel = 120f)
	{
		throw null;
	}

	public float averageAngvel()
	{
		throw null;
	}

	public static cRot slowToStop(float ang, float vel, float acc = 60f)
	{
		throw null;
	}

	public void equals(cRot r)
	{
		throw null;
	}

	public static float[] getKickArc(float halfArc, int goalDirection)
	{
		throw null;
	}
}
