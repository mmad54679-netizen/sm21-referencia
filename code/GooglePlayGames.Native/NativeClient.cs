// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 558008-558213

public class NativeClient : IPlayGamesClient // TypeDefIndex: 11071
{
	// Fields
	private readonly IClientImpl clientImpl; // 0x10
	private readonly object GameServicesLock; // 0x18
	private readonly object AuthStateLock; // 0x20
	private readonly PlayGamesClientConfiguration mConfiguration; // 0x28
	private GameServices mServices; // 0x58
	private NativeTurnBasedMultiplayerClient mTurnBasedClient; // 0x60
	private NativeRealtimeMultiplayerClient mRealTimeClient; // 0x68
	private ISavedGameClient mSavedGameClient; // 0x70
	private IEventsClient mEventsClient; // 0x78
	private IVideoClient mVideoClient; // 0x80
	private TokenClient mTokenClient; // 0x88
	private Action<Invitation, bool> mInvitationDelegate; // 0x90
	private Player mUser; // 0x98
	private List<Player> mFriends; // 0xA0
	private Action<bool, string> mPendingAuthCallbacks; // 0xA8
	private NativeClient.AuthState mAuthState; // 0xB0
	private uint mAuthGeneration; // 0xB4
	private bool friendsLoading; // 0xB8

	// Methods

	// RVA: 0x220D39C Offset: 0x220D39C VA: 0x220D39C
	internal void .ctor(PlayGamesClientConfiguration configuration, IClientImpl clientImpl) { }

	// RVA: 0x220D4B8 Offset: 0x220D4B8 VA: 0x220D4B8
	private GameServices GameServices() { }

	// RVA: 0x220D544 Offset: 0x220D544 VA: 0x220D544 Slot: 4
	public void Authenticate(Action<bool, string> callback, bool silent) { }

