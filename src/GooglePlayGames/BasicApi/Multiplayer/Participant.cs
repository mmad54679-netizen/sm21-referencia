using System;

namespace GooglePlayGames.BasicApi.Multiplayer;

public class Participant : IComparable<Participant>
{
	public enum ParticipantStatus
	{
		NotInvitedYet,
		Invited,
		Joined,
		Declined,
		Left,
		Finished,
		Unresponsive,
		Unknown
	}

	private string mDisplayName;

	private readonly string mParticipantId;

	private ParticipantStatus mStatus;

	private Player mPlayer;

	private bool mIsConnectedToRoom;

	public string DisplayName
	{
		get
		{
			throw null;
		}
	}

	public string ParticipantId
	{
		get
		{
			throw null;
		}
	}

	public ParticipantStatus Status
	{
		get
		{
			throw null;
		}
	}

	public Player Player
	{
		get
		{
			throw null;
		}
	}

	public bool IsConnectedToRoom
	{
		get
		{
			throw null;
		}
	}

	public bool IsAutomatch
	{
		get
		{
			throw null;
		}
	}

	internal Participant(string displayName, string participantId, ParticipantStatus status, Player player, bool connectedToRoom)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public int CompareTo(Participant other)
	{
		throw null;
	}

	public override bool Equals(object obj)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}
}
