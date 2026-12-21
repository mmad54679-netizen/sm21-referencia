// namespace: GooglePlayGames
// kind: class
// source: dump.cs lines 556868-557098

public class PlayGamesPlatform : ISocialPlatform // TypeDefIndex: 11039
{
	// Fields
	private static PlayGamesPlatform sInstance; // 0x0
	private static bool sNearbyInitializePending; // 0x8
	private static INearbyConnectionClient sNearbyConnectionClient; // 0x10
	private readonly PlayGamesClientConfiguration mConfiguration; // 0x10
	private PlayGamesLocalUser mLocalUser; // 0x40
	private IPlayGamesClient mClient; // 0x48
	private string mDefaultLbUi; // 0x50
	private Dictionary<string, string> mIdMap; // 0x58

	// Properties
	public static bool DebugLogEnabled { get; set; }
	public static PlayGamesPlatform Instance { get; }
	public static INearbyConnectionClient Nearby { get; }
	public IRealTimeMultiplayerClient RealTime { get; }
	public ITurnBasedMultiplayerClient TurnBased { get; }
	public ISavedGameClient SavedGame { get; }
	public IEventsClient Events { get; }
	public IVideoClient Video { get; }
	public ILocalUser localUser { get; }

	// Methods

	// RVA: 0x1CE88CC Offset: 0x1CE88CC VA: 0x1CE88CC
	internal void .ctor(IPlayGamesClient client) { }

	// RVA: 0x1CE89BC Offset: 0x1CE89BC VA: 0x1CE89BC
	private void .ctor(PlayGamesClientConfiguration configuration) { }

	// RVA: 0x1CE8A9C Offset: 0x1CE8A9C VA: 0x1CE8A9C
	public static bool get_DebugLogEnabled() { }

	// RVA: 0x1CE8B40 Offset: 0x1CE8B40 VA: 0x1CE8B40
	public static void set_DebugLogEnabled(bool value) { }

	// RVA: 0x1CE6090 Offset: 0x1CE6090 VA: 0x1CE6090
	public static PlayGamesPlatform get_Instance() { }

	// RVA: 0x1CE8D04 Offset: 0x1CE8D04 VA: 0x1CE8D04
	public static INearbyConnectionClient get_Nearby() { }

	// RVA: 0x1CE8FC8 Offset: 0x1CE8FC8 VA: 0x1CE8FC8
	public IRealTimeMultiplayerClient get_RealTime() { }

	// RVA: 0x1CE907C Offset: 0x1CE907C VA: 0x1CE907C
	public ITurnBasedMultiplayerClient get_TurnBased() { }

	// RVA: 0x1CE9130 Offset: 0x1CE9130 VA: 0x1CE9130
	public ISavedGameClient get_SavedGame() { }

	// RVA: 0x1CE91E4 Offset: 0x1CE91E4 VA: 0x1CE91E4
	public IEventsClient get_Events() { }

	// RVA: 0x1CE9298 Offset: 0x1CE9298 VA: 0x1CE9298
	public IVideoClient get_Video() { }

	// RVA: 0x1CE934C Offset: 0x1CE934C VA: 0x1CE934C Slot: 4
	public ILocalUser get_localUser() { }

	// RVA: 0x1CE8BF4 Offset: 0x1CE8BF4 VA: 0x1CE8BF4
	public static void InitializeInstance(PlayGamesClientConfiguration configuration) { }

	// RVA: 0x1CE8E00 Offset: 0x1CE8E00 VA: 0x1CE8E00
	public static void InitializeNearby(Action<INearbyConnectionClient> callback) { }

	// RVA: 0x1CE935C Offset: 0x1CE935C VA: 0x1CE935C
	public static PlayGamesPlatform Activate() { }

	// RVA: 0x1CE944C Offset: 0x1CE944C VA: 0x1CE944C
	public IntPtr GetApiClient() { }

	// RVA: 0x1CE9500 Offset: 0x1CE9500 VA: 0x1CE9500
	public void SetGravityForPopups(Gravity gravity) { }

