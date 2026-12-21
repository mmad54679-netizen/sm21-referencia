// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565100-565147

internal static class Builder // TypeDefIndex: 11311
{
	// Methods

	// RVA: 0x287BED8 Offset: 0x287BED8 VA: 0x287BED8
	internal static extern void GameServices_Builder_SetOnAuthActionStarted(HandleRef self, Builder.OnAuthActionStartedCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287BF78 Offset: 0x287BF78 VA: 0x287BF78
	internal static extern void GameServices_Builder_AddOauthScope(HandleRef self, string scope) { }

	// RVA: 0x287C01C Offset: 0x287C01C VA: 0x287C01C
	internal static extern void GameServices_Builder_SetLogging(HandleRef self, Builder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level) { }

	// RVA: 0x287C0CC Offset: 0x287C0CC VA: 0x287C0CC
	internal static extern IntPtr GameServices_Builder_Construct() { }

	// RVA: 0x287C140 Offset: 0x287C140 VA: 0x287C140
	internal static extern void GameServices_Builder_EnableSnapshots(HandleRef self) { }

	// RVA: 0x287C1C0 Offset: 0x287C1C0 VA: 0x287C1C0
	internal static extern void GameServices_Builder_SetOnLog(HandleRef self, Builder.OnLogCallback callback, IntPtr callback_arg, Types.LogLevel min_level) { }

	// RVA: 0x287C270 Offset: 0x287C270 VA: 0x287C270
	internal static extern void GameServices_Builder_SetDefaultOnLog(HandleRef self, Types.LogLevel min_level) { }

	// RVA: 0x287C300 Offset: 0x287C300 VA: 0x287C300
	internal static extern void GameServices_Builder_SetOnAuthActionFinished(HandleRef self, Builder.OnAuthActionFinishedCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287C3A0 Offset: 0x287C3A0 VA: 0x287C3A0
	internal static extern void GameServices_Builder_SetOnTurnBasedMatchEvent(HandleRef self, Builder.OnTurnBasedMatchEventCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287C440 Offset: 0x287C440 VA: 0x287C440
	internal static extern void GameServices_Builder_SetOnQuestCompleted(HandleRef self, Builder.OnQuestCompletedCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287C4E0 Offset: 0x287C4E0 VA: 0x287C4E0
	internal static extern void GameServices_Builder_SetOnMultiplayerInvitationEvent(HandleRef self, Builder.OnMultiplayerInvitationEventCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287C580 Offset: 0x287C580 VA: 0x287C580
	internal static extern void GameServices_Builder_SetShowConnectingPopup(HandleRef self, bool flag) { }

	// RVA: 0x287C610 Offset: 0x287C610 VA: 0x287C610
	internal static extern IntPtr GameServices_Builder_Create(HandleRef self, IntPtr platform) { }

	// RVA: 0x287C6A0 Offset: 0x287C6A0 VA: 0x287C6A0
	internal static extern void GameServices_Builder_Dispose(HandleRef self) { }
}

// Namespace: 
