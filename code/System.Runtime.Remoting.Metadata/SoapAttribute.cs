// namespace: System.Runtime.Remoting.Metadata
// kind: class
// source: dump.cs lines 92841-92869

public class SoapAttribute : Attribute // TypeDefIndex: 1251
{
	// Fields
	private bool _useAttribute; // 0x10
	protected string ProtXmlNamespace; // 0x18
	protected object ReflectInfo; // 0x20

	// Properties
	public virtual bool UseAttribute { get; }
	public virtual string XmlNamespace { get; }

	// Methods

	// RVA: 0x1EDF608 Offset: 0x1EDF608 VA: 0x1EDF608
	public void .ctor() { }

	// RVA: 0x1EDF610 Offset: 0x1EDF610 VA: 0x1EDF610 Slot: 7
	public virtual bool get_UseAttribute() { }

	// RVA: 0x1EDF618 Offset: 0x1EDF618 VA: 0x1EDF618 Slot: 8
	public virtual string get_XmlNamespace() { }

	// RVA: 0x1EDF620 Offset: 0x1EDF620 VA: 0x1EDF620 Slot: 9
	internal virtual void SetReflectionObject(object reflectionObject) { }
}

// Namespace: System.Runtime.Remoting.Metadata
[AttributeUsageAttribute] // RVA: 0xD92028 Offset: 0xD92028 VA: 0xD92028
[ComVisibleAttribute] // RVA: 0xD92028 Offset: 0xD92028 VA: 0xD92028
