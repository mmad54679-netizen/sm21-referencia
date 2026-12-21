// namespace: (global)
// kind: class
// source: dump.cs lines 525933-525983

public class ClubTransfersScreen : MonoBehaviour // TypeDefIndex: 10302
{
	// Fields
	private GameObject clubTransfersScreen; // 0x18
	private GameObject NavBar; // 0x20
	private Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject> TabsContents; // 0x28
	private Dictionary<ClubTransfersScreen.ClubTransfersTabs, GameObject> TabButtons; // 0x30
	private Dictionary<ClubTransfersScreen.ClubTransfersTabs, bool> tabRowsFound; // 0x38
	private TransferSearch transferSearch; // 0x40
	private short clubID; // 0x48

	// Methods

	// RVA: 0x183A53C Offset: 0x183A53C VA: 0x183A53C
	public void DrawClubTransfers(short clubid = 0) { }

	// RVA: 0x183B294 Offset: 0x183B294 VA: 0x183B294
	private void SetupTransfersInPage() { }

	// RVA: 0x183B2D4 Offset: 0x183B2D4 VA: 0x183B2D4
	private void SetupTransfersOutPage() { }

	// RVA: 0x183B314 Offset: 0x183B314 VA: 0x183B314
	private void SetupLoanInPage() { }

	// RVA: 0x183B354 Offset: 0x183B354 VA: 0x183B354
	private void SetupLoanOutPage() { }

	// RVA: 0x183B574 Offset: 0x183B574 VA: 0x183B574
	private void SetupTransferList(IEnumerable<Transfer> transferList, ClubTransfersScreen.ClubTransfersTabs tab) { }

	// RVA: 0x183B394 Offset: 0x183B394 VA: 0x183B394
	private void SetUpShortlistPage() { }

	// RVA: 0x183A988 Offset: 0x183A988 VA: 0x183A988
	private void resetScreen() { }

	// RVA: 0x183ACF0 Offset: 0x183ACF0 VA: 0x183ACF0
	private void InitNavBar() { }

	// RVA: 0x183B878 Offset: 0x183B878 VA: 0x183B878
	private void drawPlayerRow(ClubTransfersScreen.ClubTransfersTabs tabID, int playerID, short OldclubID, short NewclubID, int amount) { }

	// RVA: 0x183C33C Offset: 0x183C33C VA: 0x183C33C
	private void switchTabs(ClubTransfersScreen.ClubTransfersTabs tabToShow) { }

	// RVA: 0x183C588 Offset: 0x183C588 VA: 0x183C588
	public void .ctor() { }
}

// Namespace: 
