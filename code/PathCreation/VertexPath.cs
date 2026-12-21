// namespace: PathCreation
// kind: class
// source: dump.cs lines 341348-341434

public class VertexPath // TypeDefIndex: 5732
{
	// Fields
	public readonly PathSpace space; // 0x10
	public readonly bool isClosedLoop; // 0x14
	public readonly Vector3[] localPoints; // 0x18
	public readonly Vector3[] localTangents; // 0x20
	public readonly Vector3[] localNormals; // 0x28
	public readonly float[] times; // 0x30
	public readonly float length; // 0x38
	public readonly float[] cumulativeLengthAtEachVertex; // 0x40
	public readonly Bounds bounds; // 0x48
	public readonly Vector3 up; // 0x60
	private const int accuracy = 10;
	private const float minVertexSpacing = 0.01;
	private Transform transform; // 0x70

	// Properties
	public int NumPoints { get; }

	// Methods

	// RVA: 0x2B556E0 Offset: 0x2B556E0 VA: 0x2B556E0
	public void .ctor(BezierPath bezierPath, Transform transform, float maxAngleError = 0.3, float minVertexDst = 0) { }

	// RVA: 0x2B58DC4 Offset: 0x2B58DC4 VA: 0x2B58DC4
	public void .ctor(BezierPath bezierPath, Transform transform, float vertexSpacing) { }

	// RVA: 0x2B58080 Offset: 0x2B58080 VA: 0x2B58080
	private void .ctor(BezierPath bezierPath, VertexPathUtility.PathSplitData pathSplitData, Transform transform) { }

	// RVA: 0x2B58E70 Offset: 0x2B58E70 VA: 0x2B58E70
	public void UpdateTransform(Transform transform) { }

	// RVA: 0x2B58E78 Offset: 0x2B58E78 VA: 0x2B58E78
	public int get_NumPoints() { }

	// RVA: 0x2B58E94 Offset: 0x2B58E94 VA: 0x2B58E94
	public Vector3 GetTangent(int index) { }

	// RVA: 0x2B58EEC Offset: 0x2B58EEC VA: 0x2B58EEC
	public Vector3 GetNormal(int index) { }

	// RVA: 0x2B58F44 Offset: 0x2B58F44 VA: 0x2B58F44
	public Vector3 GetPoint(int index) { }

	// RVA: 0x2B58F9C Offset: 0x2B58F9C VA: 0x2B58F9C
	public Vector3 GetPointAtDistance(float dst, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B590A8 Offset: 0x2B590A8 VA: 0x2B590A8
	public Vector3 GetDirectionAtDistance(float dst, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B591DC Offset: 0x2B591DC VA: 0x2B591DC
	public Vector3 GetNormalAtDistance(float dst, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B59310 Offset: 0x2B59310 VA: 0x2B59310
	public Quaternion GetRotationAtDistance(float dst, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B58FA8 Offset: 0x2B58FA8 VA: 0x2B58FA8
	public Vector3 GetPointAtTime(float t, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B590B4 Offset: 0x2B590B4 VA: 0x2B590B4
	public Vector3 GetDirection(float t, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B591E8 Offset: 0x2B591E8 VA: 0x2B591E8
	public Vector3 GetNormal(float t, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B5931C Offset: 0x2B5931C VA: 0x2B5931C
	public Quaternion GetRotation(float t, EndOfPathInstruction endOfPathInstruction = 0) { }

	// RVA: 0x2B59740 Offset: 0x2B59740 VA: 0x2B59740
	public Vector3 GetClosestPointOnPath(Vector3 worldPoint) { }

	// RVA: 0x2B59AEC Offset: 0x2B59AEC VA: 0x2B59AEC
	public float GetClosestTimeOnPath(Vector3 worldPoint) { }

	// RVA: 0x2B59BDC Offset: 0x2B59BDC VA: 0x2B59BDC
	public float GetClosestDistanceAlongPath(Vector3 worldPoint) { }

	// RVA: 0x2B5952C Offset: 0x2B5952C VA: 0x2B5952C
	private VertexPath.TimeOnPathData CalculatePercentOnPathData(float t, EndOfPathInstruction endOfPathInstruction) { }

	// RVA: 0x2B59848 Offset: 0x2B59848 VA: 0x2B59848
	private VertexPath.TimeOnPathData CalculateClosestPointOnPathData(Vector3 worldPoint) { }
}

// Namespace: 
