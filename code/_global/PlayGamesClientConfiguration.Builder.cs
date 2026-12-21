// namespace: (global)
// kind: class
// source: dump.cs lines 569291-569373

public class PlayGamesClientConfiguration.Builder // TypeDefIndex: 11484
{
	// Fields
	private bool mEnableSaveGames; // 0x10
	private List<string> mScopes; // 0x18
	private bool mHidePopups; // 0x20
	private bool mRequestAuthCode; // 0x21
	private bool mForceRefresh; // 0x22
	private bool mRequestEmail; // 0x23
	private bool mRequestIdToken; // 0x24
	private string mAccountName; // 0x28
	private InvitationReceivedDelegate mInvitationDelegate; // 0x30
	private MatchDelegate mMatchDelegate; // 0x38

	// Methods

	// RVA: 0x287616C Offset: 0x287616C VA: 0x287616C
	public PlayGamesClientConfiguration.Builder EnableSavedGames() { }

	// RVA: 0x2876178 Offset: 0x2876178 VA: 0x2876178
	public PlayGamesClientConfiguration.Builder EnableHidePopups() { }

	// RVA: 0x2876184 Offset: 0x2876184 VA: 0x2876184
	public PlayGamesClientConfiguration.Builder RequestServerAuthCode(bool forceRefresh) { }

	// RVA: 0x2876198 Offset: 0x2876198 VA: 0x2876198
	public PlayGamesClientConfiguration.Builder RequestEmail() { }

	// RVA: 0x28761A4 Offset: 0x28761A4 VA: 0x28761A4
	public PlayGamesClientConfiguration.Builder RequestIdToken() { }

	// RVA: 0x28761B0 Offset: 0x28761B0 VA: 0x28761B0
	public PlayGamesClientConfiguration.Builder SetAccountName(string accountName) { }

	// RVA: 0x28761B8 Offset: 0x28761B8 VA: 0x28761B8
	public PlayGamesClientConfiguration.Builder AddOauthScope(string scope) { }

	// RVA: 0x2876258 Offset: 0x2876258 VA: 0x2876258
	public PlayGamesClientConfiguration.Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }

	// RVA: 0x28762C0 Offset: 0x28762C0 VA: 0x28762C0
	public PlayGamesClientConfiguration.Builder WithMatchDelegate(MatchDelegate matchDelegate) { }

	// RVA: 0x2876154 Offset: 0x2876154 VA: 0x2876154
	public PlayGamesClientConfiguration Build() { }

	// RVA: 0x2876328 Offset: 0x2876328 VA: 0x2876328
	internal bool HasEnableSaveGames() { }

	// RVA: 0x2876330 Offset: 0x2876330 VA: 0x2876330
	internal bool IsRequestingAuthCode() { }

	// RVA: 0x2876338 Offset: 0x2876338 VA: 0x2876338
	internal bool IsHidingPopups() { }

	// RVA: 0x2876340 Offset: 0x2876340 VA: 0x2876340
	internal bool IsForcingRefresh() { }

	// RVA: 0x2876348 Offset: 0x2876348 VA: 0x2876348
	internal bool IsRequestingEmail() { }

	// RVA: 0x2876350 Offset: 0x2876350 VA: 0x2876350
	internal bool IsRequestingIdToken() { }

	// RVA: 0x2876358 Offset: 0x2876358 VA: 0x2876358
	internal string GetAccountName() { }

	// RVA: 0x2875E94 Offset: 0x2875E94 VA: 0x2875E94
	internal string[] getScopes() { }

	// RVA: 0x2876360 Offset: 0x2876360 VA: 0x2876360
	internal MatchDelegate GetMatchDelegate() { }

	// RVA: 0x2876368 Offset: 0x2876368 VA: 0x2876368
	internal InvitationReceivedDelegate GetInvitationDelegate() { }

	// RVA: 0x2875FF0 Offset: 0x2875FF0 VA: 0x2875FF0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D618 Offset: 0xE3D618 VA: 0xE3D618
[Serializable]
