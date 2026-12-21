// namespace: (global)
// kind: class
// source: dump.cs lines 475698-475725

public class CupGroup // TypeDefIndex: 9263
{
	// Fields
	public int round; // 0x10
	public int numclubs; // 0x14
	public List<short> clubid; // 0x18
	public List<byte> clubix; // 0x20
	public List<byte> gamespld; // 0x28
	public List<byte> gameswon; // 0x30
	public List<byte> gamesdrawn; // 0x38
	public List<short> goalsfor; // 0x40
	public List<short> goalsagainst; // 0x48
	public List<string> form; // 0x50
	public int numturns; // 0x58
	public List<Turn> turn; // 0x60
	public int leaguedataid; // 0x68
	public int division; // 0x6C

	// Methods

	// RVA: 0x16816D4 Offset: 0x16816D4 VA: 0x16816D4
	public void .ctor() { }

	// RVA: 0x16818D4 Offset: 0x16818D4 VA: 0x16818D4
	public static void Init(CupGroup group, int compID, int groupNum, int numrounds, byte numteams, DateTime startdate) { }
}

// Namespace: 
