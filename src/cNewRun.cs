using System.Collections.Generic;

public class cNewRun
{
	public List<cRunSection> sections;

	public float stop;

	private static int i;

	private static cRunSection currentRunSection;

	private static v3d pos;

	private static int positionSectionCount;

	private int positionSectionMax;

	private const int RUN_STATE_BLOCK_LENGTH = 10;

	private static int chopStartTotal;

	private static int chopEndIndex;

	private static cRunSection choppedSection;

	public cNewRun(v3d vInitPosition = null, float stopTime = 0f)
	{
		throw null;
	}

	public void addSection(float t, v3d pos, v3d vel, v3d acc = null)
	{
		throw null;
	}

	public int sectionsCount()
	{
		throw null;
	}

	public float moveTo(v3d vTo, float topSpeed, float acc)
	{
		throw null;
	}

	public float moveToX(v3d Ptarg, float v2 = 0f, float maxSpeed = 9f, float acc = 9f)
	{
		throw null;
	}

	public float moveToTime(v3d vTo, float t, float a)
	{
		throw null;
	}

	public void standStill(float t = 0.1f)
	{
		throw null;
	}

	public void teleport(v3d pos, v3d vel = null, float t = 0.1f)
	{
		throw null;
	}

	public static void checkNaN(cNewRun run)
	{
		throw null;
	}

	public static void scale(cNewRun run, float scale)
	{
		throw null;
	}

	public static void setStop(cNewRun run, float t)
	{
		throw null;
	}

	public void slowToStop(float accel)
	{
		throw null;
	}

	public float runToStop(float accel)
	{
		throw null;
	}

	public static void addStopAtDistance(cNewRun run, float distance)
	{
		throw null;
	}

	public int getSectionIndex(float t = 0f)
	{
		throw null;
	}

	public v3d position(float t = 0f, v3d res = null)
	{
		throw null;
	}

	public v3d velocity(float t = 0f, v3d res = null)
	{
		throw null;
	}

	public bool stopAtEnd(float accel)
	{
		throw null;
	}

	public bool chopStart(float time)
	{
		throw null;
	}

	public void chopEnd(float time)
	{
		throw null;
	}

	public bool syncToLiveTime(float liveTime)
	{
		throw null;
	}

	public static float getLimit(cNewRun run, int sign = 1, int axis = 0)
	{
		throw null;
	}

	public static v2d[] makeAABB(float x0, float y0, float x1, float y1)
	{
		throw null;
	}

	public static v2d[] makeRunAABB(cNewRun run)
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

	public void equals(cNewRun r)
	{
		throw null;
	}

	public void offsetFromPos(v3d centre, float radius, float startTime, float maxAccel)
	{
		throw null;
	}

	public static float randSpeed(string type)
	{
		throw null;
	}

	public v3d sectionVel(int idx)
	{
		throw null;
	}

	public float sectionEndTime(int idx)
	{
		throw null;
	}

	public float withdrawFromPos(float speed)
	{
		throw null;
	}

	static cNewRun()
	{
		throw null;
	}
}
