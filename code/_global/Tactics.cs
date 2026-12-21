// namespace: (global)
// kind: class
// source: dump.cs lines 502186-502235

public class Tactics : MonoBehaviour // TypeDefIndex: 9733
{
	// Fields
	public static Dictionary<byte, string> tacklingStyles; // 0x0
	public static Dictionary<byte, string> passingStyles; // 0x8
	public static Dictionary<byte, string> tempoStyle; // 0x10
	public static Dictionary<byte, string> widthStyle; // 0x18
	public static Dictionary<byte, string> mentalityStyle; // 0x20
	public static Dictionary<byte, string> attackingStyle; // 0x28
	public static Dictionary<byte, string> pressingStyle; // 0x30
	public static Dictionary<byte, string> creativeStyle; // 0x38
	public static Dictionary<byte, string> forwardsInstruction; // 0x40
	public static Dictionary<byte, string> midfieldersInstruction; // 0x48
	public static Dictionary<byte, string> wingersInstruction; // 0x50
	public static Dictionary<byte, string> backLineStyle; // 0x58
	public static string[,] formationPositionNames; // 0x60
	public static Constants.PlayerPosition[,] formationPositions; // 0x68
	public static Dictionary<Tactics.TacticalPos, Tactics.PlayerRoles[]> AvailableRoles; // 0x70

	// Methods

	// RVA: 0x125D744 Offset: 0x125D744 VA: 0x125D744
	public static string GetFormationPositionName(int[] formationValues) { }

	// RVA: 0x125D804 Offset: 0x125D804 VA: 0x125D804
	public static Constants.PlayerPosition GetFormationPosition(int[] formationValues) { }

	// RVA: 0x125D8C4 Offset: 0x125D8C4 VA: 0x125D8C4
	public static float GetRoleThreat(Tactics.TacticalPos tacticalPos) { }

	// RVA: 0x125D8E8 Offset: 0x125D8E8 VA: 0x125D8E8
	public static Tactics.TacticalPos GetTacticalPosFromPosition(int[] formationValues) { }

	// RVA: 0x125DA88 Offset: 0x125DA88 VA: 0x125DA88
	public static string GetRoleName(Tactics.PlayerRoles instruction) { }

	// RVA: 0x125DB14 Offset: 0x125DB14 VA: 0x125DB14
	public static string GetRoleSpriteName(Tactics.PlayerRoles instruction) { }

	// RVA: 0x125DB7C Offset: 0x125DB7C VA: 0x125DB7C
	public static Tactics.PosPriority GetMarkingPosPriority(Tactics.TacticalPos yourTacticalPos, Tactics.TacticalPos oppTacticalPos) { }

	// RVA: 0x125DC50 Offset: 0x125DC50 VA: 0x125DC50
	public void .ctor() { }

	// RVA: 0x125DC58 Offset: 0x125DC58 VA: 0x125DC58
	private static void .cctor() { }
}

// Namespace: 
