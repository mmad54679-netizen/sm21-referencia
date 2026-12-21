// namespace: (global)
// kind: class
// source: dump.cs lines 530442-530542

public class BoardScreen : MonoBehaviour // TypeDefIndex: 10407
{
	// Fields
	public static BoardScreen Instance; // 0x0
	private Transform objectivesContainer; // 0x18
	private Transform leftPanel; // 0x20
	private Transform rightPanel; // 0x28
	private Transform compContainer; // 0x30
	private Transform financeContainer; // 0x38
	private Transform clubGrowthContainer; // 0x40
	private Transform compShortTerm; // 0x48
	private Transform compLongTerm; // 0x50
	private Transform financeShortTerm; // 0x58
	private Transform financeLongTerm; // 0x60
	private Transform clubGrowthShortTerm; // 0x68
	private Transform clubGrowthLongTerm; // 0x70
	private Transform fanConfidenceContainer; // 0x78
	private Transform boardConfidenceContainer; // 0x80
	private Transform fanConfidenceRating; // 0x88
	private Transform boardConfidenceRating; // 0x90
	private Transform feedbackBoard; // 0x98
	private Transform feedbackFan; // 0xA0
	private Sprite ratingFull; // 0xA8
	private Sprite ratingEmpty; // 0xB0
	private Sprite thumbsUp; // 0xB8
	private Sprite thumbsDown; // 0xC0
	public static bool NewObjectives; // 0x8
	private bool initialised; // 0xC8
	private Transform jobOffersContainer; // 0xD0
	private GameObject jobOfferRowContainer; // 0xD8
	private GameObject jobOffersRow; // 0xE0
	private GameObject noJobsRow; // 0xE8
	private Button boardTab; // 0xF0
	private Button jobOffersTab; // 0xF8

	// Methods

	// RVA: 0x134E2A0 Offset: 0x134E2A0 VA: 0x134E2A0
	private void Awake() { }

	// RVA: 0x134F8D0 Offset: 0x134F8D0 VA: 0x134F8D0
	private void InitTranslation() { }

	// RVA: 0x1350518 Offset: 0x1350518 VA: 0x1350518
	public void ChangeView(BoardScreen.TabView view) { }

	// RVA: 0x134EA14 Offset: 0x134EA14 VA: 0x134EA14
	private void InitJobVacancies() { }

	// RVA: 0x1350690 Offset: 0x1350690 VA: 0x1350690
	private void ClearJobVacancies() { }

	// RVA: 0x134E968 Offset: 0x134E968 VA: 0x134E968
	private void InitBoard() { }

	// RVA: 0x1351488 Offset: 0x1351488 VA: 0x1351488
	private void OnEnable() { }

	// RVA: 0x1350FE4 Offset: 0x1350FE4 VA: 0x1350FE4
	private void InitObjectives() { }

	// RVA: 0x13519F8 Offset: 0x13519F8 VA: 0x13519F8
	private void SetNoObjectiveUI() { }

	// RVA: 0x1351860 Offset: 0x1351860 VA: 0x1351860
	private Transform GetObjectiveTranform(ClubObjectiveType type, ClubObjectiveLength length) { }

	// RVA: 0x13518BC Offset: 0x13518BC VA: 0x13518BC
	private void SetNoObjectiveUI(Transform objectiveTransform) { }

	// RVA: 0x1350878 Offset: 0x1350878 VA: 0x1350878
	private void InitBoardConfidence() { }

	// RVA: 0x1350780 Offset: 0x1350780 VA: 0x1350780
	private void InitFanConfidence() { }

	// RVA: 0x1350A00 Offset: 0x1350A00 VA: 0x1350A00
	private void InitFeedback() { }

	// RVA: 0x1352208 Offset: 0x1352208 VA: 0x1352208
	private void SetThumbImage(Image image, ClubConfidenceConstants.ConfidenceHighlight highlight) { }

	// RVA: 0x13515BC Offset: 0x13515BC VA: 0x13515BC
	private void UpdateObjectives() { }

	// RVA: 0x13522E4 Offset: 0x13522E4 VA: 0x13522E4
	public void .ctor() { }

	// RVA: 0x13522EC Offset: 0x13522EC VA: 0x13522EC
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F2C8 Offset: 0xE5F2C8 VA: 0xE5F2C8
	// RVA: 0x1352340 Offset: 0x1352340 VA: 0x1352340
	private void <Awake>b__32_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F2D8 Offset: 0xE5F2D8 VA: 0xE5F2D8
	// RVA: 0x1352348 Offset: 0x1352348 VA: 0x1352348
	private void <Awake>b__32_1() { }
}

// Namespace: 
