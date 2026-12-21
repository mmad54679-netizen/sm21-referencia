// namespace: UnityEngine
// kind: class
// source: dump.cs lines 269964-270046

public class Logger : ILogger, ILogHandler // TypeDefIndex: 3926
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDB2BC4 Offset: 0xDB2BC4 VA: 0xDB2BC4
	[CompilerGeneratedAttribute] // RVA: 0xDB2BC4 Offset: 0xDB2BC4 VA: 0xDB2BC4
	private ILogHandler <logHandler>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDB2C00 Offset: 0xDB2C00 VA: 0xDB2C00
	[DebuggerBrowsableAttribute] // RVA: 0xDB2C00 Offset: 0xDB2C00 VA: 0xDB2C00
	private bool <logEnabled>k__BackingField; // 0x18
	[DebuggerBrowsableAttribute] // RVA: 0xDB2C3C Offset: 0xDB2C3C VA: 0xDB2C3C
	[CompilerGeneratedAttribute] // RVA: 0xDB2C3C Offset: 0xDB2C3C VA: 0xDB2C3C
	private LogType <filterLogType>k__BackingField; // 0x1C

	// Properties
	public ILogHandler logHandler { get; set; }
	public bool logEnabled { get; set; }
	public LogType filterLogType { get; set; }

	// Methods

	// RVA: 0x23113AC Offset: 0x23113AC VA: 0x23113AC
	public void .ctor(ILogHandler logHandler) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB79BC Offset: 0xDB79BC VA: 0xDB79BC
	// RVA: 0x2319FEC Offset: 0x2319FEC VA: 0x2319FEC Slot: 4
	public ILogHandler get_logHandler() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB79CC Offset: 0xDB79CC VA: 0xDB79CC
	// RVA: 0x2319FF4 Offset: 0x2319FF4 VA: 0x2319FF4 Slot: 14
	public void set_logHandler(ILogHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB79DC Offset: 0xDB79DC VA: 0xDB79DC
	// RVA: 0x2319FFC Offset: 0x2319FFC VA: 0x2319FFC Slot: 15
	public bool get_logEnabled() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB79EC Offset: 0xDB79EC VA: 0xDB79EC
	// RVA: 0x231A004 Offset: 0x231A004 VA: 0x231A004 Slot: 16
	public void set_logEnabled(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB79FC Offset: 0xDB79FC VA: 0xDB79FC
	// RVA: 0x231A010 Offset: 0x231A010 VA: 0x231A010 Slot: 17
	public LogType get_filterLogType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7A0C Offset: 0xDB7A0C VA: 0xDB7A0C
	// RVA: 0x231A018 Offset: 0x231A018 VA: 0x231A018 Slot: 18
	public void set_filterLogType(LogType value) { }

	// RVA: 0x231A020 Offset: 0x231A020 VA: 0x231A020 Slot: 19
	public bool IsLogTypeAllowed(LogType logType) { }

	// RVA: 0x231A05C Offset: 0x231A05C VA: 0x231A05C
	private static string GetString(object message) { }

	// RVA: 0x231A18C Offset: 0x231A18C VA: 0x231A18C Slot: 5
	public void Log(LogType logType, object message) { }

	// RVA: 0x231A300 Offset: 0x231A300 VA: 0x231A300 Slot: 6
	public void Log(LogType logType, object message, Object context) { }

	// RVA: 0x231A484 Offset: 0x231A484 VA: 0x231A484 Slot: 7
	public void Log(object message) { }

	// RVA: 0x231A5EC Offset: 0x231A5EC VA: 0x231A5EC Slot: 8
	public void Log(string tag, object message) { }

	// RVA: 0x231A780 Offset: 0x231A780 VA: 0x231A780 Slot: 9
	public void LogWarning(string tag, object message) { }

	// RVA: 0x231A914 Offset: 0x231A914 VA: 0x231A914 Slot: 10
	public void LogError(string tag, object message) { }

	// RVA: 0x231AAA4 Offset: 0x231AAA4 VA: 0x231AAA4 Slot: 11
	public void LogFormat(LogType logType, string format, object[] args) { }

	// RVA: 0x231ABB8 Offset: 0x231ABB8 VA: 0x231ABB8 Slot: 12
	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	// RVA: 0x231ACD0 Offset: 0x231ACD0 VA: 0x231ACD0 Slot: 13
	public void LogException(Exception exception, Object context) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE85C Offset: 0xDAE85C VA: 0xDAE85C
