// namespace: (global)
// kind: class
// source: dump.cs lines 516825-516980

public class UserProfileCreateModal : MonoBehaviour // TypeDefIndex: 10115
{
	// Fields
	private GameObject suitManagerPanel; // 0x18
	private GameObject tacticalManagerPanel; // 0x20
	private GameObject trainingManagerPanel; // 0x28
	private Button suitManagerSelectBtn; // 0x30
	private Button tacticalManagerSelectBtn; // 0x38
	private Button trainingManagerSelectBtn; // 0x40
	private Text suitManagerInfoText; // 0x48
	private Text suitManagerDescription; // 0x50
	private Text tacticalManagerInfoText; // 0x58
	private Text tacticalManagerDescription; // 0x60
	private Text trainingManagerInfoText; // 0x68
	private Text trainingManagerDescription; // 0x70
	private Text enterNameText; // 0x78
	private InputField usernameInputField; // 0x80
	private Text welcomeMsg; // 0x88
	private Button confirmManagerBtn; // 0x90
	private GameObject infoPanel; // 0x98
	private Button closeBtn; // 0xA0
	private DateOfBirthPicker dateOfBirthPicker; // 0xA8
	private ManagerType selectedManagerType; // 0xB0
	public static bool StartOfGame; // 0x0
	private bool initComplete; // 0xB4
	public Animator bottomPanel; // 0xB8
	public GameObject ManagersOffice; // 0xC0
	public GameObject spawnedOffice; // 0xC8
	private Animator trainingManageranim; // 0xD0
	private Animator suitManageranim; // 0xD8
	private Animator suitManagerPhoneAnim; // 0xE0
	private Animator tacticalMangeranim; // 0xE8
	private Animator trainingMnagerBallAnim; // 0xF0
	private Collider suitCol; // 0xF8
	private Collider trainingCol; // 0x100
	private Collider tacticsCol; // 0x108
	private Camera officeCamera; // 0x110
	private Camera gameCamera; // 0x118
	private GameObject SplashLoadingScreen; // 0x120
	private bool managerTraitsDisplay; // 0x128
	public static UserProfileCreateModal Instance; // 0x8

	// Methods

	// RVA: 0x162F680 Offset: 0x162F680 VA: 0x162F680
	public void Awake() { }

	// RVA: 0x162F7D4 Offset: 0x162F7D4 VA: 0x162F7D4
	private void Update() { }

	// RVA: 0x162FCDC Offset: 0x162FCDC VA: 0x162FCDC
	private void TurnManagersCollidersOn(UserProfileCreateModal.ManagerSelection managerSelection) { }

	// RVA: 0x162FD78 Offset: 0x162FD78 VA: 0x162FD78
	private void TurnManagersCollidersOff(UserProfileCreateModal.ManagerSelection managerSelection) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C0C8 Offset: 0xE5C0C8 VA: 0xE5C0C8
	// RVA: 0x162FB1C Offset: 0x162FB1C VA: 0x162FB1C
	public IEnumerator StartPickSuitManager() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C12C Offset: 0xE5C12C VA: 0xE5C12C
	// RVA: 0x162FA3C Offset: 0x162FA3C VA: 0x162FA3C
	public IEnumerator StartPickTrainingManager() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C190 Offset: 0xE5C190 VA: 0xE5C190
	// RVA: 0x162FAAC Offset: 0x162FAAC VA: 0x162FAAC
	public IEnumerator StartPickTacticalManager() { }

	// RVA: 0x162FE14 Offset: 0x162FE14 VA: 0x162FE14
	public void SuitCameraZoomOut() { }

	// RVA: 0x162FF8C Offset: 0x162FF8C VA: 0x162FF8C
	public void TrainingCameraZoomOut() { }

	// RVA: 0x1630084 Offset: 0x1630084 VA: 0x1630084
	public void TacticalCameraZoomOut() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C1F4 Offset: 0xE5C1F4 VA: 0xE5C1F4
	// RVA: 0x162FF0C Offset: 0x162FF0C VA: 0x162FF0C
	private IEnumerator WaitTime(UserProfileCreateModal.ManagerSelection managerSelection) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C258 Offset: 0xE5C258 VA: 0xE5C258
	// RVA: 0x1630168 Offset: 0x1630168 VA: 0x1630168
	public IEnumerator HideSplashScreen() { }

	// RVA: 0x16301D8 Offset: 0x16301D8 VA: 0x16301D8
	private void SetUpRoom() { }

	// RVA: 0x163060C Offset: 0x163060C VA: 0x163060C
	private void OnEnable() { }

	// RVA: 0x16306B8 Offset: 0x16306B8 VA: 0x16306B8
	private void InitReferences() { }

	// RVA: 0x1630CF4 Offset: 0x1630CF4 VA: 0x1630CF4
	private void SetupModal() { }

	// RVA: 0x1630B30 Offset: 0x1630B30 VA: 0x1630B30
	private void AddOnClicks() { }

	// RVA: 0x1631CD8 Offset: 0x1631CD8 VA: 0x1631CD8
	private void SelectSuitManager() { }

	// RVA: 0x1631E60 Offset: 0x1631E60 VA: 0x1631E60
	private void SelectTacticalManager() { }

	// RVA: 0x1631F04 Offset: 0x1631F04 VA: 0x1631F04
	private void SelectTrainingManager() { }

	// RVA: 0x1631FA8 Offset: 0x1631FA8 VA: 0x1631FA8
	public void MovePanelRight() { }

	// RVA: 0x1632098 Offset: 0x1632098 VA: 0x1632098
	private bool IsNameAllowed() { }

	// RVA: 0x162FB8C Offset: 0x162FB8C VA: 0x162FB8C
	private void SetManagerArrowsActive() { }

	// RVA: 0x1631C70 Offset: 0x1631C70 VA: 0x1631C70
	private void ToggleManagerSelectBtns(bool enable) { }

	// RVA: 0x1630E64 Offset: 0x1630E64 VA: 0x1630E64
	private void Translations() { }

	// RVA: 0x1631D78 Offset: 0x1631D78 VA: 0x1631D78
	public void ConfirmManagerOnClick() { }

	// RVA: 0x1632190 Offset: 0x1632190 VA: 0x1632190
	private void StartGameConfirm() { }

	// RVA: 0x1632364 Offset: 0x1632364 VA: 0x1632364
	public void UpdateProfileConfirm() { }

	// RVA: 0x163247C Offset: 0x163247C VA: 0x163247C
	public void CreateNewManagerProfile() { }

	// RVA: 0x16325F4 Offset: 0x16325F4 VA: 0x16325F4
	public void .ctor() { }

	// RVA: 0x16325FC Offset: 0x16325FC VA: 0x16325FC
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C2BC Offset: 0xE5C2BC VA: 0xE5C2BC
	// RVA: 0x1632650 Offset: 0x1632650 VA: 0x1632650
	private void <AddOnClicks>b__55_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C2CC Offset: 0xE5C2CC VA: 0xE5C2CC
	// RVA: 0x1632654 Offset: 0x1632654 VA: 0x1632654
	private void <AddOnClicks>b__55_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C2DC Offset: 0xE5C2DC VA: 0xE5C2DC
	// RVA: 0x1632658 Offset: 0x1632658 VA: 0x1632658
	private void <AddOnClicks>b__55_2() { }
}

// Namespace: 
