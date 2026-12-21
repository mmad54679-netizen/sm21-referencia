using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class TurnBasedManager
{
	internal delegate void TurnBasedMatchCallback(TurnBasedMatchResponse response);

	internal class MatchInboxUIResponse : BaseReferenceHolder
	{
		internal MatchInboxUIResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.UIStatus UiStatus()
		{
			throw null;
		}

		internal NativeTurnBasedMatch Match()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static MatchInboxUIResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class TurnBasedMatchResponse : BaseReferenceHolder
	{
		internal TurnBasedMatchResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal NativeTurnBasedMatch Match()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static TurnBasedMatchResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class TurnBasedMatchesResponse : BaseReferenceHolder
	{
		internal TurnBasedMatchesResponse(IntPtr selfPointer)
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.MultiplayerStatus Status()
		{
			throw null;
		}

		internal IEnumerable<MultiplayerInvitation> Invitations()
		{
			throw null;
		}

		internal int InvitationCount()
		{
			throw null;
		}

		internal IEnumerable<NativeTurnBasedMatch> MyTurnMatches()
		{
			throw null;
		}

		internal int MyTurnMatchesCount()
		{
			throw null;
		}

		internal IEnumerable<NativeTurnBasedMatch> TheirTurnMatches()
		{
			throw null;
		}

		internal int TheirTurnMatchesCount()
		{
			throw null;
		}

		internal IEnumerable<NativeTurnBasedMatch> CompletedMatches()
		{
			throw null;
		}

		internal int CompletedMatchesCount()
		{
			throw null;
		}

		internal static TurnBasedMatchesResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private MultiplayerInvitation _003CInvitations_003Eb__3_0(UIntPtr index)
		{
			throw null;
		}

		private NativeTurnBasedMatch _003CMyTurnMatches_003Eb__5_0(UIntPtr index)
		{
			throw null;
		}

		private NativeTurnBasedMatch _003CTheirTurnMatches_003Eb__7_0(UIntPtr index)
		{
			throw null;
		}

		private NativeTurnBasedMatch _003CCompletedMatches_003Eb__9_0(UIntPtr index)
		{
			throw null;
		}
	}

	private readonly GameServices mGameServices;

	internal TurnBasedManager(GameServices services)
	{
		throw null;
	}

	internal void GetMatch(string matchId, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal static void InternalTurnBasedMatchCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void CreateMatch(TurnBasedMatchConfig config, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
	{
		throw null;
	}

	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void GetAllTurnbasedMatches(Action<TurnBasedMatchesResponse> callback)
	{
		throw null;
	}

	internal static void InternalTurnBasedMatchesCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void AcceptInvitation(MultiplayerInvitation invitation, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal void DeclineInvitation(MultiplayerInvitation invitation)
	{
		throw null;
	}

	internal void TakeTurn(NativeTurnBasedMatch match, byte[] data, MultiplayerParticipant nextParticipant, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal static void InternalMatchInboxUICallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void ShowInboxUI(Action<MatchInboxUIResponse> callback)
	{
		throw null;
	}

	internal static void InternalMultiplayerStatusCallback(CommonErrorStatus.MultiplayerStatus status, IntPtr data)
	{
		throw null;
	}

	internal void LeaveDuringMyTurn(NativeTurnBasedMatch match, MultiplayerParticipant nextParticipant, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
		throw null;
	}

	internal void FinishMatchDuringMyTurn(NativeTurnBasedMatch match, byte[] data, ParticipantResults results, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal void ConfirmPendingCompletion(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	internal void LeaveMatchDuringTheirTurn(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
		throw null;
	}

	internal void CancelMatch(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
		throw null;
	}

	internal void DismissMatch(NativeTurnBasedMatch match)
	{
		throw null;
	}

	internal void Rematch(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}

	private static IntPtr ToCallbackPointer(Action<TurnBasedMatchResponse> callback)
	{
		throw null;
	}
}
