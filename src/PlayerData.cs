using System;
using System.Collections.Generic;

public class PlayerData : PlayerStaticData
{
	public const int YouthPlayerMaxAge = 22;

	public const byte CONST_POTENTIAL_AGE_RATING_60_TO_93 = 0;

	public const byte CONST_POTENTIAL_AGE_RATING_94_TO_99 = 1;

	public static Dictionary<byte, byte[][,]> _potentialAgeData;

	private static readonly short[,] _averageRetirementAge;

	private const int NumPeakYears = 2;

	private byte _003CRating_003Ek__BackingField;

	private short _003CClubId_003Ek__BackingField;

	private byte _003CCacheRating_003Ek__BackingField;

	private bool _003CTransferPlanned_003Ek__BackingField;

	private DateTime _003CContractExpiryDate_003Ek__BackingField;

	private int _003CContractWage_003Ek__BackingField;

	private ePlayerSquadStatus _003CSquadStatus_003Ek__BackingField;

	private DateTime _003CLastTransferDate_003Ek__BackingField;

	private DateTime _003CRespawnDate_003Ek__BackingField;

	private bool _003CIsRespawned_003Ek__BackingField;

	private short _003CLoanParentClubId_003Ek__BackingField;

	private bool _003CPendingTransferExists_003Ek__BackingField;

	private ePlayerStatus _003CStatus_003Ek__BackingField;

	private bool _003CInDecline_003Ek__BackingField;

	private byte _003CSquadNo_003Ek__BackingField;

	private List<short> _003CPreviousClubs_003Ek__BackingField;

	private PlayerHiddenAttributes _003CHiddenAttributes_003Ek__BackingField;

	private PlayerConcernsManager _003CConcerns_003Ek__BackingField;

	private const int StartMorale = 5;

	private static readonly (byte, byte) MinMax;

	public const int MinRating = 60;

	public bool ReachedPotential
	{
		get
		{
			throw null;
		}
	}

	public byte Rating
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public short ClubId
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public byte CacheRating
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool TransferPlanned
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public DateTime ContractExpiryDate
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int ContractWage
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public ePlayerSquadStatus SquadStatus
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public DateTime LastTransferDate
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public DateTime RespawnDate
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool IsRespawned
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public short LoanParentClubId
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool PendingTransferExists
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public ePlayerStatus Status
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool InDecline
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public byte SquadNo
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public List<short> PreviousClubs
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public PlayerHiddenAttributes HiddenAttributes
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public PlayerConcernsManager Concerns
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public PlayerConcernsManagedClub ConcernsManagedClub
	{
		get
		{
			throw null;
		}
	}

	internal bool WillMoveOverseas
	{
		get
		{
			throw null;
		}
	}

	public int Age()
	{
		throw null;
	}

	public byte Age(DateTime theDate)
	{
		throw null;
	}

	public int GetAgeInMonths()
	{
		throw null;
	}

	public static byte GetPotentialAgeRatingBracket(byte rating)
	{
		throw null;
	}

	public byte GetPotentialAge()
	{
		throw null;
	}

	public PLAYER_LONGEVITY GetLongevity()
	{
		throw null;
	}

	public static PLAYER_LONGEVITY GetLongevityFromDesc(int description)
	{
		throw null;
	}

	public byte RetirementAge()
	{
		throw null;
	}

	public static PlayerConcernSummary IsHappyWithClubStatus(int playerID, short clubID)
	{
		throw null;
	}

	public static int GetDesiredClubAverageRatingDiff(int playerID, short clubID)
	{
		throw null;
	}

	public float CalculatePlayerCompensationFee()
	{
		throw null;
	}

	public float GetYearsRemainingOnContract()
	{
		throw null;
	}

	public int GenerateNewContractWageForUnmanagedClub(PlayerContractHelper helper, int contractLength)
	{
		throw null;
	}

	public int GenerateInitialPlayerContractLength(PlayerContractHelper helper)
	{
		throw null;
	}

	internal bool WillManagedPlayerRenewContract()
	{
		throw null;
	}

	private bool WillUnmanagedPlayerRenewContract()
	{
		throw null;
	}

	public bool WillPlayerRenewContract()
	{
		throw null;
	}

	public ePlayerSquadStatus GetWantedSquadStatusForAge()
	{
		throw null;
	}

	public bool IsPlayerHappyWithReducedSquadStatus(short clubID)
	{
		throw null;
	}

	public float CalculatePlayerSigningFee(short toClubId)
	{
		throw null;
	}

