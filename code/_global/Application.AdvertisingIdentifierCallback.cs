// namespace: (global)
// kind: class
// source: dump.cs lines 265020-265037

public sealed class Application.AdvertisingIdentifierCallback : MulticastDelegate // TypeDefIndex: 3823
{
	// Methods

	// RVA: 0x2307A74 Offset: 0x2307A74 VA: 0x2307A74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2307A84 Offset: 0x2307A84 VA: 0x2307A84 Slot: 12
	public virtual void Invoke(string advertisingId, bool trackingEnabled, string errorMsg) { }

	// RVA: 0x2307ED4 Offset: 0x2307ED4 VA: 0x2307ED4 Slot: 13
	public virtual IAsyncResult BeginInvoke(string advertisingId, bool trackingEnabled, string errorMsg, AsyncCallback callback, object object) { }

	// RVA: 0x2307F78 Offset: 0x2307F78 VA: 0x2307F78 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
