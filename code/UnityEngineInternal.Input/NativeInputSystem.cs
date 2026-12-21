// namespace: UnityEngineInternal.Input
// kind: class
// source: dump.cs lines 295397-295433

internal class NativeInputSystem // TypeDefIndex: 4667
{
	// Fields
	public static NativeUpdateCallback onUpdate; // 0x0
	public static Action<NativeInputUpdateType> onBeforeUpdate; // 0x8
	public static Func<NativeInputUpdateType, bool> onShouldRunUpdate; // 0x10
	private static Action<int, string> s_OnDeviceDiscoveredCallback; // 0x18

	// Properties
	internal static bool hasDeviceDiscoveredCallback { set; }

	// Methods

	// RVA: 0x2BD0BF4 Offset: 0x2BD0BF4 VA: 0x2BD0BF4
	private static void .cctor() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDE0FCC Offset: 0xDE0FCC VA: 0xDE0FCC
	// RVA: 0x2BD0C70 Offset: 0x2BD0C70 VA: 0x2BD0C70
	internal static void NotifyBeforeUpdate(NativeInputUpdateType updateType) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDE0FDC Offset: 0xDE0FDC VA: 0xDE0FDC
	// RVA: 0x2BD0CFC Offset: 0x2BD0CFC VA: 0x2BD0CFC
	internal static void NotifyUpdate(NativeInputUpdateType updateType, IntPtr eventBuffer) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDE0FEC Offset: 0xDE0FEC VA: 0xDE0FEC
	// RVA: 0x2BD102C Offset: 0x2BD102C VA: 0x2BD102C
	internal static void NotifyDeviceDiscovered(int deviceId, string deviceDescriptor) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDE0FFC Offset: 0xDE0FFC VA: 0xDE0FFC
	// RVA: 0x2BD10CC Offset: 0x2BD10CC VA: 0x2BD10CC
	internal static void ShouldRunUpdate(NativeInputUpdateType updateType, out bool retval) { }

	// RVA: 0x2BD0C30 Offset: 0x2BD0C30 VA: 0x2BD0C30
	internal static void set_hasDeviceDiscoveredCallback(bool value) { }
}

// Namespace: 
