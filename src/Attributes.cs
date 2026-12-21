using System;
using System.Collections.Generic;
using UnityEngine;

public class Attributes
{
	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public TrainingPlayer trainingPlayer;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal float _003CSetAttributesForPlayer_003Eb__0(float a, int i)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<float, double> _003C_003E9__29_1;

		public static Func<float, double> _003C_003E9__29_2;

		public static Func<float, int> _003C_003E9__29_3;

		public static Func<double, float> _003C_003E9__30_0;

		public static Func<double, double> _003C_003E9__30_1;

		public static Func<float, int, int> _003C_003E9__30_2;

		public static Comparison<KeyValuePair<int, float>> _003C_003E9__32_0;

		public static Comparison<int[]> _003C_003E9__41_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal double _003CSetAttributesForPlayer_003Eb__29_1(float attribute)
		{
			throw null;
		}

		internal double _003CSetAttributesForPlayer_003Eb__29_2(float i)
		{
			throw null;
		}

		internal int _003CSetAttributesForPlayer_003Eb__29_3(float i)
		{
			throw null;
		}

		internal float _003CSetAttributesForPlayer_003Eb__30_0(double attribute)
		{
			throw null;
		}

		internal double _003CSetAttributesForPlayer_003Eb__30_1(double attribute)
		{
			throw null;
		}

		internal int _003CSetAttributesForPlayer_003Eb__30_2(float a, int i)
		{
			throw null;
		}

		internal int _003CGetAttributesAffectedByFogOfWar_003Eb__32_0(KeyValuePair<int, float> pair1, KeyValuePair<int, float> pair2)
		{
			throw null;
		}

		internal int _003CGetAttributeVotesOrderArray_003Eb__41_0(int[] a, int[] b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public bool doNotRound;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal double _003CSetAttribute_003Eb__0(double value, bool noNotRound)
		{
			throw null;
		}
	}

	public const int ATTR_MAX_PLAYER_RATING = 40;

	public const int CONST_ATTRIBUTE_MAX_VALUE = 29;

	public const int FOG_OF_WAR_EFFECT_MAX_RATING = 91;

	public static int[] allAttributesKeeper;

	public static int[] allAttributesOutfield;

	public static Dictionary<int, int> keeperAttributeTypes;

	public static Dictionary<int, int> outfieldAttributeTypes;

	public static List<int> defenderOnlyAttributes;

	public static List<int> attackerOnlyAttributes;

	private static Dictionary<int, string> attrConverterBase;

	private static Dictionary<int, string> attrConverterOutfield;

	private static Dictionary<int, string> attrConverterKeeper;

	private static Dictionary<int, int> overallRatingMap;

	public static Dictionary<GroupedGKAttributes, byte[]> gkGroupAttributes;

	public static Dictionary<GroupedOutfieldAttributes, byte[]> outfieldGroupAttributes;

	public static Dictionary<int, double[]> attributesByDescription;

	public static double MapRating(double rating)
	{
		throw null;
	}

	public static string attributeIdToFullName(int attr, bool isKeeper)
	{
		throw null;
	}

	public static Color32 getAttributeValueColour(int value)
	{
		throw null;
	}

	public static PlayerAttributes GetAttributesForDisplay(int playerid, AttrOpts opts = null)
	{
		throw null;
	}

	public static double[] GetAttributesForRadarChart(int playerid)
	{
		throw null;
	}

	public static double GetTechnicalRating(PlayerAttributes attributes, bool isKeeper)
	{
		throw null;
	}

	public static double GetMentalRating(PlayerAttributes attributes, bool isKeeper)
	{
		throw null;
	}

	public static double GetAttackingRating(PlayerAttributes attributes, bool isKeeper)
	{
		throw null;
	}

	public static double GetDefendingRating(PlayerAttributes attributes, bool isKeeper)
	{
		throw null;
	}

	public static double GetPhysicalRating(PlayerAttributes attributes, bool isKeeper)
	{
		throw null;
	}

	public static List<string> GetRadarChartCategories(bool isKeeper)
	{
		throw null;
	}

	public static PlayerAttributes GetAttributesForPlayerSpotlight(int playerid, AttrOpts opts = null)
	{
		throw null;
	}

	public static PlayerAttributes GetAttributesForMatchEngine(int playerid, AttrOpts opts = null)
	{
		throw null;
	}

	public static PlayerAttributes SetAttributesForPlayer(int playerid, AttrOpts opts = null)
	{
		throw null;
	}

	public static PlayerAttributes SetAttributesForPlayer(AttrPlayerStruct playerdata, AttrOpts opts = null)
	{
		throw null;
	}

	public static float[] FogOfWarifyAttributes(int playerid, double playerRating, bool isKeeper, float[] attributes)
	{
		throw null;
	}

	public static List<int> GetAttributesAffectedByFogOfWar(int playerid, double playerRating, bool isKeeper, float? revealAttributesEffect, float[] attributes)
	{
		throw null;
	}

	public static AttrPlayerStruct GetPlayerDataObj(int pid, AttrOpts opts)
	{
		throw null;
	}

	public static float[] GetGroupedPlayerAttributes(double[] attributes, double rating, int[] hiddenAttributes, int playerDesc, int age, int potential, bool showAttDef = false, bool fogOfWar = true)
	{
		throw null;
	}

	public static float attributeOutOf100(double value)
	{
		throw null;
	}

	public static double attributeOutOf20(float value)
	{
		throw null;
	}

	private static float[] GroupGKAttributes(double[] attributes, double rating, int[] hiddenAttributes, int age, int potential, bool showAttDef = false, bool fogOfWar = true)
	{
		throw null;
	}

	private static float[] GroupOutfieldAttributes(double[] attributes, double rating, int[] hiddenAttributes, int desc, int age, int potential, bool showAttDef = false, bool fogOfWar = true)
	{
		throw null;
	}

	private static double GetGKOverallRating(double[] attributes, double attacking, double defending, double rating, int age, int potential)
	{
		throw null;
	}

	private static double GetOutfieldOverallRating(double[] attributes, double attacking, double defending, double rating, int desc, int age, int potential)
	{
		throw null;
	}

	private static List<int[]> GetAttributeVotesOrderArray(string attrsstr)
	{
		throw null;
	}

	public static int GetPlayerDescriptionFromPosition(int position)
	{
		throw null;
	}

	private static void SetAttributesByDescription(AttrPlayerStruct playerdata, AttrOpts opts)
	{
		throw null;
	}

	public static int GetNumberOfVotedAttributesToUse(int playerrating, int desc)
	{
		throw null;
	}

	private static void SetAttribute(double[] attributes, int attrid, double attrrank, AttrPlayerStruct playerdata, int numberOfTopAttributes, int[] attrVoteOrder, bool doNotRound)
	{
		throw null;
	}

	private static double SkewAttributeOnRating(double rating, int maxdeduction)
	{
		throw null;
	}

	private static double SkewAttributeOnRating(double rating, int maxdeduction, double start, double end)
	{
		throw null;
	}

	private static double SkewAttributeOnAge(int start, int end, double detriment)
	{
		throw null;
	}

	public Attributes()
	{
		throw null;
	}

	static Attributes()
	{
		throw null;
	}
}
