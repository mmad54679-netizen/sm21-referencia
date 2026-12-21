// namespace: System.Xml
// kind: class
// source: dump.cs lines 178022-178039

internal abstract class IncrementalReadDecoder // TypeDefIndex: 1827
{
	// Properties
	internal abstract bool IsFull { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	internal abstract bool get_IsFull();

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract int Decode(char[] chars, int startPos, int len);

	// RVA: 0x194B53C Offset: 0x194B53C VA: 0x194B53C
	protected void .ctor() { }
}

// Namespace: System.Xml
