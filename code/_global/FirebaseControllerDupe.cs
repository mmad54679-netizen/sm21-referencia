// namespace: (global)
// kind: class
// source: dump.cs lines 435691-435878

public class FirebaseControllerDupe : MonoBehaviour // TypeDefIndex: 8176
{
	// Fields
	public FirebaseAuth auth; // 0x18
	public int linkScreenID; // 0x20
	public int linkScreenOpts; // 0x24
	public string linkModal; // 0x28
	private string requireLinkingPref; // 0x30
	private const string linkPrefix = "https://soccermanager2021.page.link/";
	private const string DEEPLINK_SPOTLIGHT = "https://soccermanager2021.page.link/spotlight";
	private const string DEEPLINK_SHOP = "https://soccermanager2021.page.link/shop";
	public const string DEEPLINK_LEADERBOARD = "https://soccermanager2021.page.link/leaderboard";
	private const float FIREBASE_TIMEOUT_TIME = 7;
	protected Dictionary<string, FirebaseUser> userByAuth; // 0x38
	public string CurrentSignInProvider; // 0x40
	public static FirebaseControllerDupe Instance; // 0x0
	private bool remoteConfigFetched; // 0x48
	public bool FirebaseReady; // 0x49
	private bool onTokenReceivedSet; // 0x4A
	private bool onMessageRecievedSet; // 0x4B
	private bool onDynamicLinkReceivedSet; // 0x4C
	private bool onAuthStateSet; // 0x4D
	public bool GameFirstTimeRunSetUpDone; // 0x4E
	private Dictionary<string, object> oldFireBaseValues; // 0x50
	public string tokenLocalSave; // 0x58

	// Methods

