// namespace: (global)
// kind: class
// source: dump.cs lines 559174-559211

private class NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener // TypeDefIndex: 11108
{
	// Fields
	private readonly RealTimeMultiplayerListener mListener; // 0x10

	// Methods

	// RVA: 0x221B644 Offset: 0x221B644 VA: 0x221B644
	internal void .ctor(RealTimeMultiplayerListener listener) { }

	// RVA: 0x2219AE4 Offset: 0x2219AE4 VA: 0x2219AE4
	public void RoomSetupProgress(float percent) { }

	// RVA: 0x22185F4 Offset: 0x22185F4 VA: 0x22185F4
	public void RoomConnected(bool success) { }

	// RVA: 0x2219690 Offset: 0x2219690 VA: 0x2219690
	public void LeftRoom() { }

	// RVA: 0x221942C Offset: 0x221942C VA: 0x221942C
	public void PeersConnected(string[] participantIds) { }

	// RVA: 0x22194F4 Offset: 0x22194F4 VA: 0x22194F4
	public void PeersDisconnected(string[] participantIds) { }

	// RVA: 0x221B470 Offset: 0x221B470 VA: 0x221B470
	public void RealTimeMessageReceived(bool isReliable, string senderId, byte[] data) { }

	// RVA: 0x221A468 Offset: 0x221A468 VA: 0x221A468
	public void ParticipantLeft(Participant participant) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69C58 Offset: 0xE69C58 VA: 0xE69C58
	// RVA: 0x221B6E4 Offset: 0x221B6E4 VA: 0x221B6E4
	private void <LeftRoom>b__4_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D568 Offset: 0xE3D568 VA: 0xE3D568
