// namespace: (global)
// kind: class
// source: dump.cs lines 537054-537139

public class ServerRequestController : MonoBehaviour // TypeDefIndex: 10562
{
	// Fields
	public int requestAttempts; // 0x18
	private Button retryButton; // 0x20
	private Text errorReasonText; // 0x28
	private GameObject loginErrorModal; // 0x30
	private GameObject LoginWarningModal; // 0x38
	public GameObject loadSpinner; // 0x40
	private GameObject loadingPanel; // 0x48
	private GameObject UpdateModal; // 0x50
	private GameObject errorPanel; // 0x58
	private GameObject saveModal; // 0x60
	private GameObject reloadModal; // 0x68
	private Toast toastRef; // 0x70
	public static ServerRequestController Instance; // 0x0

	// Methods

	// RVA: 0x1217D4C Offset: 0x1217D4C VA: 0x1217D4C
	public void Awake() { }

	// RVA: 0x1217E6C Offset: 0x1217E6C VA: 0x1217E6C
	public void Start() { }

	// RVA: 0x12181D4 Offset: 0x12181D4 VA: 0x12181D4
	public void UpdateButton(bool forceLoadingScreen, UnityAction retryMethod) { }

	// RVA: 0x12182D4 Offset: 0x12182D4 VA: 0x12182D4
	public void SetLoadingingScreenActive(bool active) { }

	// RVA: 0x12182F4 Offset: 0x12182F4 VA: 0x12182F4
	public Toast GetToast() { }

	// RVA: 0x12183B4 Offset: 0x12183B4 VA: 0x12183B4
	public void SetErrorPanelActive(bool active) { }

	// RVA: 0x12183D4 Offset: 0x12183D4 VA: 0x12183D4
	public void ShowReloadGame() { }

	// RVA: 0x1218690 Offset: 0x1218690 VA: 0x1218690
	public void ShowRetryError(string error, bool forceLoadingScreen, UnityAction retryMethod) { }

	[IteratorStateMachineAttribute] // RVA: 0xE604C0 Offset: 0xE604C0 VA: 0xE604C0
	// RVA: 0x1218A80 Offset: 0x1218A80 VA: 0x1218A80
	private IEnumerator CountDownShowRetryButton() { }

	// RVA: 0x1218B1C Offset: 0x1218B1C VA: 0x1218B1C
	public void ResetHideLoadingPanel() { }

	// RVA: 0x1218B68 Offset: 0x1218B68 VA: 0x1218B68
	public void ShowSaveModal(bool isRetrySave, bool isProblem = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60524 Offset: 0xE60524 VA: 0xE60524
	// RVA: 0x1219344 Offset: 0x1219344 VA: 0x1219344
	private IEnumerator ShowSavingPanel(bool isProblem) { }

	// RVA: 0x12193F4 Offset: 0x12193F4 VA: 0x12193F4
	private string GetBuildTargetString() { }

	[IteratorStateMachineAttribute] // RVA: 0xE60588 Offset: 0xE60588 VA: 0xE60588
	// RVA: 0x12194B8 Offset: 0x12194B8 VA: 0x12194B8
	public IEnumerator ShowLoginErrorHandlerModalDelayed(AuthError error, Credential credential, bool RequireReset = False) { }

	// RVA: 0x1219580 Offset: 0x1219580 VA: 0x1219580
	private void CleanLoginModal(GameObject modal) { }

	// RVA: 0x1219834 Offset: 0x1219834 VA: 0x1219834
	private void LoginErrorHandlerCustomisationDependingError(AuthError error, GameObject modal, Credential credential, bool RequiresReset = False) { }

	// RVA: 0x121A224 Offset: 0x121A224 VA: 0x121A224
	public void LoginWarningModalShow(Credential credential, bool RequiresReset = False) { }

	// RVA: 0x121A8CC Offset: 0x121A8CC VA: 0x121A8CC
	public void showUpdateModal() { }

	// RVA: 0x121AC80 Offset: 0x121AC80 VA: 0x121AC80
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE605EC Offset: 0xE605EC VA: 0xE605EC
	// RVA: 0x121AC88 Offset: 0x121AC88 VA: 0x121AC88
	private void <ShowRetryError>b__20_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C148 Offset: 0xE3C148 VA: 0xE3C148
