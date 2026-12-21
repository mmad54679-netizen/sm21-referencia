// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: interface
// source: dump.cs lines 570574-570600

public interface RealTimeMultiplayerListener // TypeDefIndex: 11523
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnRoomSetupProgress(float percent);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnRoomConnected(bool success);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnLeftRoom();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnParticipantLeft(Participant participant);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void OnPeersConnected(string[] participantIds);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void OnPeersDisconnected(string[] participantIds);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
}

// Namespace: GooglePlayGames.BasicApi.Multiplayer
