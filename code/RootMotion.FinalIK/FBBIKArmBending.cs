// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 427040-427067

public class FBBIKArmBending : MonoBehaviour // TypeDefIndex: 7953
{
	// Fields
	public FullBodyBipedIK ik; // 0x18
	public Vector3 bendDirectionOffsetLeft; // 0x20
	public Vector3 bendDirectionOffsetRight; // 0x2C
	public Vector3 characterSpaceBendOffsetLeft; // 0x38
	public Vector3 characterSpaceBendOffsetRight; // 0x44
	private Quaternion leftHandTargetRotation; // 0x50
	private Quaternion rightHandTargetRotation; // 0x60
	private bool initiated; // 0x70

	// Methods

	// RVA: 0x2344270 Offset: 0x2344270 VA: 0x2344270
	private void LateUpdate() { }

	// RVA: 0x23447D8 Offset: 0x23447D8 VA: 0x23447D8
	private void OnPostFBBIK() { }

	// RVA: 0x2344998 Offset: 0x2344998 VA: 0x2344998
	private void OnDestroy() { }

	// RVA: 0x2344A90 Offset: 0x2344A90 VA: 0x2344A90
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
