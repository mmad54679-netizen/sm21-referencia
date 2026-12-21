using System;
using System.Collections.Generic;
using UnityEngine;

public class SquadStatsController : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_0;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_1;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_2;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_3;

		public static Func<KeyValuePair<int, StatContainer>, float> _003C_003E9__18_4;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_5;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_6;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_7;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_8;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_9;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_10;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_11;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_12;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_13;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_14;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_15;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_16;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_17;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_18;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_19;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_20;

		public static Func<KeyValuePair<int, StatContainer>, bool> _003C_003E9__18_21;

		public static Func<KeyValuePair<int, StatContainer>, int> _003C_003E9__18_22;

		public static Func<KeyValuePair<int, StatContainer>, StatContainer> _003C_003E9__18_23;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_0(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_1(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_2(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_3(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}

		internal float _003CGetTopFivePlayers_003Eb__18_4(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_5(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_6(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_7(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_8(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_9(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_10(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_11(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_12(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_13(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_14(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_15(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_16(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_17(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_18(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_19(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_20(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal bool _003CGetTopFivePlayers_003Eb__18_21(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal int _003CGetTopFivePlayers_003Eb__18_22(KeyValuePair<int, StatContainer> x)
		{
			throw null;
		}

		internal StatContainer _003CGetTopFivePlayers_003Eb__18_23(KeyValuePair<int, StatContainer> y)
		{
			throw null;
		}
	}

	private const int NumRows = 5;

	private short clubID;

	private Dictionary<int, StatContainer> allPlayerStats;

	private Transform container;

	private Transform statsContainer;

	private Transform goalsContainer;

	private Transform assistsContainer;

	private Transform avgContainer;

	private Transform manOfMatchContainer;

	private Transform yellowCardContainer;

	private Transform redCardContainer;

	public short ClubID
	{
		set
		{
			throw null;
		}
	}

	public void Awake()
	{
		throw null;
	}

	public void OnEnable()
	{
		throw null;
	}

	private void PopulatePlayerStatsData()
	{
		throw null;
	}

	private void DrawStats()
	{
		throw null;
	}

	private Transform GetStatContainer(StatsViews statView)
	{
		throw null;
	}

	private Dictionary<int, StatContainer> GetTopFivePlayers(StatsViews statType)
	{
		throw null;
	}

	public SquadStatsController()
	{
		throw null;
	}
}
