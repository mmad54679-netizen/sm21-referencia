// namespace: (global)
// kind: class
// source: dump.cs lines 477307-477354

public class ScoutSearch // TypeDefIndex: 9308
{
	// Fields
	public string searchid; // 0x10
	public int staffid; // 0x18
	public DateTime datestart; // 0x20
	public DateTime dateend; // 0x28
	public int type; // 0x30
	public int[] id; // 0x38
	public int positions; // 0x40
	public bool[] scoutfor; // 0x48
	public int[] attributes; // 0x50
	public int[] age; // 0x58
	public double[] value; // 0x60
	public float[] contractLength; // 0x68
	public int transferStatus; // 0x70
	public int league; // 0x74
	public int country; // 0x78
	public int club; // 0x7C
	public int nationality; // 0x80
	public List<int> countries; // 0x88
	public List<ScoutSearchPlayer> results; // 0x90
	public bool viewed; // 0x98
	public bool deleted; // 0x99

	// Methods

	// RVA: 0x1055490 Offset: 0x1055490 VA: 0x1055490
	public void .ctor() { }

	// RVA: 0x105567C Offset: 0x105567C VA: 0x105567C
	public void FillNewScoutSearch(string searchid, int staffid, int type, int[] id, int positions, bool[] scoutfor) { }

	// RVA: 0x105575C Offset: 0x105575C VA: 0x105575C
	public void FillNewCountryScoutSearch(string searchid, int staffid, int type, ScoutingOptions options) { }

	// RVA: 0x1055900 Offset: 0x1055900 VA: 0x1055900
	public void FillNewPlayerScoutSearch() { }

	// RVA: 0x1055904 Offset: 0x1055904 VA: 0x1055904
	public void FillNewLeagueScoutSearch() { }

	// RVA: 0x1055908 Offset: 0x1055908 VA: 0x1055908
	public void FillNewClubScoutSearch() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39D08 Offset: 0xE39D08 VA: 0xE39D08
