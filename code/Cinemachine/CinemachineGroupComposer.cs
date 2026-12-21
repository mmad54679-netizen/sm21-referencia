// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357712-357789

public class CinemachineGroupComposer : CinemachineComposer // TypeDefIndex: 6191
{
	// Fields
	[SpaceAttribute] // RVA: 0xE097B4 Offset: 0xE097B4 VA: 0xE097B4
	[TooltipAttribute] // RVA: 0xE097B4 Offset: 0xE097B4 VA: 0xE097B4
	public float m_GroupFramingSize; // 0x128
	[TooltipAttribute] // RVA: 0xE09800 Offset: 0xE09800 VA: 0xE09800
	public CinemachineGroupComposer.FramingMode m_FramingMode; // 0x12C
	[RangeAttribute] // RVA: 0xE09838 Offset: 0xE09838 VA: 0xE09838
	[TooltipAttribute] // RVA: 0xE09838 Offset: 0xE09838 VA: 0xE09838
	public float m_FrameDamping; // 0x130
	[TooltipAttribute] // RVA: 0xE0988C Offset: 0xE0988C VA: 0xE0988C
	public CinemachineGroupComposer.AdjustmentMode m_AdjustmentMode; // 0x134
	[TooltipAttribute] // RVA: 0xE098C4 Offset: 0xE098C4 VA: 0xE098C4
	public float m_MaxDollyIn; // 0x138
	[TooltipAttribute] // RVA: 0xE098FC Offset: 0xE098FC VA: 0xE098FC
	public float m_MaxDollyOut; // 0x13C
	[TooltipAttribute] // RVA: 0xE09934 Offset: 0xE09934 VA: 0xE09934
	public float m_MinimumDistance; // 0x140
	[TooltipAttribute] // RVA: 0xE0996C Offset: 0xE0996C VA: 0xE0996C
	public float m_MaximumDistance; // 0x144
	[RangeAttribute] // RVA: 0xE099A4 Offset: 0xE099A4 VA: 0xE099A4
	[TooltipAttribute] // RVA: 0xE099A4 Offset: 0xE099A4 VA: 0xE099A4
	public float m_MinimumFOV; // 0x148
	[RangeAttribute] // RVA: 0xE099FC Offset: 0xE099FC VA: 0xE099FC
	[TooltipAttribute] // RVA: 0xE099FC Offset: 0xE099FC VA: 0xE099FC
	public float m_MaximumFOV; // 0x14C
	[TooltipAttribute] // RVA: 0xE09A54 Offset: 0xE09A54 VA: 0xE09A54
	public float m_MinimumOrthoSize; // 0x150
	[TooltipAttribute] // RVA: 0xE09A8C Offset: 0xE09A8C VA: 0xE09A8C
	public float m_MaximumOrthoSize; // 0x154
	private float m_prevFramingDistance; // 0x158
	private float m_prevFOV; // 0x15C
	[CompilerGeneratedAttribute] // RVA: 0xE09AC4 Offset: 0xE09AC4 VA: 0xE09AC4
	private Bounds <LastBounds>k__BackingField; // 0x160
	[CompilerGeneratedAttribute] // RVA: 0xE09AD4 Offset: 0xE09AD4 VA: 0xE09AD4
	private Matrix4x4 <LastBoundsMatrix>k__BackingField; // 0x178

	// Properties
	public Bounds LastBounds { get; set; }
	public Matrix4x4 LastBoundsMatrix { get; set; }

	// Methods

	// RVA: 0x1E9080C Offset: 0x1E9080C VA: 0x1E9080C
	private void OnValidate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBA8 Offset: 0xE0CBA8 VA: 0xE0CBA8
	// RVA: 0x1E9093C Offset: 0x1E9093C VA: 0x1E9093C
	public Bounds get_LastBounds() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBB8 Offset: 0xE0CBB8 VA: 0xE0CBB8
	// RVA: 0x1E90950 Offset: 0x1E90950 VA: 0x1E90950
	private void set_LastBounds(Bounds value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBC8 Offset: 0xE0CBC8 VA: 0xE0CBC8
	// RVA: 0x1E90964 Offset: 0x1E90964 VA: 0x1E90964
	public Matrix4x4 get_LastBoundsMatrix() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBD8 Offset: 0xE0CBD8 VA: 0xE0CBD8
	// RVA: 0x1E90990 Offset: 0x1E90990 VA: 0x1E90990
	private void set_LastBoundsMatrix(Matrix4x4 value) { }

	// RVA: 0x1E909BC Offset: 0x1E909BC VA: 0x1E909BC Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E91A4C Offset: 0x1E91A4C VA: 0x1E91A4C
	private float GetTargetHeight(Vector2 boundsSize) { }

	// RVA: 0x1E916B8 Offset: 0x1E916B8 VA: 0x1E916B8
	private static Bounds GetScreenSpaceGroupBoundingBox(ICinemachineTargetGroup group, Matrix4x4 observer, out Vector3 newFwd) { }

	// RVA: 0x1E91C00 Offset: 0x1E91C00 VA: 0x1E91C00
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06778 Offset: 0xE06778 VA: 0xE06778
