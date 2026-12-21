// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87860-87874

public abstract class SerializationBinder // TypeDefIndex: 1094
{
	// Methods

	// RVA: 0x1EBEAD8 Offset: 0x1EBEAD8 VA: 0x1EBEAD8 Slot: 4
	public virtual void BindToName(Type serializedType, out string assemblyName, out string typeName) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract Type BindToType(string assemblyName, string typeName);

	// RVA: 0x1EBEAE4 Offset: 0x1EBEAE4 VA: 0x1EBEAE4
	protected void .ctor() { }
}

// Namespace: System.Runtime.Serialization
