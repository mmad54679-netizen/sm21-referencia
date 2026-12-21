// namespace: (global)
// kind: class
// source: dump.cs lines 484748-485205

public class Player // TypeDefIndex: 9445
{
	// Fields
	public const short PLAYER_TRANSFER_BAN_DAYS = 274;
	private const int MaxContractLength = 5;
	private const int MaxContractLengthOver32 = 3;
	private static DateTime cachedNextContractExpiryWarningDate; // 0x0
	public static string signPlayerType; // 0x8
	public static int signPlayerPlayerID; // 0x10
	public static int signPlayerClubID; // 0x14
	public static int signPlayerCost; // 0x18

	// Methods

	// RVA: 0x12E1390 Offset: 0x12E1390 VA: 0x12E1390
	public static PlayerRatingState GetRatingState(int playerID) { }

	// RVA: 0x12E1428 Offset: 0x12E1428 VA: 0x12E1428
	public static ePlayerPosition PrimaryRole(int playerID) { }

	// RVA: 0x12E1568 Offset: 0x12E1568 VA: 0x12E1568
	public static bool SetFirstTeam(int playerID) { }

	// RVA: 0x12E1788 Offset: 0x12E1788 VA: 0x12E1788
	public static byte SetSquadNo(int playerID, List<byte> availableNo) { }

	// RVA: 0x12E2000 Offset: 0x12E2000 VA: 0x12E2000
	public static List<byte> GetPlayerForm(int playerID) { }

	// RVA: 0x12E2284 Offset: 0x12E2284 VA: 0x12E2284
	public static void Retire(int playerID) { }

	// RVA: 0x12E282C Offset: 0x12E282C VA: 0x12E282C
	public static bool decidesTransfer(int playerId, short clubFromId, bool transferListed) { }

	// RVA: 0x12E2DD8 Offset: 0x12E2DD8 VA: 0x12E2DD8
	public static bool canGoToClub(int playerId, short clubFromId) { }

	// RVA: 0x12E3024 Offset: 0x12E3024 VA: 0x12E3024
	internal static List<short> getInterestedUnmanagedClubsForPlayer(int playerId, short playerClubId, List<short> partnerClubs) { }

	// RVA: 0x12E36AC Offset: 0x12E36AC VA: 0x12E36AC
	internal static List<short> getInterestedUnmanagedClubsLoanPlayer(int playerId, short playerClubId, List<short> partnerClubs) { }

	// RVA: 0x12E298C Offset: 0x12E298C VA: 0x12E298C
	public static int ratingForClub(int playerid, short biddingClubID) { }

	// RVA: 0x12E3E04 Offset: 0x12E3E04 VA: 0x12E3E04
	public static bool IsRetiring(int playerID) { }

	// RVA: 0x12E1620 Offset: 0x12E1620 VA: 0x12E1620
	public static PlayerStatusInfo GetStatus(int playerID) { }

	// RVA: 0x12E3FDC Offset: 0x12E3FDC VA: 0x12E3FDC
	public static int GetGenericPositionMask(int position) { }

	// RVA: 0x12E400C Offset: 0x12E400C VA: 0x12E400C
	internal static int RetirementCategory(int _PlayerId) { }

	// RVA: 0x12E42E4 Offset: 0x12E42E4 VA: 0x12E42E4
	public static float GetCurrentSeasonNumGamesPlayed(int playerID, short clubID) { }

	// RVA: 0x12E4340 Offset: 0x12E4340 VA: 0x12E4340
	public static int GetNumberOfConsecutiveGamesPlayed(int playerid, short clubID) { }

	// RVA: 0x12E4454 Offset: 0x12E4454 VA: 0x12E4454
	public static int GetNumberOfNoneConsecutiveGamesPlayed(int playerid, short clubID) { }

	// RVA: 0x12E45D0 Offset: 0x12E45D0 VA: 0x12E45D0
	public static float GetRecentNumGamesPlayed(int playerID, short clubID, int numGames = 10) { }

	// RVA: 0x12E4704 Offset: 0x12E4704 VA: 0x12E4704
	public static bool IsChineseBuildPlayer(int playerID) { }

	// RVA: 0x12E47BC Offset: 0x12E47BC VA: 0x12E47BC
	public static string GetName(int playerID, bool longName = False) { }

