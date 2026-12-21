// namespace: (global)
// kind: class
// source: dump.cs lines 566169-566186

internal sealed class NearbyConnectionsBuilder.OnInitializationFinishedCallback : MulticastDelegate // TypeDefIndex: 11360
{
	// Methods

	// RVA: 0x28862B4 Offset: 0x28862B4 VA: 0x28862B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x28862C4 Offset: 0x28862C4 VA: 0x28862C4 Slot: 12
	public virtual void Invoke(NearbyConnectionsStatus.InitializationStatus arg0, IntPtr arg1) { }

	// RVA: 0x2886554 Offset: 0x2886554 VA: 0x2886554 Slot: 13
	public virtual IAsyncResult BeginInvoke(NearbyConnectionsStatus.InitializationStatus arg0, IntPtr arg1, AsyncCallback callback, object object) { }

	// RVA: 0x2886600 Offset: 0x2886600 VA: 0x2886600 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
