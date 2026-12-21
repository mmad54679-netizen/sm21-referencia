// namespace: System.Xml
// kind: class
// source: dump.cs lines 177219-177247

internal class BitStack // TypeDefIndex: 1802
{
	// Fields
	private uint[] bitStack; // 0x10
	private int stackPos; // 0x18
	private uint curr; // 0x1C

	// Methods

	// RVA: 0x1EF620C Offset: 0x1EF620C VA: 0x1EF620C
	public void .ctor() { }

	// RVA: 0x1EF6238 Offset: 0x1EF6238 VA: 0x1EF6238
	public void PushBit(bool bit) { }

	// RVA: 0x1EF6368 Offset: 0x1EF6368 VA: 0x1EF6368
	public bool PopBit() { }

	// RVA: 0x1EF63EC Offset: 0x1EF63EC VA: 0x1EF63EC
	public bool PeekBit() { }

	// RVA: 0x1EF6274 Offset: 0x1EF6274 VA: 0x1EF6274
	private void PushCurr() { }

	// RVA: 0x1EF639C Offset: 0x1EF639C VA: 0x1EF639C
	private void PopCurr() { }
}

// Namespace: System.Xml
