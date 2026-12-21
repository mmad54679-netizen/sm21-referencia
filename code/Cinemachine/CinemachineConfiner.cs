// namespace: Cinemachine
// kind: class
// source: dump.cs lines 355878-355928

public class CinemachineConfiner : CinemachineExtension // TypeDefIndex: 6149
{
	// Fields
	[TooltipAttribute] // RVA: 0xE073D4 Offset: 0xE073D4 VA: 0xE073D4
	public CinemachineConfiner.Mode m_ConfineMode; // 0x28
	[TooltipAttribute] // RVA: 0xE0740C Offset: 0xE0740C VA: 0xE0740C
	public Collider m_BoundingVolume; // 0x30
	[TooltipAttribute] // RVA: 0xE07444 Offset: 0xE07444 VA: 0xE07444
	public Collider2D m_BoundingShape2D; // 0x38
	[TooltipAttribute] // RVA: 0xE0747C Offset: 0xE0747C VA: 0xE0747C
	public bool m_ConfineScreenEdges; // 0x40
	[TooltipAttribute] // RVA: 0xE074B4 Offset: 0xE074B4 VA: 0xE074B4
	[RangeAttribute] // RVA: 0xE074B4 Offset: 0xE074B4 VA: 0xE074B4
	public float m_Damping; // 0x44
	private List<List<Vector2>> m_pathCache; // 0x48
	private int m_pathTotalPointCount; // 0x50

	// Properties
	public bool IsValid { get; }

	// Methods

	// RVA: 0x228F58C Offset: 0x228F58C VA: 0x228F58C
	public bool CameraWasDisplaced(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x228F604 Offset: 0x228F604 VA: 0x228F604
	private void OnValidate() { }

	// RVA: 0x228F684 Offset: 0x228F684 VA: 0x228F684
	public bool get_IsValid() { }

	// RVA: 0x228F758 Offset: 0x228F758 VA: 0x228F758 Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x229023C Offset: 0x229023C VA: 0x229023C
	public void InvalidatePathCache() { }

	// RVA: 0x2290244 Offset: 0x2290244 VA: 0x2290244
	private bool ValidatePathCache() { }

	// RVA: 0x228FDA8 Offset: 0x228FDA8 VA: 0x228FDA8
	private Vector3 ConfinePoint(Vector3 camPos) { }

	// RVA: 0x228F998 Offset: 0x228F998 VA: 0x228F998
	private Vector3 ConfineScreenEdges(CinemachineVirtualCameraBase vcam, ref CameraState state) { }

	// RVA: 0x22906C8 Offset: 0x22906C8 VA: 0x22906C8
	public void .ctor() { }
}

// Namespace: 
