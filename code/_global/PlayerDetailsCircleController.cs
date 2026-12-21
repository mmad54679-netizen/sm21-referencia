// namespace: (global)
// kind: class
// source: dump.cs lines 447635-447737

public class PlayerDetailsCircleController : MonoBehaviour // TypeDefIndex: 8561
{
	// Fields
	public Transform overheadCanvas; // 0x18
	public CamFacingBillboard overheadBillboard; // 0x20
	public Text nameText; // 0x28
	public CanvasGroup nameCanvas; // 0x30
	public Text nameText2D; // 0x38
	public CanvasGroup nameCanvas2D; // 0x40
	[SpaceAttribute] // RVA: 0xE3E2E0 Offset: 0xE3E2E0 VA: 0xE3E2E0
	public SpriteRenderer editSelected; // 0x48
	public SpriteRenderer editHovered; // 0x50
	public SpriteRenderer feetCircle; // 0x58
	public LineRenderer runVisual; // 0x60
	public LineRenderer currentRunVisual; // 0x68
	public LineRenderer formationLine; // 0x70
	public LineRenderer formationLineTemp; // 0x78
	public GameObject hitbox; // 0x80
	private CapsuleCollider hitboxCollider; // 0x88
	public MeshFilter formationZone; // 0x90
	public Image longTermFitnessFill; // 0x98
	public Image shortTermFitnessFill; // 0xA0
	public TextMesh debugText; // 0xA8
	public cPlayer associatedPlayer; // 0xB0
	private bool nameVisible; // 0xB8
	private bool isControlled; // 0xB9
	private bool fitnessVisible; // 0xBA
	[HideInInspector] // RVA: 0xE3E2F0 Offset: 0xE3E2F0 VA: 0xE3E2F0
	public bool showName; // 0xBB
	private bool prevShowName; // 0xBC
	private const float showDelay = 0.5;
	private const float showFadeTime = 0.5;
	private const float showTotalTime = 1;
	private const float hideDelay = 2;
	private const float hideFadeTime = 0.5;
	private const float hideTotalTime = 2.5;
	private float durationShown; // 0xC0
	private float currentAlpha; // 0xC4
	private bool fading; // 0xC8
	private bool transition; // 0xC9
	private Vector3 floorOffset; // 0xCC

	// Methods

	// RVA: 0x147349C Offset: 0x147349C VA: 0x147349C
	private void Awake() { }

	// RVA: 0x1473548 Offset: 0x1473548 VA: 0x1473548
	private void Update() { }

	// RVA: 0x1473828 Offset: 0x1473828 VA: 0x1473828
	public void SetName(string name) { }

	// RVA: 0x147388C Offset: 0x147388C VA: 0x147388C
	public void Set2DColour(Color colour) { }

	// RVA: 0x1473788 Offset: 0x1473788 VA: 0x1473788
	public void SetNameVisible(bool visible, bool forceSet = False) { }

	// RVA: 0x14738A8 Offset: 0x14738A8 VA: 0x14738A8
	public void SetColliderActive(bool active) { }

	// RVA: 0x14738AC Offset: 0x14738AC VA: 0x14738AC
	public void SetHovered(bool visible) { }

	// RVA: 0x14738CC Offset: 0x14738CC VA: 0x14738CC
	public void SetSelected(bool visible) { }

	// RVA: 0x14738EC Offset: 0x14738EC VA: 0x14738EC
	public void DrawRun(cMatch.CapturedRunData runData) { }

	// RVA: 0x14739E0 Offset: 0x14739E0 VA: 0x14739E0
	public void HideRun() { }

	// RVA: 0x1473A24 Offset: 0x1473A24 VA: 0x1473A24
	public void DrawFormationLine(Vector3 formationPos, bool independent) { }

	// RVA: 0x1473BB4 Offset: 0x1473BB4 VA: 0x1473BB4
	public void HideFormationLine() { }

	// RVA: 0x1473BD4 Offset: 0x1473BD4 VA: 0x1473BD4
	public void DrawFormationLineTemp(Vector3 formationPos, bool independent) { }

	// RVA: 0x1473D64 Offset: 0x1473D64 VA: 0x1473D64
	public void HideFormationLineTemp() { }

	// RVA: 0x1473D84 Offset: 0x1473D84 VA: 0x1473D84
	public void ShowFormationZone(Mesh formationZoneMesh, Vector3 formationZonePosition) { }

	// RVA: 0x1474060 Offset: 0x1474060 VA: 0x1474060
	public void HideFormationZone() { }

	// RVA: 0x1474090 Offset: 0x1474090 VA: 0x1474090
	public void SetFitnessVisible(bool visible) { }

	// RVA: 0x1474140 Offset: 0x1474140 VA: 0x1474140
	public void SetFitness(float longTerm, float shortTerm) { }

	// RVA: 0x1474200 Offset: 0x1474200 VA: 0x1474200
	public void .ctor() { }
}

// Namespace: 
