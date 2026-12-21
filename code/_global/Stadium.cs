// namespace: (global)
// kind: class
// source: dump.cs lines 470017-470051

public static class Stadium // TypeDefIndex: 9121
{
	// Fields
	public const int MAX_CORNER_LEVEL = 1;
	public const int MAX_STAND_LEVEL = 8;
	public const int MAX_STADIUM_CAPACITY = 128000;
	public static StadiumPiece[] yourStadium; // 0x0
	public static int yourGrassCut; // 0x8
	public static bool yourStadiumGenerated; // 0xC

	// Methods

	// RVA: 0x1410430 Offset: 0x1410430 VA: 0x1410430
	public static void ProcessStadiumUpgrade() { }

	// RVA: 0x1410A94 Offset: 0x1410A94 VA: 0x1410A94
	public static StadiumPiece[] SetupStadium(short clubID = -1, bool forceRegen = False) { }

	// RVA: 0x14113CC Offset: 0x14113CC VA: 0x14113CC
	public static StadiumPiece[] CalculateEndCaps(StadiumPiece[] pieces) { }

	// RVA: 0x1411514 Offset: 0x1411514 VA: 0x1411514
	public static void UpgradePiece(StadiumPiece stadiumPiece, int level) { }

	// RVA: 0x1411784 Offset: 0x1411784 VA: 0x1411784
	public static void SetStadiumPieceAsComplete() { }

	// RVA: 0x1411710 Offset: 0x1411710 VA: 0x1411710
	public static bool ShouldPieceHaveRoof(StadiumPiece[] pieces) { }

	// RVA: 0x1411788 Offset: 0x1411788 VA: 0x1411788
	private static void .cctor() { }
}

// Namespace: 
