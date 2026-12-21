// namespace: System.Runtime.Serialization
// kind: interface
// source: dump.cs lines 87217-87229

public interface ISerializationSurrogate // TypeDefIndex: 1074
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void GetObjectData(object obj, SerializationInfo info, StreamingContext context);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD918C4 Offset: 0xD918C4 VA: 0xD918C4
