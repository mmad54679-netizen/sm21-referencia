// namespace: UnityEngine
// kind: interface
// source: dump.cs lines 269931-269963

public interface ILogger : ILogHandler // TypeDefIndex: 3925
{
	// Properties
	public abstract ILogHandler logHandler { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ILogHandler get_logHandler();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Log(LogType logType, object message);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void Log(LogType logType, object message, Object context);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void Log(object message);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Log(string tag, object message);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void LogWarning(string tag, object message);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void LogError(string tag, object message);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void LogFormat(LogType logType, string format, object[] args);
}

// Namespace: UnityEngine
