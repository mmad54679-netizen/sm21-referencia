// namespace: (global)
// kind: class
// source: dump.cs lines 457278-457475

public class v3d // TypeDefIndex: 8826
{
	// Fields
	public float vx; // 0x10
	public float vy; // 0x14
	public float vz; // 0x18
	private static v3d distSqrdVec; // 0x0
	private static v3d distSqrdXYVec; // 0x8
	private static v3d direction1; // 0x10
	private static v3d direction2; // 0x18

	// Properties
	public float Item { get; set; }

	// Methods

	// RVA: 0x22AC484 Offset: 0x22AC484 VA: 0x22AC484
	public void .ctor(Vector3 vector) { }

	// RVA: 0x22AC12C Offset: 0x22AC12C VA: 0x22AC12C
	public float get_Item(int index) { }

	// RVA: 0x22AC108 Offset: 0x22AC108 VA: 0x22AC108
	public void set_Item(int index, float value) { }

	// RVA: 0x22A81AC Offset: 0x22A81AC VA: 0x22A81AC
	public void .ctor(float x = 0, float y = 0, float z = 0) { }

	// RVA: 0x22AC4D0 Offset: 0x22AC4D0 VA: 0x22AC4D0
	public Vector3 toVector3(bool pitchVector = False) { }

	// RVA: 0x22AC524 Offset: 0x22AC524 VA: 0x22AC524
	public static v3d fromVector3(Vector3 v) { }

	// RVA: 0x22AC5A4 Offset: 0x22AC5A4 VA: 0x22AC5A4
	public void Reset() { }

	// RVA: 0x22A9F20 Offset: 0x22A9F20 VA: 0x22A9F20
	public static v3d add(v3d vec, v3d vec2, bool makeNew = False) { }

	// RVA: 0x22AA940 Offset: 0x22AA940 VA: 0x22AA940
	public static v3d set(v3d vec, float x = 0, float y = 0, float z = 0) { }

	// RVA: 0x22AC5B0 Offset: 0x22AC5B0 VA: 0x22AC5B0
	public static float sqDistPointLineSeg(v3d a, v3d b, v3d p) { }

	// RVA: 0x22AC730 Offset: 0x22AC730 VA: 0x22AC730
	public static v3d nearestPoint(v3d a, v3d b, v3d p) { }

	// RVA: 0x22AC8F4 Offset: 0x22AC8F4 VA: 0x22AC8F4
	public static v3d distanceFrom(v3d centre, float radius, v3d start) { }

	// RVA: 0x22A9E50 Offset: 0x22A9E50 VA: 0x22A9E50
	public static v3d scale(v3d vec, float scale, bool makeNew = False) { }

	// RVA: 0x22ACA94 Offset: 0x22ACA94 VA: 0x22ACA94
	public static v3d scale(v3d vec, float scale, v3d res) { }

	// RVA: 0x22A829C Offset: 0x22A829C VA: 0x22A829C
	public static v3d scaleXY(v3d vec, float scale, v3d res) { }

	// RVA: 0x22AC99C Offset: 0x22AC99C VA: 0x22AC99C
	public static v3d normScale(v3d vec, float scale, bool makeNew = False) { }

	// RVA: 0x22A9D78 Offset: 0x22A9D78 VA: 0x22A9D78
	public static v3d sub(v3d vec, v3d vec2, bool makeNew = False) { }

	// RVA: 0x22ACAD8 Offset: 0x22ACAD8 VA: 0x22ACAD8
	public static v3d sub(v3d vec, v3d vec2, bool makeNew, v3d vMakeNewOverwrite) { }

	// RVA: 0x22ACB64 Offset: 0x22ACB64 VA: 0x22ACB64
	public static v3d projectionOf(v3d vec, v3d vVector) { }

	// RVA: 0x22ACBFC Offset: 0x22ACBFC VA: 0x22ACBFC
	public static v3d rejectionOf(v3d vec, v3d vVector, v3d projection) { }

	// RVA: 0x22ABD84 Offset: 0x22ABD84 VA: 0x22ABD84
	public static v3d bounce(v3d vec, v3d normal) { }

	// RVA: 0x22ACCAC Offset: 0x22ACCAC VA: 0x22ACCAC
	public static v3d negate(v3d vec, bool makeNew = False) { }

	// RVA: 0x22ABEF8 Offset: 0x22ABEF8 VA: 0x22ABEF8
	public static float length(v3d vec) { }

	// RVA: 0x22AC8C4 Offset: 0x22AC8C4 VA: 0x22AC8C4
	public static float lengthSquared(v3d vec) { }

	// RVA: 0x22ACD68 Offset: 0x22ACD68 VA: 0x22ACD68
	public static float distSquared(v3d v0, v3d v1) { }

	// RVA: 0x22ACDB0 Offset: 0x22ACDB0 VA: 0x22ACDB0
	public static float distSquaredXY(v3d v0, v3d v1) { }

	// RVA: 0x22ACDE0 Offset: 0x22ACDE0 VA: 0x22ACDE0
	public static float dist(v3d v0, v3d v1) { }

	// RVA: 0x22ABFB0 Offset: 0x22ABFB0 VA: 0x22ABFB0
	public static v3d normalize(v3d vec, bool makeNew = False) { }

	// RVA: 0x22ACEBC Offset: 0x22ACEBC VA: 0x22ACEBC
	public static v3d normalize(v3d vec, v3d res) { }

