// namespace: Firebase.Sample.Auth
// kind: class
// source: dump.cs lines 570926-571201

public class UIHandler : MonoBehaviour // TypeDefIndex: 11536
{
	// Fields
	protected FirebaseAuth auth; // 0x18
	protected FirebaseAuth otherAuth; // 0x20
	protected Dictionary<string, FirebaseUser> userByAuth; // 0x28
	public GUISkin fb_GUISkin; // 0x30
	private string logText; // 0x38
	protected string email; // 0x40
	protected string password; // 0x48
	protected string displayName; // 0x50
	protected string phoneNumber; // 0x58
	protected string receivedCode; // 0x60
	protected string scope1; // 0x68
	protected string scope2; // 0x70
	protected string customParameterKey1; // 0x78
	protected string customParameterValue1; // 0x80
	protected string customParameterKey2; // 0x88
	protected string customParameterValue2; // 0x90
	protected bool signInAndFetchProfile; // 0x98
	private bool fetchingToken; // 0x99
	public bool usePasswordInput; // 0x9A
	private Vector2 controlsScrollViewVector; // 0x9C
	private Vector2 scrollViewVector; // 0xA4
	private bool UIEnabled; // 0xAC
	private uint phoneAuthTimeoutMs; // 0xB0
	private string phoneAuthVerificationId; // 0xB8
	private AppOptions otherAuthOptions; // 0xC0
	private const int kMaxLogSize = 16382;
	private DependencyStatus dependencyStatus; // 0xC8

	// Properties
	protected bool HasOtherAuth { get; }

	// Methods

	// RVA: 0x1878358 Offset: 0x1878358 VA: 0x1878358 Slot: 4
	public virtual void Start() { }

	// RVA: 0x1878418 Offset: 0x1878418 VA: 0x1878418
	protected void InitializeFirebase() { }

	// RVA: 0x18789C4 Offset: 0x18789C4 VA: 0x18789C4 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x18789F0 Offset: 0x18789F0 VA: 0x18789F0
	private void OnDestroy() { }

	// RVA: 0x1878B44 Offset: 0x1878B44 VA: 0x1878B44
	private void DisableUI() { }

	// RVA: 0x1878B4C Offset: 0x1878B4C VA: 0x1878B4C
	private void EnableUI() { }

	// RVA: 0x18786F0 Offset: 0x18786F0 VA: 0x18786F0
	public void DebugLog(string s) { }

	// RVA: -1 Offset: -1
	protected void DisplayProfile<T>(IDictionary<T, object> profile, int indentLevel) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188C1E0 Offset: 0x188C1E0 VA: 0x188C1E0
	|-UIHandler.DisplayProfile<object>
	|-UIHandler.DisplayProfile<string>
	*/

	// RVA: 0x1878B58 Offset: 0x1878B58 VA: 0x1878B58
	protected void DisplaySignInResult(SignInResult result, int indentLevel) { }

	// RVA: 0x1878FBC Offset: 0x1878FBC VA: 0x1878FBC
	protected void DisplayUserInfo(IUserInfo userInfo, int indentLevel) { }

	// RVA: 0x1878D74 Offset: 0x1878D74 VA: 0x1878D74
	protected void DisplayDetailedUserInfo(FirebaseUser user, int indentLevel) { }

	// RVA: 0x18787D4 Offset: 0x18787D4 VA: 0x18787D4
	private void AuthStateChanged(object sender, EventArgs eventArgs) { }

	// RVA: 0x18794AC Offset: 0x18794AC VA: 0x18794AC
	private void IdTokenChanged(object sender, EventArgs eventArgs) { }

	// RVA: 0x18795BC Offset: 0x18795BC VA: 0x18795BC
	protected bool LogTaskCompletion(Task task, string operation) { }

	// RVA: 0x18799A0 Offset: 0x18799A0 VA: 0x18799A0
	public Task CreateUserWithEmailAsync() { }

	// RVA: 0x1879AAC Offset: 0x1879AAC VA: 0x1879AAC
	public Task UpdateUserProfileAsync(string newDisplayName) { }

	// RVA: 0x1879C58 Offset: 0x1879C58 VA: 0x1879C58
	public Task SigninWithEmailAsync() { }

	// RVA: 0x1879DD0 Offset: 0x1879DD0 VA: 0x1879DD0
	public Task SigninWithEmailCredentialAsync() { }

	// RVA: 0x1879F64 Offset: 0x1879F64 VA: 0x1879F64
	public Task SigninAnonymouslyAsync() { }

	// RVA: 0x187A028 Offset: 0x187A028 VA: 0x187A028
	public void AuthenticateToGameCenter() { }

