// namespace: (global)
// kind: class
// source: dump.cs lines 431985-432071

public abstract class HitReaction.HitPoint // TypeDefIndex: 8046
{
	// Fields
	[TooltipAttribute] // RVA: 0xE32C30 Offset: 0xE32C30 VA: 0xE32C30
	public string name; // 0x10
	[TooltipAttribute] // RVA: 0xE32C68 Offset: 0xE32C68 VA: 0xE32C68
	public Collider collider; // 0x18
	[TooltipAttribute] // RVA: 0xE32CA0 Offset: 0xE32CA0 VA: 0xE32CA0
	[SerializeField] // RVA: 0xE32CA0 Offset: 0xE32CA0 VA: 0xE32CA0
	private float crossFadeTime; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE32CEC Offset: 0xE32CEC VA: 0xE32CEC
	private float <crossFader>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE32CFC Offset: 0xE32CFC VA: 0xE32CFC
	private float <timer>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE32D0C Offset: 0xE32D0C VA: 0xE32D0C
	private Vector3 <force>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE32D1C Offset: 0xE32D1C VA: 0xE32D1C
	private Vector3 <point>k__BackingField; // 0x38
	private float length; // 0x44
	private float crossFadeSpeed; // 0x48
	private float lastTime; // 0x4C

	// Properties
	public bool inProgress { get; }
	protected float crossFader { get; set; }
	protected float timer { get; set; }
	protected Vector3 force { get; set; }
	protected Vector3 point { get; set; }

	// Methods

	// RVA: 0x235729C Offset: 0x235729C VA: 0x235729C
	public bool get_inProgress() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37500 Offset: 0xE37500 VA: 0xE37500
	// RVA: 0x2357844 Offset: 0x2357844 VA: 0x2357844
	protected float get_crossFader() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37510 Offset: 0xE37510 VA: 0xE37510
	// RVA: 0x235784C Offset: 0x235784C VA: 0x235784C
	private void set_crossFader(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37520 Offset: 0xE37520 VA: 0xE37520
	// RVA: 0x2357854 Offset: 0x2357854 VA: 0x2357854
	protected float get_timer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37530 Offset: 0xE37530 VA: 0xE37530
	// RVA: 0x235785C Offset: 0x235785C VA: 0x235785C
	private void set_timer(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37540 Offset: 0xE37540 VA: 0xE37540
	// RVA: 0x2357864 Offset: 0x2357864 VA: 0x2357864
	protected Vector3 get_force() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37550 Offset: 0xE37550 VA: 0xE37550
	// RVA: 0x2357870 Offset: 0x2357870 VA: 0x2357870
	private void set_force(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37560 Offset: 0xE37560 VA: 0xE37560
	// RVA: 0x235787C Offset: 0x235787C VA: 0x235787C
	protected Vector3 get_point() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37570 Offset: 0xE37570 VA: 0xE37570
	// RVA: 0x2357888 Offset: 0x2357888 VA: 0x2357888
	private void set_point(Vector3 value) { }

	// RVA: 0x2357710 Offset: 0x2357710 VA: 0x2357710
	public void Hit(Vector3 force, Vector3 point) { }

	// RVA: 0x2357384 Offset: 0x2357384 VA: 0x2357384
	public void Apply(IKSolverFullBodyBiped solver, float weight) { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract float GetLength();

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void CrossFadeStart();

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void OnApply(IKSolverFullBodyBiped solver, float weight);

	// RVA: 0x2357894 Offset: 0x2357894 VA: 0x2357894
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
