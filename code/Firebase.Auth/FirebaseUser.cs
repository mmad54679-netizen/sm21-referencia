// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 362922-363032

public sealed class FirebaseUser : IUserInfo, IDisposable // TypeDefIndex: 6348
{
	// Fields
	private bool swigCMemOwn; // 0x10
	private HandleRef swigCPtr; // 0x18
	internal FirebaseAuth authProxy; // 0x28

	// Properties
	public Uri PhotoUrl { get; }
	public string DisplayName { get; }
	public string Email { get; }
	public bool IsAnonymous { get; }
	public bool IsEmailVerified { get; }
	public string PhoneNumber { get; }
	internal string PhotoUrlInternal { get; }
	public IEnumerable<IUserInfo> ProviderData { get; }
	public string ProviderId { get; }
	public string UserId { get; }

	// Methods

	// RVA: 0x255895C Offset: 0x255895C VA: 0x255895C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x255727C Offset: 0x255727C VA: 0x255727C
	internal static HandleRef getCPtr(FirebaseUser obj) { }

	// RVA: 0x255915C Offset: 0x255915C VA: 0x255915C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x25566E4 Offset: 0x25566E4 VA: 0x25566E4 Slot: 9
	public void Dispose() { }

	// RVA: 0x25591C4 Offset: 0x25591C4 VA: 0x25591C4 Slot: 6
	public Uri get_PhotoUrl() { }

	// RVA: 0x25592D8 Offset: 0x25592D8 VA: 0x25592D8
	private void CompleteSignInResultTask(Task<SignInResult> task, TaskCompletionSource<SignInResult> taskCompletionSource) { }

	// RVA: 0x25593DC Offset: 0x25593DC VA: 0x25593DC
	public Task<SignInResult> ReauthenticateWithProviderAsync(FederatedAuthProvider provider) { }

	// RVA: 0x25594F8 Offset: 0x25594F8 VA: 0x25594F8
	private void ThrowIfNull() { }

	// RVA: 0x2559674 Offset: 0x2559674 VA: 0x2559674
	public Task<SignInResult> LinkWithProviderAsync(FederatedAuthProvider provider) { }

	// RVA: 0x2559888 Offset: 0x2559888 VA: 0x2559888
	public Task<string> TokenAsync(bool forceRefresh) { }

	// RVA: 0x2559974 Offset: 0x2559974 VA: 0x2559974
	public Task ReauthenticateAsync(Credential credential) { }

	// RVA: 0x2559A54 Offset: 0x2559A54 VA: 0x2559A54
	public Task<SignInResult> ReauthenticateAndRetrieveDataAsync(Credential credential) { }

	// RVA: 0x255957C Offset: 0x255957C VA: 0x255957C
	internal Task<SignInResult> ReauthenticateWithProviderInternalAsync(FederatedAuthProvider provider) { }

	// RVA: 0x2559B4C Offset: 0x2559B4C VA: 0x2559B4C
	public Task UpdateUserProfileAsync(UserProfile profile) { }

	// RVA: 0x2559C9C Offset: 0x2559C9C VA: 0x2559C9C
	public Task<FirebaseUser> LinkWithCredentialAsync(Credential credential) { }

	// RVA: 0x2559D94 Offset: 0x2559D94 VA: 0x2559D94
	public Task<SignInResult> LinkAndRetrieveDataWithCredentialAsync(Credential credential) { }

	// RVA: 0x2559790 Offset: 0x2559790 VA: 0x2559790
	internal Task<SignInResult> LinkWithProviderInternalAsync(FederatedAuthProvider provider) { }

	// RVA: 0x2559E8C Offset: 0x2559E8C VA: 0x2559E8C
	public Task<FirebaseUser> UnlinkAsync(string provider) { }

	// RVA: 0x2559F70 Offset: 0x2559F70 VA: 0x2559F70
	public Task ReloadAsync() { }

	// RVA: 0x255A034 Offset: 0x255A034 VA: 0x255A034
	public Task DeleteAsync() { }

	// RVA: 0x255A0F8 Offset: 0x255A0F8 VA: 0x255A0F8 Slot: 4
	public string get_DisplayName() { }

	// RVA: 0x255A194 Offset: 0x255A194 VA: 0x255A194 Slot: 5
	public string get_Email() { }

	// RVA: 0x255A230 Offset: 0x255A230 VA: 0x255A230
	public bool get_IsAnonymous() { }

	// RVA: 0x255A2CC Offset: 0x255A2CC VA: 0x255A2CC
	public bool get_IsEmailVerified() { }

	// RVA: 0x255A368 Offset: 0x255A368 VA: 0x255A368
	public string get_PhoneNumber() { }

	// RVA: 0x255923C Offset: 0x255923C VA: 0x255923C
	internal string get_PhotoUrlInternal() { }

	// RVA: 0x255A404 Offset: 0x255A404 VA: 0x255A404
	public IEnumerable<IUserInfo> get_ProviderData() { }

	// RVA: 0x255A814 Offset: 0x255A814 VA: 0x255A814 Slot: 7
	public string get_ProviderId() { }

	// RVA: 0x255A8B0 Offset: 0x255A8B0 VA: 0x255A8B0 Slot: 8
	public string get_UserId() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE0DC64 Offset: 0xE0DC64 VA: 0xE0DC64
