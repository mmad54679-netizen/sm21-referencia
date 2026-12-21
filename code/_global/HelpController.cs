// namespace: (global)
// kind: class
// source: dump.cs lines 539530-539736

public class HelpController : MonoBehaviour // TypeDefIndex: 10631
{
	// Fields
	private static HelpController instance; // 0x0
	public static RepairedSaveData repairdSaveData; // 0x8
	private const int HELP_SCREEN_LOADING = 0;
	private const int HELP_SCREEN_SUPPORT_FORM = 1;
	private const int HELP_SCREEN_SUPPORT_TICKET = 2;
	private const int HELP_SCREEN_FAQ = 3;
	private const int HELP_SCREEN_FAQ_CAT = 4;
	private bool runOnce; // 0x18
	private Game gm; // 0x20
	private FAQData faqtData; // 0x28
	private TicketData ticketData; // 0x30
	private Transform topPanel; // 0x38
	private Transform bottomPanel; // 0x40
	private Transform allScreens; // 0x48
	private int currentScreen; // 0x50
	private Transform backBtn; // 0x58
	private Transform title; // 0x60
	private Transform convoBtn; // 0x68
	private Transform sendBtn; // 0x70
	private Transform helpBtn; // 0x78
	private Transform overlay; // 0x80
	private Transform loadingPanel; // 0x88
	private Transform faqScreen; // 0x90
	private bool faqDataSet; // 0x98
	private Transform faqCatScreen; // 0xA0
	private const int SUPPORT_FORM_MIN_CHARS = 25;
	private Transform supportFormPanel; // 0xA8
	private Transform supportFormMessageBox; // 0xB0
	private Transform supportFormName; // 0xB8
	private string defaultMessage; // 0xC0
	private string customerName; // 0xC8
	private GameObject messageToolTip; // 0xD0
	private int platformType; // 0xD8
	private const int SUPPORT_TICKET_REPLY_MIN_CHARS = 4;
	private const int SUPPORT_TICKET_STATUS_CLOSED = 3;
	private Transform supportTicketPanel; // 0xE0
	private Transform supportTicketConversation; // 0xE8
	private Transform supportTicketCustomerMsg; // 0xF0
	private Transform supportTicketStaffMsg; // 0xF8
	private Transform supportTicketOverlay; // 0x100
	private Transform supportTicketMessageBox; // 0x108
	private Transform supportTicketSendBtn; // 0x110
	private Transform supportTicketNewQuestionBtn; // 0x118
	private string ticketDefaultMessage; // 0x120
	private bool showTicketSendBtn; // 0x128

	// Methods

	// RVA: 0x11D8840 Offset: 0x11D8840 VA: 0x11D8840
	public static HelpController Instance() { }

	// RVA: 0x11D88A8 Offset: 0x11D88A8 VA: 0x11D88A8
	private void Awake() { }

	// RVA: 0x11D8978 Offset: 0x11D8978 VA: 0x11D8978
	public void Update() { }

	// RVA: 0x11D8A54 Offset: 0x11D8A54 VA: 0x11D8A54
	public void LoadFAQ() { }

	// RVA: 0x11D8E38 Offset: 0x11D8E38 VA: 0x11D8E38
	public void LoadHelp() { }

	// RVA: 0x11D8F64 Offset: 0x11D8F64 VA: 0x11D8F64
	public void CloseHelp() { }

	// RVA: 0x11D8F8C Offset: 0x11D8F8C VA: 0x11D8F8C
	public void Prev() { }

	// RVA: 0x11D8CE4 Offset: 0x11D8CE4 VA: 0x11D8CE4
	public void ShowLoading() { }

	// RVA: 0x11D930C Offset: 0x11D930C VA: 0x11D930C
	public void HideLoading() { }

	// RVA: 0x11D8AA8 Offset: 0x11D8AA8 VA: 0x11D8AA8
	public void Init() { }

	// RVA: 0x11D8D2C Offset: 0x11D8D2C VA: 0x11D8D2C
	public void GetFAQData() { }

	// RVA: 0x11D9AAC Offset: 0x11D9AAC VA: 0x11D9AAC
	public void GetFAQInitialDataCallback(UnityWebRequest response) { }

	// RVA: 0x11D8E80 Offset: 0x11D8E80 VA: 0x11D8E80
	public void GetInitialData() { }

	// RVA: 0x11D9B4C Offset: 0x11D9B4C VA: 0x11D9B4C
	public void GetInitialDataCallback(UnityWebRequest response) { }

	// RVA: 0x11D933C Offset: 0x11D933C VA: 0x11D933C
	public void InitTopBar() { }

	// RVA: 0x11D9600 Offset: 0x11D9600 VA: 0x11D9600
	public void InitSupportForm() { }

	// RVA: 0x11D99E4 Offset: 0x11D99E4 VA: 0x11D99E4
	public void InitFAQ() { }

	// RVA: 0x11D9A48 Offset: 0x11D9A48 VA: 0x11D9A48
	public void InitFAQCat() { }

	// RVA: 0x11D96F4 Offset: 0x11D96F4 VA: 0x11D96F4
	public void InitSupportTicket() { }

