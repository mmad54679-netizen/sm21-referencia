// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 560354-560454

public class NativeTurnBasedMultiplayerClient : ITurnBasedMultiplayerClient // TypeDefIndex: 11159
{
	// Fields
	private readonly TurnBasedManager mTurnBasedManager; // 0x10
	private readonly NativeClient mNativeClient; // 0x18
	private Action<TurnBasedMatch, bool> mMatchDelegate; // 0x20

	// Methods

	// RVA: 0x1DCB524 Offset: 0x1DCB524 VA: 0x1DCB524
	internal void .ctor(NativeClient nativeClient, TurnBasedManager manager) { }

	// RVA: 0x1DCB55C Offset: 0x1DCB55C VA: 0x1DCB55C Slot: 4
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCB568 Offset: 0x1DCB568 VA: 0x1DCB568 Slot: 5
	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCB91C Offset: 0x1DCB91C VA: 0x1DCB91C Slot: 6
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCB9F4 Offset: 0x1DCB9F4 VA: 0x1DCB9F4 Slot: 7
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, TurnBasedMatch> callback) { }

	// RVA: 0x1DCBB18 Offset: 0x1DCBB18 VA: 0x1DCBB18 Slot: 8
	public void GetAllInvitations(Action<Invitation[]> callback) { }

	// RVA: 0x1DCBBDC Offset: 0x1DCBBDC VA: 0x1DCBBDC Slot: 9
	public void GetAllMatches(Action<TurnBasedMatch[]> callback) { }

	// RVA: 0x1DCBCA0 Offset: 0x1DCBCA0 VA: 0x1DCBCA0 Slot: 10
	public void GetMatch(string matchId, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCB870 Offset: 0x1DCB870 VA: 0x1DCB870
	private Action<TurnBasedManager.TurnBasedMatchResponse> BridgeMatchToUserCallback(Action<UIStatus, TurnBasedMatch> userCallback) { }

	// RVA: 0x1DCBD78 Offset: 0x1DCBD78 VA: 0x1DCBD78 Slot: 11
	public void AcceptFromInbox(Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCBE74 Offset: 0x1DCBE74 VA: 0x1DCBE74 Slot: 12
	public void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCBF74 Offset: 0x1DCBF74 VA: 0x1DCBF74
	private void FindInvitationWithId(string invitationId, Action<MultiplayerInvitation> callback) { }

	// RVA: 0x1DCC03C Offset: 0x1DCC03C VA: 0x1DCC03C Slot: 13
	public void RegisterMatchDelegate(MatchDelegate del) { }

	// RVA: 0x1DCC13C Offset: 0x1DCC13C VA: 0x1DCC13C
	internal void HandleMatchEvent(Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match) { }

	[IteratorStateMachineAttribute] // RVA: 0xE63170 Offset: 0xE63170 VA: 0xE63170
	// RVA: 0x1DCC36C Offset: 0x1DCC36C VA: 0x1DCC36C
	private IEnumerator WaitForLogin(Action method) { }

	// RVA: 0x1DCC47C Offset: 0x1DCC47C VA: 0x1DCC47C Slot: 14
	public void TakeTurn(TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback) { }

	// RVA: 0x1DCC694 Offset: 0x1DCC694 VA: 0x1DCC694
	private void FindEqualVersionMatch(TurnBasedMatch match, Action<bool> onFailure, Action<NativeTurnBasedMatch> onVersionMatch) { }

	// RVA: 0x1DCC5C4 Offset: 0x1DCC5C4 VA: 0x1DCC5C4
	private void FindEqualVersionMatchWithParticipant(TurnBasedMatch match, string participantId, Action<bool> onFailure, Action<MultiplayerParticipant, NativeTurnBasedMatch> onFoundParticipantAndMatch) { }

	// RVA: 0x1DCC780 Offset: 0x1DCC780 VA: 0x1DCC780 Slot: 15
	public int GetMaxMatchDataSize() { }

	// RVA: 0x1DCC7E0 Offset: 0x1DCC7E0 VA: 0x1DCC7E0 Slot: 16
	public void Finish(TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback) { }

	// RVA: 0x1DCC8F4 Offset: 0x1DCC8F4 VA: 0x1DCC8F4
	private static Types.MatchResult ResultToMatchResult(MatchOutcome.ParticipantResult result) { }

	// RVA: 0x1DCC9C0 Offset: 0x1DCC9C0 VA: 0x1DCC9C0 Slot: 17
	public void AcknowledgeFinished(TurnBasedMatch match, Action<bool> callback) { }

	// RVA: 0x1DCCAC8 Offset: 0x1DCCAC8 VA: 0x1DCCAC8 Slot: 18
	public void Leave(TurnBasedMatch match, Action<bool> callback) { }

	// RVA: 0x1DCCBD0 Offset: 0x1DCCBD0 VA: 0x1DCCBD0 Slot: 19
	public void LeaveDuringTurn(TurnBasedMatch match, string pendingParticipantId, Action<bool> callback) { }

	// RVA: 0x1DCCCE0 Offset: 0x1DCCCE0 VA: 0x1DCCCE0 Slot: 20
	public void Cancel(TurnBasedMatch match, Action<bool> callback) { }

	// RVA: 0x1DCCDE8 Offset: 0x1DCCDE8 VA: 0x1DCCDE8 Slot: 21
	public void Dismiss(TurnBasedMatch match) { }

	// RVA: 0x1DCCEE8 Offset: 0x1DCCEE8 VA: 0x1DCCEE8 Slot: 22
	public void Rematch(TurnBasedMatch match, Action<bool, TurnBasedMatch> callback) { }

	// RVA: 0x1DCD020 Offset: 0x1DCD020 VA: 0x1DCD020 Slot: 23
	public void DeclineInvitation(string invitationId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE631D4 Offset: 0xE631D4 VA: 0xE631D4
	// RVA: 0x1DCD0AC Offset: 0x1DCD0AC VA: 0x1DCD0AC
	private void <DeclineInvitation>b__30_0(MultiplayerInvitation invitation) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CF78 Offset: 0xE3CF78 VA: 0xE3CF78
