using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Messaging;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FirebaseController : MonoBehaviour
{
	[StructLayout(3)]
	private struct _003CInitialise_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FirebaseController _003C_003E4__this;

		private TaskAwaiter<DependencyStatus> _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public FirebaseUser firebaseUser;

		public FirebaseController _003C_003E4__this;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_1
	{
		public bool SuccesfullAnonLogin;

		public string errorMsgAnon;

		public _003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass31_1()
		{
			throw null;
		}

		internal void _003CAuthWithFirebaseUserAnonymous_003Eb__1(Task<FirebaseUser> task)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CAuthWithFirebaseUserAnonymous_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FirebaseController _003C_003E4__this;

		private _003C_003Ec__DisplayClass31_1 _003C_003E8__1;

		private _003C_003Ec__DisplayClass31_0 _003C_003E8__2;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public FirebaseController _003C_003E4__this;

		public bool requiresLink;

		public bool requiresReset;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CRetryLogin_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public FirebaseUser firebaseUser;

		public FirebaseController _003C_003E4__this;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_1
	{
		public bool successfulAnonCreate;

		public string errorMsgNewUser;

		public _003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass33_1()
		{
			throw null;
		}

		internal void _003CGenerateNewAnon_003Eb__0(Task<FirebaseUser> task)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CGenerateNewAnon_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FirebaseController _003C_003E4__this;

		private _003C_003Ec__DisplayClass33_1 _003C_003E8__1;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public bool sucessfullUnlink;

		public string errormsg;

		public FirebaseController _003C_003E4__this;

		public string providerID;

		public UnityAction _003C_003E9__1;

		public _003C_003Ec__DisplayClass40_0()
		{
			throw null;
		}

		internal void _003CUnlinkUserFromProvider_003Eb__0(Task<FirebaseUser> task)
		{
			throw null;
		}

		internal void _003CUnlinkUserFromProvider_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public FirebaseController _003C_003E4__this;

		public bool linkAccount;

		public bool requiresReset;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal void _003CAndroidLogin_003Eb__0(bool success, string reason)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public FirebaseController _003C_003E4__this;

		public Credential credential;

		public bool requiresReset;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal void _003CLoginFireBaseAccount_003Eb__0(Task<FirebaseUser> task)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public FirebaseController _003C_003E4__this;

		public Credential credential;

		public bool requiresReset;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CLinkFireBaseAccount_003Eb__0(Task<FirebaseUser> task)
		{
			throw null;
		}
	}

	private sealed class _003CByPassLoadScreenTimeOut_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FirebaseController _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CByPassLoadScreenTimeOut_003Ed__50(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CReFetchFireBaseValues_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public FirebaseController _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public FirebaseAuth auth;

	public int SocialLoginTimeout;

	public int linkScreenID;

	public int linkScreenOpts;

	public string linkModal;

	private string requireLinkingPref;

	private const string linkPrefix = "https://soccermanager2021.page.link/";

	private const string DEEPLINK_SPOTLIGHT = "https://soccermanager2021.page.link/spotlight";

	private const string DEEPLINK_SHOP = "https://soccermanager2021.page.link/shop";

	public const string DEEPLINK_LEADERBOARD = "https://soccermanager2021.page.link/leaderboard";

	private const float FIREBASE_TIMEOUT_TIME = 7f;

	protected Dictionary<string, FirebaseUser> userByAuth;

	public string CurrentSignInProvider;

	public static FirebaseController Instance;

	private bool remoteConfigFetched;

	public bool FirebaseReady;

	private bool onTokenReceivedSet;

	private bool onMessageRecievedSet;

	private bool onDynamicLinkReceivedSet;

	private bool onAuthStateSet;

	public bool GameFirstTimeRunSetUpDone;

	public Text CountDownText;

	private Dictionary<string, object> oldFireBaseValues;

	public string tokenLocalSave;

	public void Awake()
	{
		throw null;
	}

	public void Initialise()
	{
		throw null;
	}

	protected bool LogTaskCompletion(Task task, string operation)
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	private void AuthStateChanged(object sender, EventArgs eventArgs)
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

	public void LogConsole(string log)
	{
		throw null;
	}

	public void StartAuthProcess()
	{
		throw null;
	}

	public void AuthWithFirebaseUserAnonymous()
	{
		throw null;
	}

	public void RetryLogin(bool requiresLink, bool requiresReset)
	{
		throw null;
	}

	public void GenerateNewAnon()
	{
		throw null;
	}

	public bool GooglePlayIsConnectedAndLinked()
	{
		throw null;
	}

	public bool CheckIfAccountLinkedSpecfic(string ProviderIDToCheck)
	{
		throw null;
	}

	public bool CheckIfAccountLinkedOverall()
	{
		throw null;
	}

	public void UnlinkAllProvidersCurrentAccount()
	{
		throw null;
	}

	public void SignOutOfAllProviders()
	{
		throw null;
	}

	public void FireBaseAuthSignout(bool generateNewAnon)
	{
		throw null;
	}

	private void UnlinkUserFromProvider(string providerID)
	{
		throw null;
	}

	public string GetAndroidAuthCode()
	{
		throw null;
	}

	public void UpdateLoginDeclinePref(bool booleanValue)
	{
		throw null;
	}

	public bool HasUserDeclinedLogin()
	{
		throw null;
	}

	public void AndroidLogin(bool linkAccount, bool requiresReset = false)
	{
		throw null;
	}

	public void LoginFireBaseAccount(Credential credential, bool requiresReset = false)
	{
		throw null;
	}

	public void LinkFireBaseAccount(Credential credential, bool requiresReset = false)
	{
		throw null;
	}

	public AuthError GetAuthError(Task task)
	{
		throw null;
	}

	public void HandleAuthError(AuthError authError, Credential credentials, bool requiresLinking, bool requiresReset = false)
	{
		throw null;
	}

	public bool IsGooglePlayGamesLoggedIn()
	{
		throw null;
	}

	private IEnumerator ByPassLoadScreenTimeOut()
	{
		throw null;
	}

	public void GetCurrentFireBaseValuesForCompare()
	{
		throw null;
	}

	public bool CompareOldFireBaseValues()
	{
		throw null;
	}

	public void CompareDefaultsToPulledDown()
	{
		throw null;
	}

	private void SetupRemoteConfig()
	{
		throw null;
	}

	public Task ReFetchFireBaseValues()
	{
		throw null;
	}

	private void RemoteConfigFetchComplete(Task fetchTask)
	{
		throw null;
	}

	public string GetRemoteConfigValue(RemoteKeys key, string defaultValue)
	{
		throw null;
	}

	public bool GetRemoteConfigValue(RemoteKeys key, bool defaultValue)
	{
		throw null;
	}

	public double GetRemoteConfigValue(RemoteKeys key, double defaultValue)
	{
		throw null;
	}

	public long GetRemoteConfigValue(RemoteKeys key, long defaultValue)
	{
		throw null;
	}

	private void OnDynamicLink(object sender, EventArgs args)
	{
		throw null;
	}

	public void OnTokenReceived(object sender, TokenReceivedEventArgs token)
	{
		throw null;
	}

	public void OnMessageReceived(object sender, MessageReceivedEventArgs e)
	{
		throw null;
	}

	public void SetDeeplinkInfo(string eventStr)
	{
		throw null;
	}

	public T GetRemoteDefaultValue<T>(string defaultValueName)
	{
		throw null;
	}

	public RemoteKeys ConvertToRemoteKey(string remoteKeyString)
	{
		throw null;
	}

	public FirebaseController()
	{
		throw null;
	}

	private void _003CAuthWithFirebaseUserAnonymous_003Eb__31_2()
	{
		throw null;
	}

	private void _003CAuthWithFirebaseUserAnonymous_003Eb__31_0()
	{
		throw null;
	}

	private void _003CAuthWithFirebaseUserAnonymous_003Eb__31_3()
	{
		throw null;
	}

	private void _003CGenerateNewAnon_003Eb__33_1()
	{
		throw null;
	}

	private void _003CGenerateNewAnon_003Eb__33_2()
	{
		throw null;
	}
}
