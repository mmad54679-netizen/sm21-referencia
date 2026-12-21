// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425504-425581

public class Finger // TypeDefIndex: 7922
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D4B8 Offset: 0xE2D4B8 VA: 0xE2D4B8
	[RangeAttribute] // RVA: 0xE2D4B8 Offset: 0xE2D4B8 VA: 0xE2D4B8
	public float weight; // 0x10
	[TooltipAttribute] // RVA: 0xE2D50C Offset: 0xE2D50C VA: 0xE2D50C
	[RangeAttribute] // RVA: 0xE2D50C Offset: 0xE2D50C VA: 0xE2D50C
	public float rotationWeight; // 0x14
	[TooltipAttribute] // RVA: 0xE2D560 Offset: 0xE2D560 VA: 0xE2D560
	public Finger.DOF rotationDOF; // 0x18
	[TooltipAttribute] // RVA: 0xE2D598 Offset: 0xE2D598 VA: 0xE2D598
	public Transform bone1; // 0x20
	[TooltipAttribute] // RVA: 0xE2D5D0 Offset: 0xE2D5D0 VA: 0xE2D5D0
	public Transform bone2; // 0x28
	[TooltipAttribute] // RVA: 0xE2D608 Offset: 0xE2D608 VA: 0xE2D608
	public Transform bone3; // 0x30
	[TooltipAttribute] // RVA: 0xE2D640 Offset: 0xE2D640 VA: 0xE2D640
	public Transform tip; // 0x38
	[TooltipAttribute] // RVA: 0xE2D678 Offset: 0xE2D678 VA: 0xE2D678
	public Transform target; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE2D6B0 Offset: 0xE2D6B0 VA: 0xE2D6B0
	private bool <initiated>k__BackingField; // 0x48
	private IKSolverLimb solver; // 0x50
	private Quaternion bone3RelativeToTarget; // 0x58
	private Vector3 bone3DefaultLocalPosition; // 0x68
	private Quaternion bone3DefaultLocalRotation; // 0x74
	private Vector3 bone1Axis; // 0x84
	private Vector3 tipAxis; // 0x90

	// Properties
	public bool initiated { get; set; }
	public Vector3 IKPosition { get; set; }
	public Quaternion IKRotation { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34F28 Offset: 0xE34F28 VA: 0xE34F28
	// RVA: 0x234AA74 Offset: 0x234AA74 VA: 0x234AA74
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34F38 Offset: 0xE34F38 VA: 0xE34F38
	// RVA: 0x234AA7C Offset: 0x234AA7C VA: 0x234AA7C
	private void set_initiated(bool value) { }

	// RVA: 0x234AA88 Offset: 0x234AA88 VA: 0x234AA88
	public Vector3 get_IKPosition() { }

	// RVA: 0x234AAA8 Offset: 0x234AAA8 VA: 0x234AAA8
	public void set_IKPosition(Vector3 value) { }

	// RVA: 0x234AAC8 Offset: 0x234AAC8 VA: 0x234AAC8
	public Quaternion get_IKRotation() { }

	// RVA: 0x234AAE8 Offset: 0x234AAE8 VA: 0x234AAE8
	public void set_IKRotation(Quaternion value) { }

	// RVA: 0x234AB08 Offset: 0x234AB08 VA: 0x234AB08
	public bool IsValid(ref string errorMessage) { }

	// RVA: 0x234AC08 Offset: 0x234AC08 VA: 0x234AC08
	public void Initiate(Transform hand, int index) { }

	// RVA: 0x234B01C Offset: 0x234B01C VA: 0x234B01C
	public void FixTransforms() { }

	// RVA: 0x234B0F8 Offset: 0x234B0F8 VA: 0x234B0F8
	public void StoreDefaultLocalState() { }

	// RVA: 0x234B1C0 Offset: 0x234B1C0 VA: 0x234B1C0
	public void Update(float masterWeight) { }

	// RVA: 0x234B574 Offset: 0x234B574 VA: 0x234B574
	public void .ctor() { }
}

// Namespace: 
[Serializable]
