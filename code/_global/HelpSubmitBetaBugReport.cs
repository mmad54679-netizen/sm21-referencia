// namespace: (global)
// kind: class
// source: dump.cs lines 509654-509737

public class HelpSubmitBetaBugReport : MonoBehaviour // TypeDefIndex: 9898
{
	// Fields
	private Button ReportBugBtn; // 0x18
	private Button FeedbackBtn; // 0x20
	private Button ReturnSaveFileBtn; // 0x28
	private Button submitButton; // 0x30
	private Text bugInput; // 0x38
	private GameObject bottomPanel; // 0x40
	private GameObject betaMenu; // 0x48
	private GameObject scrollView; // 0x50
	private GameObject saveFileReturnContainer; // 0x58
	private HelpSubmitBetaBugReport.ReportType currentType; // 0x60
	private const int BETA_BUG_REPORT = 0;
	private const int BETA_FEEDBACK_REPORT = 1;
	private const int MIN_REPORT_LENGTH = 5;
	private bool defaultToBugReport; // 0x64
	private bool isGameHealthCheckError; // 0x65
	private string bugReportDefaultMsg; // 0x68

	// Methods

	// RVA: 0x11DC4F4 Offset: 0x11DC4F4 VA: 0x11DC4F4
	private void Start() { }

	// RVA: 0x11DCE70 Offset: 0x11DCE70 VA: 0x11DCE70
	private void Update() { }

	// RVA: 0x11DCEB4 Offset: 0x11DCEB4 VA: 0x11DCEB4
	public void DefaultToReportBug(string defaultMessage = "") { }

	// RVA: 0x11DCF60 Offset: 0x11DCF60 VA: 0x11DCF60
	public void SetIsGameHealthCheckError(bool isCheck) { }

	// RVA: 0x11DCA6C Offset: 0x11DCA6C VA: 0x11DCA6C
	private void ShowTextEntryfield(int screen) { }

	// RVA: 0x11DCF6C Offset: 0x11DCF6C VA: 0x11DCF6C
	private void ShowSaveFileReturnContainer() { }

	// RVA: 0x11DD1C0 Offset: 0x11DD1C0 VA: 0x11DD1C0
	private void ClearField() { }

	// RVA: 0x11DD26C Offset: 0x11DD26C VA: 0x11DD26C
	private void BackToMenuOptions() { }

	// RVA: 0x11DD32C Offset: 0x11DD32C VA: 0x11DD32C
	private void SubmitBug(HelpSubmitBetaBugReport.ReportType current) { }

	// RVA: 0x11DD5AC Offset: 0x11DD5AC VA: 0x11DD5AC
	public void SubmitBetaBugCallback(UnityWebRequest response) { }

	// RVA: 0x11DD80C Offset: 0x11DD80C VA: 0x11DD80C
	private void LaunchSaveSlotSelection() { }

	// RVA: 0x11DD830 Offset: 0x11DD830 VA: 0x11DD830
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B46C Offset: 0xE5B46C VA: 0xE5B46C
	// RVA: 0x11DD888 Offset: 0x11DD888 VA: 0x11DD888
	private void <Start>b__17_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B47C Offset: 0xE5B47C VA: 0xE5B47C
	// RVA: 0x11DD8B0 Offset: 0x11DD8B0 VA: 0x11DD8B0
	private void <Start>b__17_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B48C Offset: 0xE5B48C VA: 0xE5B48C
	// RVA: 0x11DD8B8 Offset: 0x11DD8B8 VA: 0x11DD8B8
	private void <Start>b__17_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B49C Offset: 0xE5B49C VA: 0xE5B49C
	// RVA: 0x11DD8C0 Offset: 0x11DD8C0 VA: 0x11DD8C0
	private void <Start>b__17_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B4AC Offset: 0xE5B4AC VA: 0xE5B4AC
	// RVA: 0x11DD8C4 Offset: 0x11DD8C4 VA: 0x11DD8C4
	private void <ShowTextEntryfield>b__21_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B4BC Offset: 0xE5B4BC VA: 0xE5B4BC
	// RVA: 0x11DD8E8 Offset: 0x11DD8E8 VA: 0x11DD8E8
	private void <ShowSaveFileReturnContainer>b__22_0() { }
}

// Namespace: 
