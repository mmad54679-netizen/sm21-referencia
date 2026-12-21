// namespace: (global)
// kind: class
// source: dump.cs lines 513109-513381

public class PlayerProfileContractScreen : MonoBehaviour // TypeDefIndex: 9996
{
	// Fields
	private Dictionary<PlayerProfileContractScreen.ContractScreens, GameObject> contractScreens; // 0x18
	public PlayerProfileContractScreen.OfferTypes currentOfferType; // 0x20
	private GameObject transferOptions; // 0x28
	private GameObject loanOptions; // 0x30
	private Text transfersTitle; // 0x38
	private GameObject numPad; // 0x40
	private GameObject inactiveNumPad; // 0x48
	private List<GameObject> numPadButtons; // 0x50
	private Text playerValueText; // 0x58
	private Text offerValueText; // 0x60
	private Text balanceValueText; // 0x68
	private Button submitTransferBtn; // 0x70
	private Button withdrawTransferBtn; // 0x78
	private float minTransferOffer; // 0x80
	private GameObject transferKeyPoints; // 0x88
	private Button loanMonthlyFeeBtn; // 0x90
	private Button incMonthlyFeeBtn; // 0x98
	private Button decMonthlyFeeBtn; // 0xA0
	private int[] loanDurationAmounts; // 0xA8
	private Dropdown loanDurationDropDown; // 0xB0
	private Button submitLoanBtn; // 0xB8
	private Button withdrawLoanBtn; // 0xC0
	private GameObject loanWageText; // 0xC8
	private GameObject clubWageText; // 0xD0
	private double transferOffer; // 0xD8
	private ContractInfo contractObj; // 0xE0
	private List<int> WagesValues; // 0xE8
	private Button ConfirmContractBtn; // 0xF0
	private Text wageValueText; // 0xF8
	private int wageValue; // 0x100
	private int wagebudget; // 0x104
	private int maxWageValue; // 0x108
	private int contractLength; // 0x10C
	private ePlayerSquadStatus contractSquadStatus; // 0x110
	private float signingOnFee; // 0x114
	private float compensationFee; // 0x118
	private int demanadedWages; // 0x11C
	private TransferBid contractTransferBid; // 0x120
	private Text respondPlayerValueText; // 0x128
	private Text respondOfferValueText; // 0x130
	private Text respondOfferValueTitle; // 0x138
	private Button acceptTransferBtn; // 0x140
	private Button negotiateTransferBtn; // 0x148
	private Button rejectTransferBtn; // 0x150
	private GameObject rejectReasons; // 0x158
	private Dropdown rejectReasonsDropdown; // 0x160
	private GameObject counterOffer; // 0x168
	private Text counterOfferText; // 0x170
	private GameObject assistantManComments; // 0x178
	private GameObject respondTransferOptions; // 0x180
	private GameObject interestedclubs; // 0x188
	private GameObject interestedclubsOptionsPanel; // 0x190
	private GameObject interestedclubsHelper; // 0x198
	private TransferBid selectTransferBid; // 0x1A0
	public Text transferBidtext; // 0x1A8
	public Text transferBidLoantext; // 0x1B0
	private int playerID; // 0x1B8
	private PlayerData playerData; // 0x1C0
	private bool isOwnPlayer; // 0x1C8
	private bool hasActiveTransfer; // 0x1C9
	private bool hasActiveLoan; // 0x1CA
	private double maxTransferBid; // 0x1D0
	private short ownerClubId; // 0x1D8
	private short loanClubId; // 0x1DA
	private TransferBid transferBid; // 0x1E0
	private LoanBid loanBid; // 0x1E8
	public GameObject signPlayerBtn; // 0x1F0
	public GameObject cashInjectionBtn; // 0x1F8

	// Methods

	// RVA: 0x10D4710 Offset: 0x10D4710 VA: 0x10D4710
	public void Init(bool ownPlayer, int playerid) { }

	// RVA: 0x10D4888 Offset: 0x10D4888 VA: 0x10D4888
	public void InitOwnPlayer() { }

	// RVA: 0x10D4B44 Offset: 0x10D4B44 VA: 0x10D4B44
	public void InitOtherPlayer() { }

	// RVA: 0x10D5084 Offset: 0x10D5084 VA: 0x10D5084
	public void InitTransferBidScreen() { }

	// RVA: 0x10D650C Offset: 0x10D650C VA: 0x10D650C
	public void InitLoanBidScreen() { }

	// RVA: 0x10D4DDC Offset: 0x10D4DDC VA: 0x10D4DDC
	public void InitNumPad(Transform containerTrans) { }

	// RVA: 0x10D5444 Offset: 0x10D5444 VA: 0x10D5444
	public void InitContractNegotiationsScreen(Transform containerTrans) { }

