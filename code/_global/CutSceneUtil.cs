// namespace: (global)
// kind: class
// source: dump.cs lines 444517-444551

public class CutSceneUtil // TypeDefIndex: 8468
{
	// Fields
	private const float REAL_PITCH_W_SCALE = 1;
	private const float REAL_PITCH_L_SCALE = 1;
	private const float REAL_PITCH_H_SCALE = 1;
	private const float REAL_PITCH_W_OFFSET = 0;
	private const float REAL_PITCH_L_OFFSET = 0;
	private const float REAL_PITCH_H_OFFSET = -0.05;

	// Methods

	// RVA: 0x12BBDA4 Offset: 0x12BBDA4 VA: 0x12BBDA4
	public static Vector3 GetClosestPosToPointOnRect(Vector3 point, Vector3 bounds) { }

	// RVA: 0x12BBFD8 Offset: 0x12BBFD8 VA: 0x12BBFD8
	public static Vector3 PitchToScreen(v3d v, Vector3 local_pos, Vector3 local_scale, bool useHeight = False) { }

	// RVA: 0x12BC078 Offset: 0x12BC078 VA: 0x12BC078
	public static Vector3 PitchToScreen(Vector3 v, Vector3 local_pos, Vector3 local_scale, bool useHeight = False, bool makeNew = True) { }

	// RVA: 0x12BC100 Offset: 0x12BC100 VA: 0x12BC100
	public static List<int> GetLineupIndices(SeFixtureInfo.SeFixtureInfoTeamData info) { }

	// RVA: 0x12BC4D0 Offset: 0x12BC4D0 VA: 0x12BC4D0
	public static void MutePlayableDirectorTrack(PlayableDirector director, string which, bool muted) { }

	// RVA: 0x12BC880 Offset: 0x12BC880 VA: 0x12BC880
	public static void MutePlayableDirectorTracksThatStartsWith(PlayableDirector director, string which, bool muted) { }

	// RVA: 0x12BCC3C Offset: 0x12BCC3C VA: 0x12BCC3C
	public void .ctor() { }
}

// Namespace: 
