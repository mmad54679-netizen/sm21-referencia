using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Player
{
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass18_0()
		{
			throw null;
		}

		internal bool _003CGetNumberOfNoneConsecutiveGamesPlayed_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal bool _003CNotPlayedInLastFourMatches_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, byte> _003C_003E9__50_0;

		public static Func<TransferBid, bool> _003C_003E9__131_0;

		public static Func<TransferBid, bool> _003C_003E9__132_0;

		public static Action _003C_003E9__141_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CGetFirstTeam_003Eb__50_0(int i)
		{
			throw null;
		}

		internal bool _003CGetPlayerInfoString_003Eb__131_0(TransferBid x)
		{
			throw null;
		}

		internal bool _003CGetPlayerInfoString_003Eb__132_0(TransferBid x)
		{
			throw null;
		}

		internal void _003CShowNotEnoughCreditsModal_003Eb__141_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass151_0
	{
		public bool isNewYouthPlayer;

		public int playerID;

		public _003C_003Ec__DisplayClass151_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass151_1
	{
		public bool enoughFunds;

		public _003C_003Ec__DisplayClass151_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass151_1()
		{
			throw null;
		}

		internal void _003CReleasePlayer_003Eb__0()
		{
			throw null;
		}
	}

	public const short PLAYER_TRANSFER_BAN_DAYS = 274;

	private const int MaxContractLength = 5;

	private const int MaxContractLengthOver32 = 3;

	private static DateTime cachedNextContractExpiryWarningDate;

	public static string signPlayerType;

	public static int signPlayerPlayerID;

	public static int signPlayerClubID;

	public static int signPlayerCost;

	public static PlayerRatingState GetRatingState(int playerID)
	{
		throw null;
	}

	public static ePlayerPosition PrimaryRole(int playerID)
	{
		throw null;
	}

	public static bool SetFirstTeam(int playerID)
	{
		throw null;
	}

	public static byte SetSquadNo(int playerID, List<byte> availableNo = null)
	{
		throw null;
	}

	public static List<byte> GetPlayerForm(int playerID)
	{
		throw null;
	}

	public static void Retire(int playerID)
	{
		throw null;
	}

	public static bool decidesTransfer(int playerId, short clubFromId, bool transferListed)
	{
		throw null;
	}

	public static bool canGoToClub(int playerId, short clubFromId)
	{
		throw null;
	}

	internal static List<short> getInterestedUnmanagedClubsForPlayer(int playerId, short playerClubId, List<short> partnerClubs = null)
	{
		throw null;
	}

	internal static List<short> getInterestedUnmanagedClubsLoanPlayer(int playerId, short playerClubId, List<short> partnerClubs = null)
	{
		throw null;
	}

	public static int ratingForClub(int playerid, short biddingClubID)
	{
		throw null;
	}

	public static bool IsRetiring(int playerID)
	{
		throw null;
	}

	public static PlayerStatusInfo GetStatus(int playerID)
	{
		throw null;
	}

	public static int GetGenericPositionMask(int position)
	{
		throw null;
	}

	internal static int RetirementCategory(int _PlayerId)
	{
		throw null;
	}

	public static float GetCurrentSeasonNumGamesPlayed(int playerID, short clubID)
	{
		throw null;
	}

	public static int GetNumberOfConsecutiveGamesPlayed(int playerid, short clubID)
	{
		throw null;
	}

	public static int GetNumberOfNoneConsecutiveGamesPlayed(int playerid, short clubID)
	{
		throw null;
	}

	public static float GetRecentNumGamesPlayed(int playerID, short clubID, int numGames = 10)
	{
		throw null;
	}

	public static bool IsChineseBuildPlayer(int playerID)
	{
		throw null;
	}

	public static string GetName(int playerID, bool longName = false)
	{
		throw null;
	}

	public static string GetName(int playerID, int maxLength, bool longName = false)
	{
		throw null;
	}

	public static string GetSurname(int playerID, bool checkDuplicate = false)
	{
		throw null;
	}

	public static string GetShortName(int PlayerID)
	{
		throw null;
	}

	public static int GetAssociationID(int playerID)
	{
		throw null;
	}

	public static int GetRandomPosition()
	{
		throw null;
	}

	public static bool NotPlayedInLastFourMatches(int playerID)
	{
		throw null;
	}

	public static bool IsNotMatchFit(int playerID)
	{
		throw null;
	}

	public static bool GetInDecline(int playerID)
	{
		throw null;
	}

	public static byte GetDescription(int playerID)
	{
		throw null;
	}

	public static byte GetAge(int playerID)
	{
		throw null;
	}

	public static byte GetAge(int playerID, DateTime theDate)
	{
		throw null;
	}

	public static double GetAgeInDays(int playerID)
	{
		throw null;
	}

	public static int YearsToRetirement(int playerId)
	{
		throw null;
	}

	public static bool IsSuitableBigPlayer(int playerid)
	{
		throw null;
	}

	public static int GetAgeInMonths(int playerID)
	{
		throw null;
	}

	public static short GetClubIDLoanParent(int playerID)
	{
		throw null;
	}

	public static short GetClubID(int playerID)
	{
		throw null;
	}

	public static int GetDisplayRating(int playerID)
	{
		throw null;
	}

	public static float GetDisplayRatingByDate(int playerID, DateTime date)
	{
		throw null;
	}

	public static double GetDisplayRatingPrecise(int playerID)
	{
		throw null;
	}

	public static double GetDisplayRatingAfterTraining(int playerID)
	{
		throw null;
	}

	public static byte GetRating(int playerID)
	{
		throw null;
	}

	public static double GetRatingPrecise(int playerID, DateTime theDate, bool getTrainingIncrease = false)
	{
		throw null;
	}

	public static byte GetRating(int playerID, DateTime theDate)
	{
		throw null;
	}

	public static DateTime GetPotentialDate(int playerID)
	{
		throw null;
	}

	public static byte GetRatingQuick(int playerID)
	{
		throw null;
	}

	public static int GetPosition(int playerID, bool preferred = false)
	{
		throw null;
	}

	public static byte GetFitness(int playerID)
	{
		throw null;
	}

	public static bool GetFirstTeam(int playerID)
	{
		throw null;
	}

	public static PLAYER_LONGEVITY GetLongevity(int playerID)
	{
		throw null;
	}

	public static byte GetMatchDayRating(int playerID)
	{
		throw null;
	}

	public static float GetValue(int playerID)
	{
		throw null;
	}

	public static byte GetMorale(int playerID)
	{
		throw null;
	}

	public static int IsTrainingAsDesired(int playerID, int workrate, int intensity)
	{
		throw null;
	}

	public static bool IsPlayingWell(int playerID)
	{
		throw null;
	}

	public static float GetRecentAveragePerformance(int playerID)
	{
		throw null;
	}

	public static byte GetRetirementAge(int playerID)
	{
		throw null;
	}

	public static byte CalcFitness(int playerID)
	{
		throw null;
	}

	public static double GetPlayerBasicValue(byte playerRating, bool isPeaked, int playerPotential = 0)
	{
		throw null;
	}

	public static byte ChangeMorale(int playerID, int change, bool replayed)
	{
		throw null;
	}

	private static bool IsPlayerMoralCapped(int playerID)
	{
		throw null;
	}

	public static void SetMorale(int playerID, int newMorale)
	{
		throw null;
	}

	public static void RejectTransferOffer(int playerID, eBidStatus rejectReason)
	{
		throw null;
	}

	public static List<int> GetFavouriteTeamMates(int playerId)
	{
		throw null;
	}

	public static void AddToShortList(int playerID, bool replayed)
	{
		throw null;
	}

	public static void RemoveFromShortList(int playerID)
	{
		throw null;
	}

	public static bool IsOnShortList(int playerID)
	{
		throw null;
	}

	public static bool IsInjured(int playerID)
	{
		throw null;
	}

	public static bool WasInjured(int playerID, DateTime date)
	{
		throw null;
	}

	public static string getInjuryName(int playerID)
	{
		throw null;
	}

	public static DateTime getInjuryReturnDate(int playerID)
	{
		throw null;
	}

	public static double getInjuryDaysLeft(int playerID)
	{
		throw null;
	}

	public static bool IsDaysInjuredGreaterThan(int playerID, int injuryDays = 0)
	{
		throw null;
	}

	public static double getHealCost(int playerID)
	{
		throw null;
	}

	public static bool IsResting(int playerID)
	{
		throw null;
	}

	public static DateTime GetRestReturnDate(int playerID)
	{
		throw null;
	}

	public static void ReturnFromRest(int playerID)
	{
		throw null;
	}

	public static float GetAttributeIncrease(int playerID, int att, float attVal)
	{
		throw null;
	}

	public static bool HasPlayerRatingIncreasedRecently(int playerID)
	{
		throw null;
	}

	public static bool IsSuspended(int playerID, int assocID, int competitionType, int competitionID)
	{
		throw null;
	}

	public static int getSuspendedNumGames(int playerID, int assocID, int competitionType, int competitionID)
	{
		throw null;
	}

	public static void InitPlayerProfiles()
	{
		throw null;
	}

	public static void RemoveInvalidPlayersFromLineup(int playerID, bool createMsg = true)
	{
		throw null;
	}

	public static byte GetRatingInClub(int playerID, short clubID)
	{
		throw null;
	}

	public static void RemoveNewlyRetired(List<int> playersToRemove)
	{
		throw null;
	}

	public static bool HasRecentOrImminentRatingChange(int playerID)
	{
		throw null;
	}

	public static bool HasRecentManagedRatingChange(int playerID)
	{
		throw null;
	}

	public static PlayerRatingHistory GetLastRatingChange(int playerID)
	{
		throw null;
	}

	public static bool InDeclineAccurate(int playerID)
	{
		throw null;
	}

	public static bool PlayerBidAllowed(int playerID, bool ignoreTransferBan)
	{
		throw null;
	}

	public static bool IsTransferBanned(int playerid)
	{
		throw null;
	}

	public static void RefreshPlayerCachedRating(int playerId)
	{
		throw null;
	}

	public static bool IsRetired(int playerId)
	{
		throw null;
	}

	public static bool IsEligibleForTransferBids(int playerId)
	{
		throw null;
	}

	public static bool IsOnTransferList(int playerId)
	{
		throw null;
	}

	public static bool IsOnLoanList(int playerId)
	{
		throw null;
	}

	public static bool AddToTransferList(int playerId)
	{
		throw null;
	}

	internal static int GetLeagueDataId(int PlayerId)
	{
		throw null;
	}

	public static PlayerTeamCohesion GetTeamCohesion(int playerID)
	{
		throw null;
	}

	public static int GetWages(int playerID)
	{
		throw null;
	}

	public static double GetDaysRemainingOnContract(int playerID)
	{
		throw null;
	}

	public static DateTime GetContractExpiryDate(int playerId)
	{
		throw null;
	}

	public static byte GetYearsLeftOnContract(int playerId)
	{
		throw null;
	}

	public static DateTime GetNextContractExpiryDate(int leagueId = -1)
	{
		throw null;
	}

	public static bool WillPlayerRenewContract(int playerId)
	{
		throw null;
	}

	public static bool WillAcceptSquadStatus(PlayerData playerData, ePlayerSquadStatus squadStatus, short clubID)
	{
		throw null;
	}

	public static ePlayerSquadStatus GetExpectedSquadStatusForClub(PlayerData playerData, short clubID)
	{
		throw null;
	}

	public static ePlayerSquadStatus GetWantedSquadStatusForAge(int playerID)
	{
		throw null;
	}

	public static bool IsPlayerHappyWithReducedSquadStatus(int playerID, short clubID)
	{
		throw null;
	}

	public static double GetPlayerSquadRoleMultiplier(byte playerRating, double teamRating)
	{
		throw null;
	}

	public static double GetTeamRatingMultiplier(int teamRating)
	{
		throw null;
	}

	public static double GetLeagueRatingMultiplier(float leagueRating)
	{
		throw null;
	}

	public static double GetContractLengthMultiplier(int contractLength)
	{
		throw null;
	}

	public static int GenerateNewContractWages(int playerId, short clubIdFrom, int contractLength)
	{
		throw null;
	}

	public static int GenerateNewContractWages(double value, double squadRoleMultiplier, double teamRatingMultiplier, double divisionRatingMultiplier, double contractLengthMultiplier)
	{
		throw null;
	}

	public static bool CanExtendContract(int playerID)
	{
		throw null;
	}

	public static float CalculateExpectedNewContractLength(int playerID)
	{
		throw null;
	}

	public static double GetRequestedWageMultiplier(PlayerData playerData)
	{
		throw null;
	}

	public static int GetMinimumContractOfferLength(int playerID)
	{
		throw null;
	}

	public static int GetMaximumContractOfferLength(int playerID)
	{
		throw null;
	}

	public static float CalculateTotalSigningFee(int playerId, short toClubId)
	{
		throw null;
	}

	public static float CalculatePlayerSigningFee(int playerId, short toClubId)
	{
		throw null;
	}

	public static float CalculatePlayerCompensationFee(int playerId)
	{
		throw null;
	}

	public static DateTime ConvertContractYearsToDate(int numYears, int leagueId = -1)
	{
		throw null;
	}

	public static DateTime GetNextContractExpiryWarningDate()
	{
		throw null;
	}

	public static int GenerateInitialPlayerContractWage(PlayerData playerData, PlayerContractHelper helper, int contractLength)
	{
		throw null;
	}

	public static void GetPlayerInfoString(int playerID, short clubID, GameObject playerClone)
	{
		throw null;
	}

	public static string GetPlayerInfoString(int playerID, short clubID)
	{
		throw null;
	}

	public static Color GetPositionColour(int playerID)
	{
		throw null;
	}

	public static double GetReleaseCompensationAmount(int playerId)
	{
		throw null;
	}

	public static void SignPlayer(int playerID, short clubID, bool discount = false)
	{
		throw null;
	}

	public static void SignPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	protected static void ShowNotEnoughCreditsModal()
	{
		throw null;
	}

	public static int GetCreditPlayerValue(float passedValue)
	{
		throw null;
	}

	public static int GetNewCreditPlayerValue(float passedValue)
	{
		throw null;
	}

	public static int GetNewCreditPlayerValueSpotlight(float passedValue)
	{
		throw null;
	}

	public static float GetValueForShop(int playerID)
	{
		throw null;
	}

	public static string GetMoraleName(byte morale)
	{
		throw null;
	}

	public static void MoveToFirstTeamNewPlayer(int playerID)
	{
		throw null;
	}

	public static bool MoveToReserveTeamNewPlayer(int playerID, bool showToast = true, int replacementID = 0)
	{
		throw null;
	}

	public static bool SetReserveTeam(int playerID, int replacementID = 0)
	{
		throw null;
	}

	private static bool CanMoveChinesePlayerToReserveTeam(int movedPlayerID)
	{
		throw null;
	}

	public static void ReleasePlayer(int playerID)
	{
		throw null;
	}

	private static void ReleasePlayerConfirmed(int playerID)
	{
		throw null;
	}

	public Player()
	{
		throw null;
	}

	static Player()
	{
		throw null;
	}
}
