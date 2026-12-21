using System;
using System.Collections.Generic;
using UnityEngine;

namespace GooglePlayGames.Android;

internal class AndroidTokenClient : TokenClient
{
	private class ResultCallbackProxy : AndroidJavaProxy
	{
		private Action<AndroidJavaObject> mCallback;

		public ResultCallbackProxy(Action<AndroidJavaObject> callback)
		{
			throw null;
		}

		public void onResult(AndroidJavaObject tokenResult)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__21_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CSignout_003Eb__21_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public AndroidTokenClient _003C_003E4__this;

		public bool silent;

		public Action<int> callback;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CFetchTokens_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public AndroidTokenClient _003C_003E4__this;

		public Action<int> callback;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}

		internal void _003CDoFetchToken_003Eb__0(AndroidJavaObject tokenResult)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public AndroidTokenClient _003C_003E4__this;

		public bool reAuthenticateIfNeeded;

		public Action<string> callback;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal void _003CGetAnotherServerAuthCode_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public Action<string> callback;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CDoGetAnotherServerAuthCode_003Eb__0(AndroidJavaObject tokenResult)
		{
			throw null;
		}
	}

	private const string TokenFragmentClass = "com.google.games.bridge.TokenFragment";

	private bool requestEmail;

	private bool requestAuthCode;

	private bool requestIdToken;

	private List<string> oauthScopes;

	private string webClientId;

	private bool forceRefresh;

	private bool hidePopups;

	private string accountName;

	private string email;

	private string authCode;

	private string idToken;

	public static AndroidJavaObject CreateInvisibleView()
	{
		throw null;
	}

	public static AndroidJavaObject GetActivity()
	{
		throw null;
	}

	public void SetRequestAuthCode(bool flag, bool forceRefresh)
	{
		throw null;
	}

	public void SetRequestEmail(bool flag)
	{
		throw null;
	}

	public void SetRequestIdToken(bool flag)
	{
		throw null;
	}

	public void SetWebClientId(string webClientId)
	{
		throw null;
	}

	public void SetHidePopups(bool flag)
	{
		throw null;
	}

	public void SetAccountName(string accountName)
	{
		throw null;
	}

	public void AddOauthScopes(string[] scopes)
	{
		throw null;
	}

	public void Signout()
	{
		throw null;
	}

	public string GetEmail()
	{
		throw null;
	}

	public string GetAuthCode()
	{
		throw null;
	}

	public string GetIdToken()
	{
		throw null;
	}

	public void FetchTokens(bool silent, Action<int> callback)
	{
		throw null;
	}

	private void DoFetchToken(bool silent, Action<int> callback)
	{
		throw null;
	}

	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
		throw null;
	}

	private void DoGetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
		throw null;
	}

	public AndroidTokenClient()
	{
		throw null;
	}
}
