// namespace: (global)
// kind: class
// source: dump.cs lines 562686-562703

internal sealed class NativeMessageListenerHelper.OnMessageReceived : MulticastDelegate // TypeDefIndex: 11238
{
	// Methods

	// RVA: 0x1DDB594 Offset: 0x1DDB594 VA: 0x1DDB594
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DDB21C Offset: 0x1DDB21C VA: 0x1DDB21C Slot: 12
	public virtual void Invoke(long localClientId, string remoteEndpointId, byte[] data, bool isReliable) { }

	// RVA: 0x1DDB5A4 Offset: 0x1DDB5A4 VA: 0x1DDB5A4 Slot: 13
	public virtual IAsyncResult BeginInvoke(long localClientId, string remoteEndpointId, byte[] data, bool isReliable, AsyncCallback callback, object object) { }

	// RVA: 0x1DDB668 Offset: 0x1DDB668 VA: 0x1DDB668 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.Native.PInvoke
