// namespace: (global)
// kind: class
// source: dump.cs lines 470529-470573

public class StadiumGenerator : MonoBehaviour // TypeDefIndex: 9134
{
	// Fields
	private StadiumPiece[] currentPieces; // 0x18
	private GameObject[] pieceObjects; // 0x20
	private bool generated; // 0x28
	private bool isMatch; // 0x29
	public static Material seatsMaterial; // 0x0
	public static Material seatsMaterialAway; // 0x8
	public static Material crowdMaterial; // 0x10
	public static Material pitchMaterial; // 0x18
	private bool useAway; // 0x2A
	private StadiumCrowd crowd; // 0x30
	private bool createdDugoutMaterial; // 0x38
	private bool initialisedDugouts; // 0x39
	private Material dugoutMaterial; // 0x40

	// Methods

	// RVA: 0x1413C3C Offset: 0x1413C3C VA: 0x1413C3C
	public void GenerateStadium(short homeClubID, short awayClubID, bool showCrowd = False, bool forceRegenerate = False) { }

	// RVA: 0x1419404 Offset: 0x1419404 VA: 0x1419404
	public GameObject GeneratePiece(StadiumPiece piece, bool showCrowd, int level = -1) { }

	// RVA: 0x14154B0 Offset: 0x14154B0 VA: 0x14154B0
	public void SetPitchPattern(bool isYourStadium, int clubID = 0) { }

	// RVA: 0x1419968 Offset: 0x1419968 VA: 0x1419968
	public void ShowCameraStandRoof(bool showRoof) { }

	// RVA: 0x1419C44 Offset: 0x1419C44 VA: 0x1419C44
	public void CreateBackdrop() { }

	// RVA: 0x1414268 Offset: 0x1414268 VA: 0x1414268
	public void SetSubBenchAppearance(short homeClubID, bool hasSubs) { }

	// RVA: 0x1419DF0 Offset: 0x1419DF0 VA: 0x1419DF0
	public void SetSubBenchAppearance(short homeClubID, int level, bool hasSubs) { }

	// RVA: 0x141A348 Offset: 0x141A348 VA: 0x141A348
	public void .ctor() { }
}

// Namespace: 
