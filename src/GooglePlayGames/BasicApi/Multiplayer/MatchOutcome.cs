using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer;

public class MatchOutcome
{
	public enum ParticipantResult
	{
		Unset = -1,
		None,
		Win,
		Loss,
		Tie
	}

	public const uint PlacementUnset = 0u;

	private List<string> mParticipantIds;

	private Dictionary<string, uint> mPlacements;

	private Dictionary<string, ParticipantResult> mResults;

	public List<string> ParticipantIds
	{
		get
		{
			throw null;
		}
	}

	public MatchOutcome()
	{
		throw null;
	}

	public void SetParticipantResult(string participantId, ParticipantResult result, uint placement)
	{
		throw null;
	}

	public void SetParticipantResult(string participantId, ParticipantResult result)
	{
		throw null;
	}

	public void SetParticipantResult(string participantId, uint placement)
	{
		throw null;
	}

	public ParticipantResult GetResultFor(string participantId)
	{
		throw null;
	}

	public uint GetPlacementFor(string participantId)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
