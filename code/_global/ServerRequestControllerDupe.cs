// namespace: (global)
// kind: class
// source: dump.cs lines 436199-436284

public class ServerRequestControllerDupe : MonoBehaviour // TypeDefIndex: 8193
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
	public static ServerRequestControllerDupe Instance; // 0x0

	// Methods

	// RVA: 0x121C02C Offset: 0x121C02C VA: 0x121C02C
	public void Awake() { }

	// RVA: 0x121C14C Offset: 0x121C14C VA: 0x121C14C
	public void Start() { }

	// RVA: 0x121C4B4 Offset: 0x121C4B4 VA: 0x121C4B4
	public void UpdateButton(bool forceLoadingScreen, UnityAction retryMethod) { }

	// RVA: 0x121C5B4 Offset: 0x121C5B4 VA: 0x121C5B4
	public void SetLoadingingScreenActive(bool active) { }

	// RVA: 0x121C5D4 Offset: 0x121C5D4 VA: 0x121C5D4
	public Toast GetToast() { }

	// RVA: 0x121C694 Offset: 0x121C694 VA: 0x121C694
	public void SetErrorPanelActive(bool active) { }

	// RVA: 0x121C6B4 Offset: 0x121C6B4 VA: 0x121C6B4
	public void ShowReloadGame() { }

	// RVA: 0x121C970 Offset: 0x121C970 VA: 0x121C970
	public void ShowRetryError(string error, bool forceLoadingScreen, UnityAction retryMethod) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4C084 Offset: 0xE4C084 VA: 0xE4C084
	// RVA: 0x121CD60 Offset: 0x121CD60 VA: 0x121CD60
	private IEnumerator CountDownShowRetryButton() { }

	// RVA: 0x121CDFC Offset: 0x121CDFC VA: 0x121CDFC
	public void ResetHideLoadingPanel() { }

	// RVA: 0x121CE48 Offset: 0x121CE48 VA: 0x121CE48
	public void ShowSaveModal(bool isRetrySave, bool isProblem = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4C0E8 Offset: 0xE4C0E8 VA: 0xE4C0E8
	// RVA: 0x121D624 Offset: 0x121D624 VA: 0x121D624
	private IEnumerator ShowSavingPanel(bool isProblem) { }

	// RVA: 0x121D6D4 Offset: 0x121D6D4 VA: 0x121D6D4
	private string GetBuildTargetString() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4C14C Offset: 0xE4C14C VA: 0xE4C14C
	// RVA: 0x121D798 Offset: 0x121D798 VA: 0x121D798
	public IEnumerator ShowLoginErrorHandlerModalDelayed(AuthError error, Credential credential, bool RequireReset = False) { }

	// RVA: 0x121D860 Offset: 0x121D860 VA: 0x121D860
	private void CleanLoginModal(GameObject modal) { }

	// RVA: 0x121DB14 Offset: 0x121DB14 VA: 0x121DB14
	private void LoginErrorHandlerCustomisationDependingError(AuthError error, GameObject modal, Credential credential, bool RequiresReset = False) { }

	// RVA: 0x121E504 Offset: 0x121E504 VA: 0x121E504
	public void LoginWarningModalShow(Credential credential, bool RequiresReset = False) { }

	// RVA: 0x121EB44 Offset: 0x121EB44 VA: 0x121EB44
	public void showUpdateModal() { }

	// RVA: 0x121EEF8 Offset: 0x121EEF8 VA: 0x121EEF8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C1B0 Offset: 0xE4C1B0 VA: 0xE4C1B0
	// RVA: 0x121EF00 Offset: 0x121EF00 VA: 0x121EF00
	private void <ShowRetryError>b__20_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE390C8 Offset: 0xE390C8 VA: 0xE390C8
