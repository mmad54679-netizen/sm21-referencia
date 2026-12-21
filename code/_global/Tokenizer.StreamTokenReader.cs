// namespace: (global)
// kind: class
// source: dump.cs lines 82215-82236

internal class Tokenizer.StreamTokenReader : Tokenizer.ITokenReader // TypeDefIndex: 940
{
	// Fields
	internal StreamReader _in; // 0x10
	internal int _numCharRead; // 0x18

	// Properties
	internal int NumCharEncountered { get; }

	// Methods

	// RVA: 0x207C638 Offset: 0x207C638 VA: 0x207C638
	internal void .ctor(StreamReader input) { }

	// RVA: 0x207CC90 Offset: 0x207CC90 VA: 0x207CC90 Slot: 5
	public virtual int Read() { }

	// RVA: 0x207CCD8 Offset: 0x207CCD8 VA: 0x207CCD8
	internal int get_NumCharEncountered() { }
}

// Namespace: System.Security.Util
