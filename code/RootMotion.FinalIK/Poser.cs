// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431167-431210

public abstract class Poser : SolverManager // TypeDefIndex: 8025
{
	// Fields
	public Transform poseRoot; // 0x38
	[RangeAttribute] // RVA: 0xE2F780 Offset: 0xE2F780 VA: 0xE2F780
	public float weight; // 0x40
	[RangeAttribute] // RVA: 0xE2F798 Offset: 0xE2F798 VA: 0xE2F798
	public float localRotationWeight; // 0x44
	[RangeAttribute] // RVA: 0xE2F7B0 Offset: 0xE2F7B0 VA: 0xE2F7B0
	public float localPositionWeight; // 0x48
	private bool initiated; // 0x4C

	// Methods

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void AutoMapping();

	// RVA: 0x1F34194 Offset: 0x1F34194 VA: 0x1F34194
	public void UpdateManual() { }

	// RVA: -1 Offset: -1 Slot: 8
	protected abstract void InitiatePoser();

	// RVA: -1 Offset: -1 Slot: 9
	protected abstract void UpdatePoser();

	// RVA: -1 Offset: -1 Slot: 10
	protected abstract void FixPoserTransforms();

	// RVA: 0x1F341A0 Offset: 0x1F341A0 VA: 0x1F341A0 Slot: 5
	protected override void UpdateSolver() { }

	// RVA: 0x1F341F4 Offset: 0x1F341F4 VA: 0x1F341F4 Slot: 4
	protected override void InitiateSolver() { }

	// RVA: 0x1F34230 Offset: 0x1F34230 VA: 0x1F34230 Slot: 6
	protected override void FixTransforms() { }

	// RVA: 0x1F34248 Offset: 0x1F34248 VA: 0x1F34248
	protected void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[RequireComponent] // RVA: 0xE2B780 Offset: 0xE2B780 VA: 0xE2B780
