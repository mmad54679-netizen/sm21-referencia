// namespace: System
// kind: class
// source: dump.cs lines 57720-57762

internal class TermInfoReader // TypeDefIndex: 399
{
	// Fields
	private short boolSize; // 0x10
	private short numSize; // 0x12
	private short strOffsets; // 0x14
	private byte[] buffer; // 0x18
	private int booleansOffset; // 0x20

	// Methods

	// RVA: 0x237261C Offset: 0x237261C VA: 0x237261C
	public void .ctor(string term, string filename) { }

	// RVA: 0x23729F8 Offset: 0x23729F8 VA: 0x23729F8
	public void .ctor(string term, byte[] buffer) { }

	// RVA: 0x2372858 Offset: 0x2372858 VA: 0x2372858
	private void ReadHeader(byte[] buffer, ref int position) { }

	// RVA: 0x23729B8 Offset: 0x23729B8 VA: 0x23729B8
	private void ReadNames(byte[] buffer, ref int position) { }

	// RVA: 0x2372B9C Offset: 0x2372B9C VA: 0x2372B9C
	public int Get(TermInfoNumbers number) { }

	// RVA: 0x2372C00 Offset: 0x2372C00 VA: 0x2372C00
	public string Get(TermInfoStrings tstr) { }

	// RVA: 0x2372C98 Offset: 0x2372C98 VA: 0x2372C98
	public byte[] GetStringBytes(TermInfoStrings tstr) { }

	// RVA: 0x2372AB4 Offset: 0x2372AB4 VA: 0x2372AB4
	private short GetInt16(byte[] buffer, int offset) { }

	// RVA: 0x2372B10 Offset: 0x2372B10 VA: 0x2372B10
	private string GetString(byte[] buffer, int offset) { }

	// RVA: 0x2372D30 Offset: 0x2372D30 VA: 0x2372D30
	private byte[] GetStringBytes(byte[] buffer, int offset) { }
}

// Namespace: System
