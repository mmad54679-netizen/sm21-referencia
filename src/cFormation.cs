using System.Collections.Generic;
using UnityEngine;

public class cFormation
{
	public class FormationReport
	{
		public cFormationEdges formationEdges;

		public float defensiveSqueeze;

		public bool defendersSprint;

		public float midfieldSqueeze;

		public float midfieldPush;

		public float midfieldSway;

		public float forwardPush;

		public float forwardsTrackback;

		public int playersBehindBall;

		public v2d[] formationPositions;

		public void Clear()
		{
			throw null;
		}

		public FormationReport()
		{
			throw null;
		}
	}

	public class cFormationEdges
	{
		public float backline;

		public float defMidLine;

		public float midLine;

		public float attMidLine;

		public float frontline;

		public float centerL;

		public float centerR;

		public float wideL;

		public float wideR;

		public float wideBackline;

		public void Reset()
		{
			throw null;
		}

		public cFormationEdges()
		{
			throw null;
		}
	}

	public class FormationLines
	{
		public int DMC;

		public int DMLR;

		public int forwards;

		public int attackingMidfielders;

		public int midfielders;

		public int defensiveMidfielders;

		public int defenders;

		public void Reset()
		{
			throw null;
		}

		public FormationLines()
		{
			throw null;
		}
	}

	public class cFormationOptions
	{
		public float jiggleDist;

		public float pullScale;

		public float biasMod;

		public bool destOffside;

		public float maxTime;

		public float speed;

		public List<int> playersToIgnore;

		public cRange pause;

		public bool throwin;

		public bool freeKick;

		public cFormationOptions()
		{
			throw null;
		}
	}

	public class cFormationParams
	{
		public bool isSet;

		public cTeam team;

		public float time;

		public v3d ballPos;

		public string teamInPlay;

		public float attackBias;

		public float defenceBias;

		public void Reset()
		{
			throw null;
		}

		public void Set(cTeam team, float time, v3d ballPos, string teamInPlay, float attackBiasMod = 0f, float defenceBiasMod = 0f)
		{
			throw null;
		}

		public cFormationParams()
		{
			throw null;
		}
	}

	private const float AVERAGE_FORMATION_TIME = 4f;

	private static bool setFormationTargetPos;

	private static bool convertToPitchSpace;

	public static v3d CalculateFormationPosition(cPlayer player, v3d ballPos, cFormationOptions options)
	{
		throw null;
	}

	public static void CalculateKeeperFormationPosition(cPlayer player, v3d ballPos)
	{
		throw null;
	}

	private static void DrawDebugFormationPoint(cPlayer player, Color colour)
	{
		throw null;
	}

	public static float MakeFormationRun(cPlayer player, v3d ballPos, cFormationOptions options)
	{
		throw null;
	}

	public static void CalculateFormations(cTeam attackers, cTeam defenders, v3d ballPos)
	{
		throw null;
	}

	public cFormation()
	{
		throw null;
	}

	static cFormation()
	{
		throw null;
	}
}
