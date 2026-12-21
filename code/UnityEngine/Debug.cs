// namespace: UnityEngine
// kind: class
// source: dump.cs lines 265619-265745

public class Debug // TypeDefIndex: 3840
{
	// Fields
	internal static ILogger s_Logger; // 0x0

	// Properties
	public static ILogger unityLogger { get; }
	public static bool developerConsoleVisible { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE0F0 Offset: 0xDBE0F0 VA: 0xDBE0F0
	[StaticAccessorAttribute] // RVA: 0xDBE0F0 Offset: 0xDBE0F0 VA: 0xDBE0F0
	public static bool isDebugBuild { get; }

	// Methods

	// RVA: 0x230FCB4 Offset: 0x230FCB4 VA: 0x230FCB4
	public static ILogger get_unityLogger() { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5780 Offset: 0xDB5780 VA: 0xDB5780
	// RVA: 0x230FD1C Offset: 0x230FD1C VA: 0x230FD1C
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5790 Offset: 0xDB5790 VA: 0xDB5790
	// RVA: 0x230FEF0 Offset: 0x230FEF0 VA: 0x230FEF0
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB57A0 Offset: 0xDB57A0 VA: 0xDB57A0
	// RVA: 0x230FFC8 Offset: 0x230FFC8 VA: 0x230FFC8
	public static void DrawLine(Vector3 start, Vector3 end) { }

	[FreeFunctionAttribute] // RVA: 0xDB57B0 Offset: 0xDB57B0 VA: 0xDB57B0
	// RVA: 0x230FE2C Offset: 0x230FE2C VA: 0x230FE2C
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB57E8 Offset: 0xDB57E8 VA: 0xDB57E8
	// RVA: 0x2310100 Offset: 0x2310100 VA: 0x2310100
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB57F8 Offset: 0xDB57F8 VA: 0xDB57F8
	// RVA: 0x2310358 Offset: 0x2310358 VA: 0x2310358
	public static void DrawRay(Vector3 start, Vector3 dir, Color color) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB5808 Offset: 0xDB5808 VA: 0xDB5808
	// RVA: 0x2310430 Offset: 0x2310430 VA: 0x2310430
	public static void DrawRay(Vector3 start, Vector3 dir) { }

	// RVA: 0x2310210 Offset: 0x2310210 VA: 0x2310210
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest) { }

	[FreeFunctionAttribute] // RVA: 0xDB5818 Offset: 0xDB5818 VA: 0xDB5818
	// RVA: 0x23104F0 Offset: 0x23104F0 VA: 0x23104F0
	public static void Break() { }

	// RVA: 0x2310524 Offset: 0x2310524 VA: 0x2310524
	public static void DebugBreak() { }

	// RVA: 0x2310558 Offset: 0x2310558 VA: 0x2310558
	public static void Log(object message) { }

	// RVA: 0x2310638 Offset: 0x2310638 VA: 0x2310638
	public static void Log(object message, Object context) { }

	// RVA: 0x2310728 Offset: 0x2310728 VA: 0x2310728
	public static void LogFormat(string format, object[] args) { }

	// RVA: 0x2310818 Offset: 0x2310818 VA: 0x2310818
	public static void LogFormat(Object context, string format, object[] args) { }

	// RVA: 0x231090C Offset: 0x231090C VA: 0x231090C
	public static void LogError(object message) { }

	// RVA: 0x23109EC Offset: 0x23109EC VA: 0x23109EC
	public static void LogError(object message, Object context) { }

	// RVA: 0x2310ADC Offset: 0x2310ADC VA: 0x2310ADC
	public static void LogErrorFormat(string format, object[] args) { }

	// RVA: 0x2310BCC Offset: 0x2310BCC VA: 0x2310BCC
	public static void LogErrorFormat(Object context, string format, object[] args) { }

	// RVA: 0x2310CC0 Offset: 0x2310CC0 VA: 0x2310CC0
	public static void ClearDeveloperConsole() { }

	// RVA: 0x2310CF4 Offset: 0x2310CF4 VA: 0x2310CF4
	public static bool get_developerConsoleVisible() { }

	// RVA: 0x2310D28 Offset: 0x2310D28 VA: 0x2310D28
	public static void set_developerConsoleVisible(bool value) { }

	// RVA: 0x23074A8 Offset: 0x23074A8 VA: 0x23074A8
	public static void LogException(Exception exception) { }

	// RVA: 0x2310D68 Offset: 0x2310D68 VA: 0x2310D68
	public static void LogException(Exception exception, Object context) { }

	// RVA: 0x230DEE4 Offset: 0x230DEE4 VA: 0x230DEE4
	public static void LogWarning(object message) { }

	// RVA: 0x2310E54 Offset: 0x2310E54 VA: 0x2310E54
	public static void LogWarning(object message, Object context) { }

	// RVA: 0x2310F44 Offset: 0x2310F44 VA: 0x2310F44
	public static void LogWarningFormat(string format, object[] args) { }

	// RVA: 0x2311034 Offset: 0x2311034 VA: 0x2311034
	public static void LogWarningFormat(Object context, string format, object[] args) { }

	[ConditionalAttribute] // RVA: 0xDB5850 Offset: 0xDB5850 VA: 0xDB5850
	// RVA: 0x2308194 Offset: 0x2308194 VA: 0x2308194
	public static void LogAssertion(object message) { }

	// RVA: 0x2311128 Offset: 0x2311128 VA: 0x2311128
	public static bool get_isDebugBuild() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB5888 Offset: 0xDB5888 VA: 0xDB5888
	// RVA: 0x231115C Offset: 0x231115C VA: 0x231115C
	internal static bool CallOverridenDebugHandler(Exception exception, Object obj) { }

	// RVA: 0x2311308 Offset: 0x2311308 VA: 0x2311308
	private static void .cctor() { }

	// RVA: 0x2310088 Offset: 0x2310088 VA: 0x2310088
	private static void DrawLine_Injected(ref Vector3 start, ref Vector3 end, ref Color color, float duration, bool depthTest) { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAD5E8 Offset: 0xDAD5E8 VA: 0xDAD5E8
[Serializable]
