// namespace: (global)
// kind: class
// source: dump.cs lines 517236-517347

public class UserProfileModal : MonoBehaviour // TypeDefIndex: 10123
{
	// Fields
	private bool managerChanged; // 0x18
	public GameObject SuitManager; // 0x20
	public GameObject TacticalManager; // 0x28
	public GameObject TrainingManager; // 0x30
	private GameObject managerScreen; // 0x38
	private GameObject statsTrophyScreen; // 0x40
	private GameObject statsScreen; // 0x48
	private GameObject trophyScreen; // 0x50
	private GameObject challengeScreen; // 0x58
	private GameObject managerBreakdown; // 0x60
	private GameObject managerModelContainer; // 0x68
	private GameObject managerContainer; // 0x70
	private GameObject managerTraitsContainer; // 0x78
	private GameObject managerHistoryContainer; // 0x80
	private Text managerName; // 0x88
	private GameObject currentClubImage; // 0x90
	private GameObject suitTraitContainer; // 0x98
	private GameObject tacticalTraitContainer; // 0xA0
	private GameObject trainingTraitContainer; // 0xA8
	private GameObject levelInfo; // 0xB0
	private Sprite traitLevelFull; // 0xB8
	private Sprite traitLevelEmpty; // 0xC0
	private GameObject managerRow; // 0xC8
	private GameObject trophyCabinetContainer; // 0xD0
	private GameObject trophyCabinet; // 0xD8
	private GameObject trophyHistoryContainer; // 0xE0
	private GameObject trophyHistoryRow; // 0xE8
	private GameObject noTrophiesRow; // 0xF0
	private Button statsBtn; // 0xF8
	private Button overviewBtn; // 0x100
	private Button trophiesBtn; // 0x108
	private Button challengeBtn; // 0x110
	private ScrollRect scrollRect; // 0x118
	private Animator managerAnim; // 0x120
	public List<Animator> confirmAnimators; // 0x128
	public Animator transitionAnimator; // 0x130

	// Methods

	// RVA: 0x15844CC Offset: 0x15844CC VA: 0x15844CC
	private void Start() { }

	// RVA: 0x1588980 Offset: 0x1588980 VA: 0x1588980
	public void ResetTraits() { }

	// RVA: 0x1587C6C Offset: 0x1587C6C VA: 0x1587C6C
	private void InitTranslations() { }

	// RVA: 0x1584FBC Offset: 0x1584FBC VA: 0x1584FBC
	private void InitManagerInfo() { }

	// RVA: 0x15889A4 Offset: 0x15889A4 VA: 0x15889A4
	private void ChangeManagerSection(UserProfileModal.ManagerSection section) { }

	// RVA: 0x15870E0 Offset: 0x15870E0 VA: 0x15870E0
	private void InitTrophies() { }

	// RVA: 0x1588B1C Offset: 0x1588B1C VA: 0x1588B1C
	private string GetTrophyName(Trophy trophy) { }

	// RVA: 0x1588BE8 Offset: 0x1588BE8 VA: 0x1588BE8
	private GameObject GetTrophyShelf(int trophyCount) { }

	// RVA: 0x1587748 Offset: 0x1587748 VA: 0x1587748
	private void InitChallangeStats() { }

	// RVA: 0x15854D4 Offset: 0x15854D4 VA: 0x15854D4
	private void InitStats() { }

	// RVA: 0x15860CC Offset: 0x15860CC VA: 0x15860CC
	private void InitTraits() { }

	// RVA: 0x1588D70 Offset: 0x1588D70 VA: 0x1588D70
	private void FillTraitLevel(bool traitObtained, int level, GameObject traitObject) { }

	// RVA: 0x1588F50 Offset: 0x1588F50 VA: 0x1588F50
	private void ShowConfirmUpgradePanel(ManagerTrait trait, GameObject traitGameObject) { }

	// RVA: 0x1589174 Offset: 0x1589174 VA: 0x1589174
	private void PurchaseTrait(ManagerTrait trait, GameObject traitGameObject) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C2EC Offset: 0xE5C2EC VA: 0xE5C2EC
	// RVA: 0x1587BEC Offset: 0x1587BEC VA: 0x1587BEC
	private IEnumerator InitManagerModel(float time) { }

	// RVA: 0x15898D0 Offset: 0x15898D0 VA: 0x15898D0
	public void CloseOpenTraitBox(Animator traitAnim) { }

	// RVA: 0x15899E0 Offset: 0x15899E0 VA: 0x15899E0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C350 Offset: 0xE5C350 VA: 0xE5C350
	// RVA: 0x1589A50 Offset: 0x1589A50 VA: 0x1589A50
	private void <Start>b__37_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C360 Offset: 0xE5C360 VA: 0xE5C360
	// RVA: 0x1589A58 Offset: 0x1589A58 VA: 0x1589A58
	private void <Start>b__37_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C370 Offset: 0xE5C370 VA: 0xE5C370
	// RVA: 0x1589A60 Offset: 0x1589A60 VA: 0x1589A60
	private void <Start>b__37_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C380 Offset: 0xE5C380 VA: 0xE5C380
	// RVA: 0x1589A68 Offset: 0x1589A68 VA: 0x1589A68
	private void <Start>b__37_3() { }
}

// Namespace: 
