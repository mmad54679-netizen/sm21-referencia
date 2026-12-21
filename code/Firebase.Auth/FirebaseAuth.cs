// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 362505-362685

public sealed class FirebaseAuth : IDisposable // TypeDefIndex: 6334
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20
	private FirebaseApp appProxy; // 0x28
	private IntPtr appCPtr; // 0x30
	private IntPtr authStateListener; // 0x38
	private IntPtr idTokenListener; // 0x40
	private FirebaseUser currentUser; // 0x48
	private EventHandler stateChangedImpl; // 0x50
	private EventHandler idTokenChangedImpl; // 0x58
	private bool persistentLoaded; // 0x60
	private static Dictionary<IntPtr, FirebaseAuth> appCPtrToAuth; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE0DD4C Offset: 0xE0DD4C VA: 0xE0DD4C
	private static FirebaseAuth.StateChangedDelegate <>f__mg$cache0; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE0DD5C Offset: 0xE0DD5C VA: 0xE0DD5C
	private static FirebaseAuth.StateChangedDelegate <>f__mg$cache1; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0DD6C Offset: 0xE0DD6C VA: 0xE0DD6C
	private static Action<FirebaseAuth> <>f__am$cache0; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0DD7C Offset: 0xE0DD7C VA: 0xE0DD7C
	private static Action<FirebaseAuth> <>f__am$cache1; // 0x20

	// Properties
	public static FirebaseAuth DefaultInstance { get; }
	public FirebaseApp App { get; }
	public FirebaseUser CurrentUser { get; }
	internal FirebaseUser CurrentUserInternal { get; }

	// Methods

	// RVA: 0x2555B00 Offset: 0x2555B00 VA: 0x2555B00
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x254DF08 Offset: 0x254DF08 VA: 0x254DF08
	internal static HandleRef getCPtr(FirebaseAuth obj) { }

	// RVA: 0x2555B64 Offset: 0x2555B64 VA: 0x2555B64 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2555BCC Offset: 0x2555BCC VA: 0x2555BCC Slot: 4
	public void Dispose() { }

	// RVA: 0x2555EF0 Offset: 0x2555EF0 VA: 0x2555EF0
	public Task<SignInResult> SignInWithProviderAsync(FederatedAuthProvider provider) { }

	// RVA: 0x2556188 Offset: 0x2556188 VA: 0x2556188
	private static FirebaseAuth ProxyFromAppCPtr(IntPtr appCPtr) { }

	// RVA: 0x255600C Offset: 0x255600C VA: 0x255600C
	private void ThrowIfNull() { }

	// RVA: 0x25562AC Offset: 0x25562AC VA: 0x25562AC
	public static FirebaseAuth GetAuth(FirebaseApp app) { }

	// RVA: 0x25566E0 Offset: 0x25566E0 VA: 0x25566E0
	private void OnAppDisposed(object sender, EventArgs eventArgs) { }

	// RVA: 0x2555BD0 Offset: 0x2555BD0 VA: 0x2555BD0
	private void DisposeInternal() { }

	// RVA: 0x2556914 Offset: 0x2556914 VA: 0x2556914
	private static void ForwardStateChange(IntPtr appCPtr, Action<FirebaseAuth> stateChangeClosure) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E3E0 Offset: 0xE0E3E0 VA: 0xE0E3E0
	// RVA: 0x2555918 Offset: 0x2555918 VA: 0x2555918
	internal static void StateChangedFunction(IntPtr appCPtr) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE0E444 Offset: 0xE0E444 VA: 0xE0E444
	// RVA: 0x2555A0C Offset: 0x2555A0C VA: 0x2555A0C
	internal static void IdTokenChangedFunction(IntPtr appCPtr) { }

	// RVA: 0x2556AC0 Offset: 0x2556AC0 VA: 0x2556AC0
	public static FirebaseAuth get_DefaultInstance() { }

	// RVA: 0x2556B50 Offset: 0x2556B50 VA: 0x2556B50
	public FirebaseApp get_App() { }

	// RVA: 0x2556B58 Offset: 0x2556B58 VA: 0x2556B58
	public void add_StateChanged(EventHandler value) { }

	// RVA: 0x2556CAC Offset: 0x2556CAC VA: 0x2556CAC
	public void remove_StateChanged(EventHandler value) { }

	// RVA: 0x2556C08 Offset: 0x2556C08 VA: 0x2556C08
	private void add_stateChangedImpl(EventHandler value) { }

	// RVA: 0x2556CB0 Offset: 0x2556CB0 VA: 0x2556CB0
	private void remove_stateChangedImpl(EventHandler value) { }

	// RVA: 0x2556D54 Offset: 0x2556D54 VA: 0x2556D54
	public void add_IdTokenChanged(EventHandler value) { }

	// RVA: 0x2556EA8 Offset: 0x2556EA8 VA: 0x2556EA8
	public void remove_IdTokenChanged(EventHandler value) { }

	// RVA: 0x2556E04 Offset: 0x2556E04 VA: 0x2556E04
	private void add_idTokenChangedImpl(EventHandler value) { }

	// RVA: 0x2556EAC Offset: 0x2556EAC VA: 0x2556EAC
	private void remove_idTokenChangedImpl(EventHandler value) { }

	// RVA: 0x2556F50 Offset: 0x2556F50 VA: 0x2556F50
	public Task<IEnumerable<string>> FetchProvidersForEmailAsync(string email) { }

	// RVA: 0x255714C Offset: 0x255714C VA: 0x255714C
	private FirebaseUser UpdateCurrentUser(FirebaseUser proxy) { }

	// RVA: 0x25572EC Offset: 0x25572EC VA: 0x25572EC
	public FirebaseUser get_CurrentUser() { }

	// RVA: 0x2557448 Offset: 0x2557448 VA: 0x2557448
	public Task<FirebaseUser> SignInWithCredentialAsync(Credential credential) { }

	// RVA: 0x255765C Offset: 0x255765C VA: 0x255765C
	public Task<SignInResult> SignInAndRetrieveDataWithCredentialAsync(Credential credential) { }

	// RVA: 0x2557870 Offset: 0x2557870 VA: 0x2557870
	public Task<FirebaseUser> SignInAnonymouslyAsync() { }

	// RVA: 0x2557A60 Offset: 0x2557A60 VA: 0x2557A60
	public Task<FirebaseUser> SignInWithEmailAndPasswordAsync(string email, string password) { }

	// RVA: 0x2557C78 Offset: 0x2557C78 VA: 0x2557C78
	public Task<FirebaseUser> CreateUserWithEmailAndPasswordAsync(string email, string password) { }

	// RVA: 0x2557E90 Offset: 0x2557E90 VA: 0x2557E90
	private void CompleteFirebaseUserTask(Task<FirebaseUser> task, TaskCompletionSource<FirebaseUser> taskCompletionSource) { }

	// RVA: 0x2557F94 Offset: 0x2557F94 VA: 0x2557F94
	private void CompleteSignInResultTask(Task<SignInResult> task, TaskCompletionSource<SignInResult> taskCompletionSource) { }

	// RVA: 0x2557068 Offset: 0x2557068 VA: 0x2557068
	internal Task<FetchProvidersResult> FetchProvidersForEmailInternalAsync(string email) { }

	// RVA: 0x2557564 Offset: 0x2557564 VA: 0x2557564
	internal Task<FirebaseUser> SignInWithCredentialInternalAsync(Credential credential) { }

	// RVA: 0x2556090 Offset: 0x2556090 VA: 0x2556090
	internal Task<SignInResult> SignInWithProviderInternalAsync(FederatedAuthProvider provider) { }

	// RVA: 0x2557778 Offset: 0x2557778 VA: 0x2557778
	internal Task<SignInResult> SignInAndRetrieveDataWithCredentialInternalAsync(Credential credential) { }

	// RVA: 0x2557984 Offset: 0x2557984 VA: 0x2557984
	internal Task<FirebaseUser> SignInAnonymouslyInternalAsync() { }

	// RVA: 0x2557B8C Offset: 0x2557B8C VA: 0x2557B8C
	internal Task<FirebaseUser> SignInWithEmailAndPasswordInternalAsync(string email, string password) { }

	// RVA: 0x2557DA4 Offset: 0x2557DA4 VA: 0x2557DA4
	internal Task<FirebaseUser> CreateUserWithEmailAndPasswordInternalAsync(string email, string password) { }

	// RVA: 0x2558694 Offset: 0x2558694 VA: 0x2558694
	public void SignOut() { }

	// RVA: 0x2558728 Offset: 0x2558728 VA: 0x2558728
	public Task SendPasswordResetEmailAsync(string email) { }

	// RVA: 0x25587F4 Offset: 0x25587F4 VA: 0x25587F4
	internal static FirebaseAuth GetAuthInternal(FirebaseApp app, out InitResult init_result_out) { }

	// RVA: 0x2556854 Offset: 0x2556854 VA: 0x2556854
	internal static void ReleaseReferenceInternal(FirebaseAuth instance) { }

	// RVA: 0x2557354 Offset: 0x2557354 VA: 0x2557354
	internal FirebaseUser get_CurrentUserInternal() { }

	// RVA: 0x25589AC Offset: 0x25589AC VA: 0x25589AC
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0E4A8 Offset: 0xE0E4A8 VA: 0xE0E4A8
	// RVA: 0x2558A20 Offset: 0x2558A20 VA: 0x2558A20
	private static void <StateChangedFunction>m__0(FirebaseAuth auth) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0E4B8 Offset: 0xE0E4B8 VA: 0xE0E4B8
	// RVA: 0x2558B50 Offset: 0x2558B50 VA: 0x2558B50
	private static void <IdTokenChangedFunction>m__1(FirebaseAuth auth) { }
}

// Namespace: 
