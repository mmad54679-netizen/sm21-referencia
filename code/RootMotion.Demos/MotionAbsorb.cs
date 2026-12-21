// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423804-423841

public class MotionAbsorb : OffsetModifier // TypeDefIndex: 7867
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2C85C Offset: 0xE2C85C VA: 0xE2C85C
	public MotionAbsorb.Mode mode; // 0x2C
	[TooltipAttribute] // RVA: 0xE2C894 Offset: 0xE2C894 VA: 0xE2C894
	public MotionAbsorb.Absorber[] absorbers; // 0x30
	[TooltipAttribute] // RVA: 0xE2C8CC Offset: 0xE2C8CC VA: 0xE2C8CC
	public AnimationCurve falloff; // 0x38
	[TooltipAttribute] // RVA: 0xE2C904 Offset: 0xE2C904 VA: 0xE2C904
	public float falloffSpeed; // 0x40
	private float timer; // 0x44
	private float w; // 0x48
	private MotionAbsorb.Mode initialMode; // 0x4C

	// Methods

	// RVA: 0x1D2F818 Offset: 0x1D2F818 VA: 0x1D2F818 Slot: 5
	protected override void Start() { }

	// RVA: 0x1D2F8EC Offset: 0x1D2F8EC VA: 0x1D2F8EC
	private void OnCollisionEnter(Collision c) { }

	// RVA: 0x1D2FA4C Offset: 0x1D2FA4C VA: 0x1D2FA4C Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x1D2FCBC Offset: 0x1D2FCBC VA: 0x1D2FCBC
	private void AfterIK() { }

	// RVA: 0x1D2FE54 Offset: 0x1D2FE54 VA: 0x1D2FE54 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x1D2FF58 Offset: 0x1D2FF58 VA: 0x1D2FF58
	public void .ctor() { }
}

// Namespace: 
[Serializable]
