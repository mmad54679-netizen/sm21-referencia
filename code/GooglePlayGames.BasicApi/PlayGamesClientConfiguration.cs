// namespace: GooglePlayGames.BasicApi
// kind: struct
// source: dump.cs lines 569224-569290

public struct PlayGamesClientConfiguration // TypeDefIndex: 11483
{
	// Fields
	public static readonly PlayGamesClientConfiguration DefaultConfiguration; // 0x0
	private readonly bool mEnableSavedGames; // 0x0
	private readonly string[] mScopes; // 0x8
	private readonly bool mRequestAuthCode; // 0x10
	private readonly bool mForceRefresh; // 0x11
	private readonly bool mHidePopups; // 0x12
	private readonly bool mRequestEmail; // 0x13
	private readonly bool mRequestIdToken; // 0x14
	private readonly string mAccountName; // 0x18
	private readonly InvitationReceivedDelegate mInvitationDelegate; // 0x20
	private readonly MatchDelegate mMatchDelegate; // 0x28

	// Properties
	public bool EnableSavedGames { get; }
	public bool IsHidingPopups { get; }
	public bool IsRequestingAuthCode { get; }
	public bool IsForcingRefresh { get; }
	public bool IsRequestingEmail { get; }
	public bool IsRequestingIdToken { get; }
	public string AccountName { get; }
	public string[] Scopes { get; }
	public InvitationReceivedDelegate InvitationDelegate { get; }
	public MatchDelegate MatchDelegate { get; }

	// Methods

	// RVA: 0xF5FFF4 Offset: 0xF5FFF4 VA: 0xF5FFF4
	private void .ctor(PlayGamesClientConfiguration.Builder builder) { }

	// RVA: 0xF5FFFC Offset: 0xF5FFFC VA: 0xF5FFFC
	public bool get_EnableSavedGames() { }

	// RVA: 0xF60004 Offset: 0xF60004 VA: 0xF60004
	public bool get_IsHidingPopups() { }

	// RVA: 0xF6000C Offset: 0xF6000C VA: 0xF6000C
	public bool get_IsRequestingAuthCode() { }

	// RVA: 0xF60014 Offset: 0xF60014 VA: 0xF60014
	public bool get_IsForcingRefresh() { }

	// RVA: 0xF6001C Offset: 0xF6001C VA: 0xF6001C
	public bool get_IsRequestingEmail() { }

	// RVA: 0xF60024 Offset: 0xF60024 VA: 0xF60024
	public bool get_IsRequestingIdToken() { }

	// RVA: 0xF6002C Offset: 0xF6002C VA: 0xF6002C
	public string get_AccountName() { }

	// RVA: 0xF60034 Offset: 0xF60034 VA: 0xF60034
	public string[] get_Scopes() { }

	// RVA: 0xF6003C Offset: 0xF6003C VA: 0xF6003C
	public InvitationReceivedDelegate get_InvitationDelegate() { }

	// RVA: 0xF60044 Offset: 0xF60044 VA: 0xF60044
	public MatchDelegate get_MatchDelegate() { }

	// RVA: 0x2875F54 Offset: 0x2875F54 VA: 0x2875F54
	private static void .cctor() { }
}

// Namespace: 
