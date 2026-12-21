using System.Collections.Generic;

public class PlayerRespawn
{
	public const byte INSTANT_RESPAWN_AGE = 18;

	public static int RespawnPlayer(int originalPlayerId, int age, int nationality, int respawnindex)
	{
		throw null;
	}

	public static int RespawnYouthPlayerForClub(int originalPlayerId, int age, int nationality, byte potential, RGYBCode colour)
	{
		throw null;
	}

	internal static void InitRespawn(int playerID, int originalPlayerId)
	{
		throw null;
	}

	internal static void InitRespawnForClubYouth(int playerID, int originalPlayerId)
	{
		throw null;
	}

	public static void Respawn(List<int> playersToRespawn)
	{
		throw null;
	}

	public static int giveRespawnToManagedClub(short clubId, int position = 0)
	{
		throw null;
	}

	public static int giveRespawnToClub(short clubId, int position = 0, byte maxPotential = 75)
	{
		throw null;
	}

	public static bool RespawnPlayerForClub(short clubid, Constants.PlayerPosition pos)
	{
		throw null;
	}

	public static void AddRespawnPlayerToClub(int playerID, short clubToID)
	{
		throw null;
	}

	public PlayerRespawn()
	{
		throw null;
	}
}
