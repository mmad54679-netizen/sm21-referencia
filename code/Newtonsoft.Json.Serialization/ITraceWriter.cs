// namespace: Newtonsoft.Json.Serialization
// kind: interface
// source: dump.cs lines 382817-382832

public interface ITraceWriter // TypeDefIndex: 6888
{
	// Properties
	public abstract TraceLevel LevelFilter { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract TraceLevel get_LevelFilter();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Trace(TraceLevel level, string message, Exception ex);
}

// Namespace: Newtonsoft.Json.Serialization
[NullableContextAttribute] // RVA: 0xE1409C Offset: 0xE1409C VA: 0xE1409C
