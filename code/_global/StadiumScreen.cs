// namespace: (global)
// kind: class
// source: dump.cs lines 534052-534204

public class StadiumScreen : FacilitiesTechTree // TypeDefIndex: 10497
{
	// Fields
	public static short UnmanagedClubID; // 0x0
	public Camera StadiumCamera; // 0x60
	public int CurrentStand; // 0x68
	public int NextStand; // 0x6C
	private int StandLevelImprovement; // 0x70
	private Vector3 startRot; // 0x74
	private Vector3 moveRot; // 0x80
	private float cameraLerp; // 0x8C
	private float moveTime; // 0x90
	private bool cameraMoving; // 0x94
	private int maxLevel; // 0x98
	private int capacityDifference; // 0x9C
	private int ticketPrice; // 0xA0
	private int fanbase; // 0xA4

	// Methods

	// RVA: 0x141A5D8 Offset: 0x141A5D8 VA: 0x141A5D8
	public void Update() { }

	// RVA: 0x141B2C8 Offset: 0x141B2C8 VA: 0x141B2C8
	public void drawStadiumScreen(bool comingFromUpgrade = False) { }

	// RVA: 0x141B8BC Offset: 0x141B8BC VA: 0x141B8BC
	private void ResetFacilityGroups() { }

	// RVA: 0x141BD00 Offset: 0x141BD00 VA: 0x141BD00
	public void drawStadiumScreenUnmanaged(short clubID) { }

	// RVA: 0x141BE80 Offset: 0x141BE80 VA: 0x141BE80
	public static int GetClubZoneBlobs() { }

	// RVA: 0x141C044 Offset: 0x141C044 VA: 0x141C044
	private void MoveStandLeft() { }

	// RVA: 0x141D968 Offset: 0x141D968 VA: 0x141D968
	private void MoveStandRight() { }

	// RVA: 0x141C5D0 Offset: 0x141C5D0 VA: 0x141C5D0
	private Vector3 GetNewRotation(int direction) { }

	// RVA: 0x141A738 Offset: 0x141A738 VA: 0x141A738
	private void SetCurrentStandLevel() { }

	// RVA: 0x141DA10 Offset: 0x141DA10 VA: 0x141DA10
	private void IncreaseStandLevel() { }

	// RVA: 0x141DAFC Offset: 0x141DAFC VA: 0x141DAFC
	private void DecreaseStandLevel() { }

	// RVA: 0x141DB50 Offset: 0x141DB50 VA: 0x141DB50
	private bool CanDecreaseStandLevel() { }

	// RVA: 0x141B02C Offset: 0x141B02C VA: 0x141B02C
	private void ToggleArrowButtons() { }

	// RVA: 0x141DD7C Offset: 0x141DD7C VA: 0x141DD7C
	private bool AtMinLevel() { }

	// RVA: 0x141DCC8 Offset: 0x141DCC8 VA: 0x141DCC8
	private bool FullyUpgraded() { }

	// RVA: 0x141DE9C Offset: 0x141DE9C VA: 0x141DE9C
	private bool AtMaxLevel() { }

	// RVA: 0x141DEB4 Offset: 0x141DEB4 VA: 0x141DEB4
	public double GetStandCost(StadiumPiece stadiumPiece, int level, int capacityDif) { }

	// RVA: 0x141C690 Offset: 0x141C690 VA: 0x141C690
	private void UpdateStandPanel(int stand) { }

	// RVA: 0x141EC8C Offset: 0x141EC8C VA: 0x141EC8C
	public void ToggleButtonsInteractable(bool interactable) { }

	// RVA: 0x141EC44 Offset: 0x141EC44 VA: 0x141EC44
	private bool PieceIsUpgradable(StadiumPiece piece, int levelToDraw) { }

	// RVA: 0x141E044 Offset: 0x141E044 VA: 0x141E044
	private void DrawConstructionPanel() { }

	// RVA: 0x1410754 Offset: 0x1410754 VA: 0x1410754
	public static StadiumPiece GetUnderConstructionPiece() { }

	// RVA: 0x141E9FC Offset: 0x141E9FC VA: 0x141E9FC
	public static int GetNewFanbase(short clubid, int newStadiumSize) { }

	// RVA: 0x14128B4 Offset: 0x14128B4 VA: 0x14128B4
	public static int GetMaxFanbase() { }

	// RVA: 0x141ED60 Offset: 0x141ED60 VA: 0x141ED60
	private void UpgradePiece(double standCost) { }

	// RVA: 0x141F110 Offset: 0x141F110 VA: 0x141F110
	private void TrackUpgrade(StadiumPiece stadiumPiece) { }

	// RVA: 0x141A914 Offset: 0x141A914 VA: 0x141A914
	private void ShowPrefabForStand() { }

	// RVA: 0x141F390 Offset: 0x141F390 VA: 0x141F390
	private void SetStandUnderConstruction(string path) { }

	// RVA: 0x141F4E4 Offset: 0x141F4E4 VA: 0x141F4E4
	private void DisableAllStandsExceptLevel(string parentPath, int level) { }

	// RVA: 0x141F320 Offset: 0x141F320 VA: 0x141F320
	private string GetParentPathForStand(StadiumPiece stadiumPiece) { }

	// RVA: 0x141C0E8 Offset: 0x141C0E8 VA: 0x141C0E8
	public void ResetPreviousStandPrefab() { }

	// RVA: 0x141F8B0 Offset: 0x141F8B0 VA: 0x141F8B0
	public void FinishNowStadiumUpgrade(int cost) { }

	// RVA: 0x141FC9C Offset: 0x141FC9C VA: 0x141FC9C
	public void FinishNowStadiumUpgradeCallback(UnityWebRequest response) { }

	// RVA: 0x141FB0C Offset: 0x141FB0C VA: 0x141FB0C
	private void ShowNotEnoughCredits() { }

	// RVA: 0x1420158 Offset: 0x1420158 VA: 0x1420158
	public void UpdateFinishedStand() { }

	// RVA: 0x14207DC Offset: 0x14207DC VA: 0x14207DC
	private void ShowConfirmPanel(double standCost) { }

	// RVA: 0x1420C38 Offset: 0x1420C38 VA: 0x1420C38
	public void .ctor() { }

	// RVA: 0x1420C50 Offset: 0x1420C50 VA: 0x1420C50
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FA9C Offset: 0xE5FA9C VA: 0xE5FA9C
	// RVA: 0x1420CA4 Offset: 0x1420CA4 VA: 0x1420CA4
	private void <drawStadiumScreen>b__15_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FAAC Offset: 0xE5FAAC VA: 0xE5FAAC
	// RVA: 0x1420CA8 Offset: 0x1420CA8 VA: 0x1420CA8
	private void <drawStadiumScreen>b__15_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FABC Offset: 0xE5FABC VA: 0xE5FABC
	// RVA: 0x1420CAC Offset: 0x1420CAC VA: 0x1420CAC
	private void <drawStadiumScreen>b__15_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FACC Offset: 0xE5FACC VA: 0xE5FACC
	// RVA: 0x1420CB0 Offset: 0x1420CB0 VA: 0x1420CB0
	private void <drawStadiumScreen>b__15_3() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BE68 Offset: 0xE3BE68 VA: 0xE3BE68
