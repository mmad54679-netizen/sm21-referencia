// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359503-359599

public abstract class CinemachinePathBase : MonoBehaviour // TypeDefIndex: 6233
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0ACDC Offset: 0xE0ACDC VA: 0xE0ACDC
	[RangeAttribute] // RVA: 0xE0ACDC Offset: 0xE0ACDC VA: 0xE0ACDC
	public int m_Resolution; // 0x18
	[TooltipAttribute] // RVA: 0xE0AD34 Offset: 0xE0AD34 VA: 0xE0AD34
	public CinemachinePathBase.Appearance m_Appearance; // 0x20
	private float[] m_DistanceToPos; // 0x28
	private float[] m_PosToDistance; // 0x30
	private int m_CachedSampleSteps; // 0x38
	private float m_PathLength; // 0x3C
	private float m_cachedPosStepSize; // 0x40
	private float m_cachedDistanceStepSize; // 0x44

	// Properties
	public abstract float MinPos { get; }
	public abstract float MaxPos { get; }
	public abstract bool Looped { get; }
	public abstract int DistanceCacheSampleStepsPerSegment { get; }
	public float PathLength { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract float get_MinPos();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract float get_MaxPos();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract bool get_Looped();

	// RVA: 0x1E982B4 Offset: 0x1E982B4 VA: 0x1E982B4 Slot: 7
	public virtual float StandardizePos(float pos) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract Vector3 EvaluatePosition(float pos);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract Vector3 EvaluateTangent(float pos);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract Quaternion EvaluateOrientation(float pos);

	// RVA: 0x1E983E0 Offset: 0x1E983E0 VA: 0x1E983E0 Slot: 11
	public virtual float FindClosestPoint(Vector3 p, int startSegment, int searchRadius, int stepsPerSegment) { }

	// RVA: 0x1E98724 Offset: 0x1E98724 VA: 0x1E98724
	public float MinUnit(CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98744 Offset: 0x1E98744 VA: 0x1E98744
	public float MaxUnit(CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E987D8 Offset: 0x1E987D8 VA: 0x1E987D8 Slot: 12
	public virtual float StandardizeUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98950 Offset: 0x1E98950 VA: 0x1E98950
	public Vector3 EvaluatePositionAtUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98B44 Offset: 0x1E98B44 VA: 0x1E98B44
	public Vector3 EvaluateTangentAtUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98B70 Offset: 0x1E98B70 VA: 0x1E98B70
	public Quaternion EvaluateOrientationAtUnit(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: -1 Offset: -1 Slot: 13
	public abstract int get_DistanceCacheSampleStepsPerSegment();

	// RVA: 0x1E98B9C Offset: 0x1E98B9C VA: 0x1E98B9C Slot: 14
	public virtual void InvalidateDistanceCache() { }

	// RVA: 0x1E98BA8 Offset: 0x1E98BA8 VA: 0x1E98BA8
	public bool DistanceCacheIsValid() { }

	// RVA: 0x1E9876C Offset: 0x1E9876C VA: 0x1E9876C
	public float get_PathLength() { }

	// RVA: 0x1E98874 Offset: 0x1E98874 VA: 0x1E98874
	public float StandardizePathDistance(float distance) { }

	// RVA: 0x1E9897C Offset: 0x1E9897C VA: 0x1E9897C
	public float ToNativePathUnits(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98F60 Offset: 0x1E98F60 VA: 0x1E98F60
	public float FromPathNativeUnits(float pos, CinemachinePathBase.PositionUnits units) { }

	// RVA: 0x1E98C40 Offset: 0x1E98C40 VA: 0x1E98C40
	private void ResamplePath(int stepsPerSegment) { }

	// RVA: 0x1E98248 Offset: 0x1E98248 VA: 0x1E98248
	protected void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06828 Offset: 0xE06828 VA: 0xE06828
[Serializable]
