// namespace: (global)
// kind: class
// source: dump.cs lines 306195-306212

public sealed class WorldAnchor.OnTrackingChangedDelegate : MulticastDelegate // TypeDefIndex: 4922
{
	// Methods

	// RVA: 0x2BCEF3C Offset: 0x2BCEF3C VA: 0x2BCEF3C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BCEB14 Offset: 0x2BCEB14 VA: 0x2BCEB14 Slot: 12
	public virtual void Invoke(WorldAnchor worldAnchor, bool located) { }

	// RVA: 0x2BCEF4C Offset: 0x2BCEF4C VA: 0x2BCEF4C Slot: 13
	public virtual IAsyncResult BeginInvoke(WorldAnchor worldAnchor, bool located, AsyncCallback callback, object object) { }

	// RVA: 0x2BCEFEC Offset: 0x2BCEFEC VA: 0x2BCEFEC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
