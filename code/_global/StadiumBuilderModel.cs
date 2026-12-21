// namespace: (global)
// kind: class
// source: dump.cs lines 470211-470303

public class StadiumBuilderModel : MonoBehaviour // TypeDefIndex: 9126
{
	// Fields
	private bool inputDisabled; // 0x18
	private Vector3 intermediateAngle; // 0x1C
	private float intermediateX; // 0x28
	private float intermediateY; // 0x2C
	private float rotationSpeed; // 0x30
	private float previewSpeed; // 0x34
	public GameObject pitchModelPrefab; // 0x38
	private GameObject currentStadiumModel; // 0x40
	private Text levelText; // 0x48
	private Transform stadiumScaler; // 0x50
	private int seatColour; // 0x58
	private int selectionLevel; // 0x5C
	private StadiumGenerator.StadiumPos selectedPieceLoc; // 0x60
	private double standCost; // 0x68
	private int capacityDifference; // 0x70
	private StadiumPiece selectedPiece; // 0x78
	private bool selectionIsCorner; // 0x80
	private int MAX_UPGRADE_LEVEL; // 0x84
	private int MIN_UPGRADE_LEVEL; // 0x88
	private Light[] pitchLights; // 0x90
	private float t; // 0x98
	private bool rotateLeft; // 0x9C
	private float previewPosMax; // 0xA0
	private float previewRotMax; // 0xA4
	private bool redrawStadium; // 0xA8
	private bool pickerModalOpen; // 0xA9
	private GameObject pickerModal; // 0xB0
	public bool inEditMode; // 0xB8

	// Methods

	// RVA: 0x1415BB4 Offset: 0x1415BB4 VA: 0x1415BB4
	private void Start() { }

	// RVA: 0x1416008 Offset: 0x1416008 VA: 0x1416008
	public void RequestStadiumRedraw() { }

	// RVA: 0x1416014 Offset: 0x1416014 VA: 0x1416014
	public void GenerateOppStadium() { }

	// RVA: 0x14160D4 Offset: 0x14160D4 VA: 0x14160D4
	private void Update() { }

	// RVA: 0x141615C Offset: 0x141615C VA: 0x141615C
	private int GetPieceIDFromName(string name) { }

	// RVA: 0x1416374 Offset: 0x1416374 VA: 0x1416374
	private string GetPieceIDFromName(int ID) { }

	// RVA: 0x1415AFC Offset: 0x1415AFC VA: 0x1415AFC
	public void ShowStadiumPartPickerModal(StadiumPiece piece) { }

	// RVA: 0x1415F74 Offset: 0x1415F74 VA: 0x1415F74
	public void HideStadiumPartPickerModal() { }

	// RVA: 0x14163DC Offset: 0x14163DC VA: 0x14163DC
	public void ViewUpgradeLevel(int newLevel) { }

	// RVA: 0x1417A10 Offset: 0x1417A10 VA: 0x1417A10
	private GameObject LoadFromResources(string resourceName, int newLevel, Transform stadiumPieceTransform) { }

	// RVA: 0x1414F08 Offset: 0x1414F08 VA: 0x1414F08
	public static int GetLowestAdjacentStandLevel(int cornerID) { }

	// RVA: 0x1417AF4 Offset: 0x1417AF4 VA: 0x1417AF4
	public void ConfirmUpgrade() { }

	// RVA: 0x1417F5C Offset: 0x1417F5C VA: 0x1417F5C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F87C Offset: 0xE4F87C VA: 0xE4F87C
	// RVA: 0x1417F84 Offset: 0x1417F84 VA: 0x1417F84
	private void <Start>b__28_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F88C Offset: 0xE4F88C VA: 0xE4F88C
	// RVA: 0x1417F88 Offset: 0x1417F88 VA: 0x1417F88
	private void <Start>b__28_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F89C Offset: 0xE4F89C VA: 0xE4F89C
	// RVA: 0x1417F8C Offset: 0x1417F8C VA: 0x1417F8C
	private void <ViewUpgradeLevel>b__36_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F8AC Offset: 0xE4F8AC VA: 0xE4F8AC
	// RVA: 0x1417F90 Offset: 0x1417F90 VA: 0x1417F90
	private void <ViewUpgradeLevel>b__36_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE399F8 Offset: 0xE399F8 VA: 0xE399F8
[Serializable]
