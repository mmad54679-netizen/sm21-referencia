// namespace: System.Runtime.Serialization
// kind: interface
// source: dump.cs lines 87230-87239

public interface ISurrogateSelector // TypeDefIndex: 1075
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector);
}

// Namespace: System.Runtime.Serialization
[Serializable]
