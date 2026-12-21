// namespace: (global)
// kind: class
// source: dump.cs lines 463048-463107

public class FormationData : MonoBehaviour // TypeDefIndex: 8964
{
	// Fields
	public const byte NUM_POSITIONS = 16;
	public const byte GRID_NUM_ROWS = 9;
	public const byte GRID_NUM_COLS = 7;
	public static int PLAYER_POS_GK; // 0x0
	public static int PLAYER_POS_DL; // 0x4
	public static int PLAYER_POS_DC; // 0x8
	public static int PLAYER_POS_DR; // 0xC
	public static int PLAYER_POS_DML; // 0x10
	public static int PLAYER_POS_DMC; // 0x14
	public static int PLAYER_POS_DMR; // 0x18
	public static int PLAYER_POS_ML; // 0x1C
	public static int PLAYER_POS_MC; // 0x20
	public static int PLAYER_POS_MR; // 0x24
	public static int PLAYER_POS_AML; // 0x28
	public static int PLAYER_POS_AMC; // 0x2C
	public static int PLAYER_POS_AMR; // 0x30
	public static int PLAYER_POS_FL; // 0x34
	public static int PLAYER_POS_FC; // 0x38
	public static int PLAYER_POS_FR; // 0x3C
	public static int[] posarray; // 0x40
	public static byte[] dbr_formationDisplayOrder; // 0x48
	public static string[] dbr_formationNames; // 0x50
	public static string[] dbr_chinaFormationNames; // 0x58
	public static int[,] g_black_gridpos; // 0x60
	public static int[,] g_orange_gridpos; // 0x68
	public static Dictionary<int, List<int>> alternative_positions; // 0x70
	public static Dictionary<int, int> alternative_positions_strict; // 0x78
	public static FormationPositionGrid g_formation_grid_position_3_at_the_back; // 0x80
	public static FormationPositionGrid g_formation_grid_position_4_at_the_back; // 0x88
	public static Dictionary<byte, byte> formation_num_defenders; // 0x90
	public static byte[,,] Grid_outtapos_multi; // 0x98
	public static List<byte> invalidFormationIds; // 0xA0
	public static List<byte> UserFormations; // 0xA8
	public static FormationPosData[][] g_formations; // 0xB0

	// Methods

	// RVA: 0x17F3828 Offset: 0x17F3828 VA: 0x17F3828
	public static string GetName(int formationIndex) { }

	// RVA: 0x17F3D64 Offset: 0x17F3D64 VA: 0x17F3D64
	public static FormationData.FormationDataFor2DPitch GetFormation(int formationid) { }

	// RVA: 0x17F3E3C Offset: 0x17F3E3C VA: 0x17F3E3C
	public static void MakeGridPos() { }

	// RVA: 0x17F4058 Offset: 0x17F4058 VA: 0x17F4058
	public static FormationPositionGrid GetFormationPositionGrid(byte formationId) { }

	// RVA: 0x17F419C Offset: 0x17F419C VA: 0x17F419C
	public void .ctor() { }

	// RVA: 0x17F41A4 Offset: 0x17F41A4 VA: 0x17F41A4
	private static void .cctor() { }
}

// Namespace: 
