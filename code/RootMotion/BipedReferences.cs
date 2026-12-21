// namespace: RootMotion
// kind: class
// source: dump.cs lines 422212-422312

public class BipedReferences // TypeDefIndex: 7817
{
	// Fields
	public Transform root; // 0x10
	public Transform pelvis; // 0x18
	public Transform leftThigh; // 0x20
	public Transform leftCalf; // 0x28
	public Transform leftFoot; // 0x30
	public Transform rightThigh; // 0x38
	public Transform rightCalf; // 0x40
	public Transform rightFoot; // 0x48
	public Transform leftUpperArm; // 0x50
	public Transform leftForearm; // 0x58
	public Transform leftHand; // 0x60
	public Transform rightUpperArm; // 0x68
	public Transform rightForearm; // 0x70
	public Transform rightHand; // 0x78
	public Transform head; // 0x80
	public Transform[] spine; // 0x88
	public Transform[] eyes; // 0x90

	// Properties
	public virtual bool isFilled { get; }
	public bool isEmpty { get; }

	// Methods

	// RVA: 0x1EB2D5C Offset: 0x1EB2D5C VA: 0x1EB2D5C Slot: 4
	public virtual bool get_isFilled() { }

	// RVA: 0x1EB3148 Offset: 0x1EB3148 VA: 0x1EB3148
	public bool get_isEmpty() { }

	// RVA: 0x1EB3158 Offset: 0x1EB3158 VA: 0x1EB3158 Slot: 5
	public virtual bool IsEmpty(bool includeRoot) { }

	// RVA: 0x1EB3584 Offset: 0x1EB3584 VA: 0x1EB3584 Slot: 6
	public virtual bool Contains(Transform t, bool ignoreRoot = False) { }

	// RVA: 0x1EB39BC Offset: 0x1EB39BC VA: 0x1EB39BC
	public static bool AutoDetectReferences(ref BipedReferences references, Transform root, BipedReferences.AutoDetectParams autoDetectParams) { }

	// RVA: 0x1EB3FCC Offset: 0x1EB3FCC VA: 0x1EB3FCC
	public static void DetectReferencesByNaming(ref BipedReferences references, Transform root, BipedReferences.AutoDetectParams autoDetectParams) { }

	// RVA: 0x1EB3C08 Offset: 0x1EB3C08 VA: 0x1EB3C08
	public static void AssignHumanoidReferences(ref BipedReferences references, Animator animator, BipedReferences.AutoDetectParams autoDetectParams) { }

	// RVA: 0x1EB477C Offset: 0x1EB477C VA: 0x1EB477C
	public static bool SetupError(BipedReferences references, ref string errorMessage) { }

	// RVA: 0x1EB4870 Offset: 0x1EB4870 VA: 0x1EB4870
	public static bool SetupWarning(BipedReferences references, ref string warningMessage) { }

	// RVA: 0x1EB4DC8 Offset: 0x1EB4DC8 VA: 0x1EB4DC8
	private static bool IsNeckBone(Transform bone, Transform leftUpperArm) { }

	// RVA: 0x1EB4BCC Offset: 0x1EB4BCC VA: 0x1EB4BCC
	private static bool AddBoneToEyes(Transform bone, ref BipedReferences references, BipedReferences.AutoDetectParams autoDetectParams) { }

	// RVA: 0x1EB4A44 Offset: 0x1EB4A44 VA: 0x1EB4A44
	private static bool AddBoneToSpine(Transform bone, ref BipedReferences references, BipedReferences.AutoDetectParams autoDetectParams) { }

	// RVA: 0x1EB4910 Offset: 0x1EB4910 VA: 0x1EB4910
	private static void DetectLimb(BipedNaming.BoneType boneType, BipedNaming.BoneSide boneSide, ref Transform firstBone, ref Transform secondBone, ref Transform lastBone, Transform[] transforms) { }

	// RVA: 0x1EB4CD0 Offset: 0x1EB4CD0 VA: 0x1EB4CD0
	private static void AddBoneToHierarchy(ref Transform[] bones, Transform transform) { }

	// RVA: 0x1EB4EC4 Offset: 0x1EB4EC4 VA: 0x1EB4EC4
	private static bool LimbError(Transform bone1, Transform bone2, Transform bone3, ref string errorMessage) { }

	// RVA: 0x1EB5964 Offset: 0x1EB5964 VA: 0x1EB5964
	private static bool LimbWarning(Transform bone1, Transform bone2, Transform bone3, ref string warningMessage) { }

	// RVA: 0x1EB5448 Offset: 0x1EB5448 VA: 0x1EB5448
	private static bool SpineError(BipedReferences references, ref string errorMessage) { }

	// RVA: 0x1EB5C58 Offset: 0x1EB5C58 VA: 0x1EB5C58
	private static bool SpineWarning(BipedReferences references, ref string warningMessage) { }

	// RVA: 0x1EB5788 Offset: 0x1EB5788 VA: 0x1EB5788
	private static bool EyesError(BipedReferences references, ref string errorMessage) { }

	// RVA: 0x1EB5C60 Offset: 0x1EB5C60 VA: 0x1EB5C60
	private static bool EyesWarning(BipedReferences references, ref string warningMessage) { }

	// RVA: 0x1EB5C68 Offset: 0x1EB5C68 VA: 0x1EB5C68
	private static bool RootHeightWarning(BipedReferences references, ref string warningMessage) { }

	// RVA: 0x1EB5E28 Offset: 0x1EB5E28 VA: 0x1EB5E28
	private static bool FacingAxisWarning(BipedReferences references, ref string warningMessage) { }

	// RVA: 0x1EB6040 Offset: 0x1EB6040 VA: 0x1EB6040
	private static float GetVerticalOffset(Vector3 p1, Vector3 p2, Quaternion rotation) { }

	// RVA: 0x1EB3B98 Offset: 0x1EB3B98 VA: 0x1EB3B98
	public void .ctor() { }
}

// Namespace: 
