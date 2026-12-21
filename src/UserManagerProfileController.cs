using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public static class UserManagerProfileController
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ManagerTrait, bool> _003C_003E9__9_0;

		public static Func<CareerEntry, short> _003C_003E9__20_1;

		public static Func<CareerEntryList, IGrouping<short, CareerEntry>> _003C_003E9__20_0;

		public static Func<KeyValuePair<string, CareerEntryList>, IEnumerable<CareerEntry>> _003C_003E9__21_0;

		public static Func<CareerEntry, IEnumerable<SeasonHistory>> _003C_003E9__22_1;

		public static Func<KeyValuePair<string, CareerEntryList>, IEnumerable<SeasonHistory>> _003C_003E9__22_0;

		public static Func<SeasonHistory, int> _003C_003E9__23_0;

		public static Func<SeasonHistory, int> _003C_003E9__23_1;

		public static Func<SeasonHistory, int> _003C_003E9__23_2;

		public static Func<SeasonHistory, int> _003C_003E9__23_3;

		public static Func<SeasonHistory, int> _003C_003E9__23_4;

		public static Func<SeasonHistory, int> _003C_003E9__23_5;

		public static Func<SeasonHistory, int> _003C_003E9__23_6;

		public static Func<SeasonHistory, int> _003C_003E9__23_7;

		public static Func<Trophy, int> _003C_003E9__23_9;

		public static Func<TrophyList, int> _003C_003E9__23_8;

		public static Converter<ManagerTrait, UsersManagerTraits> _003C_003E9__27_1;

		public static Func<UsersManagerTraits, ManagerType> _003C_003E9__28_0;

		public static Func<IGrouping<ManagerType, UsersManagerTraits>, ManagerType> _003C_003E9__28_1;

		public static Func<IGrouping<ManagerType, UsersManagerTraits>, List<UsersManagerTraits>> _003C_003E9__28_2;

		public static Func<UsersManagerTraits, int> _003C_003E9__28_6;

		public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, int> _003C_003E9__28_3;

		public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, ManagerType> _003C_003E9__28_4;

		public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, List<UsersManagerTraits>> _003C_003E9__28_5;

		public static UnityAction _003C_003E9__54_0;

		public static UnityAction _003C_003E9__58_1;

		public static UnityAction _003C_003E9__58_0;

		public static UnityAction _003C_003E9__62_1;

		public static UnityAction _003C_003E9__62_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CPopulateStaticManagerTraits_003Eb__9_0(ManagerTrait i)
		{
			throw null;
		}

		internal IGrouping<short, CareerEntry> _003CManagedInMultipleCountries_003Eb__20_0(CareerEntryList i)
		{
			throw null;
		}

		internal short _003CManagedInMultipleCountries_003Eb__20_1(CareerEntry x)
		{
			throw null;
		}

		internal IEnumerable<CareerEntry> _003CGetAllCareerEntries_003Eb__21_0(KeyValuePair<string, CareerEntryList> i)
		{
			throw null;
		}

		internal IEnumerable<SeasonHistory> _003CGetAllSeasonHistory_003Eb__22_0(KeyValuePair<string, CareerEntryList> i)
		{
			throw null;
		}

		internal IEnumerable<SeasonHistory> _003CGetAllSeasonHistory_003Eb__22_1(CareerEntry s)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_0(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_1(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_2(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_3(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_4(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_5(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_6(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_7(SeasonHistory i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_8(TrophyList i)
		{
			throw null;
		}

		internal int _003CGetAllSeasonsStats_003Eb__23_9(Trophy t)
		{
			throw null;
		}

		internal UsersManagerTraits _003CAddBaseManagerTraits_003Eb__27_1(ManagerTrait x)
		{
			throw null;
		}

		internal ManagerType _003CSetBaseManager_003Eb__28_0(UsersManagerTraits x)
		{
			throw null;
		}

		internal ManagerType _003CSetBaseManager_003Eb__28_1(IGrouping<ManagerType, UsersManagerTraits> i)
		{
			throw null;
		}

		internal List<UsersManagerTraits> _003CSetBaseManager_003Eb__28_2(IGrouping<ManagerType, UsersManagerTraits> i)
		{
			throw null;
		}

		internal int _003CSetBaseManager_003Eb__28_3(KeyValuePair<ManagerType, List<UsersManagerTraits>> i)
		{
			throw null;
		}

		internal int _003CSetBaseManager_003Eb__28_6(UsersManagerTraits x)
		{
			throw null;
		}

		internal ManagerType _003CSetBaseManager_003Eb__28_4(KeyValuePair<ManagerType, List<UsersManagerTraits>> y)
		{
			throw null;
		}

		internal List<UsersManagerTraits> _003CSetBaseManager_003Eb__28_5(KeyValuePair<ManagerType, List<UsersManagerTraits>> z)
		{
			throw null;
		}

		internal void _003CResetSaveCallback_003Eb__54_0()
		{
			throw null;
		}

		internal void _003CSpecialOfferSetNewCallback_003Eb__58_1()
		{
			throw null;
		}

		internal void _003CSpecialOfferSetNewCallback_003Eb__58_0()
		{
			throw null;
		}

		internal void _003CSetNewFreePackRewardVideoDateCallback_003Eb__62_1()
		{
			throw null;
		}

		internal void _003CSetNewFreePackRewardVideoDateCallback_003Eb__62_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public Trophy trophyCopy;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal bool _003CAddOrUpdateTrophy_003Eb__0(Trophy i)
		{
			throw null;
		}

		internal bool _003CAddOrUpdateTrophy_003Eb__2(Trophy i)
		{
			throw null;
		}

		internal bool _003CAddOrUpdateTrophy_003Eb__1(Trophy i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public string seasonID;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal bool _003CGetClubSeasonTrophyCount_003Eb__0(Trophy i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}

		internal bool _003CUserHasClubCareerEntry_003Eb__0(CareerEntry i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public CareerEntry careerEntry;

		public _003C_003Ec__DisplayClass19_0()
		{
			throw null;
		}

		internal bool _003CUpdateCareerEntry_003Eb__0(CareerEntry i)
		{
			throw null;
		}

		internal bool _003CUpdateCareerEntry_003Eb__1(CareerEntry i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass26_0()
		{
			throw null;
		}

		internal bool _003CIncreaseTraitLevel_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public UserManagerProfileContainer curData;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal bool _003CAddBaseManagerTraits_003Eb__0(ManagerTrait i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass30_0()
		{
			throw null;
		}

		internal bool _003CUserHasTrait_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass31_0()
		{
			throw null;
		}

		internal bool _003CApplyTrait_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal bool _003CGetUserTrait_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal bool _003CTraitMaxed_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal bool _003CGetCurrentTraitLevel_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass36_0()
		{
			throw null;
		}

		internal bool _003CGetMaxTraitLevel_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass37_0()
		{
			throw null;
		}

		internal bool _003CGetCurrentTraitCost_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public ManagerTraitArea area;

		public _003C_003Ec__DisplayClass38_0()
		{
			throw null;
		}

		internal bool _003CGetNextTraitCost_003Eb__0(UsersManagerTraits i)
		{
			throw null;
		}
	}

	public const int MaxManagerLevels = 50;

	public const int PointsAwardWinMatch = 25;

	public const int PointsAwardWinComp = 100;

	public static List<ManagerTrait> StaticTraits;

	public static Dictionary<int, UserManagerLevel> StaticManagerLevels;

	public const int GamesNeedForCareerEntry = 10;

	public const int MaxCareerEntries = 15;

	public static bool ModalDisplayed;

	private static RewardVideoType localSaveRVT;

	private static GameObject localSaveModal;

	public static bool IsAdult
	{
		get
		{
			throw null;
		}
	}

	public static UserManagerProfileContainer GetUserManagerProfileCurrent()
	{
		throw null;
	}

	public static void PopulateStaticManagerTraits()
	{
		throw null;
	}

	public static void PopulateUserManagerLevels()
	{
		throw null;
	}

	public static void SetNewUserProfile(string username, ManagerType baseType, bool isOver18)
	{
		throw null;
	}

	public static void AddOrUpdateTrophy(short clubID, Trophy trophy)
	{
		throw null;
	}

	public static int GetClubSeasonTrophyCount(short clubID, string seasonID)
	{
		throw null;
	}

	public static bool UserHasCareerEntry(string UID)
	{
		throw null;
	}

	public static bool UserHasClubCareerEntry(string UID, short clubID)
	{
		throw null;
	}

	public static void AddNewCareerEntry(string UID, CareerEntry careerEntry, bool canLevelUp = false)
	{
		throw null;
	}

	public static void UpdateCareerEntry(string UID, CareerEntry careerEntry, bool canLevelUp = false)
	{
		throw null;
	}

	public static bool ManagedInMultipleCountries()
	{
		throw null;
	}

	public static List<CareerEntry> GetAllCareerEntries()
	{
		throw null;
	}

	public static List<SeasonHistory> GetAllSeasonHistory()
	{
		throw null;
	}

	public static Dictionary<string, float> GetAllSeasonsStats()
	{
		throw null;
	}

	public static int GetTotalClubsManaged()
	{
		throw null;
	}

	public static void AddManagerTraitToUser(ManagerTrait trait)
	{
		throw null;
	}

	public static void IncreaseTraitLevel(ManagerTraitArea area)
	{
		throw null;
	}

	public static void AddBaseManagerTraits()
	{
		throw null;
	}

	public static bool SetBaseManager()
	{
		throw null;
	}

	public static string GetManagerTypeName()
	{
		throw null;
	}

	public static bool UserHasTrait(ManagerTraitArea area)
	{
		throw null;
	}

	public static double ApplyTrait(ManagerTraitArea area, double orginalValue)
	{
		throw null;
	}

	public static UsersManagerTraits GetUserTrait(ManagerTraitArea area)
	{
		throw null;
	}

	public static bool TraitMaxed(ManagerTraitArea area)
	{
		throw null;
	}

	public static int GetCurrentTraitLevel(ManagerTraitArea area)
	{
		throw null;
	}

	public static int GetNextTraitLevel(ManagerTraitArea area)
	{
		throw null;
	}

	public static int GetMaxTraitLevel(ManagerTraitArea area)
	{
		throw null;
	}

	public static int GetCurrentTraitCost(ManagerTraitArea area)
	{
		throw null;
	}

	public static int GetNextTraitCost(ManagerTraitArea area)
	{
		throw null;
	}

	public static void SetDataPack(int packId, string packName, string packURL)
	{
		throw null;
	}

	public static string GetDataPackName()
	{
		throw null;
	}

	public static long GetDataPackID()
	{
		throw null;
	}

	public static string GetDataPackUrl()
	{
		throw null;
	}

	public static ForceDataPackSelectionStatus GetDataPackStatus()
	{
		throw null;
	}

	public static void AddManagerPonts(int pointsAmount)
	{
		throw null;
	}

	public static void AddManagerXPAfterMatch(ManagerPointAwardType pointType)
	{
		throw null;
	}

	public static int GetNextLevelXP()
	{
		throw null;
	}

	public static bool CanLevelUp()
	{
		throw null;
	}

	public static void ManagerLevelUp()
	{
		throw null;
	}

	public static void GiveManagerLevelUpReward(int updatedXP, int orignalXpamount)
	{
		throw null;
	}

	private static void GiveManagerLevelUpRewardCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public static void RemoveManagerPoints(int pointAmount, bool modal = false)
	{
		throw null;
	}

	public static void ResetManagerPoints(bool modal = false)
	{
		throw null;
	}

	private static void ResetManagerPointsCallback(UnityWebRequest response)
	{
		throw null;
	}

	private static void ResetSaveCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static bool HasSpecialOfferExpired()
	{
		throw null;
	}

	public static void SpecialofferSetLogic(bool CanSave = false)
	{
		throw null;
	}

	public static void SpecialOfferSetNew(string nextBundleID, bool canSave = false)
	{
		throw null;
	}

	private static void SpecialOfferSetNewCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void SetNewFreePackRewardVideoDate(GameObject modalLocalSave, RewardVideoType toLocalSave)
	{
		throw null;
	}

	private static void SetNewFreePackRewardVideoDateCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static bool CanClaimRewardVideoPack()
	{
		throw null;
	}

	public static void AddChallengeCompleted(int trophyAward)
	{
		throw null;
	}

	static UserManagerProfileController()
	{
		throw null;
	}
}
