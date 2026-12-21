// namespace: (global)
// kind: class
// source: dump.cs lines 530820-530911

public class UserManagerProfileScreen : MonoBehaviour // TypeDefIndex: 10415
{
	// Fields
	public Text suitTitle; // 0x18
	public Text trainingTitle; // 0x20
	public Text tacticalTitle; // 0x28
	public bool resetSucces; // 0x30
	public GameObject resetTraitsButton; // 0x38
	public GameObject managerScreenXPBar; // 0x40
	public Animator transitionAnimator; // 0x48
	private Animator managerAnim; // 0x50
	public List<Animator> traitsAnimators; // 0x58
	public static UserManagerProfileScreen Instance; // 0x0
	public GameObject SuitManager; // 0x60
	public GameObject TacticalManager; // 0x68
	public GameObject TrainingManager; // 0x70
	private GameObject managerModelContainer; // 0x78
	private GameObject managerScreen; // 0x80
	private GameObject managerContainer; // 0x88
	private GameObject traitsContainer; // 0x90
	private GameObject suitTrait; // 0x98
	private GameObject tacticalTrait; // 0xA0
	private GameObject trainingTrait; // 0xA8
	private GameObject levelInfoTopBar; // 0xB0
	private Sprite traitLevelFull; // 0xB8
	private Sprite traitLevelEmpty; // 0xC0
	private bool initialised; // 0xC8
	private bool managerChanged; // 0xC9

	// Methods

	// RVA: 0x162BB7C Offset: 0x162BB7C VA: 0x162BB7C
	private void Awake() { }

	// RVA: 0x162BBD0 Offset: 0x162BBD0 VA: 0x162BBD0
	private void Start() { }

	// RVA: 0x162C770 Offset: 0x162C770 VA: 0x162C770
	private void OnEnable() { }

	// RVA: 0x1628F24 Offset: 0x1628F24 VA: 0x1628F24
	public void ResetScreen() { }

	// RVA: 0x162C5DC Offset: 0x162C5DC VA: 0x162C5DC
	private void InitTranslations() { }

	// RVA: 0x162DE1C Offset: 0x162DE1C VA: 0x162DE1C
	public void UpdateManagerName() { }

	// RVA: 0x162BE94 Offset: 0x162BE94 VA: 0x162BE94
	private void InitManagerScreen() { }

	// RVA: 0x162C8A8 Offset: 0x162C8A8 VA: 0x162C8A8
	private void UpdateManagerScreen() { }

	// RVA: 0x162CC9C Offset: 0x162CC9C VA: 0x162CC9C
	private void DrawTraitLists() { }

	// RVA: 0x162DEF0 Offset: 0x162DEF0 VA: 0x162DEF0
	private void FillTraitLevel(bool traitObtained, int level, GameObject traitObject) { }

	// RVA: 0x162E0D0 Offset: 0x162E0D0 VA: 0x162E0D0
	private void ShowConfirmUpgradePanel(ManagerTrait trait, GameObject traitGameObject) { }

	// RVA: 0x162E2B0 Offset: 0x162E2B0 VA: 0x162E2B0
	private void PurchaseTrait(ManagerTrait trait, GameObject traitGameObject) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F418 Offset: 0xE5F418 VA: 0xE5F418
	// RVA: 0x162C55C Offset: 0x162C55C VA: 0x162C55C
	private IEnumerator InitManagerModel(float time) { }

	// RVA: 0x162EA18 Offset: 0x162EA18 VA: 0x162EA18
	public void CloseOpenTraitBox(Animator traitAnim) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F47C Offset: 0xE5F47C VA: 0xE5F47C
	// RVA: 0x162C838 Offset: 0x162C838 VA: 0x162C838
	private IEnumerator ReSetAnimators() { }

	// RVA: 0x162EB80 Offset: 0x162EB80 VA: 0x162EB80
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F4E0 Offset: 0xE5F4E0 VA: 0xE5F4E0
	// RVA: 0x162EBF0 Offset: 0x162EBF0 VA: 0x162EBF0
	private void <InitManagerScreen>b__31_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F4F0 Offset: 0xE5F4F0 VA: 0xE5F4F0
	// RVA: 0x162ECF8 Offset: 0x162ECF8 VA: 0x162ECF8
	private void <InitManagerScreen>b__31_1() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BAE8 Offset: 0xE3BAE8 VA: 0xE3BAE8
