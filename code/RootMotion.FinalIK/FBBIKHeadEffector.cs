// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427068-427200

public class FBBIKHeadEffector : MonoBehaviour // TypeDefIndex: 7954
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2E3A4 Offset: 0xE2E3A4 VA: 0xE2E3A4
	public FullBodyBipedIK ik; // 0x18
	[LargeHeader] // RVA: 0xE2E3DC Offset: 0xE2E3DC VA: 0xE2E3DC
	[TooltipAttribute] // RVA: 0xE2E3DC Offset: 0xE2E3DC VA: 0xE2E3DC
	[RangeAttribute] // RVA: 0xE2E3DC Offset: 0xE2E3DC VA: 0xE2E3DC
	public float positionWeight; // 0x20
	[TooltipAttribute] // RVA: 0xE2E454 Offset: 0xE2E454 VA: 0xE2E454
	[RangeAttribute] // RVA: 0xE2E454 Offset: 0xE2E454 VA: 0xE2E454
	public float bodyWeight; // 0x24
	[TooltipAttribute] // RVA: 0xE2E4A8 Offset: 0xE2E4A8 VA: 0xE2E4A8
	[RangeAttribute] // RVA: 0xE2E4A8 Offset: 0xE2E4A8 VA: 0xE2E4A8
	public float thighWeight; // 0x28
	[TooltipAttribute] // RVA: 0xE2E4FC Offset: 0xE2E4FC VA: 0xE2E4FC
	public bool handsPullBody; // 0x2C
	[LargeHeader] // RVA: 0xE2E534 Offset: 0xE2E534 VA: 0xE2E534
	[TooltipAttribute] // RVA: 0xE2E534 Offset: 0xE2E534 VA: 0xE2E534
	[RangeAttribute] // RVA: 0xE2E534 Offset: 0xE2E534 VA: 0xE2E534
	public float rotationWeight; // 0x30
	[TooltipAttribute] // RVA: 0xE2E5AC Offset: 0xE2E5AC VA: 0xE2E5AC
	[RangeAttribute] // RVA: 0xE2E5AC Offset: 0xE2E5AC VA: 0xE2E5AC
	public float bodyClampWeight; // 0x34
	[TooltipAttribute] // RVA: 0xE2E600 Offset: 0xE2E600 VA: 0xE2E600
	[RangeAttribute] // RVA: 0xE2E600 Offset: 0xE2E600 VA: 0xE2E600
	public float headClampWeight; // 0x38
	[TooltipAttribute] // RVA: 0xE2E654 Offset: 0xE2E654 VA: 0xE2E654
	[RangeAttribute] // RVA: 0xE2E654 Offset: 0xE2E654 VA: 0xE2E654
	public float bendWeight; // 0x3C
	[TooltipAttribute] // RVA: 0xE2E6A8 Offset: 0xE2E6A8 VA: 0xE2E6A8
	public FBBIKHeadEffector.BendBone[] bendBones; // 0x40
	[LargeHeader] // RVA: 0xE2E6E0 Offset: 0xE2E6E0 VA: 0xE2E6E0
	[TooltipAttribute] // RVA: 0xE2E6E0 Offset: 0xE2E6E0 VA: 0xE2E6E0
	[RangeAttribute] // RVA: 0xE2E6E0 Offset: 0xE2E6E0 VA: 0xE2E6E0
	public float CCDWeight; // 0x48
	[TooltipAttribute] // RVA: 0xE2E758 Offset: 0xE2E758 VA: 0xE2E758
	[RangeAttribute] // RVA: 0xE2E758 Offset: 0xE2E758 VA: 0xE2E758
	public float roll; // 0x4C
	[TooltipAttribute] // RVA: 0xE2E7AC Offset: 0xE2E7AC VA: 0xE2E7AC
	[RangeAttribute] // RVA: 0xE2E7AC Offset: 0xE2E7AC VA: 0xE2E7AC
	public float damper; // 0x50
	[TooltipAttribute] // RVA: 0xE2E804 Offset: 0xE2E804 VA: 0xE2E804
	public Transform[] CCDBones; // 0x58
	[LargeHeader] // RVA: 0xE2E83C Offset: 0xE2E83C VA: 0xE2E83C
	[TooltipAttribute] // RVA: 0xE2E83C Offset: 0xE2E83C VA: 0xE2E83C
	[RangeAttribute] // RVA: 0xE2E83C Offset: 0xE2E83C VA: 0xE2E83C
	public float postStretchWeight; // 0x60
	[TooltipAttribute] // RVA: 0xE2E8B4 Offset: 0xE2E8B4 VA: 0xE2E8B4
	public float maxStretch; // 0x64
	[TooltipAttribute] // RVA: 0xE2E8EC Offset: 0xE2E8EC VA: 0xE2E8EC
	public float stretchDamper; // 0x68
	[TooltipAttribute] // RVA: 0xE2E924 Offset: 0xE2E924 VA: 0xE2E924
	public bool fixHead; // 0x6C
	[TooltipAttribute] // RVA: 0xE2E95C Offset: 0xE2E95C VA: 0xE2E95C
	public Transform[] stretchBones; // 0x70
	[LargeHeader] // RVA: 0xE2E994 Offset: 0xE2E994 VA: 0xE2E994
	public Vector3 chestDirection; // 0x78
	[RangeAttribute] // RVA: 0xE2E9CC Offset: 0xE2E9CC VA: 0xE2E9CC
	public float chestDirectionWeight; // 0x84
	public Transform[] chestBones; // 0x88
	public IKSolver.UpdateDelegate OnPostHeadEffectorFK; // 0x90
	private Vector3 offset; // 0x98
	private Vector3 headToBody; // 0xA4
	private Vector3 shoulderCenterToHead; // 0xB0
	private Vector3 headToLeftThigh; // 0xBC
	private Vector3 headToRightThigh; // 0xC8
	private Vector3 leftShoulderPos; // 0xD4
	private Vector3 rightShoulderPos; // 0xE0
	private float shoulderDist; // 0xEC
	private float leftShoulderDist; // 0xF0
	private float rightShoulderDist; // 0xF4
	private Quaternion chestRotation; // 0xF8
	private Quaternion headRotationRelativeToRoot; // 0x108
	private Quaternion[] ccdDefaultLocalRotations; // 0x118
	private Vector3 headLocalPosition; // 0x120
	private Quaternion headLocalRotation; // 0x12C
	private Vector3[] stretchLocalPositions; // 0x140
	private Quaternion[] stretchLocalRotations; // 0x148
	private Vector3[] chestLocalPositions; // 0x150
	private Quaternion[] chestLocalRotations; // 0x158
	private int bendBonesCount; // 0x160
	private int ccdBonesCount; // 0x164
	private int stretchBonesCount; // 0x168
	private int chestBonesCount; // 0x16C

	// Methods

	// RVA: 0x2344A98 Offset: 0x2344A98 VA: 0x2344A98
	private void Start() { }

	// RVA: 0x2344DC8 Offset: 0x2344DC8 VA: 0x2344DC8
	private void OnStoreDefaultLocalState() { }

	// RVA: 0x2345288 Offset: 0x2345288 VA: 0x2345288
	private void OnFixTransforms() { }

	// RVA: 0x234567C Offset: 0x234567C VA: 0x234567C
	private void OnPreRead() { }

	// RVA: 0x2345FF4 Offset: 0x2345FF4 VA: 0x2345FF4
	private void SpineBend() { }

	// RVA: 0x2346340 Offset: 0x2346340 VA: 0x2346340
	private void CCDPass() { }

	// RVA: 0x23466DC Offset: 0x23466DC VA: 0x23466DC
	private void Iterate(int iteration) { }

	// RVA: 0x2347148 Offset: 0x2347148 VA: 0x2347148
	private void OnPostUpdate() { }

	// RVA: 0x2345D20 Offset: 0x2345D20 VA: 0x2345D20
	private void ChestDirection() { }

	// RVA: 0x2347358 Offset: 0x2347358 VA: 0x2347358
	private void PostStretching() { }

	// RVA: 0x2347004 Offset: 0x2347004 VA: 0x2347004
	private void LerpSolverPosition(IKEffector effector, Vector3 position, float weight, Vector3 offset) { }

	// RVA: 0x2346E68 Offset: 0x2346E68 VA: 0x2346E68
	private void Solve(ref Vector3 pos1, ref Vector3 pos2, float nominalDistance) { }

	// RVA: 0x23476C4 Offset: 0x23476C4 VA: 0x23476C4
	private void OnDestroy() { }

	// RVA: 0x2347944 Offset: 0x2347944 VA: 0x2347944
	public void .ctor() { }
}

// Namespace: 
[Serializable]
