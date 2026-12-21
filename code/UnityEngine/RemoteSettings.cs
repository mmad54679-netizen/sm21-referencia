// namespace: UnityEngine
// kind: class
// source: dump.cs lines 305648-305676

public static class RemoteSettings // TypeDefIndex: 4898
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDEDF94 Offset: 0xDEDF94 VA: 0xDEDF94
	[CompilerGeneratedAttribute] // RVA: 0xDEDF94 Offset: 0xDEDF94 VA: 0xDEDF94
	private static RemoteSettings.UpdatedEventHandler Updated; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDEDFD0 Offset: 0xDEDFD0 VA: 0xDEDFD0
	[CompilerGeneratedAttribute] // RVA: 0xDEDFD0 Offset: 0xDEDFD0 VA: 0xDEDFD0
	private static Action BeforeFetchFromServer; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDEE00C Offset: 0xDEE00C VA: 0xDEE00C
	[DebuggerBrowsableAttribute] // RVA: 0xDEE00C Offset: 0xDEE00C VA: 0xDEE00C
	private static Action<bool, bool, int> Completed; // 0x10

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDEE0FC Offset: 0xDEE0FC VA: 0xDEE0FC
	// RVA: 0x2BC76A8 Offset: 0x2BC76A8 VA: 0x2BC76A8
	internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDEE10C Offset: 0xDEE10C VA: 0xDEE10C
	// RVA: 0x2BC7914 Offset: 0x2BC7914 VA: 0x2BC7914
	internal static void RemoteSettingsBeforeFetchFromServer() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDEE11C Offset: 0xDEE11C VA: 0xDEE11C
	// RVA: 0x2BC7978 Offset: 0x2BC7978 VA: 0x2BC7978
	internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response) { }
}

// Namespace: 
