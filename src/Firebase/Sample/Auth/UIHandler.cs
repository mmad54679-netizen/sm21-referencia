using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Auth;
using UnityEngine;

namespace Firebase.Sample.Auth;

public class UIHandler : MonoBehaviour
{
	private class ScopedGuiEnabledModifier : IDisposable
	{
		private bool wasEnabled;

		public ScopedGuiEnabledModifier(bool newValue)
		{
			throw null;
		}

		public void Dispose()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public UIHandler _003C_003E4__this;

		public string newDisplayName;

		public _003C_003Ec__DisplayClass41_0()
		{
			throw null;
		}

		internal Task _003CCreateUserWithEmailAsync_003Eb__0(Task<FirebaseUser> task)
		{
			throw null;
		}
	}

	protected FirebaseAuth auth;

	protected FirebaseAuth otherAuth;

	protected Dictionary<string, FirebaseUser> userByAuth;

	public GUISkin fb_GUISkin;

	private string logText;

	protected string email;

	protected string password;

	protected string displayName;

	protected string phoneNumber;

	protected string receivedCode;

	protected string scope1;

	protected string scope2;

	protected string customParameterKey1;

	protected string customParameterValue1;

	protected string customParameterKey2;

	protected string customParameterValue2;

	protected bool signInAndFetchProfile;

	private bool fetchingToken;

	public bool usePasswordInput;

	private Vector2 controlsScrollViewVector;

	private Vector2 scrollViewVector;

	private bool UIEnabled;

	private uint phoneAuthTimeoutMs;

	private string phoneAuthVerificationId;

	private AppOptions otherAuthOptions;

	private const int kMaxLogSize = 16382;

	private DependencyStatus dependencyStatus;

	protected bool HasOtherAuth
	{
		get
		{
			throw null;
		}
	}

	public virtual void Start()
	{
		throw null;
	}

	protected void InitializeFirebase()
	{
		throw null;
	}

	protected virtual void Update()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	private void DisableUI()
	{
		throw null;
	}

	private void EnableUI()
	{
		throw null;
	}

	public void DebugLog(string s)
	{
		throw null;
	}

	protected void DisplayProfile<T>(IDictionary<T, object> profile, int indentLevel)
	{
		throw null;
	}

	protected void DisplaySignInResult(SignInResult result, int indentLevel)
	{
		throw null;
	}

	protected void DisplayUserInfo(IUserInfo userInfo, int indentLevel)
	{
		throw null;
	}

	protected void DisplayDetailedUserInfo(FirebaseUser user, int indentLevel)
	{
		throw null;
	}

	private void AuthStateChanged(object sender, EventArgs eventArgs)
	{
		throw null;
	}

	private void IdTokenChanged(object sender, EventArgs eventArgs)
	{
		throw null;
	}

	protected bool LogTaskCompletion(Task task, string operation)
	{
		throw null;
	}

	public Task CreateUserWithEmailAsync()
	{
		throw null;
	}

	public Task UpdateUserProfileAsync(string newDisplayName = null)
	{
		throw null;
	}

	public Task SigninWithEmailAsync()
	{
		throw null;
	}

	public Task SigninWithEmailCredentialAsync()
	{
		throw null;
	}

	public Task SigninAnonymouslyAsync()
	{
		throw null;
	}

	public void AuthenticateToGameCenter()
	{
		throw null;
	}

	public Task SignInWithGameCenterAsync()
	{
		throw null;
	}

	private void HandleSignInWithUser(Task<FirebaseUser> task)
	{
		throw null;
	}

	private void HandleSignInWithSignInResult(Task<SignInResult> task)
	{
		throw null;
	}

	protected Task LinkWithEmailCredentialAsync()
	{
		throw null;
	}

	protected Task ReauthenticateAsync()
	{
		throw null;
	}

	public void ReloadUser()
	{
		throw null;
	}

	public void GetUserToken()
	{
		throw null;
	}

	private void GetUserInfo()
	{
		throw null;
	}

	protected Task UnlinkEmailAsync()
	{
		throw null;
	}

