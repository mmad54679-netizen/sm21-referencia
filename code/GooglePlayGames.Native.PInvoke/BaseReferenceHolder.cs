// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561309-561351

internal abstract class BaseReferenceHolder : IDisposable // TypeDefIndex: 11200
{
	// Fields
	private static Dictionary<HandleRef, BaseReferenceHolder> _refs; // 0x0
	private HandleRef mSelfPointer; // 0x10

	// Methods

	// RVA: 0x1DD32B4 Offset: 0x1DD32B4 VA: 0x1DD32B4
	protected bool IsDisposed() { }

	// RVA: 0x1DD2814 Offset: 0x1DD2814 VA: 0x1DD2814
	protected HandleRef SelfPtr() { }

	// RVA: 0x1DD2754 Offset: 0x1DD2754 VA: 0x1DD2754
	public void .ctor(IntPtr pointer) { }

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void CallDispose(HandleRef selfPointer);

	// RVA: 0x1DD3324 Offset: 0x1DD3324 VA: 0x1DD3324 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1DCF578 Offset: 0x1DCF578 VA: 0x1DCF578 Slot: 4
	public void Dispose() { }

	// RVA: 0x1DD34BC Offset: 0x1DD34BC VA: 0x1DD34BC
	internal IntPtr AsPointer() { }

	// RVA: 0x1DD3390 Offset: 0x1DD3390 VA: 0x1DD3390
	private void Dispose(bool fromFinalizer) { }

	// RVA: 0x1DCC2CC Offset: 0x1DCC2CC VA: 0x1DCC2CC
	internal void ReferToMe() { }

	// RVA: 0x1DCE5A0 Offset: 0x1DCE5A0 VA: 0x1DCE5A0
	internal void ForgetMe() { }

	// RVA: 0x1DD34D4 Offset: 0x1DD34D4 VA: 0x1DD34D4
	private static void .cctor() { }
}

// Namespace: GooglePlayGames.Native.PInvoke
