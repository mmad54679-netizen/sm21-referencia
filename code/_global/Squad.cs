// namespace: (global)
// kind: class
// source: dump.cs lines 502043-502131

public class Squad : MonoBehaviour // TypeDefIndex: 9730
{
	// Fields
	public GameObject PlayerCard; // 0x18
	private bool isOwnSquad; // 0x20
	private static GameObject SelectedRow; // 0x0
	private GameObject squadSize; // 0x28
	private int clubID; // 0x30
	private Dictionary<int, bool> firstTeamPlayers; // 0x38
	private int selectedPlayerID; // 0x40
	private string selectedPhotoFileName; // 0x48
	private bool drawPlayerImage; // 0x50
	private GameObject overlayCanvas; // 0x58
	private int sel; // 0x60
	private Squad.SquadTab currentTab; // 0x64
	private SquadList squadList; // 0x68
	public GameObject numberOfPlayersObject; // 0x70

	// Methods

	// RVA: 0x1394160 Offset: 0x1394160 VA: 0x1394160
	public void InitManagedSquadScreen() { }

	// RVA: 0x1394758 Offset: 0x1394758 VA: 0x1394758
	public void InitUnmanagedSquadScreen() { }

	// RVA: 0x13941FC Offset: 0x13941FC VA: 0x13941FC
	public void InitSquadScreen() { }

	// RVA: 0x1394CF8 Offset: 0x1394CF8 VA: 0x1394CF8
	private void ToggleContentView() { }

	// RVA: 0x1395B18 Offset: 0x1395B18 VA: 0x1395B18
	private void DisplayContentView() { }

	// RVA: 0x1395E1C Offset: 0x1395E1C VA: 0x1395E1C
	public void ResetSquadScreen() { }

	// RVA: 0x1395E20 Offset: 0x1395E20 VA: 0x1395E20
	public void ResetSquadScreen(SquadScreenStackOpts opts) { }

	// RVA: 0x13962B4 Offset: 0x13962B4 VA: 0x13962B4
	public void ResetSquadListSort() { }

	// RVA: 0x13962D0 Offset: 0x13962D0 VA: 0x13962D0
	public void DrawSquad(short clubID) { }

	// RVA: 0x1396A50 Offset: 0x1396A50 VA: 0x1396A50
	public void Refresh(Nullable<Squad.SquadTab> tab) { }

	// RVA: 0x1396D48 Offset: 0x1396D48 VA: 0x1396D48
	public short GetClubID() { }

	// RVA: 0x1396D50 Offset: 0x1396D50 VA: 0x1396D50
	private string DebugRGYBCodes() { }

	// RVA: 0x1397064 Offset: 0x1397064 VA: 0x1397064
	private string DebugRGYBCode(string debugString, RGYBCode code) { }

	// RVA: 0x1397204 Offset: 0x1397204 VA: 0x1397204
	private string DebugSquadStatuses() { }

	// RVA: 0x1396B6C Offset: 0x1396B6C VA: 0x1396B6C
	public void setSquadTab(Squad.SquadTab tabName = 0) { }

	// RVA: 0x13983C0 Offset: 0x13983C0 VA: 0x13983C0
	public void ChangeTab(GameObject tab) { }

	// RVA: 0x1398404 Offset: 0x1398404 VA: 0x1398404
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59DF4 Offset: 0xE59DF4 VA: 0xE59DF4
	// RVA: 0x1398414 Offset: 0x1398414 VA: 0x1398414
	private void <InitSquadScreen>b__17_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59E04 Offset: 0xE59E04 VA: 0xE59E04
	// RVA: 0x1398418 Offset: 0x1398418 VA: 0x1398418
	private void <InitSquadScreen>b__17_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59E14 Offset: 0xE59E14 VA: 0xE59E14
	// RVA: 0x139844C Offset: 0x139844C VA: 0x139844C
	private void <InitSquadScreen>b__17_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59E24 Offset: 0xE59E24 VA: 0xE59E24
	// RVA: 0x1398480 Offset: 0x1398480 VA: 0x1398480
	private void <InitSquadScreen>b__17_3() { }
}

// Namespace: 
