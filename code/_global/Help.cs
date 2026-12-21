// namespace: (global)
// kind: class
// source: dump.cs lines 539176-539286

public class Help : MonoBehaviour // TypeDefIndex: 10619
{
	// Fields
	private static Help _instance; // 0x0
	private GameObject currentView; // 0x18
	private GameObject faqView; // 0x20
	private GameObject questionView; // 0x28
	private GameObject questionContainer; // 0x30
	private GameObject helpMenu; // 0x38
	private GameObject supportTicketScreen; // 0x40
	private GameObject submitBugScreen; // 0x48
	private GameObject helpMenuOption; // 0x50
	private GameObject bottomPanel; // 0x58
	private GameObject loadSpinner; // 0x60
	private GameObject bugReportBtn; // 0x68
	private GameObject SupportTicketBtn; // 0x70
	private GameObject FaqBtn; // 0x78
	private Dictionary<string, string> managersHandbookText; // 0x80
	private List<ManagersHandbookEntry> handbookEntries; // 0x88
	private List<string> topics; // 0x90
	private HelpModel helpModel; // 0x98
	private HelpSubmitBugView submitBugView; // 0xA0
	private HelpSupportTicketView supportTicketView; // 0xA8
	private const int FAQ_SCREEN = 1;
	private const int SUBMIT_BUG_SCREEN = 2;
	private const int VIEW_TICKET_SCREEN = 3;
	private bool defaultToBugReport; // 0xB0
	private string bugReportDefaultMsg; // 0xB8
	private Dictionary<string, object> tempsavedPostData; // 0xC0

	// Methods

	// RVA: 0x11D0424 Offset: 0x11D0424 VA: 0x11D0424
	private void Start() { }

	// RVA: 0x11D0490 Offset: 0x11D0490 VA: 0x11D0490
	public void Init(HelpSubmitBugView submitBugView, HelpSupportTicketView supportTicketView, HelpModel helpModel) { }

	// RVA: 0x11D1A0C Offset: 0x11D1A0C VA: 0x11D1A0C
	public void ShowHelpSpinner(bool val) { }

	// RVA: 0x11D1B80 Offset: 0x11D1B80 VA: 0x11D1B80
	public void ShowRetryHelper() { }

	// RVA: 0x11D1124 Offset: 0x11D1124 VA: 0x11D1124
	private void InitManagersHandbook() { }

	// RVA: 0x11D667C Offset: 0x11D667C VA: 0x11D667C
	private void DrawManagerHandBookEntry(int entryIndex) { }

	// RVA: 0x11D1CEC Offset: 0x11D1CEC VA: 0x11D1CEC
	private void PopulateManagersHandbook() { }

	// RVA: 0x11D6964 Offset: 0x11D6964 VA: 0x11D6964
	public void DefaultToReportBug(string defaultMessage = "") { }

	// RVA: 0x11D104C Offset: 0x11D104C VA: 0x11D104C
	public void GetInitialData() { }

	// RVA: 0x11D69AC Offset: 0x11D69AC VA: 0x11D69AC
	public void GetInitialDataCallback(UnityWebRequest response) { }

	// RVA: 0x11D0A60 Offset: 0x11D0A60 VA: 0x11D0A60
	public void HelpMenuScreen() { }

	// RVA: 0x11D14F8 Offset: 0x11D14F8 VA: 0x11D14F8
	public void ShowScreens(int ScreenToShow) { }

	// RVA: 0x11D710C Offset: 0x11D710C VA: 0x11D710C
	private void SendOpenedHandbookTracking() { }

	// RVA: 0x11D7378 Offset: 0x11D7378 VA: 0x11D7378
	public void GetS3SignedUrl() { }

	// RVA: 0x11D761C Offset: 0x11D761C VA: 0x11D761C
	private void UpdateSubmitBugSend(List<SignedUrlPassBack> SignedUrlList) { }

	// RVA: 0x11D78EC Offset: 0x11D78EC VA: 0x11D78EC
	public void GetS3SignedUrlSupportTicketCallBack(UnityWebRequest response) { }

	// RVA: 0x11D7B18 Offset: 0x11D7B18 VA: 0x11D7B18
	public void SubmitBug(string report) { }

	// RVA: 0x11D7DE8 Offset: 0x11D7DE8 VA: 0x11D7DE8
	public void SubmitBugCallback(UnityWebRequest response) { }

	// RVA: 0x11D8008 Offset: 0x11D8008 VA: 0x11D8008
	public void SwitchToSubmitBug() { }

	// RVA: 0x11D8050 Offset: 0x11D8050 VA: 0x11D8050
	public void SwitchView(GameObject view) { }

	// RVA: 0x11D81F8 Offset: 0x11D81F8 VA: 0x11D81F8
	public void switchToHelpMenu() { }

	// RVA: 0x11D823C Offset: 0x11D823C VA: 0x11D823C
	public static Help GetInstance() { }

	// RVA: 0x11D833C Offset: 0x11D833C VA: 0x11D833C
	public void .ctor() { }

	// RVA: 0x11D840C Offset: 0x11D840C VA: 0x11D840C
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60AC4 Offset: 0xE60AC4 VA: 0xE60AC4
	// RVA: 0x11D8410 Offset: 0x11D8410 VA: 0x11D8410
	private void <Init>b__26_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C388 Offset: 0xE3C388 VA: 0xE3C388
