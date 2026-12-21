using System;
using System.Collections.Generic;

public class ClubObjectives
{
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public List<ClubObjectiveSubType> typesAvailable;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}

		internal bool _003CPopulateCompObjectives_003Eb__0(CompClubObjective i)
		{
			throw null;
		}

		internal bool _003CPopulateCompObjectives_003Eb__1(CompClubObjective i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public short associd;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal bool _003CIsTopInContinent_003Eb__0(KeyValuePair<int, CountryData> x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, CountryData>, int> _003C_003E9__12_1;

		public static Func<short, byte> _003C_003E9__12_2;

		public static Func<KeyValuePair<int, int>, bool> _003C_003E9__14_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__14_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CIsTopInContinent_003Eb__12_1(KeyValuePair<int, CountryData> x)
		{
			throw null;
		}

		internal byte _003CIsTopInContinent_003Eb__12_2(short i)
		{
			throw null;
		}

		internal bool _003CPopulateClubGrowthObjectives_003Eb__14_0(KeyValuePair<int, int> i)
		{
			throw null;
		}

		internal int _003CPopulateClubGrowthObjectives_003Eb__14_1(KeyValuePair<int, int> i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public List<ClubObjectiveSubType> typesAvailable;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal bool _003CPopulateFinancialObjectives_003Eb__0(FinancialObjective i)
		{
			throw null;
		}

		internal bool _003CPopulateFinancialObjectives_003Eb__1(FinancialObjective i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public List<ClubObjectiveSubType> typesAvailable;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal bool _003CPopulateClubGrowthObjectives_003Eb__2(GrowthObjective i)
		{
			throw null;
		}

		internal bool _003CPopulateClubGrowthObjectives_003Eb__3(GrowthObjective i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass15_0<T> where T : ClubObjectivesData
	{
		public T clubObjective;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal bool _003CGetNewObjective_003Eb__0(ClubObjectivesData i)
		{
			throw null;
		}
	}

	public const double LeaguePercentOfTopClubs = 0.4;

	public const double LeaguePercentOfMidToTopClubs = 0.6;

	public const double LeaguePercentOfLowToTopClubs = 0.8;

	public const int NumLeagueTitleChallengers = 3;

	public static List<ClubObjectivesData> StaticClubObjectives;

	public static List<CompClubObjective> StaticCompObjectives;

	public static List<FinancialObjective> StaticFinancialObjectives;

	public static List<GrowthObjective> StaticGrowthObjectives;

	public static void PopulateStaticClubObjectives()
	{
		throw null;
	}

	public static OverallObjective SetSeasonObjective()
	{
		throw null;
	}

	public static ClubObjectivesList PopulateClubObjectives(OverallObjective overallObjective)
	{
		throw null;
	}

	public static ClubObjectivesList PopulateCompObjectives(OverallObjective overallObjective, bool midSeason = false)
	{
		throw null;
	}

	private static bool IsTopInContinent(int percent)
	{
		throw null;
	}

	private static ClubObjectivesList PopulateFinancialObjectives()
	{
		throw null;
	}

	private static ClubObjectivesList PopulateClubGrowthObjectives()
	{
		throw null;
	}

	public static void GetNewObjective<T>(T clubObjective) where T : ClubObjectivesData
	{
		throw null;
	}

	public static string GetLongObjectiveSeasonID(string seasonid)
	{
		throw null;
	}

	public ClubObjectives()
	{
		throw null;
	}

	static ClubObjectives()
	{
		throw null;
	}
}
