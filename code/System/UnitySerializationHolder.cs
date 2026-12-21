// namespace: System
// kind: class
// source: dump.cs lines 54023-54065

internal class UnitySerializationHolder : ISerializable, IObjectReference // TypeDefIndex: 332
{
	// Fields
	private Type[] m_instantiation; // 0x10
	private int[] m_elementTypes; // 0x18
	private int m_genericParameterPosition; // 0x20
	private Type m_declaringType; // 0x28
	private MethodBase m_declaringMethod; // 0x30
	private string m_data; // 0x38
	private string m_assemblyName; // 0x40
	private int m_unityType; // 0x48

	// Methods

	// RVA: 0x28551D0 Offset: 0x28551D0 VA: 0x28551D0
	internal static void GetUnitySerializationInfo(SerializationInfo info, Missing missing) { }

	// RVA: 0x2855274 Offset: 0x2855274 VA: 0x2855274
	internal static RuntimeType AddElementTypes(SerializationInfo info, RuntimeType type) { }

	// RVA: 0x28554C4 Offset: 0x28554C4 VA: 0x28554C4
	internal Type MakeElementTypes(Type type) { }

	// RVA: 0x28555C4 Offset: 0x28555C4 VA: 0x28555C4
	internal static void GetUnitySerializationInfo(SerializationInfo info, RuntimeType type) { }

	// RVA: 0x28558D4 Offset: 0x28558D4 VA: 0x28558D4
	internal static void GetUnitySerializationInfo(SerializationInfo info, int unityType, string data, RuntimeAssembly assembly) { }

	// RVA: 0x2855A20 Offset: 0x2855A20 VA: 0x2855A20
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2855D24 Offset: 0x2855D24 VA: 0x2855D24
	private void ThrowInsufficientInformation(string field) { }

	// RVA: 0x2855DE4 Offset: 0x2855DE4 VA: 0x2855DE4 Slot: 6
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2855E64 Offset: 0x2855E64 VA: 0x2855E64 Slot: 7
	public virtual object GetRealObject(StreamingContext context) { }
}

// Namespace: System
