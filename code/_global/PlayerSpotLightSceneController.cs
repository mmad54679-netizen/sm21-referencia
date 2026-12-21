// namespace: (global)
// kind: class
// source: dump.cs lines 458998-459081

public class PlayerSpotLightSceneController : MonoBehaviour // TypeDefIndex: 8866
{
	// Fields
	public static PlayerSpotLightSceneController Instance; // 0x0
	private bool isMysteryBoughtCard; // 0x18
	private int playerCardID; // 0x1C
	private GameObject PlayerSpotLightEndScreen; // 0x20
	private Button animationSkipperButton; // 0x28
	private List<GameObject> objectsToReactivate; // 0x30
	private const float IPHONE_X_WIDTH = 2160;

	// Methods

	// RVA: 0x13F28FC Offset: 0x13F28FC VA: 0x13F28FC
	private void Awake() { }

	// RVA: 0x13F29DC Offset: 0x13F29DC VA: 0x13F29DC
	private void InstantlyGoToEndScreen() { }

	// RVA: 0x13F2AA4 Offset: 0x13F2AA4 VA: 0x13F2AA4
	private void SetUpSpotLightScene() { }

	// RVA: 0x13F2DE8 Offset: 0x13F2DE8 VA: 0x13F2DE8
	private void SetUpEndGameScreen() { }

	// RVA: 0x13F36FC Offset: 0x13F36FC VA: 0x13F36FC
	private void CreateCanvasBlockerForCard() { }

	// RVA: 0x13F35DC Offset: 0x13F35DC VA: 0x13F35DC
	private void ToggleLoadingScreen(bool enable) { }

	// RVA: 0x13F3A1C Offset: 0x13F3A1C VA: 0x13F3A1C
	public void LoadToPlayerSpotLightScene() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D5F8 Offset: 0xE4D5F8 VA: 0xE4D5F8
	// RVA: 0x13F3A48 Offset: 0x13F3A48 VA: 0x13F3A48
	private IEnumerator LoadToPlayerSpotLightSceneCoRun() { }

	// RVA: 0x13F3AE4 Offset: 0x13F3AE4 VA: 0x13F3AE4
	public void LoadBackToMainScene() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D65C Offset: 0xE4D65C VA: 0xE4D65C
	// RVA: 0x13F3B10 Offset: 0x13F3B10 VA: 0x13F3B10
	private IEnumerator LoadBackToMainSceneCoRun() { }

	// RVA: 0x13F3BAC Offset: 0x13F3BAC VA: 0x13F3BAC
	private void DisableOtherSceneContents() { }

	// RVA: 0x13F3D28 Offset: 0x13F3D28 VA: 0x13F3D28
	private void RenableOtherSceneContents() { }

	// RVA: 0x13E8F80 Offset: 0x13E8F80 VA: 0x13E8F80
	public void SignPlayer(int playerID, short clubID, PlayerSpotLightSceneController.PlayerSignType signType, GameObject oldSceneCamera, GameObject oldSceneEventSystem, bool discount = False) { }

	// RVA: 0x13F4084 Offset: 0x13F4084 VA: 0x13F4084
	public void SignPlayerCallback(UnityWebRequest response) { }

	// RVA: 0x13F3EF4 Offset: 0x13F3EF4 VA: 0x13F3EF4
	protected void ShowNotEnoughCreditsModal() { }

	// RVA: 0x13F31D8 Offset: 0x13F31D8 VA: 0x13F31D8
	public void SetupUI() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D6C0 Offset: 0xE4D6C0 VA: 0xE4D6C0
	// RVA: 0x13F4C14 Offset: 0x13F4C14 VA: 0x13F4C14
	private IEnumerator PollForSaveError() { }

	// RVA: 0x13F4CB0 Offset: 0x13F4CB0 VA: 0x13F4CB0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D724 Offset: 0xE4D724 VA: 0xE4D724
	// RVA: 0x13F4D20 Offset: 0x13F4D20 VA: 0x13F4D20
	private void <SetUpSpotLightScene>b__9_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D734 Offset: 0xE4D734 VA: 0xE4D734
	// RVA: 0x13F4D24 Offset: 0x13F4D24 VA: 0x13F4D24
	private void <SetUpEndGameScreen>b__10_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4D744 Offset: 0xE4D744 VA: 0xE4D744
	// RVA: 0x13F4D50 Offset: 0x13F4D50 VA: 0x13F4D50
	private void <SetUpEndGameScreen>b__10_1() { }
}

// Namespace: 
