// namespace: (global)
// kind: class
// source: dump.cs lines 453972-454104

public class cNewRun // TypeDefIndex: 8729
{
	// Fields
	public List<cRunSection> sections; // 0x10
	public float stop; // 0x18
	private static int i; // 0x0
	private static cRunSection currentRunSection; // 0x8
	private static v3d pos; // 0x10
	private static int positionSectionCount; // 0x18
	private int positionSectionMax; // 0x1C
	private const int RUN_STATE_BLOCK_LENGTH = 10;
	private static int chopStartTotal; // 0x1C
	private static int chopEndIndex; // 0x20
	private static cRunSection choppedSection; // 0x28

	// Methods

	// RVA: 0x1110784 Offset: 0x1110784 VA: 0x1110784
	public void .ctor(v3d vInitPosition, float stopTime = 0) { }

	// RVA: 0x1113454 Offset: 0x1113454 VA: 0x1113454
	public void addSection(float t, v3d pos, v3d vel, v3d acc) { }

	// RVA: 0x111356C Offset: 0x111356C VA: 0x111356C
	public int sectionsCount() { }

	// RVA: 0x11135BC Offset: 0x11135BC VA: 0x11135BC
	public float moveTo(v3d vTo, float topSpeed, float acc) { }

	// RVA: 0x11143DC Offset: 0x11143DC VA: 0x11143DC
	public float moveToX(v3d Ptarg, float v2 = 0, float maxSpeed = 9, float acc = 9) { }

	// RVA: 0x1114F90 Offset: 0x1114F90 VA: 0x1114F90
	public float moveToTime(v3d vTo, float t, float a) { }

	// RVA: 0x111547C Offset: 0x111547C VA: 0x111547C
	public void standStill(float t = 0.1) { }

	// RVA: 0x1115528 Offset: 0x1115528 VA: 0x1115528
	public void teleport(v3d pos, v3d vel, float t = 0.1) { }

	// RVA: 0x11155D0 Offset: 0x11155D0 VA: 0x11155D0
	public static void checkNaN(cNewRun run) { }

	// RVA: 0x11156E8 Offset: 0x11156E8 VA: 0x11156E8
	public static void scale(cNewRun run, float scale) { }

	// RVA: 0x1115818 Offset: 0x1115818 VA: 0x1115818
	public static void setStop(cNewRun run, float t) { }

	// RVA: 0x1115830 Offset: 0x1115830 VA: 0x1115830
	public void slowToStop(float accel) { }

	// RVA: 0x1115928 Offset: 0x1115928 VA: 0x1115928
	public float runToStop(float accel) { }

	// RVA: 0x1115A18 Offset: 0x1115A18 VA: 0x1115A18
	public static void addStopAtDistance(cNewRun run, float distance) { }

	// RVA: 0x1115AC8 Offset: 0x1115AC8 VA: 0x1115AC8
	public int getSectionIndex(float t = 0) { }

	// RVA: 0x1113C40 Offset: 0x1113C40 VA: 0x1113C40
	public v3d position(float t = 0, v3d res) { }

	// RVA: 0x1112E40 Offset: 0x1112E40 VA: 0x1112E40
	public v3d velocity(float t = 0, v3d res) { }

	// RVA: 0x1115E1C Offset: 0x1115E1C VA: 0x1115E1C
	public bool stopAtEnd(float accel) { }

	// RVA: 0x1115FF4 Offset: 0x1115FF4 VA: 0x1115FF4
	public bool chopStart(float time) { }

	// RVA: 0x11161B8 Offset: 0x11161B8 VA: 0x11161B8
	public void chopEnd(float time) { }

	// RVA: 0x11163B0 Offset: 0x11163B0 VA: 0x11163B0
	public bool syncToLiveTime(float liveTime) { }

	// RVA: 0x1116438 Offset: 0x1116438 VA: 0x1116438
	public static float getLimit(cNewRun run, int sign = 1, int axis = 0) { }

	// RVA: 0x1116858 Offset: 0x1116858 VA: 0x1116858
	public static v2d[] makeAABB(float x0, float y0, float x1, float y1) { }

	// RVA: 0x1116A00 Offset: 0x1116A00 VA: 0x1116A00
	public static v2d[] makeRunAABB(cNewRun run) { }

	// RVA: 0x1116B30 Offset: 0x1116B30 VA: 0x1116B30
	public static bool collideAABBs(v2d[] a0, v2d[] a1) { }

	// RVA: 0x1116D24 Offset: 0x1116D24 VA: 0x1116D24
	public static bool lineSegVAABB(v3d p1, v3d p2, v2d[] ab) { }

	// RVA: 0x1116FC4 Offset: 0x1116FC4 VA: 0x1116FC4
	public static bool pointInsideAABB(v3d point, v2d[] ab) { }

	// RVA: 0x111704C Offset: 0x111704C VA: 0x111704C
	public static float getAABBSide(v3d p0, v3d p1, v2d[] ab) { }

	// RVA: 0x11171A0 Offset: 0x11171A0 VA: 0x11171A0
	public static float getAABBAngle(v2d p0, v2d p1) { }

	// RVA: 0x111729C Offset: 0x111729C VA: 0x111729C
	public static v2d getAABBEdge(v3d p0, v3d p1, v2d[] ab, float sign) { }

	// RVA: 0x1117628 Offset: 0x1117628 VA: 0x1117628
	public static v3d projectPointOutOfAABB(v3d p, v2d[] ab, int sideX = -1, int sideY = -1) { }

	// RVA: 0x1117918 Offset: 0x1117918 VA: 0x1117918
	public void equals(cNewRun r) { }

	// RVA: 0x1117AEC Offset: 0x1117AEC VA: 0x1117AEC
	public void offsetFromPos(v3d centre, float radius, float startTime, float maxAccel) { }

	// RVA: 0x1117C84 Offset: 0x1117C84 VA: 0x1117C84
	public static float randSpeed(string type) { }

	// RVA: 0x1117E8C Offset: 0x1117E8C VA: 0x1117E8C
	public v3d sectionVel(int idx) { }

	// RVA: 0x1117F34 Offset: 0x1117F34 VA: 0x1117F34
	public float sectionEndTime(int idx) { }

	// RVA: 0x1117FFC Offset: 0x1117FFC VA: 0x1117FFC
	public float withdrawFromPos(float speed) { }

	// RVA: 0x1118170 Offset: 0x1118170 VA: 0x1118170
	private static void .cctor() { }
}

// Namespace: 
