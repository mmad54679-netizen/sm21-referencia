// namespace: (global)
// kind: class
// source: dump.cs lines 455362-455472

public class cRot // TypeDefIndex: 8778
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

	// RVA: 0x109373C Offset: 0x109373C VA: 0x109373C
	public void .ctor() { }

	// RVA: 0x10937B0 Offset: 0x10937B0 VA: 0x10937B0
	public void .ctor(float ang, float vel = 0, float acc = 0, float stopTime = 0) { }

	// RVA: 0x10938EC Offset: 0x10938EC VA: 0x10938EC
	public void addSection(float ang, float vel, float acc, float t, float stop = 0) { }

	// RVA: 0x10939C0 Offset: 0x10939C0 VA: 0x10939C0
	public cRot copy(cRot oldData) { }

	// RVA: 0x1093B80 Offset: 0x1093B80 VA: 0x1093B80
	public bool chopStart(float interval) { }

	// RVA: 0x109408C Offset: 0x109408C VA: 0x109408C
	public void chopEnd(float interval) { }

	// RVA: 0x1094168 Offset: 0x1094168 VA: 0x1094168
	public static float clamp(float angle) { }

	// RVA: 0x10941B4 Offset: 0x10941B4 VA: 0x10941B4
	public static float fastest(float ang, float v0, float acc = 60) { }

	// RVA: 0x1094294 Offset: 0x1094294 VA: 0x1094294
	public static bool insideArc(float ang, float ang0, float ang1) { }

	// RVA: 0x1094338 Offset: 0x1094338 VA: 0x1094338
	public static float clampToArc(float ang, float ang0, float ang1) { }

	// RVA: 0x10943DC Offset: 0x10943DC VA: 0x10943DC
	public static bool arcOverlap(float a0, float a1, float b0, float b1) { }

	// RVA: 0x1094464 Offset: 0x1094464 VA: 0x1094464
	public static bool arcIntersection(float[] a, float[] b) { }

	// RVA: 0x10945AC Offset: 0x10945AC VA: 0x10945AC
	public static float vectorToAngle(v3d start, v3d end) { }

	// RVA: 0x1094644 Offset: 0x1094644 VA: 0x1094644
	public static v3d angleToVector(float angle) { }

	// RVA: 0x10946F0 Offset: 0x10946F0 VA: 0x10946F0
	public static float pitchAngle(float angle, float goalDirection) { }

	// RVA: 0x109474C Offset: 0x109474C VA: 0x109474C
	public float turnTimeArc(float ang, float ang0, float ang1, float v0, ref float targetAngle, float vMax = 6, float acc = 60) { }

	// RVA: 0x10948D8 Offset: 0x10948D8 VA: 0x10948D8
	public static float turnTime(float ang, float ang1, float v0, float vMax = 6, float acc = 60, float dir = 0) { }

	// RVA: 0x1094AD0 Offset: 0x1094AD0 VA: 0x1094AD0
	public static float turnDist(float ang, float v0, float t, float dir, float vMax = 6, float acc = 60) { }

	// RVA: 0x1094C48 Offset: 0x1094C48 VA: 0x1094C48
	public static float[] turnDistArc(float ang, float v0, float t, float vMax = 6, float acc = 60) { }

	// RVA: 0x1094D34 Offset: 0x1094D34 VA: 0x1094D34
	public static cRot moveTo(float ang, float ang1, float v0, float v1, float dir = 0, float vMax = 6, float acc = 60) { }

	// RVA: 0x1095258 Offset: 0x1095258 VA: 0x1095258
	public static cRot moveToTime(float ang, float ang1, float v0, float t, float dir = 0, float acc = 60, float maxAccel = 120) { }

	// RVA: 0x1093D68 Offset: 0x1093D68 VA: 0x1093D68
	public float angle(float t = 0) { }

	// RVA: 0x1093F28 Offset: 0x1093F28 VA: 0x1093F28
	public float angvel(float t = 0) { }

	// RVA: 0x109551C Offset: 0x109551C VA: 0x109551C
	public static cRot rotFromRun(cRun run, float ang, float timeLimit = 5) { }

	// RVA: 0x109580C Offset: 0x109580C VA: 0x109580C
	public static cRot rotFromRun(cNewRun run, float ang, float timeLimit = 5) { }

	// RVA: 0x10959EC Offset: 0x10959EC VA: 0x10959EC
	public static cRot constRot(float ang, float vel, float stop) { }

	// RVA: 0x1095740 Offset: 0x1095740 VA: 0x1095740
	public void combine(cRot rot) { }

	// RVA: 0x1095A70 Offset: 0x1095A70 VA: 0x1095A70
	public static cRot append(cPlayer player, float destAng, float speed, float acc, int transition = 1, float time = 1, float maxAccel = 120) { }

	// RVA: 0x1095BF0 Offset: 0x1095BF0 VA: 0x1095BF0
	public float averageAngvel() { }

	// RVA: 0x1095C84 Offset: 0x1095C84 VA: 0x1095C84
	public static cRot slowToStop(float ang, float vel, float acc = 60) { }

	// RVA: 0x108F9B4 Offset: 0x108F9B4 VA: 0x108F9B4
	public void equals(cRot r) { }

	// RVA: 0x1095D54 Offset: 0x1095D54 VA: 0x1095D54
	public static float[] getKickArc(float halfArc, int goalDirection) { }
}

// Namespace: 
