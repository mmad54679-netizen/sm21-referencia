// namespace: System.Net.Security
// kind: class
// source: dump.cs lines 224742-224767

public abstract class AuthenticatedStream : Stream // TypeDefIndex: 2970
{
	// Fields
	private Stream _InnerStream; // 0x28
	private bool _LeaveStreamOpen; // 0x30

	// Properties
	protected Stream InnerStream { get; }
	public abstract bool IsAuthenticated { get; }

	// Methods

	// RVA: 0x1DE5A98 Offset: 0x1DE5A98 VA: 0x1DE5A98
	protected void .ctor(Stream innerStream, bool leaveInnerStreamOpen) { }

	// RVA: 0x1DE5C3C Offset: 0x1DE5C3C VA: 0x1DE5C3C
	protected Stream get_InnerStream() { }

	// RVA: 0x1DE5C44 Offset: 0x1DE5C44 VA: 0x1DE5C44 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: -1 Offset: -1 Slot: 32
	public abstract bool get_IsAuthenticated();
}

// Namespace: System.Net.Security
