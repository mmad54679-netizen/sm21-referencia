// namespace: (global)
// kind: class
// source: dump.cs lines 559486-559527

private class NativeRealtimeMultiplayerClient.ConnectingState : NativeRealtimeMultiplayerClient.MessagingEnabledState // TypeDefIndex: 11120
{
	// Fields
	private const float InitialPercentComplete = 20;
	private static readonly HashSet<Types.ParticipantStatus> FailedStatuses; // 0x0
	private HashSet<string> mConnectedParticipants; // 0x30
	private float mPercentComplete; // 0x38
	private float mPercentPerParticipant; // 0x3C

	// Methods

	// RVA: 0x2219A04 Offset: 0x2219A04 VA: 0x2219A04
	internal void .ctor(NativeRealTimeRoom room, NativeRealtimeMultiplayerClient.RoomSession session) { }

	// RVA: 0x2219AB8 Offset: 0x2219AB8 VA: 0x2219AB8 Slot: 8
	internal override void OnStateEntered() { }

	// RVA: 0x2219BB0 Offset: 0x2219BB0 VA: 0x2219BB0 Slot: 20
	internal override void HandleConnectedSetChanged(NativeRealTimeRoom room) { }

	// RVA: 0x221A348 Offset: 0x221A348 VA: 0x221A348 Slot: 21
	internal override void HandleParticipantStatusChanged(NativeRealTimeRoom room, MultiplayerParticipant participant) { }

	// RVA: 0x221A530 Offset: 0x221A530 VA: 0x221A530 Slot: 6
	internal override void LeaveRoom() { }

	// RVA: 0x221A5E0 Offset: 0x221A5E0 VA: 0x221A5E0 Slot: 7
	internal override void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting) { }

	// RVA: 0x221A6A8 Offset: 0x221A6A8 VA: 0x221A6A8
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69C68 Offset: 0xE69C68 VA: 0xE69C68
	// RVA: 0x221A74C Offset: 0x221A74C VA: 0x221A74C
	private void <LeaveRoom>b__9_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69C78 Offset: 0xE69C78 VA: 0xE69C78
	// RVA: 0x221A774 Offset: 0x221A774 VA: 0x221A774
	private void <ShowWaitingRoomUI>b__10_0(RealtimeManager.WaitingRoomUIResponse response) { }
}

// Namespace: 
