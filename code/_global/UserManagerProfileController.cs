// namespace: (global)
// kind: class
// source: dump.cs lines 544392-544579

public static class UserManagerProfileController // TypeDefIndex: 10754
{
	// Fields
	public const int MaxManagerLevels = 50;
	public const int PointsAwardWinMatch = 25;
	public const int PointsAwardWinComp = 100;
	public static List<ManagerTrait> StaticTraits; // 0x0
	public static Dictionary<int, UserManagerLevel> StaticManagerLevels; // 0x8
	public const int GamesNeedForCareerEntry = 10;
	public const int MaxCareerEntries = 15;
	public static bool ModalDisplayed; // 0x10
	private static RewardVideoType localSaveRVT; // 0x14
	private static GameObject localSaveModal; // 0x18

	// Properties
	public static bool IsAdult { get; }

	// Methods

	// RVA: 0x1623CC8 Offset: 0x1623CC8 VA: 0x1623CC8
	public static UserManagerProfileContainer GetUserManagerProfileCurrent() { }

	// RVA: 0x1623D34 Offset: 0x1623D34 VA: 0x1623D34
	public static void PopulateStaticManagerTraits() { }

	// RVA: 0x1623F7C Offset: 0x1623F7C VA: 0x1623F7C
	public static void PopulateUserManagerLevels() { }

	// RVA: 0x16240FC Offset: 0x16240FC VA: 0x16240FC
	public static void SetNewUserProfile(string username, ManagerType baseType, bool isOver18) { }

	// RVA: 0x1624394 Offset: 0x1624394 VA: 0x1624394
	public static void AddOrUpdateTrophy(short clubID, Trophy trophy) { }

	// RVA: 0x1624F64 Offset: 0x1624F64 VA: 0x1624F64
	public static bool get_IsAdult() { }

	// RVA: 0x1624FD0 Offset: 0x1624FD0 VA: 0x1624FD0
	public static int GetClubSeasonTrophyCount(short clubID, string seasonID) { }

	// RVA: 0x16247FC Offset: 0x16247FC VA: 0x16247FC
	public static bool UserHasCareerEntry(string UID) { }

	// RVA: 0x1625128 Offset: 0x1625128 VA: 0x1625128
	public static bool UserHasClubCareerEntry(string UID, short clubID) { }

	// RVA: 0x1624C48 Offset: 0x1624C48 VA: 0x1624C48
	public static void AddNewCareerEntry(string UID, CareerEntry careerEntry, bool canLevelUp = False) { }

	// RVA: 0x1624880 Offset: 0x1624880 VA: 0x1624880
	public static void UpdateCareerEntry(string UID, CareerEntry careerEntry, bool canLevelUp = False) { }

	// RVA: 0x1625240 Offset: 0x1625240 VA: 0x1625240
	public static bool ManagedInMultipleCountries() { }

	// RVA: 0x162539C Offset: 0x162539C VA: 0x162539C
	public static List<CareerEntry> GetAllCareerEntries() { }

	// RVA: 0x162551C Offset: 0x162551C VA: 0x162551C
	public static List<SeasonHistory> GetAllSeasonHistory() { }

	// RVA: 0x162569C Offset: 0x162569C VA: 0x162569C
	public static Dictionary<string, float> GetAllSeasonsStats() { }

	// RVA: 0x1625F10 Offset: 0x1625F10 VA: 0x1625F10
	public static int GetTotalClubsManaged() { }

	// RVA: 0x1625FA0 Offset: 0x1625FA0 VA: 0x1625FA0
	public static void AddManagerTraitToUser(ManagerTrait trait) { }

	// RVA: 0x16260AC Offset: 0x16260AC VA: 0x16260AC
	public static void IncreaseTraitLevel(ManagerTraitArea area) { }

	// RVA: 0x16241DC Offset: 0x16241DC VA: 0x16241DC
	public static void AddBaseManagerTraits() { }

	// RVA: 0x1626214 Offset: 0x1626214 VA: 0x1626214
	public static bool SetBaseManager() { }

	// RVA: 0x162676C Offset: 0x162676C VA: 0x162676C
	public static string GetManagerTypeName() { }

	// RVA: 0x162688C Offset: 0x162688C VA: 0x162688C
	public static bool UserHasTrait(ManagerTraitArea area) { }

	// RVA: 0x16269B8 Offset: 0x16269B8 VA: 0x16269B8
	public static double ApplyTrait(ManagerTraitArea area, double orginalValue) { }

	// RVA: 0x1626AC0 Offset: 0x1626AC0 VA: 0x1626AC0
	public static UsersManagerTraits GetUserTrait(ManagerTraitArea area) { }

	// RVA: 0x1626BAC Offset: 0x1626BAC VA: 0x1626BAC
	public static bool TraitMaxed(ManagerTraitArea area) { }