	// RVA: 0x187A094 Offset: 0x187A094 VA: 0x187A094
	public Task SignInWithGameCenterAsync() { }

	// RVA: 0x187A154 Offset: 0x187A154 VA: 0x187A154
	private void HandleSignInWithUser(Task<FirebaseUser> task) { }

	// RVA: 0x187A220 Offset: 0x187A220 VA: 0x187A220
	private void HandleSignInWithSignInResult(Task<SignInResult> task) { }

	// RVA: 0x187A2C8 Offset: 0x187A2C8 VA: 0x187A2C8
	protected Task LinkWithEmailCredentialAsync() { }

	// RVA: 0x187A4CC Offset: 0x187A4CC VA: 0x187A4CC
	protected Task ReauthenticateAsync() { }

	// RVA: 0x187A6D0 Offset: 0x187A6D0 VA: 0x187A6D0
	public void ReloadUser() { }

	// RVA: 0x187A7C8 Offset: 0x187A7C8 VA: 0x187A7C8
	public void GetUserToken() { }

	// RVA: 0x187A8D4 Offset: 0x187A8D4 VA: 0x187A8D4
	private void GetUserInfo() { }

	// RVA: 0x187A978 Offset: 0x187A978 VA: 0x187A978
	protected Task UnlinkEmailAsync() { }

	// RVA: 0x187AB3C Offset: 0x187AB3C VA: 0x187AB3C
	protected void SignOut() { }

	// RVA: 0x187ABA0 Offset: 0x187ABA0 VA: 0x187ABA0
	protected Task DeleteUserAsync() { }

	// RVA: 0x187AD00 Offset: 0x187AD00 VA: 0x187AD00
	protected void DisplayProvidersForEmail() { }

	// RVA: 0x187ADB0 Offset: 0x187ADB0 VA: 0x187ADB0
	protected void SendPasswordResetEmail() { }

	// RVA: 0x187AE58 Offset: 0x187AE58 VA: 0x187AE58
	protected FederatedOAuthProvider BuildFederatedOAuthProvider(string providerId) { }

	// RVA: 0x187B13C Offset: 0x187B13C VA: 0x187B13C
	protected void SignInWithProvider(string providerId) { }

	// RVA: 0x187B200 Offset: 0x187B200 VA: 0x187B200
	protected void ReauthenticateWithProvider(string providerId) { }

	// RVA: 0x187B308 Offset: 0x187B308 VA: 0x187B308
	protected void LinkWithProvider(string providerId) { }

	// RVA: 0x187B410 Offset: 0x187B410 VA: 0x187B410
	protected void UnlinkUser(string providerId) { }

	// RVA: 0x187B54C Offset: 0x187B54C VA: 0x187B54C
	protected void VerifyPhoneNumber() { }

	// RVA: 0x187B6CC Offset: 0x187B6CC VA: 0x187B6CC
	protected void VerifyReceivedPhoneCode() { }

	// RVA: 0x187B820 Offset: 0x187B820 VA: 0x187B820
	protected bool get_HasOtherAuth() { }

	// RVA: 0x187B83C Offset: 0x187B83C VA: 0x187B83C
	protected void SwapAuthFocus() { }

	// RVA: 0x187B8DC Offset: 0x187B8DC VA: 0x187B8DC
	private void GUIDisplayGameCenterControls() { }

	// RVA: 0x187BC20 Offset: 0x187BC20 VA: 0x187BC20
	private void GUIDisplayLog() { }

	// RVA: 0x187BDAC Offset: 0x187BDAC VA: 0x187BDAC
	private void GUIDisplayControls() { }

	// RVA: 0x187E350 Offset: 0x187E350 VA: 0x187E350 Slot: 6
	protected virtual void GUIDisplayCustomControls() { }

	// RVA: 0x187E354 Offset: 0x187E354 VA: 0x187E354
	private void OnGUI() { }

