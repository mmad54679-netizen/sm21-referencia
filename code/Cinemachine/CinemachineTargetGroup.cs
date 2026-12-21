// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356954-357047

public class CinemachineTargetGroup : MonoBehaviour, ICinemachineTargetGroup // TypeDefIndex: 6176
{
	// Fields
	[TooltipAttribute] // RVA: 0xE085D0 Offset: 0xE085D0 VA: 0xE085D0
	public CinemachineTargetGroup.PositionMode m_PositionMode; // 0x18
	[TooltipAttribute] // RVA: 0xE08608 Offset: 0xE08608 VA: 0xE08608
	public CinemachineTargetGroup.RotationMode m_RotationMode; // 0x1C
	[TooltipAttribute] // RVA: 0xE08640 Offset: 0xE08640 VA: 0xE08640
	public CinemachineTargetGroup.UpdateMethod m_UpdateMethod; // 0x20
	[NoSaveDuringPlayAttribute] // RVA: 0xE08678 Offset: 0xE08678 VA: 0xE08678
	[TooltipAttribute] // RVA: 0xE08678 Offset: 0xE08678 VA: 0xE08678
	public CinemachineTargetGroup.Target[] m_Targets; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE086C4 Offset: 0xE086C4 VA: 0xE086C4
	private Bounds <BoundingBox>k__BackingField; // 0x30
	private float mMaxWeight; // 0x48
	private Vector3 mAveragePos; // 0x4C

	// Properties
	public Transform Transform { get; }
	public Bounds BoundingBox { get; set; }
	public BoundingSphere Sphere { get; }
	public bool IsEmpty { get; }

	// Methods

	// RVA: 0x1E9D66C Offset: 0x1E9D66C VA: 0x1E9D66C Slot: 4
	public Transform get_Transform() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CAC8 Offset: 0xE0CAC8 VA: 0xE0CAC8
	// RVA: 0x1E9D674 Offset: 0x1E9D674 VA: 0x1E9D674 Slot: 5
	public Bounds get_BoundingBox() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CAD8 Offset: 0xE0CAD8 VA: 0xE0CAD8
	// RVA: 0x1E9D688 Offset: 0x1E9D688 VA: 0x1E9D688
	private void set_BoundingBox(Bounds value) { }

	// RVA: 0x1E9D69C Offset: 0x1E9D69C VA: 0x1E9D69C Slot: 6
	public BoundingSphere get_Sphere() { }

	// RVA: 0x1E9D7EC Offset: 0x1E9D7EC VA: 0x1E9D7EC Slot: 7
	public bool get_IsEmpty() { }

	// RVA: 0x1E9D8F8 Offset: 0x1E9D8F8 VA: 0x1E9D8F8
	public void AddMember(Transform t, float weight, float radius) { }

	// RVA: 0x1E9DA18 Offset: 0x1E9DA18 VA: 0x1E9DA18
	public void RemoveMember(Transform t) { }

	// RVA: 0x1E9DAF8 Offset: 0x1E9DAF8 VA: 0x1E9DAF8
	public int FindMember(Transform t) { }

	// RVA: 0x1E9DBD8 Offset: 0x1E9DBD8 VA: 0x1E9DBD8
	public BoundingSphere GetWeightedBoundsForMember(int index) { }

	// RVA: 0x1E9DDE4 Offset: 0x1E9DDE4 VA: 0x1E9DDE4 Slot: 8
	public Bounds GetViewSpaceBoundingBox(Matrix4x4 observer) { }

	// RVA: 0x1E9DC3C Offset: 0x1E9DC3C VA: 0x1E9DC3C
	private static BoundingSphere WeightedMemberBounds(CinemachineTargetGroup.Target t, Vector3 avgPos, float maxWeight) { }

	// RVA: 0x1E9DFEC Offset: 0x1E9DFEC VA: 0x1E9DFEC
	public void DoUpdate() { }

	// RVA: 0x1E9E100 Offset: 0x1E9E100 VA: 0x1E9E100
	private Vector3 CalculateAveragePosition(out float maxWeight) { }

	// RVA: 0x1E9E61C Offset: 0x1E9E61C VA: 0x1E9E61C
	private Quaternion CalculateAverageOrientation() { }

	// RVA: 0x1E9E3D0 Offset: 0x1E9E3D0 VA: 0x1E9E3D0
	private Bounds CalculateBoundingBox(Vector3 avgPos, float maxWeight) { }

	// RVA: 0x1E9E7A0 Offset: 0x1E9E7A0 VA: 0x1E9E7A0
	private void OnValidate() { }

	// RVA: 0x1E9E8BC Offset: 0x1E9E8BC VA: 0x1E9E8BC
	private void FixedUpdate() { }

	// RVA: 0x1E9E8D0 Offset: 0x1E9E8D0 VA: 0x1E9E8D0
	private void Update() { }

	// RVA: 0x1E9E910 Offset: 0x1E9E910 VA: 0x1E9E910
	private void LateUpdate() { }

	// RVA: 0x1E9E924 Offset: 0x1E9E924 VA: 0x1E9E924 Slot: 9
	public void GetViewSpaceAngularBounds(Matrix4x4 observer, out Vector2 minAngles, out Vector2 maxAngles, out Vector2 zRange) { }

	// RVA: 0x1E9EDEC Offset: 0x1E9EDEC VA: 0x1E9EDEC
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06718 Offset: 0xE06718 VA: 0xE06718
[Serializable]
