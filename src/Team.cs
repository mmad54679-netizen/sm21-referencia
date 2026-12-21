using System;
using System.Collections.Generic;

public class Team
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, bool> _003C_003E9__42_0;

		public static Comparison<KeyValuePair<int, byte>> _003C_003E9__42_1;

		public static Func<KeyValuePair<int, byte>, int> _003C_003E9__42_2;

		public static Func<KeyValuePair<int, byte>, byte> _003C_003E9__42_3;

		public static Comparison<KeyValuePair<int, byte>> _003C_003E9__42_4;

		public static Func<KeyValuePair<int, byte>, int> _003C_003E9__42_5;

		public static Func<KeyValuePair<int, byte>, byte> _003C_003E9__42_6;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CPickTeam_003Eb__42_0(int i)
		{
			throw null;
		}

		internal int _003CPickTeam_003Eb__42_1(KeyValuePair<int, byte> i, KeyValuePair<int, byte> j)
		{
			throw null;
		}

		internal int _003CPickTeam_003Eb__42_2(KeyValuePair<int, byte> i)
		{
			throw null;
		}

		internal byte _003CPickTeam_003Eb__42_3(KeyValuePair<int, byte> i)
		{
			throw null;
		}

		internal int _003CPickTeam_003Eb__42_4(KeyValuePair<int, byte> i, KeyValuePair<int, byte> j)
		{
			throw null;
		}

		internal int _003CPickTeam_003Eb__42_5(KeyValuePair<int, byte> i)
		{
			throw null;
		}

		internal byte _003CPickTeam_003Eb__42_6(KeyValuePair<int, byte> i)
		{
			throw null;
		}
	}

	public short clubid;

	public int aim;

	public int[] lineup;

	public byte[] plyrating;

	public byte[] shirtnum;

	public byte[] fitness;

	public byte[] morale;

	public byte formationid;

	public byte tacklingstyle;

	public byte mentality;

	public byte passingstyleid;

	public byte attackingstyle;

	public byte tempoid;

	public byte pressingid;

	public bool counterattack;

	public bool menbehindball;

	public bool tightmarking;

	public bool playoffside;

	public bool useplaymaker;

	public bool usetargetman;

	public byte captain;

	public byte penaltytaker;

	public byte deadballtakerleft;

	public byte deadballtakerright;

	public byte cornertakerleft;

	public byte cornertakerright;

	public byte playmaker;

	public byte targetman;

	public byte width;

	public byte backline;

	public byte creativity;

	public byte attforwards;

	public byte attmidfielders;

	public byte attwingers;

	public int[] plyrinst;

	public int[] playerRoles;

	public Team()
	{
		throw null;
	}

	public static byte PickFormation(short clubid)
	{
		throw null;
	}

	public static byte GetCounterFormation(byte formationID, bool attacking)
	{
		throw null;
	}

	public static bool CanSetBestTeamIgnoringAvailabililty(short clubID)
	{
		throw null;
	}

	public static void SetBestTeamIgnoreAvailability(Team tm, short clubID)
	{
		throw null;
	}

	public static void PickTeam(Team tm, int formationid, int strength)
	{
		throw null;
	}

	public static void PickTeam(Team tm, int formationid, int strength, int compType, int compID, bool justFirstTeam, bool ignoreAvailability = false)
	{
		throw null;
	}

	public static int PickBestReplacementPlayer(int playerID)
	{
		throw null;
	}

	public static void replaceSubstitutePlayer(int playerID)
	{
		throw null;
	}

	public static int ReplaceDuplicate(int PlayerID)
	{
		throw null;
	}

	public static void PickTactics(Team tm, int tmix, bool quickload, int oppTeamRatingDiff)
	{
		throw null;
	}

	public static Constants.TacticChange ChangeTactics(int time, int homescore, int awayscore, int tmix)
	{
		throw null;
	}

	public static int GetBestSub(int tmix, int plyoff_plyix)
	{
		throw null;
	}

	public static void LoadTeam(Team tm, int tmix, short clubid, bool quickload, int strength, int aim)
	{
		throw null;
	}

	public static void LoadTeam(Team tm, int tmix, short clubid, bool quickload, int strength, int aim, int fixtureCompType, int fixtureCompID, int oppTeamRatingDiff)
	{
		throw null;
	}

	public static bool IsFitToPlay(int plyix)
	{
		throw null;
	}

	public static Constants.TacticChange SetTmInstructions(int tmix, int timeseg, int gamestate)
	{
		throw null;
	}

	public static int SetPlyInstructions(Team tm)
	{
		throw null;
	}

	public static int GetStrength(short clubid)
	{
		throw null;
	}
}
