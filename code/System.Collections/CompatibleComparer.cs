// namespace: System.Collections
// kind: class
// source: dump.cs lines 98587-98620

internal class CompatibleComparer : IEqualityComparer // TypeDefIndex: 1425
{
	// Fields
	private IComparer _comparer; // 0x10
	private IHashCodeProvider _hcp; // 0x18

	// Properties
	internal IComparer Comparer { get; }
	internal IHashCodeProvider HashCodeProvider { get; }

	// Methods

	// RVA: 0x20CC2B8 Offset: 0x20CC2B8 VA: 0x20CC2B8
	internal void .ctor(IComparer comparer, IHashCodeProvider hashCodeProvider) { }

	// RVA: 0x20CC2F0 Offset: 0x20CC2F0 VA: 0x20CC2F0
	public int Compare(object a, object b) { }

	// RVA: 0x20CC4C4 Offset: 0x20CC4C4 VA: 0x20CC4C4 Slot: 4
	public bool Equals(object a, object b) { }

	// RVA: 0x20CC4E0 Offset: 0x20CC4E0 VA: 0x20CC4E0 Slot: 5
	public int GetHashCode(object obj) { }

	// RVA: 0x20CC5F8 Offset: 0x20CC5F8 VA: 0x20CC5F8
	internal IComparer get_Comparer() { }

	// RVA: 0x20CC600 Offset: 0x20CC600 VA: 0x20CC600
	internal IHashCodeProvider get_HashCodeProvider() { }
}

// Namespace: System.Collections
[DefaultMemberAttribute] // RVA: 0xD938B0 Offset: 0xD938B0 VA: 0xD938B0
[Serializable]
