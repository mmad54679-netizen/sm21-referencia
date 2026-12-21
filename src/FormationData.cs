using System.Collections.Generic;
using UnityEngine;

public class FormationData : MonoBehaviour
{
	public class FormationDataFor2DPitch
	{
		public int numrows;

		public int numcols;

		public FormationPosData[] positions;

		public FormationDataFor2DPitch()
		{
			throw null;
		}
	}

	public const byte NUM_POSITIONS = 16;

	public const byte GRID_NUM_ROWS = 9;

	public const byte GRID_NUM_COLS = 7;

	public static int PLAYER_POS_GK;

	public static int PLAYER_POS_DL;

	public static int PLAYER_POS_DC;

	public static int PLAYER_POS_DR;

	public static int PLAYER_POS_DML;

	public static int PLAYER_POS_DMC;

	public static int PLAYER_POS_DMR;

	public static int PLAYER_POS_ML;

	public static int PLAYER_POS_MC;

	public static int PLAYER_POS_MR;

	public static int PLAYER_POS_AML;

	public static int PLAYER_POS_AMC;

	public static int PLAYER_POS_AMR;

	public static int PLAYER_POS_FL;

	public static int PLAYER_POS_FC;

	public static int PLAYER_POS_FR;

	public static int[] posarray;

	public static byte[] dbr_formationDisplayOrder;

	public static string[] dbr_formationNames;

	public static string[] dbr_chinaFormationNames;

	public static int[,] g_black_gridpos;

	public static int[,] g_orange_gridpos;

	public static Dictionary<int, List<int>> alternative_positions;

	public static Dictionary<int, int> alternative_positions_strict;

	public static FormationPositionGrid g_formation_grid_position_3_at_the_back;

	public static FormationPositionGrid g_formation_grid_position_4_at_the_back;

	public static Dictionary<byte, byte> formation_num_defenders;

	public static byte[,,] Grid_outtapos_multi;

	public static List<byte> invalidFormationIds;

	public static List<byte> UserFormations;

	public static FormationPosData[][] g_formations;

	public static string GetName(int formationIndex)
	{
		throw null;
	}

	public static FormationDataFor2DPitch GetFormation(int formationid)
	{
		throw null;
	}

	public static void MakeGridPos()
	{
		throw null;
	}

	public static FormationPositionGrid GetFormationPositionGrid(byte formationId)
	{
		throw null;
	}

	public FormationData()
	{
		throw null;
	}

	static FormationData()
	{
		throw null;
	}
}
