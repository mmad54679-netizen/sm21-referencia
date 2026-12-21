using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

public class NativeRealtimeMultiplayerClient : IRealTimeMultiplayerClient
{
	private class NoopListener : RealTimeMultiplayerListener
	{
		public void OnRoomSetupProgress(float percent)
		{
			throw null;
		}

		public void OnRoomConnected(bool success)
		{
			throw null;
		}

		public void OnLeftRoom()
		{
			throw null;
		}

		public void OnParticipantLeft(Participant participant)
		{
			throw null;
		}

		public void OnPeersConnected(string[] participantIds)
		{
			throw null;
		}

		public void OnPeersDisconnected(string[] participantIds)
		{
			throw null;
		}

		public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
		{
			throw null;
		}

		public NoopListener()
		{
			throw null;
		}
	}

	private class RoomSession
	{
		private readonly object mLifecycleLock;

		private readonly OnGameThreadForwardingListener mListener;

		private readonly RealtimeManager mManager;

		private string mCurrentPlayerId;

		private State mState;

		private bool mStillPreRoomCreation;

		private Invitation mInvitation;

		private bool mShowingUI;

		private uint mMinPlayersToStart;

		internal bool ShowingUI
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

		internal uint MinPlayersToStart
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

		internal RoomSession(RealtimeManager manager, RealTimeMultiplayerListener listener)
		{
			throw null;
		}

		internal RealtimeManager Manager()
		{
			throw null;
		}

		internal bool IsActive()
		{
			throw null;
		}

		internal string SelfPlayerId()
		{
			throw null;
		}

		public void SetInvitation(Invitation invitation)
		{
			throw null;
		}

		public Invitation GetInvitation()
		{
			throw null;
		}

		internal OnGameThreadForwardingListener OnGameThreadListener()
		{
			throw null;
		}

		internal void EnterState(State handler)
		{
			throw null;
		}

		internal void EnterState(State handler, bool fireStateEnteredEvent)
		{
			throw null;
		}

		internal void LeaveRoom()
		{
			throw null;
		}

		internal void ShowWaitingRoomUI()
		{
			throw null;
		}

		internal void StartRoomCreation(string currentPlayerId, Action createRoom)
		{
			throw null;
		}

		internal void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
			throw null;
		}

