// namespace: (global)
// kind: class
// source: dump.cs lines 529368-529598

public class InboxScreen : MonoBehaviour // TypeDefIndex: 10380
{
	// Fields
	private GameObject msgBlob; // 0x18
	private int msgReadCount; // 0x20
	private int playerID; // 0x24
	private int injuryLength; // 0x28
	private bool isTripleBoost; // 0x2C
	private int numOfBars; // 0x30
	private int activeBars; // 0x34
	private int numOfFitnessBars; // 0x38
	private Fixture fix; // 0x40
	public bool RedrawRequired; // 0x48
	private string canvas; // 0x50
	private bool canBeDeleted; // 0x58
	private List<InboxScreen.BarType> UIBarTypes; // 0x60
	private int numOfPlayerCards; // 0x68
	private GameObject[] responsePanels; // 0x70
	public int currentMessage; // 0x78
	private Sprite ContractsMessageImage; // 0x80
	private Sprite FinanceMessageImage; // 0x88
	private Sprite GeneralMessageImage; // 0x90
	private Sprite ImportantMessageImage; // 0x98
	private Sprite InjuredMessageImage; // 0xA0
	private Sprite MatchInfoMessageImage; // 0xA8
	private Sprite MediaMessageImage; // 0xB0
	private Sprite SuspensionMessageImage; // 0xB8
	private Sprite TrainingMessageImage; // 0xC0
	private Sprite TransferInMessageImage; // 0xC8
	private Sprite TransferOutMessageImage; // 0xD0
	private Sprite TransferWindowMessageImage; // 0xD8
	private List<GameObject> activeMsgs; // 0xE0
	private GameObject barButton1; // 0xE8
	private GameObject barButton2; // 0xF0
	private GameObject barButton3; // 0xF8
	private GameObject barResponseButton; // 0x100
	private GameObject barButtonShop; // 0x108
	private GameObject barButtonVid; // 0x110
	private GameObject barButtonBoost; // 0x118
	private GameObject barButtonCoins; // 0x120
	private Button lastMsgButton; // 0x128
	private Button nextMsgButton; // 0x130
	private Button deleteBtn; // 0x138
	private GameObject InboxContainer; // 0x140
	private GameObject NewsContainer; // 0x148
	private GameObject MessageContainer; // 0x150
	private GameObject Buttons; // 0x158
	private ScrollRect Scroller; // 0x160
	private ScrollRect NewsScroller; // 0x168
	private List<MessageResponseRow> rows; // 0x170
	public bool snapDivisonScroll; // 0x178
	public float snapDivisonScrollYPos; // 0x17C
	public Transform snapDivisonScrollYPosHitBoxPanel; // 0x180
	public int framesWaited; // 0x188
	public float t; // 0x18C
	private int maxMessagesHeight; // 0x190
	private bool calcBoxHeight; // 0x194
	private GameObject GenericMessage; // 0x198
	private GameObject MatchResultMessage; // 0x1A0
	private GameObject PlayerSuspendedMessage; // 0x1A8
	private GameObject PlayerReleasedMessage; // 0x1B0
	private GameObject FinancialWarningMessage; // 0x1B8
	private GameObject PlayerLoansMessage; // 0x1C0
	private GameObject SeasonObjMessage; // 0x1C8
	private GameObject TextMediaQsMessage; // 0x1D0
	private GameObject ContractMessage; // 0x1D8
	private GameObject genScreen; // 0x1E0
	private GameObject SeasonFixturesMessage; // 0x1E8
	private int messagePlayerID; // 0x1F0
	public Animator inboxAnim; // 0x1F8

	// Methods

	// RVA: 0x14025FC Offset: 0x14025FC VA: 0x14025FC
	private void Awake() { }

	// RVA: 0x14028C4 Offset: 0x14028C4 VA: 0x14028C4
	private void Update() { }

	// RVA: 0x1402CAC Offset: 0x1402CAC VA: 0x1402CAC
	public void DrawInboxScreen(int msgID = -1, bool displayMessage = False) { }