	// RVA: 0x187E6C0 Offset: 0x187E6C0 VA: 0x187E6C0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64A78 Offset: 0xE64A78 VA: 0xE64A78
	// RVA: 0x187E7E0 Offset: 0x187E7E0 VA: 0x187E7E0
	private void <Start>b__27_0(Task<DependencyStatus> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64A88 Offset: 0xE64A88 VA: 0xE64A88
	// RVA: 0x187E8D0 Offset: 0x187E8D0 VA: 0x187E8D0
	private void <IdTokenChanged>b__39_0(Task<string> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64A98 Offset: 0xE64A98 VA: 0xE64A98
	// RVA: 0x187E970 Offset: 0x187E970 VA: 0x187E970
	private void <UpdateUserProfileAsync>b__42_0(Task task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AA8 Offset: 0xE64AA8 VA: 0xE64AA8
	// RVA: 0x187EA10 Offset: 0x187EA10 VA: 0x187EA10
	private Task <SignInWithGameCenterAsync>b__47_0(Task<Credential> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AB8 Offset: 0xE64AB8 VA: 0xE64AB8
	// RVA: 0x187EB80 Offset: 0x187EB80 VA: 0x187EB80
	private void <LinkWithEmailCredentialAsync>b__50_0(Task<SignInResult> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AC8 Offset: 0xE64AC8 VA: 0xE64AC8
	// RVA: 0x187EC20 Offset: 0x187EC20 VA: 0x187EC20
	private void <LinkWithEmailCredentialAsync>b__50_1(Task<FirebaseUser> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AD8 Offset: 0xE64AD8 VA: 0xE64AD8
	// RVA: 0x187ECC0 Offset: 0x187ECC0 VA: 0x187ECC0
	private void <ReauthenticateAsync>b__51_0(Task<SignInResult> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AE8 Offset: 0xE64AE8 VA: 0xE64AE8
	// RVA: 0x187ED68 Offset: 0x187ED68 VA: 0x187ED68
	private void <ReauthenticateAsync>b__51_1(Task task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64AF8 Offset: 0xE64AF8 VA: 0xE64AF8
	// RVA: 0x187EE08 Offset: 0x187EE08 VA: 0x187EE08
	private void <ReloadUser>b__52_0(Task task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B08 Offset: 0xE64B08 VA: 0xE64B08
	// RVA: 0x187EEA0 Offset: 0x187EEA0 VA: 0x187EEA0
	private void <GetUserToken>b__53_0(Task<string> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B18 Offset: 0xE64B18 VA: 0xE64B18
	// RVA: 0x187EF5C Offset: 0x187EF5C VA: 0x187EF5C
	private void <UnlinkEmailAsync>b__55_0(Task<FirebaseUser> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B28 Offset: 0xE64B28 VA: 0xE64B28
	// RVA: 0x187EFC4 Offset: 0x187EFC4 VA: 0x187EFC4
	private void <DeleteUserAsync>b__57_0(Task task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B38 Offset: 0xE64B38 VA: 0xE64B38
	// RVA: 0x187F02C Offset: 0x187F02C VA: 0x187F02C
	private void <DisplayProvidersForEmail>b__58_0(Task<IEnumerable<string>> authTask) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B48 Offset: 0xE64B48 VA: 0xE64B48
	// RVA: 0x187F2E0 Offset: 0x187F2E0 VA: 0x187F2E0
	private void <SendPasswordResetEmail>b__59_0(Task authTask) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B58 Offset: 0xE64B58 VA: 0xE64B58
	// RVA: 0x187F378 Offset: 0x187F378 VA: 0x187F378
	private void <SignInWithProvider>b__61_0(Task<SignInResult> signin_task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B68 Offset: 0xE64B68 VA: 0xE64B68
	// RVA: 0x187F4B8 Offset: 0x187F4B8 VA: 0x187F4B8
	private void <ReauthenticateWithProvider>b__62_0(Task<SignInResult> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B78 Offset: 0xE64B78 VA: 0xE64B78
	// RVA: 0x187F620 Offset: 0x187F620 VA: 0x187F620
	private void <LinkWithProvider>b__63_0(Task<SignInResult> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B88 Offset: 0xE64B88 VA: 0xE64B88
	// RVA: 0x187F788 Offset: 0x187F788 VA: 0x187F788
	private void <UnlinkUser>b__64_0(Task<FirebaseUser> task) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64B98 Offset: 0xE64B98 VA: 0xE64B98
	// RVA: 0x187F7E0 Offset: 0x187F7E0 VA: 0x187F7E0
	private void <VerifyPhoneNumber>b__65_0(Credential cred) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64BA8 Offset: 0xE64BA8 VA: 0xE64BA8
	// RVA: 0x187F904 Offset: 0x187F904 VA: 0x187F904
	private void <VerifyPhoneNumber>b__65_1(string error) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64BB8 Offset: 0xE64BB8 VA: 0xE64BB8
	// RVA: 0x187F970 Offset: 0x187F970 VA: 0x187F970
	private void <VerifyPhoneNumber>b__65_2(string id, ForceResendingToken token) { }

	[CompilerGeneratedAttribute] // RVA: 0xE64BC8 Offset: 0xE64BC8 VA: 0xE64BC8
	// RVA: 0x187F9D0 Offset: 0x187F9D0 VA: 0x187F9D0
	private void <VerifyPhoneNumber>b__65_3(string id) { }
}

// Namespace: 
