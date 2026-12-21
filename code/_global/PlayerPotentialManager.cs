// namespace: (global)
// kind: class
// source: dump.cs lines 489443-489488

public class PlayerPotentialManager // TypeDefIndex: 9549
{
	// Fields
	public static short[][][] PotentialAlterationChance; // 0x0
	public const byte PotentialAllocationMinAge = 14;
	public const byte PotentialAllocationMaxAge = 27;
	public const int TopPlayerPotential = 85;
	private const int GoalKeeperMaxPotential = 96;
	private const int DefenderDefensiveMidMaxPotential = 96;
	private const int AttackingMidForwardMaxPotential = 98;
	private const int MidfielderMaxPotential = 97;

	// Methods

	// RVA: 0x10D2620 Offset: 0x10D2620 VA: 0x10D2620
	public static void GenerateAllPlayersPotential() { }

	// RVA: 0x10D26AC Offset: 0x10D26AC VA: 0x10D26AC
	private static void GenerateAllPlayersPotentialAndSetTopPlayers(List<int> topPlayers) { }

	// RVA: 0x10D2830 Offset: 0x10D2830 VA: 0x10D2830
	private static void AdjustTopPlayersPotentialsOnTotalAllocation(List<int> topPlayers) { }

	// RVA: 0x10D2B74 Offset: 0x10D2B74 VA: 0x10D2B74
	private static byte GeneratePlayerPotential(int playerId) { }

	// RVA: 0x10D30B4 Offset: 0x10D30B4 VA: 0x10D30B4
	private static void IncreasePotentialIfAdjustedTooLow(int playerID) { }

	// RVA: 0x10D326C Offset: 0x10D326C VA: 0x10D326C
	public static byte GetPlayerPotentialRandomness(short startAge) { }

	// RVA: 0x10D32B4 Offset: 0x10D32B4 VA: 0x10D32B4
	public static byte GetMinimumPlayerPotential(byte startAge, byte startRating) { }

	// RVA: 0x10D32F8 Offset: 0x10D32F8 VA: 0x10D32F8
	public static byte GetMaximumPlayerPotential(byte startAge, int position, byte startRating) { }

	// RVA: 0x10D33C0 Offset: 0x10D33C0 VA: 0x10D33C0
	public void .ctor() { }

	// RVA: 0x10D33C8 Offset: 0x10D33C8 VA: 0x10D33C8
	private static void .cctor() { }
}

// Namespace: 
