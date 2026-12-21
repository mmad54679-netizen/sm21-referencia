// namespace: (global)
// kind: class
// source: dump.cs lines 215590-215629

private class ReflectTypeDescriptionProvider.ReflectedTypeData // TypeDefIndex: 2708
{
	// Fields
	private Type _type; // 0x10
	private AttributeCollection _attributes; // 0x18
	private EventDescriptorCollection _events; // 0x20
	private PropertyDescriptorCollection _properties; // 0x28
	private TypeConverter _converter; // 0x30
	private object[] _editors; // 0x38
	private Type[] _editorTypes; // 0x40
	private int _editorCount; // 0x48

	// Properties
	internal bool IsPopulated { get; }

	// Methods

	// RVA: 0x238FA08 Offset: 0x238FA08 VA: 0x238FA08
	internal void .ctor(Type type) { }

	// RVA: 0x238FBAC Offset: 0x238FBAC VA: 0x238FBAC
	internal bool get_IsPopulated() { }

	// RVA: 0x238BF00 Offset: 0x238BF00 VA: 0x238BF00
	internal AttributeCollection GetAttributes() { }

	// RVA: 0x238C7C4 Offset: 0x238C7C4 VA: 0x238C7C4
	internal TypeConverter GetConverter(object instance) { }

	// RVA: 0x238F0F8 Offset: 0x238F0F8 VA: 0x238F0F8
	internal PropertyDescriptorCollection GetProperties() { }

	// RVA: 0x2391828 Offset: 0x2391828 VA: 0x2391828
	private Type GetTypeFromName(string typeName) { }

	// RVA: 0x2390BE4 Offset: 0x2390BE4 VA: 0x2390BE4
	internal void Refresh() { }
}

// Namespace: System.ComponentModel
