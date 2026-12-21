// namespace: UnityEngine.SocialPlatforms.Impl
// kind: class
// source: dump.cs lines 295223-295269

public class Score : IScore // TypeDefIndex: 4661
{
	// Fields
	private DateTime m_Date; // 0x10
	private string m_FormattedValue; // 0x18
	private string m_UserID; // 0x20
	private int m_Rank; // 0x28
	[DebuggerBrowsableAttribute] // RVA: 0xDDFAA8 Offset: 0xDDFAA8 VA: 0xDDFAA8
	[CompilerGeneratedAttribute] // RVA: 0xDDFAA8 Offset: 0xDDFAA8 VA: 0xDDFAA8
	private string <leaderboardID>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDDFAE4 Offset: 0xDDFAE4 VA: 0xDDFAE4
	[DebuggerBrowsableAttribute] // RVA: 0xDDFAE4 Offset: 0xDDFAE4 VA: 0xDDFAE4
	private long <value>k__BackingField; // 0x38

	// Properties
	public string leaderboardID { get; set; }
	public long value { get; set; }

	// Methods

	// RVA: 0x2BBDEF8 Offset: 0x2BBDEF8 VA: 0x2BBDEF8
	public void .ctor(string leaderboardID, long value) { }

	// RVA: 0x2BBE7C8 Offset: 0x2BBE7C8 VA: 0x2BBE7C8
	public void .ctor(string leaderboardID, long value, string userID, DateTime date, string formattedValue, int rank) { }

	// RVA: 0x2BBE82C Offset: 0x2BBE82C VA: 0x2BBE82C Slot: 3
	public override string ToString() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC30 Offset: 0xDDFC30 VA: 0xDDFC30
	// RVA: 0x2BBEAF0 Offset: 0x2BBEAF0 VA: 0x2BBEAF0 Slot: 4
	public string get_leaderboardID() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC40 Offset: 0xDDFC40 VA: 0xDDFC40
	// RVA: 0x2BBEAF8 Offset: 0x2BBEAF8 VA: 0x2BBEAF8 Slot: 5
	public void set_leaderboardID(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC50 Offset: 0xDDFC50 VA: 0xDDFC50
	// RVA: 0x2BBEB00 Offset: 0x2BBEB00 VA: 0x2BBEB00 Slot: 6
	public long get_value() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC60 Offset: 0xDDFC60 VA: 0xDDFC60
	// RVA: 0x2BBEB08 Offset: 0x2BBEB08 VA: 0x2BBEB08 Slot: 7
	public void set_value(long value) { }
}

// Namespace: UnityEngine.SocialPlatforms.Impl
