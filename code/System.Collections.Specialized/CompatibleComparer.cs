// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225672-225712

internal class CompatibleComparer : IEqualityComparer // TypeDefIndex: 3007
{
	// Fields
	private IComparer _comparer; // 0x10
	private static IComparer defaultComparer; // 0x0
	private IHashCodeProvider _hcp; // 0x18
	private static IHashCodeProvider defaultHashProvider; // 0x8

	// Properties
	public IComparer Comparer { get; }
	public IHashCodeProvider HashCodeProvider { get; }
	public static IComparer DefaultComparer { get; }
	public static IHashCodeProvider DefaultHashCodeProvider { get; }

	// Methods

	// RVA: 0x2261C00 Offset: 0x2261C00 VA: 0x2261C00
	internal void .ctor(IComparer comparer, IHashCodeProvider hashCodeProvider) { }

	// RVA: 0x2261C38 Offset: 0x2261C38 VA: 0x2261C38 Slot: 4
	public bool Equals(object a, object b) { }

	// RVA: 0x2261E44 Offset: 0x2261E44 VA: 0x2261E44 Slot: 5
	public int GetHashCode(object obj) { }

	// RVA: 0x2261F5C Offset: 0x2261F5C VA: 0x2261F5C
	public IComparer get_Comparer() { }

	// RVA: 0x2261F64 Offset: 0x2261F64 VA: 0x2261F64
	public IHashCodeProvider get_HashCodeProvider() { }

	// RVA: 0x2261F6C Offset: 0x2261F6C VA: 0x2261F6C
	public static IComparer get_DefaultComparer() { }

	// RVA: 0x2262040 Offset: 0x2262040 VA: 0x2262040
	public static IHashCodeProvider get_DefaultHashCodeProvider() { }
}

// Namespace: System.Collections.Specialized
[DefaultMemberAttribute] // RVA: 0xDA3D20 Offset: 0xDA3D20 VA: 0xDA3D20
[Serializable]
