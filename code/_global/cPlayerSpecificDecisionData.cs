// namespace: (global)
// kind: class
// source: dump.cs lines 452319-452363

public class cPlayerSpecificDecisionData // TypeDefIndex: 8663
{
	// Fields
	public cPlayer player; // 0x10
	public v3d position; // 0x18
	public bool alongGround; // 0x20
	public List<KeyValuePair<string, float>> scoreValues; // 0x28
	public string rejectReason; // 0x30
	public bool isBestScore; // 0x38
	public float radius; // 0x3C
	public List<cScoreArrayData> scoreArrays; // 0x40
	public cSpaceBallRunOffsetData runOffsetData; // 0x48
	public List<cDistanceCircleData> distanceCircles; // 0x50
	public v3d[] ballPoints; // 0x58
	public int ballPointCount; // 0x60
	public static cPlayerSpecificDecisionData workingCopy; // 0x0

	// Methods

	// RVA: 0x108F620 Offset: 0x108F620 VA: 0x108F620
	public void .ctor(cPlayer player) { }

	// RVA: 0x108F6BC Offset: 0x108F6BC VA: 0x108F6BC
	public static void AddScoreValue(ref float score, string description, float value) { }

	// RVA: 0x108F6CC Offset: 0x108F6CC VA: 0x108F6CC
	public static void AddScoreValue(string description, float value) { }

	// RVA: 0x108F6D0 Offset: 0x108F6D0 VA: 0x108F6D0
	public static void MultiplyScoreValue(ref float score, string description, float value, bool canBeZero = False) { }

	// RVA: 0x108F6F0 Offset: 0x108F6F0 VA: 0x108F6F0
	public static void AddRejectReason(string reason) { }

	// RVA: 0x108F768 Offset: 0x108F768 VA: 0x108F768
	public static void AddScoreArray(string description, float[] scoreArray, float computedValue, bool normalisedX = False) { }

	// RVA: 0x108F76C Offset: 0x108F76C VA: 0x108F76C
	public static void AddDistanceCircle(float radius, v3d pos, string description) { }

	// RVA: 0x108F8C0 Offset: 0x108F8C0 VA: 0x108F8C0
	private static void .cctor() { }
}

// Namespace: 
