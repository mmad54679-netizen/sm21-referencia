// namespace: (global)
// kind: class
// source: dump.cs lines 474652-474757

public class PlayerSquad // TypeDefIndex: 9242
{
	// Fields
	public static SquadStatusManager SquadStatusManager; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE400F0 Offset: 0xE400F0 VA: 0xE400F0
	private List<int> <players>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE40100 Offset: 0xE40100 VA: 0xE40100
	private List<int> <loanedoutplayers>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE40110 Offset: 0xE40110 VA: 0xE40110
	private readonly SortableClubPlayerList <_sortableplayerlist>k__BackingField; // 0x20

	// Properties
	public List<int> players { get; set; }
	public List<int> loanedoutplayers { get; set; }
	private SortableClubPlayerList _sortableplayerlist { get; }
	public int Count { get; }
	public int Item { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE50370 Offset: 0xE50370 VA: 0xE50370
	// RVA: 0x13F553C Offset: 0x13F553C VA: 0x13F553C
	public List<int> get_players() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50380 Offset: 0xE50380 VA: 0xE50380
	// RVA: 0x13F5544 Offset: 0x13F5544 VA: 0x13F5544
	public void set_players(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50390 Offset: 0xE50390 VA: 0xE50390
	// RVA: 0x13F554C Offset: 0x13F554C VA: 0x13F554C
	public List<int> get_loanedoutplayers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE503A0 Offset: 0xE503A0 VA: 0xE503A0
	// RVA: 0x13F5554 Offset: 0x13F5554 VA: 0x13F5554
	public void set_loanedoutplayers(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE503B0 Offset: 0xE503B0 VA: 0xE503B0
	// RVA: 0x13F555C Offset: 0x13F555C VA: 0x13F555C
	private SortableClubPlayerList get__sortableplayerlist() { }

	// RVA: 0x13F3EA4 Offset: 0x13F3EA4 VA: 0x13F3EA4
	public int get_Count() { }

	// RVA: 0x13F5564 Offset: 0x13F5564 VA: 0x13F5564
	public int get_Item(int key) { }

	// RVA: 0x13F55DC Offset: 0x13F55DC VA: 0x13F55DC
	public byte matchdayratings(int which) { }

	// RVA: 0x13F56A8 Offset: 0x13F56A8 VA: 0x13F56A8
	public static List<int> AllPlayers(short clubID) { }

	// RVA: 0x13F57C0 Offset: 0x13F57C0 VA: 0x13F57C0
	public int IndexOf(int playerId) { }

	// RVA: 0x13F5828 Offset: 0x13F5828 VA: 0x13F5828
	public static PlayerSquad GetPlayers(short clubid) { }

	// RVA: 0x13F5ABC Offset: 0x13F5ABC VA: 0x13F5ABC
	public SortableClubPlayerList GetPlayersAsSortableListStatic() { }

	// RVA: 0x13F5BDC Offset: 0x13F5BDC VA: 0x13F5BDC
	public static List<int> GetLoanedOutPlayers(short clubid) { }

	// RVA: 0x13EF22C Offset: 0x13EF22C VA: 0x13EF22C
	public static void AddPlayer(short clubid, int playerid) { }

	// RVA: 0x13F5CE8 Offset: 0x13F5CE8 VA: 0x13F5CE8
	public static void RemovePlayer(short clubid, int playerid) { }

	// RVA: 0x13F5DD0 Offset: 0x13F5DD0 VA: 0x13F5DD0
	public static void AddLoanedOutPlayer(short parentClubId, int playerId) { }

	// RVA: 0x13F5F40 Offset: 0x13F5F40 VA: 0x13F5F40
	public static void RemoveLoanedOutPlayer(short parentClubId, int playerId) { }

	// RVA: 0x13F6050 Offset: 0x13F6050 VA: 0x13F6050
	public static void Debug(short clubID) { }

	// RVA: 0x13F640C Offset: 0x13F640C VA: 0x13F640C
	public static void Refresh() { }

	// RVA: 0x13F6570 Offset: 0x13F6570 VA: 0x13F6570
	public static void AddTrainingPlayers(short ClubId) { }

	// RVA: 0x13F6634 Offset: 0x13F6634 VA: 0x13F6634
	public static int GetClubNumberOfLoanedInPlayers(short clubId) { }

	// RVA: 0x13F6718 Offset: 0x13F6718 VA: 0x13F6718
	public static bool HasEnoughPlayers(short ClubID, int playerID) { }

	// RVA: 0x13F6878 Offset: 0x13F6878 VA: 0x13F6878
	public int CountPlayersInPosition(int position) { }

	// RVA: 0x13F6A00 Offset: 0x13F6A00 VA: 0x13F6A00
	public void PlayerRetired(int playerID, short clubID) { }

	// RVA: 0x13F5A0C Offset: 0x13F5A0C VA: 0x13F5A0C
	public void .ctor() { }

	// RVA: 0x13F6AFC Offset: 0x13F6AFC VA: 0x13F6AFC
	private static void .cctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xE37D5C Offset: 0xE37D5C VA: 0xE37D5C
