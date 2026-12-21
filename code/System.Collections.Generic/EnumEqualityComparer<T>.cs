// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 146874-146957

internal class EnumEqualityComparer<T> : EqualityComparer<T>, ISerializable // TypeDefIndex: 1508
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 8
	public override bool Equals(T x, T y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871AC4 Offset: 0x2871AC4 VA: 0x2871AC4
	|-EnumEqualityComparer<Int32Enum>.Equals
	|
	|-RVA: 0x2871D54 Offset: 0x2871D54 VA: 0x2871D54
	|-EnumEqualityComparer<UInt32Enum>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override int GetHashCode(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871B24 Offset: 0x2871B24 VA: 0x2871B24
	|-EnumEqualityComparer<Int32Enum>.GetHashCode
	|
	|-RVA: 0x2871DB4 Offset: 0x2871DB4 VA: 0x2871DB4
	|-EnumEqualityComparer<UInt32Enum>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871B68 Offset: 0x2871B68 VA: 0x2871B68
	|-EnumEqualityComparer<Int32Enum>..ctor
	|
	|-RVA: 0x2871DF8 Offset: 0x2871DF8 VA: 0x2871DF8
	|-EnumEqualityComparer<UInt32Enum>..ctor
	*/

	// RVA: -1 Offset: -1
	protected void .ctor(SerializationInfo information, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871B8C Offset: 0x2871B8C VA: 0x2871B8C
	|-EnumEqualityComparer<Int32Enum>..ctor
	|
	|-RVA: 0x2871E1C Offset: 0x2871E1C VA: 0x2871E1C
	|-EnumEqualityComparer<UInt32Enum>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871BB0 Offset: 0x2871BB0 VA: 0x2871BB0
	|-EnumEqualityComparer<Int32Enum>.GetObjectData
	|
	|-RVA: 0x2871E40 Offset: 0x2871E40 VA: 0x2871E40
	|-EnumEqualityComparer<UInt32Enum>.GetObjectData
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871CCC Offset: 0x2871CCC VA: 0x2871CCC
	|-EnumEqualityComparer<Int32Enum>.Equals
	|
	|-RVA: 0x2871F5C Offset: 0x2871F5C VA: 0x2871F5C
	|-EnumEqualityComparer<UInt32Enum>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2871D18 Offset: 0x2871D18 VA: 0x2871D18
	|-EnumEqualityComparer<Int32Enum>.GetHashCode
	|
	|-RVA: 0x2871FA8 Offset: 0x2871FA8 VA: 0x2871FA8
	|-EnumEqualityComparer<UInt32Enum>.GetHashCode
	*/
}

// Namespace: System.Collections.Generic
[Serializable]
