// namespace: GooglePlayGames.BasicApi
// kind: class
// source: dump.cs lines 569119-569136

public sealed class InvitationReceivedDelegate : MulticastDelegate // TypeDefIndex: 11481
{
	// Methods

	// RVA: 0x12D5C7C Offset: 0x12D5C7C VA: 0x12D5C7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x12D5C8C Offset: 0x12D5C8C VA: 0x12D5C8C Slot: 12
	public virtual void Invoke(Invitation invitation, bool shouldAutoAccept) { }

	// RVA: 0x12D60B4 Offset: 0x12D60B4 VA: 0x12D60B4 Slot: 13
	public virtual IAsyncResult BeginInvoke(Invitation invitation, bool shouldAutoAccept, AsyncCallback callback, object object) { }

	// RVA: 0x12D6154 Offset: 0x12D6154 VA: 0x12D6154 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.BasicApi