	// RVA: 0x12E4834 Offset: 0x12E4834 VA: 0x12E4834
	public static string GetName(int playerID, int maxLength, bool longName = False) { }

	// RVA: 0x12E4ACC Offset: 0x12E4ACC VA: 0x12E4ACC
	public static string GetSurname(int playerID, bool checkDuplicate = False) { }

	// RVA: 0x12E49E8 Offset: 0x12E49E8 VA: 0x12E49E8
	public static string GetShortName(int PlayerID) { }

	// RVA: 0x12E4D1C Offset: 0x12E4D1C VA: 0x12E4D1C
	public static int GetAssociationID(int playerID) { }

	// RVA: 0x12E4DC0 Offset: 0x12E4DC0 VA: 0x12E4DC0
	public static int GetRandomPosition() { }

	// RVA: 0x12E4E60 Offset: 0x12E4E60 VA: 0x12E4E60
	public static bool NotPlayedInLastFourMatches(int playerID) { }

	// RVA: 0x12E4F88 Offset: 0x12E4F88 VA: 0x12E4F88
	public static bool IsNotMatchFit(int playerID) { }

	// RVA: 0x12E5164 Offset: 0x12E5164 VA: 0x12E5164
	public static bool GetInDecline(int playerID) { }

	// RVA: 0x12E5350 Offset: 0x12E5350 VA: 0x12E5350
	public static byte GetDescription(int playerID) { }

	// RVA: 0x12E53E8 Offset: 0x12E53E8 VA: 0x12E53E8
	public static byte GetAge(int playerID) { }

	// RVA: 0x12E5484 Offset: 0x12E5484 VA: 0x12E5484
	public static byte GetAge(int playerID, DateTime theDate) { }

	// RVA: 0x12E552C Offset: 0x12E552C VA: 0x12E552C
	public static double GetAgeInDays(int playerID) { }

	// RVA: 0x12E55F4 Offset: 0x12E55F4 VA: 0x12E55F4
	public static int YearsToRetirement(int playerId) { }

	// RVA: 0x12E568C Offset: 0x12E568C VA: 0x12E568C
	public static bool IsSuitableBigPlayer(int playerid) { }

	// RVA: 0x12E57EC Offset: 0x12E57EC VA: 0x12E57EC
	public static int GetAgeInMonths(int playerID) { }

	// RVA: 0x12E3F0C Offset: 0x12E3F0C VA: 0x12E3F0C
	public static short GetClubIDLoanParent(int playerID) { }

	// RVA: 0x12E1E30 Offset: 0x12E1E30 VA: 0x12E1E30
	public static short GetClubID(int playerID) { }

	// RVA: 0x12E58FC Offset: 0x12E58FC VA: 0x12E58FC
	public static int GetDisplayRating(int playerID) { }

	// RVA: 0x12E59CC Offset: 0x12E59CC VA: 0x12E59CC
	public static float GetDisplayRatingByDate(int playerID, DateTime date) { }

	// RVA: 0x12E5AD8 Offset: 0x12E5AD8 VA: 0x12E5AD8
	public static double GetDisplayRatingPrecise(int playerID) { }

	// RVA: 0x12E5B70 Offset: 0x12E5B70 VA: 0x12E5B70
	public static double GetDisplayRatingAfterTraining(int playerID) { }

	// RVA: 0x12E3E74 Offset: 0x12E3E74 VA: 0x12E3E74
	public static byte GetRating(int playerID) { }

	// RVA: 0x12E5C08 Offset: 0x12E5C08 VA: 0x12E5C08
	public static double GetRatingPrecise(int playerID, DateTime theDate, bool getTrainingIncrease = False) { }

	// RVA: 0x12E52A8 Offset: 0x12E52A8 VA: 0x12E52A8
	public static byte GetRating(int playerID, DateTime theDate) { }

	// RVA: 0x12E5CB8 Offset: 0x12E5CB8 VA: 0x12E5CB8
	public static DateTime GetPotentialDate(int playerID) { }

	// RVA: 0x12E410C Offset: 0x12E410C VA: 0x12E410C
	public static byte GetRatingQuick(int playerID) { }

