using System;
using System.Collections.Generic;
using UnityEngine;

public class GameDataCheck : MonoBehaviour
{
	private class MostExpensivePlayers
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Comparison<KeyValuePair<int, float>> _003C_003E9__6_0;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal int _003CSort_003Eb__6_0(KeyValuePair<int, float> a, KeyValuePair<int, float> b)
			{
				throw null;
			}
		}

		private const int LIST_SIZE = 200;

		public List<KeyValuePair<int, float>> List;

		private float minPlayerValue;

		private int minPlayerIdx;

		public bool CheckIfValid(int playerId, float value)
		{
			throw null;
		}

		public void Add(int playerId, float value)
		{
			throw null;
		}

		public void Sort()
		{
			throw null;
		}

		private void SetMinValue()
		{
			throw null;
		}

		public MostExpensivePlayers()
		{
			throw null;
		}
	}

	private List<int> leagueIds;

	private List<int> unplayableLeagueIds;

	private List<int> cupIds;

	private List<int> continentalCupIds;

	private List<int> playerIds;

	public static short LAST_EUROPEAN_SEASON;

	public static short LAST_REST_OF_THE_WORLD_SEASON;

	public static string CHECKS_DIRECTORY;

	public void RunGameDataChecks()
	{
		throw null;
	}

	private void Init()
	{
		throw null;
	}

	private bool RunLeagueDataChecks()
	{
		throw null;
	}

	private bool RunStadiumDataChecks()
	{
		throw null;
	}

	private bool RunCompetitionFormatChecks()
	{
		throw null;
	}

	private bool RunCompetitionHistoryChecks()
	{
		throw null;
	}

	public void RunGetMostExpensivePlayers()
	{
		throw null;
	}

	private void GetMostExpensivePlayers()
	{
		throw null;
	}

	public GameDataCheck()
	{
		throw null;
	}

	static GameDataCheck()
	{
		throw null;
	}
}
