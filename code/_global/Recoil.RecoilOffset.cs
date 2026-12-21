// namespace: (global)
// kind: class
// source: dump.cs lines 432912-432940

public class Recoil.RecoilOffset // TypeDefIndex: 8072
{
	// Fields
	[TooltipAttribute] // RVA: 0xE335D0 Offset: 0xE335D0 VA: 0xE335D0
	public Vector3 offset; // 0x10
	[TooltipAttribute] // RVA: 0xE33608 Offset: 0xE33608 VA: 0xE33608
	[RangeAttribute] // RVA: 0xE33608 Offset: 0xE33608 VA: 0xE33608
	public float additivity; // 0x1C
	[TooltipAttribute] // RVA: 0xE3365C Offset: 0xE3365C VA: 0xE3365C
	public float maxAdditiveOffsetMag; // 0x20
	[TooltipAttribute] // RVA: 0xE33694 Offset: 0xE33694 VA: 0xE33694
	public Recoil.RecoilOffset.EffectorLink[] effectorLinks; // 0x28
	private Vector3 additiveOffset; // 0x30
	private Vector3 lastOffset; // 0x3C

	// Methods

	// RVA: 0x1F35DEC Offset: 0x1F35DEC VA: 0x1F35DEC
	public void Start() { }

	// RVA: 0x1F3697C Offset: 0x1F3697C VA: 0x1F3697C
	public void Apply(IKSolverFullBodyBiped solver, Quaternion rotation, float masterWeight, float length, float timeLeft) { }

	// RVA: 0x1F37090 Offset: 0x1F37090 VA: 0x1F37090
	public void .ctor() { }
}

// Namespace: 
[Serializable]