	// RVA: 0x12E41D4 Offset: 0x12E41D4 VA: 0x12E41D4
	public static int GetPosition(int playerID, bool preferred = False) { }

	// RVA: 0x12E5054 Offset: 0x12E5054 VA: 0x12E5054
	public static byte GetFitness(int playerID) { }

	// RVA: 0x12E5EDC Offset: 0x12E5EDC VA: 0x12E5EDC
	public static bool GetFirstTeam(int playerID) { }

	// RVA: 0x12E424C Offset: 0x12E424C VA: 0x12E424C
	public static PLAYER_LONGEVITY GetLongevity(int playerID) { }

	// RVA: 0x12E6140 Offset: 0x12E6140 VA: 0x12E6140
	public static byte GetMatchDayRating(int playerID) { }

	// RVA: 0x12E3614 Offset: 0x12E3614 VA: 0x12E3614
	public static float GetValue(int playerID) { }

	// RVA: 0x12E61A4 Offset: 0x12E61A4 VA: 0x12E61A4
	public static byte GetMorale(int playerID) { }

	// RVA: 0x12E620C Offset: 0x12E620C VA: 0x12E620C
	public static int IsTrainingAsDesired(int playerID, int workrate, int intensity) { }

	// RVA: 0x12E6248 Offset: 0x12E6248 VA: 0x12E6248
	public static bool IsPlayingWell(int playerID) { }

	// RVA: 0x12E62CC Offset: 0x12E62CC VA: 0x12E62CC
	public static float GetRecentAveragePerformance(int playerID) { }

	// RVA: 0x12E679C Offset: 0x12E679C VA: 0x12E679C
	public static byte GetRetirementAge(int playerID) { }

	// RVA: 0x12E5D50 Offset: 0x12E5D50 VA: 0x12E5D50
	public static byte CalcFitness(int playerID) { }

	// RVA: 0x12E6834 Offset: 0x12E6834 VA: 0x12E6834
	public static double GetPlayerBasicValue(byte playerRating, bool isPeaked, int playerPotential = 0) { }

	// RVA: 0x12E69A4 Offset: 0x12E69A4 VA: 0x12E69A4
	public static byte ChangeMorale(int playerID, int change, bool replayed) { }

	// RVA: 0x12E6B14 Offset: 0x12E6B14 VA: 0x12E6B14
	private static bool IsPlayerMoralCapped(int playerID) { }

	// RVA: 0x12E6BE4 Offset: 0x12E6BE4 VA: 0x12E6BE4
	public static void SetMorale(int playerID, int newMorale) { }

	// RVA: 0x12E6D40 Offset: 0x12E6D40 VA: 0x12E6D40
	public static void RejectTransferOffer(int playerID, eBidStatus rejectReason) { }

	// RVA: 0x12E6F3C Offset: 0x12E6F3C VA: 0x12E6F3C
	public static List<int> GetFavouriteTeamMates(int playerId) { }

	// RVA: 0x12E6FA0 Offset: 0x12E6FA0 VA: 0x12E6FA0
	public static void AddToShortList(int playerID, bool replayed) { }

	// RVA: 0x12E272C Offset: 0x12E272C VA: 0x12E272C
	public static void RemoveFromShortList(int playerID) { }

	// RVA: 0x12E70EC Offset: 0x12E70EC VA: 0x12E70EC
	public static bool IsOnShortList(int playerID) { }

	// RVA: 0x12E7184 Offset: 0x12E7184 VA: 0x12E7184
	public static bool IsInjured(int playerID) { }

	// RVA: 0x12E721C Offset: 0x12E721C VA: 0x12E721C
	public static bool WasInjured(int playerID, DateTime date) { }

	// RVA: 0x12E74C0 Offset: 0x12E74C0 VA: 0x12E74C0
	public static string getInjuryName(int playerID) { }

	// RVA: 0x12E7790 Offset: 0x12E7790 VA: 0x12E7790
	public static DateTime getInjuryReturnDate(int playerID) { }

	// RVA: 0x12E79EC Offset: 0x12E79EC VA: 0x12E79EC
	public static double getInjuryDaysLeft(int playerID) { }

	// RVA: 0x12E7AE0 Offset: 0x12E7AE0 VA: 0x12E7AE0
	public static bool IsDaysInjuredGreaterThan(int playerID, int injuryDays = 0) { }

