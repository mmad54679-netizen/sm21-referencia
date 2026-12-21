// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431386-431447

public abstract class RotationLimit : MonoBehaviour // TypeDefIndex: 8030
{
	// Fields
	public Vector3 axis; // 0x18
	[HideInInspector] // RVA: 0xE2F8E0 Offset: 0xE2F8E0 VA: 0xE2F8E0
	public Quaternion defaultLocalRotation; // 0x24
	private bool initiated; // 0x34
	private bool applicationQuit; // 0x35
	private bool defaultLocalRotationSet; // 0x36

	// Properties
	public Vector3 secondaryAxis { get; }
	public Vector3 crossAxis { get; }

	// Methods

	// RVA: 0x1F370AC Offset: 0x1F370AC VA: 0x1F370AC
	public void SetDefaultLocalRotation() { }

	// RVA: 0x1F370F0 Offset: 0x1F370F0 VA: 0x1F370F0
	public Quaternion GetLimitedLocalRotation(Quaternion localRotation, out bool changed) { }

	// RVA: 0x1F3737C Offset: 0x1F3737C VA: 0x1F3737C
	public bool Apply() { }

	// RVA: 0x1F373EC Offset: 0x1F373EC VA: 0x1F373EC
	public void Disable() { }

	// RVA: 0x1F37424 Offset: 0x1F37424 VA: 0x1F37424
	public Vector3 get_secondaryAxis() { }

	// RVA: 0x1F37460 Offset: 0x1F37460 VA: 0x1F37460
	public Vector3 get_crossAxis() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract Quaternion LimitRotation(Quaternion rotation);

	// RVA: 0x1F3728C Offset: 0x1F3728C VA: 0x1F3728C
	private void Awake() { }

	// RVA: 0x1F37530 Offset: 0x1F37530 VA: 0x1F37530
	private void LateUpdate() { }

	// RVA: 0x1F37534 Offset: 0x1F37534 VA: 0x1F37534
	public void LogWarning(string message) { }

	// RVA: 0x1F37568 Offset: 0x1F37568 VA: 0x1F37568
	protected static Quaternion Limit1DOF(Quaternion rotation, Vector3 axis) { }

	// RVA: 0x1F3764C Offset: 0x1F3764C VA: 0x1F3764C
	protected static Quaternion LimitTwist(Quaternion rotation, Vector3 axis, Vector3 orthoAxis, float twistLimit) { }

	// RVA: 0x1F378C8 Offset: 0x1F378C8 VA: 0x1F378C8
	protected static float GetOrthogonalAngle(Vector3 v1, Vector3 v2, Vector3 normal) { }

	// RVA: 0x1F37984 Offset: 0x1F37984 VA: 0x1F37984
	protected void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[HelpURLAttribute] // RVA: 0xE2B7E4 Offset: 0xE2B7E4 VA: 0xE2B7E4
[AddComponentMenu] // RVA: 0xE2B7E4 Offset: 0xE2B7E4 VA: 0xE2B7E4