	// RVA: 0x15A4B3C Offset: 0x15A4B3C VA: 0x15A4B3C
	public void Awake() { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BE40 Offset: 0xE4BE40 VA: 0xE4BE40
	// RVA: 0x15A4C5C Offset: 0x15A4C5C VA: 0x15A4C5C
	public void Initialise() { }

	// RVA: 0x15A4D1C Offset: 0x15A4D1C VA: 0x15A4D1C
	protected bool LogTaskCompletion(Task task, string operation) { }

	// RVA: 0x15A50F4 Offset: 0x15A50F4 VA: 0x15A50F4
	private void OnDestroy() { }

	// RVA: 0x15A5184 Offset: 0x15A5184 VA: 0x15A5184
	private void AuthStateChanged(object sender, EventArgs eventArgs) { }

	// RVA: 0x15A5540 Offset: 0x15A5540 VA: 0x15A5540
	protected void DisplayUserInfo(IUserInfo userInfo, int indentLevel) { }

	// RVA: 0x15A5334 Offset: 0x15A5334 VA: 0x15A5334
	protected void DisplayDetailedUserInfo(FirebaseUser user, int indentLevel) { }

	// RVA: 0x15A50F0 Offset: 0x15A50F0 VA: 0x15A50F0
	public void LogConsole(string log) { }

	// RVA: 0x15A5A20 Offset: 0x15A5A20 VA: 0x15A5A20
	public void StartAuthProcess() { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BEA4 Offset: 0xE4BEA4 VA: 0xE4BEA4
	// RVA: 0x15A5A64 Offset: 0x15A5A64 VA: 0x15A5A64
	public void AuthWithFirebaseUserAnonymous() { }

	// RVA: 0x15A5B1C Offset: 0x15A5B1C VA: 0x15A5B1C
	public void RetryLogin(bool requiresLink, bool requiresReset) { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BF08 Offset: 0xE4BF08 VA: 0xE4BF08
	// RVA: 0x15A5C28 Offset: 0x15A5C28 VA: 0x15A5C28
	public void GenerateNewAnon() { }

	// RVA: 0x15A5CE8 Offset: 0x15A5CE8 VA: 0x15A5CE8
	public bool GooglePlayIsConnectedAndLinked() { }

	// RVA: 0x15A3748 Offset: 0x15A3748 VA: 0x15A3748
	public bool CheckIfAccountLinkedSpecfic(string ProviderIDToCheck) { }

	// RVA: 0x15A5DA8 Offset: 0x15A5DA8 VA: 0x15A5DA8
	public bool CheckIfAccountLinkedOverall() { }

	// RVA: 0x15A5F6C Offset: 0x15A5F6C VA: 0x15A5F6C
	public void UnlinkAllProvidersCurrentAccount() { }

	// RVA: 0x15A6378 Offset: 0x15A6378 VA: 0x15A6378
	public void SignOutOfAllProviders() { }

	// RVA: 0x15A6698 Offset: 0x15A6698 VA: 0x15A6698
	public void FireBaseAuthSignout(bool generateNewAnon) { }

	// RVA: 0x15A621C Offset: 0x15A621C VA: 0x15A621C
	private void UnlinkUserFromProvider(string providerID) { }

	// RVA: 0x15A6718 Offset: 0x15A6718 VA: 0x15A6718
	public string GetAndroidAuthCode() { }

	// RVA: 0x15A6644 Offset: 0x15A6644 VA: 0x15A6644
	public void UpdateLoginDeclinePref(bool booleanValue) { }

	// RVA: 0x15A67B0 Offset: 0x15A67B0 VA: 0x15A67B0
	public bool HasUserDeclinedLogin() { }

	// RVA: 0x15A3928 Offset: 0x15A3928 VA: 0x15A3928
	public void AndroidLogin(bool linkAccount, bool requiresReset = False) { }

	// RVA: 0x15A6834 Offset: 0x15A6834 VA: 0x15A6834
	public void LoginFireBaseAccount(Credential credential, bool requiresReset = False) { }

	// RVA: 0x15A6978 Offset: 0x15A6978 VA: 0x15A6978
	public void LinkFireBaseAccount(Credential credential, bool requiresReset = False) { }

	// RVA: 0x15A6B08 Offset: 0x15A6B08 VA: 0x15A6B08
	public AuthError GetAuthError(Task task) { }

	// RVA: 0x15A6DC0 Offset: 0x15A6DC0 VA: 0x15A6DC0
	public void HandleAuthError(AuthError authError, Credential credentials, bool requiresLinking, bool requiresReset = False) { }

	// RVA: 0x15A6F4C Offset: 0x15A6F4C VA: 0x15A6F4C
	public bool IsGooglePlayGamesLoggedIn() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4BF6C Offset: 0xE4BF6C VA: 0xE4BF6C
	// RVA: 0x15A7028 Offset: 0x15A7028 VA: 0x15A7028
	private IEnumerator ByPassLoadScreenTimeOut() { }

	// RVA: 0x15A70C4 Offset: 0x15A70C4 VA: 0x15A70C4
	public void GetCurrentFireBaseValuesForCompare() { }

	// RVA: 0x15A7464 Offset: 0x15A7464 VA: 0x15A7464
	public bool CompareOldFireBaseValues() { }

	// RVA: 0x15A79E4 Offset: 0x15A79E4 VA: 0x15A79E4
	public void CompareDefaultsToPulledDown() { }

	// RVA: 0x15A7CD0 Offset: 0x15A7CD0 VA: 0x15A7CD0
	private void SetupRemoteConfig() { }

	[AsyncStateMachineAttribute] // RVA: 0xE4BFD0 Offset: 0xE4BFD0 VA: 0xE4BFD0
	// RVA: 0x15A7F28 Offset: 0x15A7F28 VA: 0x15A7F28
	public Task ReFetchFireBaseValues() { }

	// RVA: 0x15A8018 Offset: 0x15A8018 VA: 0x15A8018
	private void RemoteConfigFetchComplete(Task fetchTask) { }

	// RVA: 0x15A7374 Offset: 0x15A7374 VA: 0x15A7374
	public string GetRemoteConfigValue(RemoteKeys key, string defaultValue) { }

	// RVA: 0x15A813C Offset: 0x15A813C VA: 0x15A813C
	public bool GetRemoteConfigValue(RemoteKeys key, bool defaultValue) { }

	// RVA: 0x15A822C Offset: 0x15A822C VA: 0x15A822C
	public double GetRemoteConfigValue(RemoteKeys key, double defaultValue) { }

	// RVA: 0x15A831C Offset: 0x15A831C VA: 0x15A831C
	public long GetRemoteConfigValue(RemoteKeys key, long defaultValue) { }

	// RVA: 0x15A840C Offset: 0x15A840C VA: 0x15A840C
	private void OnDynamicLink(object sender, EventArgs args) { }

	// RVA: 0x15A8558 Offset: 0x15A8558 VA: 0x15A8558
	public void OnTokenReceived(object sender, TokenReceivedEventArgs token) { }

	// RVA: 0x15A85CC Offset: 0x15A85CC VA: 0x15A85CC
	public void OnMessageReceived(object sender, MessageReceivedEventArgs e) { }

	// RVA: 0x15A84CC Offset: 0x15A84CC VA: 0x15A84CC
	public void SetDeeplinkInfo(string eventStr) { }

	// RVA: 0x15A8CC4 Offset: 0x15A8CC4 VA: 0x15A8CC4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C034 Offset: 0xE4C034 VA: 0xE4C034
	// RVA: 0x15A8D88 Offset: 0x15A8D88 VA: 0x15A8D88
	private void <AuthWithFirebaseUserAnonymous>b__29_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C044 Offset: 0xE4C044 VA: 0xE4C044
	// RVA: 0x15A8D8C Offset: 0x15A8D8C VA: 0x15A8D8C
	private void <AuthWithFirebaseUserAnonymous>b__29_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C054 Offset: 0xE4C054 VA: 0xE4C054
	// RVA: 0x15A8D90 Offset: 0x15A8D90 VA: 0x15A8D90
	private void <AuthWithFirebaseUserAnonymous>b__29_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C064 Offset: 0xE4C064 VA: 0xE4C064
	// RVA: 0x15A8D94 Offset: 0x15A8D94 VA: 0x15A8D94
	private void <GenerateNewAnon>b__31_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C074 Offset: 0xE4C074 VA: 0xE4C074
	// RVA: 0x15A8D98 Offset: 0x15A8D98 VA: 0x15A8D98
	private void <GenerateNewAnon>b__31_2() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE38FE8 Offset: 0xE38FE8 VA: 0xE38FE8
