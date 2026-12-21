// namespace: (global)
// kind: class
// source: dump.cs lines 489547-489585

public class PlayerRespawn // TypeDefIndex: 9553
{
	// Fields
	public const byte INSTANT_RESPAWN_AGE = 18;

	// Methods

	// RVA: 0x13ECDF8 Offset: 0x13ECDF8 VA: 0x13ECDF8
	public static int RespawnPlayer(int originalPlayerId, int age, int nationality, int respawnindex) { }

	// RVA: 0x13ED4DC Offset: 0x13ED4DC VA: 0x13ED4DC
	public static int RespawnYouthPlayerForClub(int originalPlayerId, int age, int nationality, byte potential, RGYBCode colour) { }

	// RVA: 0x13ED2E0 Offset: 0x13ED2E0 VA: 0x13ED2E0
	internal static void InitRespawn(int playerID, int originalPlayerId) { }

	// RVA: 0x13ED934 Offset: 0x13ED934 VA: 0x13ED934
	internal static void InitRespawnForClubYouth(int playerID, int originalPlayerId) { }

	// RVA: 0x13EDAD8 Offset: 0x13EDAD8 VA: 0x13EDAD8
	public static void Respawn(List<int> playersToRespawn) { }

	// RVA: 0x13EE958 Offset: 0x13EE958 VA: 0x13EE958
	public static int giveRespawnToManagedClub(short clubId, int position = 0) { }

	// RVA: 0x13EEAC0 Offset: 0x13EEAC0 VA: 0x13EEAC0
	public static int giveRespawnToClub(short clubId, int position = 0, byte maxPotential = 75) { }

	// RVA: 0x13EEFCC Offset: 0x13EEFCC VA: 0x13EEFCC
	public static bool RespawnPlayerForClub(short clubid, Constants.PlayerPosition pos) { }

	// RVA: 0x13EED74 Offset: 0x13EED74 VA: 0x13EED74
	public static void AddRespawnPlayerToClub(int playerID, short clubToID) { }

	// RVA: 0x13EF36C Offset: 0x13EF36C VA: 0x13EF36C
	public void .ctor() { }
}

// Namespace: 
