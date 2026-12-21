// namespace: (global)
// kind: class
// source: dump.cs lines 535528-535715

public class TrainingScreen : FacilitiesTechTree // TypeDefIndex: 10522
{
	// Fields
	private const int ATTACKING_DRILL = 0;
	private const int DEFENDING_DRILL = 1;
	private const int PHYSICAL_DRILL = 2;
	public GameObject trainingScreen; // 0x60
	public static Color32 attackingDrillColour; // 0x0
	public static Color32 defendingDrillColour; // 0x4
	public static Color32 physicalDrillColour; // 0x8
	private int currentSel; // 0x68
	private bool hasDrawnProgess; // 0x6C
	private List<float[]> increases; // 0x70
	private float[] playerIncrease; // 0x78
	private int[] techAttr; // 0x80
	private int[] physAttr; // 0x88
	private int[] mentAttr; // 0x90
	private float sum; // 0x98
	private List<int> trainedAttributes; // 0xA0
	private PlayerAttributes playerAttributesFuture; // 0xA8
	private PlayerAttributes playerAttributesCurrent; // 0xB0
	private AttrOpts opts; // 0xB8
	private PlayerSquad players; // 0xC0
	private Dictionary<int, int> blobs; // 0xC8
	public Sprite training_low; // 0xD0
	public Sprite training_mid; // 0xD8
	public Sprite training_high; // 0xE0

	// Methods

	// RVA: 0x16404C4 Offset: 0x16404C4 VA: 0x16404C4
	public void drawTrainingScreen() { }

	// RVA: 0x164105C Offset: 0x164105C VA: 0x164105C
	public void SwitchContainer(bool drills) { }

	// RVA: 0x1645150 Offset: 0x1645150 VA: 0x1645150
	public void SwitchScreensFromInbox() { }

	// RVA: 0x16452A8 Offset: 0x16452A8 VA: 0x16452A8
	public void switchScreens(int forceScreen = 0) { }

	// RVA: 0x1645694 Offset: 0x1645694 VA: 0x1645694
	public void UpdateTrainingScreen() { }

	// RVA: 0x1645A50 Offset: 0x1645A50 VA: 0x1645A50
	public void UpdateDrills() { }

	// RVA: 0x1641668 Offset: 0x1641668 VA: 0x1641668
	public void DrawProgress() { }

	// RVA: 0x16437CC Offset: 0x16437CC VA: 0x16437CC
	public void UpdateProgress() { }

	// RVA: 0x164090C Offset: 0x164090C VA: 0x164090C
	public void DrawDrills(int index) { }

	// RVA: 0x1645E6C Offset: 0x1645E6C VA: 0x1645E6C
	public void SetMatchDayFitnessInjury(int day) { }

	// RVA: 0x1645C88 Offset: 0x1645C88 VA: 0x1645C88
	public Sprite GetIntensitySprite(int intensity) { }

	// RVA: 0x1645F58 Offset: 0x1645F58 VA: 0x1645F58
	public string GetIntensityString(int intensity) { }

	// RVA: 0x1646020 Offset: 0x1646020 VA: 0x1646020
	public void UpdateDrillModal(GameObject modal, int intensity, int time, int day) { }

	// RVA: 0x164631C Offset: 0x164631C VA: 0x164631C
	public void DrawChooseDrillModal(int time, int day) { }

	// RVA: 0x1645CC0 Offset: 0x1645CC0 VA: 0x1645CC0
	public void SetDrillBtnColour(GameObject button, int drill) { }

	// RVA: 0x1646F5C Offset: 0x1646F5C VA: 0x1646F5C
	public void ShowCurrentDrill(GameObject modal, int time, int day) { }

	// RVA: 0x16479D0 Offset: 0x16479D0 VA: 0x16479D0
	private List<int> GetMatchDaysThisWeek() { }

	// RVA: 0x1647B30 Offset: 0x1647B30 VA: 0x1647B30
	private float GetTotalFitnessChange() { }

	// RVA: 0x1647BEC Offset: 0x1647BEC VA: 0x1647BEC
	private void DrawFitnessTitle() { }

	// RVA: 0x1647F14 Offset: 0x1647F14 VA: 0x1647F14
	private void ClearDrills() { }

	// RVA: 0x1647EA0 Offset: 0x1647EA0 VA: 0x1647EA0
	private Color SetTextColour(float amount) { }

	// RVA: 0x1647FAC Offset: 0x1647FAC VA: 0x1647FAC
	public void SetSelectedDrill(GameObject modal) { }

