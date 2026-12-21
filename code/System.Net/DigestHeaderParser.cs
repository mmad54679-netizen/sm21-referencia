// namespace: System.Net
// kind: class
// source: dump.cs lines 221012-221064

internal class DigestHeaderParser // TypeDefIndex: 2899
{
	// Fields
	private string header; // 0x10
	private int length; // 0x18
	private int pos; // 0x1C
	private static string[] keywords; // 0x0
	private string[] values; // 0x20

	// Properties
	public string Realm { get; }
	public string Opaque { get; }
	public string Nonce { get; }
	public string Algorithm { get; }
	public string QOP { get; }

	// Methods

	// RVA: 0x1A15D34 Offset: 0x1A15D34 VA: 0x1A15D34
	public void .ctor(string header) { }

	// RVA: 0x1A15DEC Offset: 0x1A15DEC VA: 0x1A15DEC
	public string get_Realm() { }

	// RVA: 0x1A15E20 Offset: 0x1A15E20 VA: 0x1A15E20
	public string get_Opaque() { }

	// RVA: 0x1A15E58 Offset: 0x1A15E58 VA: 0x1A15E58
	public string get_Nonce() { }

	// RVA: 0x1A15E90 Offset: 0x1A15E90 VA: 0x1A15E90
	public string get_Algorithm() { }

	// RVA: 0x1A15EC8 Offset: 0x1A15EC8 VA: 0x1A15EC8
	public string get_QOP() { }

	// RVA: 0x1A15F00 Offset: 0x1A15F00 VA: 0x1A15F00
	public bool Parse() { }

	// RVA: 0x1A16284 Offset: 0x1A16284 VA: 0x1A16284
	private void SkipWhitespace() { }

	// RVA: 0x1A16310 Offset: 0x1A16310 VA: 0x1A16310
	private string GetKey() { }

	// RVA: 0x1A160E8 Offset: 0x1A160E8 VA: 0x1A160E8
	private bool GetKeywordAndValue(out string key, out string value) { }

	// RVA: 0x1A163A4 Offset: 0x1A163A4 VA: 0x1A163A4
	private static void .cctor() { }
}

// Namespace: System.Net