	// RVA: 0x1CE95C4 Offset: 0x1CE95C4 VA: 0x1CE95C4
	public void AddIdMapping(string fromId, string toId) { }

	// RVA: 0x1CE77B0 Offset: 0x1CE77B0 VA: 0x1CE77B0
	public void Authenticate(Action<bool> callback) { }

	// RVA: 0x1CE77D4 Offset: 0x1CE77D4 VA: 0x1CE77D4
	public void Authenticate(Action<bool, string> callback) { }

	// RVA: 0x1CE77F8 Offset: 0x1CE77F8 VA: 0x1CE77F8
	public void Authenticate(Action<bool> callback, bool silent) { }

	// RVA: 0x1CE78CC Offset: 0x1CE78CC VA: 0x1CE78CC
	public void Authenticate(Action<bool, string> callback, bool silent) { }

	// RVA: 0x1CE963C Offset: 0x1CE963C VA: 0x1CE963C Slot: 5
	public void Authenticate(ILocalUser unused, Action<bool> callback) { }

	// RVA: 0x1CE9648 Offset: 0x1CE9648 VA: 0x1CE9648 Slot: 6
	public void Authenticate(ILocalUser unused, Action<bool, string> callback) { }

	// RVA: 0x1CE7D88 Offset: 0x1CE7D88 VA: 0x1CE7D88
	public bool IsAuthenticated() { }

	// RVA: 0x1CE9654 Offset: 0x1CE9654 VA: 0x1CE9654
	public void SignOut() { }

