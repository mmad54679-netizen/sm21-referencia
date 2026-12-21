// namespace: (global)
// kind: class
// source: dump.cs lines 455491-455648

public class cRun // TypeDefIndex: 8780
{
	// Fields
	public List<cRunSection> sections; // 0x10
	public int numSections; // 0x18
	public float stop; // 0x1C
	public List<cRunSection> newSections; // 0x20
	public int newNumSections; // 0x28
	public bool used; // 0x2C
	public static float walkSpeed; // 0x0
	public static float jogSpeed; // 0x4
	public static float sprintSpeed; // 0x8
	public static float[] walkRange; // 0x10
	public static float[] jogRange; // 0x18
	public static float[] sprintRange; // 0x20
	private static int runSectionCount; // 0x28
	private static int i; // 0x2C
	private static cRunSection currentRunSection; // 0x30
	private static v3d pos; // 0x38
	private static v3d runPosReturn; // 0x40
	private static v3d runPosScaled; // 0x48
	private static int chopStartTotal; // 0x50
	private static int chopEndIndex; // 0x54
	private static cRunSection choppedSection; // 0x58

	// Methods

	// RVA: 0x1095EC8 Offset: 0x1095EC8 VA: 0x1095EC8
	public void .ctor(v3d vInitPosition, v3d vInitVelocity, float stopTime = 0, v3d vInitAcceleration) { }

	// RVA: 0x1096044 Offset: 0x1096044 VA: 0x1096044
	public static float randSpeed(string type) { }

	// RVA: 0x1096264 Offset: 0x1096264 VA: 0x1096264
	public static cRun append(cPerson player, v3d dest, float speed, float acc, int transition = 1, float time = 1) { }

	// RVA: 0x1096878 Offset: 0x1096878 VA: 0x1096878
	public static cRun moveTo(v3d vFrom, v3d vTo, v3d vel, float speed, float acc) { }

	// RVA: 0x1096EF0 Offset: 0x1096EF0 VA: 0x1096EF0
	public static cRun moveToTime(v3d vFrom, v3d vTo, v3d vel, float t, float a) { }

	// RVA: 0x1097504 Offset: 0x1097504 VA: 0x1097504
	public static cRun moveToTimex(v3d vFrom, v3d vTo, v3d vel, float a, float t, float v2 = 0) { }

	// RVA: 0x109785C Offset: 0x109785C VA: 0x109785C
	public static cRun createFollowingRun(cRun run, Dictionary<string, object> options) { }

	// RVA: 0x1097F28 Offset: 0x1097F28 VA: 0x1097F28
	public static cRun createRunFromTo(v3d vFrom, v3d vTo, float speed) { }

	// RVA: 0x1098018 Offset: 0x1098018 VA: 0x1098018
	public static cRun standStill(v3d pos, float t) { }

	// RVA: 0x10980D8 Offset: 0x10980D8 VA: 0x10980D8
	public static cRun leaveOrEnterPitch(v3d pos, string type, int goalDirection, float speed, bool enter = False) { }

	// RVA: 0x1098344 Offset: 0x1098344 VA: 0x1098344
	public static cRun subApproachPitch(int goalDirection, bool enter) { }

	// RVA: 0x1097CF0 Offset: 0x1097CF0 VA: 0x1097CF0
	public static cRun copy(cRun run, cRun oldData) { }

	// RVA: 0x10986AC Offset: 0x10986AC VA: 0x10986AC
	public static void checkNaN(cRun run) { }

	// RVA: 0x1097408 Offset: 0x1097408 VA: 0x1097408
	public static void addSection(cRun r, float t, v3d pos, v3d vel, v3d acc) { }

	// RVA: 0x1098578 Offset: 0x1098578 VA: 0x1098578
	public static cRun combine(List<cRun> arguments) { }

	// RVA: 0x10987BC Offset: 0x10987BC VA: 0x10987BC
	public static void scale(cRun run, float scale) { }

	// RVA: 0x10988E4 Offset: 0x10988E4 VA: 0x10988E4
	public static void slowToStop(cRun run, float accel, float pauseTime = 5) { }

