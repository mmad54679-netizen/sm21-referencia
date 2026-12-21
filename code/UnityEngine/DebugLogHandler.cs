// namespace: UnityEngine
// kind: class
// source: dump.cs lines 265595-265618

internal sealed class DebugLogHandler : ILogHandler // TypeDefIndex: 3839
{
	// Methods

	[ThreadAndSerializationSafeAttribute] // RVA: 0xDB5760 Offset: 0xDB5760 VA: 0xDB5760
	// RVA: 0x23113E8 Offset: 0x23113E8 VA: 0x23113E8
	internal static void Internal_Log(LogType level, LogOption options, string msg, Object obj) { }

	[ThreadAndSerializationSafeAttribute] // RVA: 0xDB5770 Offset: 0xDB5770 VA: 0xDB5770
	// RVA: 0x2311450 Offset: 0x2311450 VA: 0x2311450
	internal static void Internal_LogException(Exception exception, Object obj) { }

	// RVA: 0x23114A0 Offset: 0x23114A0 VA: 0x23114A0 Slot: 4
	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	// RVA: 0x231150C Offset: 0x231150C VA: 0x231150C Slot: 5
	public void LogException(Exception exception, Object context) { }

	// RVA: 0x23113A4 Offset: 0x23113A4 VA: 0x23113A4
	public void .ctor() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAD5B0 Offset: 0xDAD5B0 VA: 0xDAD5B0
