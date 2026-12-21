using System;
using System.Collections.Generic;

public class Message
{
	public DateTime Date;

	public MessageID TemplateID;

	public int Type;

	public MessageSubType SubType;

	public string title;

	public string Text;

	public bool Read;

	public bool HasResponses;

	public List<MessageResponse> MessageResponses;

	public ResponseEffectID HighlightedResponse;

	public ResponseEffectID SelectedResponse;

	public string SponsorName;

	public int SponsorID;

	public List<ButtonInfo> ButtonTypes;

	public bool IsFullMatch;

	public int MessageID;

	public PlayerMessage Player;

	public List<PlayerMessage> Players;

	public ClubMessage Club;

	public MatchMessage Match;

	public List<MatchMessage> Matches;

	public void SetClub(ClubMessage club)
	{
		throw null;
	}

	public ClubMessage GetClub()
	{
		throw null;
	}

	public void SetPlayer(PlayerMessage player)
	{
		throw null;
	}

	public PlayerMessage GetPlayer()
	{
		throw null;
	}

	public void SetPlayers(List<PlayerMessage> players)
	{
		throw null;
	}

	public List<PlayerMessage> GetPlayers()
	{
		throw null;
	}

	public void SetMatch(MatchMessage match)
	{
		throw null;
	}

	public MatchMessage GetMatch()
	{
		throw null;
	}

	public void SetMatches(List<MatchMessage> matches)
	{
		throw null;
	}

	public List<MatchMessage> GetMatches()
	{
		throw null;
	}

	public void RemoveInvalidResponses(List<ResponseEffectID> validResponses)
	{
		throw null;
	}

	public Message()
	{
		throw null;
	}
}
