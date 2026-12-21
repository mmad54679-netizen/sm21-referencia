// namespace: (global)
// kind: class
// source: dump.cs lines 478431-478555

public class Economy // TypeDefIndex: 9351
{
	// Fields
	private static readonly int[] CONST_CONTINENTAL_CUP_PRIZE_MONEY; // 0x0
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_WORLD_CUP; // 0x8
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_WORLD_CUP; // 0x10
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_CHAMPIONS; // 0x18
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_CHAMPIONS; // 0x20
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_EUROPA; // 0x28
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_EUROPA; // 0x30
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_COPA_LIB; // 0x38
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_COPA_LIB; // 0x40
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_AFC; // 0x48
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_CONCACAF; // 0x50
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_AFC; // 0x58
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_CONCACAF; // 0x60
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_COPA_SUD; // 0x68
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_COPA_SUD; // 0x70
	private static readonly double[] CONST_CONTINENTAL_CUP_PRIZE_MONEY_EURO_SUPER_CUP; // 0x78
	private static readonly Dictionary<string, int> CONST_CONTINENTAL_CUP_PRIZE_INDEX_EURO_SUPER_CUP; // 0x80
	private const double CONST_CONTINENTAL_CUP_PRIZE_MONEY_RANDOM_MULTIPLIER = 0.1;

	// Methods

	// RVA: 0x14DF288 Offset: 0x14DF288 VA: 0x14DF288
	public static double GetTotalContCompWinnings(int compID) { }

	// RVA: 0x14DF5FC Offset: 0x14DF5FC VA: 0x14DF5FC
	public static List<BalanceSheet> GetFullSeasonBalanceSheets() { }

	// RVA: 0x14E1714 Offset: 0x14E1714 VA: 0x14E1714
	public static List<double> GetIncomeProjection(short clubid, int months) { }

	// RVA: 0x14E1BA4 Offset: 0x14E1BA4 VA: 0x14E1BA4
	public static List<double> GetOutgoingsProjection(short clubid, int months) { }

	// RVA: 0x14E1FA0 Offset: 0x14E1FA0 VA: 0x14E1FA0
	public static List<double> GetWageProjection(short clubid, int months, DateTime date) { }

	// RVA: 0x14E2220 Offset: 0x14E2220 VA: 0x14E2220
	public static int CalcLeagueAveAttendance(int leaguedataid) { }

	// RVA: 0x14E19C8 Offset: 0x14E19C8 VA: 0x14E19C8
	public static int CalcClubTicketPrice(short clubid, bool facilityIncrease = True) { }

	// RVA: 0x14E0A98 Offset: 0x14E0A98 VA: 0x14E0A98
	public static float CalcClubTicketPricePrecise(short clubid, bool facilityIncrease = True) { }

	// RVA: 0x14E2304 Offset: 0x14E2304 VA: 0x14E2304
	public static int CalcNextLevelTicketIncome() { }

	// RVA: 0x14E26CC Offset: 0x14E26CC VA: 0x14E26CC
	public static int CalcMatchAttendance(short homeID, short awayID) { }

	// RVA: 0x14E254C Offset: 0x14E254C VA: 0x14E254C
	public static int CalcClubAttendance(short clubid, bool random = True) { }

	// RVA: 0x14E28C8 Offset: 0x14E28C8 VA: 0x14E28C8
	public static int CalcSponsorshipMoney(short clubid) { }

	// RVA: 0x14E0C74 Offset: 0x14E0C74 VA: 0x14E0C74
	public static int CalcWeeklyTvMoney(short clubid, bool facilityIncrease = True) { }

	// RVA: 0x14E29BC Offset: 0x14E29BC VA: 0x14E29BC
	public static int CalcNextLevelTVIncome() { }

	// RVA: 0x14E111C Offset: 0x14E111C VA: 0x14E111C
	public static int GetMerchEstimate(short clubid, bool facilityIncrease = True) { }

	// RVA: 0x14E2E3C Offset: 0x14E2E3C VA: 0x14E2E3C
	public static int GetNextLevelMerchIncome() { }

	// RVA: 0x14E1228 Offset: 0x14E1228 VA: 0x14E1228
	public static int GetHospitalityEstimate(short clubid, bool facilityIncrease = True) { }

	// RVA: 0x14E2F94 Offset: 0x14E2F94 VA: 0x14E2F94
	public static int GetNextLevelHospitalityIncome() { }

	// RVA: 0x14E30EC Offset: 0x14E30EC VA: 0x14E30EC
	public static int CalcStartBalance(short clubid) { }

	// RVA: 0x14E3210 Offset: 0x14E3210 VA: 0x14E3210
	public static int GetStartBalanceManagerIncrease(short clubid) { }

	// RVA: 0x14E32D4 Offset: 0x14E32D4 VA: 0x14E32D4
	public static int GetDisplayStartBalance(short clubid) { }

	// RVA: 0x14E334C Offset: 0x14E334C VA: 0x14E334C
	public static int CalcChairmanInjection(short clubid) { }

	// RVA: 0x14E1334 Offset: 0x14E1334 VA: 0x14E1334
	public static int CalcSeasonTicketSales(short clubid) { }

	// RVA: 0x14E1478 Offset: 0x14E1478 VA: 0x14E1478
	public static int AwardPrizeMoney4League(int position, bool awardMoney = True) { }

	// RVA: 0x14E3484 Offset: 0x14E3484 VA: 0x14E3484
	public static double GetPrizeMoney4Cup(Cup cup, int roundNum = -1) { }

	// RVA: 0x14E35EC Offset: 0x14E35EC VA: 0x14E35EC
	public static double AwardPrizeMoney4Cup(Cup cup, int round = -1, bool award = True) { }

	// RVA: 0x14E3720 Offset: 0x14E3720 VA: 0x14E3720
	public static double GetTotalWinningsForCup(Cup cup) { }

	// RVA: 0x14E37D8 Offset: 0x14E37D8 VA: 0x14E37D8
	public static void AwardAllPrizeMoneyForContinentalCompetitionMatch(Fixture _fixture, DateTime fixturetime, int _compId) { }

	// RVA: 0x14E398C Offset: 0x14E398C VA: 0x14E398C
	private static void AwardPrizeMoneyForGroupMatchForClub(short _ClubId, int _OurScore, int _TheirScore, int _compId, DateTime fixturetime) { }

	// RVA: 0x14E3CA0 Offset: 0x14E3CA0 VA: 0x14E3CA0
	public static int AwardPrizeMoneyForContinentalCompetition(short clubid, int compid, DateTime thedate, int index = 0) { }

	// RVA: 0x14E3A74 Offset: 0x14E3A74 VA: 0x14E3A74
	public static int GetContCupPrizeMoneyIndex(int compID, string code) { }

	// RVA: 0x14E41C8 Offset: 0x14E41C8 VA: 0x14E41C8
	public void .ctor() { }

	// RVA: 0x14E41D0 Offset: 0x14E41D0 VA: 0x14E41D0
	private static void .cctor() { }
}

// Namespace: 
