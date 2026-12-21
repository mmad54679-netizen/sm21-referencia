// namespace: (global)
// kind: class
// source: dump.cs lines 365509-365543

internal class FirebaseMessaging.Listener : IDisposable // TypeDefIndex: 6440
{
	// Fields
	private FirebaseMessaging.Listener.MessageReceivedDelegate messageReceivedDelegate; // 0x10
	private FirebaseMessaging.Listener.TokenReceivedDelegate tokenReceivedDelegate; // 0x18
	private FirebaseApp app; // 0x20
	private static FirebaseMessaging.Listener listener; // 0x0

	// Methods

	// RVA: 0x2B8C2F4 Offset: 0x2B8C2F4 VA: 0x2B8C2F4
	private void .ctor() { }

	// RVA: 0x2B8B2A0 Offset: 0x2B8B2A0 VA: 0x2B8B2A0
	internal static FirebaseMessaging.Listener Create() { }

	// RVA: 0x2B8B904 Offset: 0x2B8B904 VA: 0x2B8B904
	internal static void Destroy() { }

	// RVA: 0x2B8C540 Offset: 0x2B8C540 VA: 0x2B8C540 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B8C410 Offset: 0x2B8C410 VA: 0x2B8C410 Slot: 4
	public void Dispose() { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FC2C Offset: 0xE0FC2C VA: 0xE0FC2C
	// RVA: 0x2B8C1A8 Offset: 0x2B8C1A8 VA: 0x2B8C1A8
	private static int MessageReceivedDelegateMethod(IntPtr message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0FC90 Offset: 0xE0FC90 VA: 0xE0FC90
	// RVA: 0x2B8C258 Offset: 0x2B8C258 VA: 0x2B8C258
	private static void TokenReceivedDelegateMethod(string token) { }
}

// Namespace: 