	// RVA: 0x1402D58 Offset: 0x1402D58 VA: 0x1402D58
	private int FindOldestUnread() { }

	// RVA: 0x14037A4 Offset: 0x14037A4 VA: 0x14037A4
	private void DrawDebugButton() { }

	// RVA: 0x14038AC Offset: 0x14038AC VA: 0x14038AC
	private void CheckForRedundantMessages() { }

	// RVA: 0x1403930 Offset: 0x1403930 VA: 0x1403930
	private void DeleteRedundantMessages() { }

	// RVA: 0x1403A18 Offset: 0x1403A18 VA: 0x1403A18
	public void RefreshInboxScreen(int msgID = -1) { }

	// RVA: 0x1403B20 Offset: 0x1403B20 VA: 0x1403B20
	public void RefreshMessage() { }

	// RVA: 0x1402E54 Offset: 0x1402E54 VA: 0x1402E54
	private void DrawScreen(int selectedMessage, bool displayMessageContent = False) { }

	// RVA: 0x14040B8 Offset: 0x14040B8 VA: 0x14040B8
	public void moveInbox(int messageSelected, bool moveScrollView = False) { }

	// RVA: 0x14048CC Offset: 0x14048CC VA: 0x14048CC
	public void DrawInboxOverviewScreen() { }

	// RVA: 0x1403FAC Offset: 0x1403FAC VA: 0x1403FAC
	public void UpdateMessageBlobs() { }

	// RVA: 0x1405450 Offset: 0x1405450 VA: 0x1405450
	public void updateOverviewScreenMessageBlob() { }

	// RVA: 0x1405590 Offset: 0x1405590 VA: 0x1405590
	private void UpdateInboxMessageBlob() { }

	// RVA: 0x1405638 Offset: 0x1405638 VA: 0x1405638
	private void UpdateMessagesBlob(int unopenedMessageCount, GameObject messageBlob) { }

	// RVA: 0x1405728 Offset: 0x1405728 VA: 0x1405728
	private void DisplayPlayerBars(int barsRequired, GameObject playerBar, GameObject playerMessageObj, ListInt playerIds, List<InboxScreen.BarType> UIBarTypes, int index = 0) { }

	// RVA: 0x1406398 Offset: 0x1406398 VA: 0x1406398
	public void DisplayMatchRandomMessage(GameObject matchInfoObject, int compType = 0, int compId = 0, int countryId = 0, short homeClubID = 0, short awayClubID = 0) { }

	// RVA: 0x140681C Offset: 0x140681C VA: 0x140681C
	public void DeleteMessage(int index) { }

	// RVA: 0x14069D8 Offset: 0x14069D8 VA: 0x14069D8
	private void ResetButtons() { }

	// RVA: 0x1406CE0 Offset: 0x1406CE0 VA: 0x1406CE0
	private void SetUpBoostButton(int playerID, string boostType, int index, string boostNameKey) { }

	// RVA: 0x1406EFC Offset: 0x1406EFC VA: 0x1406EFC
	private void ResetMessageScreens() { }

	// RVA: 0x1406FF4 Offset: 0x1406FF4 VA: 0x1406FF4
	public bool DeletableCheck(Message message) { }

	// RVA: 0x1407040 Offset: 0x1407040 VA: 0x1407040
	private void SetUpHeaderAndHeaderButtons(Message message, int index) { }

	// RVA: 0x140748C Offset: 0x140748C VA: 0x140748C
	private void CleanUpPlayerCards() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F130 Offset: 0xE5F130 VA: 0xE5F130
	// RVA: 0x14075C0 Offset: 0x14075C0 VA: 0x14075C0
	private IEnumerator HideInBoxAnimation() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F194 Offset: 0xE5F194 VA: 0xE5F194
	// RVA: 0x140485C Offset: 0x140485C VA: 0x140485C
	private IEnumerator ShowInBoxMessage() { }

