// namespace: (global)
// kind: class
// source: dump.cs lines 559066-559173

private class NativeRealtimeMultiplayerClient.RoomSession // TypeDefIndex: 11107
{
	// Fields
	private readonly object mLifecycleLock; // 0x10
	private readonly NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener mListener; // 0x18
	private readonly RealtimeManager mManager; // 0x20
	private string mCurrentPlayerId; // 0x28
	private NativeRealtimeMultiplayerClient.State mState; // 0x30
	private bool mStillPreRoomCreation; // 0x38
	private Invitation mInvitation; // 0x40
	private bool mShowingUI; // 0x48
	private uint mMinPlayersToStart; // 0x4C

	// Properties
	internal bool ShowingUI { get; set; }
	internal uint MinPlayersToStart { get; set; }

	// Methods

	// RVA: 0x22148C4 Offset: 0x22148C4 VA: 0x22148C4
	internal void .ctor(RealtimeManager manager, RealTimeMultiplayerListener listener) { }

	// RVA: 0x221BE78 Offset: 0x221BE78 VA: 0x221BE78
	internal bool get_ShowingUI() { }

	// RVA: 0x2215968 Offset: 0x2215968 VA: 0x2215968
	internal void set_ShowingUI(bool value) { }

	// RVA: 0x221BE9C Offset: 0x221BE9C VA: 0x221BE9C
	internal uint get_MinPlayersToStart() { }

	// RVA: 0x221BEA4 Offset: 0x221BEA4 VA: 0x221BEA4
	internal void set_MinPlayersToStart(uint value) { }

	// RVA: 0x221BEAC Offset: 0x221BEAC VA: 0x221BEAC
	internal RealtimeManager Manager() { }

	// RVA: 0x2215140 Offset: 0x2215140 VA: 0x2215140
	internal bool IsActive() { }

	// RVA: 0x2218B20 Offset: 0x2218B20 VA: 0x2218B20
	internal string SelfPlayerId() { }

	// RVA: 0x221BEB4 Offset: 0x221BEB4 VA: 0x221BEB4
	public void SetInvitation(Invitation invitation) { }

	// RVA: 0x221BEBC Offset: 0x221BEBC VA: 0x221BEBC
	public Invitation GetInvitation() { }

	// RVA: 0x221BEC4 Offset: 0x221BEC4 VA: 0x221BEC4
	internal NativeRealtimeMultiplayerClient.OnGameThreadForwardingListener OnGameThreadListener() { }

	// RVA: 0x22185EC Offset: 0x22185EC VA: 0x22185EC
	internal void EnterState(NativeRealtimeMultiplayerClient.State handler) { }

	// RVA: 0x22149B0 Offset: 0x22149B0 VA: 0x22149B0
	internal void EnterState(NativeRealtimeMultiplayerClient.State handler, bool fireStateEnteredEvent) { }

	// RVA: 0x2215174 Offset: 0x2215174 VA: 0x2215174
	internal void LeaveRoom() { }

	// RVA: 0x2215A30 Offset: 0x2215A30 VA: 0x2215A30
	internal void ShowWaitingRoomUI() { }

	// RVA: 0x2215450 Offset: 0x2215450 VA: 0x2215450
	internal void StartRoomCreation(string currentPlayerId, Action createRoom) { }

	// RVA: 0x2218390 Offset: 0x2218390 VA: 0x2218390
	internal void OnRoomStatusChanged(NativeRealTimeRoom room) { }

	// RVA: 0x22182C8 Offset: 0x22182C8 VA: 0x22182C8
	internal void OnConnectedSetChanged(NativeRealTimeRoom room) { }

	// RVA: 0x22181F0 Offset: 0x22181F0 VA: 0x22181F0
	internal void OnParticipantStatusChanged(NativeRealTimeRoom room, MultiplayerParticipant participant) { }

	// RVA: 0x22171B0 Offset: 0x22171B0 VA: 0x22171B0
	internal void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response) { }

	// RVA: 0x2218174 Offset: 0x2218174 VA: 0x2218174
	internal void OnDataReceived(NativeRealTimeRoom room, MultiplayerParticipant sender, byte[] data, bool isReliable) { }

	// RVA: 0x2215FE4 Offset: 0x2215FE4 VA: 0x2215FE4
	internal void SendMessageToAll(bool reliable, byte[] data) { }

	// RVA: 0x2216060 Offset: 0x2216060 VA: 0x2216060
	internal void SendMessageToAll(bool reliable, byte[] data, int offset, int length) { }

	// RVA: 0x2216114 Offset: 0x2216114 VA: 0x2216114
	internal void SendMessage(bool reliable, string participantId, byte[] data) { }

	// RVA: 0x2216198 Offset: 0x2216198 VA: 0x2216198
	internal void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length) { }

	// RVA: 0x2216234 Offset: 0x2216234 VA: 0x2216234
	internal List<Participant> GetConnectedParticipants() { }

	// RVA: 0x221BECC Offset: 0x221BECC VA: 0x221BECC Slot: 4
	internal virtual Participant GetSelf() { }

	// RVA: 0x221BF04 Offset: 0x221BF04 VA: 0x221BF04 Slot: 5
	internal virtual Participant GetParticipant(string participantId) { }

	// RVA: 0x221BF44 Offset: 0x221BF44 VA: 0x221BF44 Slot: 6
	internal virtual bool IsRoomConnected() { }
}

// Namespace: 