	// RVA: -1 Offset: -1
	private static Action<T> AsOnGameThreadCallback<T>(Action<T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543B30 Offset: 0x2543B30 VA: 0x2543B30
	|-NativeClient.AsOnGameThreadCallback<Achievement[]>
	|-NativeClient.AsOnGameThreadCallback<LeaderboardScoreData>
	|-NativeClient.AsOnGameThreadCallback<object>
	|
	|-RVA: 0x2543928 Offset: 0x2543928 VA: 0x2543928
	|-NativeClient.AsOnGameThreadCallback<CommonErrorStatus.UIStatus>
	|-NativeClient.AsOnGameThreadCallback<Int32Enum>
	|
	|-RVA: 0x2543720 Offset: 0x2543720 VA: 0x2543720
	|-NativeClient.AsOnGameThreadCallback<bool>
	*/

	// RVA: -1 Offset: -1
	private static void InvokeCallbackOnGameThread<T, S>(Action<T, S> callback, T data, S msg) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188C54C Offset: 0x188C54C VA: 0x188C54C
	|-NativeClient.InvokeCallbackOnGameThread<bool, object>
	|-NativeClient.InvokeCallbackOnGameThread<bool, string>
	|
	|-RVA: 0x188C850 Offset: 0x188C850 VA: 0x188C850
	|-NativeClient.InvokeCallbackOnGameThread<object, object>
	*/

	// RVA: -1 Offset: -1
	private static void InvokeCallbackOnGameThread<T>(Action<T> callback, T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188C65C Offset: 0x188C65C VA: 0x188C65C
	|-NativeClient.InvokeCallbackOnGameThread<bool>
	|
	|-RVA: 0x188C758 Offset: 0x188C758 VA: 0x188C758
	|-NativeClient.InvokeCallbackOnGameThread<Int32Enum>
	|
	|-RVA: 0x188C958 Offset: 0x188C958 VA: 0x188C958
	|-NativeClient.InvokeCallbackOnGameThread<object>
	*/

	// RVA: 0x220DDF4 Offset: 0x220DDF4 VA: 0x220DDF4
	private void InitializeGameServices() { }

	// RVA: 0x220D798 Offset: 0x220D798 VA: 0x220D798
	private void InitializeTokenClient() { }

	// RVA: 0x220E754 Offset: 0x220E754 VA: 0x220E754
	internal void HandleInvitation(Types.MultiplayerEvent eventType, string invitationId, MultiplayerInvitation invitation) { }

	// RVA: 0x220EA50 Offset: 0x220EA50 VA: 0x220EA50 Slot: 13
	public string GetUserEmail() { }

	// RVA: 0x220EBF0 Offset: 0x220EBF0 VA: 0x220EBF0 Slot: 10
	public string GetIdToken() { }

	// RVA: 0x220ECF8 Offset: 0x220ECF8 VA: 0x220ECF8 Slot: 11
	public string GetServerAuthCode() { }

	// RVA: 0x220EE00 Offset: 0x220EE00 VA: 0x220EE00 Slot: 12
	public void GetAnotherServerAuthCode(bool reAuthenticateIfNeeded, Action<string> callback) { }

	// RVA: 0x220EB54 Offset: 0x220EB54 VA: 0x220EB54 Slot: 5
	public bool IsAuthenticated() { }

	// RVA: 0x220EED0 Offset: 0x220EED0 VA: 0x220EED0 Slot: 8
	public void LoadFriends(Action<bool> callback) { }

	// RVA: 0x220F074 Offset: 0x220F074 VA: 0x220F074 Slot: 35
	public IUserProfile[] GetFriends() { }

	// RVA: 0x220F194 Offset: 0x220F194 VA: 0x220F194
	private void MaybeFinishAuthentication() { }

	// RVA: 0x220F3D4 Offset: 0x220F3D4 VA: 0x220F3D4
	private void PopulateUser(uint authGeneration, PlayerManager.FetchSelfResponse response) { }

	// RVA: 0x220F784 Offset: 0x220F784 VA: 0x220F784
	private void HandleAuthTransition(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status) { }

	// RVA: 0x220FBA0 Offset: 0x220FBA0 VA: 0x220FBA0
	private void ToUnauthenticated() { }

	// RVA: 0x220F698 Offset: 0x220F698 VA: 0x220F698 Slot: 6
	public void SignOut() { }

	// RVA: 0x220FD0C Offset: 0x220FD0C VA: 0x220FD0C Slot: 7
	public string GetUserId() { }

	// RVA: 0x220FD50 Offset: 0x220FD50 VA: 0x220FD50 Slot: 9
	public string GetUserDisplayName() { }

	// RVA: 0x220FD94 Offset: 0x220FD94 VA: 0x220FD94 Slot: 14
	public string GetUserImageUrl() { }

	// RVA: 0x220FDD8 Offset: 0x220FDD8 VA: 0x220FDD8 Slot: 37
	public void SetGravityForPopups(Gravity gravity) { }

	// RVA: 0x220FEAC Offset: 0x220FEAC VA: 0x220FEAC Slot: 15
	public void GetPlayerStats(Action<CommonStatusCodes, PlayerStats> callback) { }

	// RVA: 0x220FF7C Offset: 0x220FF7C VA: 0x220FF7C Slot: 16
	public void LoadUsers(string[] userIds, Action<IUserProfile[]> callback) { }

	// RVA: 0x221005C Offset: 0x221005C VA: 0x221005C Slot: 17
	public void LoadAchievements(Action<Achievement[]> callback) { }

	// RVA: 0x2210180 Offset: 0x2210180 VA: 0x2210180 Slot: 18
	public void UnlockAchievement(string achId, Action<bool> callback) { }

	// RVA: 0x2210244 Offset: 0x2210244 VA: 0x2210244 Slot: 19
	public void RevealAchievement(string achId, Action<bool> callback) { }

	// RVA: 0x2210308 Offset: 0x2210308 VA: 0x2210308 Slot: 20
	public void IncrementAchievement(string achId, int steps, Action<bool> callback) { }

	// RVA: 0x2210464 Offset: 0x2210464 VA: 0x2210464 Slot: 21
	public void SetStepsAtLeast(string achId, int steps, Action<bool> callback) { }

	// RVA: 0x22105C0 Offset: 0x22105C0 VA: 0x22105C0 Slot: 22
	public void ShowAchievementsUI(Action<UIStatus> cb) { }

	// RVA: 0x22106FC Offset: 0x22106FC VA: 0x22106FC Slot: 26
	public int LeaderboardMaxResults() { }

	// RVA: 0x2210728 Offset: 0x2210728 VA: 0x2210728 Slot: 23
	public void ShowLeaderboardUI(string leaderboardId, LeaderboardTimeSpan span, Action<UIStatus> cb) { }

	// RVA: 0x22108A0 Offset: 0x22108A0 VA: 0x22108A0 Slot: 24
	public void LoadScores(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x2210984 Offset: 0x2210984 VA: 0x2210984 Slot: 25
	public void LoadMoreScores(ScorePageToken token, int rowCount, Action<LeaderboardScoreData> callback) { }

	// RVA: 0x2210A28 Offset: 0x2210A28 VA: 0x2210A28 Slot: 27
	public void SubmitScore(string leaderboardId, long score, Action<bool> callback) { }

	// RVA: 0x2210B54 Offset: 0x2210B54 VA: 0x2210B54 Slot: 28
	public void SubmitScore(string leaderboardId, long score, string metadata, Action<bool> callback) { }

	// RVA: 0x2210C84 Offset: 0x2210C84 VA: 0x2210C84 Slot: 29
	public IRealTimeMultiplayerClient GetRtmpClient() { }

	// RVA: 0x2210D28 Offset: 0x2210D28 VA: 0x2210D28 Slot: 30
	public ITurnBasedMultiplayerClient GetTbmpClient() { }

	// RVA: 0x2210DBC Offset: 0x2210DBC VA: 0x2210DBC Slot: 31
	public ISavedGameClient GetSavedGameClient() { }

	// RVA: 0x2210E50 Offset: 0x2210E50 VA: 0x2210E50 Slot: 32
	public IEventsClient GetEventsClient() { }

	// RVA: 0x2210EE4 Offset: 0x2210EE4 VA: 0x2210EE4 Slot: 33
	public IVideoClient GetVideoClient() { }

	// RVA: 0x220E4D0 Offset: 0x220E4D0 VA: 0x220E4D0 Slot: 34
	public void RegisterInvitationDelegate(InvitationReceivedDelegate invitationDelegate) { }

	// RVA: 0x2210F80 Offset: 0x2210F80 VA: 0x2210F80 Slot: 36
	public IntPtr GetApiClient() { }

	[CompilerGeneratedAttribute] // RVA: 0xE63150 Offset: 0xE63150 VA: 0xE63150
	// RVA: 0x2210FA8 Offset: 0x2210FA8 VA: 0x2210FA8
	private void <InitializeGameServices>b__25_0(Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match) { }

	[CompilerGeneratedAttribute] // RVA: 0xE63160 Offset: 0xE63160 VA: 0xE63160
	// RVA: 0x2210FF8 Offset: 0x2210FF8 VA: 0x2210FF8
	private void <GetFriends>b__34_0(bool ok) { }
}

// Namespace: 
