// namespace: System
// kind: struct
// source: dump.cs lines 4271-4310

public struct ValueTuple : IEquatable<ValueTuple>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple> // TypeDefIndex: 111
{
	// Methods

	// RVA: 0xF5FAF8 Offset: 0xF5FAF8 VA: 0xF5FAF8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5FB5C Offset: 0xF5FB5C VA: 0xF5FB5C Slot: 4
	public bool Equals(ValueTuple other) { }

	// RVA: 0xF5FB64 Offset: 0xF5FB64 VA: 0xF5FB64 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }

	// RVA: 0xF5FBC8 Offset: 0xF5FBC8 VA: 0xF5FBC8 Slot: 8
	private int System.IComparable.CompareTo(object other) { }

	// RVA: 0xF5FBD0 Offset: 0xF5FBD0 VA: 0xF5FBD0 Slot: 9
	public int CompareTo(ValueTuple other) { }

	// RVA: 0xF5FBD8 Offset: 0xF5FBD8 VA: 0xF5FBD8 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }

	// RVA: 0xF5FBE0 Offset: 0xF5FBE0 VA: 0xF5FBE0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5FBE8 Offset: 0xF5FBE8 VA: 0xF5FBE8 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }

	// RVA: 0xF5FBF0 Offset: 0xF5FBF0 VA: 0xF5FBF0 Slot: 3
	public override string ToString() { }

	// RVA: 0x2856684 Offset: 0x2856684 VA: 0x2856684
	internal static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x2856710 Offset: 0x2856710 VA: 0x2856710
	internal static int CombineHashCodes(int h1, int h2, int h3) { }
}

// Namespace: System
[Serializable]
