// namespace: UnityEngine.Analytics
// kind: class
// source: dump.cs lines 305760-305781

public static class AnalyticsSessionInfo // TypeDefIndex: 4905
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDEE084 Offset: 0xDEE084 VA: 0xDEE084
	[CompilerGeneratedAttribute] // RVA: 0xDEE084 Offset: 0xDEE084 VA: 0xDEE084
	private static AnalyticsSessionInfo.SessionStateChanged sessionStateChanged; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDEE0C0 Offset: 0xDEE0C0 VA: 0xDEE0C0
	[DebuggerBrowsableAttribute] // RVA: 0xDEE0C0 Offset: 0xDEE0C0 VA: 0xDEE0C0
	private static AnalyticsSessionInfo.IdentityTokenChanged identityTokenChanged; // 0x8

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDEE13C Offset: 0xDEE13C VA: 0xDEE13C
	// RVA: 0x2BC698C Offset: 0x2BC698C VA: 0x2BC698C
	internal static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDEE14C Offset: 0xDEE14C VA: 0xDEE14C
	// RVA: 0x2BC6CF8 Offset: 0x2BC6CF8 VA: 0x2BC6CF8
	internal static void CallIdentityTokenChanged(string token) { }
}

// Namespace: 
