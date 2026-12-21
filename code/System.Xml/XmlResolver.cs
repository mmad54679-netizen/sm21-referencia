// namespace: System.Xml
// kind: class
// source: dump.cs lines 189720-189740

public abstract class XmlResolver // TypeDefIndex: 2017
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn);

	// RVA: 0x1E7DA40 Offset: 0x1E7DA40 VA: 0x1E7DA40 Slot: 5
	public virtual Uri ResolveUri(Uri baseUri, string relativeUri) { }

	// RVA: 0x1E7DC1C Offset: 0x1E7DC1C VA: 0x1E7DC1C Slot: 6
	public virtual bool SupportsType(Uri absoluteUri, Type type) { }

	// RVA: 0x1E7DD5C Offset: 0x1E7DD5C VA: 0x1E7DD5C Slot: 7
	public virtual Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	// RVA: 0x1E7DDBC Offset: 0x1E7DDBC VA: 0x1E7DDBC
	protected void .ctor() { }
}

// Namespace: System.Xml
