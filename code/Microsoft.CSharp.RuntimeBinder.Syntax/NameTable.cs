// namespace: Microsoft.CSharp.RuntimeBinder.Syntax
// kind: class
// source: dump.cs lines 368122-368165

internal sealed class NameTable // TypeDefIndex: 6522
{
	// Fields
	private NameTable.Entry[] _entries; // 0x10
	private int _count; // 0x18
	private int _mask; // 0x1C

	// Methods

	// RVA: 0x2BB7A0C Offset: 0x2BB7A0C VA: 0x2BB7A0C
	internal void .ctor() { }

	// RVA: 0x2BB7C24 Offset: 0x2BB7C24 VA: 0x2BB7C24
	public Name Add(string key) { }

	// RVA: 0x2BB7E8C Offset: 0x2BB7E8C VA: 0x2BB7E8C
	public Name Add(string key, int length) { }

	// RVA: 0x2BB7A78 Offset: 0x2BB7A78 VA: 0x2BB7A78
	internal void Add(Name name) { }

	// RVA: 0x2BB7B78 Offset: 0x2BB7B78 VA: 0x2BB7B78
	public Name Lookup(string key) { }

	// RVA: 0x2BB7DDC Offset: 0x2BB7DDC VA: 0x2BB7DDC
	public Name Lookup(string key, int length) { }

	// RVA: 0x2BBA634 Offset: 0x2BBA634 VA: 0x2BBA634
	private static int ComputeHashCode(string key) { }

	// RVA: 0x2BBA7CC Offset: 0x2BBA7CC VA: 0x2BBA7CC
	private static int ComputeHashCode(string key, int length) { }

	// RVA: 0x2BBA848 Offset: 0x2BBA848 VA: 0x2BBA848
	private static bool Equals(string candidate, string key, int length) { }

	// RVA: 0x2BBA6A8 Offset: 0x2BBA6A8 VA: 0x2BBA6A8
	private Name AddEntry(Name name, int hashCode) { }

	// RVA: 0x2BBA924 Offset: 0x2BBA924 VA: 0x2BBA924
	private void Grow() { }
}

// Namespace: 
