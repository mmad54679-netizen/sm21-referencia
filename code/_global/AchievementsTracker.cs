// namespace: (global)
// kind: class
// source: dump.cs lines 538771-538817

public class AchievementsTracker // TypeDefIndex: 10608
{
	// Fields
	public int consecutiveGamesWithoutGoalsConceded; // 0x10
	public int consecutiveWins; // 0x14
	public int seasonWonInRow; // 0x18
	public int leagueID; // 0x1C
	public short clubID; // 0x20
	public bool isBottomDivision; // 0x22

	// Methods

	// RVA: 0x130A874 Offset: 0x130A874 VA: 0x130A874
	public void ResetAllStats() { }

	// RVA: 0x130A884 Offset: 0x130A884 VA: 0x130A884
	public void IncrementConsecutiveGamesWithoutGoalsConceded(int amount = 1) { }

	// RVA: 0x130A894 Offset: 0x130A894 VA: 0x130A894
	public void ResetConsecutiveGamesWithoutGoalsConceded() { }

	// RVA: 0x130A89C Offset: 0x130A89C VA: 0x130A89C
	public void IncrementConsecutiveWins(int amount = 1) { }

	// RVA: 0x130A8AC Offset: 0x130A8AC VA: 0x130A8AC
	public void ResetConsecutiveWins() { }

	// RVA: 0x130A8B4 Offset: 0x130A8B4 VA: 0x130A8B4
	public void IncrementSeasonWonInRow(int amount = 1) { }

	// RVA: 0x130A8C4 Offset: 0x130A8C4 VA: 0x130A8C4
	public void ResetSeasonWonInRow() { }

	// RVA: 0x130A8CC Offset: 0x130A8CC VA: 0x130A8CC
	public void UpdateLeagueID(int passedInleagueID) { }

	// RVA: 0x130A8E4 Offset: 0x130A8E4 VA: 0x130A8E4
	public void UpdateClubID(short passedInClubID) { }

	// RVA: 0x130A8EC Offset: 0x130A8EC VA: 0x130A8EC
	public void UpdateIsBottomDivision(bool isBottomDivision) { }

	// RVA: 0x130A8F8 Offset: 0x130A8F8 VA: 0x130A8F8
	public void .ctor() { }
}

// Namespace: 
