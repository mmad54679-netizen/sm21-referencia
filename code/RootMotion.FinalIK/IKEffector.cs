// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427461-427555

public class IKEffector // TypeDefIndex: 7960
{
	// Fields
	public Transform bone; // 0x10
	public Transform target; // 0x18
	[RangeAttribute] // RVA: 0xE2EA84 Offset: 0xE2EA84 VA: 0xE2EA84
	public float positionWeight; // 0x20
	[RangeAttribute] // RVA: 0xE2EA9C Offset: 0xE2EA9C VA: 0xE2EA9C
	public float rotationWeight; // 0x24
	public Vector3 position; // 0x28
	public Quaternion rotation; // 0x34
	public Vector3 positionOffset; // 0x44
	[CompilerGeneratedAttribute] // RVA: 0xE2EAB4 Offset: 0xE2EAB4 VA: 0xE2EAB4
	private bool <isEndEffector>k__BackingField; // 0x50
	public bool effectChildNodes; // 0x51
	[RangeAttribute] // RVA: 0xE2EAC4 Offset: 0xE2EAC4 VA: 0xE2EAC4
	public float maintainRelativePositionWeight; // 0x54
	public Transform[] childBones; // 0x58
	public Transform planeBone1; // 0x60
	public Transform planeBone2; // 0x68
	public Transform planeBone3; // 0x70
	public Quaternion planeRotationOffset; // 0x78
	private float posW; // 0x88
	private float rotW; // 0x8C
	private Vector3[] localPositions; // 0x90
	private bool usePlaneNodes; // 0x98
	private Quaternion animatedPlaneRotation; // 0x9C
	private Vector3 animatedPosition; // 0xAC
	private bool firstUpdate; // 0xB8
	private int chainIndex; // 0xBC
	private int nodeIndex; // 0xC0
	private int plane1ChainIndex; // 0xC4
	private int plane1NodeIndex; // 0xC8
	private int plane2ChainIndex; // 0xCC
	private int plane2NodeIndex; // 0xD0
	private int plane3ChainIndex; // 0xD4
	private int plane3NodeIndex; // 0xD8
	private int[] childChainIndexes; // 0xE0
	private int[] childNodeIndexes; // 0xE8

	// Properties
	public bool isEndEffector { get; set; }

	// Methods

	// RVA: 0x26D07C8 Offset: 0x26D07C8 VA: 0x26D07C8
	public IKSolver.Node GetNode(IKSolverFullBody solver) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E10 Offset: 0xE35E10 VA: 0xE35E10
	// RVA: 0x26D0830 Offset: 0x26D0830 VA: 0x26D0830
	public bool get_isEndEffector() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E20 Offset: 0xE35E20 VA: 0xE35E20
	// RVA: 0x26D0838 Offset: 0x26D0838 VA: 0x26D0838
	private void set_isEndEffector(bool value) { }

	// RVA: 0x26D0844 Offset: 0x26D0844 VA: 0x26D0844
	public void PinToBone(float positionWeight, float rotationWeight) { }

	// RVA: 0x26D0918 Offset: 0x26D0918 VA: 0x26D0918
	public void .ctor() { }

	// RVA: 0x26D0A54 Offset: 0x26D0A54 VA: 0x26D0A54
	public void .ctor(Transform bone, Transform[] childBones) { }

	// RVA: 0x26D0BAC Offset: 0x26D0BAC VA: 0x26D0BAC
	public bool IsValid(IKSolver solver, ref string message) { }

	// RVA: 0x26D0E9C Offset: 0x26D0E9C VA: 0x26D0E9C
	public void Initiate(IKSolverFullBody solver) { }

	// RVA: 0x26D1128 Offset: 0x26D1128 VA: 0x26D1128
	public void ResetOffset(IKSolverFullBody solver) { }

	// RVA: 0x26D1260 Offset: 0x26D1260 VA: 0x26D1260
	public void SetToTarget() { }

	// RVA: 0x26D130C Offset: 0x26D130C VA: 0x26D130C
	public void OnPreSolve(IKSolverFullBody solver) { }

	// RVA: 0x26D194C Offset: 0x26D194C VA: 0x26D194C
	public void OnPostWrite() { }

	// RVA: 0x26D19BC Offset: 0x26D19BC VA: 0x26D19BC
	private Quaternion GetPlaneRotation(IKSolverFullBody solver) { }

	// RVA: 0x26D1BC8 Offset: 0x26D1BC8 VA: 0x26D1BC8
	public void Update(IKSolverFullBody solver) { }

	// RVA: 0x26D1EFC Offset: 0x26D1EFC VA: 0x26D1EFC
	private Vector3 GetPosition(IKSolverFullBody solver, out Quaternion planeRotationOffset) { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