	protected void SignOut()
	{
		throw null;
	}

	protected Task DeleteUserAsync()
	{
		throw null;
	}

	protected void DisplayProvidersForEmail()
	{
		throw null;
	}

	protected void SendPasswordResetEmail()
	{
		throw null;
	}

	protected FederatedOAuthProvider BuildFederatedOAuthProvider(string providerId)
	{
		throw null;
	}

	protected void SignInWithProvider(string providerId)
	{
		throw null;
	}

	protected void ReauthenticateWithProvider(string providerId)
	{
		throw null;
	}

	protected void LinkWithProvider(string providerId)
	{
		throw null;
	}

	protected void UnlinkUser(string providerId)
	{
		throw null;
	}

	protected void VerifyPhoneNumber()
	{
		throw null;
	}

	protected void VerifyReceivedPhoneCode()
	{
		throw null;
	}

	protected void SwapAuthFocus()
	{
		throw null;
	}

	private void GUIDisplayGameCenterControls()
	{
		throw null;
	}

	private void GUIDisplayLog()
	{
		throw null;
	}

	private void GUIDisplayControls()
	{
		throw null;
	}

	protected virtual void GUIDisplayCustomControls()
	{
		throw null;
	}

	private void OnGUI()
	{
		throw null;
	}

	public UIHandler()
	{
		throw null;
	}

	private void _003CStart_003Eb__27_0(Task<DependencyStatus> task)
	{
		throw null;
	}

	private void _003CIdTokenChanged_003Eb__39_0(Task<string> task)
	{
		throw null;
	}

	private void _003CUpdateUserProfileAsync_003Eb__42_0(Task task)
	{
		throw null;
	}

	private Task _003CSignInWithGameCenterAsync_003Eb__47_0(Task<Credential> task)
	{
		throw null;
	}

	private void _003CLinkWithEmailCredentialAsync_003Eb__50_0(Task<SignInResult> task)
	{
		throw null;
	}

	private void _003CLinkWithEmailCredentialAsync_003Eb__50_1(Task<FirebaseUser> task)
	{
		throw null;
	}

	private void _003CReauthenticateAsync_003Eb__51_0(Task<SignInResult> task)
	{
		throw null;
	}

	private void _003CReauthenticateAsync_003Eb__51_1(Task task)
	{
		throw null;
	}

	private void _003CReloadUser_003Eb__52_0(Task task)
	{
		throw null;
	}

	private void _003CGetUserToken_003Eb__53_0(Task<string> task)
	{
		throw null;
	}

	private void _003CUnlinkEmailAsync_003Eb__55_0(Task<FirebaseUser> task)
	{
		throw null;
	}

	private void _003CDeleteUserAsync_003Eb__57_0(Task task)
	{
		throw null;
	}

	private void _003CDisplayProvidersForEmail_003Eb__58_0(Task<IEnumerable<string>> authTask)
	{
		throw null;
	}

	private void _003CSendPasswordResetEmail_003Eb__59_0(Task authTask)
	{
		throw null;
	}

	private void _003CSignInWithProvider_003Eb__61_0(Task<SignInResult> signin_task)
	{
		throw null;
	}

	private void _003CReauthenticateWithProvider_003Eb__62_0(Task<SignInResult> task)
	{
		throw null;
	}

	private void _003CLinkWithProvider_003Eb__63_0(Task<SignInResult> task)
	{
		throw null;
	}

	private void _003CUnlinkUser_003Eb__64_0(Task<FirebaseUser> task)
	{
		throw null;
	}

	private void _003CVerifyPhoneNumber_003Eb__65_0(Credential cred)
	{
		throw null;
	}

	private void _003CVerifyPhoneNumber_003Eb__65_1(string error)
	{
		throw null;
	}

	private void _003CVerifyPhoneNumber_003Eb__65_2(string id, ForceResendingToken token)
	{
		throw null;
	}

	private void _003CVerifyPhoneNumber_003Eb__65_3(string id)
	{
		throw null;
	}
}