	// RVA: 0x12E7B8C Offset: 0x12E7B8C VA: 0x12E7B8C
	public static double getHealCost(int playerID) { }

	// RVA: 0x12E7C34 Offset: 0x12E7C34 VA: 0x12E7C34
	public static bool IsResting(int playerID) { }

	// RVA: 0x12E7CC8 Offset: 0x12E7CC8 VA: 0x12E7CC8
	public static DateTime GetRestReturnDate(int playerID) { }

	// RVA: 0x12E7D5C Offset: 0x12E7D5C VA: 0x12E7D5C
	public static void ReturnFromRest(int playerID) { }

	// RVA: 0x12E7DF0 Offset: 0x12E7DF0 VA: 0x12E7DF0
	public static float GetAttributeIncrease(int playerID, int att, float attVal) { }

	// RVA: 0x12E7F64 Offset: 0x12E7F64 VA: 0x12E7F64
	public static bool HasPlayerRatingIncreasedRecently(int playerID) { }

	// RVA: 0x12E80B4 Offset: 0x12E80B4 VA: 0x12E80B4
	public static bool IsSuspended(int playerID, int assocID, int competitionType, int competitionID) { }

	// RVA: 0x12E8174 Offset: 0x12E8174 VA: 0x12E8174
	public static int getSuspendedNumGames(int playerID, int assocID, int competitionType, int competitionID) { }

	// RVA: 0x12E84AC Offset: 0x12E84AC VA: 0x12E84AC
	public static void InitPlayerProfiles() { }

	// RVA: 0x12E8528 Offset: 0x12E8528 VA: 0x12E8528
	public static void RemoveInvalidPlayersFromLineup(int playerID, bool createMsg = True) { }

	// RVA: 0x12E1ED4 Offset: 0x12E1ED4 VA: 0x12E1ED4
	public static byte GetRatingInClub(int playerID, short clubID) { }

	// RVA: 0x12E886C Offset: 0x12E886C VA: 0x12E886C
	public static void RemoveNewlyRetired(List<int> playersToRemove) { }

	// RVA: 0x12E8A00 Offset: 0x12E8A00 VA: 0x12E8A00
	public static bool HasRecentOrImminentRatingChange(int playerID) { }

	// RVA: 0x12E8C08 Offset: 0x12E8C08 VA: 0x12E8C08
	public static bool HasRecentManagedRatingChange(int playerID) { }

	// RVA: 0x12E8B98 Offset: 0x12E8B98 VA: 0x12E8B98
	public static PlayerRatingHistory GetLastRatingChange(int playerID) { }

	// RVA: 0x12E8DAC Offset: 0x12E8DAC VA: 0x12E8DAC
	public static bool InDeclineAccurate(int playerID) { }

	// RVA: 0x12E8EC0 Offset: 0x12E8EC0 VA: 0x12E8EC0
	public static bool PlayerBidAllowed(int playerID, bool ignoreTransferBan) { }

	// RVA: 0x12E2F8C Offset: 0x12E2F8C VA: 0x12E2F8C
	public static bool IsTransferBanned(int playerid) { }

	// RVA: 0x12E9298 Offset: 0x12E9298 VA: 0x12E9298
	public static void RefreshPlayerCachedRating(int playerId) { }

	// RVA: 0x12E9394 Offset: 0x12E9394 VA: 0x12E9394
	public static bool IsRetired(int playerId) { }

	// RVA: 0x12E9434 Offset: 0x12E9434 VA: 0x12E9434
	public static bool IsEligibleForTransferBids(int playerId) { }

	// RVA: 0x12E9590 Offset: 0x12E9590 VA: 0x12E9590
	public static bool IsOnTransferList(int playerId) { }

	// RVA: 0x12E95FC Offset: 0x12E95FC VA: 0x12E95FC
	public static bool IsOnLoanList(int playerId) { }

	// RVA: 0x12E9668 Offset: 0x12E9668 VA: 0x12E9668
	public static bool AddToTransferList(int playerId) { }

	// RVA: 0x12E96D4 Offset: 0x12E96D4 VA: 0x12E96D4
	internal static int GetLeagueDataId(int PlayerId) { }

