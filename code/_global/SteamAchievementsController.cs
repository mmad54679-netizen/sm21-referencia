// namespace: (global)
// kind: class
// source: dump.cs lines 538645-538712

public class SteamAchievementsController : MonoBehaviour // TypeDefIndex: 10606
{
	// Fields
	public AchievementsTracker currentAchievementsTracker; // 0x18
	private static List<int[]> homeAwayStats; // 0x0
	private static SteamAchievementsController instance; // 0x8

	// Methods

	// RVA: 0x125A4DC Offset: 0x125A4DC VA: 0x125A4DC
	private void Awake() { }

	// RVA: 0x125A5F0 Offset: 0x125A5F0 VA: 0x125A5F0
	private void Start() { }

	// RVA: 0x125A768 Offset: 0x125A768 VA: 0x125A768
	public static SteamAchievementsController GetInstance() { }

	// RVA: 0x125A880 Offset: 0x125A880 VA: 0x125A880
	public void UnlockAchievement(string achievementID) { }

	// RVA: 0x125A884 Offset: 0x125A884 VA: 0x125A884
	public bool CheckSteamAchievementUnlocked(string achievementID) { }

	// RVA: 0x125A88C Offset: 0x125A88C VA: 0x125A88C
	private bool CheckAchievementAlreadyCompletedLocally(SteamAchievementsController.AchievementEnum achievementEnum) { }

	// RVA: 0x125A948 Offset: 0x125A948 VA: 0x125A948
	private void SetAchievementCompletedLocally(SteamAchievementsController.AchievementEnum achievementEnum) { }

	// RVA: 0x125A9E0 Offset: 0x125A9E0 VA: 0x125A9E0
	public void CheckFacililtiesAchievement(int facilityID) { }

	// RVA: 0x125AA78 Offset: 0x125AA78 VA: 0x125AA78
	public void AchievementTrackerUpdateCheckMatch(Fixture fixture) { }

	// RVA: 0x125AD48 Offset: 0x125AD48 VA: 0x125AD48
	public void CheckEndOfSeasonAchievements(int leagueId) { }

	// RVA: 0x125B5B4 Offset: 0x125B5B4 VA: 0x125B5B4
	public void CheckTopDivisionAchievement(short topClub, short managedClub, int leagueID) { }

	// RVA: 0x125B7EC Offset: 0x125B7EC VA: 0x125B7EC
	public void CheckAwardAchievement(int winnerID, SteamAchievementsController.AchievementEnum achievementEnum) { }

	// RVA: 0x125B828 Offset: 0x125B828 VA: 0x125B828
	public bool CheckIsDesktopSteam() { }

	// RVA: 0x125B830 Offset: 0x125B830 VA: 0x125B830
	public void ResetAchievevments() { }

	// RVA: 0x125AA3C Offset: 0x125AA3C VA: 0x125AA3C
	public void CheckAchievement(SteamAchievementsController.AchievementEnum achievementEnum, bool isRequirementsMet) { }

	// RVA: 0x125B94C Offset: 0x125B94C VA: 0x125B94C
	public void CheckSetIfBottomDivision(short clubID, int leagueID) { }

	// RVA: 0x125A688 Offset: 0x125A688 VA: 0x125A688
	public void GetCurrentAchievementTracker() { }

	// RVA: 0x125A878 Offset: 0x125A878 VA: 0x125A878
	public void .ctor() { }

	// RVA: 0x125B968 Offset: 0x125B968 VA: 0x125B968
	private static void .cctor() { }
}

// Namespace: 
