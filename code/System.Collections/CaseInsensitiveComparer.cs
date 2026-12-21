// namespace: System.Collections
// kind: class
// source: dump.cs lines 98403-98429

public class CaseInsensitiveComparer : IComparer // TypeDefIndex: 1421
{
	// Fields
	private CompareInfo m_compareInfo; // 0x10

	// Properties
	public static CaseInsensitiveComparer Default { get; }

	// Methods

	// RVA: 0x20CA9BC Offset: 0x20CA9BC VA: 0x20CA9BC
	public void .ctor() { }

	// RVA: 0x20CAA4C Offset: 0x20CAA4C VA: 0x20CAA4C
	public void .ctor(CultureInfo culture) { }

	// RVA: 0x20CAAFC Offset: 0x20CAAFC VA: 0x20CAAFC
	public static CaseInsensitiveComparer get_Default() { }

	// RVA: 0x20CAB88 Offset: 0x20CAB88 VA: 0x20CAB88 Slot: 4
	public int Compare(object a, object b) { }
}

// Namespace: System.Collections
[ComVisibleAttribute] // RVA: 0xD93838 Offset: 0xD93838 VA: 0xD93838
[ObsoleteAttribute] // RVA: 0xD93838 Offset: 0xD93838 VA: 0xD93838
[Serializable]
