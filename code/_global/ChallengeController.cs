// namespace: (global)
// kind: class
// source: dump.cs lines 472266-472357

public class ChallengeController // TypeDefIndex: 9195
{
	// Fields
	public static List<ChallengeData> StaticChallengeData; // 0x0
	public static List<ChallengeCompleted> ChallengesCompleted; // 0x8
	public static List<ChallengeRewards> ChallengeRewards; // 0x10
	public static List<ChallengeOptional> FacilityOpChallenges; // 0x18
	public const string SaveFileChallenges = "sm21_Challenges";

	// Methods

	// RVA: 0x1358148 Offset: 0x1358148 VA: 0x1358148
	public static void LoadChallengesCompleted() { }

	// RVA: 0x13582C4 Offset: 0x13582C4 VA: 0x13582C4
	public static void SaveChallengesCompleted() { }

	// RVA: 0x1358370 Offset: 0x1358370 VA: 0x1358370
	public static void AddCompletedChallenges(int ID, bool optionalCompleted, int seasonLength) { }

	// RVA: 0x13586A8 Offset: 0x13586A8 VA: 0x13586A8
	private static void AddCompletedChallengeToList(int ID, bool optionalCompleted, int seasonLength) { }

	// RVA: 0x1358780 Offset: 0x1358780 VA: 0x1358780
	private static void AddTrophyAwarded(int ID) { }

	// RVA: 0x135857C Offset: 0x135857C VA: 0x135857C
	public static ChallengeTrophy GetTrophyAwarded(bool optionalCompleted, int seasonLength) { }

	// RVA: 0x13588CC Offset: 0x13588CC VA: 0x13588CC
	public static void GetChallengeList() { }

	// RVA: 0x1358B28 Offset: 0x1358B28 VA: 0x1358B28
	private static void PopulateFacilityOpChallengeList() { }

	// RVA: 0x1358C18 Offset: 0x1358C18 VA: 0x1358C18
	public static bool HasCompletedChallenge(int challengeID, ChallengeTrophy trophyType) { }

	// RVA: 0x1358D68 Offset: 0x1358D68 VA: 0x1358D68
	public static int GetBestCompletedTrophyForChallenge(int challengeID) { }

	// RVA: 0x1358EE4 Offset: 0x1358EE4 VA: 0x1358EE4
	public static void SetRewardsFromMetaData(JToken rewardData) { }

	// RVA: 0x1359154 Offset: 0x1359154 VA: 0x1359154
	public static void SendChallengeEndEvent(bool complete, int trophyType = 0) { }

	// RVA: 0x1359460 Offset: 0x1359460 VA: 0x1359460
	public static bool HasChallengeLimitation(ChallengeLimitations limitation) { }

	// RVA: 0x1359524 Offset: 0x1359524 VA: 0x1359524
	public static bool TransferLimitationApplies(int playerID) { }

	// RVA: 0x13598F0 Offset: 0x13598F0 VA: 0x13598F0
	public static bool HasHistoryForSeason() { }

	// RVA: 0x1359838 Offset: 0x1359838 VA: 0x1359838
	public static float GetLimitationValue() { }

	// RVA: 0x13599D0 Offset: 0x13599D0 VA: 0x13599D0
	public static int ApplyMoraleLimitation(int morale) { }

	// RVA: 0x1359A60 Offset: 0x1359A60 VA: 0x1359A60
	public static bool ManagerTraitLimitationApplicable() { }

	// RVA: 0x1359B68 Offset: 0x1359B68 VA: 0x1359B68
	public static void CheckDomesticCupChallenge(int ID) { }

	// RVA: 0x1359C2C Offset: 0x1359C2C VA: 0x1359C2C
	public static void CheckTrophyChallenge(int WinnerID) { }

	// RVA: 0x1359CE4 Offset: 0x1359CE4 VA: 0x1359CE4
	public static bool CheckTaskForChallengeMode(TaskType type) { }

	// RVA: 0x1359D8C Offset: 0x1359D8C VA: 0x1359D8C
	private static bool CanTaskBeCreated(TaskType type) { }

	// RVA: 0x1359D9C Offset: 0x1359D9C VA: 0x1359D9C
	public static void ShowSaveLoadChallengeModal(bool isLoadGame, bool isNewGame = False) { }

	// RVA: 0x1359F00 Offset: 0x1359F00 VA: 0x1359F00
	public static void CheckChallengeAfterMatch() { }

	// RVA: 0x1359FF4 Offset: 0x1359FF4 VA: 0x1359FF4
	public void .ctor() { }

	// RVA: 0x1359FFC Offset: 0x1359FFC VA: 0x1359FFC
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39B08 Offset: 0xE39B08 VA: 0xE39B08
