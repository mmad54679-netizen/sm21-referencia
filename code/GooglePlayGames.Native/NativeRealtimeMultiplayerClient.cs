// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 558950-559035

public class NativeRealtimeMultiplayerClient : IRealTimeMultiplayerClient // TypeDefIndex: 11105
{
	// Fields
	private readonly object mSessionLock; // 0x10
	private readonly NativeClient mNativeClient; // 0x18
	private readonly RealtimeManager mRealtimeManager; // 0x20
	private NativeRealtimeMultiplayerClient.RoomSession mCurrentSession; // 0x28

	// Methods

	// RVA: 0x220E638 Offset: 0x220E638 VA: 0x220E638
	internal void .ctor(NativeClient nativeClient, RealtimeManager manager) { }

	// RVA: 0x22147F8 Offset: 0x22147F8 VA: 0x22147F8
	private NativeRealtimeMultiplayerClient.RoomSession GetTerminatedSession() { }

	// RVA: 0x2214B30 Offset: 0x2214B30 VA: 0x2214B30 Slot: 4
	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener) { }

	// RVA: 0x2214B3C Offset: 0x2214B3C VA: 0x2214B3C Slot: 5
	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener) { }

	// RVA: 0x22152A4 Offset: 0x22152A4 VA: 0x22152A4
	private static RealTimeEventListenerHelper HelperForSession(NativeRealtimeMultiplayerClient.RoomSession session) { }

	// RVA: 0x2215638 Offset: 0x2215638 VA: 0x2215638
	private void HandleAppPausing(bool paused) { }

	// RVA: 0x22156FC Offset: 0x22156FC VA: 0x22156FC Slot: 6
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener) { }

	// RVA: 0x2215994 Offset: 0x2215994 VA: 0x2215994 Slot: 7
	public void ShowWaitingRoomUI() { }

	// RVA: 0x2215A6C Offset: 0x2215A6C VA: 0x2215A6C Slot: 8
	public void GetAllInvitations(Action<Invitation[]> callback) { }

	// RVA: 0x2215B30 Offset: 0x2215B30 VA: 0x2215B30 Slot: 9
	public void AcceptFromInbox(RealTimeMultiplayerListener listener) { }

	// RVA: 0x2215D44 Offset: 0x2215D44 VA: 0x2215D44 Slot: 10
	public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener) { }

	// RVA: 0x2215F74 Offset: 0x2215F74 VA: 0x2215F74 Slot: 18
	public Invitation GetInvitation() { }

	// RVA: 0x22156D0 Offset: 0x22156D0 VA: 0x22156D0 Slot: 19
	public void LeaveRoom() { }

	// RVA: 0x2215FA0 Offset: 0x2215FA0 VA: 0x2215FA0 Slot: 11
	public void SendMessageToAll(bool reliable, byte[] data) { }

	// RVA: 0x2216004 Offset: 0x2216004 VA: 0x2216004 Slot: 12
	public void SendMessageToAll(bool reliable, byte[] data, int offset, int length) { }

	// RVA: 0x22160C8 Offset: 0x22160C8 VA: 0x22160C8 Slot: 13
	public void SendMessage(bool reliable, string participantId, byte[] data) { }

	// RVA: 0x2216134 Offset: 0x2216134 VA: 0x2216134 Slot: 14
	public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length) { }

	// RVA: 0x2216208 Offset: 0x2216208 VA: 0x2216208 Slot: 15
	public List<Participant> GetConnectedParticipants() { }

	// RVA: 0x221626C Offset: 0x221626C VA: 0x221626C Slot: 16
	public Participant GetSelf() { }

	// RVA: 0x22162A0 Offset: 0x22162A0 VA: 0x22162A0 Slot: 17
	public Participant GetParticipant(string participantId) { }

	// RVA: 0x22162DC Offset: 0x22162DC VA: 0x22162DC Slot: 20
	public bool IsRoomConnected() { }

	// RVA: 0x2216310 Offset: 0x2216310 VA: 0x2216310 Slot: 21
	public void DeclineInvitation(string invitationId) { }

	// RVA: -1 Offset: -1
	private static T WithDefault<T>(T presented, T defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1758874 Offset: 0x1758874 VA: 0x1758874
	|-NativeRealtimeMultiplayerClient.WithDefault<object>
	*/
}

// Namespace: 
