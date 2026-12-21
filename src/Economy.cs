using System;
using System.Collections.Generic;

public class Economy
{
	private static readonly int[] CONST_CONTINENTAL_CUP_PRIZE_MONEY;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_WORLD_CUP;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_WORLD_CUP;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_CHAMPIONS;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_CHAMPIONS;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_EUROPA;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_EUROPA;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_COPA_LIB;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_COPA_LIB;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_AFC;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_CONCACAF;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_AFC;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_CONCACAF;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_COPA_SUD;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_COPA_SUD;

	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_EURO_SUPER_CUP;

	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_EURO_SUPER_CUP;

	private const double CONST_CONTINENTAL_CUP_PRIZE_MONEY_RANDOM_MULTIPLIER = 0.1;

	public static double GetTotalContCompWinnings(int compID)
	{
		throw null;
	}

	public static List<BalanceSheet> GetFullSeasonBalanceSheets()
	{
		throw null;
	}

	public static List<double> GetIncomeProjection(short clubid, int months)
	{
		throw null;
	}

	public static List<double> GetOutgoingsProjection(short clubid, int months)
	{
		throw null;
	}

	public static List<double> GetWageProjection(short clubid, int months, DateTime date)
	{
		throw null;
	}

	public static int CalcLeagueAveAttendance(int leaguedataid)
	{
		throw null;
	}

	public static int CalcClubTicketPrice(short clubid, bool facilityIncrease = true)
	{
		throw null;
	}

	public static float CalcClubTicketPricePrecise(short clubid, bool facilityIncrease = true)
	{
		throw null;
	}

	public static int CalcNextLevelTicketIncome()
	{
		throw null;
	}

	public static int CalcMatchAttendance(short homeID, short awayID)
	{
		throw null;
	}

	public static int CalcClubAttendance(short clubid, bool random = true)
	{
		throw null;
	}

	public static int CalcSponsorshipMoney(short clubid)
	{
		throw null;
	}

	public static int CalcWeeklyTvMoney(short clubid, bool facilityIncrease = true)
	{
		throw null;
	}

	public static int CalcNextLevelTVIncome()
	{
		throw null;
	}

	public static int GetMerchEstimate(short clubid, bool facilityIncrease = true)
	{
		throw null;
	}

	public static int GetNextLevelMerchIncome()
	{
		throw null;
	}

	public static int GetHospitalityEstimate(short clubid, bool facilityIncrease = true)
	{
		throw null;
	}

	public static int GetNextLevelHospitalityIncome()
	{
		throw null;
	}

	public static int CalcStartBalance(short clubid)
	{
		throw null;
	}

	public static int GetStartBalanceManagerIncrease(short clubid)
	{
		throw null;
	}

	public static int GetDisplayStartBalance(short clubid)
	{
		throw null;
	}

	public static int CalcChairmanInjection(short clubid)
	{
		throw null;
	}

	public static int CalcSeasonTicketSales(short clubid)
	{
		throw null;
	}

	public static int AwardPrizeMoney4League(int position, bool awardMoney = true)
	{
		throw null;
	}

	public static double GetPrizeMoney4Cup(Cup cup, int roundNum = -1)
	{
		throw null;
	}

	public static double AwardPrizeMoney4Cup(Cup cup, int round = -1, bool award = true)
	{
		throw null;
	}

	public static double GetTotalWinningsForCup(Cup cup)
	{
		throw null;
	}

	public static void AwardAllPrizeMoneyForContinentalCompetitionMatch(Fixture _fixture, DateTime fixturetime, int _compId)
	{
		throw null;
	}

	private static void AwardPrizeMoneyForGroupMatchForClub(short _ClubId, int _OurScore, int _TheirScore, int _compId, DateTime fixturetime)
	{
		throw null;
	}

	public static int AwardPrizeMoneyForContinentalCompetition(short clubid, int compid, DateTime thedate, int index = 0)
	{
		throw null;
	}

	public static int GetContCupPrizeMoneyIndex(int compID, string code)
	{
		throw null;
	}

	public Economy()
	{
		throw null;
	}

	static Economy()
	{
		throw null;
	}
}
