// namespace: (global)
// kind: class
// source: dump.cs lines 533816-533915

public class SplashLoadingScreen : MonoBehaviour // TypeDefIndex: 10492
{
	// Fields
	public GameObject FirstLoadNewGamePanel; // 0x18
	public GameObject VIPBadge; // 0x20
	public GameObject VIPLightBadge; // 0x28
	public GameObject SMLogoGeneric; // 0x30
	public GameObject germanSplash; // 0x38
	public GameObject defaultSplash; // 0x40
	public Button continueBtn; // 0x48
	public Button settingsBtn; // 0x50
	public Button facebookBtn; // 0x58
	public Button twitterBtn; // 0x60
	public Button instagramBtn; // 0x68
	public Button youtubeBtn; // 0x70
	public Button moreGamesBtn; // 0x78
	public Button newsFeedBtn; // 0x80
	public Button careerModeBtn; // 0x88
	public Button challengeModeBtn; // 0x90
	public Text continueText; // 0x98
	public Text GameDate; // 0xA0
	public Text TeamName; // 0xA8
	public GameObject continuePanel; // 0xB0
	public Text DataPackDisclaimer; // 0xB8
	public Text MoreGamesText; // 0xC0
	public Text DebugModeText; // 0xC8
	public Text GameVersionText; // 0xD0
	[SpaceAttribute] // RVA: 0xE47818 Offset: 0xE47818 VA: 0xE47818
	[HeaderAttribute] // RVA: 0xE47818 Offset: 0xE47818 VA: 0xE47818
	public Button exitToDesktopBtn; // 0xD8
	public Sprite CareerMode; // 0xE0
	public Sprite ChallengeMode; // 0xE8
	public GameObject ManagerPlaceholder; // 0xF0
	public GameObject TrainingManager; // 0xF8
	public GameObject TacticalManager; // 0x100
	public GameObject SuitManager; // 0x108
	[SpaceAttribute] // RVA: 0xE47864 Offset: 0xE47864 VA: 0xE47864
	[HeaderAttribute] // RVA: 0xE47864 Offset: 0xE47864 VA: 0xE47864
	[SerializeField] // RVA: 0xE47864 Offset: 0xE47864 VA: 0xE47864
	private Button SM22trailerButton; // 0x110
	[SerializeField] // RVA: 0xE478C0 Offset: 0xE478C0 VA: 0xE478C0
	private Button SM22storeButton; // 0x118
	[SerializeField] // RVA: 0xE478D0 Offset: 0xE478D0 VA: 0xE478D0
	private GameObject SM22PromoParent; // 0x120
	private GameObject ManagerClone; // 0x128
	private bool animationPlayed; // 0x130
	public static SplashLoadingScreen instance; // 0x0

	// Methods

	// RVA: 0x1391740 Offset: 0x1391740 VA: 0x1391740
	public void TESTMODAL() { }

	// RVA: 0x1391768 Offset: 0x1391768 VA: 0x1391768
	public void Awake() { }

	// RVA: 0x1391894 Offset: 0x1391894 VA: 0x1391894
	private void DrawSocialButtons() { }

	// RVA: 0x1391D9C Offset: 0x1391D9C VA: 0x1391D9C
	private void EnableSM22Buttons() { }

	// RVA: 0x1391E28 Offset: 0x1391E28 VA: 0x1391E28
	private void EnableTrailerButton() { }

	// RVA: 0x1392038 Offset: 0x1392038 VA: 0x1392038
	private void EnablePurchaseButton() { }

	// RVA: 0x1392134 Offset: 0x1392134 VA: 0x1392134
	private bool IsPreOrderAvailableForPlatform() { }

	// RVA: 0x1392198 Offset: 0x1392198 VA: 0x1392198
	private void SetsSM22StoreButtonTitle(bool isGameReleased) { }

	// RVA: 0x139227C Offset: 0x139227C VA: 0x139227C
	private void RegisterStoreButtonDependingOnPlatform() { }

	// RVA: 0x1392384 Offset: 0x1392384 VA: 0x1392384
	public void DrawStartScreen() { }

	// RVA: 0x1393070 Offset: 0x1393070 VA: 0x1393070
	public void displayManagerWarpper() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5FA38 Offset: 0xE5FA38 VA: 0xE5FA38
	// RVA: 0x1393074 Offset: 0x1393074 VA: 0x1393074
	public IEnumerator displayManagerModel(float time) { }

	// RVA: 0x1392E74 Offset: 0x1392E74 VA: 0x1392E74
	private void specificSplashScreen() { }

	// RVA: 0x1392F90 Offset: 0x1392F90 VA: 0x1392F90
	private void DrawVIPBadge() { }

	// RVA: 0x1393120 Offset: 0x1393120 VA: 0x1393120
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BE28 Offset: 0xE3BE28 VA: 0xE3BE28
[Serializable]