	internal ePlayerSquadStatus GetExpectedSquadStatusInClubSquad(short clubID)
	{
		throw null;
	}

	public ePlayerSquadStatus GetExpectedSquadStatusForClub(short clubID)
	{
		throw null;
	}

	public void CheckIfContractExpired()
	{
		throw null;
	}

	public PlayerData()
	{
		throw null;
	}

	public PlayerData(string file, List<int> FieldsInFile, int end)
	{
		throw null;
	}

	public void SetAttributeData(string file, List<int> FieldsInFile, int endLine)
	{
		throw null;
	}

	public void LoadNamePack(string forenameString, string surNameString, string urlString)
	{
		throw null;
	}

	public void LoadNamePack(string[] fields)
	{
		throw null;
	}

	public static void RemovePlayer(int playerID)
	{
		throw null;
	}

	public bool willSignforClub(short clubFromId)
	{
		throw null;
	}

	public static void AddAward(int playerID, AwardType type, int compType = 0, int compId = 0, int AvgRating = 0)
	{
		throw null;
	}

	public static void AddMonthAward(int playerID, AwardType type, int compType, int compId)
	{
		throw null;
	}

	public static List<PlayerAwardContainer> GetCurrentSeasonAwards(int playerId, string seasonId)
	{
		throw null;
	}

	public static void SetSquadNo(int playerID, byte squadNo)
	{
		throw null;
	}

	public static byte GetSquadNo(int PlayerID)
	{
		throw null;
	}

	public static void SetSquadStatus(int playerID, ePlayerSquadStatus status)
	{
		throw null;
	}

	public static ePlayerSquadStatus GetSquadStatus(int playerID)
	{
		throw null;
	}

	public static PlayerHiddenAttributes GetHiddenAttributes(int playerID)
	{
		throw null;
	}

	public static bool HasConcern(int playerID)
	{
		throw null;
	}

	public static void ResetConcerns(int playerID)
	{
		throw null;
	}

	public static PlayerConcernsManagedClub GetConcernsManagedClub(int playerID)
	{
		throw null;
	}

	public static PlayerConcernsPromiseManager GetPromiseManager(int playerID)
	{
		throw null;
	}

	public bool IsTransferWanted()
	{
		throw null;
	}

	public ePlayerWantsTransferReason GetTransferWantedReason()
	{
		throw null;
	}

	private ePlayerWantsTransferReason DoesManagedPlayerWantTransfer()
	{
		throw null;
	}

	private ePlayerWantsTransferReason DoesUnmanagedPlayerWantTransfer()
	{
		throw null;
	}

	public static bool HasGameTimeConcerns(int playerID)
	{
		throw null;
	}

	public byte GetDescription()
	{
		throw null;
	}

	public void setLastBidDate(DateTime theDate)
	{
		throw null;
	}

	public int GenerateNewContractLengthForUnmanagedClub(int minimum = 1)
	{
		throw null;
	}

	public byte GetPlayerDescriptionFromPosition(int position)
	{
		throw null;
	}

	public DateTime GetPotentialDate()
	{
		throw null;
	}

	public int GetDeclineAge()
	{
		throw null;
	}

	public int GetDeclineAge(int seed, int potentialAge, DateTime startDate, byte startAge)
	{
		throw null;
	}

	public PlayerRatingState GetRatingState()
	{
		throw null;
	}

	public static string GetStatusName(int transferAmount)
	{
		throw null;
	}

	public static string GetSurname(int playerID)
	{
		throw null;
	}

	public static string GetPhotoFilename(int playerID)
	{
		throw null;
	}

	public static string GetForename(int playerID)
	{
		throw null;
	}

	public static void SetPendingTransferExists(int playerId, bool val)
	{
		throw null;
	}

	public static DateTime GetLastTransferDate(int playerID)
	{
		throw null;
	}

	public static short GetCountryDataID(int playerID)
	{
		throw null;
	}

	public static int GetPosition(int playerID, bool preferred = false)
	{
		throw null;
	}

	public int GetPosition(bool preferred = false)
	{
		throw null;
	}

	public bool IsGoalKeeper()
	{
		throw null;
	}

	public static int GetPreferredPosition(int playerID)
	{
		throw null;
	}

	public static bool IsGoalKeeper(int playerID)
	{
		throw null;
	}

	public static DateTime GetDateOfBirth(int playerID)
	{
		throw null;
	}

	public static byte GetFoot(int playerID)
	{
		throw null;
	}

