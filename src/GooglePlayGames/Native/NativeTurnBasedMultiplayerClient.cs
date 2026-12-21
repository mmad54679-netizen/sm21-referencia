using System;
using System.Collections;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

public class NativeTurnBasedMultiplayerClient : ITurnBasedMultiplayerClient
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal void _003CCreateQuickMatch_003Eb__0(UIStatus status, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}

		internal void _003CCreateWithInvitationScreen_003Eb__0(UIStatus status, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public uint variant;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CCreateWithInvitationScreen_003Eb__0(PlayerSelectUIResponse result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public Action<Invitation[]> callback;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CGetAllInvitations_003Eb__0(TurnBasedManager.TurnBasedMatchesResponse allMatches)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch[]> callback;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CGetAllMatches_003Eb__0(TurnBasedManager.TurnBasedMatchesResponse allMatches)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public string matchId;

		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CGetMatch_003Eb__0(TurnBasedManager.TurnBasedMatchResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> userCallback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}

		internal void _003CBridgeMatchToUserCallback_003Eb__0(TurnBasedManager.TurnBasedMatchResponse callbackResult)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CAcceptFromInbox_003Eb__0(TurnBasedManager.MatchInboxUIResponse callbackResult)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public string invitationId;

		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> _003C_003E9__1;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal void _003CAcceptInvitation_003Eb__0(GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation)
		{
			throw null;
		}

		internal void _003CAcceptInvitation_003Eb__1(UIStatus status, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public Action<GooglePlayGames.Native.PInvoke.MultiplayerInvitation> callback;

		public string invitationId;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CFindInvitationWithId_003Eb__0(TurnBasedManager.TurnBasedMatchesResponse allMatches)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public MatchDelegate del;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CRegisterMatchDelegate_003Eb__0(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, bool autoLaunch)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch, bool> currentDelegate;

		public NativeTurnBasedMatch match;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public bool shouldAutolaunch;

		public _003C_003Ec__DisplayClass16_0()
		{
			throw null;
		}

		internal void _003CHandleMatchEvent_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CWaitForLogin_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action method;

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

		public _003CWaitForLogin_003Ed__17(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public byte[] data;

		public Action<bool> callback;

		public Action<TurnBasedManager.TurnBasedMatchResponse> _003C_003E9__1;

		public _003C_003Ec__DisplayClass18_0()
		{
			throw null;
		}

		internal void _003CTakeTurn_003Eb__0(GooglePlayGames.Native.PInvoke.MultiplayerParticipant pendingParticipant, NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CTakeTurn_003Eb__1(TurnBasedManager.TurnBasedMatchResponse result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match;

		public Action<bool> onFailure;

		public Action<NativeTurnBasedMatch> onVersionMatch;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}

		internal void _003CFindEqualVersionMatch_003Eb__0(TurnBasedManager.TurnBasedMatchResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public string participantId;

		public Action<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, NativeTurnBasedMatch> onFoundParticipantAndMatch;

		public GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match;

		public Action<bool> onFailure;

		public _003C_003Ec__DisplayClass20_0()
		{
			throw null;
		}

		internal void _003CFindEqualVersionMatchWithParticipant_003Eb__0(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public MatchOutcome outcome;

		public Action<bool> callback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public byte[] data;

		public Action<TurnBasedManager.TurnBasedMatchResponse> _003C_003E9__1;

		public _003C_003Ec__DisplayClass22_0()
		{
			throw null;
		}

		internal void _003CFinish_003Eb__0(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CFinish_003Eb__1(TurnBasedManager.TurnBasedMatchResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass24_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<bool> callback;

		public Action<TurnBasedManager.TurnBasedMatchResponse> _003C_003E9__1;

		public _003C_003Ec__DisplayClass24_0()
		{
			throw null;
		}

		internal void _003CAcknowledgeFinished_003Eb__0(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CAcknowledgeFinished_003Eb__1(TurnBasedManager.TurnBasedMatchResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<bool> callback;

		public Action<CommonErrorStatus.MultiplayerStatus> _003C_003E9__1;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CLeave_003Eb__0(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CLeave_003Eb__1(CommonErrorStatus.MultiplayerStatus status)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<bool> callback;

		public Action<CommonErrorStatus.MultiplayerStatus> _003C_003E9__1;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}

		internal void _003CLeaveDuringTurn_003Eb__0(GooglePlayGames.Native.PInvoke.MultiplayerParticipant pendingParticipant, NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CLeaveDuringTurn_003Eb__1(CommonErrorStatus.MultiplayerStatus status)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<bool> callback;

		public Action<CommonErrorStatus.MultiplayerStatus> _003C_003E9__1;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal void _003CCancel_003Eb__0(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CCancel_003Eb__1(CommonErrorStatus.MultiplayerStatus status)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CDismiss_003Eb__0(bool success)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback;

		public NativeTurnBasedMultiplayerClient _003C_003E4__this;

		public Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> _003C_003E9__2;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal void _003CRematch_003Eb__0(bool failed)
		{
			throw null;
		}

		internal void _003CRematch_003Eb__1(NativeTurnBasedMatch foundMatch)
		{
			throw null;
		}

		internal void _003CRematch_003Eb__2(UIStatus status, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch m)
		{
			throw null;
		}
	}

	private readonly TurnBasedManager mTurnBasedManager;

	private readonly NativeClient mNativeClient;

	private Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch, bool> mMatchDelegate;

	internal NativeTurnBasedMultiplayerClient(NativeClient nativeClient, TurnBasedManager manager)
	{
		throw null;
	}

	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void CreateQuickMatch(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitmask, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void CreateWithInvitationScreen(uint minOpponents, uint maxOpponents, uint variant, Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void GetAllInvitations(Action<Invitation[]> callback)
	{
		throw null;
	}

	public void GetAllMatches(Action<GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch[]> callback)
	{
		throw null;
	}

	public void GetMatch(string matchId, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	private Action<TurnBasedManager.TurnBasedMatchResponse> BridgeMatchToUserCallback(Action<UIStatus, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> userCallback)
	{
		throw null;
	}

	public void AcceptFromInbox(Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void AcceptInvitation(string invitationId, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	private void FindInvitationWithId(string invitationId, Action<GooglePlayGames.Native.PInvoke.MultiplayerInvitation> callback)
	{
		throw null;
	}

	public void RegisterMatchDelegate(MatchDelegate del)
	{
		throw null;
	}

	internal void HandleMatchEvent(Types.MultiplayerEvent eventType, string matchId, NativeTurnBasedMatch match)
	{
		throw null;
	}

	private IEnumerator WaitForLogin(Action method)
	{
		throw null;
	}

	public void TakeTurn(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, byte[] data, string pendingParticipantId, Action<bool> callback)
	{
		throw null;
	}

	private void FindEqualVersionMatch(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> onFailure, Action<NativeTurnBasedMatch> onVersionMatch)
	{
		throw null;
	}

	private void FindEqualVersionMatchWithParticipant(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, string participantId, Action<bool> onFailure, Action<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, NativeTurnBasedMatch> onFoundParticipantAndMatch)
	{
		throw null;
	}

	public int GetMaxMatchDataSize()
	{
		throw null;
	}

	public void Finish(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, byte[] data, MatchOutcome outcome, Action<bool> callback)
	{
		throw null;
	}

	private static Types.MatchResult ResultToMatchResult(MatchOutcome.ParticipantResult result)
	{
		throw null;
	}

	public void AcknowledgeFinished(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
		throw null;
	}

	public void Leave(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
		throw null;
	}

	public void LeaveDuringTurn(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, string pendingParticipantId, Action<bool> callback)
	{
		throw null;
	}

	public void Cancel(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool> callback)
	{
		throw null;
	}

	public void Dismiss(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match)
	{
		throw null;
	}

	public void Rematch(GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch match, Action<bool, GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch> callback)
	{
		throw null;
	}

	public void DeclineInvitation(string invitationId)
	{
		throw null;
	}

	private void _003CDeclineInvitation_003Eb__30_0(GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation)
	{
		throw null;
	}
}
