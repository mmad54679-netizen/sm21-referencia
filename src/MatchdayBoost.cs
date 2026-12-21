using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public class MatchdayBoost
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<int> _003C_003E9__9_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CFillPlayerOptions_003Eb__9_0(int a, int b)
		{
			throw null;
		}
	}

	public bool ReshowBoost;

	public const int NUM_PLAYER_OPTIONS = 3;

	public const int NUM_TOP_PLAYERS = 18;

	private int[] playerOptions;

	private float[] playerBoostAmount;

	private byte[] playerNewRating;

	private bool success;

	private int selectedPlayerIdx;

	public bool[] selectedPlayer;

	public bool FillPlayerOptions()
	{
		throw null;
	}

	public void BoostButtonClicked(int index, int boostAmount)
	{
		throw null;
	}

	private static void BoostPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void SelectPlayer(int index)
	{
		throw null;
	}

	public bool DidUsePreMatchBoost()
	{
		throw null;
	}

	public List<int> GetSelectedPreMatchBoostPlayers()
	{
		throw null;
	}

	public float GetSelectedPreMatchBoostAmount(int playerId)
	{
		throw null;
	}

	public byte GetSelectedPreMatchNewRating(int playerId)
	{
		throw null;
	}

	public int[] GetBoostPlayerOptions()
	{
		throw null;
	}

	public float[] GetBoostPlayerAmounts()
	{
		throw null;
	}

	public byte[] GetBoostPlayerNewRatings()
	{
		throw null;
	}

	public void AwardPreMatchBoost()
	{
		throw null;
	}

	public bool[] GetSelectedPlayers()
	{
		throw null;
	}

	public int GetLastSelectedPlayer()
	{
		throw null;
	}

	private List<int> GetPlayerChoices()
	{
		throw null;
	}

	private int SelectRandomPlayer(List<int> topPlayers)
	{
		throw null;
	}

	public MatchdayBoost()
	{
		throw null;
	}
}
