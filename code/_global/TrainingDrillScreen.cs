// namespace: (global)
// kind: class
// source: dump.cs lines 535006-535181

public class TrainingDrillScreen : MonoBehaviour // TypeDefIndex: 10513
{
	// Fields
	[SerializeField] // RVA: 0xE478E0 Offset: 0xE478E0 VA: 0xE478E0
	public List<GameObject> slotsAnims; // 0x18
	public GameObject basicTrainingObj; // 0x20
	public GameObject DrillUnlockedPrefab; // 0x28
	private int CurrentSlot; // 0x30
	private Dictionary<int, Sprite> sprites; // 0x38
	private int LockedLevelCount; // 0x40
	private int LockedTraitCount; // 0x44
	public int ManagerTraitLevel; // 0x48
	public Sprite starFull; // 0x50
	private bool NeedsReset; // 0x58
	private bool AddedManagerTrait; // 0x59

	// Methods

	// RVA: 0x13AE42C Offset: 0x13AE42C VA: 0x13AE42C
	public void InitScreen() { }

	// RVA: 0x13B0BD8 Offset: 0x13B0BD8 VA: 0x13B0BD8
	public void DrawScreen() { }

	// RVA: 0x13AE67C Offset: 0x13AE67C VA: 0x13AE67C
	private void CheckManagerTraitSlot() { }

	// RVA: 0x13B0AAC Offset: 0x13B0AAC VA: 0x13B0AAC
	private void InitManagerSlotIfUnlocked() { }

	// RVA: 0x13AE918 Offset: 0x13AE918 VA: 0x13AE918
	private void DrawSetDrills() { }

	// RVA: 0x13B3C1C Offset: 0x13B3C1C VA: 0x13B3C1C
	private bool AtCap() { }

	// RVA: 0x13B3CA8 Offset: 0x13B3CA8 VA: 0x13B3CA8
	public static bool HasDrillBeenSelected() { }

	// RVA: 0x13B3DD8 Offset: 0x13B3DD8 VA: 0x13B3DD8
	private int GetCurrentSlot() { }

	// RVA: 0x13B0A30 Offset: 0x13B0A30 VA: 0x13B0A30
	public void UpdateCurrentLevelTopBar() { }

	// RVA: 0x13B15D4 Offset: 0x13B15D4 VA: 0x13B15D4
	private void UpdateDrillLevels() { }

	// RVA: 0x13B13A8 Offset: 0x13B13A8 VA: 0x13B13A8
	private void UpdateDrillSlots() { }

	// RVA: 0x13AEA3C Offset: 0x13AEA3C VA: 0x13AEA3C
	private void SetDrillButtons() { }

	// RVA: 0x13AF120 Offset: 0x13AF120 VA: 0x13AF120
	private void DrawDrillInfo() { }

	// RVA: 0x13B3EDC Offset: 0x13B3EDC VA: 0x13B3EDC
	public void FillLevel(GameObject container, int level) { }

	// RVA: 0x13B4488 Offset: 0x13B4488 VA: 0x13B4488
	private void ProcessDrillClick(Training.TrainingSession session) { }

	// RVA: 0x13B4760 Offset: 0x13B4760 VA: 0x13B4760
	private void FillSlot(Training.TrainingSession session) { }

