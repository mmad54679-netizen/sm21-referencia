// namespace: (global)
// kind: class
// source: dump.cs lines 474849-474903

public class Association // TypeDefIndex: 9246
{
	// Fields
	public Dictionary<int, int> MatchBan; // 0x10
	public Dictionary<int, MatchBanHistoryArray> MatchBanHistory; // 0x18

	// Methods

	// RVA: 0x1317A70 Offset: 0x1317A70 VA: 0x1317A70
	public static DateTime GetSeasonStartDate(int associd, string seasonid) { }

	// RVA: 0x1317CA8 Offset: 0x1317CA8 VA: 0x1317CA8
	public static string GetCurrentSeasonID(int associd) { }

	// RVA: 0x1317D50 Offset: 0x1317D50 VA: 0x1317D50
	public static List<string> GetAllSeasonIDsForDate(int associd, DateTime thedate) { }

	// RVA: 0x1318284 Offset: 0x1318284 VA: 0x1318284
	public static void NewSeason(Association assoc, int assocID) { }

	// RVA: 0x131840C Offset: 0x131840C VA: 0x131840C
	public static bool IsSingleYearSeason(int assocID) { }

	// RVA: 0x1317F78 Offset: 0x1317F78 VA: 0x1317F78
	public static Association.FirstSeasonDetails GetFirstSeasonDetails(int assocID) { }

	// RVA: 0x1317AD0 Offset: 0x1317AD0 VA: 0x1317AD0
	public static LeagueData GetTopDivision(int assocID) { }

	// RVA: 0x1318444 Offset: 0x1318444 VA: 0x1318444
	public static List<short> GetClubList(int assocID) { }

	// RVA: 0x1318640 Offset: 0x1318640 VA: 0x1318640
	public static List<int> GetAllPlayerList(int assocID) { }

	// RVA: 0x13189C8 Offset: 0x13189C8 VA: 0x13189C8
	public static List<int> GetPlayerList(int assocID) { }

	// RVA: 0x1318C8C Offset: 0x1318C8C VA: 0x1318C8C
	public static List<ChosenLeague> GetAllLeagues(int assocID) { }

	// RVA: 0x1318E2C Offset: 0x1318E2C VA: 0x1318E2C
	public static int GetNumberOfDivisions(int associd) { }

	// RVA: 0x1318F28 Offset: 0x1318F28 VA: 0x1318F28
	public static List<Cup> GetAllCups(int assocID) { }

	// RVA: 0x13190B0 Offset: 0x13190B0 VA: 0x13190B0
	public static List<short> GetTopDivisionClubs(int associd) { }

	// RVA: 0x1319290 Offset: 0x1319290 VA: 0x1319290
	public void .ctor() { }
}

// Namespace: 
