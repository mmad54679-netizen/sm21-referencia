// namespace: Common
// kind: class
// source: dump.cs lines 555314-555345

public sealed class JSONTokener // TypeDefIndex: 11005
{
	// Fields
	private string ins; // 0x10
	public Hashtable nameValuePairs; // 0x18
	private int pos; // 0x20

	// Methods

	// RVA: 0x11F2938 Offset: 0x11F2938 VA: 0x11F2938
	public void .ctor(string ins) { }

	// RVA: 0x11F29B4 Offset: 0x11F29B4 VA: 0x11F29B4
	public object nextValue() { }

	// RVA: 0x11F2A10 Offset: 0x11F2A10 VA: 0x11F2A10
	private int nextCleanInternal() { }

	// RVA: 0x11F2F04 Offset: 0x11F2F04 VA: 0x11F2F04
	private void skipToEndOfLine() { }

	// RVA: 0x11F2D34 Offset: 0x11F2D34 VA: 0x11F2D34
	public string nextString(char quote) { }

	// RVA: 0x11F2FA0 Offset: 0x11F2FA0 VA: 0x11F2FA0
	private char readEscapeCharacter() { }

	// RVA: 0x11F2BA4 Offset: 0x11F2BA4 VA: 0x11F2BA4
	private SFJSONObject readObject() { }
}

// Namespace: DigitalRuby.Threading
