// namespace: (global)
// kind: class
// source: dump.cs lines 529237-529319

public class FinanceScreen : MonoBehaviour // TypeDefIndex: 10376
{
	// Fields
	private GameObject gameCanvas; // 0x18
	private GameObject financesScreen; // 0x20
	private List<BalanceSheet> balanceSheets; // 0x28
	private Dictionary<FinanceScreen.FinanceTabs, GameObject> tabButtons; // 0x30
	private FinanceScreen.FinanceTabs currentTab; // 0x38
	private const int numIncomeRows = 9;
	private const int numOutgoingRows = 9;
	private Dictionary<string, List<double>> lineGraphValues; // 0x40
	private Dictionary<BalanceType, List<double>> pieChartValues; // 0x48
	private BalanceType pieChartType; // 0x50
	private Dictionary<string, double> pieChartValuesDisplay; // 0x58
	private List<string> pieItems; // 0x60

	// Methods

	// RVA: 0x18742F4 Offset: 0x18742F4 VA: 0x18742F4
	public void drawFinanceScreen() { }

	// RVA: 0x1874390 Offset: 0x1874390 VA: 0x1874390
	public void initScreen() { }

	// RVA: 0x187509C Offset: 0x187509C VA: 0x187509C
	private void InitTabObjects() { }

	// RVA: 0x1875290 Offset: 0x1875290 VA: 0x1875290
	private Dictionary<BalanceType, List<double>> getIncomeBreakdown() { }

	// RVA: 0x1875758 Offset: 0x1875758 VA: 0x1875758
	private Dictionary<BalanceType, List<double>> getOutgoingBreakdown() { }

	// RVA: 0x1875C20 Offset: 0x1875C20 VA: 0x1875C20
	private void DrawIncomeOutgoingSummary(bool isIncome) { }

	// RVA: 0x18744A8 Offset: 0x18744A8 VA: 0x18744A8
	public void DrawFinancePanel() { }

	// RVA: 0x1874DCC Offset: 0x1874DCC VA: 0x1874DCC
	private void DrawIncomePanel() { }

	// RVA: 0x1874DD4 Offset: 0x1874DD4 VA: 0x1874DD4
	private void DrawOutgoingPanel() { }

	// RVA: 0x1876498 Offset: 0x1876498 VA: 0x1876498
	private void SwitchTab(FinanceScreen.FinanceTabs selectedTab) { }

	// RVA: 0x187660C Offset: 0x187660C VA: 0x187660C
	private void SwitchGraphList(bool isIncome) { }

	// RVA: 0x1874784 Offset: 0x1874784 VA: 0x1874784
	private void DrawOverview() { }

	// RVA: 0x1874DDC Offset: 0x1874DDC VA: 0x1874DDC
	public void DrawBalanceProjectionGraph(GameObject graph) { }

	// RVA: 0x1874DE0 Offset: 0x1874DE0 VA: 0x1874DE0
	private void DrawProjectionGraph() { }

	// RVA: 0x18761F8 Offset: 0x18761F8 VA: 0x18761F8
	private void DrawPieGraph(GameObject graph, bool isIncome, bool isWeekly, bool legend = False) { }

	// RVA: 0x1876760 Offset: 0x1876760 VA: 0x1876760
	private void GetPieChartItemNames(bool isIncome) { }

	// RVA: 0x1876AAC Offset: 0x1876AAC VA: 0x1876AAC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F100 Offset: 0xE5F100 VA: 0xE5F100
	// RVA: 0x1876B94 Offset: 0x1876B94 VA: 0x1876B94
	private void <InitTabObjects>b__15_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F110 Offset: 0xE5F110 VA: 0xE5F110
	// RVA: 0x1876B9C Offset: 0x1876B9C VA: 0x1876B9C
	private void <InitTabObjects>b__15_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F120 Offset: 0xE5F120 VA: 0xE5F120
	// RVA: 0x1876BA4 Offset: 0x1876BA4 VA: 0x1876BA4
	private void <DrawIncomeOutgoingSummary>b__18_0() { }
}

// Namespace: 
