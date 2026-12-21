// namespace: Unity.Profiling
// kind: struct
// source: dump.cs lines 261367-261398

public struct ProfilerMarker // TypeDefIndex: 3781
{
	// Fields
	[NativeDisableUnsafePtrRestrictionAttribute] // RVA: 0xDB1FD4 Offset: 0xDB1FD4 VA: 0xDB1FD4
	internal readonly IntPtr m_Ptr; // 0x0

	// Methods

	// RVA: 0xF55938 Offset: 0xF55938 VA: 0xF55938
	public void .ctor(string name) { }

	// RVA: 0xF55990 Offset: 0xF55990 VA: 0xF55990
	public ProfilerMarker.AutoScope Auto() { }

	[NativeConditionalAttribute] // RVA: 0xDB47EC Offset: 0xDB47EC VA: 0xDB47EC
	[ThreadSafeAttribute] // RVA: 0xDB47EC Offset: 0xDB47EC VA: 0xDB47EC
	// RVA: 0x2305540 Offset: 0x2305540 VA: 0x2305540
	internal static IntPtr Internal_Create(string name, ushort flags) { }

	[ThreadSafeAttribute] // RVA: 0xDB4838 Offset: 0xDB4838 VA: 0xDB4838
	[NativeConditionalAttribute] // RVA: 0xDB4838 Offset: 0xDB4838 VA: 0xDB4838
	// RVA: 0x23055D8 Offset: 0x23055D8 VA: 0x23055D8
	internal static void Internal_Begin(IntPtr markerPtr) { }

	[NativeConditionalAttribute] // RVA: 0xDB4884 Offset: 0xDB4884 VA: 0xDB4884
	[ThreadSafeAttribute] // RVA: 0xDB4884 Offset: 0xDB4884 VA: 0xDB4884
	// RVA: 0x2305618 Offset: 0x2305618 VA: 0x2305618
	internal static void Internal_End(IntPtr markerPtr) { }
}

// Namespace: 
[UsedByNativeCodeAttribute] // RVA: 0xDAC9A4 Offset: 0xDAC9A4 VA: 0xDAC9A4
