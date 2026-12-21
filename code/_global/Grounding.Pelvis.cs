// namespace: (global)
// kind: class
// source: dump.cs lines 426425-426478

public class Grounding.Pelvis // TypeDefIndex: 7937
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE30BE4 Offset: 0xE30BE4 VA: 0xE30BE4
	private Vector3 <IKOffset>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE30BF4 Offset: 0xE30BF4 VA: 0xE30BF4
	private float <heightOffset>k__BackingField; // 0x1C
	private Grounding grounding; // 0x20
	private Vector3 lastRootPosition; // 0x28
	private float damperF; // 0x34
	private bool initiated; // 0x38
	private float lastTime; // 0x3C

	// Properties
	public Vector3 IKOffset { get; set; }
	public float heightOffset { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE37280 Offset: 0xE37280 VA: 0xE37280
	// RVA: 0x2356A38 Offset: 0x2356A38 VA: 0x2356A38
	public Vector3 get_IKOffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37290 Offset: 0xE37290 VA: 0xE37290
	// RVA: 0x2356A44 Offset: 0x2356A44 VA: 0x2356A44
	private void set_IKOffset(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE372A0 Offset: 0xE372A0 VA: 0xE372A0
	// RVA: 0x2356A50 Offset: 0x2356A50 VA: 0x2356A50
	public float get_heightOffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE372B0 Offset: 0xE372B0 VA: 0xE372B0
	// RVA: 0x2356A58 Offset: 0x2356A58 VA: 0x2356A58
	private void set_heightOffset(float value) { }

	// RVA: 0x23548BC Offset: 0x23548BC VA: 0x23548BC
	public void Initiate(Grounding grounding) { }

	// RVA: 0x23553C0 Offset: 0x23553C0 VA: 0x23553C0
	public void Reset() { }

	// RVA: 0x2356A60 Offset: 0x2356A60 VA: 0x2356A60
	public void OnEnable() { }

	// RVA: 0x2355154 Offset: 0x2355154 VA: 0x2355154
	public void Process(float lowestOffset, float highestOffset, bool isGrounded) { }

	// RVA: 0x23547D0 Offset: 0x23547D0 VA: 0x23547D0
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B258 Offset: 0xE2B258 VA: 0xE2B258
[AddComponentMenu] // RVA: 0xE2B258 Offset: 0xE2B258 VA: 0xE2B258