	// RVA: 0x1645A7C Offset: 0x1645A7C VA: 0x1645A7C
	public void UpdateFitnessInjuryValues(int day) { }

	// RVA: 0x163AEE0 Offset: 0x163AEE0 VA: 0x163AEE0
	public static void SetMonthProgress(GameObject bar) { }

	// RVA: 0x1648C20 Offset: 0x1648C20 VA: 0x1648C20
	public static Color32 GetDrillColour(int drillType) { }

	// RVA: 0x1642FE0 Offset: 0x1642FE0 VA: 0x1642FE0
	public void SortByPos(bool ascending) { }

	// RVA: 0x1648CF8 Offset: 0x1648CF8 VA: 0x1648CF8
	public void SortByNum(bool ascending) { }

	// RVA: 0x16494E0 Offset: 0x16494E0 VA: 0x16494E0
	public void SortByNat(bool ascending) { }

	// RVA: 0x1649CC8 Offset: 0x1649CC8 VA: 0x1649CC8
	public void SortByName(bool ascending) { }

	// RVA: 0x164A4B0 Offset: 0x164A4B0 VA: 0x164A4B0
	public void SortByRating(bool ascending) { }

	// RVA: 0x164AC98 Offset: 0x164AC98 VA: 0x164AC98
	public void SortByAge(bool ascending) { }

	// RVA: 0x164B480 Offset: 0x164B480 VA: 0x164B480
	public void SortByPhys(bool ascending) { }

	// RVA: 0x164BD50 Offset: 0x164BD50 VA: 0x164BD50
	public void SortByTech(bool ascending) { }

	// RVA: 0x164C620 Offset: 0x164C620 VA: 0x164C620
	public void SortByMent(bool ascending) { }

	// RVA: 0x164CEF0 Offset: 0x164CEF0 VA: 0x164CEF0
	public void .ctor() { }

	// RVA: 0x164CF78 Offset: 0x164CF78 VA: 0x164CF78
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60188 Offset: 0xE60188 VA: 0xE60188
	// RVA: 0x164D034 Offset: 0x164D034 VA: 0x164D034
	private void <drawTrainingScreen>b__25_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60198 Offset: 0xE60198 VA: 0xE60198
	// RVA: 0x164D03C Offset: 0x164D03C VA: 0x164D03C
	private void <drawTrainingScreen>b__25_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE601A8 Offset: 0xE601A8 VA: 0xE601A8
	// RVA: 0x164D044 Offset: 0x164D044 VA: 0x164D044
	private void <drawTrainingScreen>b__25_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE601B8 Offset: 0xE601B8 VA: 0xE601B8
	// RVA: 0x164D04C Offset: 0x164D04C VA: 0x164D04C
	private void <drawTrainingScreen>b__25_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE601C8 Offset: 0xE601C8 VA: 0xE601C8
	// RVA: 0x164D050 Offset: 0x164D050 VA: 0x164D050
	private void <SwitchContainer>b__26_0(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE601D8 Offset: 0xE601D8 VA: 0xE601D8
	// RVA: 0x164D0DC Offset: 0x164D0DC VA: 0x164D0DC
	private void <SwitchContainer>b__26_1(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE601E8 Offset: 0xE601E8 VA: 0xE601E8
	// RVA: 0x164D168 Offset: 0x164D168 VA: 0x164D168
	private void <SwitchContainer>b__26_2(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE601F8 Offset: 0xE601F8 VA: 0xE601F8
	// RVA: 0x164D1F4 Offset: 0x164D1F4 VA: 0x164D1F4
	private void <SwitchContainer>b__26_3(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60208 Offset: 0xE60208 VA: 0xE60208
	// RVA: 0x164D280 Offset: 0x164D280 VA: 0x164D280
	private void <SwitchContainer>b__26_4(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60218 Offset: 0xE60218 VA: 0xE60218
	// RVA: 0x164D30C Offset: 0x164D30C VA: 0x164D30C
	private void <SwitchContainer>b__26_5(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60228 Offset: 0xE60228 VA: 0xE60228
	// RVA: 0x164D398 Offset: 0x164D398 VA: 0x164D398
	private void <SwitchContainer>b__26_6(bool <p0>) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60238 Offset: 0xE60238 VA: 0xE60238
	// RVA: 0x164D424 Offset: 0x164D424 VA: 0x164D424
	private void <SwitchContainer>b__26_7(bool <p0>) { }
}

// Namespace: 
