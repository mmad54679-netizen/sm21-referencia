// namespace: System
// kind: class
// source: dump.cs lines 52066-52123

public abstract class StringComparer : IComparer, IEqualityComparer, IComparer<string>, IEqualityComparer<string> // TypeDefIndex: 303
{
	// Fields
	private static readonly StringComparer _invariantCulture; // 0x0
	private static readonly StringComparer _invariantCultureIgnoreCase; // 0x8
	private static readonly StringComparer _ordinal; // 0x10
	private static readonly StringComparer _ordinalIgnoreCase; // 0x18

	// Properties
	public static StringComparer InvariantCultureIgnoreCase { get; }
	public static StringComparer CurrentCultureIgnoreCase { get; }
	public static StringComparer Ordinal { get; }
	public static StringComparer OrdinalIgnoreCase { get; }

	// Methods

	// RVA: 0x2085F00 Offset: 0x2085F00 VA: 0x2085F00
	public static StringComparer get_InvariantCultureIgnoreCase() { }

	// RVA: 0x2085F68 Offset: 0x2085F68 VA: 0x2085F68
	public static StringComparer get_CurrentCultureIgnoreCase() { }

	// RVA: 0x2085FFC Offset: 0x2085FFC VA: 0x2085FFC
	public static StringComparer get_Ordinal() { }

	// RVA: 0x2086064 Offset: 0x2086064 VA: 0x2086064
	public static StringComparer get_OrdinalIgnoreCase() { }

	// RVA: 0x20860CC Offset: 0x20860CC VA: 0x20860CC
	public static StringComparer Create(CultureInfo culture, bool ignoreCase) { }

	// RVA: 0x2086180 Offset: 0x2086180 VA: 0x2086180 Slot: 4
	public int Compare(object x, object y) { }

	// RVA: 0x2086318 Offset: 0x2086318 VA: 0x2086318 Slot: 5
	public bool Equals(object x, object y) { }

	// RVA: 0x20863E8 Offset: 0x20863E8 VA: 0x20863E8 Slot: 6
	public int GetHashCode(object obj) { }

	// RVA: -1 Offset: -1 Slot: 10
	public abstract int Compare(string x, string y);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract bool Equals(string x, string y);

	// RVA: -1 Offset: -1 Slot: 12
	public abstract int GetHashCode(string obj);

	// RVA: 0x20864B4 Offset: 0x20864B4 VA: 0x20864B4
	protected void .ctor() { }

	// RVA: 0x20864BC Offset: 0x20864BC VA: 0x20864BC
	private static void .cctor() { }
}

// Namespace: System
[Serializable]
