using System.Collections.Generic;

public class p3d
{
	public v3d kickPosition;

	public v3d kickVelocity;

	public v3d kickForce;

	public int maxBounces;

	public float[] bounceRatios;

	public float friction;

	public float airFriction;

	public float mass;

	public List<cCurveSection> sections;

	public float t;

	public cPlayer player;

	public static Dictionary<string, object> globalProperties;

	private const float pcsPostY = 3.66f;

	private const float pcsPostZ = 2.44f;

	private const float pcsNetFrig = 0.03f;

	private v3d[] pcsGoalPlanesMid;

	private v3d[] pcsGoalPlanesIn;

	private v3d[] pcsGoalPlanesOut;

	private static float xPos;

	private static float yPos;

	private static float zPos;

	private static float tSqrd;

	private static float fexp;

	private static float fexpSqrd;

	public p3d(v3d pos, v3d vel, v3d force = null)
	{
		throw null;
	}

	public void chopEnd(float time)
	{
		throw null;
	}

	public bool chopStart(float time)
	{
		throw null;
	}

	public void preCalcSections(bool checkGoal = false, bool checkSides = false)
	{
		throw null;
	}

	private p3d clone()
	{
		throw null;
	}

	public void setBounceRatios(float[] ratios)
	{
		throw null;
	}

	public void addForce(v3d force)
	{
		throw null;
	}

	public void setFriction(float fric)
	{
		throw null;
	}

	public void setAirFriction(float friction)
	{
		throw null;
	}

	public void setMass(float m)
	{
		throw null;
	}

	public void setMaxBounces(int max)
	{
		throw null;
	}

	public cCurveSection useSectionAtTime(float t)
	{
		throw null;
	}

	public v3d position(float time, v3d res = null)
	{
		throw null;
	}

	private v3d preCalcPosition(float time, v3d res = null)
	{
		throw null;
	}

	public v3d velocity(float time)
	{
		throw null;
	}

	private v3d preCalcVelocity(float t)
	{
		throw null;
	}

	private float maxHeight()
	{
		throw null;
	}

	public float maxHeight(float time)
	{
		throw null;
	}

	public v3d[] genPoints(cBall ball, float interval, float timeStep, bool ignoreSideline = false)
	{
		throw null;
	}

	public static List<int> prunePoints(v3d[] ballPoints, int steps, bool ignoreSideline = false)
	{
		throw null;
	}

	public static cCollisionInfo collidePoints(v3d[] ballPoints, cBall ball, int steps, bool checkPosts, float timeStep = 0.0333333f, float baseTime = 0f)
	{
		throw null;
	}

	public static bool stayInBox(v3d[] ballPoints, int steps, v2d[] box)
	{
		throw null;
	}

	public static void sweptSphereVSphere(v3d s0, v3d s1, v3d C, float rad2, collideData collide, int postIndex)
	{
		throw null;
	}

	public static void sweptSphereVAxis(v3d s0, v3d s1, v3d C, int axisIdx, float rad2, collideData collide, int postIndex)
	{
		throw null;
	}

	public cVecFloat intersectGoalPlane(v3d p0, v3d p1, v3d planePos, v3d planeNorm)
	{
		throw null;
	}

	public cVecFloat intersectSidePlane(v3d p0, v3d p1, v3d planePos, v3d planeNorm)
	{
		throw null;
	}

	static p3d()
	{
		throw null;
	}
}
