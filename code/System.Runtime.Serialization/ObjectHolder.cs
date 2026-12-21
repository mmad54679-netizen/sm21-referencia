// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87400-87568

internal sealed class ObjectHolder // TypeDefIndex: 1079
{
	// Fields
	private object m_object; // 0x10
	internal long m_id; // 0x18
	private int m_missingElementsRemaining; // 0x20
	private int m_missingDecendents; // 0x24
	internal SerializationInfo m_serInfo; // 0x28
	internal ISerializationSurrogate m_surrogate; // 0x30
	internal FixupHolderList m_missingElements; // 0x38
	internal LongList m_dependentObjects; // 0x40
	internal ObjectHolder m_next; // 0x48
	internal int m_flags; // 0x50
	private bool m_markForFixupWhenAvailable; // 0x54
	private ValueTypeFixupInfo m_valueFixup; // 0x58
	private TypeLoadExceptionHolder m_typeLoad; // 0x60
	private bool m_reachable; // 0x68

	// Properties
	internal bool IsIncompleteObjectReference { get; set; }
	internal bool RequiresDelayedFixup { get; }
	internal bool RequiresValueTypeFixup { get; }
	internal bool ValueTypeFixupPerformed { get; set; }
	internal bool HasISerializable { get; }
	internal bool HasSurrogate { get; }
	internal bool CanSurrogatedObjectValueChange { get; }
	internal bool CanObjectValueChange { get; }
	internal int DirectlyDependentObjects { get; }
	internal int TotalDependentObjects { get; }
	internal bool Reachable { get; set; }
	internal bool TypeLoadExceptionReachable { get; }
	internal TypeLoadExceptionHolder TypeLoadException { get; set; }
	internal object ObjectValue { get; }
	internal SerializationInfo SerializationInfo { get; set; }
	internal ISerializationSurrogate Surrogate { get; }
	internal LongList DependentObjects { get; set; }
	internal bool RequiresSerInfoFixup { get; set; }
	internal ValueTypeFixupInfo ValueFixup { get; }
	internal bool CompletelyFixed { get; }
	internal long ContainerID { get; }

	// Methods

	// RVA: 0x1D81ED8 Offset: 0x1D81ED8 VA: 0x1D81ED8
	internal void .ctor(long objID) { }

	// RVA: 0x1D82000 Offset: 0x1D82000 VA: 0x1D82000
	internal void .ctor(object obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex) { }

	// RVA: 0x1D81F10 Offset: 0x1D81F10 VA: 0x1D81F10
	internal void .ctor(string obj, long objID, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainingObj, FieldInfo field, int[] arrayIndex) { }

	// RVA: 0x1D82270 Offset: 0x1D82270 VA: 0x1D82270
	private void IncrementDescendentFixups(int amount) { }

	// RVA: 0x1D82280 Offset: 0x1D82280 VA: 0x1D82280
	internal void DecrementFixupsRemaining(ObjectManager manager) { }

	// RVA: 0x1D82318 Offset: 0x1D82318 VA: 0x1D82318
	internal void RemoveDependency(long id) { }

	// RVA: 0x1D82330 Offset: 0x1D82330 VA: 0x1D82330
	internal void AddFixup(FixupHolder fixup, ObjectManager manager) { }

	// RVA: 0x1D822B0 Offset: 0x1D822B0 VA: 0x1D822B0
	private void UpdateDescendentDependencyChain(int amount, ObjectManager manager) { }

	// RVA: 0x1D8240C Offset: 0x1D8240C VA: 0x1D8240C
	internal void AddDependency(long dependentObject) { }

	// RVA: 0x1D82490 Offset: 0x1D82490 VA: 0x1D82490
	internal void UpdateData(object obj, SerializationInfo info, ISerializationSurrogate surrogate, long idOfContainer, FieldInfo field, int[] arrayIndex, ObjectManager manager) { }

	// RVA: 0x1D82704 Offset: 0x1D82704 VA: 0x1D82704
	internal void MarkForCompletionWhenAvailable() { }

	// RVA: 0x1D821BC Offset: 0x1D821BC VA: 0x1D821BC
	internal void SetFlags() { }

	// RVA: 0x1D82710 Offset: 0x1D82710 VA: 0x1D82710
	internal bool get_IsIncompleteObjectReference() { }

