// namespace: (global)
// kind: class
// source: dump.cs lines 427325-427379

public class FBIKChain.ChildConstraint // TypeDefIndex: 7957
{
	// Fields
	public float pushElasticity; // 0x10
	public float pullElasticity; // 0x14
	[SerializeField] // RVA: 0xE30F30 Offset: 0xE30F30 VA: 0xE30F30
	private Transform bone1; // 0x18
	[SerializeField] // RVA: 0xE30F40 Offset: 0xE30F40 VA: 0xE30F40
	private Transform bone2; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE30F50 Offset: 0xE30F50 VA: 0xE30F50
	private float <nominalDistance>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE30F60 Offset: 0xE30F60 VA: 0xE30F60
	private bool <isRigid>k__BackingField; // 0x2C
	private float crossFade; // 0x30
	private float inverseCrossFade; // 0x34
	private int chain1Index; // 0x38
	private int chain2Index; // 0x3C

	// Properties
	public float nominalDistance { get; set; }
	public bool isRigid { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE372C0 Offset: 0xE372C0 VA: 0xE372C0
	// RVA: 0x234AA04 Offset: 0x234AA04 VA: 0x234AA04
	public float get_nominalDistance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE372D0 Offset: 0xE372D0 VA: 0xE372D0
	// RVA: 0x234AA0C Offset: 0x234AA0C VA: 0x234AA0C
	private void set_nominalDistance(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE372E0 Offset: 0xE372E0 VA: 0xE372E0
	// RVA: 0x234AA14 Offset: 0x234AA14 VA: 0x234AA14
	public bool get_isRigid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE372F0 Offset: 0xE372F0 VA: 0xE372F0
	// RVA: 0x234AA1C Offset: 0x234AA1C VA: 0x234AA1C
	private void set_isRigid(bool value) { }

	// RVA: 0x234AA28 Offset: 0x234AA28 VA: 0x234AA28
	public void .ctor(Transform bone1, Transform bone2, float pushElasticity = 0, float pullElasticity = 0) { }

	// RVA: 0x2348788 Offset: 0x2348788 VA: 0x2348788
	public void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x2348CC8 Offset: 0x2348CC8 VA: 0x2348CC8
	public void OnPreSolve(IKSolverFullBody solver) { }

	// RVA: 0x234A700 Offset: 0x234A700 VA: 0x234A700
	public void Solve(IKSolverFullBody solver) { }
}

// Namespace: 
[Serializable]