	// RVA: 0x1098A6C Offset: 0x1098A6C VA: 0x1098A6C
	public static cRun runToStop(v3d startPos, v3d startVel, float accel) { }

	// RVA: 0x10964B0 Offset: 0x10964B0 VA: 0x10964B0
	public static v3d position(cRun run, float t) { }

	// RVA: 0x1098B48 Offset: 0x1098B48 VA: 0x1098B48
	public v3d position(float t = 0) { }

	// RVA: 0x1098F0C Offset: 0x1098F0C VA: 0x1098F0C
	public static void positionVar(cRun run, float t, v3d pos, bool useStop = True) { }

	// RVA: 0x1092860 Offset: 0x1092860 VA: 0x1092860
	public static v3d velocity(cRun run, float t) { }

	// RVA: 0x1097B24 Offset: 0x1097B24 VA: 0x1097B24
	public v3d velocity(float t = 0) { }

	// RVA: 0x10992C8 Offset: 0x10992C8 VA: 0x10992C8
	public void velVar(float t, v3d vel) { }

	// RVA: 0x10994B8 Offset: 0x10994B8 VA: 0x10994B8
	public static bool stopAtEnd(cRun run, float accel) { }

	// RVA: 0x10996C4 Offset: 0x10996C4 VA: 0x10996C4
	public static bool alwaysStopAtEnd(cRun run, float accel) { }

	// RVA: 0x10997D8 Offset: 0x10997D8 VA: 0x10997D8
	public static bool chopStart(cRun run, float interval) { }

	// RVA: 0x1099A68 Offset: 0x1099A68 VA: 0x1099A68
	public static void chopEnd(cRun run, float interval) { }

	// RVA: 0x1099C34 Offset: 0x1099C34 VA: 0x1099C34
	public bool chopStart(float interval) { }

	// RVA: 0x1099EC0 Offset: 0x1099EC0 VA: 0x1099EC0
	public void chopEnd(float interval) { }

	// RVA: 0x109A088 Offset: 0x109A088 VA: 0x109A088
	public static float getLimit(cRun run, int sign = 1, int axis = 0) { }

	// RVA: 0x109A4A4 Offset: 0x109A4A4 VA: 0x109A4A4
	public static v2d[] makeAABB(float x0, float y0, float x1, float y1) { }

	// RVA: 0x109A64C Offset: 0x109A64C VA: 0x109A64C
	public static v2d[] makeRunAABB(cRun run) { }

	// RVA: 0x109A77C Offset: 0x109A77C VA: 0x109A77C
	public static bool collideAABBs(v2d[] a0, v2d[] a1) { }

	// RVA: 0x109A970 Offset: 0x109A970 VA: 0x109A970
	public static bool lineSegVAABB(v3d p1, v3d p2, v2d[] ab) { }

	// RVA: 0x109AC10 Offset: 0x109AC10 VA: 0x109AC10
	public static bool pointInsideAABB(v3d point, v2d[] ab) { }

	// RVA: 0x109AC98 Offset: 0x109AC98 VA: 0x109AC98
	public static float getAABBSide(v3d p0, v3d p1, v2d[] ab) { }

	// RVA: 0x109ADEC Offset: 0x109ADEC VA: 0x109ADEC
	public static float getAABBAngle(v2d p0, v2d p1) { }

	// RVA: 0x109AEE8 Offset: 0x109AEE8 VA: 0x109AEE8
	public static v2d getAABBEdge(v3d p0, v3d p1, v2d[] ab, float sign) { }

	// RVA: 0x109B274 Offset: 0x109B274 VA: 0x109B274
	public static v3d projectPointOutOfAABB(v3d p, v2d[] ab, int sideX = -1, int sideY = -1) { }

	// RVA: 0x108FC10 Offset: 0x108FC10 VA: 0x108FC10
	public void equals(cRun r) { }

	// RVA: 0x109B564 Offset: 0x109B564 VA: 0x109B564
	public void offsetFromPos(cPlayer player, v3d centre, float radius, float startTime) { }

	// RVA: 0x109B758 Offset: 0x109B758 VA: 0x109B758
	private static void .cctor() { }
}

// Namespace: 
