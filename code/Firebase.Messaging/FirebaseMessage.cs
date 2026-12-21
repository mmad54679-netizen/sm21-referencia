// namespace: Firebase.Messaging
// kind: class
// source: dump.cs lines 365868-365924

public sealed class FirebaseMessage : IDisposable // TypeDefIndex: 6453
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	private static DateTime UnixEpochUtc; // 0x0

	// Properties
	public FirebaseNotification Notification { get; }
	public byte[] RawData { get; }
	public string From { get; }
	public IDictionary<string, string> Data { get; }
	internal CharVector RawDataInternal { get; }
	public string MessageType { get; }
	public string Error { get; }
	public string ErrorDescription { get; }

	// Methods

	// RVA: 0x2B8A558 Offset: 0x2B8A558 VA: 0x2B8A558
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2B8A5BC Offset: 0x2B8A5BC VA: 0x2B8A5BC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B8A624 Offset: 0x2B8A624 VA: 0x2B8A624 Slot: 4
	public void Dispose() { }

	// RVA: 0x2B8A814 Offset: 0x2B8A814 VA: 0x2B8A814
	public FirebaseNotification get_Notification() { }

	// RVA: 0x2B8A9B4 Offset: 0x2B8A9B4 VA: 0x2B8A9B4
	public byte[] get_RawData() { }

	// RVA: 0x2B8AB18 Offset: 0x2B8AB18 VA: 0x2B8AB18
	public string get_From() { }

	// RVA: 0x2B8AC4C Offset: 0x2B8AC4C VA: 0x2B8AC4C
	public IDictionary<string, string> get_Data() { }

	// RVA: 0x2B8AA44 Offset: 0x2B8AA44 VA: 0x2B8AA44
	internal CharVector get_RawDataInternal() { }

	// RVA: 0x2B8AE20 Offset: 0x2B8AE20 VA: 0x2B8AE20
	public string get_MessageType() { }

	// RVA: 0x2B8AF54 Offset: 0x2B8AF54 VA: 0x2B8AF54
	public string get_Error() { }

	// RVA: 0x2B8B088 Offset: 0x2B8B088 VA: 0x2B8B088
	public string get_ErrorDescription() { }

	// RVA: 0x2B8B1BC Offset: 0x2B8B1BC VA: 0x2B8B1BC
	private static void .cctor() { }
}

// Namespace: Firebase.Messaging
