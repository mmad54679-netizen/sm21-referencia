// namespace: UnityEngine.XR
// kind: class
// source: dump.cs lines 292185-292211

public static class InputTracking // TypeDefIndex: 4590
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDD8330 Offset: 0xDD8330 VA: 0xDD8330
	[CompilerGeneratedAttribute] // RVA: 0xDD8330 Offset: 0xDD8330 VA: 0xDD8330
	private static Action<XRNodeState> trackingAcquired; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDD836C Offset: 0xDD836C VA: 0xDD836C
	[DebuggerBrowsableAttribute] // RVA: 0xDD836C Offset: 0xDD836C VA: 0xDD836C
	private static Action<XRNodeState> trackingLost; // 0x8
	[DebuggerBrowsableAttribute] // RVA: 0xDD83A8 Offset: 0xDD83A8 VA: 0xDD83A8
	[CompilerGeneratedAttribute] // RVA: 0xDD83A8 Offset: 0xDD83A8 VA: 0xDD83A8
	private static Action<XRNodeState> nodeAdded; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDD83E4 Offset: 0xDD83E4 VA: 0xDD83E4
	[DebuggerBrowsableAttribute] // RVA: 0xDD83E4 Offset: 0xDD83E4 VA: 0xDD83E4
	private static Action<XRNodeState> nodeRemoved; // 0x18

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDD86EC Offset: 0xDD86EC VA: 0xDD86EC
	// RVA: 0x2BAB2C8 Offset: 0x2BAB2C8 VA: 0x2BAB2C8
	private static void InvokeTrackingEvent(InputTracking.TrackingStateEventType eventType, XRNode nodeType, long uniqueID, bool tracked) { }

	// RVA: 0x2BAB4E8 Offset: 0x2BAB4E8 VA: 0x2BAB4E8
	private static void .cctor() { }
}

// Namespace: 