	// RVA: 0x1CE9728 Offset: 0x1CE9728 VA: 0x1CE9728 Slot: 8
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }

	// RVA: 0x1CE8034 Offset: 0x1CE8034 VA: 0x1CE8034
	public string GetUserId() { }

	// RVA: 0x1CE7C80 Offset: 0x1CE7C80 VA: 0x1CE7C80
	public string GetIdToken() { }

	// RVA: 0x1CE986C Offset: 0x1CE986C VA: 0x1CE986C
	public string GetServerAuthCode() { }

	// RVA: 0x1CE99AC Offset: 0x1CE99AC VA: 0x1CE99AC
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }

	// RVA: 0x1CE84F8 Offset: 0x1CE84F8 VA: 0x1CE84F8
	public string GetUserEmail() { }

	// RVA: 0x1CE86A4 Offset: 0x1CE86A4 VA: 0x1CE86A4
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	// RVA: 0x1CE7F24 Offset: 0x1CE7F24 VA: 0x1CE7F24
	public string GetUserDisplayName() { }

	// RVA: 0x1CE813C Offset: 0x1CE813C VA: 0x1CE813C
	public string GetUserImageUrl() { }

	// RVA: 0x1CE9C30 Offset: 0x1CE9C30 VA: 0x1CE9C30 Slot: 9
	public void ReportProgress(string achievementID, double progress, Action<bool> callback) { }

	// RVA: 0x1CEA120 Offset: 0x1CEA120 VA: 0x1CEA120
	public void RevealAchievement(string achievementID, Action<bool> callback) { }

	// RVA: 0x1CEA2B8 Offset: 0x1CEA2B8 VA: 0x1CEA2B8
	public void UnlockAchievement(string achievementID, Action<bool> callback) { }

	// RVA: 0x1CEA450 Offset: 0x1CEA450 VA: 0x1CEA450
	public void IncrementAchievement(string achievementID, int steps, Action<bool> callback) { }

	// RVA: 0x1CEA6F4 Offset: 0x1CEA6F4 VA: 0x1CEA6F4
	public void SetStepsAtLeast(string achievementID, int steps, Action<bool> callback) { }

	// RVA: 0x1CEA998 Offset: 0x1CEA998 VA: 0x1CEA998 Slot: 10
	public void LoadAchievementDescriptions(Action<IAchievementDescription[]> callback) { }

	// RVA: 0x1CEAB30 Offset: 0x1CEAB30 VA: 0x1CEAB30 Slot: 11
	public void LoadAchievements(Action<IAchievement[]> callback) { }

	// RVA: 0x1CEACB8 Offset: 0x1CEACB8 VA: 0x1CEACB8 Slot: 12
	public IAchievement CreateAchievement() { }

	// RVA: 0x1CEAD10 Offset: 0x1CEAD10 VA: 0x1CEAD10 Slot: 13
	public void ReportScore(long score, string board, Action<bool> callback) { }

	// RVA: 0x1CEAFB4 Offset: 0x1CEAFB4 VA: 0x1CEAFB4
	public void ReportScore(long score, string board, string metadata, Action<bool> callback) { }

	// RVA: 0x1CEB2BC Offset: 0x1CEB2BC VA: 0x1CEB2BC Slot: 14
	public void LoadScores(string leaderboardId, Action<IScore[]> callback) { }

	// RVA: 0x1CEB410 Offset: 0x1CEB410 VA: 0x1CEB410
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x1CEB59C Offset: 0x1CEB59C VA: 0x1CEB59C
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x1CEB70C Offset: 0x1CEB70C VA: 0x1CEB70C Slot: 15
	public ILeaderboard CreateLeaderboard() { }

	// RVA: 0x1CEB770 Offset: 0x1CEB770 VA: 0x1CEB770 Slot: 16
	public void ShowAchievementsUI() { }

	// RVA: 0x1CEB778 Offset: 0x1CEB778 VA: 0x1CEB778
	public void ShowAchievementsUI(Action<UIStatus> callback) { }

	// RVA: 0x1CEB8CC Offset: 0x1CEB8CC VA: 0x1CEB8CC Slot: 17
	public void ShowLeaderboardUI() { }

	// RVA: 0x1CEB964 Offset: 0x1CEB964 VA: 0x1CEB964
	public void ShowLeaderboardUI(string leaderboardId) { }

	// RVA: 0x1CEB958 Offset: 0x1CEB958 VA: 0x1CEB958
	public void ShowLeaderboardUI(string leaderboardId, Action<UIStatus> callback) { }

	// RVA: 0x1CEBA44 Offset: 0x1CEBA44 VA: 0x1CEBA44
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> callback) { }

	// RVA: 0x1CEBCC0 Offset: 0x1CEBCC0 VA: 0x1CEBCC0
	public void SetDefaultLeaderboardForUI(string lbid) { }

	// RVA: 0x1CE7A0C Offset: 0x1CE7A0C VA: 0x1CE7A0C Slot: 18
	public void LoadFriends(ILocalUser user, Action<bool> callback) { }

	// RVA: 0x1CE6BE0 Offset: 0x1CE6BE0 VA: 0x1CE6BE0 Slot: 19
	public void LoadScores(ILeaderboard board, Action<bool> callback) { }

	// RVA: 0x1CEBD78 Offset: 0x1CEBD78 VA: 0x1CEBD78 Slot: 7
	public bool GetLoading(ILeaderboard board) { }

	// RVA: 0x1CEBE30 Offset: 0x1CEBE30 VA: 0x1CEBE30
	public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg) { }

	// RVA: 0x1CEBEF4 Offset: 0x1CEBEF4 VA: 0x1CEBEF4
	internal void HandleLoadingScores(PlayGamesLeaderboard board, LeaderboardScoreData scoreData, Action<bool> callback) { }

	// RVA: 0x1CE7B5C Offset: 0x1CE7B5C VA: 0x1CE7B5C
	internal IUserProfile[] GetFriends() { }

	// RVA: 0x1CEA028 Offset: 0x1CEA028 VA: 0x1CEA028
	private string MapId(string id) { }

	// RVA: -1 Offset: -1
	private static Action<T> ToOnGameThread<T>(Action<T> toConvert) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2544080 Offset: 0x2544080 VA: 0x2544080
	|-PlayGamesPlatform.ToOnGameThread<bool>
	|
	|-RVA: 0x2544288 Offset: 0x2544288 VA: 0x2544288
	|-PlayGamesPlatform.ToOnGameThread<object>
	*/

	// RVA: 0x1CEC0B4 Offset: 0x1CEC0B4 VA: 0x1CEC0B4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CAE8 Offset: 0xE3CAE8 VA: 0xE3CAE8
