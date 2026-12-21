// namespace: System.Collections
// kind: class
// source: dump.cs lines 98557-98586

public sealed class Comparer : IComparer, ISerializable // TypeDefIndex: 1424
{
	// Fields
	private CompareInfo m_compareInfo; // 0x10
	public static readonly Comparer Default; // 0x0
	public static readonly Comparer DefaultInvariant; // 0x8

	// Methods

	// RVA: 0x20CBF08 Offset: 0x20CBF08 VA: 0x20CBF08
	private void .ctor() { }

	// RVA: 0x20CBF30 Offset: 0x20CBF30 VA: 0x20CBF30
	public void .ctor(CultureInfo culture) { }

	// RVA: 0x20CBFE0 Offset: 0x20CBFE0 VA: 0x20CBFE0
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20CAC78 Offset: 0x20CAC78 VA: 0x20CAC78 Slot: 4
	public int Compare(object a, object b) { }

	// RVA: 0x20CC134 Offset: 0x20CC134 VA: 0x20CC134 Slot: 5
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20CC1EC Offset: 0x20CC1EC VA: 0x20CC1EC
	private static void .cctor() { }
}

// Namespace: System.Collections
[Serializable]
