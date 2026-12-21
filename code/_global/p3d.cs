// namespace: (global)
// kind: class
// source: dump.cs lines 454181-454293

public class p3d // TypeDefIndex: 8734
{
	// Fields
	public v3d kickPosition; // 0x10
	public v3d kickVelocity; // 0x18
	public v3d kickForce; // 0x20
	public int maxBounces; // 0x28
	public float[] bounceRatios; // 0x30
	public float friction; // 0x38
	public float airFriction; // 0x3C
	public float mass; // 0x40
	public List<cCurveSection> sections; // 0x48
	public float t; // 0x50
	public cPlayer player; // 0x58
	public static Dictionary<string, object> globalProperties; // 0x0
	private const float pcsPostY = 3.66;
	private const float pcsPostZ = 2.44;
	private const float pcsNetFrig = 0.03;
	private v3d[] pcsGoalPlanesMid; // 0x60
	private v3d[] pcsGoalPlanesIn; // 0x68
	private v3d[] pcsGoalPlanesOut; // 0x70
	private static float xPos; // 0x8
	private static float yPos; // 0xC
	private static float zPos; // 0x10
	private static float tSqrd; // 0x14
	private static float fexp; // 0x18
	private static float fexpSqrd; // 0x1C

	// Methods

	// RVA: 0x22A77E0 Offset: 0x22A77E0 VA: 0x22A77E0
	public void .ctor(v3d pos, v3d vel, v3d force) { }

	// RVA: 0x22A834C Offset: 0x22A834C VA: 0x22A834C
	public void chopEnd(float time) { }

	// RVA: 0x22A8404 Offset: 0x22A8404 VA: 0x22A8404
	public bool chopStart(float time) { }

	// RVA: 0x22A84BC Offset: 0x22A84BC VA: 0x22A84BC
	public void preCalcSections(bool checkGoal = False, bool checkSides = False) { }

	// RVA: 0x22A9794 Offset: 0x22A9794 VA: 0x22A9794
	private p3d clone() { }

	// RVA: 0x22AA360 Offset: 0x22AA360 VA: 0x22AA360
	public void setBounceRatios(float[] ratios) { }

	// RVA: 0x22AA368 Offset: 0x22AA368 VA: 0x22AA368
	public void addForce(v3d force) { }

	// RVA: 0x22AA3E4 Offset: 0x22AA3E4 VA: 0x22AA3E4
	public void setFriction(float fric) { }

	// RVA: 0x22AA3EC Offset: 0x22AA3EC VA: 0x22AA3EC
	public void setAirFriction(float friction) { }

	// RVA: 0x22AA3F4 Offset: 0x22AA3F4 VA: 0x22AA3F4
	public void setMass(float m) { }

	// RVA: 0x22AA3FC Offset: 0x22AA3FC VA: 0x22AA3FC
	public void setMaxBounces(int max) { }

	// RVA: 0x22AA404 Offset: 0x22AA404 VA: 0x22AA404
	public cCurveSection useSectionAtTime(float t) { }

	// RVA: 0x22AA5B4 Offset: 0x22AA5B4 VA: 0x22AA5B4
	public v3d position(float time, v3d res) { }

	// RVA: 0x22A992C Offset: 0x22A992C VA: 0x22A992C
	private v3d preCalcPosition(float time, v3d res) { }

	// RVA: 0x22AA95C Offset: 0x22AA95C VA: 0x22AA95C
	public v3d velocity(float time) { }

	// RVA: 0x22A9FF8 Offset: 0x22A9FF8 VA: 0x22A9FF8
	private v3d preCalcVelocity(float t) { }

	// RVA: 0x22AA318 Offset: 0x22AA318 VA: 0x22AA318
	private float maxHeight() { }

	// RVA: 0x22AABDC Offset: 0x22AABDC VA: 0x22AABDC
	public float maxHeight(float time) { }

	// RVA: 0x22AAC74 Offset: 0x22AAC74 VA: 0x22AAC74
	public v3d[] genPoints(cBall ball, float interval, float timeStep, bool ignoreSideline = False) { }

	// RVA: 0x22AAE9C Offset: 0x22AAE9C VA: 0x22AAE9C
	public static List<int> prunePoints(v3d[] ballPoints, int steps, bool ignoreSideline = False) { }

	// RVA: 0x22AB04C Offset: 0x22AB04C VA: 0x22AB04C
	public static cCollisionInfo collidePoints(v3d[] ballPoints, cBall ball, int steps, bool checkPosts, float timeStep = 0.0333333, float baseTime = 0) { }

	// RVA: 0x22ABE3C Offset: 0x22ABE3C VA: 0x22ABE3C
	public static bool stayInBox(v3d[] ballPoints, int steps, v2d[] box) { }

	// RVA: 0x22ABB3C Offset: 0x22ABB3C VA: 0x22ABB3C
	public static void sweptSphereVSphere(v3d s0, v3d s1, v3d C, float rad2, collideData collide, int postIndex) { }

	// RVA: 0x22AB7C4 Offset: 0x22AB7C4 VA: 0x22AB7C4
	public static void sweptSphereVAxis(v3d s0, v3d s1, v3d C, int axisIdx, float rad2, collideData collide, int postIndex) { }

	// RVA: 0x22A9C34 Offset: 0x22A9C34 VA: 0x22A9C34
	public cVecFloat intersectGoalPlane(v3d p0, v3d p1, v3d planePos, v3d planeNorm) { }

	// RVA: 0x22AA1D4 Offset: 0x22AA1D4 VA: 0x22AA1D4
	public cVecFloat intersectSidePlane(v3d p0, v3d p1, v3d planePos, v3d planeNorm) { }

	// RVA: 0x22AC154 Offset: 0x22AC154 VA: 0x22AC154
	private static void .cctor() { }
}

// Namespace: 
