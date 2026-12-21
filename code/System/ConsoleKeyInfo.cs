// namespace: System
// kind: struct
// source: dump.cs lines 45297-45331

public struct ConsoleKeyInfo // TypeDefIndex: 190
{
	// Fields
	private char _keyChar; // 0x0
	private ConsoleKey _key; // 0x4
	private ConsoleModifiers _mods; // 0x8

	// Properties
	public char KeyChar { get; }
	public ConsoleKey Key { get; }

	// Methods

	// RVA: 0xF4EB00 Offset: 0xF4EB00 VA: 0xF4EB00
	public void .ctor(char keyChar, ConsoleKey key, bool shift, bool alt, bool control) { }

	// RVA: 0xF4EB14 Offset: 0xF4EB14 VA: 0xF4EB14
	public char get_KeyChar() { }

	// RVA: 0xF4EB1C Offset: 0xF4EB1C VA: 0xF4EB1C
	public ConsoleKey get_Key() { }

	// RVA: 0xF4EB24 Offset: 0xF4EB24 VA: 0xF4EB24 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0xF4EB2C Offset: 0xF4EB2C VA: 0xF4EB2C
	public bool Equals(ConsoleKeyInfo obj) { }

	// RVA: 0xF4EB60 Offset: 0xF4EB60 VA: 0xF4EB60 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System
[FlagsAttribute] // RVA: 0xD8D9EC Offset: 0xD8D9EC VA: 0xD8D9EC
[Serializable]
