// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 400144-400169

internal class EventQueue // TypeDefIndex: 7310
{
	// Fields
	private IAsyncWebUtil m_AsyncUtil; // 0x10
	private static EventQueue QueueInstance; // 0x0
	internal ProfileData Profile; // 0x18
	private string TrackingUrl; // 0x20
	private string EventUrl; // 0x28
	internal object ProfileDict; // 0x30

	// Methods

	// RVA: 0x1B9BD9C Offset: 0x1B9BD9C VA: 0x1B9BD9C
	private void .ctor(IUtil util, IAsyncWebUtil webUtil) { }

	// RVA: 0x1B9C414 Offset: 0x1B9C414 VA: 0x1B9C414
	public static EventQueue Instance(IUtil util, IAsyncWebUtil webUtil) { }

	// RVA: 0x1B9C4A8 Offset: 0x1B9C4A8 VA: 0x1B9C4A8
	internal void SetAdsUrl(string url) { }

	// RVA: 0x1B9C4B0 Offset: 0x1B9C4B0 VA: 0x1B9C4B0
	internal void SetIapUrl(string url) { }
}

// Namespace: UnityEngine.Purchasing
