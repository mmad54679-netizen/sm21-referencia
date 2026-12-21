// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87293-87399

public class ObjectManager // TypeDefIndex: 1078
{
	// Fields
	private DeserializationEventHandler m_onDeserializationHandler; // 0x10
	private SerializationEventHandler m_onDeserializedHandler; // 0x18
	internal ObjectHolder[] m_objects; // 0x20
	internal object m_topObject; // 0x28
	internal ObjectHolderList m_specialFixupObjects; // 0x30
	internal long m_fixupCount; // 0x38
	internal ISurrogateSelector m_selector; // 0x40
	internal StreamingContext m_context; // 0x48

	// Properties
	internal object TopObject { get; set; }
	internal ObjectHolderList SpecialFixupObjects { get; }

	// Methods

	// RVA: 0x1EB9D28 Offset: 0x1EB9D28 VA: 0x1EB9D28
	internal void .ctor(ISurrogateSelector selector, StreamingContext context, bool checkSecurity, bool isCrossAppDomain) { }

	// RVA: 0x1EB9DB0 Offset: 0x1EB9DB0 VA: 0x1EB9DB0
	private bool CanCallGetType(object obj) { }

	// RVA: 0x1EB9DB8 Offset: 0x1EB9DB8 VA: 0x1EB9DB8
	internal void set_TopObject(object value) { }

	// RVA: 0x1EB9DC0 Offset: 0x1EB9DC0 VA: 0x1EB9DC0
	internal object get_TopObject() { }

	// RVA: 0x1EB9DC8 Offset: 0x1EB9DC8 VA: 0x1EB9DC8
	internal ObjectHolderList get_SpecialFixupObjects() { }

	// RVA: 0x1EB9E34 Offset: 0x1EB9E34 VA: 0x1EB9E34
	internal ObjectHolder FindObjectHolder(long objectID) { }

	// RVA: 0x1EB9E98 Offset: 0x1EB9E98 VA: 0x1EB9E98
	internal ObjectHolder FindOrCreateObjectHolder(long objectID) { }

	// RVA: 0x1EB9F28 Offset: 0x1EB9F28 VA: 0x1EB9F28
	private void AddObjectHolder(ObjectHolder holder) { }

	// RVA: 0x1EBA070 Offset: 0x1EBA070 VA: 0x1EBA070
	private bool GetCompletionInfo(FixupHolder fixup, out ObjectHolder holder, out object member, bool bThrowIfMissing) { }

	// RVA: 0x1EBA368 Offset: 0x1EBA368 VA: 0x1EBA368
	private void FixupSpecialObject(ObjectHolder holder) { }

	// RVA: 0x1EBAE70 Offset: 0x1EBAE70 VA: 0x1EBAE70
	private bool ResolveObjectReference(ObjectHolder holder) { }

	// RVA: 0x1EBA850 Offset: 0x1EBA850 VA: 0x1EBA850
	private bool DoValueTypeFixup(FieldInfo memberToFix, ObjectHolder holder, object value) { }

	// RVA: 0x1EBB114 Offset: 0x1EBB114 VA: 0x1EBB114
	internal void CompleteObject(ObjectHolder holder, bool bObjectFullyComplete) { }

	// RVA: 0x1EBADAC Offset: 0x1EBADAC VA: 0x1EBADAC
	private void DoNewlyRegisteredObjectFixups(ObjectHolder holder) { }

	// RVA: 0x1EBB82C Offset: 0x1EBB82C VA: 0x1EBB82C Slot: 4
	public virtual object GetObject(long objectID) { }

	// RVA: 0x1EBB908 Offset: 0x1EBB908 VA: 0x1EBB908
	internal void RegisterString(string obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member) { }

	// RVA: 0x1EBBA00 Offset: 0x1EBBA00 VA: 0x1EBBA00
	public void RegisterObject(object obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member, int[] arrayIndex) { }

	// RVA: 0x1EBA5E0 Offset: 0x1EBA5E0 VA: 0x1EBA5E0
	internal void CompleteISerializableObject(object obj, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EBBF60 Offset: 0x1EBBF60 VA: 0x1EBBF60
	internal static RuntimeConstructorInfo GetConstructor(RuntimeType t) { }

	// RVA: 0x1EBC298 Offset: 0x1EBC298 VA: 0x1EBC298 Slot: 5
	public virtual void DoFixups() { }

	// RVA: 0x1EBC5B0 Offset: 0x1EBC5B0 VA: 0x1EBC5B0
	private void RegisterFixup(FixupHolder fixup, long objectToBeFixed, long objectRequired) { }

	// RVA: 0x1EBC6C8 Offset: 0x1EBC6C8 VA: 0x1EBC6C8 Slot: 6
	public virtual void RecordFixup(long objectToBeFixed, MemberInfo member, long objectRequired) { }

	// RVA: 0x1EBC934 Offset: 0x1EBC934 VA: 0x1EBC934 Slot: 7
	public virtual void RecordDelayedFixup(long objectToBeFixed, string memberName, long objectRequired) { }

	// RVA: 0x1EBCA88 Offset: 0x1EBCA88 VA: 0x1EBCA88 Slot: 8
	public virtual void RecordArrayElementFixup(long arrayToBeFixed, int[] indices, long objectRequired) { }

	// RVA: 0x1EBCBDC Offset: 0x1EBCBDC VA: 0x1EBCBDC Slot: 9
	public virtual void RaiseDeserializationEvent() { }

	// RVA: 0x1EBCEA4 Offset: 0x1EBCEA4 VA: 0x1EBCEA4 Slot: 10
	internal virtual void AddOnDeserialization(DeserializationEventHandler handler) { }

	// RVA: 0x1EBCF24 Offset: 0x1EBCF24 VA: 0x1EBCF24 Slot: 11
	internal virtual void AddOnDeserialized(object obj) { }

	// RVA: 0x1EBD448 Offset: 0x1EBD448 VA: 0x1EBD448 Slot: 12
	internal virtual void RaiseOnDeserializedEvent(object obj) { }

	// RVA: 0x1EBD714 Offset: 0x1EBD714 VA: 0x1EBD714
	public void RaiseOnDeserializingEvent(object obj) { }
}

// Namespace: System.Runtime.Serialization
