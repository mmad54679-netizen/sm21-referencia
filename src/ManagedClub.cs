using System;
using System.Collections.Generic;

public class ManagedClub
{
	private sealed class _003C_003Ec__DisplayClass78_0
	{
		public Dictionary<int, float> underPerformingRatings;

		public _003C_003Ec__DisplayClass78_0()
		{
			throw null;
		}

		internal int _003CGetUnderPerformingPlayer_003Eb__0(int b, int a)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public Dictionary<int, byte> unhappyPlayersScores;

		public _003C_003Ec__DisplayClass81_0()
		{
			throw null;
		}

		internal int _003CGetRandomBasedOnLowMorale_003Eb__0(int a, int b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass82_0
	{
		public Dictionary<int, byte> happyPlayersScores;

		public _003C_003Ec__DisplayClass82_0()
		{
			throw null;
		}

		internal int _003CGetRandomBasedOnHighMorale_003Eb__0(int a, int b)
		{
			throw null;
		}
	}

	private const int PROFIT_TAX_RATE = 10;

	private const double INCOME_TAX_CAP = 1500000.0;

	private const int INCOME_TAX_RATE = 10;

	public short ClubID;

	public short AssociationID;

	public double StartBalance;

	public double Balance;

	public Dictionary<int, double> BalanceLog;

	public double WageBudget;

	public double TransferBudget;

	public List<BalanceSheet> BalanceSheet;

	public int CurrentBalanceSheet;

	public int TicketPrice;

	public int TvMoney;

	public int SponsorMoney;

	public int Attendance;

	public int StartWages;

	public float StartRating;

	public float StartPotential;

	public byte expectedLeaguePos;

	public byte expectedCupFinal;

	public LeagueEconomy LeagueEconomy;

	public List<Sponsor> AvailableSponsors;

	public Sponsor CurrentSponsor;

	public DateTime DateSponsorTaken;

	public DateTime NextSponsorPayment;

	public Dictionary<int, int> ContinentalCupPrizeMoney;

	public Dictionary<int, int> DomesticCupPrizeMoney;

	public bool sacked;

	public bool ScoutKeepersWarned;

	public bool ScoutDefendersWarned;

	public bool ScoutMidfieldersWarned;

	public bool ScoutForwardsWarned;

	public int LatestCupRoundDrawn;

	public DateTime LatestFirstFixtureDate;

	public DateTime LatestSeasonStartDate;

	public DateTime LatestFixturePlayedDate;

	public cTactics currentTactics;

	public Dictionary<int, PlayerStatusInfo> PlayerStatus;

	public int TacticsSquadView;

	public Dictionary<int, int> TrainingSession;

	public Dictionary<int, PlayerShortlist> PlayerShortlist;

	public int MatchdayType;

	public bool AssociationUpToDate;

	public int FacilityScore;

	public int MessageCounter;

	public List<Message> messages;

	public List<Message> newsMessages;

	public int SponsorSeasonID;

	public static void Init(ManagedClub managedClub, short clubID, PlayerSquad playerSquad = null, Team tm = null, bool takeover = false)
	{
		throw null;
	}

	public static void NewSeason(ManagedClub managedClub)
	{
		throw null;
	}

	private static byte AssignValidFormation(byte formationID)
	{
		throw null;
	}

	internal void WeeklyBalanceSheetUpdate()
	{
		throw null;
	}

	internal void UpdateContCupBalanceSheet(int prizeMoney, int compid)
	{
		throw null;
	}

	internal void UpdateDomCupBalanceSheet(int prizeMoney, int compid)
	{
		throw null;
	}

	internal void CheckSponsorContract()
	{
		throw null;
	}

	internal bool ShouldPaySponsorMoney()
	{
		throw null;
	}

	public void PaySponsorMoney()
	{
		throw null;
	}

	public int GetAnnualSponsorMoney()
	{
		throw null;
	}

	public int GetMonthlySponsorMoney()
	{
		throw null;
	}

	public int GetWeeklySponsorMoney()
	{
		throw null;
	}

	private BalanceSheet currentBalanceSheet()
	{
		throw null;
	}

	public void PayPlayerSigninFee(int signingFee)
	{
		throw null;
	}

	public void PayPlayerTransferFee(int Fee)
	{
		throw null;
	}

	public void ReceivedPlayerTransferFee(int amount, int signingFee)
	{
		throw null;
	}

	public void UpdateBalanceLog()
	{
		throw null;
	}

	public List<double> GetMonthlyIncomeForSeason()
	{
		throw null;
	}

	public List<double> GetMonthlyOutgoingsForSeason()
	{
		throw null;
	}

	public void AddTransferInAmount(int amount)
	{
		throw null;
	}

	public void DeductSigningFeeAmount(int amount)
	{
		throw null;
	}

	public void SoldPlayer(int playerId, int amount)
	{
		throw null;
	}

	public void BoughtPlayer(int playerId, int amount, int signingFee)
	{
		throw null;
	}

	public static void AddPlayer(int playerID, bool isTransfer)
	{
		throw null;
	}

	public void CheckPositionWarningFlags(int pos)
	{
		throw null;
	}

	internal void UpdateRevenueAmounts()
	{
		throw null;
	}

	public void ScoutsWarned(int playerId, bool warn)
	{
		throw null;
	}

	public void SwapDepartingPlayerFromLineup(int playerID, bool createMsg = true, int GK = 0)
	{
		throw null;
	}

	public static bool CreatePlayerContractWarnings()
	{
		throw null;
	}

	public static List<int> GetUnderPerformingPlayer()
	{
		throw null;
	}

	public static int GetKeyPlayer()
	{
		throw null;
	}

	public static void SendPlayerRetirementWarningMessages()
	{
		throw null;
	}

	public static List<int> GetRandomBasedOnLowMorale()
	{
		throw null;
	}

	public static List<int> GetRandomBasedOnHighMorale()
	{
		throw null;
	}

	private static void respawnPlayer(int playerId)
	{
		throw null;
	}

	public ManagedClub()
	{
		throw null;
	}
}
