// namespace: (global)
// kind: class
// source: dump.cs lines 466933-467047

public static class Debug // TypeDefIndex: 9028
{
	// Properties
	public static bool developerConsoleVisible { get; set; }
	public static bool isDebugBuild { get; }

	// Methods

	// RVA: 0x1277764 Offset: 0x1277764 VA: 0x1277764
	public static bool get_developerConsoleVisible() { }

	// RVA: 0x12777C4 Offset: 0x12777C4 VA: 0x12777C4
	public static void set_developerConsoleVisible(bool value) { }

	// RVA: 0x127782C Offset: 0x127782C VA: 0x127782C
	public static bool get_isDebugBuild() { }

	[ConditionalAttribute] // RVA: 0xE4F4A0 Offset: 0xE4F4A0 VA: 0xE4F4A0
	// RVA: 0x1277834 Offset: 0x1277834 VA: 0x1277834
	public static void Assert(bool condition) { }

	[ConditionalAttribute] // RVA: 0xE4F4D8 Offset: 0xE4F4D8 VA: 0xE4F4D8
	// RVA: 0x1277838 Offset: 0x1277838 VA: 0x1277838
	public static void Assert(bool condition, string message) { }

	// RVA: 0x127783C Offset: 0x127783C VA: 0x127783C
	public static void Break() { }

	// RVA: 0x127789C Offset: 0x127789C VA: 0x127789C
	public static void ClearDeveloperConsole() { }

	// RVA: 0x12778FC Offset: 0x12778FC VA: 0x12778FC
	public static void DebugBreak() { }

	// RVA: 0x127795C Offset: 0x127795C VA: 0x127795C
	public static void DrawLine(Vector3 start, Vector3 end) { }

	// RVA: 0x1277A04 Offset: 0x1277A04 VA: 0x1277A04
	public static void DrawLine(Vector3 start, Vector3 end, Color color) { }

	// RVA: 0x1277AF4 Offset: 0x1277AF4 VA: 0x1277AF4
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration) { }

	// RVA: 0x1277C04 Offset: 0x1277C04 VA: 0x1277C04
	public static void DrawLine(Vector3 start, Vector3 end, Color color, float duration, bool depthTest) { }

	// RVA: 0x1277D1C Offset: 0x1277D1C VA: 0x1277D1C
	public static void DrawRay(Vector3 start, Vector3 dir) { }

	// RVA: 0x1277DC4 Offset: 0x1277DC4 VA: 0x1277DC4
	public static void DrawRay(Vector3 start, Vector3 dir, Color color) { }

	// RVA: 0x1277EB4 Offset: 0x1277EB4 VA: 0x1277EB4
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration) { }

	// RVA: 0x1277FC4 Offset: 0x1277FC4 VA: 0x1277FC4
	public static void DrawRay(Vector3 start, Vector3 dir, Color color, float duration, bool depthTest) { }

	[ConditionalAttribute] // RVA: 0xE4F510 Offset: 0xE4F510 VA: 0xE4F510
	// RVA: 0x12780DC Offset: 0x12780DC VA: 0x12780DC
	public static void LogInfo(object message, Object context) { }

	[ConditionalAttribute] // RVA: 0xE4F548 Offset: 0xE4F548 VA: 0xE4F548
	// RVA: 0x1278154 Offset: 0x1278154 VA: 0x1278154
	public static void LogInfoCat(object[] args) { }

	[ConditionalAttribute] // RVA: 0xE4F580 Offset: 0xE4F580 VA: 0xE4F580
	// RVA: 0x12781D0 Offset: 0x12781D0 VA: 0x12781D0
	public static void Log(object message, Object context) { }

	[ConditionalAttribute] // RVA: 0xE4F5B8 Offset: 0xE4F5B8 VA: 0xE4F5B8
	// RVA: 0x1278248 Offset: 0x1278248 VA: 0x1278248
	public static void LogCat(object[] args) { }

	// RVA: 0x12782C4 Offset: 0x12782C4 VA: 0x12782C4
	public static void LogError(object message, Object context) { }

	// RVA: 0x127833C Offset: 0x127833C VA: 0x127833C
	public static void LogErrorCat(object[] args) { }

	// RVA: 0x12783B8 Offset: 0x12783B8 VA: 0x12783B8
	public static void LogErrorFormat(string format, object[] args) { }

	// RVA: 0x1278430 Offset: 0x1278430 VA: 0x1278430
	public static void LogErrorFormat(Object context, string format, object[] args) { }

	// RVA: 0x12784B0 Offset: 0x12784B0 VA: 0x12784B0
	public static void LogException(Exception exception) { }

	// RVA: 0x1278518 Offset: 0x1278518 VA: 0x1278518
	public static void LogException(Exception exception, Object context) { }

	[ConditionalAttribute] // RVA: 0xE4F5F0 Offset: 0xE4F5F0 VA: 0xE4F5F0
	// RVA: 0x1278590 Offset: 0x1278590 VA: 0x1278590
	public static void LogFormat(string format, object[] args) { }

	[ConditionalAttribute] // RVA: 0xE4F628 Offset: 0xE4F628 VA: 0xE4F628
	// RVA: 0x1278608 Offset: 0x1278608 VA: 0x1278608
	public static void LogFormat(Object context, string format, object[] args) { }

	[ConditionalAttribute] // RVA: 0xE4F660 Offset: 0xE4F660 VA: 0xE4F660
	// RVA: 0x1278688 Offset: 0x1278688 VA: 0x1278688
	public static void LogWarning(object message, Object context) { }

	// RVA: 0x1278700 Offset: 0x1278700 VA: 0x1278700
	public static void LogWarningCat(object[] args) { }

	// RVA: 0x127877C Offset: 0x127877C VA: 0x127877C
	public static void LogWarningFormat(string format, object[] args) { }

	// RVA: 0x12787F4 Offset: 0x12787F4 VA: 0x12787F4
	public static void LogWarningFormat(Object context, string format, object[] args) { }
}

// Namespace: 
