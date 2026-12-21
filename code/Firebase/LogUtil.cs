// namespace: Firebase
// kind: class
// source: dump.cs lines 340401-340441

internal sealed class LogUtil : IDisposable // TypeDefIndex: 5704
{
	// Fields
	private static LogUtil _instance; // 0x0
	private static object InitializeLoggingLock; // 0x8
	private bool _disposed; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFC8F8 Offset: 0xDFC8F8 VA: 0xDFC8F8
	private static LogUtil.LogMessageDelegate <>f__mg$cache0; // 0x10

	// Methods

	// RVA: 0x2828B34 Offset: 0x2828B34 VA: 0x2828B34
	private static void .cctor() { }

	// RVA: 0x2828BC4 Offset: 0x2828BC4 VA: 0x2828BC4
	public void .ctor() { }

	// RVA: 0x2822504 Offset: 0x2822504 VA: 0x2822504
	public static void InitializeLogging() { }

	// RVA: 0x2828CC0 Offset: 0x2828CC0 VA: 0x2828CC0
	internal static PlatformLogLevel ConvertLogLevel(LogLevel logLevel) { }

	// RVA: 0x28249FC Offset: 0x28249FC VA: 0x28249FC
	internal static void LogMessage(LogLevel logLevel, string message) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDFD2B8 Offset: 0xDFD2B8 VA: 0xDFD2B8
	// RVA: 0x2828A84 Offset: 0x2828A84 VA: 0x2828A84
	internal static void LogMessageFromCallback(LogLevel logLevel, string message) { }

	// RVA: 0x2828CCC Offset: 0x2828CCC VA: 0x2828CCC Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2828D80 Offset: 0x2828D80 VA: 0x2828D80 Slot: 4
	public void Dispose() { }

	// RVA: 0x2828D48 Offset: 0x2828D48 VA: 0x2828D48
	protected void Dispose(bool disposing) { }
}

// Namespace: 
