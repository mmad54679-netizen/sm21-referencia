// namespace: (global)
// kind: class
// source: dump.cs lines 559635-559658

private class NativeRealtimeMultiplayerClient.LeavingRoom : NativeRealtimeMultiplayerClient.State // TypeDefIndex: 11125
{
	// Fields
	private readonly NativeRealtimeMultiplayerClient.RoomSession mSession; // 0x10
	private readonly NativeRealTimeRoom mRoomToLeave; // 0x18
	private readonly Action mLeavingCompleteCallback; // 0x20

	// Methods

	// RVA: 0x22186C4 Offset: 0x22186C4 VA: 0x22186C4
	internal void .ctor(NativeRealtimeMultiplayerClient.RoomSession session, NativeRealTimeRoom room, Action leavingCompleteCallback) { }

	// RVA: 0x221AAB8 Offset: 0x221AAB8 VA: 0x221AAB8 Slot: 5
	internal override bool IsActive() { }

	// RVA: 0x221AAC0 Offset: 0x221AAC0 VA: 0x221AAC0 Slot: 8
	internal override void OnStateEntered() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69C98 Offset: 0xE69C98 VA: 0xE69C98
	// RVA: 0x221AB64 Offset: 0x221AB64 VA: 0x221AB64
	private void <OnStateEntered>b__5_0(CommonErrorStatus.ResponseStatus status) { }
}

// Namespace: 
