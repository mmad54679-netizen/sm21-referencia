// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 96715-96786

internal static class Unsafe // TypeDefIndex: 1360
{
	// Methods

	// RVA: -1 Offset: -1
	public static ref T Add<T>(ref T source, int elementOffset) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F40BD4 Offset: 0x1F40BD4 VA: 0x1F40BD4
	|-Unsafe.Add<byte>
	|
	|-RVA: 0x1F40BDC Offset: 0x1F40BDC VA: 0x1F40BDC
	|-Unsafe.Add<char>
	|
	|-RVA: 0x1F40BE4 Offset: 0x1F40BE4 VA: 0x1F40BE4
	|-Unsafe.Add<object>
	*/

	// RVA: -1 Offset: -1
	public static ref T AddByteOffset<T>(ref T source, IntPtr byteOffset) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F40BEC Offset: 0x1F40BEC VA: 0x1F40BEC
	|-Unsafe.AddByteOffset<byte>
	|
	|-RVA: 0x1F40BF4 Offset: 0x1F40BF4 VA: 0x1F40BF4
	|-Unsafe.AddByteOffset<char>
	|
	|-RVA: 0x1F40BFC Offset: 0x1F40BFC VA: 0x1F40BFC
	|-Unsafe.AddByteOffset<object>
	*/

	// RVA: -1 Offset: -1
	public static T As<T>(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723060 Offset: 0x1723060 VA: 0x1723060
	|-Unsafe.As<object>
	*/

	// RVA: -1 Offset: -1
	public static ref T AsRef<T>(void* source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F40C04 Offset: 0x1F40C04 VA: 0x1F40C04
	|-Unsafe.AsRef<byte>
	|
	|-RVA: 0x1F40C08 Offset: 0x1F40C08 VA: 0x1F40C08
	|-Unsafe.AsRef<char>
	|
	|-RVA: 0x1F40C0C Offset: 0x1F40C0C VA: 0x1F40C0C
	|-Unsafe.AsRef<object>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr ByteOffset<T>(ref T origin, ref T target) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB82AC Offset: 0x1FB82AC VA: 0x1FB82AC
	|-Unsafe.ByteOffset<byte>
	|
	|-RVA: 0x1FB82B4 Offset: 0x1FB82B4 VA: 0x1FB82B4
	|-Unsafe.ByteOffset<char>
	|
	|-RVA: 0x1FB82BC Offset: 0x1FB82BC VA: 0x1FB82BC
	|-Unsafe.ByteOffset<object>
	*/
}

// Namespace: System.Runtime.InteropServices
[ComVisibleAttribute] // RVA: 0xD92910 Offset: 0xD92910 VA: 0xD92910
[AttributeUsageAttribute] // RVA: 0xD92910 Offset: 0xD92910 VA: 0xD92910
