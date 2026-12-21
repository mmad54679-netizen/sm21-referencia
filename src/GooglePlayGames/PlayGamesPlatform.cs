using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesPlatform : ISocialPlatform
{
	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public Action<INearbyConnectionClient> callback;

		public _003C_003Ec__DisplayClass30_0()
		{
			throw null;
		}

		internal void _003CInitializeNearby_003Eb__0(INearbyConnectionClient client)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public Action<bool> callback;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal void _003CAuthenticate_003Eb__0(bool success, string msg)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public Action<string> callback;

		public PlayGamesPlatform _003C_003E4__this;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CGetAnotherServerAuthCode_003Eb__0(bool success, string msg)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public Action<bool> callback;

		public string achievementID;

		public double progress;

		public PlayGamesPlatform _003C_003E4__this;

		public _003C_003Ec__DisplayClass52_0()
		{
			throw null;
		}

		internal void _003CReportProgress_003Eb__0(Achievement[] ach)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass57_0
	{
		public Action<IAchievementDescription[]> callback;

		public _003C_003Ec__DisplayClass57_0()
		{
			throw null;
		}

		internal void _003CLoadAchievementDescriptions_003Eb__0(Achievement[] ach)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public Action<IAchievement[]> callback;

		public _003C_003Ec__DisplayClass58_0()
		{
			throw null;
		}

		internal void _003CLoadAchievements_003Eb__0(Achievement[] ach)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public Action<IScore[]> callback;

		public _003C_003Ec__DisplayClass62_0()
		{
			throw null;
		}

		internal void _003CLoadScores_003Eb__0(LeaderboardScoreData scoreData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass74_0
	{
		public PlayGamesPlatform _003C_003E4__this;

		public ILeaderboard board;

		public Action<bool> callback;

		public _003C_003Ec__DisplayClass74_0()
		{
			throw null;
		}

		internal void _003CLoadScores_003Eb__0(LeaderboardScoreData scoreData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass77_0
	{
		public PlayGamesPlatform _003C_003E4__this;

		public PlayGamesLeaderboard board;

		public Action<bool> callback;

		public _003C_003Ec__DisplayClass77_0()
		{
			throw null;
		}

		internal void _003CHandleLoadingScores_003Eb__0(LeaderboardScoreData nextScoreData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass80_0<T>
	{
		public Action<T> toConvert;

		public _003C_003Ec__DisplayClass80_0()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__1(T val)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass80_1<T>
	{
		public T val;

		public _003C_003Ec__DisplayClass80_0<T> CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass80_1()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__2()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec__80<T>
	{
		public static readonly _003C_003Ec__80<T> _003C_003E9;

		public static Action<T> _003C_003E9__80_0;

		static _003C_003Ec__80()
		{
			throw null;
		}

		public _003C_003Ec__80()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__80_0(T _003Cp0_003E)
		{
			throw null;
		}
	}

	private static PlayGamesPlatform sInstance;

	private static bool sNearbyInitializePending;

	private static INearbyConnectionClient sNearbyConnectionClient;

	private readonly PlayGamesClientConfiguration mConfiguration;

	private PlayGamesLocalUser mLocalUser;

	private IPlayGamesClient mClient;

	private string mDefaultLbUi;

	private Dictionary<string, string> mIdMap;

	public static bool DebugLogEnabled
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public static PlayGamesPlatform Instance
	{
		get
		{
			throw null;
		}
	}

	public static INearbyConnectionClient Nearby
	{
		get
		{
			throw null;
		}
	}

	public IRealTimeMultiplayerClient RealTime
	{
		get
		{
			throw null;
		}
	}

	public ITurnBasedMultiplayerClient TurnBased
	{
		get
		{
			throw null;
		}
	}

	public ISavedGameClient SavedGame
	{
		get
		{
			throw null;
		}
	}

	public IEventsClient Events
	{
		get
		{
			throw null;
		}
	}

	public IVideoClient Video
	{
		get
		{
			throw null;
		}
	}

	public ILocalUser localUser
	{
		get
		{
			throw null;
		}
	}

	internal PlayGamesPlatform(IPlayGamesClient client)
	{
		throw null;
	}

	private PlayGamesPlatform(PlayGamesClientConfiguration configuration)
	{
		throw null;
	}

	public static void InitializeInstance(PlayGamesClientConfiguration configuration)
	{
		throw null;
	}

	public static void InitializeNearby(Action<INearbyConnectionClient> callback)
	{
		throw null;
	}

	public static PlayGamesPlatform Activate()
	{
		throw null;
	}

	public IntPtr GetApiClient()
	{
		throw null;
	}

	public void SetGravityForPopups(Gravity gravity)
	{
		throw null;
	}

	public void AddIdMapping(string fromId, string toId)
	{
		throw null;
	}

	public void Authenticate(Action<bool> callback)
	{
		throw null;
	}

	public void Authenticate(Action<bool, string> callback)
	{
		throw null;
	}

	public void Authenticate(Action<bool> callback, bool silent)
	{
		throw null;
	}

	public void Authenticate(Action<bool, string> callback, bool silent)
	{
		throw null;
	}

	public void Authenticate(ILocalUser unused, Action<bool> callback)
	{
		throw null;
	}

	public void Authenticate(ILocalUser unused, Action<bool, string> callback)
	{
		throw null;
	}

	public bool IsAuthenticated()
	{
		throw null;
	}

	public void SignOut()
	{
		throw null;
	}

	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
		throw null;
	}

	public string GetUserId()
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

	public string GetUserEmail()
	{
		throw null;
	}

	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback)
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

	public void ReportProgress(string achievementID, double progress, Action<bool> callback)
	{
		throw null;
	}

	public void RevealAchievement(string achievementID, Action<bool> callback = null)
	{
		throw null;
	}

	public void UnlockAchievement(string achievementID, Action<bool> callback = null)
	{
		throw null;
	}

	public void IncrementAchievement(string achievementID, int steps, Action<bool> callback)
	{
		throw null;
	}

	public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback)
	{
		throw null;
	}

	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback)
	{
		throw null;
	}

	public void LoadAchievements(Action<IAchievement[]> callback)
	{
		throw null;
	}

	public IAchievement CreateAchievement()
	{
		throw null;
	}

	public void ReportScore(long score, string board, Action<bool> callback)
	{
		throw null;
	}

	public void ReportScore(long score, string board, string metadata, Action<bool> callback)
	{
		throw null;
	}

	public void LoadScores(string leaderboardId, Action<IScore[]> callback)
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

	public ILeaderboard CreateLeaderboard()
	{
		throw null;
	}

	public void ShowAchievementsUI()
	{
		throw null;
	}

	public void ShowAchievementsUI(Action<UIStatus> callback)
	{
		throw null;
	}

	public void ShowLeaderboardUI()
	{
		throw null;
	}

	public void ShowLeaderboardUI(string leaderboardId)
	{
		throw null;
	}

	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback)
	{
		throw null;
	}

	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
	{
		throw null;
	}

	public void SetDefaultLeaderboardForUI(string lbid)
	{
		throw null;
	}

	public void LoadFriends(ILocalUser user, Action<bool> callback)
	{
		throw null;
	}

	public void LoadScores(ILeaderboard board, Action<bool> callback)
	{
		throw null;
	}

	public bool GetLoading(ILeaderboard board)
	{
		throw null;
	}

	public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
	{
		throw null;
	}

	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback)
	{
		throw null;
	}

	internal IUserProfile[] GetFriends()
	{
		throw null;
	}

	private string MapId(string id)
	{
		throw null;
	}

	private static Action<T> ToOnGameThread<T>(Action<T> toConvert)
	{
		throw null;
	}

	static PlayGamesPlatform()
	{
		throw null;
	}
}
