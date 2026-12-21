using System;
using System.Collections.Generic;

public class MessageData
{
	public double SeasonTicketRevenue;

	public int TVRevenue;

	public List<int> PlayerIds;

	public List<short> ClubIds;

	public Fixture MessageFixture;

	public DateTime Date;

	public int Balance;

	public int CountryID;

	public string SeasonID;

	public List<Transfer> Transfers;

	public List<FirstFixtureDetails> ImportantFixtures;

	public int InstantPurchaseType;

	public int ScoutID;

	public string searchID;

	public int TitleStringToUse;

	public int StringToUse;

	public int InjuryID;

	public int InjuryLength;

	public short LeagueID;

	public List<ContinentalSecondLegDetails> ExtraMatchDetails;

	public byte TeamFormation;

	public int OwnPlayersCount;

	public int CompetitionID;

	public Cup messageCup;

	public MessageData()
	{
		throw null;
	}
}
