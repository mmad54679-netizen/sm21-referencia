// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 96477-96504

internal static class JitHelpers // TypeDefIndex: 1355
{
	// Methods

	// RVA: -1 Offset: -1
	internal static T UnsafeCast<T>(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723050 Offset: 0x1723050 VA: 0x1723050
	|-JitHelpers.UnsafeCast<object>
	*/

	// RVA: -1 Offset: -1
	internal static int UnsafeEnumCast<T>(T val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB5368 Offset: 0x1FB5368 VA: 0x1FB5368
	|-JitHelpers.UnsafeEnumCast<Int32Enum>
	|
	|-RVA: 0x1FB5378 Offset: 0x1FB5378 VA: 0x1FB5378
	|-JitHelpers.UnsafeEnumCast<UInt32Enum>
	*/

	// RVA: -1 Offset: -1
	internal static long UnsafeEnumCastLong<T>(T val) { }
}

// Namespace: System.Runtime.CompilerServices