	// RVA: 0x1626DA8 Offset: 0x1626DA8 VA: 0x1626DA8
	public static int GetCurrentTraitLevel(ManagerTraitArea area) { }

	// RVA: 0x1626EA0 Offset: 0x1626EA0 VA: 0x1626EA0
	public static int GetNextTraitLevel(ManagerTraitArea area) { }

	// RVA: 0x1626CB8 Offset: 0x1626CB8 VA: 0x1626CB8
	public static int GetMaxTraitLevel(ManagerTraitArea area) { }

	// RVA: 0x1626F34 Offset: 0x1626F34 VA: 0x1626F34
	public static int GetCurrentTraitCost(ManagerTraitArea area) { }

	// RVA: 0x1627064 Offset: 0x1627064 VA: 0x1627064
	public static int GetNextTraitCost(ManagerTraitArea area) { }

	// RVA: 0x1627194 Offset: 0x1627194 VA: 0x1627194
	public static void SetDataPack(int packId, string packName, string packURL) { }

	// RVA: 0x1627248 Offset: 0x1627248 VA: 0x1627248
	public static string GetDataPackName() { }

	// RVA: 0x16272BC Offset: 0x16272BC VA: 0x16272BC
	public static long GetDataPackID() { }

	// RVA: 0x1627330 Offset: 0x1627330 VA: 0x1627330
	public static string GetDataPackUrl() { }

	// RVA: 0x16273A4 Offset: 0x16273A4 VA: 0x16273A4
	public static ForceDataPackSelectionStatus GetDataPackStatus() { }

	// RVA: 0x1627418 Offset: 0x1627418 VA: 0x1627418
	public static void AddManagerPonts(int pointsAmount) { }

	// RVA: 0x16274E4 Offset: 0x16274E4 VA: 0x16274E4
	public static void AddManagerXPAfterMatch(ManagerPointAwardType pointType) { }

	// RVA: 0x162764C Offset: 0x162764C VA: 0x162764C
	public static int GetNextLevelXP() { }

	// RVA: 0x16277EC Offset: 0x16277EC VA: 0x16277EC
	public static bool CanLevelUp() { }

	// RVA: 0x1627E10 Offset: 0x1627E10 VA: 0x1627E10
	public static void ManagerLevelUp() { }

	// RVA: 0x1628418 Offset: 0x1628418 VA: 0x1628418
	public static void GiveManagerLevelUpReward(int updatedXP, int orignalXpamount) { }

	// RVA: 0x16285BC Offset: 0x16285BC VA: 0x16285BC
	private static void GiveManagerLevelUpRewardCallBack(UnityWebRequest response) { }

	// RVA: 0x162899C Offset: 0x162899C VA: 0x162899C
	public static void RemoveManagerPoints(int pointAmount, bool modal = False) { }

	// RVA: 0x1628AAC Offset: 0x1628AAC VA: 0x1628AAC
	public static void ResetManagerPoints(bool modal = False) { }

	// RVA: 0x1628BD4 Offset: 0x1628BD4 VA: 0x1628BD4
	private static void ResetManagerPointsCallback(UnityWebRequest response) { }

	// RVA: 0x1628F48 Offset: 0x1628F48 VA: 0x1628F48
	private static void ResetSaveCallback(UnityWebRequest response) { }

	// RVA: 0x1629114 Offset: 0x1629114 VA: 0x1629114
	public static bool HasSpecialOfferExpired() { }

	// RVA: 0x162920C Offset: 0x162920C VA: 0x162920C
	public static void SpecialofferSetLogic(bool CanSave = False) { }

	// RVA: 0x1629424 Offset: 0x1629424 VA: 0x1629424
	public static void SpecialOfferSetNew(string nextBundleID, bool canSave = False) { }

	// RVA: 0x16295A8 Offset: 0x16295A8 VA: 0x16295A8
	private static void SpecialOfferSetNewCallback(UnityWebRequest response) { }

	// RVA: 0x1629B4C Offset: 0x1629B4C VA: 0x1629B4C
	public static void SetNewFreePackRewardVideoDate(GameObject modalLocalSave, RewardVideoType toLocalSave) { }

	// RVA: 0x1629D18 Offset: 0x1629D18 VA: 0x1629D18
	private static void SetNewFreePackRewardVideoDateCallback(UnityWebRequest response) { }

	// RVA: 0x162A428 Offset: 0x162A428 VA: 0x162A428
	public static bool CanClaimRewardVideoPack() { }

	// RVA: 0x162A5C8 Offset: 0x162A5C8 VA: 0x162A5C8
	public static void AddChallengeCompleted(int trophyAward) { }

	// RVA: 0x162A6D0 Offset: 0x162A6D0 VA: 0x162A6D0
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C678 Offset: 0xE3C678 VA: 0xE3C678
[Serializable]
