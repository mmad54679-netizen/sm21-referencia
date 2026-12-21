using System;

namespace GooglePlayGames.BasicApi.Multiplayer;

public class Invitation
{
	public enum InvType
	{
		RealTime,
		TurnBased,
		Unknown
	}

	private static readonly DateTime UnixEpoch;

	private InvType mInvitationType;

	private string mInvitationId;

	private Participant mInviter;

	private int mVariant;

	private long mCreationTime;

	public InvType InvitationType
	{
		get
		{
			throw null;
		}
	}

	public string InvitationId
	{
		get
		{
			throw null;
		}
	}

	public Participant Inviter
	{
		get
		{
			throw null;
		}
	}

	public int Variant
	{
		get
		{
			throw null;
		}
	}

	public DateTime CreationTime
	{
		get
		{
			throw null;
		}
	}

	internal Invitation(InvType invType, string invId, Participant inviter, int variant, long creationTime)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	static Invitation()
	{
		throw null;
	}
}