	// RVA: 0x1D8271C Offset: 0x1D8271C VA: 0x1D8271C
	internal void set_IsIncompleteObjectReference(bool value) { }

	// RVA: 0x1D82738 Offset: 0x1D82738 VA: 0x1D82738
	internal bool get_RequiresDelayedFixup() { }

	// RVA: 0x1D822A4 Offset: 0x1D822A4 VA: 0x1D822A4
	internal bool get_RequiresValueTypeFixup() { }

	// RVA: 0x1D82748 Offset: 0x1D82748 VA: 0x1D82748
	internal bool get_ValueTypeFixupPerformed() { }

	// RVA: 0x1D82780 Offset: 0x1D82780 VA: 0x1D82780
	internal void set_ValueTypeFixupPerformed(bool value) { }

	// RVA: 0x1D82794 Offset: 0x1D82794 VA: 0x1D82794
	internal bool get_HasISerializable() { }

	// RVA: 0x1D827A0 Offset: 0x1D827A0 VA: 0x1D827A0
	internal bool get_HasSurrogate() { }

	// RVA: 0x1D827AC Offset: 0x1D827AC VA: 0x1D827AC
	internal bool get_CanSurrogatedObjectValueChange() { }

	// RVA: 0x1D82858 Offset: 0x1D82858 VA: 0x1D82858
	internal bool get_CanObjectValueChange() { }

	// RVA: 0x1D82878 Offset: 0x1D82878 VA: 0x1D82878
	internal int get_DirectlyDependentObjects() { }

	// RVA: 0x1D82880 Offset: 0x1D82880 VA: 0x1D82880
	internal int get_TotalDependentObjects() { }

	// RVA: 0x1D8288C Offset: 0x1D8288C VA: 0x1D8288C
	internal bool get_Reachable() { }

	// RVA: 0x1D82894 Offset: 0x1D82894 VA: 0x1D82894
	internal void set_Reachable(bool value) { }

	// RVA: 0x1D828A0 Offset: 0x1D828A0 VA: 0x1D828A0
	internal bool get_TypeLoadExceptionReachable() { }

	// RVA: 0x1D828B0 Offset: 0x1D828B0 VA: 0x1D828B0
	internal TypeLoadExceptionHolder get_TypeLoadException() { }

	// RVA: 0x1D828B8 Offset: 0x1D828B8 VA: 0x1D828B8
	internal void set_TypeLoadException(TypeLoadExceptionHolder value) { }

	// RVA: 0x1D828C0 Offset: 0x1D828C0 VA: 0x1D828C0
	internal object get_ObjectValue() { }

	// RVA: 0x1D82630 Offset: 0x1D82630 VA: 0x1D82630
	internal void SetObjectValue(object obj, ObjectManager manager) { }

	// RVA: 0x1D828C8 Offset: 0x1D828C8 VA: 0x1D828C8
	internal SerializationInfo get_SerializationInfo() { }

	// RVA: 0x1D828D0 Offset: 0x1D828D0 VA: 0x1D828D0
	internal void set_SerializationInfo(SerializationInfo value) { }

	// RVA: 0x1D828D8 Offset: 0x1D828D8 VA: 0x1D828D8
	internal ISerializationSurrogate get_Surrogate() { }

	// RVA: 0x1D828E0 Offset: 0x1D828E0 VA: 0x1D828E0
	internal LongList get_DependentObjects() { }

	// RVA: 0x1D828E8 Offset: 0x1D828E8 VA: 0x1D828E8
	internal void set_DependentObjects(LongList value) { }

	// RVA: 0x1D828F0 Offset: 0x1D828F0 VA: 0x1D828F0
	internal bool get_RequiresSerInfoFixup() { }

	// RVA: 0x1D8290C Offset: 0x1D8290C VA: 0x1D8290C
	internal void set_RequiresSerInfoFixup(bool value) { }

	// RVA: 0x1D82928 Offset: 0x1D82928 VA: 0x1D82928
	internal ValueTypeFixupInfo get_ValueFixup() { }

	// RVA: 0x1D82930 Offset: 0x1D82930 VA: 0x1D82930
	internal bool get_CompletelyFixed() { }

	// RVA: 0x1D823F4 Offset: 0x1D823F4 VA: 0x1D823F4
	internal long get_ContainerID() { }
}

// Namespace: System.Runtime.Serialization
[Serializable]
