// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 563897-563960

internal class RealTimeEventListenerHelper : BaseReferenceHolder // TypeDefIndex: 11272
{
	// Methods

	// RVA: 0x1CDC1A0 Offset: 0x1CDC1A0 VA: 0x1CDC1A0
	internal void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1CDC218 Offset: 0x1CDC218 VA: 0x1CDC218 Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	// RVA: 0x1CDC228 Offset: 0x1CDC228 VA: 0x1CDC228
	internal RealTimeEventListenerHelper SetOnRoomStatusChangedCallback(Action<NativeRealTimeRoom> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63E8C Offset: 0xE63E8C VA: 0xE63E8C
	// RVA: 0x1CDBB24 Offset: 0x1CDBB24 VA: 0x1CDBB24
	internal static void InternalOnRoomStatusChangedCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDC3A4 Offset: 0x1CDC3A4 VA: 0x1CDC3A4
	internal RealTimeEventListenerHelper SetOnRoomConnectedSetChangedCallback(Action<NativeRealTimeRoom> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63EF0 Offset: 0xE63EF0 VA: 0xE63EF0
	// RVA: 0x1CDBBAC Offset: 0x1CDBBAC VA: 0x1CDBBAC
	internal static void InternalOnRoomConnectedSetChangedCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CDC45C Offset: 0x1CDC45C VA: 0x1CDC45C
	internal RealTimeEventListenerHelper SetOnP2PConnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63F54 Offset: 0xE63F54 VA: 0xE63F54
	// RVA: 0x1CDBC34 Offset: 0x1CDBC34 VA: 0x1CDBC34
	internal static void InternalOnP2PConnectedCallback(IntPtr room, IntPtr participant, IntPtr data) { }

	// RVA: 0x1CDC8C4 Offset: 0x1CDC8C4 VA: 0x1CDC8C4
	internal RealTimeEventListenerHelper SetOnP2PDisconnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63FB8 Offset: 0xE63FB8 VA: 0xE63FB8
	// RVA: 0x1CDBC9C Offset: 0x1CDBC9C VA: 0x1CDBC9C
	internal static void InternalOnP2PDisconnectedCallback(IntPtr room, IntPtr participant, IntPtr data) { }

	// RVA: 0x1CDC9A0 Offset: 0x1CDC9A0 VA: 0x1CDC9A0
	internal RealTimeEventListenerHelper SetOnParticipantStatusChangedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE6401C Offset: 0xE6401C VA: 0xE6401C
	// RVA: 0x1CDBD04 Offset: 0x1CDBD04 VA: 0x1CDBD04
	internal static void InternalOnParticipantStatusChangedCallback(IntPtr room, IntPtr participant, IntPtr data) { }

	// RVA: 0x1CDC538 Offset: 0x1CDC538 VA: 0x1CDC538
	internal static void PerformRoomAndParticipantCallback(string callbackName, IntPtr room, IntPtr participant, IntPtr data) { }

	// RVA: 0x1CDCA7C Offset: 0x1CDCA7C VA: 0x1CDCA7C
	internal RealTimeEventListenerHelper SetOnDataReceivedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64080 Offset: 0xE64080 VA: 0xE64080
	// RVA: 0x1CDBD6C Offset: 0x1CDBD6C VA: 0x1CDBD6C
	internal static void InternalOnDataReceived(IntPtr room, IntPtr participant, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData) { }

	// RVA: 0x1CDC2E0 Offset: 0x1CDC2E0 VA: 0x1CDC2E0
	private static IntPtr ToCallbackPointer(Action<NativeRealTimeRoom> callback) { }

	// RVA: 0x1CDCBDC Offset: 0x1CDCBDC VA: 0x1CDCBDC
	internal static RealTimeEventListenerHelper Create() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D248 Offset: 0xE3D248 VA: 0xE3D248
