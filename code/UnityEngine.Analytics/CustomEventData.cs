// namespace: UnityEngine.Analytics
// kind: class
// source: dump.cs lines 305885-305936

internal class CustomEventData : IDisposable // TypeDefIndex: 4911
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Methods

	// RVA: 0x2BC5A5C Offset: 0x2BC5A5C VA: 0x2BC5A5C
	public void .ctor(string name) { }

	// RVA: 0x2BC7288 Offset: 0x2BC7288 VA: 0x2BC7288 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2BC72F0 Offset: 0x2BC72F0 VA: 0x2BC72F0
	private void Destroy() { }

	// RVA: 0x2BC691C Offset: 0x2BC691C VA: 0x2BC691C Slot: 4
	public void Dispose() { }

	// RVA: 0x2BC7238 Offset: 0x2BC7238 VA: 0x2BC7238
	internal static IntPtr Internal_Create(CustomEventData ced, string name) { }

	[ThreadSafeAttribute] // RVA: 0xDEE270 Offset: 0xDEE270 VA: 0xDEE270
	// RVA: 0x2BC737C Offset: 0x2BC737C VA: 0x2BC737C
	internal static void Internal_Destroy(IntPtr ptr) { }

	// RVA: 0x2BC73BC Offset: 0x2BC73BC VA: 0x2BC73BC
	public bool AddString(string key, string value) { }

	// RVA: 0x2BC7414 Offset: 0x2BC7414 VA: 0x2BC7414
	public bool AddInt32(string key, int value) { }

	// RVA: 0x2BC746C Offset: 0x2BC746C VA: 0x2BC746C
	public bool AddUInt32(string key, uint value) { }

	// RVA: 0x2BC74C4 Offset: 0x2BC74C4 VA: 0x2BC74C4
	public bool AddInt64(string key, long value) { }

	// RVA: 0x2BC751C Offset: 0x2BC751C VA: 0x2BC751C
	public bool AddUInt64(string key, ulong value) { }

	// RVA: 0x2BC7574 Offset: 0x2BC7574 VA: 0x2BC7574
	public bool AddBool(string key, bool value) { }

	// RVA: 0x2BC75CC Offset: 0x2BC75CC VA: 0x2BC75CC
	public bool AddDouble(string key, double value) { }

	// RVA: 0x2BC5ABC Offset: 0x2BC5ABC VA: 0x2BC5ABC
	public bool AddDictionary(IDictionary<string, object> eventData) { }
}

// Namespace: 
