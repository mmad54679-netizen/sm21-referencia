// namespace: (global)
// kind: class
// source: dump.cs lines 536081-536169

public class TransferScreen : MonoBehaviour // TypeDefIndex: 10532
{
	// Fields
	private GameObject screen; // 0x18
	private GameObject Container; // 0x20
	private GameObject Panel; // 0x28
	private GameObject HelperRow; // 0x30
	private GameObject ListHelperRow; // 0x38
	private GameObject ListHeader; // 0x40
	private GameObject AllTransfersHeader; // 0x48
	private List<int> playersOnAFree; // 0x50
	private List<int> playersAlreadyAdded; // 0x58
	private int multiplyer; // 0x60

	// Methods

	// RVA: 0x17B74E4 Offset: 0x17B74E4 VA: 0x17B74E4
	public void initScreen() { }

	// RVA: 0x17B7D10 Offset: 0x17B7D10 VA: 0x17B7D10
	public void drawScreen(TransferScreen.ScreenTypes screenType) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60248 Offset: 0xE60248 VA: 0xE60248
	// RVA: 0x17BA98C Offset: 0x17BA98C VA: 0x17BA98C
	public IEnumerator search() { }

	[IteratorStateMachineAttribute] // RVA: 0xE602AC Offset: 0xE602AC VA: 0xE602AC
	// RVA: 0x17BA9FC Offset: 0x17BA9FC VA: 0x17BA9FC
	private IEnumerator DrawFreeAgentSearchResults() { }

	// RVA: 0x17BAA6C Offset: 0x17BAA6C VA: 0x17BAA6C
	public void drawSearchResults(List<int> results) { }

	// RVA: 0x17B7E88 Offset: 0x17B7E88 VA: 0x17B7E88
	public void drawTransferList() { }

	// RVA: 0x17B8878 Offset: 0x17B8878 VA: 0x17B8878
	public void drawAllTransfers() { }

	// RVA: 0x17BBD8C Offset: 0x17BBD8C VA: 0x17BBD8C
	public string getTransferCostText(int value) { }

	// RVA: 0x17B9364 Offset: 0x17B9364 VA: 0x17B9364
	public void drawShortListScreen() { }

	// RVA: 0x17B9E88 Offset: 0x17B9E88 VA: 0x17B9E88
	public void drawLoanList() { }

	// RVA: 0x17BBCA0 Offset: 0x17BBCA0 VA: 0x17BBCA0
	private void removeOldRows() { }

	// RVA: 0x17B79D8 Offset: 0x17B79D8 VA: 0x17B79D8
	private void initSortButtons() { }

	// RVA: 0x17BB954 Offset: 0x17BB954 VA: 0x17BB954
	private void sortListByInt(string ColumnName) { }

	// RVA: 0x17BBE50 Offset: 0x17BBE50 VA: 0x17BBE50
	public void sortListByString(string ColumnName) { }

	// RVA: 0x17BC1A8 Offset: 0x17BC1A8 VA: 0x17BC1A8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60310 Offset: 0xE60310 VA: 0xE60310
	// RVA: 0x17BC220 Offset: 0x17BC220 VA: 0x17BC220
	private void <initSortButtons>b__22_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60320 Offset: 0xE60320 VA: 0xE60320
	// RVA: 0x17BC270 Offset: 0x17BC270 VA: 0x17BC270
	private void <initSortButtons>b__22_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60330 Offset: 0xE60330 VA: 0xE60330
	// RVA: 0x17BC2C0 Offset: 0x17BC2C0 VA: 0x17BC2C0
	private void <initSortButtons>b__22_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60340 Offset: 0xE60340 VA: 0xE60340
	// RVA: 0x17BC310 Offset: 0x17BC310 VA: 0x17BC310
	private void <initSortButtons>b__22_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60350 Offset: 0xE60350 VA: 0xE60350
	// RVA: 0x17BC360 Offset: 0x17BC360 VA: 0x17BC360
	private int <sortListByInt>b__23_0(KeyValuePair<int, int> x, KeyValuePair<int, int> y) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60360 Offset: 0xE60360 VA: 0xE60360
	// RVA: 0x17BC3D4 Offset: 0x17BC3D4 VA: 0x17BC3D4
	private int <sortListByString>b__24_0(KeyValuePair<int, string> x, KeyValuePair<int, string> y) { }
}

// Namespace: 
