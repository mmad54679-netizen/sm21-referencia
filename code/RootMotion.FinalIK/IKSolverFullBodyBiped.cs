// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428483-428662

public class IKSolverFullBodyBiped : IKSolverFullBody // TypeDefIndex: 7981
{
	// Fields
	public Transform rootNode; // 0xD0
	[RangeAttribute] // RVA: 0xE2EC90 Offset: 0xE2EC90 VA: 0xE2EC90
	public float spineStiffness; // 0xD8
	[RangeAttribute] // RVA: 0xE2ECA8 Offset: 0xE2ECA8 VA: 0xE2ECA8
	public float pullBodyVertical; // 0xDC
	[RangeAttribute] // RVA: 0xE2ECC0 Offset: 0xE2ECC0 VA: 0xE2ECC0
	public float pullBodyHorizontal; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE2ECD8 Offset: 0xE2ECD8 VA: 0xE2ECD8
	private Vector3 <pullBodyOffset>k__BackingField; // 0xE4
	private Vector3 offset; // 0xF0

	// Properties
	public IKEffector bodyEffector { get; }
	public IKEffector leftShoulderEffector { get; }
	public IKEffector rightShoulderEffector { get; }
	public IKEffector leftThighEffector { get; }
	public IKEffector rightThighEffector { get; }
	public IKEffector leftHandEffector { get; }
	public IKEffector rightHandEffector { get; }
	public IKEffector leftFootEffector { get; }
	public IKEffector rightFootEffector { get; }
	public FBIKChain leftArmChain { get; }
	public FBIKChain rightArmChain { get; }
	public FBIKChain leftLegChain { get; }
	public FBIKChain rightLegChain { get; }
	public IKMappingLimb leftArmMapping { get; }
	public IKMappingLimb rightArmMapping { get; }
	public IKMappingLimb leftLegMapping { get; }
	public IKMappingLimb rightLegMapping { get; }
	public IKMappingBone headMapping { get; }
	public Vector3 pullBodyOffset { get; set; }

	// Methods

	// RVA: 0x26E0D2C Offset: 0x26E0D2C VA: 0x26E0D2C
	public IKEffector get_bodyEffector() { }

	// RVA: 0x26E0E74 Offset: 0x26E0E74 VA: 0x26E0E74
	public IKEffector get_leftShoulderEffector() { }

	// RVA: 0x26E0E7C Offset: 0x26E0E7C VA: 0x26E0E7C
	public IKEffector get_rightShoulderEffector() { }

	// RVA: 0x26E0E84 Offset: 0x26E0E84 VA: 0x26E0E84
	public IKEffector get_leftThighEffector() { }

	// RVA: 0x26E0E8C Offset: 0x26E0E8C VA: 0x26E0E8C
	public IKEffector get_rightThighEffector() { }

	// RVA: 0x26E0E94 Offset: 0x26E0E94 VA: 0x26E0E94
	public IKEffector get_leftHandEffector() { }

	// RVA: 0x26E0E9C Offset: 0x26E0E9C VA: 0x26E0E9C
	public IKEffector get_rightHandEffector() { }

	// RVA: 0x26E0EA4 Offset: 0x26E0EA4 VA: 0x26E0EA4
	public IKEffector get_leftFootEffector() { }

	// RVA: 0x26E0EAC Offset: 0x26E0EAC VA: 0x26E0EAC
	public IKEffector get_rightFootEffector() { }

	// RVA: 0x26E0EB4 Offset: 0x26E0EB4 VA: 0x26E0EB4
	public FBIKChain get_leftArmChain() { }

	// RVA: 0x26E0EEC Offset: 0x26E0EEC VA: 0x26E0EEC
	public FBIKChain get_rightArmChain() { }

	// RVA: 0x26E0F24 Offset: 0x26E0F24 VA: 0x26E0F24
	public FBIKChain get_leftLegChain() { }

	// RVA: 0x26E0F5C Offset: 0x26E0F5C VA: 0x26E0F5C
	public FBIKChain get_rightLegChain() { }

	// RVA: 0x26E0F94 Offset: 0x26E0F94 VA: 0x26E0F94
	public IKMappingLimb get_leftArmMapping() { }

	// RVA: 0x26E0FC8 Offset: 0x26E0FC8 VA: 0x26E0FC8
	public IKMappingLimb get_rightArmMapping() { }

	// RVA: 0x26E1000 Offset: 0x26E1000 VA: 0x26E1000
	public IKMappingLimb get_leftLegMapping() { }

	// RVA: 0x26E1038 Offset: 0x26E1038 VA: 0x26E1038
	public IKMappingLimb get_rightLegMapping() { }

	// RVA: 0x26E1070 Offset: 0x26E1070 VA: 0x26E1070
	public IKMappingBone get_headMapping() { }