	// RVA: 0x1407630 Offset: 0x1407630 VA: 0x1407630
	private void SetResponseEffect(ResponseEffectID ID, GameObject responseBtn, Message message) { }

	// RVA: 0x1407764 Offset: 0x1407764 VA: 0x1407764
	private void HighlightSelectedResponse(Transform responseContainer, Message message) { }

	// RVA: 0x1403B28 Offset: 0x1403B28 VA: 0x1403B28
	private void DisplayMessageContent(int index) { }

	// RVA: 0x1408FB8 Offset: 0x1408FB8 VA: 0x1408FB8
	private void SetupButtons(Message message) { }

	// RVA: 0x1409220 Offset: 0x1409220 VA: 0x1409220
	private void SetupButton(MessageButtonType type, GameObject button, Message msg) { }

	// RVA: 0x1403FD0 Offset: 0x1403FD0 VA: 0x1403FD0
	private List<Message> GetMessageList() { }

	// RVA: 0x1407A20 Offset: 0x1407A20 VA: 0x1407A20
	private void DisplayCommonContent(Message message, GameObject messagePrefab) { }

	// RVA: 0x140A764 Offset: 0x140A764 VA: 0x140A764
	private void SetupSponsor(int sponsorID) { }

	// RVA: 0x1408DCC Offset: 0x1408DCC VA: 0x1408DCC
	private void DisplayClubMessage(Message message, GameObject messagePrefab) { }

	// RVA: 0x1408598 Offset: 0x1408598 VA: 0x1408598
	private void DisplayMatchMessage(Message message, GameObject messagePrefab) { }

	// RVA: 0x140A8FC Offset: 0x140A8FC VA: 0x140A8FC
	private void DisplayMatchBar(GameObject bar, MatchMessage match) { }

	// RVA: 0x140ADCC Offset: 0x140ADCC VA: 0x140ADCC
	private void DisplayMatchDetails(GameObject panel, Message message) { }

	// RVA: 0x1407E64 Offset: 0x1407E64 VA: 0x1407E64
	private void DisplayPlayerMessage(Message message, GameObject messagePrefab) { }

	// RVA: 0x140B838 Offset: 0x140B838 VA: 0x140B838
	private void DrawSinglePlayer(int playerID, GameObject card, PlayerCardType type, Message msg) { }

	// RVA: 0x140BAC0 Offset: 0x140BAC0 VA: 0x140BAC0
	private void DisplayInjuryContent(int playerID, Message message, GameObject fixturePanel) { }

	// RVA: 0x140BD00 Offset: 0x140BD00 VA: 0x140BD00
	private void SetupPlayerCard(GameObject playerCard, int playerID, PlayerCardType type) { }

	// RVA: 0x140C970 Offset: 0x140C970 VA: 0x140C970
	private void FillInPlayerAttributes(GameObject playerCard, int playerID) { }

	// RVA: 0x1407898 Offset: 0x1407898 VA: 0x1407898
	private GameObject SetupMessageGameObject(Message message) { }

	// RVA: 0x140D36C Offset: 0x140D36C VA: 0x140D36C
	public void DeleteOldJobOffers() { }

	// RVA: 0x140D514 Offset: 0x140D514 VA: 0x140D514
	public void ShowPlayerInfo(GameObject playerCard, int playerID, short clubID) { }

	// RVA: 0x140D724 Offset: 0x140D724 VA: 0x140D724
	public void GetSnapToPositionToBringChildIntoView(int messageIndex) { }

	// RVA: 0x1402B20 Offset: 0x1402B20 VA: 0x1402B20
	public void TestGetValueText() { }

	// RVA: 0x140D9F8 Offset: 0x140D9F8 VA: 0x140D9F8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F1F8 Offset: 0xE5F1F8 VA: 0xE5F1F8
	// RVA: 0x140DAC8 Offset: 0x140DAC8 VA: 0x140DAC8
	private void <DrawDebugButton>b__72_0() { }
}

// Namespace: 
