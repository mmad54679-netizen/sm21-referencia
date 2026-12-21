// namespace: Newtonsoft.Json
// kind: class
// source: dump.cs lines 375901-375934

public class DefaultJsonNameTable : JsonNameTable // TypeDefIndex: 6732
{
	// Fields
	private static readonly int HashCodeRandomizer; // 0x0
	private int _count; // 0x10
	private DefaultJsonNameTable.Entry[] _entries; // 0x18
	private int _mask; // 0x20

	// Methods

	// RVA: 0x1A53EEC Offset: 0x1A53EEC VA: 0x1A53EEC
	private static void .cctor() { }

	// RVA: 0x1A53F44 Offset: 0x1A53F44 VA: 0x1A53F44
	public void .ctor() { }

	// RVA: 0x1A53FBC Offset: 0x1A53FBC VA: 0x1A53FBC Slot: 4
	public override string Get(char[] key, int start, int length) { }

	// RVA: 0x1A5421C Offset: 0x1A5421C VA: 0x1A5421C
	public string Add(string key) { }

	// RVA: 0x1A543D0 Offset: 0x1A543D0 VA: 0x1A543D0
	private string AddEntry(string str, int hashCode) { }

	// RVA: 0x1A5453C Offset: 0x1A5453C VA: 0x1A5453C
	private void Grow() { }

	// RVA: 0x1A5415C Offset: 0x1A5415C VA: 0x1A5415C
	private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length) { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE12B3C Offset: 0xE12B3C VA: 0xE12B3C