	// RVA: 0x12E9740 Offset: 0x12E9740 VA: 0x12E9740
	public static PlayerTeamCohesion GetTeamCohesion(int playerID) { }

	// RVA: 0x12E97B4 Offset: 0x12E97B4 VA: 0x12E97B4
	public static int GetWages(int playerID) { }

	// RVA: 0x12E984C Offset: 0x12E984C VA: 0x12E984C
	public static double GetDaysRemainingOnContract(int playerID) { }

	// RVA: 0x12E9948 Offset: 0x12E9948 VA: 0x12E9948
	public static DateTime GetContractExpiryDate(int playerId) { }

	// RVA: 0x12E99E0 Offset: 0x12E99E0 VA: 0x12E99E0
	public static byte GetYearsLeftOnContract(int playerId) { }

	// RVA: 0x12E9ADC Offset: 0x12E9ADC VA: 0x12E9ADC
	public static DateTime GetNextContractExpiryDate(int leagueId = -1) { }

	// RVA: 0x12E9CA8 Offset: 0x12E9CA8 VA: 0x12E9CA8
	public static bool WillPlayerRenewContract(int playerId) { }

	// RVA: 0x12E9D40 Offset: 0x12E9D40 VA: 0x12E9D40
	public static bool WillAcceptSquadStatus(PlayerData playerData, ePlayerSquadStatus squadStatus, short clubID) { }

	// RVA: 0x12E9E34 Offset: 0x12E9E34 VA: 0x12E9E34
	public static ePlayerSquadStatus GetExpectedSquadStatusForClub(PlayerData playerData, short clubID) { }

	// RVA: 0x12E9E4C Offset: 0x12E9E4C VA: 0x12E9E4C
	public static ePlayerSquadStatus GetWantedSquadStatusForAge(int playerID) { }

	// RVA: 0x12E9EE4 Offset: 0x12E9EE4 VA: 0x12E9EE4
	public static bool IsPlayerHappyWithReducedSquadStatus(int playerID, short clubID) { }

	// RVA: 0x12E9F8C Offset: 0x12E9F8C VA: 0x12E9F8C
	public static double GetPlayerSquadRoleMultiplier(byte playerRating, double teamRating) { }

	// RVA: 0x12E9FA8 Offset: 0x12E9FA8 VA: 0x12E9FA8
	public static double GetTeamRatingMultiplier(int teamRating) { }

	// RVA: 0x12E9FBC Offset: 0x12E9FBC VA: 0x12E9FBC
	public static double GetLeagueRatingMultiplier(float leagueRating) { }

	// RVA: 0x12E9FD0 Offset: 0x12E9FD0 VA: 0x12E9FD0
	public static double GetContractLengthMultiplier(int contractLength) { }

	// RVA: 0x12E9FF0 Offset: 0x12E9FF0 VA: 0x12E9FF0
	public static int GenerateNewContractWages(int playerId, short clubIdFrom, int contractLength) { }

	// RVA: 0x12EA268 Offset: 0x12EA268 VA: 0x12EA268
	public static int GenerateNewContractWages(double value, double squadRoleMultiplier, double teamRatingMultiplier, double divisionRatingMultiplier, double contractLengthMultiplier) { }

	// RVA: 0x12EA314 Offset: 0x12EA314 VA: 0x12EA314
	public static bool CanExtendContract(int playerID) { }

	// RVA: 0x12EA40C Offset: 0x12EA40C VA: 0x12EA40C
	public static float CalculateExpectedNewContractLength(int playerID) { }

	// RVA: 0x12EA6C4 Offset: 0x12EA6C4 VA: 0x12EA6C4
	public static double GetRequestedWageMultiplier(PlayerData playerData) { }

	// RVA: 0x12EA540 Offset: 0x12EA540 VA: 0x12EA540
	public static int GetMinimumContractOfferLength(int playerID) { }

	// RVA: 0x12EA390 Offset: 0x12EA390 VA: 0x12EA390
	public static int GetMaximumContractOfferLength(int playerID) { }

	// RVA: 0x12EA860 Offset: 0x12EA860 VA: 0x12EA860
	public static float CalculateTotalSigningFee(int playerId, short toClubId) { }

	// RVA: 0x12EA8F0 Offset: 0x12EA8F0 VA: 0x12EA8F0
	public static float CalculatePlayerSigningFee(int playerId, short toClubId) { }

