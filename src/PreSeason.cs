using System;
using System.Collections.Generic;

public class PreSeason
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<short, short> _003C_003E9__7_0;

		public static Func<short, byte> _003C_003E9__7_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CGetManagedClubDomesticFriendliesList_003Eb__7_0(short x)
		{
			throw null;
		}

		internal byte _003CGetManagedClubDomesticFriendliesList_003Eb__7_1(short x)
		{
			throw null;
		}
	}

	private const int NumDomesticFixturesForTopClubs = 1;

	private const int NumNonDomesticFixturesForTopClubs = 2;

	private const int MaxAverageRatingDifference = 10;

	private static List<string> topClubsUsedForFriendlyWeek;

	public static void GenerateFriendlies()
	{
		throw null;
	}

	private static List<short> GetTopClubsForContinent(int managedAssociationId)
	{
		throw null;
	}

	private static List<short> GetAssociationClubList(int associationId, short managedClubId, bool isManagedAssociation)
	{
		throw null;
	}

	private static List<short> GetManagedClubDomesticFriendliesList(bool isManagedAssociation, short managedClubId, List<short> clubs, Dictionary<short, List<short>> nonDomesticOpponentDictionary)
	{
		throw null;
	}

	private static Dictionary<short, List<short>> CreateClubFriendliesMap(List<short> associationClubIDs, short managedClubId, Dictionary<short, List<short>> nonDomesticOpponents)
	{
		throw null;
	}

	private static Dictionary<short, List<short>> GetNonDomesticOpponentsForTopClubs(List<short> associationClubIDs, List<short> topClubs)
	{
		throw null;
	}

	private static void GenerateFixtures(Dictionary<short, List<short>> friendlyMap, DateTime seasonStartDate, short managedClubId, int associationId, Dictionary<short, List<short>> nonDomesticOpponents, List<short> managedClubDomesticsList, List<short> associationClubIDs)
	{
		throw null;
	}

	public static void CreateFixture(int associationId, short clubOneId, short clubTwoId, DateTime friendlyDate)
	{
		throw null;
	}

	private static void CreateFriendlyFixtureForClubsWithNone(Dictionary<short, List<short>> clubFriendlyMap, int assocID, DateTime seasonStartDate)
	{
		throw null;
	}

	private static List<short> GetRandomTopOpponentsFromDifferentAssociation(short clubId, int countRequired, List<short> topClubs)
	{
		throw null;
	}

	public static void CancelFriendliesNearCupShield(List<short> clubList, DateTime shieldDate)
	{
		throw null;
	}

	private static void CancelFriendlyNearCupShieldForClub(short clubId, DateTime cancelAfterDate)
	{
		throw null;
	}

	public PreSeason()
	{
		throw null;
	}
}
