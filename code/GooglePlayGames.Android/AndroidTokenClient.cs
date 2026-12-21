// namespace: GooglePlayGames.Android
// kind: class
// source: dump.cs lines 568159-568232

internal class AndroidTokenClient : TokenClient // TypeDefIndex: 11450
{
	// Fields
	private const string TokenFragmentClass = "com.google.games.bridge.TokenFragment";
	private bool requestEmail; // 0x10
	private bool requestAuthCode; // 0x11
	private bool requestIdToken; // 0x12
	private List<string> oauthScopes; // 0x18
	private string webClientId; // 0x20
	private bool forceRefresh; // 0x28
	private bool hidePopups; // 0x29
	private string accountName; // 0x30
	private string email; // 0x38
	private string authCode; // 0x40
	private string idToken; // 0x48

	// Methods

	// RVA: 0x12D2C7C Offset: 0x12D2C7C VA: 0x12D2C7C
	public static AndroidJavaObject CreateInvisibleView() { }

	// RVA: 0x12D2E28 Offset: 0x12D2E28 VA: 0x12D2E28
	public static AndroidJavaObject GetActivity() { }

	// RVA: 0x12D2F68 Offset: 0x12D2F68 VA: 0x12D2F68 Slot: 9
	public void SetRequestAuthCode(bool flag, bool forceRefresh) { }

	// RVA: 0x12D2F7C Offset: 0x12D2F7C VA: 0x12D2F7C Slot: 10
	public void SetRequestEmail(bool flag) { }

	// RVA: 0x12D2F88 Offset: 0x12D2F88 VA: 0x12D2F88 Slot: 11
	public void SetRequestIdToken(bool flag) { }

	// RVA: 0x12D2F94 Offset: 0x12D2F94 VA: 0x12D2F94 Slot: 12
	public void SetWebClientId(string webClientId) { }

	// RVA: 0x12D2F9C Offset: 0x12D2F9C VA: 0x12D2F9C Slot: 15
	public void SetHidePopups(bool flag) { }

	// RVA: 0x12D2FA8 Offset: 0x12D2FA8 VA: 0x12D2FA8 Slot: 13
	public void SetAccountName(string accountName) { }

	// RVA: 0x12D2FB0 Offset: 0x12D2FB0 VA: 0x12D2FB0 Slot: 14
	public void AddOauthScopes(string[] scopes) { }

	// RVA: 0x12D305C Offset: 0x12D305C VA: 0x12D305C Slot: 8
	public void Signout() { }

	// RVA: 0x12D315C Offset: 0x12D315C VA: 0x12D315C Slot: 4
	public string GetEmail() { }

	// RVA: 0x12D3164 Offset: 0x12D3164 VA: 0x12D3164 Slot: 5
	public string GetAuthCode() { }

	// RVA: 0x12D316C Offset: 0x12D316C VA: 0x12D316C Slot: 6
	public string GetIdToken() { }

	// RVA: 0x12D3174 Offset: 0x12D3174 VA: 0x12D3174 Slot: 16
	public void FetchTokens(bool silent, Action<int> callback) { }

	// RVA: 0x12D3254 Offset: 0x12D3254 VA: 0x12D3254
	private void DoFetchToken(bool silent, Action<int> callback) { }

	// RVA: 0x12D3BD0 Offset: 0x12D3BD0 VA: 0x12D3BD0 Slot: 7
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }

	// RVA: 0x12D3CB0 Offset: 0x12D3CB0 VA: 0x12D3CB0
	private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }

	// RVA: 0x12D45A4 Offset: 0x12D45A4 VA: 0x12D45A4
	public void .ctor() { }
}

// Namespace: 
