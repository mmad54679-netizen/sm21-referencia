// namespace: (global)
// kind: class
// source: dump.cs lines 429429-429509

public abstract class IKSolverVR.BodyPart // TypeDefIndex: 7994
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE31390 Offset: 0xE31390 VA: 0xE31390
	private float <sqrMag>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE313A0 Offset: 0xE313A0 VA: 0xE313A0
	private float <mag>k__BackingField; // 0x14
	[HideInInspector] // RVA: 0xE313B0 Offset: 0xE313B0 VA: 0xE313B0
	public IKSolverVR.VirtualBone[] bones; // 0x18
	protected bool initiated; // 0x20
	protected Vector3 rootPosition; // 0x24
	protected Quaternion rootRotation; // 0x30
	protected int index; // 0x40

	// Properties
	public float sqrMag { get; set; }
	public float mag { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void PreSolve();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void ApplyOffsets();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void ResetOffsets();

	[CompilerGeneratedAttribute] // RVA: 0xE37340 Offset: 0xE37340 VA: 0xE37340
	// RVA: 0x27141B8 Offset: 0x27141B8 VA: 0x27141B8
	public float get_sqrMag() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37350 Offset: 0xE37350 VA: 0xE37350
	// RVA: 0x27141C0 Offset: 0x27141C0 VA: 0x27141C0
	private void set_sqrMag(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37360 Offset: 0xE37360 VA: 0xE37360
	// RVA: 0x27141C8 Offset: 0x27141C8 VA: 0x27141C8
	public float get_mag() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37370 Offset: 0xE37370 VA: 0xE37370
	// RVA: 0x27141D0 Offset: 0x27141D0 VA: 0x27141D0
	private void set_mag(float value) { }

	// RVA: 0x270D65C Offset: 0x270D65C VA: 0x270D65C
	public void Read(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index) { }

	// RVA: 0x27144C4 Offset: 0x27144C4 VA: 0x27144C4
	public void MovePosition(Vector3 position) { }

	// RVA: 0x2714630 Offset: 0x2714630 VA: 0x2714630
	public void MoveRotation(Quaternion rotation) { }

	// RVA: 0x27148C0 Offset: 0x27148C0 VA: 0x27148C0
	public void Translate(Vector3 position, Quaternion rotation) { }

	// RVA: 0x270F5EC Offset: 0x270F5EC VA: 0x270F5EC
	public void TranslateRoot(Vector3 newRootPos, Quaternion newRootRot) { }

	// RVA: 0x2713BC8 Offset: 0x2713BC8 VA: 0x2713BC8
	public void RotateTo(IKSolverVR.VirtualBone bone, Quaternion rotation, float weight = 1) { }

	// RVA: 0x2714914 Offset: 0x2714914 VA: 0x2714914
	public void Visualize(Color color) { }

	// RVA: 0x2714A58 Offset: 0x2714A58 VA: 0x2714A58
	public void Visualize() { }

	// RVA: 0x2714120 Offset: 0x2714120 VA: 0x2714120
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
