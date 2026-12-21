// namespace: (global)
// kind: class
// source: dump.cs lines 432196-432278

public abstract class HitReactionVRIK.Offset // TypeDefIndex: 8052
{
	// Fields
	[TooltipAttribute] // RVA: 0xE32E44 Offset: 0xE32E44 VA: 0xE32E44
	public string name; // 0x10
	[TooltipAttribute] // RVA: 0xE32E7C Offset: 0xE32E7C VA: 0xE32E7C
	public Collider collider; // 0x18
	[TooltipAttribute] // RVA: 0xE32EB4 Offset: 0xE32EB4 VA: 0xE32EB4
	[SerializeField] // RVA: 0xE32EB4 Offset: 0xE32EB4 VA: 0xE32EB4
	private float crossFadeTime; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE32F00 Offset: 0xE32F00 VA: 0xE32F00
	private float <crossFader>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE32F10 Offset: 0xE32F10 VA: 0xE32F10
	private float <timer>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE32F20 Offset: 0xE32F20 VA: 0xE32F20
	private Vector3 <force>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE32F30 Offset: 0xE32F30 VA: 0xE32F30
	private Vector3 <point>k__BackingField; // 0x38
	private float length; // 0x44
	private float crossFadeSpeed; // 0x48
	private float lastTime; // 0x4C

	// Properties
	protected float crossFader { get; set; }
	protected float timer { get; set; }
	protected Vector3 force { get; set; }
	protected Vector3 point { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE37580 Offset: 0xE37580 VA: 0xE37580
	// RVA: 0x23588F4 Offset: 0x23588F4 VA: 0x23588F4
	protected float get_crossFader() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37590 Offset: 0xE37590 VA: 0xE37590
	// RVA: 0x23588FC Offset: 0x23588FC VA: 0x23588FC
	private void set_crossFader(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE375A0 Offset: 0xE375A0 VA: 0xE375A0
	// RVA: 0x2358904 Offset: 0x2358904 VA: 0x2358904
	protected float get_timer() { }

	[CompilerGeneratedAttribute] // RVA: 0xE375B0 Offset: 0xE375B0 VA: 0xE375B0
	// RVA: 0x235890C Offset: 0x235890C VA: 0x235890C
	private void set_timer(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE375C0 Offset: 0xE375C0 VA: 0xE375C0
	// RVA: 0x2358914 Offset: 0x2358914 VA: 0x2358914
	protected Vector3 get_force() { }

	[CompilerGeneratedAttribute] // RVA: 0xE375D0 Offset: 0xE375D0 VA: 0xE375D0
	// RVA: 0x2358920 Offset: 0x2358920 VA: 0x2358920
	private void set_force(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE375E0 Offset: 0xE375E0 VA: 0xE375E0
	// RVA: 0x235892C Offset: 0x235892C VA: 0x235892C
	protected Vector3 get_point() { }

	[CompilerGeneratedAttribute] // RVA: 0xE375F0 Offset: 0xE375F0 VA: 0xE375F0
	// RVA: 0x2358938 Offset: 0x2358938 VA: 0x2358938
	private void set_point(Vector3 value) { }

	// RVA: 0x23587AC Offset: 0x23587AC VA: 0x23587AC
	public void Hit(Vector3 force, AnimationCurve[] curves, Vector3 point) { }

	// RVA: 0x2358410 Offset: 0x2358410 VA: 0x2358410
	public void Apply(VRIK ik, AnimationCurve[] curves, float weight) { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract float GetLength(AnimationCurve[] curves);

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void CrossFadeStart();

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void OnApply(VRIK ik, AnimationCurve[] curves, float weight);

	// RVA: 0x2358944 Offset: 0x2358944 VA: 0x2358944
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