		internal void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
			throw null;
		}

		internal void SendMessageToAll(bool reliable, byte[] data)
		{
			throw null;
		}

		internal void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
		{
			throw null;
		}

		internal void SendMessage(bool reliable, string participantId, byte[] data)
		{
			throw null;
		}

		internal void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
		{
			throw null;
		}

		internal List<Participant> GetConnectedParticipants()
		{
			throw null;
		}

		internal virtual Participant GetSelf()
		{
			throw null;
		}

		internal virtual Participant GetParticipant(string participantId)
		{
			throw null;
		}

		internal virtual bool IsRoomConnected()
		{
			throw null;
		}
	}

	private class OnGameThreadForwardingListener
	{
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public float percent;

			public _003C_003Ec__DisplayClass2_0()
			{
				throw null;
			}

			internal void _003CRoomSetupProgress_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public bool success;

			public _003C_003Ec__DisplayClass3_0()
			{
				throw null;
			}

			internal void _003CRoomConnected_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass5_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public string[] participantIds;

			public _003C_003Ec__DisplayClass5_0()
			{
				throw null;
			}

			internal void _003CPeersConnected_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass6_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public string[] participantIds;

			public _003C_003Ec__DisplayClass6_0()
			{
				throw null;
			}

			internal void _003CPeersDisconnected_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass7_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public bool isReliable;

			public string senderId;

			public byte[] data;

			public _003C_003Ec__DisplayClass7_0()
			{
				throw null;
			}

			internal void _003CRealTimeMessageReceived_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass8_0
		{
			public OnGameThreadForwardingListener _003C_003E4__this;

			public Participant participant;

			public _003C_003Ec__DisplayClass8_0()
			{
				throw null;
			}

			internal void _003CParticipantLeft_003Eb__0()
			{
				throw null;
			}
		}

		private readonly RealTimeMultiplayerListener mListener;

		internal OnGameThreadForwardingListener(RealTimeMultiplayerListener listener)
		{
			throw null;
		}

		public void RoomSetupProgress(float percent)
		{
			throw null;
		}

		public void RoomConnected(bool success)
		{
			throw null;
		}

		public void LeftRoom()
		{
			throw null;
		}

		public void PeersConnected(string[] participantIds)
		{
			throw null;
		}

		public void PeersDisconnected(string[] participantIds)
		{
			throw null;
		}

		public void RealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
		{
			throw null;
		}

		public void ParticipantLeft(Participant participant)
		{
			throw null;
		}

		private void _003CLeftRoom_003Eb__4_0()
		{
			throw null;
		}
	}

	internal abstract class State
	{
		internal virtual void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
			throw null;
		}

		internal virtual bool IsActive()
		{
			throw null;
		}

		internal virtual void LeaveRoom()
		{
			throw null;
		}

		internal virtual void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
		{
			throw null;
		}

		internal virtual void OnStateEntered()
		{
			throw null;
		}

		internal virtual void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal virtual void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal virtual void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal virtual void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
			throw null;
		}

		internal virtual void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
		{
			throw null;
		}

		internal virtual void SendToAll(byte[] data, int offset, int length, bool isReliable)
		{
			throw null;
		}

		internal virtual List<Participant> GetConnectedParticipants()
		{
			throw null;
		}

		internal virtual Participant GetSelf()
		{
			throw null;
		}

		internal virtual Participant GetParticipant(string participantId)
		{
			throw null;
		}

		internal virtual bool IsRoomConnected()
		{
			throw null;
		}

		protected State()
		{
			throw null;
		}
	}

	private abstract class MessagingEnabledState : State
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Func<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, string> _003C_003E9__5_0;

			public static Func<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, Participant> _003C_003E9__5_1;

			public static Func<Participant, string> _003C_003E9__5_2;

			public static Func<Participant, bool> _003C_003E9__12_0;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal string _003CUpdateCurrentRoom_003Eb__5_0(GooglePlayGames.Native.PInvoke.MultiplayerParticipant p)
			{
				throw null;
			}

			internal Participant _003CUpdateCurrentRoom_003Eb__5_1(GooglePlayGames.Native.PInvoke.MultiplayerParticipant p)
			{
				throw null;
			}

			internal string _003CUpdateCurrentRoom_003Eb__5_2(Participant p)
			{
				throw null;
			}

			internal bool _003CGetConnectedParticipants_003Eb__12_0(Participant p)
			{
				throw null;
			}
		}

		protected readonly RoomSession mSession;

		protected NativeRealTimeRoom mRoom;

		protected Dictionary<string, GooglePlayGames.Native.PInvoke.MultiplayerParticipant> mNativeParticipants;

		protected Dictionary<string, Participant> mParticipants;

		internal MessagingEnabledState(RoomSession session, NativeRealTimeRoom room)
		{
			throw null;
		}

		internal void UpdateCurrentRoom(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal sealed override void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal virtual void HandleRoomStatusChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal sealed override void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal virtual void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal sealed override void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal virtual void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal sealed override List<Participant> GetConnectedParticipants()
		{
			throw null;
		}

		internal override void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
		{
			throw null;
		}

		internal override void SendToAll(byte[] data, int offset, int length, bool isReliable)
		{
			throw null;
		}

		internal override void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
			throw null;
		}
	}

	private class BeforeRoomCreateStartedState : State
	{
		private readonly RoomSession mContainingSession;

		internal BeforeRoomCreateStartedState(RoomSession session)
		{
			throw null;
		}

		internal override void LeaveRoom()
		{
			throw null;
		}
	}

	private class RoomCreationPendingState : State
	{
		private readonly RoomSession mContainingSession;

		internal RoomCreationPendingState(RoomSession session)
		{
			throw null;
		}

		internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
			throw null;
		}

		internal override bool IsActive()
		{
			throw null;
		}

		internal override void LeaveRoom()
		{
			throw null;
		}
	}

	private class ConnectingState : MessagingEnabledState
	{
		private const float InitialPercentComplete = 20f;

		private static readonly HashSet<Types.ParticipantStatus> FailedStatuses;

		private HashSet<string> mConnectedParticipants;

		private float mPercentComplete;

		private float mPercentPerParticipant;

		internal ConnectingState(NativeRealTimeRoom room, RoomSession session)
		{
			throw null;
		}

		internal override void OnStateEntered()
		{
			throw null;
		}

		internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal override void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal override void LeaveRoom()
		{
			throw null;
		}

		internal override void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
		{
			throw null;
		}

		static ConnectingState()
		{
			throw null;
		}

		private void _003CLeaveRoom_003Eb__9_0()
		{
			throw null;
		}

		private void _003CShowWaitingRoomUI_003Eb__10_0(RealtimeManager.WaitingRoomUIResponse response)
		{
			throw null;
		}
	}

	private class ActiveState : MessagingEnabledState
	{
		private sealed class _003C_003Ec__DisplayClass5_0
		{
			public string selfId;

			public _003C_003Ec__DisplayClass5_0()
			{
				throw null;
			}

			internal bool _003CHandleConnectedSetChanged_003Eb__4(string peerId)
			{
				throw null;
			}

			internal bool _003CHandleConnectedSetChanged_003Eb__5(string peerId)
			{
				throw null;
			}

			internal bool _003CHandleConnectedSetChanged_003Eb__6(string peer)
			{
				throw null;
			}

			internal bool _003CHandleConnectedSetChanged_003Eb__7(string peer)
			{
				throw null;
			}
		}

		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Func<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, string> _003C_003E9__5_0;

			public static Func<GooglePlayGames.Native.PInvoke.MultiplayerParticipant, Participant> _003C_003E9__5_1;

			public static Func<Participant, string> _003C_003E9__5_2;

			public static Func<Participant, string> _003C_003E9__5_3;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal string _003CHandleConnectedSetChanged_003Eb__5_0(GooglePlayGames.Native.PInvoke.MultiplayerParticipant p)
			{
				throw null;
			}

			internal Participant _003CHandleConnectedSetChanged_003Eb__5_1(GooglePlayGames.Native.PInvoke.MultiplayerParticipant p)
			{
				throw null;
			}

			internal string _003CHandleConnectedSetChanged_003Eb__5_2(Participant p)
			{
				throw null;
			}

			internal string _003CHandleConnectedSetChanged_003Eb__5_3(Participant p)
			{
				throw null;
			}
		}

		internal ActiveState(NativeRealTimeRoom room, RoomSession session)
		{
			throw null;
		}

		internal override void OnStateEntered()
		{
			throw null;
		}

		internal override bool IsRoomConnected()
		{
			throw null;
		}

		internal override Participant GetParticipant(string participantId)
		{
			throw null;
		}

		internal override Participant GetSelf()
		{
			throw null;
		}

		internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal override void LeaveRoom()
		{
			throw null;
		}

		private void _003CLeaveRoom_003Eb__6_0()
		{
			throw null;
		}
	}

	private class ShutdownState : State
	{
		private readonly RoomSession mSession;

		internal ShutdownState(RoomSession session)
		{
			throw null;
		}

		internal override bool IsActive()
		{
			throw null;
		}

		internal override void LeaveRoom()
		{
			throw null;
		}
	}

	private class LeavingRoom : State
	{
		private readonly RoomSession mSession;

		private readonly NativeRealTimeRoom mRoomToLeave;

		private readonly Action mLeavingCompleteCallback;

		internal LeavingRoom(RoomSession session, NativeRealTimeRoom room, Action leavingCompleteCallback)
		{
			throw null;
		}

		internal override bool IsActive()
		{
			throw null;
		}

		internal override void OnStateEntered()
		{
			throw null;
		}

		private void _003COnStateEntered_003Eb__5_0(CommonErrorStatus.ResponseStatus status)
		{
			throw null;
		}
	}

	private class AbortingRoomCreationState : State
	{
		private readonly RoomSession mSession;

		internal AbortingRoomCreationState(RoomSession session)
		{
			throw null;
		}

		internal override bool IsActive()
		{
			throw null;
		}

		internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
			throw null;
		}

		private void _003CHandleRoomResponse_003Eb__3_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public RoomSession newSession;

		public NativeRealtimeMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_1
	{
		public RealtimeRoomConfig config;

		public _003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass7_1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_2
	{
		public GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper;

		public _003C_003Ec__DisplayClass7_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass7_2()
		{
			throw null;
		}

		internal void _003CCreateQuickGame_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public RoomSession session;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CHelperForSession_003Eb__0(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant, byte[] data, bool isReliable)
		{
			throw null;
		}

		internal void _003CHelperForSession_003Eb__1(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
			throw null;
		}

		internal void _003CHelperForSession_003Eb__2(NativeRealTimeRoom room)
		{
			throw null;
		}

		internal void _003CHelperForSession_003Eb__3(NativeRealTimeRoom room)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public NativeRealtimeMultiplayerClient _003C_003E4__this;

		public uint variant;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_1
	{
		public RoomSession newRoom;

		public _003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass10_1()
		{
			throw null;
		}

		internal void _003CCreateWithInvitationScreen_003Eb__0(PlayerSelectUIResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_2
	{
		public RealtimeRoomConfig config;

		public _003C_003Ec__DisplayClass10_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass10_2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_3
	{
		public GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper;

		public _003C_003Ec__DisplayClass10_2 CS_0024_003C_003E8__locals3;

		public _003C_003Ec__DisplayClass10_3()
		{
			throw null;
		}

		internal void _003CCreateWithInvitationScreen_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public Action<Invitation[]> callback;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CGetAllInvitations_003Eb__0(RealtimeManager.FetchInvitationsResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public RoomSession newRoom;

		public NativeRealtimeMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal void _003CAcceptFromInbox_003Eb__0(RealtimeManager.RoomInboxUIResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_1
	{
		public GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation;

		public _003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals1;

		public Action<RealtimeManager.RealTimeRoomResponse> _003C_003E9__2;

		public _003C_003Ec__DisplayClass13_1()
		{
			throw null;
		}

		internal void _003CAcceptFromInbox_003Eb__2(RealtimeManager.RealTimeRoomResponse acceptResponse)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_2
	{
		public GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper;

		public _003C_003Ec__DisplayClass13_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass13_2()
		{
			throw null;
		}

		internal void _003CAcceptFromInbox_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public string invitationId;

		public NativeRealtimeMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_1
	{
		public RoomSession newRoom;

		public _003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass14_1()
		{
			throw null;
		}

		internal void _003CAcceptInvitation_003Eb__0(RealtimeManager.FetchInvitationsResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_2
	{
		public GooglePlayGames.Native.PInvoke.MultiplayerInvitation invitation;

		public _003C_003Ec__DisplayClass14_1 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass14_2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_3
	{
		public GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper helper;

		public _003C_003Ec__DisplayClass14_2 CS_0024_003C_003E8__locals3;

		public _003C_003Ec__DisplayClass14_3()
		{
			throw null;
		}

		internal void _003CAcceptInvitation_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public string invitationId;

		public NativeRealtimeMultiplayerClient _003C_003E4__this;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal void _003CDeclineInvitation_003Eb__0(RealtimeManager.FetchInvitationsResponse response)
		{
			throw null;
		}
	}

	private readonly object mSessionLock;

	private readonly NativeClient mNativeClient;

	private readonly RealtimeManager mRealtimeManager;

	private RoomSession mCurrentSession;

	internal NativeRealtimeMultiplayerClient(NativeClient nativeClient, RealtimeManager manager)
	{
		throw null;
	}

	private RoomSession GetTerminatedSession()
	{
		throw null;
	}

	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener)
	{
		throw null;
	}

	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener)
	{
		throw null;
	}

	private static GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper HelperForSession(RoomSession session)
	{
		throw null;
	}

	private void HandleAppPausing(bool paused)
	{
		throw null;
	}

	public void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener)
	{
		throw null;
	}

	public void ShowWaitingRoomUI()
	{
		throw null;
	}

	public void GetAllInvitations(Action<Invitation[]> callback)
	{
		throw null;
	}

	public void AcceptFromInbox(RealTimeMultiplayerListener listener)
	{
		throw null;
	}

	public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener)
	{
		throw null;
	}

	public Invitation GetInvitation()
	{
		throw null;
	}

	public void LeaveRoom()
	{
		throw null;
	}

	public void SendMessageToAll(bool reliable, byte[] data)
	{
		throw null;
	}

	public void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
	{
		throw null;
	}

	public void SendMessage(bool reliable, string participantId, byte[] data)
	{
		throw null;
	}

	public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
	{
		throw null;
	}

	public List<Participant> GetConnectedParticipants()
	{
		throw null;
	}

	public Participant GetSelf()
	{
		throw null;
	}

	public Participant GetParticipant(string participantId)
	{
		throw null;
	}

	public bool IsRoomConnected()
	{
		throw null;
	}

	public void DeclineInvitation(string invitationId)
	{
		throw null;
	}

	private static T WithDefault<T>(T presented, T defaultValue) where T : class
	{
		throw null;
	}
}
