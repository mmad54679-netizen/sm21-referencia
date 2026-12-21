// namespace: System
// kind: struct
// source: dump.cs lines 3655-3775

public struct ReadOnlySpan<T> // TypeDefIndex: 105
{
	// Fields
	private readonly Pinnable<T> _pinnable; // 0x0
	private readonly IntPtr _byteOffset; // 0x0
	private readonly int _length; // 0x0

	// Properties
	public int Length { get; }
	public T Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF598EC Offset: 0xF598EC VA: 0xF598EC
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0xF59A14 Offset: 0xF59A14 VA: 0xF59A14
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0xF59B3C Offset: 0xF59B3C VA: 0xF59B3C
	|-ReadOnlySpan<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(void* pointer, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF598F4 Offset: 0xF598F4 VA: 0xF598F4
	|-ReadOnlySpan<byte>..ctor
	|
	|-RVA: 0xF59A1C Offset: 0xF59A1C VA: 0xF59A1C
	|-ReadOnlySpan<char>..ctor
	|
	|-RVA: 0xF59B44 Offset: 0xF59B44 VA: 0xF59B44
	|-ReadOnlySpan<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF598FC Offset: 0xF598FC VA: 0xF598FC
	|-ReadOnlySpan<byte>.get_Length
	|
	|-RVA: 0xF59A24 Offset: 0xF59A24 VA: 0xF59A24
	|-ReadOnlySpan<char>.get_Length
	|
	|-RVA: 0xF59B4C Offset: 0xF59B4C VA: 0xF59B4C
	|-ReadOnlySpan<object>.get_Length
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF59904 Offset: 0xF59904 VA: 0xF59904
	|-ReadOnlySpan<byte>.get_Item
	|
	|-RVA: 0xF59A2C Offset: 0xF59A2C VA: 0xF59A2C
	|-ReadOnlySpan<char>.get_Item
	|
	|-RVA: 0xF59B54 Offset: 0xF59B54 VA: 0xF59B54
	|-ReadOnlySpan<object>.get_Item
	*/

	[ObsoleteAttribute] // RVA: 0xD97100 Offset: 0xD97100 VA: 0xD97100
	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5990C Offset: 0xF5990C VA: 0xF5990C
	|-ReadOnlySpan<byte>.Equals
	|
	|-RVA: 0xF59A34 Offset: 0xF59A34 VA: 0xF59A34
	|-ReadOnlySpan<char>.Equals
	|
	|-RVA: 0xF59B5C Offset: 0xF59B5C VA: 0xF59B5C
	|-ReadOnlySpan<object>.Equals
	*/

	[ObsoleteAttribute] // RVA: 0xD97138 Offset: 0xD97138 VA: 0xD97138
	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF59918 Offset: 0xF59918 VA: 0xF59918
	|-ReadOnlySpan<byte>.GetHashCode
	|
	|-RVA: 0xF59A40 Offset: 0xF59A40 VA: 0xF59A40
	|-ReadOnlySpan<char>.GetHashCode
	|
	|-RVA: 0xF59B68 Offset: 0xF59B68 VA: 0xF59B68
	|-ReadOnlySpan<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public ref T DangerousGetPinnableReference() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF59A4C Offset: 0xF59A4C VA: 0xF59A4C
	|-ReadOnlySpan<char>.DangerousGetPinnableReference
	|
	|-RVA: 0xF59924 Offset: 0xF59924 VA: 0xF59924
	|-ReadOnlySpan<byte>.DangerousGetPinnableReference
	|
	|-RVA: 0xF59B74 Offset: 0xF59B74 VA: 0xF59B74
	|-ReadOnlySpan<object>.DangerousGetPinnableReference
	*/
}

// Namespace: System
[DebuggerDisplayAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
[ObsoleteAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
[IsByRefLikeAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
[DefaultMemberAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
[DebuggerTypeProxyAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
[IsReadOnlyAttribute] // RVA: 0xD8D2B0 Offset: 0xD8D2B0 VA: 0xD8D2B0
