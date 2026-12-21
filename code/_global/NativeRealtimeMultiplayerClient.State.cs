// namespace: (global)
// kind: class
// source: dump.cs lines 559315-559368

internal abstract class NativeRealtimeMultiplayerClient.State // TypeDefIndex: 11115
{
	// Methods

	// RVA: 0x1DC7938 Offset: 0x1DC7938 VA: 0x1DC7938 Slot: 4
	internal virtual void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response) { }

	// RVA: 0x1DC79DC Offset: 0x1DC79DC VA: 0x1DC79DC Slot: 5
	internal virtual bool IsActive() { }

	// RVA: 0x1DC7A88 Offset: 0x1DC7A88 VA: 0x1DC7A88 Slot: 6
	internal virtual void LeaveRoom() { }

	// RVA: 0x1DC7B2C Offset: 0x1DC7B2C VA: 0x1DC7B2C Slot: 7
	internal virtual void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting) { }

	// RVA: 0x1DC7BD0 Offset: 0x1DC7BD0 VA: 0x1DC7BD0 Slot: 8
	internal virtual void OnStateEntered() { }

	// RVA: 0x1DC7C74 Offset: 0x1DC7C74 VA: 0x1DC7C74 Slot: 9
	internal virtual void OnRoomStatusChanged(NativeRealTimeRoom room) { }

	// RVA: 0x1DC7D18 Offset: 0x1DC7D18 VA: 0x1DC7D18 Slot: 10
	internal virtual void OnConnectedSetChanged(NativeRealTimeRoom room) { }

	// RVA: 0x1DC7DBC Offset: 0x1DC7DBC VA: 0x1DC7DBC Slot: 11
	internal virtual void OnParticipantStatusChanged(NativeRealTimeRoom room, MultiplayerParticipant participant) { }

	// RVA: 0x1DC7E60 Offset: 0x1DC7E60 VA: 0x1DC7E60 Slot: 12
	internal virtual void OnDataReceived(NativeRealTimeRoom room, MultiplayerParticipant sender, byte[] data, bool isReliable) { }

	// RVA: 0x1DC7F04 Offset: 0x1DC7F04 VA: 0x1DC7F04 Slot: 13
	internal virtual void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable) { }

	// RVA: 0x1DC7FA8 Offset: 0x1DC7FA8 VA: 0x1DC7FA8 Slot: 14
	internal virtual void SendToAll(byte[] data, int offset, int length, bool isReliable) { }

	// RVA: 0x1DC804C Offset: 0x1DC804C VA: 0x1DC804C Slot: 15
	internal virtual List<Participant> GetConnectedParticipants() { }

	// RVA: 0x1DC811C Offset: 0x1DC811C VA: 0x1DC811C Slot: 16
	internal virtual Participant GetSelf() { }

	// RVA: 0x1DC81C8 Offset: 0x1DC81C8 VA: 0x1DC81C8 Slot: 17
	internal virtual Participant GetParticipant(string participantId) { }

	// RVA: 0x1DC8274 Offset: 0x1DC8274 VA: 0x1DC8274 Slot: 18
	internal virtual bool IsRoomConnected() { }

	// RVA: 0x1DC7900 Offset: 0x1DC7900 VA: 0x1DC7900
	protected void .ctor() { }
}

// Namespace: 
