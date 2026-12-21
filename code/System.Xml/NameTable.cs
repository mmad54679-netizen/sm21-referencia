// namespace: System.Xml
// kind: class
// source: dump.cs lines 187857-187889

public class NameTable : XmlNameTable // TypeDefIndex: 1974
{
	// Fields
	private NameTable.Entry[] entries; // 0x10
	private int count; // 0x18
	private int mask; // 0x1C
	private int hashCodeRandomizer; // 0x20

	// Methods

	// RVA: 0x194B56C Offset: 0x194B56C VA: 0x194B56C
	public void .ctor() { }

	// RVA: 0x194B5E4 Offset: 0x194B5E4 VA: 0x194B5E4 Slot: 6
	public override string Add(string key) { }

	// RVA: 0x194B884 Offset: 0x194B884 VA: 0x194B884 Slot: 5
	public override string Add(char[] key, int start, int len) { }

	// RVA: 0x194BAC8 Offset: 0x194BAC8 VA: 0x194BAC8 Slot: 4
	public override string Get(string value) { }

	// RVA: 0x194B760 Offset: 0x194B760 VA: 0x194B760
	private string AddEntry(string str, int hashCode) { }

	// RVA: 0x194BC74 Offset: 0x194BC74 VA: 0x194BC74
	private void Grow() { }

	// RVA: 0x194BA08 Offset: 0x194BA08 VA: 0x194BA08
	private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length) { }
}

// Namespace: 