	// RVA: 0x12EA998 Offset: 0x12EA998 VA: 0x12EA998
	public static float CalculatePlayerCompensationFee(int playerId) { }

	// RVA: 0x12EAA30 Offset: 0x12EAA30 VA: 0x12EAA30
	public static DateTime ConvertContractYearsToDate(int numYears, int leagueId = -1) { }

	// RVA: 0x12EAB78 Offset: 0x12EAB78 VA: 0x12EAB78
	public static DateTime GetNextContractExpiryWarningDate() { }

	// RVA: 0x12EAE68 Offset: 0x12EAE68 VA: 0x12EAE68
	public static int GenerateInitialPlayerContractWage(PlayerData playerData, PlayerContractHelper helper, int contractLength) { }

	// RVA: 0x12EAF5C Offset: 0x12EAF5C VA: 0x12EAF5C
	public static void GetPlayerInfoString(int playerID, short clubID, GameObject playerClone) { }

	// RVA: 0x12EBA50 Offset: 0x12EBA50 VA: 0x12EBA50
	public static string GetPlayerInfoString(int playerID, short clubID) { }

	// RVA: 0x12EBFE4 Offset: 0x12EBFE4 VA: 0x12EBFE4
	public static Color GetPositionColour(int playerID) { }

	// RVA: 0x12EC08C Offset: 0x12EC08C VA: 0x12EC08C
	public static double GetReleaseCompensationAmount(int playerId) { }

	// RVA: 0x12EC1E0 Offset: 0x12EC1E0 VA: 0x12EC1E0
	public static void SignPlayer(int playerID, short clubID, bool discount = False) { }

	// RVA: 0x12EC774 Offset: 0x12EC774 VA: 0x12EC774
	public static void SignPlayerCallback(UnityWebRequest response) { }

	// RVA: 0x12EC5E4 Offset: 0x12EC5E4 VA: 0x12EC5E4
	protected static void ShowNotEnoughCreditsModal() { }

	// RVA: 0x12EC578 Offset: 0x12EC578 VA: 0x12EC578
	public static int GetCreditPlayerValue(float passedValue) { }

	// RVA: 0x12ECC40 Offset: 0x12ECC40 VA: 0x12ECC40
	public static int GetNewCreditPlayerValue(float passedValue) { }

	// RVA: 0x12ECD4C Offset: 0x12ECD4C VA: 0x12ECD4C
	public static int GetNewCreditPlayerValueSpotlight(float passedValue) { }

	// RVA: 0x12EC514 Offset: 0x12EC514 VA: 0x12EC514
	public static float GetValueForShop(int playerID) { }

	// RVA: 0x12ECE64 Offset: 0x12ECE64 VA: 0x12ECE64
	public static string GetMoraleName(byte morale) { }

	// RVA: 0x12ECF9C Offset: 0x12ECF9C VA: 0x12ECF9C
	public static void MoveToFirstTeamNewPlayer(int playerID) { }

	// RVA: 0x12ED1CC Offset: 0x12ED1CC VA: 0x12ED1CC
	public static bool MoveToReserveTeamNewPlayer(int playerID, bool showToast = True, int replacementID = 0) { }

	// RVA: 0x12ED420 Offset: 0x12ED420 VA: 0x12ED420
	public static bool SetReserveTeam(int playerID, int replacementID = 0) { }

	// RVA: 0x12ED710 Offset: 0x12ED710 VA: 0x12ED710
	private static bool CanMoveChinesePlayerToReserveTeam(int movedPlayerID) { }

	// RVA: 0x12EDA18 Offset: 0x12EDA18 VA: 0x12EDA18
	public static void ReleasePlayer(int playerID) { }

	// RVA: 0x12EDFF0 Offset: 0x12EDFF0 VA: 0x12EDFF0
	private static void ReleasePlayerConfirmed(int playerID) { }

	// RVA: 0x12EE4A8 Offset: 0x12EE4A8 VA: 0x12EE4A8
	public void .ctor() { }

	// RVA: 0x12EE4B0 Offset: 0x12EE4B0 VA: 0x12EE4B0
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39FA8 Offset: 0xE39FA8 VA: 0xE39FA8
