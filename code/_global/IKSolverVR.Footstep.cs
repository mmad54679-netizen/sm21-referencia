// namespace: (global)
// kind: class
// source: dump.cs lines 429510-429566

public class IKSolverVR.Footstep // TypeDefIndex: 7995
{
	// Fields
	public float stepSpeed; // 0x10
	public Vector3 characterSpaceOffset; // 0x14
	public Vector3 position; // 0x20
	public Quaternion rotation; // 0x2C
	public Quaternion stepToRootRot; // 0x3C
	public bool isSupportLeg; // 0x4C
	[CompilerGeneratedAttribute] // RVA: 0xE313C0 Offset: 0xE313C0 VA: 0xE313C0
	private float <stepProgress>k__BackingField; // 0x50
	public Vector3 stepFrom; // 0x54
	public Vector3 stepTo; // 0x60
	public Quaternion stepFromRot; // 0x6C
	public Quaternion stepToRot; // 0x7C
	private Quaternion footRelativeToRoot; // 0x8C
	private float supportLegW; // 0x9C
	private float supportLegWV; // 0xA0

	// Properties
	public bool isStepping { get; }
	public float stepProgress { get; set; }

	// Methods

	// RVA: 0x2714A80 Offset: 0x2714A80 VA: 0x2714A80
	public bool get_isStepping() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37380 Offset: 0xE37380 VA: 0xE37380
	// RVA: 0x2714A94 Offset: 0x2714A94 VA: 0x2714A94
	public float get_stepProgress() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37390 Offset: 0xE37390 VA: 0xE37390
	// RVA: 0x2714A9C Offset: 0x2714A9C VA: 0x2714A9C
	private void set_stepProgress(float value) { }

	// RVA: 0x2714AA4 Offset: 0x2714AA4 VA: 0x2714AA4
	public void .ctor(Quaternion rootRotation, Vector3 footPosition, Quaternion footRotation, Vector3 characterSpaceOffset) { }

	// RVA: 0x2714C34 Offset: 0x2714C34 VA: 0x2714C34
	public void Reset(Quaternion rootRotation, Vector3 footPosition, Quaternion footRotation) { }

	// RVA: 0x2714C7C Offset: 0x2714C7C VA: 0x2714C7C
	public void StepTo(Vector3 p, Quaternion rootRotation) { }

	// RVA: 0x2714D7C Offset: 0x2714D7C VA: 0x2714D7C
	public void UpdateStepping(Vector3 p, Quaternion rootRotation, float speed) { }

	// RVA: 0x2714F54 Offset: 0x2714F54 VA: 0x2714F54
	public void UpdateStanding(Quaternion rootRotation, float minAngle, float speed) { }

	// RVA: 0x2715140 Offset: 0x2715140 VA: 0x2715140
	public void Update(InterpolationMode interpolation, UnityEvent onStep) { }
}

// Namespace: 
[Serializable]
