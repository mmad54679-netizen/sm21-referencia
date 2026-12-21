// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356543-356604

public class CinemachineSmoothPath : CinemachinePathBase // TypeDefIndex: 6166
{
	// Fields
	[TooltipAttribute] // RVA: 0xE07FEC Offset: 0xE07FEC VA: 0xE07FEC
	public bool m_Looped; // 0x48
	[TooltipAttribute] // RVA: 0xE08024 Offset: 0xE08024 VA: 0xE08024
	public CinemachineSmoothPath.Waypoint[] m_Waypoints; // 0x50
	private CinemachineSmoothPath.Waypoint[] m_ControlPoints1; // 0x58
	private CinemachineSmoothPath.Waypoint[] m_ControlPoints2; // 0x60
	private bool m_IsLoopedCache; // 0x68

	// Properties
	public override float MinPos { get; }
	public override float MaxPos { get; }
	public override bool Looped { get; }
	public override int DistanceCacheSampleStepsPerSegment { get; }

	// Methods

	// RVA: 0x1E99534 Offset: 0x1E99534 VA: 0x1E99534 Slot: 4
	public override float get_MinPos() { }

	// RVA: 0x1E9953C Offset: 0x1E9953C VA: 0x1E9953C Slot: 5
	public override float get_MaxPos() { }

	// RVA: 0x1E9957C Offset: 0x1E9957C VA: 0x1E9957C Slot: 6
	public override bool get_Looped() { }

	// RVA: 0x1E99584 Offset: 0x1E99584 VA: 0x1E99584 Slot: 13
	public override int get_DistanceCacheSampleStepsPerSegment() { }

	// RVA: 0x1E9958C Offset: 0x1E9958C VA: 0x1E9958C
	private void OnValidate() { }

	// RVA: 0x1E9959C Offset: 0x1E9959C VA: 0x1E9959C
	private void Reset() { }

	// RVA: 0x1E996BC Offset: 0x1E996BC VA: 0x1E996BC Slot: 14
	public override void InvalidateDistanceCache() { }

	// RVA: 0x1E996CC Offset: 0x1E996CC VA: 0x1E996CC
	private void UpdateControlPoints() { }

	// RVA: 0x1E99A50 Offset: 0x1E99A50 VA: 0x1E99A50
	private float GetBoundingIndices(float pos, out int indexA, out int indexB) { }

	// RVA: 0x1E99B84 Offset: 0x1E99B84 VA: 0x1E99B84 Slot: 8
	public override Vector3 EvaluatePosition(float pos) { }

	// RVA: 0x1E99D38 Offset: 0x1E99D38 VA: 0x1E99D38 Slot: 9
	public override Vector3 EvaluateTangent(float pos) { }

	// RVA: 0x1E99F90 Offset: 0x1E99F90 VA: 0x1E99F90 Slot: 10
	public override Quaternion EvaluateOrientation(float pos) { }

	// RVA: 0x1E9A280 Offset: 0x1E9A280 VA: 0x1E9A280
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE066F0 Offset: 0xE066F0 VA: 0xE066F0
[Serializable]
