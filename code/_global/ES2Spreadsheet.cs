// namespace: (global)
// kind: class
// source: dump.cs lines 414973-415021

public class ES2Spreadsheet // TypeDefIndex: 7684
{
	// Fields
	private List<ES2SpreadsheetRow> sheet; // 0x10
	public bool append; // 0x18
	private static byte[] comma; // 0x0
	private static byte[] newline; // 0x8

	// Properties
	public string Item { get; set; }

	// Methods

	// RVA: 0x222F85C Offset: 0x222F85C VA: 0x222F85C
	public void .ctor() { }

	// RVA: 0x222F9E8 Offset: 0x222F9E8 VA: 0x222F9E8
	public void SetCell(int col, int row, object value) { }

	// RVA: 0x222FC98 Offset: 0x222FC98 VA: 0x222FC98
	public string GetCell(int col, int row) { }

	// RVA: 0x222FB0C Offset: 0x222FB0C VA: 0x222FB0C
	private void SizeSpreadsheetToFitRow(int row) { }

	// RVA: 0x222FD70 Offset: 0x222FD70 VA: 0x222FD70
	public void Save(string path) { }

	// RVA: 0x222FDE0 Offset: 0x222FDE0 VA: 0x222FDE0
	public void Save(string path, ES2Settings settings) { }

	// RVA: 0x222F8F0 Offset: 0x222F8F0 VA: 0x222F8F0
	private static void GetCharacterConstants() { }

	// RVA: 0x22300BC Offset: 0x22300BC VA: 0x22300BC
	public string get_Item(int col, int row) { }

	// RVA: 0x22300C0 Offset: 0x22300C0 VA: 0x22300C0
	public void set_Item(int col, int row, string value) { }

	// RVA: 0x22300C4 Offset: 0x22300C4 VA: 0x22300C4 Slot: 3
	public override string ToString() { }

	// RVA: 0x22301D8 Offset: 0x22301D8 VA: 0x22301D8
	private static void .cctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xE296C0 Offset: 0xE296C0 VA: 0xE296C0