	// RVA: 0x10D5554 Offset: 0x10D5554 VA: 0x10D5554
	public void InitRespondToBidScreen(Transform containerTrans) { }

	// RVA: 0x10D6DC4 Offset: 0x10D6DC4 VA: 0x10D6DC4
	public void DrawContent(int playerID) { }

	// RVA: 0x10D8688 Offset: 0x10D8688 VA: 0x10D8688
	public void DrawTransferContent() { }

	// RVA: 0x10D8F18 Offset: 0x10D8F18 VA: 0x10D8F18
	public void DrawTransferKeyPoints(GameObject transferKeyPoints, int index = 0) { }

	// RVA: 0x10D7AD4 Offset: 0x10D7AD4 VA: 0x10D7AD4
	public void DrawContractNegotiationsContent(short managedClubID, Transform containerTrans, TransferBid bid) { }

	// RVA: 0x10DBF88 Offset: 0x10DBF88 VA: 0x10DBF88
	public bool CanOfferNewContract() { }

	// RVA: 0x10DBE1C Offset: 0x10DBE1C VA: 0x10DBE1C
	private void InitContractSlider(Transform containerTrans) { }

	// RVA: 0x10DB2E4 Offset: 0x10DB2E4 VA: 0x10DB2E4
	private ContractInfo GetDefaultNewContractDemands() { }

	// RVA: 0x10DC000 Offset: 0x10DC000 VA: 0x10DC000
	public void RecalculateContract(ContractInfo contractObj, byte contractLength) { }

	// RVA: 0x10DB57C Offset: 0x10DB57C VA: 0x10DB57C
	public void RefreshContractWageDemandsPanel() { }

	// RVA: 0x10DC1B4 Offset: 0x10DC1B4 VA: 0x10DC1B4
	public void DrawRespondToBidContentSingle(TransferBid bid, bool isInMessages = False) { }

	// RVA: 0x10D71F8 Offset: 0x10D71F8 VA: 0x10D71F8
	public void DrawRespondToBidContent(bool isInMessages = False) { }

	// RVA: 0x10DCD30 Offset: 0x10DCD30 VA: 0x10DCD30
	public void toggleRespondRowHighlight(GameObject Row) { }

	// RVA: 0x10DD004 Offset: 0x10DD004 VA: 0x10DD004
	public void DrawRespondToLoanContent() { }

	// RVA: 0x10DD30C Offset: 0x10DD30C VA: 0x10DD30C
	public void SetContractInProgressStatus(bool isContractNegotiated) { }

	// RVA: 0x10D89B4 Offset: 0x10D89B4 VA: 0x10D89B4
	public void ChangeOfferType(PlayerProfileContractScreen.OfferTypes offerType) { }

	// RVA: 0x10DD908 Offset: 0x10DD908 VA: 0x10DD908
	public void SetTransferAmount(double transferOffer, bool overrideMax) { }

	// RVA: 0x10DDAB0 Offset: 0x10DDAB0 VA: 0x10DDAB0
	public void SetContractAmount(double contractOffer) { }

	// RVA: 0x10DDBC0 Offset: 0x10DDBC0 VA: 0x10DDBC0
	public void ChangeSellOnPercentage(Dropdown sellOnDropdown) { }

	// RVA: 0x10D8E0C Offset: 0x10D8E0C VA: 0x10D8E0C
	public void SetSellOnPercentage(int percentage) { }

	// RVA: 0x10DDBE4 Offset: 0x10DDBE4 VA: 0x10DDBE4
	public void SetOfferValue(TransferBid transferBid) { }

	// RVA: 0x10DC0D8 Offset: 0x10DC0D8 VA: 0x10DC0D8
	public void SetContractValue(double value) { }

	// RVA: 0x10DDC34 Offset: 0x10DDC34 VA: 0x10DDC34
	public void SetContractLength(int length) { }

	// RVA: 0x10DDC3C Offset: 0x10DDC3C VA: 0x10DDC3C
	public void SetContractSquadStatus(ePlayerSquadStatus status) { }

	// RVA: 0x10DDC44 Offset: 0x10DDC44 VA: 0x10DDC44
	public void SetSigningFee(float signingFee) { }

	// RVA: 0x10DDC4C Offset: 0x10DDC4C VA: 0x10DDC4C
	public void SetCompensationFee(float compensation) { }

	// RVA: 0x10DB4F4 Offset: 0x10DB4F4 VA: 0x10DB4F4
	public void SetContractTransferBid(int playerID, short clubID) { }

	// RVA: 0x10D8E30 Offset: 0x10D8E30 VA: 0x10D8E30
	public void SetLoanFeeAmount(double transferOffer) { }

