// namespace: GooglePlayGames.BasicApi.Multiplayer
// kind: interface
// source: dump.cs lines 570246-570305

public interface IRealTimeMultiplayerClient // TypeDefIndex: 11513
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void ShowWaitingRoomUI();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void GetAllInvitations(Action<Invitation[]> callback);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void AcceptFromInbox(RealTimeMultiplayerListener listener);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void SendMessageToAll(bool reliable, byte[] data);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void SendMessageToAll(bool reliable, byte[] data, int offset, int length);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void SendMessage(bool reliable, string participantId, byte[] data);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract List<Participant> GetConnectedParticipants();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract Participant GetSelf();

	// RVA: -1 Offset: -1 Slot: 13
	public abstract Participant GetParticipant(string participantId);

	// RVA: -1 Offset: -1 Slot: 14
	public abstract Invitation GetInvitation();

	// RVA: -1 Offset: -1 Slot: 15
	public abstract void LeaveRoom();

	// RVA: -1 Offset: -1 Slot: 16
	public abstract bool IsRoomConnected();

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void DeclineInvitation(string invitationId);
}

// Namespace: GooglePlayGames.BasicApi.Multiplayer
