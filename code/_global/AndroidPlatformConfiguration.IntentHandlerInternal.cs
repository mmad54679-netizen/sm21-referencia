// namespace: (global)
// kind: class
// source: dump.cs lines 561291-561308

private sealed class AndroidPlatformConfiguration.IntentHandlerInternal : MulticastDelegate // TypeDefIndex: 11199
{
	// Methods

	// RVA: 0x1DD2F7C Offset: 0x1DD2F7C VA: 0x1DD2F7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DD2F8C Offset: 0x1DD2F8C VA: 0x1DD2F8C Slot: 12
	public virtual void Invoke(IntPtr intent, IntPtr userData) { }

	// RVA: 0x1DD3208 Offset: 0x1DD3208 VA: 0x1DD3208 Slot: 13
	public virtual IAsyncResult BeginInvoke(IntPtr intent, IntPtr userData, AsyncCallback callback, object object) { }

	// RVA: 0x1DD32A8 Offset: 0x1DD32A8 VA: 0x1DD32A8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
