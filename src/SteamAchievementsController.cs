using System.Collections.Generic;
using UnityEngine;

public class SteamAchievementsController : MonoBehaviour
{
	public enum AchievementEnum
	{
		ACHIEVEMENT_1_0,
		ACHIEVEMENT_1_1,
		ACHIEVEMENT_1_2,
		ACHIEVEMENT_1_3,
		ACHIEVEMENT_1_4,
		ACHIEVEMENT_1_5,
		ACHIEVEMENT_1_6,
		ACHIEVEMENT_1_7,
		ACHIEVEMENT_1_8,
		ACHIEVEMENT_1_9,
		ACHIEVEMENT_1_10,
		ACHIEVEMENT_1_11,
		ACHIEVEMENT_1_12,
		ACHIEVEMENT_1_13,
		ACHIEVEMENT_1_14,
		ACHIEVEMENT_1_15,
		ACHIEVEMENT_1_16,
		ACHIEVEMENT_1_17,
		ACHIEVEMENT_1_18,
		ACHIEVEMENT_1_19,
		ACHIEVEMENT_1_20,
		ACHIEVEMENT_1_21,
		ACHIEVEMENT_1_22,
		ACHIEVEMENT_1_24,
		ACHIEVEMENT_1_25,
		ACHIEVEMENT_1_26,
		ACHIEVEMENT_1_27,
		ACHIEVEMENT_1_28,
		ACHIEVEMENT_1_29,
		ACHIEVEMENT_1_30,
		ACHIEVEMENT_1_31,
		ACHIEVEMENT_1_32,
		ACHIEVEMENT_1_33,
		ACHIEVEMENT_1_34,
		ACHIEVEMENT_1_35,
		ACHIEVEMENT_1_36,
		ACHIEVEMENT_1_37,
		ACHIEVEMENT_1_38,
		ACHIEVEMENT_1_39,
		ACHIEVEMENT_1_40,
		ACHIEVEMENT_1_43,
		ACHIEVEMENT_1_44,
		ACHIEVEMENT_1_45,
		ACHIEVEMENT_1_46,
		ACHIEVEMENT_1_47,
		ACHIEVEMENT_1_48,
		ACHIEVEMENT_1_50,
		ACHIEVEMENT_1_51,
		ACHIEVEMENT_1_52,
		ACHIEVEMENT_1_53
	}

	public AchievementsTracker currentAchievementsTracker;

	private static List<int[]> homeAwayStats;

	private static SteamAchievementsController instance;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	public static SteamAchievementsController GetInstance()
	{
		throw null;
	}

	public void UnlockAchievement(string achievementID)
	{
		throw null;
	}

	public bool CheckSteamAchievementUnlocked(string achievementID)
	{
		throw null;
	}

	private bool CheckAchievementAlreadyCompletedLocally(AchievementEnum achievementEnum)
	{
		throw null;
	}

	private void SetAchievementCompletedLocally(AchievementEnum achievementEnum)
	{
		throw null;
	}

	public void CheckFacililtiesAchievement(int facilityID)
	{
		throw null;
	}

	public void AchievementTrackerUpdateCheckMatch(Fixture fixture)
	{
		throw null;
	}

	public void CheckEndOfSeasonAchievements(int leagueId)
	{
		throw null;
	}

	public void CheckTopDivisionAchievement(short topClub, short managedClub, int leagueID)
	{
		throw null;
	}

	public void CheckAwardAchievement(int winnerID, AchievementEnum achievementEnum)
	{
		throw null;
	}

	public bool CheckIsDesktopSteam()
	{
		throw null;
	}

	public void ResetAchievevments()
	{
		throw null;
	}

	public void CheckAchievement(AchievementEnum achievementEnum, bool isRequirementsMet)
	{
		throw null;
	}

	public void CheckSetIfBottomDivision(short clubID, int leagueID)
	{
		throw null;
	}

	public void GetCurrentAchievementTracker()
	{
		throw null;
	}

	public SteamAchievementsController()
	{
		throw null;
	}

	static SteamAchievementsController()
	{
		throw null;
	}
}
