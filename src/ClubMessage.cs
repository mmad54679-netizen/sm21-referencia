using System;
using System.Collections.Generic;

public class ClubMessage
{
	public short ClubId;

	public short ClubId2;

	public string ScoutReportID;

	public ScoutSearch ScoutReport;

	public int StringToUse;

	public int OwnPlayerCount;

	public int CompetitionID;

	public int CompetitionType;

	public short LeagueID;

	public int Balance;

	public string SeasonID;

	public BudgetMessageData BudgetData;

	public int PrizeMoney;

	public byte LeaguePosition;

	public DateTime MessageDate;

	public DateTime ExtraMessageDate;

	public int FacilityID;

	public AwardType AwardType;

	public List<short> ClubIDs;

	public int StadiumID;

	public int SponsorID;

	public int MonthsRemaining;

	public ClubMessage()
	{
		throw null;
	}
}
