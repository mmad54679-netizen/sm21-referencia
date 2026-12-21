// namespace: (global)
// kind: class
// source: dump.cs lines 521672-521872

public class FirebaseController : MonoBehaviour // TypeDefIndex: 10193
{
	// Fields
	public FirebaseAuth auth; // 0x18
	public int SocialLoginTimeout; // 0x20
	public int linkScreenID; // 0x24
	public int linkScreenOpts; // 0x28
	public string linkModal; // 0x30
	private string requireLinkingPref; // 0x38
	private const string linkPrefix = "https://soccermanager2021.page.link/";
	private const string DEEPLINK_SPOTLIGHT = "https://soccermanager2021.page.link/spotlight";
	private const string DEEPLINK_SHOP = "https://soccermanager2021.page.link/shop";
	public const string DEEPLINK_LEADERBOARD = "https://soccermanager2021.page.link/leaderboard";
	private const float FIREBASE_TIMEOUT_TIME = 7;
	protected Dictionary<string, FirebaseUser> userByAuth; // 0x40
	public string CurrentSignInProvider; // 0x48
	public static FirebaseController Instance; // 0x0
	private bool remoteConfigFetched; // 0x50
	public bool FirebaseReady; // 0x51
	private bool onTokenReceivedSet; // 0x52
	private bool onMessageRecievedSet; // 0x53
	private bool onDynamicLinkReceivedSet; // 0x54
	private bool onAuthStateSet; // 0x55
	public bool GameFirstTimeRunSetUpDone; // 0x56
	public Text CountDownText; // 0x58
	private Dictionary<string, object> oldFireBaseValues; // 0x60
	public string tokenLocalSave; // 0x68

	// Methods

	// RVA: 0x159B168 Offset: 0x159B168 VA: 0x159B168
	public void Awake() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E0F4 Offset: 0xE5E0F4 VA: 0xE5E0F4
	// RVA: 0x159B288 Offset: 0x159B288 VA: 0x159B288
	public void Initialise() { }

	// RVA: 0x159B348 Offset: 0x159B348 VA: 0x159B348
	protected bool LogTaskCompletion(Task task, string operation) { }

	// RVA: 0x159B720 Offset: 0x159B720 VA: 0x159B720
	private void OnDestroy() { }

	// RVA: 0x159B7B0 Offset: 0x159B7B0 VA: 0x159B7B0
	private void AuthStateChanged(object sender, EventArgs eventArgs) { }

	// RVA: 0x159BB6C Offset: 0x159BB6C VA: 0x159BB6C
	protected void DisplayUserInfo(IUserInfo userInfo, int indentLevel) { }

	// RVA: 0x159B960 Offset: 0x159B960 VA: 0x159B960
	protected void DisplayDetailedUserInfo(FirebaseUser user, int indentLevel) { }

	// RVA: 0x159B71C Offset: 0x159B71C VA: 0x159B71C
	public void LogConsole(string log) { }

	// RVA: 0x159C04C Offset: 0x159C04C VA: 0x159C04C
	public void StartAuthProcess() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E158 Offset: 0xE5E158 VA: 0xE5E158
	// RVA: 0x159C090 Offset: 0x159C090 VA: 0x159C090
	public void AuthWithFirebaseUserAnonymous() { }