	// RVA: 0x26E10A4 Offset: 0x26E10A4 VA: 0x26E10A4
	public void SetChainWeights(FullBodyBipedChain c, float pull, float reach = 0) { }

	// RVA: 0x26E11B0 Offset: 0x26E11B0 VA: 0x26E11B0
	public void SetEffectorWeights(FullBodyBipedEffector effector, float positionWeight, float rotationWeight) { }

	// RVA: 0x26E10F8 Offset: 0x26E10F8 VA: 0x26E10F8
	public FBIKChain GetChain(FullBodyBipedChain c) { }

	// RVA: 0x26E128C Offset: 0x26E128C VA: 0x26E128C
	public FBIKChain GetChain(FullBodyBipedEffector effector) { }

	// RVA: 0x26E0D34 Offset: 0x26E0D34 VA: 0x26E0D34
	public IKEffector GetEffector(FullBodyBipedEffector effector) { }

	// RVA: 0x26E135C Offset: 0x26E135C VA: 0x26E135C
	public IKEffector GetEndEffector(FullBodyBipedChain c) { }

	// RVA: 0x26E1414 Offset: 0x26E1414 VA: 0x26E1414
	public IKMappingLimb GetLimbMapping(FullBodyBipedChain chain) { }

	// RVA: 0x26E14C8 Offset: 0x26E14C8 VA: 0x26E14C8
	public IKMappingLimb GetLimbMapping(FullBodyBipedEffector effector) { }

	// RVA: 0x26E157C Offset: 0x26E157C VA: 0x26E157C
	public IKMappingSpine GetSpineMapping() { }

	// RVA: 0x26E1584 Offset: 0x26E1584 VA: 0x26E1584
	public IKMappingBone GetHeadMapping() { }

	// RVA: 0x26E15B8 Offset: 0x26E15B8 VA: 0x26E15B8
	public IKConstraintBend GetBendConstraint(FullBodyBipedChain limb) { }

	// RVA: 0x26E1680 Offset: 0x26E1680 VA: 0x26E1680 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26E1810 Offset: 0x26E1810 VA: 0x26E1810
	public void SetToReferences(BipedReferences references, Transform rootNode) { }

	// RVA: 0x26E28E4 Offset: 0x26E28E4 VA: 0x26E28E4
	public static Transform DetectRootNodeBone(BipedReferences references) { }

	// RVA: 0x26E2D78 Offset: 0x26E2D78 VA: 0x26E2D78
	public void SetLimbOrientations(BipedLimbOrientations o) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E50 Offset: 0xE35E50 VA: 0xE35E50
	// RVA: 0x26E2FC0 Offset: 0x26E2FC0 VA: 0x26E2FC0
	public Vector3 get_pullBodyOffset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E60 Offset: 0xE35E60 VA: 0xE35E60
	// RVA: 0x26E2FCC Offset: 0x26E2FCC VA: 0x26E2FCC
	private void set_pullBodyOffset(Vector3 value) { }

	// RVA: 0x26E2DD8 Offset: 0x26E2DD8 VA: 0x26E2DD8
	private void SetLimbOrientation(FullBodyBipedChain chain, BipedLimbOrientations.LimbOrientation limbOrientation) { }

	// RVA: 0x26E2BF8 Offset: 0x26E2BF8 VA: 0x26E2BF8
	private static Transform GetLeftClavicle(BipedReferences references) { }

	// RVA: 0x26E2CB8 Offset: 0x26E2CB8 VA: 0x26E2CB8
	private static Transform GetRightClavicle(BipedReferences references) { }

	// RVA: 0x26E2FD8 Offset: 0x26E2FD8 VA: 0x26E2FD8
	private static bool Contains(Transform[] array, Transform transform) { }

	// RVA: 0x26E30B4 Offset: 0x26E30B4 VA: 0x26E30B4 Slot: 12
	protected override void ReadPose() { }

	// RVA: 0x26E31F8 Offset: 0x26E31F8 VA: 0x26E31F8
	private void PullBody() { }

	// RVA: 0x26E3388 Offset: 0x26E3388 VA: 0x26E3388
	private Vector3 GetBodyOffset() { }

	// RVA: 0x26E3588 Offset: 0x26E3588 VA: 0x26E3588
	private Vector3 GetHandBodyPull(IKEffector effector, FBIKChain arm, Vector3 offset) { }

	// RVA: 0x26E3788 Offset: 0x26E3788 VA: 0x26E3788 Slot: 14
	protected override void ApplyBendConstraints() { }

	// RVA: 0x26E3AB8 Offset: 0x26E3AB8 VA: 0x26E3AB8 Slot: 15
	protected override void WritePose() { }

	// RVA: 0x26E3BB8 Offset: 0x26E3BB8 VA: 0x26E3BB8
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
