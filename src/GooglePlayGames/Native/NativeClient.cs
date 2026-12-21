using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.Native;

public class NativeClient : IPlayGamesClient
{
	private enum AuthState
	{
		Unauthenticated,
		Authenticated
	}

	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public NativeClient _003C_003E4__this;

		public Action<bool, string> callback;

		public _003C_003Ec__DisplayClass21_0()
		{
			throw null;
		}

		internal void _003CAuthenticate_003Eb__0(int result)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action<GooglePlayGames.BasicApi.Achievement[]> _003C_003E9__21_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CAuthenticate_003Eb__21_1(GooglePlayGames.BasicApi.Achievement[] ignore)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass22_0<T>
	{
		public Action<T> callback;

		public _003C_003Ec__DisplayClass22_0()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__1(T result)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec__22<T>
	{
		public static readonly _003C_003Ec__22<T> _003C_003E9;

		public static Action<T> _003C_003E9__22_0;

		static _003C_003Ec__22()
		{
			throw null;
		}

		public _003C_003Ec__22()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__22_0(T _003Cp0_003E)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_0<T, S>
	{
		public Action<T, S> callback;

		public T data;

		public S msg;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal void _003CInvokeCallbackOnGameThread_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0<T>
	{
		public Action<T> callback;

		public T data;

		public _003C_003Ec__DisplayClass24_0()
		{
			throw null;
		}

		internal void _003CInvokeCallbackOnGameThread_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public Action<Invitation, bool> currentHandler;

		public Invitation invite;

		public bool shouldAutolaunch;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal void _003CHandleInvitation_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public Action<bool> callback;

		public NativeClient _003C_003E4__this;

		public Action _003C_003E9__3;

		public Action _003C_003E9__4;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal void _003CLoadFriends_003Eb__0()
		{
			throw null;
		}

		internal void _003CLoadFriends_003Eb__1()
		{
			throw null;
		}

		internal void _003CLoadFriends_003Eb__2(ResponseStatus status, List<GooglePlayGames.BasicApi.Multiplayer.Player> players)
		{
			throw null;
		}

		internal void _003CLoadFriends_003Eb__3()
		{
			throw null;
		}

		internal void _003CLoadFriends_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public uint currentAuthGeneration;

		public NativeClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal void _003CHandleAuthTransition_003Eb__0(GooglePlayGames.Native.PInvoke.PlayerManager.FetchSelfResponse results)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public NativeClient _003C_003E4__this;

		public Gravity gravity;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CSetGravityForPopups_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass44_0
	{
		public NativeClient _003C_003E4__this;

		public Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback;

		public _003C_003Ec__DisplayClass44_0()
		{
			throw null;
		}

		internal void _003CGetPlayerStats_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public Action<IUserProfile[]> callback;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal void _003CLoadUsers_003Eb__0(NativePlayer[] nativeUsers)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_1
	{
		public IUserProfile[] users;

		public _003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass45_1()
		{
			throw null;
		}

		internal void _003CLoadUsers_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public Action<GooglePlayGames.BasicApi.Achievement[]> callback;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CLoadAchievements_003Eb__0(GooglePlayGames.Native.PInvoke.AchievementManager.FetchAllResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public Action<UIStatus> cb;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}

		internal void _003CShowAchievementsUI_003Eb__0(CommonErrorStatus.UIStatus result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public Action<UIStatus> cb;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CShowLeaderboardUI_003Eb__0(CommonErrorStatus.UIStatus result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass63_0
	{
		public InvitationReceivedDelegate invitationDelegate;

		public _003C_003Ec__DisplayClass63_0()
		{
			throw null;
		}

		internal void _003CRegisterInvitationDelegate_003Eb__0(Invitation invitation, bool autoAccept)
		{
			throw null;
		}
	}

	private readonly IClientImpl clientImpl;

	private readonly object GameServicesLock;

	private readonly object AuthStateLock;

	private readonly PlayGamesClientConfiguration mConfiguration;

	private GooglePlayGames.Native.PInvoke.GameServices mServices;

	private NativeTurnBasedMultiplayerClient mTurnBasedClient;

	private NativeRealtimeMultiplayerClient mRealTimeClient;

	private ISavedGameClient mSavedGameClient;

	private IEventsClient mEventsClient;

	private IVideoClient mVideoClient;

	private TokenClient mTokenClient;

	private Action<Invitation, bool> mInvitationDelegate;

	private GooglePlayGames.BasicApi.Multiplayer.Player mUser;

	private List<GooglePlayGames.BasicApi.Multiplayer.Player> mFriends;

	private Action<bool, string> mPendingAuthCallbacks;

	private AuthState mAuthState;

	private uint mAuthGeneration;

	private bool friendsLoading;

	internal NativeClient(PlayGamesClientConfiguration configuration, IClientImpl clientImpl)
	{
		throw null;
	}

	private GooglePlayGames.Native.PInvoke.GameServices GameServices()
	{
		throw null;
	}

	public void Authenticate(Action<bool, string> callback, bool silent)
	{
		throw null;
	}

	private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback)
	{
		throw null;
	}

	private static void InvokeCallbackOnGameThread<T, S>(Action<T, S> callback, T data, S msg)
	{
		throw null;
	}

	private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data)
	{
		throw null;
	}

	private void InitializeGameServices()
	{
		throw null;
	}

	private void InitializeTokenClient()
	{
		throw null;
	}

	internal void HandleInvitation(Types.MultiplayerEvent eventType, string invitationId, GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation)
	{
		throw null;
	}

	public string GetUserEmail()
	{
		throw null;
	}

	public string GetIdToken()
	{
		throw null;
	}

	public string GetServerAuthCode()
	{
		throw null;
	}

	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback)
	{
		throw null;
	}

	public bool IsAuthenticated()
	{
		throw null;
	}

	public void LoadFriends(Action<bool> callback)
	{
		throw null;
	}

	public IUserProfile[] GetFriends()
	{
		throw null;
	}

	private void MaybeFinishAuthentication()
	{
		throw null;
	}

	private void PopulateUser(uint authGeneration, GooglePlayGames.Native.PInvoke.PlayerManager.FetchSelfResponse response)
	{
		throw null;
	}

	private void HandleAuthTransition(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status)
	{
		throw null;
	}

	private void ToUnauthenticated()
	{
		throw null;
	}

	public void SignOut()
	{
		throw null;
	}

	public string GetUserId()
	{
		throw null;
	}

	public string GetUserDisplayName()
	{
		throw null;
	}

	public string GetUserImageUrl()
	{
		throw null;
	}

	public void SetGravityForPopups(Gravity gravity)
	{
		throw null;
	}

	public void GetPlayerStats(Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback)
	{
		throw null;
	}

	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
		throw null;
	}

	public void LoadAchievements(Action<GooglePlayGames.BasicApi.Achievement[]> callback)
	{
		throw null;
	}

	public void UnlockAchievement(string achId, Action<bool> callback)
	{
		throw null;
	}

	public void RevealAchievement(string achId, Action<bool> callback)
	{
		throw null;
	}

	public void IncrementAchievement(string achId, int steps, Action<bool> callback)
	{
		throw null;
	}

	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback)
	{
		throw null;
	}

	public void ShowAchievementsUI(Action<UIStatus> cb)
	{
		throw null;
	}

	public int LeaderboardMaxResults()
	{
		throw null;
	}

	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> cb)
	{
		throw null;
	}

	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	public void SubmitScore(string leaderboardId, long score, Action<bool> callback)
	{
		throw null;
	}

	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback)
	{
		throw null;
	}

	public IRealTimeMultiplayerClient GetRtmpClient()
	{
		throw null;
	}

	public ITurnBasedMultiplayerClient GetTbmpClient()
	{
		throw null;
	}

	public ISavedGameClient GetSavedGameClient()
	{
		throw null;
	}

	public IEventsClient GetEventsClient()
	{
		throw null;
	}

	public IVideoClient GetVideoClient()
	{
		throw null;
	}

	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
	{
		throw null;
	}

	public IntPtr GetApiClient()
	{
		throw null;
	}

	private void _003CInitializeGameServices_003Eb__25_0(Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match)
	{
		throw null;
	}

	private void _003CGetFriends_003Eb__34_0(bool ok)
	{
		throw null;
	}
}