	// RVA: 0x10DDC54 Offset: 0x10DDC54 VA: 0x10DDC54
	public void ChangeLoanDuration(Dropdown loanDurationDropdown) { }

	// RVA: 0x10D8EFC Offset: 0x10D8EFC VA: 0x10D8EFC
	public void SetLoanDuration(int duration) { }

	// RVA: 0x10DDCA4 Offset: 0x10DDCA4 VA: 0x10DDCA4
	public void ConfirmContract() { }

	// RVA: 0x10DE2DC Offset: 0x10DE2DC VA: 0x10DE2DC
	public void NumPadButtonClick(int num) { }

	// RVA: 0x10DE844 Offset: 0x10DE844 VA: 0x10DE844
	public void NumPadDeleteClick() { }

	// RVA: 0x10DEB78 Offset: 0x10DEB78 VA: 0x10DEB78
	public void NumPadClearClick() { }

	// RVA: 0x10DE734 Offset: 0x10DE734 VA: 0x10DE734
	private void SetButtonInteractableFromValue(double value) { }

	// RVA: 0x10DEE74 Offset: 0x10DEE74 VA: 0x10DEE74
	private void SubmitTransferBid() { }

	// RVA: 0x10DF320 Offset: 0x10DF320 VA: 0x10DF320
	private void SubmitLoanBid(ContractInfo contract) { }

	// RVA: 0x10DF858 Offset: 0x10DF858 VA: 0x10DF858
	public void WithdrawTransferBid() { }

	// RVA: 0x10DFA88 Offset: 0x10DFA88 VA: 0x10DFA88
	private void WithdrawLoanBid() { }

	// RVA: 0x10DFC58 Offset: 0x10DFC58 VA: 0x10DFC58
	public void WithdrawNewContract() { }

	// RVA: 0x10DFD68 Offset: 0x10DFD68 VA: 0x10DFD68
	public void TerminateLoan() { }

	// RVA: 0x10DFF34 Offset: 0x10DFF34 VA: 0x10DFF34
	public void AcceptOffer() { }

	// RVA: 0x10E00E4 Offset: 0x10E00E4 VA: 0x10E00E4
	public void AcceptLoanBid(int clubID, int playerid) { }

	// RVA: 0x10E0320 Offset: 0x10E0320 VA: 0x10E0320
	public void RejectLoanBid(int clubID, int playerid) { }

	// RVA: 0x10D6C44 Offset: 0x10D6C44 VA: 0x10D6C44
	public void ShowRejectionReasons(bool showReject, GameObject numPad) { }

	// RVA: 0x10E04A0 Offset: 0x10E04A0 VA: 0x10E04A0
	public void ShowCounterOffer(GameObject numPad, GameObject inactiveNumPad) { }

	// RVA: 0x10E05DC Offset: 0x10E05DC VA: 0x10E05DC
	public void RejectOffer(bool counteroffer) { }

	// RVA: 0x10DF128 Offset: 0x10DF128 VA: 0x10DF128
	public double GetTransferAmount() { }

	// RVA: 0x10DF148 Offset: 0x10DF148 VA: 0x10DF148
	public int GetSellOnPercentage() { }

	// RVA: 0x10DF820 Offset: 0x10DF820 VA: 0x10DF820
	public int GetMonthlyLoanFee() { }

	// RVA: 0x10DF83C Offset: 0x10DF83C VA: 0x10DF83C
	public int GetLoanDuration() { }

	// RVA: 0x10E0A0C Offset: 0x10E0A0C VA: 0x10E0A0C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD60 Offset: 0xE5BD60 VA: 0xE5BD60
	// RVA: 0x10E0B04 Offset: 0x10E0B04 VA: 0x10E0B04
	private void <InitTransferBidScreen>b__73_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD70 Offset: 0xE5BD70 VA: 0xE5BD70
	// RVA: 0x10E0B08 Offset: 0x10E0B08 VA: 0x10E0B08
	private void <InitTransferBidScreen>b__73_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD80 Offset: 0xE5BD80 VA: 0xE5BD80
	// RVA: 0x10E0B0C Offset: 0x10E0B0C VA: 0x10E0B0C
	private void <InitNumPad>b__75_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BD90 Offset: 0xE5BD90 VA: 0xE5BD90
	// RVA: 0x10E0B10 Offset: 0x10E0B10 VA: 0x10E0B10
	private void <InitNumPad>b__75_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDA0 Offset: 0xE5BDA0 VA: 0xE5BDA0
	// RVA: 0x10E0B14 Offset: 0x10E0B14 VA: 0x10E0B14
	private void <InitContractSlider>b__83_0(float val) { }
}

// Namespace: 
