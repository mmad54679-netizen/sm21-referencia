// namespace: (global)
// kind: class
// source: dump.cs lines 426281-426424

public class Grounding.Leg // TypeDefIndex: 7936
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE30B74 Offset: 0xE30B74 VA: 0xE30B74
	private bool <isGrounded>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE30B84 Offset: 0xE30B84 VA: 0xE30B84
	private Vector3 <IKPosition>k__BackingField; // 0x14
	public Quaternion rotationOffset; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE30B94 Offset: 0xE30B94 VA: 0xE30B94
	private bool <initiated>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE30BA4 Offset: 0xE30BA4 VA: 0xE30BA4
	private float <heightFromGround>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE30BB4 Offset: 0xE30BB4 VA: 0xE30BB4
	private Vector3 <velocity>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE30BC4 Offset: 0xE30BC4 VA: 0xE30BC4
	private Transform <transform>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE30BD4 Offset: 0xE30BD4 VA: 0xE30BD4
	private float <IKOffset>k__BackingField; // 0x50
	public bool invertFootCenter; // 0x54
	private Grounding grounding; // 0x58
	private float lastTime; // 0x60
	private float deltaTime; // 0x64
	private Vector3 lastPosition; // 0x68
	private Quaternion toHitNormal; // 0x74
	private Quaternion r; // 0x84
	private RaycastHit heelHit; // 0x94
	private Vector3 up; // 0xC0

	// Properties
	public bool isGrounded { get; set; }
	public Vector3 IKPosition { get; set; }
	public bool initiated { get; set; }
	public float heightFromGround { get; set; }
	public Vector3 velocity { get; set; }
	public Transform transform { get; set; }
	public float IKOffset { get; set; }
	public float stepHeightFromGround { get; }
	private float rootYOffset { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE371A0 Offset: 0xE371A0 VA: 0xE371A0
	// RVA: 0x2355950 Offset: 0x2355950 VA: 0x2355950
	public bool get_isGrounded() { }

	[CompilerGeneratedAttribute] // RVA: 0xE371B0 Offset: 0xE371B0 VA: 0xE371B0
	// RVA: 0x2355958 Offset: 0x2355958 VA: 0x2355958
	private void set_isGrounded(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE371C0 Offset: 0xE371C0 VA: 0xE371C0
	// RVA: 0x2355964 Offset: 0x2355964 VA: 0x2355964
	public Vector3 get_IKPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE371D0 Offset: 0xE371D0 VA: 0xE371D0
	// RVA: 0x2355970 Offset: 0x2355970 VA: 0x2355970
	private void set_IKPosition(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE371E0 Offset: 0xE371E0 VA: 0xE371E0
	// RVA: 0x235597C Offset: 0x235597C VA: 0x235597C
	public bool get_initiated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE371F0 Offset: 0xE371F0 VA: 0xE371F0
	// RVA: 0x2355984 Offset: 0x2355984 VA: 0x2355984
	private void set_initiated(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37200 Offset: 0xE37200 VA: 0xE37200
	// RVA: 0x2355990 Offset: 0x2355990 VA: 0x2355990
	public float get_heightFromGround() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37210 Offset: 0xE37210 VA: 0xE37210
	// RVA: 0x2355998 Offset: 0x2355998 VA: 0x2355998
	private void set_heightFromGround(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37220 Offset: 0xE37220 VA: 0xE37220
	// RVA: 0x23559A0 Offset: 0x23559A0 VA: 0x23559A0
	public Vector3 get_velocity() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37230 Offset: 0xE37230 VA: 0xE37230
	// RVA: 0x23559AC Offset: 0x23559AC VA: 0x23559AC
	private void set_velocity(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37240 Offset: 0xE37240 VA: 0xE37240
	// RVA: 0x23559B8 Offset: 0x23559B8 VA: 0x23559B8
	public Transform get_transform() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37250 Offset: 0xE37250 VA: 0xE37250
	// RVA: 0x23559C0 Offset: 0x23559C0 VA: 0x23559C0
	private void set_transform(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37260 Offset: 0xE37260 VA: 0xE37260
	// RVA: 0x23559C8 Offset: 0x23559C8 VA: 0x23559C8
	public float get_IKOffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37270 Offset: 0xE37270 VA: 0xE37270
	// RVA: 0x23559D0 Offset: 0x23559D0 VA: 0x23559D0
	private void set_IKOffset(float value) { }

	// RVA: 0x23547D8 Offset: 0x23547D8 VA: 0x23547D8
	public void Initiate(Grounding grounding, Transform transform) { }

	// RVA: 0x23559D8 Offset: 0x23559D8 VA: 0x23559D8
	public void OnEnable() { }

	// RVA: 0x2355470 Offset: 0x2355470 VA: 0x2355470
	public void Reset() { }

	// RVA: 0x23548E4 Offset: 0x23548E4 VA: 0x23548E4
	public void Process() { }

	// RVA: 0x2356520 Offset: 0x2356520 VA: 0x2356520
	public float get_stepHeightFromGround() { }

	// RVA: 0x23560B8 Offset: 0x23560B8 VA: 0x23560B8
	private RaycastHit GetCapsuleHit(Vector3 offsetFromHeel) { }

	// RVA: 0x2355A24 Offset: 0x2355A24 VA: 0x2355A24
	private RaycastHit GetRaycastHit(Vector3 offsetFromHeel) { }

	// RVA: 0x23566A0 Offset: 0x23566A0 VA: 0x23566A0
	private Vector3 RotateNormal(Vector3 normal) { }

	// RVA: 0x2355D48 Offset: 0x2355D48 VA: 0x2355D48
	private void SetFootToPoint(Vector3 normal, Vector3 point) { }

	// RVA: 0x2355E50 Offset: 0x2355E50 VA: 0x2355E50
	private void SetFootToPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 heelHitPoint) { }

	// RVA: 0x235679C Offset: 0x235679C VA: 0x235679C
	private float GetHeightFromGround(Vector3 hitPoint) { }

	// RVA: 0x23565AC Offset: 0x23565AC VA: 0x23565AC
	private void RotateFoot() { }

	// RVA: 0x2356948 Offset: 0x2356948 VA: 0x2356948
	private Quaternion GetRotationOffsetTarget() { }

	// RVA: 0x2356814 Offset: 0x2356814 VA: 0x2356814
	private float get_rootYOffset() { }

	// RVA: 0x2354728 Offset: 0x2354728 VA: 0x2354728
	public void .ctor() { }
}

// Namespace: 
