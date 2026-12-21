// namespace: (global)
// kind: class
// source: dump.cs lines 516191-516250

internal class SquadNumberModal : MonoBehaviour // TypeDefIndex: 10087
{
	// Fields
	public static GameObject Modal; // 0x0
	public static Dictionary<byte, int> unavailableNumbers; // 0x8
	public static List<byte> availableNumbers; // 0x10
	public static List<int> playersToSet; // 0x18
	public static short clubID; // 0x20
	public static int selectedPlayer; // 0x24

	// Methods

	// RVA: 0x1899438 Offset: 0x1899438 VA: 0x1899438
	public static void InitiateSquadNumberModal(GameObject modal, int playerFromInbox = 0, byte activeTab = 0, List<int> lineup) { }

	// RVA: 0x189AB18 Offset: 0x189AB18 VA: 0x189AB18
	public static void DrawTab(byte tab, GameObject undo) { }

	// RVA: 0x189B328 Offset: 0x189B328 VA: 0x189B328
	public static void DrawRows(byte low, byte high, GameObject container) { }

	// RVA: 0x189BF34 Offset: 0x189BF34 VA: 0x189BF34
	public static GameObject GetShirtContainer(byte squadNo) { }

	// RVA: 0x189BC88 Offset: 0x189BC88 VA: 0x189BC88
	public static GameObject GetShirtObject(GameObject container, byte squadNo) { }

	// RVA: 0x189C100 Offset: 0x189C100 VA: 0x189C100
	public static void RemoveNumber(int player, byte number, GameObject shirt) { }

	// RVA: 0x189C8E0 Offset: 0x189C8E0 VA: 0x189C8E0
	public static void AutoPick() { }

	// RVA: 0x189D994 Offset: 0x189D994 VA: 0x189D994
	public static void CheckDuplicateValues() { }

	// RVA: 0x189DD08 Offset: 0x189DD08 VA: 0x189DD08
	public static void Clear() { }

	// RVA: 0x189F1D8 Offset: 0x189F1D8 VA: 0x189F1D8
	public static void Submit() { }

	// RVA: 0x189DAF4 Offset: 0x189DAF4 VA: 0x189DAF4
	public static bool IsContatinerActive(byte squadNo) { }

	// RVA: 0x189F788 Offset: 0x189F788 VA: 0x189F788
	public static void SetPlayerNumber(byte shirtNo, bool replace, GameObject shirt) { }

	// RVA: 0x18A0B38 Offset: 0x18A0B38 VA: 0x18A0B38
	public static void UndoChanges(List<int> lineup) { }

	// RVA: 0x18A1EDC Offset: 0x18A1EDC VA: 0x18A1EDC
	public void .ctor() { }

	// RVA: 0x18A1EE4 Offset: 0x18A1EE4 VA: 0x18A1EE4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3AF38 Offset: 0xE3AF38 VA: 0xE3AF38
