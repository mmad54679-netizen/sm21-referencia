// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215037-215104

public abstract class PropertyDescriptor : MemberDescriptor // TypeDefIndex: 2700
{
	// Fields
	private TypeConverter converter; // 0x60
	private Hashtable valueChangedHandlers; // 0x68
	private object[] editors; // 0x70
	private Type[] editorTypes; // 0x78
	private int editorCount; // 0x80

	// Properties
	public abstract Type ComponentType { get; }
	public virtual TypeConverter Converter { get; }
	public abstract bool IsReadOnly { get; }
	public abstract Type PropertyType { get; }

	// Methods

	// RVA: 0x2275CEC Offset: 0x2275CEC VA: 0x2275CEC
	protected void .ctor(string name, Attribute[] attrs) { }

	// RVA: 0x2271894 Offset: 0x2271894 VA: 0x2271894
	protected void .ctor(MemberDescriptor descr, Attribute[] attrs) { }

	// RVA: -1 Offset: -1 Slot: 13
	public abstract Type get_ComponentType();

	// RVA: 0x2275CF0 Offset: 0x2275CF0 VA: 0x2275CF0 Slot: 14
	public virtual TypeConverter get_Converter() { }

	// RVA: -1 Offset: -1 Slot: 15
	public abstract bool get_IsReadOnly();

	// RVA: -1 Offset: -1 Slot: 16
	public abstract Type get_PropertyType();

	// RVA: 0x2276318 Offset: 0x2276318 VA: 0x2276318 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2276120 Offset: 0x2276120 VA: 0x2276120
	protected object CreateInstance(Type type) { }

	// RVA: 0x227651C Offset: 0x227651C VA: 0x227651C Slot: 11
	protected override void FillAttributes(IList attributeList) { }

	// RVA: 0x227652C Offset: 0x227652C VA: 0x227652C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2276584 Offset: 0x2276584 VA: 0x2276584 Slot: 12
	protected override object GetInvocationTarget(Type type, object instance) { }

	// RVA: 0x2275F18 Offset: 0x2275F18 VA: 0x2275F18
	protected Type GetTypeFromName(string typeName) { }

	// RVA: -1 Offset: -1 Slot: 17
	public abstract object GetValue(object component);

	// RVA: 0x2276674 Offset: 0x2276674 VA: 0x2276674 Slot: 18
	protected virtual void OnValueChanged(object component, EventArgs e) { }

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void SetValue(object component, object value);

	// RVA: -1 Offset: -1 Slot: 20
	public abstract bool ShouldSerializeValue(object component);
}

// Namespace: System.ComponentModel
[DefaultMemberAttribute] // RVA: 0xDA35C0 Offset: 0xDA35C0 VA: 0xDA35C0
