using System;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.BasicApi.Video;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi;

public class DummyClient : IPlayGamesClient
{
	public void Authenticate(Action<bool, string> callback, bool silent)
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

	public string GetIdToken()
	{
		throw null;
	}

	public string GetUserId()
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

	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback)
	{
		throw null;
	}

	public void LoadAchievements(Action<Achievement[]> callback)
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

	public void ShowAchievementsUI(Action<UIStatus> callback)
	{
		throw null;
	}

	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback)
	{
		throw null;
	}

	public int LeaderboardMaxResults()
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

	public Invitation GetInvitationFromNotification()
	{
		throw null;
	}

	public bool HasInvitationFromNotification()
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

	public IntPtr GetApiClient()
	{
		throw null;
	}

	public void SetGravityForPopups(Gravity gravity)
	{
		throw null;
	}

	private static void LogUsage()
	{
		throw null;
	}

	public DummyClient()
	{
		throw null;
	}
}
