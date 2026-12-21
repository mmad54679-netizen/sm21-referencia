// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 567560-567682

internal static class TurnBasedMultiplayerManager // TypeDefIndex: 11416
{
	// Methods

	// RVA: 0x2208EB4 Offset: 0x2208EB4 VA: 0x2208EB4
	internal static extern void TurnBasedMultiplayerManager_ShowPlayerSelectUI(HandleRef self, uint minimum_players, uint maximum_players, bool allow_automatch, TurnBasedMultiplayerManager.PlayerSelectUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x2208F7C Offset: 0x2208F7C VA: 0x2208F7C
	internal static extern void TurnBasedMultiplayerManager_CancelMatch(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220902C Offset: 0x220902C VA: 0x220902C
	internal static extern void TurnBasedMultiplayerManager_DismissMatch(HandleRef self, IntPtr match) { }

	// RVA: 0x22090BC Offset: 0x22090BC VA: 0x22090BC
	internal static extern void TurnBasedMultiplayerManager_ShowMatchInboxUI(HandleRef self, TurnBasedMultiplayerManager.MatchInboxUICallback callback, IntPtr callback_arg) { }

	// RVA: 0x220915C Offset: 0x220915C VA: 0x220915C
	internal static extern void TurnBasedMultiplayerManager_SynchronizeData(HandleRef self) { }

	// RVA: 0x22091DC Offset: 0x22091DC VA: 0x22091DC
	internal static extern void TurnBasedMultiplayerManager_Rematch(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220928C Offset: 0x220928C VA: 0x220928C
	internal static extern void TurnBasedMultiplayerManager_DismissInvitation(HandleRef self, IntPtr invitation) { }

	// RVA: 0x220931C Offset: 0x220931C VA: 0x220931C
	internal static extern void TurnBasedMultiplayerManager_FetchMatch(HandleRef self, string match_id, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22093E0 Offset: 0x22093E0 VA: 0x22093E0
	internal static extern void TurnBasedMultiplayerManager_DeclineInvitation(HandleRef self, IntPtr invitation) { }

	// RVA: 0x2209470 Offset: 0x2209470 VA: 0x2209470
	internal static extern void TurnBasedMultiplayerManager_FinishMatchDuringMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220954C Offset: 0x220954C VA: 0x220954C
	internal static extern void TurnBasedMultiplayerManager_FetchMatches(HandleRef self, TurnBasedMultiplayerManager.TurnBasedMatchesCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22095EC Offset: 0x22095EC VA: 0x22095EC
	internal static extern void TurnBasedMultiplayerManager_CreateTurnBasedMatch(HandleRef self, IntPtr config, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220969C Offset: 0x220969C VA: 0x220969C
	internal static extern void TurnBasedMultiplayerManager_AcceptInvitation(HandleRef self, IntPtr invitation, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x220974C Offset: 0x220974C VA: 0x220974C
	internal static extern void TurnBasedMultiplayerManager_TakeMyTurn(HandleRef self, IntPtr match, byte[] match_data, UIntPtr match_data_size, IntPtr results, IntPtr next_participant, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2209838 Offset: 0x2209838 VA: 0x2209838
	internal static extern void TurnBasedMultiplayerManager_ConfirmPendingCompletion(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.TurnBasedMatchCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22098E8 Offset: 0x22098E8 VA: 0x22098E8
	internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringMyTurn(HandleRef self, IntPtr match, IntPtr next_participant, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg) { }

	// RVA: 0x22099A0 Offset: 0x22099A0 VA: 0x22099A0
	internal static extern void TurnBasedMultiplayerManager_LeaveMatchDuringTheirTurn(HandleRef self, IntPtr match, TurnBasedMultiplayerManager.MultiplayerStatusCallback callback, IntPtr callback_arg) { }

	// RVA: 0x2209A50 Offset: 0x2209A50 VA: 0x2209A50
	internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchResponse_Dispose(HandleRef self) { }

	// RVA: 0x2209AD0 Offset: 0x2209AD0 VA: 0x2209AD0
	internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2209B50 Offset: 0x2209B50 VA: 0x2209B50
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetMatch(HandleRef self) { }

	// RVA: 0x2209BD0 Offset: 0x2209BD0 VA: 0x2209BD0
	internal static extern void TurnBasedMultiplayerManager_TurnBasedMatchesResponse_Dispose(HandleRef self) { }

	// RVA: 0x2209C50 Offset: 0x2209C50 VA: 0x2209C50
	internal static extern CommonErrorStatus.MultiplayerStatus TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetStatus(HandleRef self) { }

	// RVA: 0x2209CD0 Offset: 0x2209CD0 VA: 0x2209CD0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_Length(HandleRef self) { }

	// RVA: 0x2209D50 Offset: 0x2209D50 VA: 0x2209D50
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x2209DE0 Offset: 0x2209DE0 VA: 0x2209DE0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_Length(HandleRef self) { }

	// RVA: 0x2209E60 Offset: 0x2209E60 VA: 0x2209E60
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x2209EF0 Offset: 0x2209EF0 VA: 0x2209EF0
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_Length(HandleRef self) { }

	// RVA: 0x2209F70 Offset: 0x2209F70 VA: 0x2209F70
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x220A000 Offset: 0x220A000 VA: 0x220A000
	internal static extern UIntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_Length(HandleRef self) { }

	// RVA: 0x220A080 Offset: 0x220A080 VA: 0x220A080
	internal static extern IntPtr TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_GetElement(HandleRef self, UIntPtr index) { }

	// RVA: 0x220A110 Offset: 0x220A110 VA: 0x220A110
	internal static extern void TurnBasedMultiplayerManager_MatchInboxUIResponse_Dispose(HandleRef self) { }

	// RVA: 0x220A190 Offset: 0x220A190 VA: 0x220A190
	internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_MatchInboxUIResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220A210 Offset: 0x220A210 VA: 0x220A210
	internal static extern IntPtr TurnBasedMultiplayerManager_MatchInboxUIResponse_GetMatch(HandleRef self) { }

	// RVA: 0x220A290 Offset: 0x220A290 VA: 0x220A290
	internal static extern void TurnBasedMultiplayerManager_PlayerSelectUIResponse_Dispose(HandleRef self) { }

	// RVA: 0x220A310 Offset: 0x220A310 VA: 0x220A310
	internal static extern CommonErrorStatus.UIStatus TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetStatus(HandleRef self) { }

	// RVA: 0x220A390 Offset: 0x220A390 VA: 0x220A390
	internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_Length(HandleRef self) { }

	// RVA: 0x220A410 Offset: 0x220A410 VA: 0x220A410
	internal static extern UIntPtr TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_GetElement(HandleRef self, UIntPtr index, [In] [Out] byte[] out_arg, UIntPtr out_size) { }

	// RVA: 0x220A4C0 Offset: 0x220A4C0 VA: 0x220A4C0
	internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMinimumAutomatchingPlayers(HandleRef self) { }

	// RVA: 0x220A540 Offset: 0x220A540 VA: 0x220A540
	internal static extern uint TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMaximumAutomatchingPlayers(HandleRef self) { }
}

// Namespace: 
