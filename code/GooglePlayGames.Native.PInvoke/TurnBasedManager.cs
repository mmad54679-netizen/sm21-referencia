// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 564455-564534

internal class TurnBasedManager // TypeDefIndex: 11290
{
	// Fields
	private readonly GameServices mGameServices; // 0x10

	// Methods

	// RVA: 0x1CE1210 Offset: 0x1CE1210 VA: 0x1CE1210
	internal void .ctor(GameServices services) { }

	// RVA: 0x1CE123C Offset: 0x1CE123C VA: 0x1CE123C
	internal void GetMatch(string matchId, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE645F8 Offset: 0xE645F8 VA: 0xE645F8
	// RVA: 0x1CE0E38 Offset: 0x1CE0E38 VA: 0x1CE0E38
	internal static void InternalTurnBasedMatchCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE13A4 Offset: 0x1CE13A4 VA: 0x1CE13A4
	internal void CreateMatch(TurnBasedMatchConfig config, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	// RVA: 0x1CE147C Offset: 0x1CE147C VA: 0x1CE147C
	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE6465C Offset: 0xE6465C VA: 0xE6465C
	// RVA: 0x1CE0EC0 Offset: 0x1CE0EC0 VA: 0x1CE0EC0
	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE15B8 Offset: 0x1CE15B8 VA: 0x1CE15B8
	internal void GetAllTurnbasedMatches(Action<TurnBasedManager.TurnBasedMatchesResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE646C0 Offset: 0xE646C0 VA: 0xE646C0
	// RVA: 0x1CE0F48 Offset: 0x1CE0F48 VA: 0x1CE0F48
	internal static void InternalTurnBasedMatchesCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE16D4 Offset: 0x1CE16D4 VA: 0x1CE16D4
	internal void AcceptInvitation(MultiplayerInvitation invitation, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	// RVA: 0x1CE1840 Offset: 0x1CE1840 VA: 0x1CE1840
	internal void DeclineInvitation(MultiplayerInvitation invitation) { }

	// RVA: 0x1CE18A0 Offset: 0x1CE18A0 VA: 0x1CE18A0
	internal void TakeTurn(NativeTurnBasedMatch match, byte[] data, MultiplayerParticipant nextParticipant, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64724 Offset: 0xE64724 VA: 0xE64724
	// RVA: 0x1CE0FD0 Offset: 0x1CE0FD0 VA: 0x1CE0FD0
	internal static void InternalMatchInboxUICallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1CE19E8 Offset: 0x1CE19E8 VA: 0x1CE19E8
	internal void ShowInboxUI(Action<TurnBasedManager.MatchInboxUIResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE64788 Offset: 0xE64788 VA: 0xE64788
	// RVA: 0x1CE1058 Offset: 0x1CE1058 VA: 0x1CE1058
	internal static void InternalMultiplayerStatusCallback(CommonErrorStatus.MultiplayerStatus status, IntPtr data) { }

	// RVA: 0x1CE1B04 Offset: 0x1CE1B04 VA: 0x1CE1B04
	internal void LeaveDuringMyTurn(NativeTurnBasedMatch match, MultiplayerParticipant nextParticipant, Action<CommonErrorStatus.MultiplayerStatus> callback) { }

	// RVA: 0x1CE1C1C Offset: 0x1CE1C1C VA: 0x1CE1C1C
	internal void FinishMatchDuringMyTurn(NativeTurnBasedMatch match, byte[] data, ParticipantResults results, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	// RVA: 0x1CE1D48 Offset: 0x1CE1D48 VA: 0x1CE1D48
	internal void ConfirmPendingCompletion(NativeTurnBasedMatch match, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	// RVA: 0x1CE1E20 Offset: 0x1CE1E20 VA: 0x1CE1E20
	internal void LeaveMatchDuringTheirTurn(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback) { }

	// RVA: 0x1CE1F1C Offset: 0x1CE1F1C VA: 0x1CE1F1C
	internal void CancelMatch(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback) { }

	// RVA: 0x1CE2018 Offset: 0x1CE2018 VA: 0x1CE2018
	internal void DismissMatch(NativeTurnBasedMatch match) { }

	// RVA: 0x1CE2078 Offset: 0x1CE2078 VA: 0x1CE2078
	internal void Rematch(NativeTurnBasedMatch match, Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }

	// RVA: 0x1CE12FC Offset: 0x1CE12FC VA: 0x1CE12FC
	private static IntPtr ToCallbackPointer(Action<TurnBasedManager.TurnBasedMatchResponse> callback) { }
}

// Namespace: 
