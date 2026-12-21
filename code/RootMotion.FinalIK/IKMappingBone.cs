// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427692-427728

public class IKMappingBone : IKMapping // TypeDefIndex: 7963
{
	// Fields
	public Transform bone; // 0x10
	[RangeAttribute] // RVA: 0xE2EADC Offset: 0xE2EADC VA: 0xE2EADC
	public float maintainRotationWeight; // 0x18
	private IKMapping.BoneMap boneMap; // 0x20

	// Methods

	// RVA: 0x26D3EFC Offset: 0x26D3EFC VA: 0x26D3EFC Slot: 4
	public override bool IsValid(IKSolver solver, ref string message) { }

	// RVA: 0x26D3F9C Offset: 0x26D3F9C VA: 0x26D3F9C
	public void .ctor() { }

	// RVA: 0x26D4020 Offset: 0x26D4020 VA: 0x26D4020
	public void .ctor(Transform bone) { }

	// RVA: 0x26D40B8 Offset: 0x26D40B8 VA: 0x26D40B8
	public void StoreDefaultLocalState() { }

	// RVA: 0x26D40D0 Offset: 0x26D40D0 VA: 0x26D40D0
	public void FixTransforms() { }

	// RVA: 0x26D40EC Offset: 0x26D40EC VA: 0x26D40EC Slot: 5
	public override void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26D4188 Offset: 0x26D4188 VA: 0x26D4188
	public void ReadPose() { }

	// RVA: 0x26D41A0 Offset: 0x26D41A0 VA: 0x26D41A0
	public void WritePose(float solverWeight) { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
