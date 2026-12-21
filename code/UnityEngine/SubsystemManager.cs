// namespace: UnityEngine
// kind: class
// source: dump.cs lines 284718-284757

public static class SubsystemManager // TypeDefIndex: 4401
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDC287C Offset: 0xDC287C VA: 0xDC287C
	[CompilerGeneratedAttribute] // RVA: 0xDC287C Offset: 0xDC287C VA: 0xDC287C
	private static Action reloadSubsytemsStarted; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDC28B8 Offset: 0xDC28B8 VA: 0xDC28B8
	[CompilerGeneratedAttribute] // RVA: 0xDC28B8 Offset: 0xDC28B8 VA: 0xDC28B8
	private static Action reloadSubsytemsCompleted; // 0x8

	// Methods

	// RVA: 0x2BCC8FC Offset: 0x2BCC8FC VA: 0x2BCC8FC
	private static void .cctor() { }

	// RVA: 0x2BCBEC8 Offset: 0x2BCBEC8 VA: 0x2BCBEC8
	internal static void ReportSingleSubsystemAnalytics(string id) { }

	// RVA: -1 Offset: -1
	public static void GetInstances<T>(List<T> instances) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193D10C Offset: 0x193D10C VA: 0x193D10C
	|-SubsystemManager.GetInstances<object>
	|-SubsystemManager.GetInstances<XRDisplaySubsystem>
	*/

	// RVA: 0x2BCC930 Offset: 0x2BCC930 VA: 0x2BCC930
	internal static void StaticConstructScriptingClassMap() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC2964 Offset: 0xDC2964 VA: 0xDC2964
	// RVA: 0x2BCC964 Offset: 0x2BCC964 VA: 0x2BCC964
	private static void Internal_ReloadSubsystemsStarted() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC2974 Offset: 0xDC2974 VA: 0xDC2974
	// RVA: 0x2BCCA0C Offset: 0x2BCCA0C VA: 0x2BCCA0C
	private static void Internal_ReloadSubsystemsCompleted() { }
}

// Namespace: UnityEngine
