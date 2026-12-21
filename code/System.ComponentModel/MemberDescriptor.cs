// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214891-214971

public abstract class MemberDescriptor // TypeDefIndex: 2694
{
	// Fields
	private string name; // 0x10
	private string displayName; // 0x18
	private int nameHash; // 0x20
	private AttributeCollection attributeCollection; // 0x28
	private Attribute[] attributes; // 0x30
	private Attribute[] originalAttributes; // 0x38
	private bool attributesFiltered; // 0x40
	private bool attributesFilled; // 0x41
	private int metadataVersion; // 0x44
	private string category; // 0x48
	private string description; // 0x50
	private object lockCookie; // 0x58

	// Properties
	protected virtual Attribute[] AttributeArray { get; set; }
	public virtual AttributeCollection Attributes { get; }
	public virtual string Name { get; }
	protected virtual int NameHashCode { get; }
	public virtual string DisplayName { get; }

	// Methods

	// RVA: 0x2273F14 Offset: 0x2273F14 VA: 0x2273F14
	protected void .ctor(string name, Attribute[] attributes) { }

	// RVA: 0x2274090 Offset: 0x2274090 VA: 0x2274090
	protected void .ctor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes) { }

	// RVA: 0x2274438 Offset: 0x2274438 VA: 0x2274438 Slot: 4
	protected virtual Attribute[] get_AttributeArray() { }

	// RVA: 0x2274C28 Offset: 0x2274C28 VA: 0x2274C28 Slot: 5
	protected virtual void set_AttributeArray(Attribute[] value) { }

	// RVA: 0x2274CC0 Offset: 0x2274CC0 VA: 0x2274CC0 Slot: 6
	public virtual AttributeCollection get_Attributes() { }

	// RVA: 0x2274D7C Offset: 0x2274D7C VA: 0x2274D7C Slot: 7
	public virtual string get_Name() { }

	// RVA: 0x2274DD4 Offset: 0x2274DD4 VA: 0x2274DD4 Slot: 8
	protected virtual int get_NameHashCode() { }

	// RVA: 0x2271C94 Offset: 0x2271C94 VA: 0x2271C94 Slot: 9
	public virtual string get_DisplayName() { }

	// RVA: 0x2274464 Offset: 0x2274464 VA: 0x2274464
	private void CheckAttributesValid() { }

	// RVA: 0x2274DDC Offset: 0x2274DDC VA: 0x2274DDC Slot: 10
	protected virtual AttributeCollection CreateAttributeCollection() { }

	// RVA: 0x2274E54 Offset: 0x2274E54 VA: 0x2274E54 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x22750B8 Offset: 0x22750B8 VA: 0x22750B8 Slot: 11
	protected virtual void FillAttributes(IList attributeList) { }

	// RVA: 0x2274530 Offset: 0x2274530 VA: 0x2274530
	private void FilterAttributesIfNeeded() { }

	// RVA: 0x22751CC Offset: 0x22751CC VA: 0x22751CC
	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType) { }

	// RVA: 0x22751D4 Offset: 0x22751D4 VA: 0x22751D4
	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly) { }

	// RVA: 0x227527C Offset: 0x227527C VA: 0x227527C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2275284 Offset: 0x2275284 VA: 0x2275284 Slot: 12
	protected virtual object GetInvocationTarget(Type type, object instance) { }

	// RVA: 0x2271DB4 Offset: 0x2271DB4 VA: 0x2271DB4
	protected static ISite GetSite(object component) { }
}

// Namespace: System.ComponentModel