	public static byte GetHeight(int playerID)
	{
		throw null;
	}

	public static byte GetWeight(int playerID)
	{
		throw null;
	}

	public static byte GetSkinColour(int playerID)
	{
		throw null;
	}

	public static byte GetHairStyle(int playerID)
	{
		throw null;
	}

	public static byte GetHairColour(int playerID)
	{
		throw null;
	}

	public static byte GetFacialHair(int playerID)
	{
		throw null;
	}

	public byte GetPotential()
	{
		throw null;
	}

	public static RGYBCode GetRGYBCode(int playerID)
	{
		throw null;
	}

	public static bool GetIndecline(int playerID)
	{
		throw null;
	}

	public static byte GetDescription(int playerID)
	{
		throw null;
	}

	public static string GetPlayerDescriptionString(int playerID)
	{
		throw null;
	}

	public static int GetPlayerDataID(int playerID)
	{
		throw null;
	}

	public static bool IsRespawn(int playerID)
	{
		throw null;
	}

	public static DateTime GetPlayerRespawnDate(int playerID)
	{
		throw null;
	}

	public bool HasRespawnedAnotherPlayer(int playerID)
	{
		throw null;
	}

	public static bool GetRetired(int playerID)
	{
		throw null;
	}

	public bool GetRetired()
	{
		throw null;
	}

	public int YearsToRetirement()
	{
		throw null;
	}

	public static bool IsLoanedToClub(int playerID)
	{
		throw null;
	}

	public bool IsLoanedToClub()
	{
		throw null;
	}

	public bool IsTransferBanned()
	{
		throw null;
	}

	public bool IsInjured()
	{
		throw null;
	}

	public bool NameContains(string searchString)
	{
		throw null;
	}

	public bool IsSuitableForLoan()
	{
		throw null;
	}

	public bool HasBeenTransferedRecently()
	{
		throw null;
	}

	public void CreateNewContract(int wage, DateTime expiryDate)
	{
		throw null;
	}

	public bool IsSuspended(int assocID, int competitionType, int competitionID)
	{
		throw null;
	}

	public double SeasonGameTimePercentage()
	{
		throw null;
	}

	public double SeasonForm()
	{
		throw null;
	}

	public void NotAvailableForMatch(int assocID, int competitionType, int competitionID)
	{
		throw null;
	}

	public void ReturnFromLoan(short clubId)
	{
		throw null;
	}

	public float GetRemainingContractYears()
	{
		throw null;
	}

	public bool IsBidable()
	{
		throw null;
	}

	internal void GenerateRating(byte maxPotential)
	{
		throw null;
	}

	public float GetValue()
	{
		throw null;
	}

	public static byte GetMorale(int playerID)
	{
		throw null;
	}

	public static byte CalcMorale(int playerID)
	{
		throw null;
	}

	public int CalcMoraleFromConcerns()
	{
		throw null;
	}

	public void IncrementMoraleBoost(int amount = 1)
	{
		throw null;
	}

	public byte GetRating(DateTime theDate)
	{
		throw null;
	}

	public byte GetRatingQuick()
	{
		throw null;
	}

	public byte GetRating()
	{
		throw null;
	}

	public double GetRatingPrecise(DateTime theDate, bool getTrainingIncrease = false)
	{
		throw null;
	}

	public static double GetIncreasingRatingFromSinWavePrecise(byte startRating, byte potentialRating, int startAge, int potentialAge, int currentAge)
	{
		throw null;
	}

	public static double GetDecreasingRatingFromSinWavePrecise(byte startRating, byte lowestRating, double startAge, double lowestRatingAge, int currentAge)
	{
		throw null;
	}

	private static bool ShouldUseIncreasingWave(bool inDecline, byte startRating, byte potentialRating, DateTime theDate, DateTime potentialDate)
	{
		throw null;
	}

	private static double UseIncreasingWave(byte startRating, byte potentialRating, int currentDateDays, DateTime potentialDate, DateTime startDate)
	{
		throw null;
	}

	private static double UseDecreasingWave(DateTime declineDate, DateTime startDate, int currentDateDays, byte potentialRating, bool longevity)
	{
		throw null;
	}

	public int GetRatingChangeDate(int year, int month)
	{
		throw null;
	}

	public int GetTransferRating()
	{
		throw null;
	}

	public double GetDisplayRatingPrecise()
	{
		throw null;
	}

	public double GetDisplayRatingAfterTraining()
	{
		throw null;
	}

	static PlayerData()
	{
		throw null;
	}
}
