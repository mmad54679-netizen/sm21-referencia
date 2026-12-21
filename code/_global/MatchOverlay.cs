// namespace: (global)
// kind: class
// source: dump.cs lines 447248-447321

public class MatchOverlay : MonoBehaviour // TypeDefIndex: 8550
{
	// Fields
	private short homeClubId; // 0x18
	private short awayClubId; // 0x1A
	public GameObject overview2Dbtn; // 0x20
	public GameObject tacticsBtn; // 0x28
	public GameObject playerStatsBtn; // 0x30
	public GameObject overviewUI; // 0x38
	public GameObject matchOverlay; // 0x40
	public GameObject sideBarMatch; // 0x48
	public GameObject pitchBtn; // 0x50
	private bool overviewOn; // 0x58
	public GameObject formationBoxHome; // 0x60
	public GameObject formationBoxAway; // 0x68
	public GameObject formationHomeANIM; // 0x70
	public GameObject formationAwayANIM; // 0x78
	private FixtureKitHelper fixtureKitHelper; // 0x80
	public Image compImage; // 0x88

	// Methods

	// RVA: 0x1440390 Offset: 0x1440390 VA: 0x1440390
	private void Start() { }

	// RVA: 0x14404F0 Offset: 0x14404F0 VA: 0x14404F0
	public void InitTextDataForThisPrefab() { }

	// RVA: 0x1440B50 Offset: 0x1440B50 VA: 0x1440B50
	public void DrawCompImage(int compType, Image compImage) { }

	// RVA: 0x1440D70 Offset: 0x1440D70 VA: 0x1440D70
	public void ShowClubLogos() { }

	// RVA: 0x1440DF4 Offset: 0x1440DF4 VA: 0x1440DF4
	public void ShowTeamLineUps() { }

	// RVA: 0x1440E78 Offset: 0x1440E78 VA: 0x1440E78
	private void DrawOverlay() { }

	// RVA: 0x1440F2C Offset: 0x1440F2C VA: 0x1440F2C
	public void OverlayOutroDone() { }

	// RVA: 0x1441040 Offset: 0x1441040 VA: 0x1441040
	public void InitLineUpsPos() { }

	// RVA: 0x1441510 Offset: 0x1441510 VA: 0x1441510
	public void GenerateLineUpNamesForFormations() { }

	// RVA: 0x1441AE8 Offset: 0x1441AE8 VA: 0x1441AE8
	public void GenerateLineUpsForLineUPCLIP() { }

	// RVA: 0x144154C Offset: 0x144154C VA: 0x144154C
	private void GenerateLineUpNames(GameObject formation, short ClubID, MatchOverlay.MatchPreviewTeam homeAway) { }

	// RVA: 0x14410E8 Offset: 0x14410E8 VA: 0x14410E8
	private void CalculateFormationBoxPositions(GameObject formationBox, int value, MatchOverlay.MatchPreviewTeam homeAway) { }

	// RVA: 0x1441B24 Offset: 0x1441B24 VA: 0x1441B24
	private int SwitchPosXFormationData(int posX) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D030 Offset: 0xE4D030 VA: 0xE4D030
	// RVA: 0x1441B40 Offset: 0x1441B40 VA: 0x1441B40
	private IEnumerator MovePlayer(GameObject player, Vector3 endPos) { }

	// RVA: 0x1441C00 Offset: 0x1441C00 VA: 0x1441C00
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D094 Offset: 0xE4D094 VA: 0xE4D094
	// RVA: 0x1441C08 Offset: 0x1441C08 VA: 0x1441C08
	private void <DrawOverlay>b__22_0() { }
}

// Namespace: 
