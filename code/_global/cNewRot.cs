// namespace: (global)
// kind: class
// source: dump.cs lines 453845-453937

public class cNewRot // TypeDefIndex: 8726
{
	// Fields
	public List<cRotSection> sections; // 0x10
	public int numSections; // 0x18
	public float stop; // 0x1C
	public int flag; // 0x20
	public const float maxSpeed = 6;
	public const float maxAcc = 60;
	public float debugAng1; // 0x24

	// Methods

	// RVA: 0x1111084 Offset: 0x1111084 VA: 0x1111084
	public void .ctor(float angle = 0, float stopTime = 0) { }

	// RVA: 0x1111168 Offset: 0x1111168 VA: 0x1111168
	public void addSection(float t, float ang, float vel, float acc = 0) { }

	// RVA: 0x1111244 Offset: 0x1111244 VA: 0x1111244
	public bool chopStart(float time) { }

	// RVA: 0x1111834 Offset: 0x1111834 VA: 0x1111834
	public void chopEnd(float time) { }

	// RVA: 0x1111910 Offset: 0x1111910 VA: 0x1111910
	public bool syncToLiveTime(float liveTime) { }

	// RVA: 0x1111998 Offset: 0x1111998 VA: 0x1111998
	public static float clamp(float angle) { }

	// RVA: 0x11119E4 Offset: 0x11119E4 VA: 0x11119E4
	public static float fastest(float ang, float v0, float acc = 60) { }

	// RVA: 0x1111AC4 Offset: 0x1111AC4 VA: 0x1111AC4
	public static bool insideArc(float ang, float ang0, float ang1) { }

	// RVA: 0x1111B68 Offset: 0x1111B68 VA: 0x1111B68
	public static float clampToArc(float ang, float ang0, float ang1) { }

	// RVA: 0x1111C0C Offset: 0x1111C0C VA: 0x1111C0C
	public static bool arcOverlap(float a0, float a1, float b0, float b1) { }

	// RVA: 0x1111C94 Offset: 0x1111C94 VA: 0x1111C94
	public static bool arcIntersection(float[] a, float[] b) { }

	// RVA: 0x1111DDC Offset: 0x1111DDC VA: 0x1111DDC
	public static float vectorToAngle(v3d start, v3d end) { }

	// RVA: 0x1111E74 Offset: 0x1111E74 VA: 0x1111E74
	public static v3d angleToVector(float angle) { }

	// RVA: 0x1111F20 Offset: 0x1111F20 VA: 0x1111F20
	public static float pitchAngle(float angle, float goalDirection) { }

	// RVA: 0x1111F7C Offset: 0x1111F7C VA: 0x1111F7C
	public float turnTimeArc(float ang, float ang0, float ang1, float v0, ref float targetAngle, float vMax = 6, float acc = 60) { }

	// RVA: 0x1112108 Offset: 0x1112108 VA: 0x1112108
	public static float turnTime(float ang, float ang1, float v0, float vMax = 6, float acc = 60, float dir = 0) { }

	// RVA: 0x1112300 Offset: 0x1112300 VA: 0x1112300
	public static float turnDist(float ang, float v0, float t, float dir, float vMax = 6, float acc = 60) { }

	// RVA: 0x1112478 Offset: 0x1112478 VA: 0x1112478
	public static float[] turnDistArc(float ang, float v0, float t, float vMax = 6, float acc = 60) { }

	// RVA: 0x1112564 Offset: 0x1112564 VA: 0x1112564
	public float moveTo(float ang1, float v1, float dir = 0, float vMax = 6, float acc = 60) { }

	// RVA: 0x11129E4 Offset: 0x11129E4 VA: 0x11129E4
	public float moveToTime(float ang1, float t, float dir = 0, float acc = 60) { }

	// RVA: 0x11113D4 Offset: 0x11113D4 VA: 0x11113D4
	public float angle(float t = 0) { }

	// RVA: 0x1111630 Offset: 0x1111630 VA: 0x1111630
	public float angvel(float t = 0) { }

	// RVA: 0x1112CAC Offset: 0x1112CAC VA: 0x1112CAC
	public float rotFromRun(cNewRun run, float timeLimit = 5) { }

	// RVA: 0x1113294 Offset: 0x1113294 VA: 0x1113294
	public void constRot(float ang, float vel, float interval) { }

	// RVA: 0x11132AC Offset: 0x11132AC VA: 0x11132AC
	public float slowToStop(float acc = 60) { }

	// RVA: 0x111331C Offset: 0x111331C VA: 0x111331C
	public static float[] getKickArc(float halfArc, int goalDirection) { }
}

// Namespace: 