	// RVA: 0x11D8F90 Offset: 0x11D8F90 VA: 0x11D8F90
	public void SwitchScreen(int screen) { }

	// RVA: 0x11DA790 Offset: 0x11DA790 VA: 0x11DA790
	public void DrawFAQCat(int catID) { }

	// RVA: 0x11DB29C Offset: 0x11DB29C VA: 0x11DB29C
	public void toggleCatInfo(int infoID) { }

	// RVA: 0x11D9FB8 Offset: 0x11D9FB8 VA: 0x11D9FB8
	public void DrawFAQ() { }

	// RVA: 0x11DA364 Offset: 0x11DA364 VA: 0x11DA364
	public void DrawSupportForm() { }

	// RVA: 0x11DA524 Offset: 0x11DA524 VA: 0x11DA524
	public void DrawSupportTicket() { }

	[IteratorStateMachineAttribute] // RVA: 0xE60B34 Offset: 0xE60B34 VA: 0xE60B34
	// RVA: 0x11DB418 Offset: 0x11DB418 VA: 0x11DB418
	private IEnumerator SetMessageHeightRoutine(SpriteRenderer image, RectTransform rect) { }

	// RVA: 0x11DB3A4 Offset: 0x11DB3A4 VA: 0x11DB3A4
	private void SetMessageHeight(SpriteRenderer image, RectTransform rect) { }

	// RVA: 0x11D9F14 Offset: 0x11D9F14 VA: 0x11D9F14
	public bool IsTicketOpen() { }

	// RVA: 0x11DB4C0 Offset: 0x11DB4C0 VA: 0x11DB4C0
	public void SendMessage() { }

	// RVA: 0x11DB73C Offset: 0x11DB73C VA: 0x11DB73C
	public void SendReply() { }

	// RVA: 0x11DB8A4 Offset: 0x11DB8A4 VA: 0x11DB8A4
	public void SendMessageCallback(UnityWebRequest response) { }

	// RVA: 0x11D9BF4 Offset: 0x11D9BF4 VA: 0x11D9BF4
	public void RedrawSupportTicket() { }

	// RVA: 0x11DB930 Offset: 0x11DB930 VA: 0x11DB930
	public void AddSupportTicketMessage(SupportMessage supportMessage) { }

	// RVA: 0x11DBD58 Offset: 0x11DBD58 VA: 0x11DBD58
	public static void DownloadRepairedSaveFile(int localSlotNum) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60B98 Offset: 0xE60B98 VA: 0xE60B98
	// RVA: 0x11DBE04 Offset: 0x11DBE04 VA: 0x11DBE04
	public static IEnumerator DownloadRepairedSaveFileCoroutine(int localSlotNum) { }

	// RVA: 0x11DBEA0 Offset: 0x11DBEA0 VA: 0x11DBEA0
	public void .ctor() { }

	// RVA: 0x11DBEB0 Offset: 0x11DBEB0 VA: 0x11DBEB0
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60BFC Offset: 0xE60BFC VA: 0xE60BFC
	// RVA: 0x11DBEB4 Offset: 0x11DBEB4 VA: 0x11DBEB4
	private void <InitTopBar>b__59_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C0C Offset: 0xE60C0C VA: 0xE60C0C
	// RVA: 0x11DBEB8 Offset: 0x11DBEB8 VA: 0x11DBEB8
	private void <InitTopBar>b__59_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C1C Offset: 0xE60C1C VA: 0xE60C1C
	// RVA: 0x11DBEBC Offset: 0x11DBEBC VA: 0x11DBEBC
	private void <InitTopBar>b__59_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C2C Offset: 0xE60C2C VA: 0xE60C2C
	// RVA: 0x11DBEC0 Offset: 0x11DBEC0 VA: 0x11DBEC0
	private void <InitSupportTicket>b__63_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C3C Offset: 0xE60C3C VA: 0xE60C3C
	// RVA: 0x11DBEC4 Offset: 0x11DBEC4 VA: 0x11DBEC4
	private void <InitSupportTicket>b__63_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C4C Offset: 0xE60C4C VA: 0xE60C4C
	// RVA: 0x11DBECC Offset: 0x11DBECC VA: 0x11DBECC
	private void <SwitchScreen>b__64_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C5C Offset: 0xE60C5C VA: 0xE60C5C
	// RVA: 0x11DBED4 Offset: 0x11DBED4 VA: 0x11DBED4
	private void <SwitchScreen>b__64_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C6C Offset: 0xE60C6C VA: 0xE60C6C
	// RVA: 0x11DBED8 Offset: 0x11DBED8 VA: 0x11DBED8
	private void <SwitchScreen>b__64_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C7C Offset: 0xE60C7C VA: 0xE60C7C
	// RVA: 0x11DBEDC Offset: 0x11DBEDC VA: 0x11DBEDC
	private void <SwitchScreen>b__64_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C8C Offset: 0xE60C8C VA: 0xE60C8C
	// RVA: 0x11DBEE4 Offset: 0x11DBEE4 VA: 0x11DBEE4
	private void <SwitchScreen>b__64_4() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C3C8 Offset: 0xE3C3C8 VA: 0xE3C3C8
