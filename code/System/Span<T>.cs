// namespace: System
// kind: struct
// source: dump.cs lines 3776-3858

public struct Span<T> // TypeDefIndex: 106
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
	|-RVA: 0xF5B1CC Offset: 0xF5B1CC VA: 0xF5B1CC
	|-Span<byte>..ctor
	|
	|-RVA: 0xF5B1FC Offset: 0xF5B1FC VA: 0xF5B1FC
	|-Span<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B1D4 Offset: 0xF5B1D4 VA: 0xF5B1D4
	|-Span<byte>.get_Length
	|
	|-RVA: 0xF5B204 Offset: 0xF5B204 VA: 0xF5B204
	|-Span<object>.get_Length
	*/

	// RVA: -1 Offset: -1
	public ref T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B1DC Offset: 0xF5B1DC VA: 0xF5B1DC
	|-Span<byte>.get_Item
	|
	|-RVA: 0xF5B20C Offset: 0xF5B20C VA: 0xF5B20C
	|-Span<object>.get_Item
	*/

	[ObsoleteAttribute] // RVA: 0xD97170 Offset: 0xD97170 VA: 0xD97170
	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B1E4 Offset: 0xF5B1E4 VA: 0xF5B1E4
	|-Span<byte>.Equals
	|
	|-RVA: 0xF5B214 Offset: 0xF5B214 VA: 0xF5B214
	|-Span<object>.Equals
	*/

	[ObsoleteAttribute] // RVA: 0xD971A8 Offset: 0xD971A8 VA: 0xD971A8
	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B1F0 Offset: 0xF5B1F0 VA: 0xF5B1F0
	|-Span<byte>.GetHashCode
	|
	|-RVA: 0xF5B220 Offset: 0xF5B220 VA: 0xF5B220
	|-Span<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public static Span<T> op_Implicit(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5364 Offset: 0x24C5364 VA: 0x24C5364
	|-Span<byte>.op_Implicit
	|
	|-RVA: 0x24C5844 Offset: 0x24C5844 VA: 0x24C5844
	|-Span<object>.op_Implicit
	*/
}

// Namespace: System
