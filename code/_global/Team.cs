// namespace: (global)
// kind: class
// source: dump.cs lines 503137-503239

public class Team // TypeDefIndex: 9763
{
	// Fields
	public short clubid; // 0x10
	public int aim; // 0x14
	public int[] lineup; // 0x18
	public byte[] plyrating; // 0x20
	public byte[] shirtnum; // 0x28
	public byte[] fitness; // 0x30
	public byte[] morale; // 0x38
	public byte formationid; // 0x40
	public byte tacklingstyle; // 0x41
	public byte mentality; // 0x42
	public byte passingstyleid; // 0x43
	public byte attackingstyle; // 0x44
	public byte tempoid; // 0x45
	public byte pressingid; // 0x46
	public bool counterattack; // 0x47
	public bool menbehindball; // 0x48
	public bool tightmarking; // 0x49
	public bool playoffside; // 0x4A
	public bool useplaymaker; // 0x4B
	public bool usetargetman; // 0x4C
	public byte captain; // 0x4D
	public byte penaltytaker; // 0x4E
	public byte deadballtakerleft; // 0x4F
	public byte deadballtakerright; // 0x50
	public byte cornertakerleft; // 0x51
	public byte cornertakerright; // 0x52
	public byte playmaker; // 0x53
	public byte targetman; // 0x54
	public byte width; // 0x55
	public byte backline; // 0x56
	public byte creativity; // 0x57
	public byte attforwards; // 0x58
	public byte attmidfielders; // 0x59
	public byte attwingers; // 0x5A
	public int[] plyrinst; // 0x60
	public int[] playerRoles; // 0x68

	// Methods

	// RVA: 0x157E414 Offset: 0x157E414 VA: 0x157E414
	public void .ctor() { }

	// RVA: 0x157E534 Offset: 0x157E534 VA: 0x157E534
	public static byte PickFormation(short clubid) { }

	// RVA: 0x157E61C Offset: 0x157E61C VA: 0x157E61C
	public static byte GetCounterFormation(byte formationID, bool attacking) { }

	// RVA: 0x157E6D0 Offset: 0x157E6D0 VA: 0x157E6D0
	public static bool CanSetBestTeamIgnoringAvailabililty(short clubID) { }

	// RVA: 0x157E820 Offset: 0x157E820 VA: 0x157E820
	public static void SetBestTeamIgnoreAvailability(Team tm, short clubID) { }

	// RVA: 0x1580A9C Offset: 0x1580A9C VA: 0x1580A9C
	public static void PickTeam(Team tm, int formationid, int strength) { }

	// RVA: 0x157E878 Offset: 0x157E878 VA: 0x157E878
	public static void PickTeam(Team tm, int formationid, int strength, int compType, int compID, bool justFirstTeam, bool ignoreAvailability = False) { }

	// RVA: 0x1580AB0 Offset: 0x1580AB0 VA: 0x1580AB0
	public static int PickBestReplacementPlayer(int playerID) { }

	// RVA: 0x1580E7C Offset: 0x1580E7C VA: 0x1580E7C
	public static void replaceSubstitutePlayer(int playerID) { }

	// RVA: 0x1581048 Offset: 0x1581048 VA: 0x1581048
	public static int ReplaceDuplicate(int PlayerID) { }

	// RVA: 0x1581300 Offset: 0x1581300 VA: 0x1581300
	public static void PickTactics(Team tm, int tmix, bool quickload, int oppTeamRatingDiff) { }

	// RVA: 0x1581F24 Offset: 0x1581F24 VA: 0x1581F24
	public static Constants.TacticChange ChangeTactics(int time, int homescore, int awayscore, int tmix) { }

	// RVA: 0x1582934 Offset: 0x1582934 VA: 0x1582934
	public static int GetBestSub(int tmix, int plyoff_plyix) { }

	// RVA: 0x1582DF4 Offset: 0x1582DF4 VA: 0x1582DF4
	public static void LoadTeam(Team tm, int tmix, short clubid, bool quickload, int strength, int aim) { }

	// RVA: 0x1582E24 Offset: 0x1582E24 VA: 0x1582E24
	public static void LoadTeam(Team tm, int tmix, short clubid, bool quickload, int strength, int aim, int fixtureCompType, int fixtureCompID, int oppTeamRatingDiff) { }

	// RVA: 0x1582C6C Offset: 0x1582C6C VA: 0x1582C6C
	public static bool IsFitToPlay(int plyix) { }

	// RVA: 0x15815AC Offset: 0x15815AC VA: 0x15815AC
	public static Constants.TacticChange SetTmInstructions(int tmix, int timeseg, int gamestate) { }

	// RVA: 0x15819C4 Offset: 0x15819C4 VA: 0x15819C4
	public static int SetPlyInstructions(Team tm) { }

	// RVA: 0x15837A0 Offset: 0x15837A0 VA: 0x15837A0
	public static int GetStrength(short clubid) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A348 Offset: 0xE3A348 VA: 0xE3A348
[Serializable]
