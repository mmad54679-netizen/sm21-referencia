// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 562660-562685

internal class NativeMessageListenerHelper : BaseReferenceHolder // TypeDefIndex: 11237
{
	// Methods

	// RVA: 0x1DDB0D0 Offset: 0x1DDB0D0 VA: 0x1DDB0D0
	internal void .ctor() { }

	// RVA: 0x1DDB148 Offset: 0x1DDB148 VA: 0x1DDB148 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1DDB158 Offset: 0x1DDB158 VA: 0x1DDB158
	internal void SetOnMessageReceivedCallback(NativeMessageListenerHelper.OnMessageReceived callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63984 Offset: 0xE63984 VA: 0xE63984
	// RVA: 0x1DDADB4 Offset: 0x1DDADB4 VA: 0x1DDADB4
	private static void InternalOnMessageReceivedCallback(long id, string name, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData) { }

	// RVA: 0x1DDB4D0 Offset: 0x1DDB4D0 VA: 0x1DDB4D0
	internal void SetOnDisconnectedCallback(Action<long, string> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE639E8 Offset: 0xE639E8 VA: 0xE639E8
	// RVA: 0x1DDAF6C Offset: 0x1DDAF6C VA: 0x1DDAF6C
	private static void InternalOnDisconnectedCallback(long id, string lostEndpointId, IntPtr userData) { }
}

// Namespace: 