	// RVA: 0x159C148 Offset: 0x159C148 VA: 0x159C148
	public void RetryLogin(bool requiresLink, bool requiresReset) { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E1BC Offset: 0xE5E1BC VA: 0xE5E1BC
	// RVA: 0x159C254 Offset: 0x159C254 VA: 0x159C254
	public void GenerateNewAnon() { }

	// RVA: 0x159C314 Offset: 0x159C314 VA: 0x159C314
	public bool GooglePlayIsConnectedAndLinked() { }

	// RVA: 0x159C3CC Offset: 0x159C3CC VA: 0x159C3CC
	public bool CheckIfAccountLinkedSpecfic(string ProviderIDToCheck) { }

	// RVA: 0x159C5AC Offset: 0x159C5AC VA: 0x159C5AC
	public bool CheckIfAccountLinkedOverall() { }

	// RVA: 0x159C770 Offset: 0x159C770 VA: 0x159C770
	public void UnlinkAllProvidersCurrentAccount() { }

	// RVA: 0x159CB7C Offset: 0x159CB7C VA: 0x159CB7C
	public void SignOutOfAllProviders() { }

	// RVA: 0x159CE9C Offset: 0x159CE9C VA: 0x159CE9C
	public void FireBaseAuthSignout(bool generateNewAnon) { }

	// RVA: 0x159CA20 Offset: 0x159CA20 VA: 0x159CA20
	private void UnlinkUserFromProvider(string providerID) { }

	// RVA: 0x159CF1C Offset: 0x159CF1C VA: 0x159CF1C
	public string GetAndroidAuthCode() { }

	// RVA: 0x159CE48 Offset: 0x159CE48 VA: 0x159CE48
	public void UpdateLoginDeclinePref(bool booleanValue) { }

	// RVA: 0x159CFB4 Offset: 0x159CFB4 VA: 0x159CFB4
	public bool HasUserDeclinedLogin() { }

	// RVA: 0x159D030 Offset: 0x159D030 VA: 0x159D030
	public void AndroidLogin(bool linkAccount, bool requiresReset = False) { }

	// RVA: 0x159D33C Offset: 0x159D33C VA: 0x159D33C
	public void LoginFireBaseAccount(Credential credential, bool requiresReset = False) { }

	// RVA: 0x159D444 Offset: 0x159D444 VA: 0x159D444
	public void LinkFireBaseAccount(Credential credential, bool requiresReset = False) { }

	// RVA: 0x159D5D4 Offset: 0x159D5D4 VA: 0x159D5D4
	public AuthError GetAuthError(Task task) { }

	// RVA: 0x159D88C Offset: 0x159D88C VA: 0x159D88C
	public void HandleAuthError(AuthError authError, Credential credentials, bool requiresLinking, bool requiresReset = False) { }

	// RVA: 0x159DA18 Offset: 0x159DA18 VA: 0x159DA18
	public bool IsGooglePlayGamesLoggedIn() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E220 Offset: 0xE5E220 VA: 0xE5E220
	// RVA: 0x159DAF4 Offset: 0x159DAF4 VA: 0x159DAF4
	private IEnumerator ByPassLoadScreenTimeOut() { }

	// RVA: 0x159DB90 Offset: 0x159DB90 VA: 0x159DB90
	public void GetCurrentFireBaseValuesForCompare() { }

	// RVA: 0x159DF30 Offset: 0x159DF30 VA: 0x159DF30
	public bool CompareOldFireBaseValues() { }

	// RVA: 0x159E4B0 Offset: 0x159E4B0 VA: 0x159E4B0
	public void CompareDefaultsToPulledDown() { }

	// RVA: 0x159E79C Offset: 0x159E79C VA: 0x159E79C
	private void SetupRemoteConfig() { }

	[AsyncStateMachineAttribute] // RVA: 0xE5E284 Offset: 0xE5E284 VA: 0xE5E284
	// RVA: 0x159E9F4 Offset: 0x159E9F4 VA: 0x159E9F4
	public Task ReFetchFireBaseValues() { }

	// RVA: 0x159EAE4 Offset: 0x159EAE4 VA: 0x159EAE4
	private void RemoteConfigFetchComplete(Task fetchTask) { }

	// RVA: 0x159DE40 Offset: 0x159DE40 VA: 0x159DE40
	public string GetRemoteConfigValue(RemoteKeys key, string defaultValue) { }

	// RVA: 0x159EBE4 Offset: 0x159EBE4 VA: 0x159EBE4
	public bool GetRemoteConfigValue(RemoteKeys key, bool defaultValue) { }

	// RVA: 0x159ECD4 Offset: 0x159ECD4 VA: 0x159ECD4
	public double GetRemoteConfigValue(RemoteKeys key, double defaultValue) { }

	// RVA: 0x159EDC4 Offset: 0x159EDC4 VA: 0x159EDC4
	public long GetRemoteConfigValue(RemoteKeys key, long defaultValue) { }

	// RVA: 0x159EEB4 Offset: 0x159EEB4 VA: 0x159EEB4
	private void OnDynamicLink(object sender, EventArgs args) { }

	// RVA: 0x159F000 Offset: 0x159F000 VA: 0x159F000
	public void OnTokenReceived(object sender, TokenReceivedEventArgs token) { }

	// RVA: 0x159F074 Offset: 0x159F074 VA: 0x159F074
	public void OnMessageReceived(object sender, MessageReceivedEventArgs e) { }

	// RVA: 0x159EF74 Offset: 0x159EF74 VA: 0x159EF74
	public void SetDeeplinkInfo(string eventStr) { }

	// RVA: -1 Offset: -1
	public T GetRemoteDefaultValue<T>(string defaultValueName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19458AC Offset: 0x19458AC VA: 0x19458AC
	|-FirebaseController.GetRemoteDefaultValue<object>
	*/

	// RVA: 0x159F76C Offset: 0x159F76C VA: 0x159F76C
	public RemoteKeys ConvertToRemoteKey(string remoteKeyString) { }

	// RVA: 0x159F850 Offset: 0x159F850 VA: 0x159F850
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E2E8 Offset: 0xE5E2E8 VA: 0xE5E2E8
	// RVA: 0x159F91C Offset: 0x159F91C VA: 0x159F91C
	private void <AuthWithFirebaseUserAnonymous>b__31_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E2F8 Offset: 0xE5E2F8 VA: 0xE5E2F8
	// RVA: 0x159F920 Offset: 0x159F920 VA: 0x159F920
	private void <AuthWithFirebaseUserAnonymous>b__31_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E308 Offset: 0xE5E308 VA: 0xE5E308
	// RVA: 0x159F924 Offset: 0x159F924 VA: 0x159F924
	private void <AuthWithFirebaseUserAnonymous>b__31_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E318 Offset: 0xE5E318 VA: 0xE5E318
	// RVA: 0x159F928 Offset: 0x159F928 VA: 0x159F928
	private void <GenerateNewAnon>b__33_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E328 Offset: 0xE5E328 VA: 0xE5E328
	// RVA: 0x159F92C Offset: 0x159F92C VA: 0x159F92C
	private void <GenerateNewAnon>b__33_2() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B288 Offset: 0xE3B288 VA: 0xE3B288
