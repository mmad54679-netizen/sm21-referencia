// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356451-356503

public class CinemachinePath : CinemachinePathBase // TypeDefIndex: 6162
{
	// Fields
	[TooltipAttribute] // RVA: 0xE07F7C Offset: 0xE07F7C VA: 0xE07F7C
	public bool m_Looped; // 0x48
	[TooltipAttribute] // RVA: 0xE07FB4 Offset: 0xE07FB4 VA: 0xE07FB4
	public CinemachinePath.Waypoint[] m_Waypoints; // 0x50

	// Properties
	public override float MinPos { get; }
	public override float MaxPos { get; }
	public override bool Looped { get; }
	public override int DistanceCacheSampleStepsPerSegment { get; }

	// Methods

	// RVA: 0x1E97688 Offset: 0x1E97688 VA: 0x1E97688 Slot: 4
	public override float get_MinPos() { }

	// RVA: 0x1E97690 Offset: 0x1E97690 VA: 0x1E97690 Slot: 5
	public override float get_MaxPos() { }

	// RVA: 0x1E976D0 Offset: 0x1E976D0 VA: 0x1E976D0 Slot: 6
	public override bool get_Looped() { }

	// RVA: 0x1E976D8 Offset: 0x1E976D8 VA: 0x1E976D8
	private void Reset() { }

	// RVA: 0x1E978B0 Offset: 0x1E978B0 VA: 0x1E978B0 Slot: 13
	public override int get_DistanceCacheSampleStepsPerSegment() { }

	// RVA: 0x1E978B8 Offset: 0x1E978B8 VA: 0x1E978B8
	private float GetBoundingIndices(float pos, out int indexA, out int indexB) { }

	// RVA: 0x1E97A2C Offset: 0x1E97A2C VA: 0x1E97A2C Slot: 8
	public override Vector3 EvaluatePosition(float pos) { }

	// RVA: 0x1E97C4C Offset: 0x1E97C4C VA: 0x1E97C4C Slot: 9
	public override Vector3 EvaluateTangent(float pos) { }

	// RVA: 0x1E97EF4 Offset: 0x1E97EF4 VA: 0x1E97EF4 Slot: 10
	public override Quaternion EvaluateOrientation(float pos) { }

	// RVA: 0x1E981DC Offset: 0x1E981DC VA: 0x1E981DC
	private void OnValidate() { }

	// RVA: 0x1E981EC Offset: 0x1E981EC VA: 0x1E981EC
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE066DC Offset: 0xE066DC VA: 0xE066DC
[Serializable]
