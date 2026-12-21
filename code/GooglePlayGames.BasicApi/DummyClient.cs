// namespace: GooglePlayGames.BasicApi
// kind: class
// source: dump.cs lines 568891-569010

public class DummyClient : IPlayGamesClient // TypeDefIndex: 11479
{
	// Methods

	// RVA: 0x12D51E4 Offset: 0x12D51E4 VA: 0x12D51E4 Slot: 4
	public void Authenticate(Action<bool, string> callback, bool silent) { }

	// RVA: 0x12D52C4 Offset: 0x12D52C4 VA: 0x12D52C4 Slot: 5
	public bool IsAuthenticated() { }

	// RVA: 0x12D52DC Offset: 0x12D52DC VA: 0x12D52DC Slot: 6
	public void SignOut() { }

	// RVA: 0x12D52E0 Offset: 0x12D52E0 VA: 0x12D52E0 Slot: 10
	public string GetIdToken() { }

	// RVA: 0x12D52F8 Offset: 0x12D52F8 VA: 0x12D52F8 Slot: 7
	public string GetUserId() { }

	// RVA: 0x12D5344 Offset: 0x12D5344 VA: 0x12D5344 Slot: 11
	public string GetServerAuthCode() { }

	// RVA: 0x12D535C Offset: 0x12D535C VA: 0x12D535C Slot: 12
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }

	// RVA: 0x12D53BC Offset: 0x12D53BC VA: 0x12D53BC Slot: 13
	public string GetUserEmail() { }

	// RVA: 0x12D540C Offset: 0x12D540C VA: 0x12D540C Slot: 15
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	// RVA: 0x12D548C Offset: 0x12D548C VA: 0x12D548C Slot: 9
	public string GetUserDisplayName() { }

	// RVA: 0x12D54D8 Offset: 0x12D54D8 VA: 0x12D54D8 Slot: 14
	public string GetUserImageUrl() { }

	// RVA: 0x12D54F0 Offset: 0x12D54F0 VA: 0x12D54F0 Slot: 16
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }

	// RVA: 0x12D5558 Offset: 0x12D5558 VA: 0x12D5558 Slot: 17
	public void LoadAchievements(Action<Achievement[]> callback) { }

	// RVA: 0x12D55C0 Offset: 0x12D55C0 VA: 0x12D55C0 Slot: 18
	public void UnlockAchievement(string achId, Action<bool> callback) { }

	// RVA: 0x12D5628 Offset: 0x12D5628 VA: 0x12D5628 Slot: 19
	public void RevealAchievement(string achId, Action<bool> callback) { }

	// RVA: 0x12D5690 Offset: 0x12D5690 VA: 0x12D5690 Slot: 20
	public void IncrementAchievement(string achId, int steps, Action<bool> callback) { }

	// RVA: 0x12D56F8 Offset: 0x12D56F8 VA: 0x12D56F8 Slot: 21
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) { }

	// RVA: 0x12D5760 Offset: 0x12D5760 VA: 0x12D5760 Slot: 22
	public void ShowAchievementsUI(Action<UIStatus> callback) { }

	// RVA: 0x12D57C8 Offset: 0x12D57C8 VA: 0x12D57C8 Slot: 23
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	// RVA: 0x12D5830 Offset: 0x12D5830 VA: 0x12D5830 Slot: 26
	public int LeaderboardMaxResults() { }

	// RVA: 0x12D5838 Offset: 0x12D5838 VA: 0x12D5838 Slot: 24
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x12D595C Offset: 0x12D595C VA: 0x12D595C Slot: 25
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x12D5A00 Offset: 0x12D5A00 VA: 0x12D5A00 Slot: 27
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback) { }

	// RVA: 0x12D5A68 Offset: 0x12D5A68 VA: 0x12D5A68 Slot: 28
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) { }

	// RVA: 0x12D5AD0 Offset: 0x12D5AD0 VA: 0x12D5AD0 Slot: 29
	public IRealTimeMultiplayerClient GetRtmpClient() { }

	// RVA: 0x12D5AE8 Offset: 0x12D5AE8 VA: 0x12D5AE8 Slot: 30
	public ITurnBasedMultiplayerClient GetTbmpClient() { }

	// RVA: 0x12D5B00 Offset: 0x12D5B00 VA: 0x12D5B00 Slot: 31
	public ISavedGameClient GetSavedGameClient() { }

	// RVA: 0x12D5B18 Offset: 0x12D5B18 VA: 0x12D5B18 Slot: 32
	public IEventsClient GetEventsClient() { }

	// RVA: 0x12D5B30 Offset: 0x12D5B30 VA: 0x12D5B30 Slot: 33
	public IVideoClient GetVideoClient() { }

	// RVA: 0x12D5B48 Offset: 0x12D5B48 VA: 0x12D5B48 Slot: 34
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }

	// RVA: 0x12D5B4C Offset: 0x12D5B4C VA: 0x12D5B4C
	public Invitation GetInvitationFromNotification() { }

	// RVA: 0x12D5B64 Offset: 0x12D5B64 VA: 0x12D5B64
	public bool HasInvitationFromNotification() { }

	// RVA: 0x12D5B7C Offset: 0x12D5B7C VA: 0x12D5B7C Slot: 8
	public void LoadFriends(Action<bool> callback) { }

	// RVA: 0x12D5BDC Offset: 0x12D5BDC VA: 0x12D5BDC Slot: 35
	public IUserProfile[] GetFriends() { }

	// RVA: 0x12D5C2C Offset: 0x12D5C2C VA: 0x12D5C2C Slot: 36
	public IntPtr GetApiClient() { }

	// RVA: 0x12D5C70 Offset: 0x12D5C70 VA: 0x12D5C70 Slot: 37
	public void SetGravityForPopups(Gravity gravity) { }

	// RVA: 0x12D5258 Offset: 0x12D5258 VA: 0x12D5258
	private static void LogUsage() { }

	// RVA: 0x12D5C74 Offset: 0x12D5C74 VA: 0x12D5C74
	public void .ctor() { }
}

// Namespace: GooglePlayGames.BasicApi
