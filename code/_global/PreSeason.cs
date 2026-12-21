// namespace: (global)
// kind: class
// source: dump.cs lines 476757-476809

public class PreSeason // TypeDefIndex: 9284
{
	// Fields
	private const int NumDomesticFixturesForTopClubs = 1;
	private const int NumNonDomesticFixturesForTopClubs = 2;
	private const int MaxAverageRatingDifference = 10;
	private static List<string> topClubsUsedForFriendlyWeek; // 0x0

	// Methods

	// RVA: 0x1427794 Offset: 0x1427794 VA: 0x1427794
	public static void GenerateFriendlies() { }

	// RVA: 0x1427A9C Offset: 0x1427A9C VA: 0x1427A9C
	private static List<short> GetTopClubsForContinent(int managedAssociationId) { }

	// RVA: 0x1427E14 Offset: 0x1427E14 VA: 0x1427E14
	private static List<short> GetAssociationClubList(int associationId, short managedClubId, bool isManagedAssociation) { }

	// RVA: 0x1427FF0 Offset: 0x1427FF0 VA: 0x1427FF0
	private static List<short> GetManagedClubDomesticFriendliesList(bool isManagedAssociation, short managedClubId, List<short> clubs, Dictionary<short, List<short>> nonDomesticOpponentDictionary) { }

	// RVA: 0x14286C8 Offset: 0x14286C8 VA: 0x14286C8
	private static Dictionary<short, List<short>> CreateClubFriendliesMap(List<short> associationClubIDs, short managedClubId, Dictionary<short, List<short>> nonDomesticOpponents) { }

	// RVA: 0x1427EF0 Offset: 0x1427EF0 VA: 0x1427EF0
	private static Dictionary<short, List<short>> GetNonDomesticOpponentsForTopClubs(List<short> associationClubIDs, List<short> topClubs) { }

	// RVA: 0x14288D0 Offset: 0x14288D0 VA: 0x14288D0
	private static void GenerateFixtures(Dictionary<short, List<short>> friendlyMap, DateTime seasonStartDate, short managedClubId, int associationId, Dictionary<short, List<short>> nonDomesticOpponents, List<short> managedClubDomesticsList, List<short> associationClubIDs) { }

	// RVA: 0x142941C Offset: 0x142941C VA: 0x142941C
	public static void CreateFixture(int associationId, short clubOneId, short clubTwoId, DateTime friendlyDate) { }

	// RVA: 0x1428DE0 Offset: 0x1428DE0 VA: 0x1428DE0
	private static void CreateFriendlyFixtureForClubsWithNone(Dictionary<short, List<short>> clubFriendlyMap, int assocID, DateTime seasonStartDate) { }

	// RVA: 0x1429110 Offset: 0x1429110 VA: 0x1429110
	private static List<short> GetRandomTopOpponentsFromDifferentAssociation(short clubId, int countRequired, List<short> topClubs) { }

	// RVA: 0x1429524 Offset: 0x1429524 VA: 0x1429524
	public static void CancelFriendliesNearCupShield(List<short> clubList, DateTime shieldDate) { }

	// RVA: 0x14295CC Offset: 0x14295CC VA: 0x14295CC
	private static void CancelFriendlyNearCupShieldForClub(short clubId, DateTime cancelAfterDate) { }

	// RVA: 0x1429724 Offset: 0x1429724 VA: 0x1429724
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39CF8 Offset: 0xE39CF8 VA: 0xE39CF8
[Serializable]
