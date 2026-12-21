using System;
using System.Collections.Generic;

public class PlayerPotentialManager
{
	private class PlayerPotentialAllocationManager
	{
		public static readonly Dictionary<int, int> PotentialAllocationGuide;

		private Dictionary<int, int> potentialAllocationCount;

		private int minPotentialRating;

		private int maxPotentialRating;

		public PlayerPotentialAllocationManager()
		{
			throw null;
		}

		public byte ReducePotentialIfAllocationIsTooHigh(byte playerPotential)
		{
			throw null;
		}

		static PlayerPotentialAllocationManager()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Dictionary<int, PlayerData> playerData;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal byte _003CAdjustTopPlayersPotentialsOnTotalAllocation_003Eb__1(int playerID)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, byte> _003C_003E9__10_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CAdjustTopPlayersPotentialsOnTotalAllocation_003Eb__10_0(int playerID)
		{
			throw null;
		}
	}

	public static short[][][] PotentialAlterationChance;

	public const byte PotentialAllocationMinAge = 14;

	public const byte PotentialAllocationMaxAge = 27;

	public const int TopPlayerPotential = 85;

	private const int GoalKeeperMaxPotential = 96;

	private const int DefenderDefensiveMidMaxPotential = 96;

	private const int AttackingMidForwardMaxPotential = 98;

	private const int MidfielderMaxPotential = 97;

	public static void GenerateAllPlayersPotential()
	{
		throw null;
	}

	private static void GenerateAllPlayersPotentialAndSetTopPlayers(List<int> topPlayers)
	{
		throw null;
	}

	private static void AdjustTopPlayersPotentialsOnTotalAllocation(List<int> topPlayers)
	{
		throw null;
	}

	private static byte GeneratePlayerPotential(int playerId)
	{
		throw null;
	}

	private static void IncreasePotentialIfAdjustedTooLow(int playerID)
	{
		throw null;
	}

	public static byte GetPlayerPotentialRandomness(short startAge)
	{
		throw null;
	}

	public static byte GetMinimumPlayerPotential(byte startAge, byte startRating)
	{
		throw null;
	}

	public static byte GetMaximumPlayerPotential(byte startAge, int position, byte startRating)
	{
		throw null;
	}

	public PlayerPotentialManager()
	{
		throw null;
	}

	static PlayerPotentialManager()
	{
		throw null;
	}
}
