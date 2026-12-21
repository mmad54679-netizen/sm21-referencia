// namespace: (global)
// kind: class
// source: dump.cs lines 564274-564310

internal class SnapshotManager.OpenResponse : BaseReferenceHolder // TypeDefIndex: 11283
{
	// Methods

	// RVA: 0x1CE0068 Offset: 0x1CE0068 VA: 0x1CE0068
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CE00E0 Offset: 0x1CE00E0 VA: 0x1CE00E0
	internal bool RequestSucceeded() { }

	// RVA: 0x1CE0108 Offset: 0x1CE0108 VA: 0x1CE0108
	internal CommonErrorStatus.SnapshotOpenStatus ResponseStatus() { }

	// RVA: 0x1CE0124 Offset: 0x1CE0124 VA: 0x1CE0124
	internal string ConflictId() { }

	// RVA: 0x1CE020C Offset: 0x1CE020C VA: 0x1CE020C
	internal NativeSnapshotMetadata Data() { }

	// RVA: 0x1CE02E4 Offset: 0x1CE02E4 VA: 0x1CE02E4
	internal NativeSnapshotMetadata ConflictOriginal() { }

	// RVA: 0x1CE03BC Offset: 0x1CE03BC VA: 0x1CE03BC
	internal NativeSnapshotMetadata ConflictUnmerged() { }

	// RVA: 0x1CE0494 Offset: 0x1CE0494 VA: 0x1CE0494 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CE04A4 Offset: 0x1CE04A4 VA: 0x1CE04A4
	internal static SnapshotManager.OpenResponse FromPointer(IntPtr pointer) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69DD8 Offset: 0xE69DD8 VA: 0xE69DD8
	// RVA: 0x1CE0540 Offset: 0x1CE0540 VA: 0x1CE0540
	private UIntPtr <ConflictId>b__3_0(byte[] out_string, UIntPtr out_size) { }
}

// Namespace: 