	// RVA: 0x13B4088 Offset: 0x13B4088 VA: 0x13B4088
	private void SetSlotAvailable(GameObject slot, bool remove = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5FF8C Offset: 0xE5FF8C VA: 0xE5FF8C
	// RVA: 0x13B4CDC Offset: 0x13B4CDC VA: 0x13B4CDC
	public IEnumerator ProcessTraining() { }

	// RVA: 0x13B4D4C Offset: 0x13B4D4C VA: 0x13B4D4C
	private void LogFirebaseEvents() { }

	// RVA: 0x13B4F74 Offset: 0x13B4F74 VA: 0x13B4F74
	private string GetDrillAnalyticName(Training.TrainingSession type) { }

	// RVA: 0x13B277C Offset: 0x13B277C VA: 0x13B277C
	private void ResetDrillSlotAnimations() { }

	// RVA: 0x13B2BCC Offset: 0x13B2BCC VA: 0x13B2BCC
	private void SetDrillsActiveIdle() { }

	// RVA: 0x13B17F4 Offset: 0x13B17F4 VA: 0x13B17F4
	private void SetNextTrainingText() { }

	// RVA: 0x13B1D80 Offset: 0x13B1D80 VA: 0x13B1D80
	private void SetTrainingButtons() { }

	// RVA: 0x13B3310 Offset: 0x13B3310 VA: 0x13B3310
	private void DrawUnlockedDrill(int index, Training.TrainingSession sessionType) { }

	// RVA: 0x13B3FE0 Offset: 0x13B3FE0 VA: 0x13B3FE0
	private GameObject GetSlotContainer(int index) { }

	// RVA: 0x13B03C0 Offset: 0x13B03C0 VA: 0x13B03C0
	private void InitIncreases() { }

	// RVA: 0x13B07A8 Offset: 0x13B07A8 VA: 0x13B07A8
	private void InitTrainingButton() { }

	// RVA: 0x13B4FE4 Offset: 0x13B4FE4 VA: 0x13B4FE4
	public void HandleCreditButtonClick() { }

	// RVA: 0x13B5498 Offset: 0x13B5498 VA: 0x13B5498
	public void PurchaseTrainingForCreditCallback(UnityWebRequest response) { }

	// RVA: 0x13B5A18 Offset: 0x13B5A18 VA: 0x13B5A18
	public void HandleRewardButtonClick() { }

	// RVA: 0x13B0D38 Offset: 0x13B0D38 VA: 0x13B0D38
	private void UpdateIncreases() { }

	// RVA: 0x13AE760 Offset: 0x13AE760 VA: 0x13AE760
	private void PopulateSprites() { }

	// RVA: 0x13B3980 Offset: 0x13B3980 VA: 0x13B3980
	private void DrawLockedDrill(int index) { }

	// RVA: 0x13B2178 Offset: 0x13B2178 VA: 0x13B2178
	private void DrawManagerTraitSession() { }

	// RVA: 0x13B2F1C Offset: 0x13B2F1C VA: 0x13B2F1C
	private void FillManagerTraitSlot(Training.TrainingSession session) { }

	// RVA: 0x13B5AB0 Offset: 0x13B5AB0 VA: 0x13B5AB0
	private void SetManagerSlotAvailable() { }

	// RVA: 0x13B5C94 Offset: 0x13B5C94 VA: 0x13B5C94
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FFF0 Offset: 0xE5FFF0 VA: 0xE5FFF0
	// RVA: 0x13B5D2C Offset: 0x13B5D2C VA: 0x13B5D2C
	private void <SetDrillButtons>b__22_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60000 Offset: 0xE60000 VA: 0xE60000
	// RVA: 0x13B5D34 Offset: 0x13B5D34 VA: 0x13B5D34
	private void <SetDrillButtons>b__22_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60010 Offset: 0xE60010 VA: 0xE60010
	// RVA: 0x13B5D3C Offset: 0x13B5D3C VA: 0x13B5D3C
	private void <SetDrillButtons>b__22_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60020 Offset: 0xE60020 VA: 0xE60020
	// RVA: 0x13B5D44 Offset: 0x13B5D44 VA: 0x13B5D44
	private void <SetDrillButtons>b__22_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60030 Offset: 0xE60030 VA: 0xE60030
	// RVA: 0x13B5D4C Offset: 0x13B5D4C VA: 0x13B5D4C
	private void <SetDrillButtons>b__22_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60040 Offset: 0xE60040 VA: 0xE60040
	// RVA: 0x13B5D54 Offset: 0x13B5D54 VA: 0x13B5D54
	private void <SetDrillButtons>b__22_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60050 Offset: 0xE60050 VA: 0xE60050
	// RVA: 0x13B5D5C Offset: 0x13B5D5C VA: 0x13B5D5C
	private void <InitTrainingButton>b__38_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60060 Offset: 0xE60060 VA: 0xE60060
	// RVA: 0x13B5DFC Offset: 0x13B5DFC VA: 0x13B5DFC
	private void <InitTrainingButton>b__38_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60070 Offset: 0xE60070 VA: 0xE60070
	// RVA: 0x13B5E00 Offset: 0x13B5E00 VA: 0x13B5E00
	private void <InitTrainingButton>b__38_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60080 Offset: 0xE60080 VA: 0xE60080
	// RVA: 0x13B5E04 Offset: 0x13B5E04 VA: 0x13B5E04
	private void <FillManagerTraitSlot>b__46_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BEF8 Offset: 0xE3BEF8 VA: 0xE3BEF8
