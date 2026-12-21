// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89272-89327

public sealed class BinaryFormatter // TypeDefIndex: 1145
{
	// Fields
	internal ISurrogateSelector m_surrogates; // 0x10
	internal StreamingContext m_context; // 0x18
	internal SerializationBinder m_binder; // 0x28
	internal FormatterTypeStyle m_typeFormat; // 0x30
	internal FormatterAssemblyStyle m_assemblyFormat; // 0x34
	internal TypeFilterLevel m_securityLevel; // 0x38
	internal object[] m_crossAppDomainArray; // 0x40
	private static Dictionary<Type, TypeInformation> typeNameCache; // 0x0

	// Properties
	public FormatterAssemblyStyle AssemblyFormat { set; }
	public ISurrogateSelector SurrogateSelector { set; }

	// Methods

	// RVA: 0x1EEFB88 Offset: 0x1EEFB88 VA: 0x1EEFB88
	public void set_AssemblyFormat(FormatterAssemblyStyle value) { }

	// RVA: 0x1EEFB90 Offset: 0x1EEFB90 VA: 0x1EEFB90 Slot: 4
	public void set_SurrogateSelector(ISurrogateSelector value) { }

	// RVA: 0x1EEFB98 Offset: 0x1EEFB98 VA: 0x1EEFB98
	public void .ctor() { }

	// RVA: 0x1EE6EAC Offset: 0x1EE6EAC VA: 0x1EE6EAC
	public void .ctor(ISurrogateSelector selector, StreamingContext context) { }

	// RVA: 0x1EE93BC Offset: 0x1EE93BC VA: 0x1EE93BC Slot: 5
	public object Deserialize(Stream serializationStream) { }

	// RVA: 0x1EEFBFC Offset: 0x1EEFBFC VA: 0x1EEFBFC
	internal object Deserialize(Stream serializationStream, HeaderHandler handler, bool fCheck) { }

	// RVA: 0x1EEFBF4 Offset: 0x1EEFBF4 VA: 0x1EEFBF4 Slot: 6
	public object Deserialize(Stream serializationStream, HeaderHandler handler) { }

	// RVA: 0x1EE925C Offset: 0x1EE925C VA: 0x1EE925C Slot: 7
	public void Serialize(Stream serializationStream, object graph) { }

	// RVA: 0x1EEFE30 Offset: 0x1EEFE30 VA: 0x1EEFE30 Slot: 8
	public void Serialize(Stream serializationStream, object graph, Header[] headers) { }

	// RVA: 0x1EEFE38 Offset: 0x1EEFE38 VA: 0x1EEFE38
	internal void Serialize(Stream serializationStream, object graph, Header[] headers, bool fCheck) { }

	// RVA: 0x1EF001C Offset: 0x1EF001C VA: 0x1EF001C
	internal static TypeInformation GetTypeInformation(Type type) { }

	// RVA: 0x1EF0234 Offset: 0x1EF0234 VA: 0x1EF0234
	private static void .cctor() { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
