// namespace: (global)
// kind: class
// source: dump.cs lines 562052-562069

internal sealed class GameServicesBuilder.AuthStartedCallback : MulticastDelegate // TypeDefIndex: 11219
{
	// Methods

	// RVA: 0x1DD6578 Offset: 0x1DD6578 VA: 0x1DD6578
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DD5DC4 Offset: 0x1DD5DC4 VA: 0x1DD5DC4 Slot: 12
	public virtual void Invoke(Types.AuthOperation operation) { }

	// RVA: 0x1DD6588 Offset: 0x1DD6588 VA: 0x1DD6588 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.AuthOperation operation, AsyncCallback callback, object object) { }

	// RVA: 0x1DD6614 Offset: 0x1DD6614 VA: 0x1DD6614 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
