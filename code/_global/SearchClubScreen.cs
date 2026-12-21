// namespace: (global)
// kind: class
// source: dump.cs lines 532711-532769

public class SearchClubScreen : MonoBehaviour // TypeDefIndex: 10475
{
	// Fields
	private static Dictionary<int, CountryData> nationalityList; // 0x0
	private static Dictionary<int, LeagueData> leagueList; // 0x8
	private static Dictionary<int, Club> clubList; // 0x10
	public static int clubID; // 0x18
	public static int[] selectedAmount; // 0x20
	public static bool searched; // 0x28
	public static bool searching; // 0x29
	public static bool searchChanged; // 0x2A
	protected string searchTerm; // 0x18
	private Dictionary<short, Club> results; // 0x20
	private bool isFirstTime; // 0x28

	// Methods

	// RVA: 0x1562188 Offset: 0x1562188 VA: 0x1562188
	private void Start() { }

	// RVA: 0x1562294 Offset: 0x1562294 VA: 0x1562294
	private void Update() { }

	// RVA: 0x1562ABC Offset: 0x1562ABC VA: 0x1562ABC
	public void drawSearchClubScreen() { }

	// RVA: 0x1562EDC Offset: 0x1562EDC VA: 0x1562EDC
	public static void PopulateClubs(int associd) { }

	// RVA: 0x1562740 Offset: 0x1562740 VA: 0x1562740
	public void resetSearch() { }

	// RVA: 0x15629C8 Offset: 0x15629C8 VA: 0x15629C8
	public void resetInput() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F618 Offset: 0xE5F618 VA: 0xE5F618
	// RVA: 0x15626D0 Offset: 0x15626D0 VA: 0x15626D0
	public IEnumerator Search() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F67C Offset: 0xE5F67C VA: 0xE5F67C
	// RVA: 0x1563180 Offset: 0x1563180 VA: 0x1563180
	private IEnumerator GetResults() { }

	// RVA: 0x156321C Offset: 0x156321C VA: 0x156321C
	private void drawSearchResults(Dictionary<short, Club> results) { }

	// RVA: 0x1563D30 Offset: 0x1563D30 VA: 0x1563D30
	public void .ctor() { }

	// RVA: 0x1563DB8 Offset: 0x1563DB8 VA: 0x1563DB8
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F6E0 Offset: 0xE5F6E0 VA: 0xE5F6E0
	// RVA: 0x1563E9C Offset: 0x1563E9C VA: 0x1563E9C
	private void <drawSearchClubScreen>b__13_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BD68 Offset: 0xE3BD68 VA: 0xE3BD68