	// RVA: 0x22ACFB4 Offset: 0x22ACFB4 VA: 0x22ACFB4
	public static v3d setLengthXY(v3d vec, float val, bool makeNew = False) { }

	// RVA: 0x22A98C0 Offset: 0x22A98C0 VA: 0x22A98C0
	public static float getLengthXY(v3d vec) { }

	// RVA: 0x22AD12C Offset: 0x22AD12C VA: 0x22AD12C
	public static float directionXY(v3d vec) { }

	// RVA: 0x22AD1EC Offset: 0x22AD1EC VA: 0x22AD1EC
	public static float v3d_directionXZ(v3d vec) { }

	// RVA: 0x22AD2B0 Offset: 0x22AD2B0 VA: 0x22AD2B0
	public static v3d rotateXY(v3d vec, float angle, bool makeNew = False) { }

	// RVA: 0x22AD3C0 Offset: 0x22AD3C0 VA: 0x22AD3C0
	public static v3d rotateXZ(v3d vec, float angle, bool makeNew = False) { }

	// RVA: 0x22AD4DC Offset: 0x22AD4DC VA: 0x22AD4DC
	public static v3d rotateYZ(v3d vec, float angle, bool makeNew) { }

	// RVA: 0x22AD5EC Offset: 0x22AD5EC VA: 0x22AD5EC
	public static void checkNaN(v3d vec) { }

	// RVA: 0x22AD680 Offset: 0x22AD680 VA: 0x22AD680
	public static float xyDirectionTo(v3d vec, v3d vVec) { }

	// RVA: 0x22AD800 Offset: 0x22AD800 VA: 0x22AD800
	public static float xzDirectionTo(v3d vec, v3d vVec) { }

	// RVA: 0x22AD8A4 Offset: 0x22AD8A4 VA: 0x22AD8A4
	public static float distXY(v3d v0, v3d v1) { }

	// RVA: 0x22AD95C Offset: 0x22AD95C VA: 0x22AD95C
	public static float xzDistanceTo(v3d vec, v3d vPoint) { }

	// RVA: 0x22AD0A4 Offset: 0x22AD0A4 VA: 0x22AD0A4
	public static v3d flattenZ(v3d vec, bool makeNew = False) { }

	// RVA: 0x22AD9F4 Offset: 0x22AD9F4 VA: 0x22AD9F4
	public static v3d flattenY(v3d vec, bool makeNew) { }

	// RVA: 0x22ADA84 Offset: 0x22ADA84 VA: 0x22ADA84
	public static float angleTo(v3d vec, v3d vVector) { }

	// RVA: 0x22ADB74 Offset: 0x22ADB74 VA: 0x22ADB74
	public static v3d rotateZ(v3d vec, float angle, bool makeNew = False) { }

	// RVA: 0x22ADCD0 Offset: 0x22ADCD0 VA: 0x22ADCD0
	public static float radToDeg(float angle) { }

	// RVA: 0x22ADCEC Offset: 0x22ADCEC VA: 0x22ADCEC
	public static float degToRad(float angle) { }

	// RVA: 0x22A9880 Offset: 0x22A9880 VA: 0x22A9880
	public static float dot(v3d vec, v3d vec2) { }

	// RVA: 0x22AD720 Offset: 0x22AD720 VA: 0x22AD720
	public static v3d cross(v3d vec, v3d vec2, bool makeNew = False) { }

	// RVA: 0x22A81F4 Offset: 0x22A81F4 VA: 0x22A81F4
	public static v3d clone(v3d vec) { }

	// RVA: 0x22AAE68 Offset: 0x22AAE68 VA: 0x22AAE68
	public static void copy(v3d vec0, v3d vec1) { }

	// RVA: 0x22ADD08 Offset: 0x22ADD08 VA: 0x22ADD08
	public static v3d v3d_toLocalXY(v3d vLocalOrigin, v3d vLocalDirection, v3d v, bool isVelocity, bool makeNew) { }

	// RVA: 0x22ADE14 Offset: 0x22ADE14 VA: 0x22ADE14
	public static cMinPath minPathToLine(v3d vPoint, v3d vStart, v3d vEnd, bool noEndCheck = False) { }

	// RVA: 0x22AE0C4 Offset: 0x22AE0C4 VA: 0x22AE0C4
	public static v3d pitchPos(float goalDirection, v3d pos, bool makeNew = False) { }

	// RVA: 0x22AE1BC Offset: 0x22AE1BC VA: 0x22AE1BC
	public string ToString() { }

	// RVA: 0x22AE3EC Offset: 0x22AE3EC VA: 0x22AE3EC
	public static v3d Lerp(v3d start, v3d end, float time) { }

	// RVA: 0x22AE4A4 Offset: 0x22AE4A4 VA: 0x22AE4A4
	public string toString() { }

	// RVA: 0x22AE630 Offset: 0x22AE630 VA: 0x22AE630
	public void equals(v3d v) { }

	// RVA: 0x22AE6E8 Offset: 0x22AE6E8 VA: 0x22AE6E8
	public static float CompareDirection(v3d common, v3d v1, v3d v2) { }

	// RVA: 0x22AE7D4 Offset: 0x22AE7D4 VA: 0x22AE7D4
	private static void .cctor() { }
}

// Namespace: 
