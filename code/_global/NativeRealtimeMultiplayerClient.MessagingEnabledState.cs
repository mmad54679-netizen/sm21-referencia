// namespace: (global)
// kind: class
// source: dump.cs lines 559369-559418

private abstract class NativeRealtimeMultiplayerClient.MessagingEnabledState : NativeRealtimeMultiplayerClient.State // TypeDefIndex: 11116
{
	// Fields
	protected readonly NativeRealtimeMultiplayerClient.RoomSession mSession; // 0x10
	protected NativeRealTimeRoom mRoom; // 0x18
	protected Dictionary<string, MultiplayerParticipant> mNativeParticipants; // 0x20
	protected Dictionary<string, Participant> mParticipants; // 0x28

	// Methods

	// RVA: 0x22187AC Offset: 0x22187AC VA: 0x22187AC
	internal void .ctor(NativeRealtimeMultiplayerClient.RoomSession session, NativeRealTimeRoom room) { }

	// RVA: 0x221ABEC Offset: 0x221ABEC VA: 0x221ABEC
	internal void UpdateCurrentRoom(NativeRealTimeRoom room) { }

	// RVA: 0x221AEA0 Offset: 0x221AEA0 VA: 0x221AEA0 Slot: 9
	internal sealed override void OnRoomStatusChanged(NativeRealTimeRoom room) { }

	// RVA: 0x221AED8 Offset: 0x221AED8 VA: 0x221AED8 Slot: 19
	internal virtual void HandleRoomStatusChanged(NativeRealTimeRoom room) { }

	// RVA: 0x221AEDC Offset: 0x221AEDC VA: 0x221AEDC Slot: 10
	internal sealed override void OnConnectedSetChanged(NativeRealTimeRoom room) { }

	// RVA: 0x221AF14 Offset: 0x221AF14 VA: 0x221AF14 Slot: 20
	internal virtual void HandleConnectedSetChanged(NativeRealTimeRoom room) { }

	// RVA: 0x221AF18 Offset: 0x221AF18 VA: 0x221AF18 Slot: 11
	internal sealed override void OnParticipantStatusChanged(NativeRealTimeRoom room, MultiplayerParticipant participant) { }

	// RVA: 0x221AF50 Offset: 0x221AF50 VA: 0x221AF50 Slot: 21
	internal virtual void HandleParticipantStatusChanged(NativeRealTimeRoom room, MultiplayerParticipant participant) { }

	// RVA: 0x221AF54 Offset: 0x221AF54 VA: 0x221AF54 Slot: 15
	internal sealed override List<Participant> GetConnectedParticipants() { }

	// RVA: 0x221B098 Offset: 0x221B098 VA: 0x221B098 Slot: 13
	internal override void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable) { }

	// RVA: 0x221B28C Offset: 0x221B28C VA: 0x221B28C Slot: 14
	internal override void SendToAll(byte[] data, int offset, int length, bool isReliable) { }

	// RVA: 0x221B414 Offset: 0x221B414 VA: 0x221B414 Slot: 12
	internal override void OnDataReceived(NativeRealTimeRoom room, MultiplayerParticipant sender, byte[] data, bool isReliable) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D5C8 Offset: 0xE3D5C8 VA: 0xE3D5C8
[Serializable]
