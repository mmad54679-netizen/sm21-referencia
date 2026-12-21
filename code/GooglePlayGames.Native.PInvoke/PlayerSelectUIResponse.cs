// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563847-563880

internal class PlayerSelectUIResponse : BaseReferenceHolder, IEnumerable<string>, IEnumerable // TypeDefIndex: 11270
{
	// Methods

	// RVA: 0x1CDB7C8 Offset: 0x1CDB7C8 VA: 0x1CDB7C8
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CDB840 Offset: 0x1CDB840 VA: 0x1CDB840
	internal CommonErrorStatus.UIStatus Status() { }

	// RVA: 0x1CDB85C Offset: 0x1CDB85C VA: 0x1CDB85C
	private string PlayerIdAtIndex(UIntPtr index) { }

	// RVA: 0x1CDB928 Offset: 0x1CDB928 VA: 0x1CDB928 Slot: 6
	public IEnumerator<string> GetEnumerator() { }

	// RVA: 0x1CDB9F4 Offset: 0x1CDB9F4 VA: 0x1CDB9F4 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1CDB9F8 Offset: 0x1CDB9F8 VA: 0x1CDB9F8
	internal uint MinimumAutomatchingPlayers() { }

	// RVA: 0x1CDBA14 Offset: 0x1CDBA14 VA: 0x1CDBA14
	internal uint MaximumAutomatchingPlayers() { }

	// RVA: 0x1CDBA30 Offset: 0x1CDBA30 VA: 0x1CDBA30 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CDBA40 Offset: 0x1CDBA40 VA: 0x1CDBA40
	internal static PlayerSelectUIResponse FromPointer(IntPtr pointer) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D238 Offset: 0xE3D238 VA: 0xE3D238
