using System.Collections.Generic;

public class cRun
{
	public List<cRunSection> sections;

	public int numSections;

	public float stop;

	public List<cRunSection> newSections;

	public int newNumSections;

	public bool used;

	public static float walkSpeed;

	public static float jogSpeed;

	public static float sprintSpeed;

	public static float[] walkRange;

	public static float[] jogRange;

	public static float[] sprintRange;

	private static int runSectionCount;

	private static int i;

	private static cRunSection currentRunSection;

	private static v3d pos;

	private static v3d runPosReturn;

	private static v3d runPosScaled;

	private static int chopStartTotal;

	private static int chopEndIndex;

	private static cRunSection choppedSection;

	public cRun(v3d vInitPosition, v3d vInitVelocity, float stopTime = 0f, v3d vInitAcceleration = null)
	{
		throw null;
	}

	public static float randSpeed(string type)
	{
		throw null;
	}

	public static cRun append(cPerson player, v3d dest, float speed, float acc, int transition = 1, float time = 1f)
	{
		throw null;
	}

	public static cRun moveTo(v3d vFrom, v3d vTo, v3d vel, float speed, float acc)
	{
		throw null;
	}

	public static cRun moveToTime(v3d vFrom, v3d vTo, v3d vel, float t, float a)
	{
		throw null;
	}

	public static cRun moveToTimex(v3d vFrom, v3d vTo, v3d vel, float a, float t, float v2 = 0f)
	{
		throw null;
	}

	public static cRun createFollowingRun(cRun run, Dictionary<string, object> options = null)
	{
		throw null;
	}

	public static cRun createRunFromTo(v3d vFrom, v3d vTo, float speed)
	{
		throw null;
	}

	public static cRun standStill(v3d pos, float t)
	{
		throw null;
	}

	public static cRun leaveOrEnterPitch(v3d pos, string type, int goalDirection, float speed, bool enter = false)
	{
		throw null;
	}

	public static cRun subApproachPitch(int goalDirection, bool enter)
	{
		throw null;
	}

	public static cRun copy(cRun run, cRun oldData = null)
	{
		throw null;
	}

	public static void checkNaN(cRun run)
	{
		throw null;
	}

	public static void addSection(cRun r, float t, v3d pos, v3d vel, v3d acc = null)
	{
		throw null;
	}

	public static cRun combine(List<cRun> arguments)
	{
		throw null;
	}

	public static void scale(cRun run, float scale)
	{
		throw null;
	}

	public static void slowToStop(cRun run, float accel, float pauseTime = 5f)
	{
		throw null;
	}

	public static cRun runToStop(v3d startPos, v3d startVel, float accel)
	{
		throw null;
	}

	public static v3d position(cRun run, float t)
	{
		throw null;
	}

	public v3d position(float t = 0f)
	{
		throw null;
	}

	public static void positionVar(cRun run, float t, v3d pos, bool useStop = true)
	{
		throw null;
	}

	public static v3d velocity(cRun run, float t)
	{
		throw null;
	}

	public v3d velocity(float t = 0f)
	{
		throw null;
	}

	public void velVar(float t, v3d vel)
	{
		throw null;
	}

	public static bool stopAtEnd(cRun run, float accel)
	{
		throw null;
	}

	public static bool alwaysStopAtEnd(cRun run, float accel)
	{
		throw null;
	}

	public static bool chopStart(cRun run, float interval)
	{
		throw null;
	}

	public static void chopEnd(cRun run, float interval)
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

	public static float getLimit(cRun run, int sign = 1, int axis = 0)
	{
		throw null;
	}

	public static v2d[] makeAABB(float x0, float y0, float x1, float y1)
	{
		throw null;
	}

	public static v2d[] makeRunAABB(cRun run)
	{
		throw null;
	}

	public static bool collideAABBs(v2d[] a0, v2d[] a1)
	{
		throw null;
	}

	public static bool lineSegVAABB(v3d p1, v3d p2, v2d[] ab)
	{
		throw null;
	}

	public static bool pointInsideAABB(v3d point, v2d[] ab)
	{
		throw null;
	}

	public static float getAABBSide(v3d p0, v3d p1, v2d[] ab)
	{
		throw null;
	}

	public static float getAABBAngle(v2d p0, v2d p1)
	{
		throw null;
	}

	public static v2d getAABBEdge(v3d p0, v3d p1, v2d[] ab, float sign)
	{
		throw null;
	}

	public static v3d projectPointOutOfAABB(v3d p, v2d[] ab, int sideX = -1, int sideY = -1)
	{
		throw null;
	}

	public void equals(cRun r)
	{
		throw null;
	}

	public void offsetFromPos(cPlayer player, v3d centre, float radius, float startTime)
	{
		throw null;
	}

	static cRun()
	{
		throw null;
	}
}
