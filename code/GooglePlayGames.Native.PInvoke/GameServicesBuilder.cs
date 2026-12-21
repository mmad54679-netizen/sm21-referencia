// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561979-562033

internal class GameServicesBuilder : BaseReferenceHolder // TypeDefIndex: 11217
{
	// Methods

	// RVA: 0x1DD58DC Offset: 0x1DD58DC VA: 0x1DD58DC
	private void .ctor(IntPtr selfPointer) { }

	// RVA: 0x1DD596C Offset: 0x1DD596C VA: 0x1DD596C
	internal void SetOnAuthFinishedCallback(GameServicesBuilder.AuthFinishedCallback callback) { }

	// RVA: 0x1DD5A30 Offset: 0x1DD5A30 VA: 0x1DD5A30
	internal void EnableSnapshots() { }

	// RVA: 0x1DD5A48 Offset: 0x1DD5A48 VA: 0x1DD5A48
	internal void AddOauthScope(string scope) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE634A0 Offset: 0xE634A0 VA: 0xE634A0
	// RVA: 0x1DD51C4 Offset: 0x1DD51C4 VA: 0x1DD51C4
	private static void InternalAuthFinishedCallback(Types.AuthOperation op, CommonErrorStatus.AuthStatus status, IntPtr data) { }

	// RVA: 0x1DD5D00 Offset: 0x1DD5D00 VA: 0x1DD5D00
	internal void SetOnAuthStartedCallback(GameServicesBuilder.AuthStartedCallback callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63504 Offset: 0xE63504 VA: 0xE63504
	// RVA: 0x1DD531C Offset: 0x1DD531C VA: 0x1DD531C
	private static void InternalAuthStartedCallback(Types.AuthOperation op, IntPtr data) { }

	// RVA: 0x1DD6034 Offset: 0x1DD6034 VA: 0x1DD6034
	internal void SetShowConnectingPopup(bool flag) { }

	// RVA: 0x1DD605C Offset: 0x1DD605C VA: 0x1DD605C Slot: 5
	protected override void CallDispose(HandleRef selfPointer) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63568 Offset: 0xE63568 VA: 0xE63568
	// RVA: 0x1DD546C Offset: 0x1DD546C VA: 0x1DD546C
	private static void InternalOnTurnBasedMatchEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData) { }

	// RVA: 0x1DD6100 Offset: 0x1DD6100 VA: 0x1DD6100
	internal void SetOnTurnBasedMatchEventCallback(Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE635CC Offset: 0xE635CC VA: 0xE635CC
	// RVA: 0x1DD56A4 Offset: 0x1DD56A4 VA: 0x1DD56A4
	private static void InternalOnMultiplayerInvitationEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData) { }

	// RVA: 0x1DD625C Offset: 0x1DD625C VA: 0x1DD625C
	internal void SetOnMultiplayerInvitationEventCallback(Action<Types.MultiplayerEvent, string, MultiplayerInvitation> callback) { }

	// RVA: 0x1DD6324 Offset: 0x1DD6324 VA: 0x1DD6324
	internal GameServices Build(PlatformConfiguration configRef) { }

	// RVA: 0x1DD6448 Offset: 0x1DD6448 VA: 0x1DD6448
	internal static GameServicesBuilder Create() { }
}

// Namespace: 
