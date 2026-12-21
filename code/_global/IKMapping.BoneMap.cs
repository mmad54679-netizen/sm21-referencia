// namespace: (global)
// kind: class
// source: dump.cs lines 427578-427691

public class IKMapping.BoneMap // TypeDefIndex: 7962
{
	// Fields
	public Transform transform; // 0x10
	public int chainIndex; // 0x18
	public int nodeIndex; // 0x1C
	public Vector3 defaultLocalPosition; // 0x20
	public Quaternion defaultLocalRotation; // 0x2C
	public Vector3 localSwingAxis; // 0x3C
	public Vector3 localTwistAxis; // 0x48
	public Vector3 planePosition; // 0x54
	public Vector3 ikPosition; // 0x60
	public Quaternion defaultLocalTargetRotation; // 0x6C
	private Quaternion maintainRotation; // 0x7C
	public float length; // 0x8C
	public Quaternion animatedRotation; // 0x90
	private Transform planeBone1; // 0xA0
	private Transform planeBone2; // 0xA8
	private Transform planeBone3; // 0xB0
	private int plane1ChainIndex; // 0xB8
	private int plane1NodeIndex; // 0xBC
	private int plane2ChainIndex; // 0xC0
	private int plane2NodeIndex; // 0xC4
	private int plane3ChainIndex; // 0xC8
	private int plane3NodeIndex; // 0xCC

	// Properties
	public Vector3 swingDirection { get; }
	public bool isNodeBone { get; }
	private Quaternion lastAnimatedTargetRotation { get; }

	// Methods

	// RVA: 0x26D270C Offset: 0x26D270C VA: 0x26D270C
	public void Initiate(Transform transform, IKSolverFullBody solver) { }

	// RVA: 0x26D2734 Offset: 0x26D2734 VA: 0x26D2734
	public Vector3 get_swingDirection() { }

	// RVA: 0x26D2800 Offset: 0x26D2800 VA: 0x26D2800
	public void StoreDefaultLocalState() { }

	// RVA: 0x26D2850 Offset: 0x26D2850 VA: 0x26D2850
	public void FixTransform(bool position) { }

	// RVA: 0x26D28A0 Offset: 0x26D28A0 VA: 0x26D28A0
	public bool get_isNodeBone() { }

	// RVA: 0x26D28B0 Offset: 0x26D28B0 VA: 0x26D28B0
	public void SetLength(IKMapping.BoneMap nextBone) { }

	// RVA: 0x26D2998 Offset: 0x26D2998 VA: 0x26D2998
	public void SetLocalSwingAxis(IKMapping.BoneMap swingTarget) { }

	// RVA: 0x26D29A0 Offset: 0x26D29A0 VA: 0x26D29A0
	public void SetLocalSwingAxis(IKMapping.BoneMap bone1, IKMapping.BoneMap bone2) { }

	// RVA: 0x26D2B30 Offset: 0x26D2B30 VA: 0x26D2B30
	public void SetLocalTwistAxis(Vector3 twistDirection, Vector3 normalDirection) { }

	// RVA: 0x26D2C3C Offset: 0x26D2C3C VA: 0x26D2C3C
	public void SetPlane(IKSolverFullBody solver, Transform planeBone1, Transform planeBone2, Transform planeBone3) { }

	// RVA: 0x26D2CC8 Offset: 0x26D2CC8 VA: 0x26D2CC8
	public void UpdatePlane(bool rotation, bool position) { }

	// RVA: 0x26D309C Offset: 0x26D309C VA: 0x26D309C
	public void SetIKPosition() { }

	// RVA: 0x26D30D4 Offset: 0x26D30D4 VA: 0x26D30D4
	public void MaintainRotation() { }

	// RVA: 0x26D310C Offset: 0x26D310C VA: 0x26D310C
	public void SetToIKPosition() { }

	// RVA: 0x26D3134 Offset: 0x26D3134 VA: 0x26D3134
	public void FixToNode(IKSolverFullBody solver, float weight, IKSolver.Node fixNode) { }

	// RVA: 0x26D325C Offset: 0x26D325C VA: 0x26D325C
	public Vector3 GetPlanePosition(IKSolverFullBody solver) { }

	// RVA: 0x26D3594 Offset: 0x26D3594 VA: 0x26D3594
	public void PositionToPlane(IKSolverFullBody solver) { }

	// RVA: 0x26D35C4 Offset: 0x26D35C4 VA: 0x26D35C4
	public void RotateToPlane(IKSolverFullBody solver, float weight) { }

	// RVA: 0x26D375C Offset: 0x26D375C VA: 0x26D375C
	public void Swing(Vector3 swingTarget, float weight) { }

	// RVA: 0x26D37CC Offset: 0x26D37CC VA: 0x26D37CC
	public void Swing(Vector3 pos1, Vector3 pos2, float weight) { }

	// RVA: 0x26D3A10 Offset: 0x26D3A10 VA: 0x26D3A10
	public void Twist(Vector3 twistDirection, Vector3 normalDirection, float weight) { }

	// RVA: 0x26D3C38 Offset: 0x26D3C38 VA: 0x26D3C38
	public void RotateToMaintain(float weight) { }

	// RVA: 0x26D3D50 Offset: 0x26D3D50 VA: 0x26D3D50
	public void RotateToEffector(IKSolverFullBody solver, float weight) { }

	// RVA: 0x26D339C Offset: 0x26D339C VA: 0x26D339C
	private Quaternion GetTargetRotation(IKSolverFullBody solver) { }

	// RVA: 0x26D2E78 Offset: 0x26D2E78 VA: 0x26D2E78
	private Quaternion get_lastAnimatedTargetRotation() { }

	// RVA: 0x26D3EE0 Offset: 0x26D3EE0 VA: 0x26D3EE0
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
