// namespace: System.Globalization
// kind: class
// source: dump.cs lines 75119-75193

public sealed class IdnMapping // TypeDefIndex: 764
{
	// Fields
	private bool allow_unassigned; // 0x10
	private bool use_std3; // 0x11
	private Punycode puny; // 0x18

	// Properties
	public bool AllowUnassigned { get; set; }
	public bool UseStd3AsciiRules { get; set; }

	// Methods

	// RVA: 0x242ABE8 Offset: 0x242ABE8 VA: 0x242ABE8
	public void .ctor() { }

	// RVA: 0x242ACC0 Offset: 0x242ACC0 VA: 0x242ACC0
	public bool get_AllowUnassigned() { }

	// RVA: 0x242ACC8 Offset: 0x242ACC8 VA: 0x242ACC8
	public void set_AllowUnassigned(bool value) { }

	// RVA: 0x242ACD4 Offset: 0x242ACD4 VA: 0x242ACD4
	public bool get_UseStd3AsciiRules() { }

	// RVA: 0x242ACDC Offset: 0x242ACDC VA: 0x242ACDC
	public void set_UseStd3AsciiRules(bool value) { }

	// RVA: 0x242ACE8 Offset: 0x242ACE8 VA: 0x242ACE8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x242ADA0 Offset: 0x242ADA0 VA: 0x242ADA0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x242ADBC Offset: 0x242ADBC VA: 0x242ADBC
	public string GetAscii(string unicode) { }

	// RVA: 0x242AF68 Offset: 0x242AF68 VA: 0x242AF68
	public string GetAscii(string unicode, int index) { }

	// RVA: 0x242AE58 Offset: 0x242AE58 VA: 0x242AE58
	public string GetAscii(string unicode, int index, int count) { }

	// RVA: 0x242B00C Offset: 0x242B00C VA: 0x242B00C
	private string Convert(string input, int index, int count, bool toAscii) { }

	// RVA: 0x242B230 Offset: 0x242B230 VA: 0x242B230
	private string ToAscii(string s, int offset) { }

	// RVA: 0x242B99C Offset: 0x242B99C VA: 0x242B99C
	private void VerifyLength(string s, int offset) { }

	// RVA: 0x242B650 Offset: 0x242B650 VA: 0x242B650
	private string NamePrep(string s, int offset) { }

	// RVA: 0x242BA94 Offset: 0x242BA94 VA: 0x242BA94
	private void VerifyProhibitedCharacters(string s, int offset) { }

	// RVA: 0x242B7AC Offset: 0x242B7AC VA: 0x242B7AC
	private void VerifyStd3AsciiRules(string s, int offset) { }

	// RVA: 0x242BCE0 Offset: 0x242BCE0 VA: 0x242BCE0
	public string GetUnicode(string ascii) { }

	// RVA: 0x242BE8C Offset: 0x242BE8C VA: 0x242BE8C
	public string GetUnicode(string ascii, int index) { }

	// RVA: 0x242BD7C Offset: 0x242BD7C VA: 0x242BD7C
	public string GetUnicode(string ascii, int index, int count) { }

	// RVA: 0x242B470 Offset: 0x242B470 VA: 0x242B470
	private string ToUnicode(string s, int offset) { }
}

// Namespace: System.Globalization
