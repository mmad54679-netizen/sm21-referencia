// namespace: (global)
// kind: class
// source: dump.cs lines 559036-559065

private class NativeRealtimeMultiplayerClient.NoopListener : RealTimeMultiplayerListener // TypeDefIndex: 11106
{
	// Methods

	// RVA: 0x221B628 Offset: 0x221B628 VA: 0x221B628 Slot: 4
	public void OnRoomSetupProgress(float percent) { }

	// RVA: 0x221B62C Offset: 0x221B62C VA: 0x221B62C Slot: 5
	public void OnRoomConnected(bool success) { }

	// RVA: 0x221B630 Offset: 0x221B630 VA: 0x221B630 Slot: 6
	public void OnLeftRoom() { }

	// RVA: 0x221B634 Offset: 0x221B634 VA: 0x221B634 Slot: 7
	public void OnParticipantLeft(Participant participant) { }

	// RVA: 0x221B638 Offset: 0x221B638 VA: 0x221B638 Slot: 8
	public void OnPeersConnected(string[] participantIds) { }

	// RVA: 0x221B63C Offset: 0x221B63C VA: 0x221B63C Slot: 9
	public void OnPeersDisconnected(string[] participantIds) { }

	// RVA: 0x221B640 Offset: 0x221B640 VA: 0x221B640 Slot: 10
	public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data) { }

	// RVA: 0x22148BC Offset: 0x22148BC VA: 0x22148BC
	public void .ctor() { }
}

// Namespace: 
