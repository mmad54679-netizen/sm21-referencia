using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer;

public class TurnBasedMatch
{
	public enum MatchStatus
	{
		Active,
		AutoMatching,
		Cancelled,
		Complete,
		Expired,
		Unknown,
		Deleted
	}

	public enum MatchTurnStatus
	{
		Complete,
		Invited,
		MyTurn,
		TheirTurn,
		Unknown
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Participant, string> _003C_003E9__48_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CToString_003Eb__48_0(Participant p)
		{
			throw null;
		}
	}

	private static readonly DateTime UnixEpoch;

	private string mMatchId;

	private byte[] mData;

	private bool mCanRematch;

	private uint mAvailableAutomatchSlots;

	private string mSelfParticipantId;

	private List<Participant> mParticipants;

	private string mPendingParticipantId;

	private MatchTurnStatus mTurnStatus;

	private MatchStatus mMatchStatus;

	private uint mVariant;

	private uint mVersion;

	private long mCreationTime;

	private long mLastUpdateTime;

	public DateTime CreationTime
	{
		get
		{
			throw null;
		}
	}

	public DateTime LastUpdateTime
	{
		get
		{
			throw null;
		}
	}

	public string MatchId
	{
		get
		{
			throw null;
		}
	}

	public byte[] Data
	{
		get
		{
			throw null;
		}
	}

	public bool CanRematch
	{
		get
		{
			throw null;
		}
	}

	public string SelfParticipantId
	{
		get
		{
			throw null;
		}
	}

	public Participant Self
	{
		get
		{
			throw null;
		}
	}

	public List<Participant> Participants
	{
		get
		{
			throw null;
		}
	}

	public string PendingParticipantId
	{
		get
		{
			throw null;
		}
	}

	public Participant PendingParticipant
	{
		get
		{
			throw null;
		}
	}

	public MatchTurnStatus TurnStatus
	{
		get
		{
			throw null;
		}
	}

	public MatchStatus Status
	{
		get
		{
			throw null;
		}
	}

	public uint Variant
	{
		get
		{
			throw null;
		}
	}

	public uint Version
	{
		get
		{
			throw null;
		}
	}

	public uint AvailableAutomatchSlots
	{
		get
		{
			throw null;
		}
	}

	internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, MatchTurnStatus turnStatus, MatchStatus matchStatus, uint variant, uint version, ulong creationTime, ulong lastUpdateTime)
	{
		throw null;
	}

	public Participant GetParticipant(string participantId)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	static TurnBasedMatch()
	{
		throw null;
	}
}
