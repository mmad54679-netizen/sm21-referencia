// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215373-215480

internal sealed class ReflectPropertyDescriptor : PropertyDescriptor // TypeDefIndex: 2706
{
	// Fields
	private static readonly Type[] argsNone; // 0x0
	private static readonly object noValue; // 0x8
	private static TraceSwitch PropDescCreateSwitch; // 0x10
	private static TraceSwitch PropDescUsageSwitch; // 0x18
	private static readonly int BitDefaultValueQueried; // 0x20
	private static readonly int BitGetQueried; // 0x24
	private static readonly int BitSetQueried; // 0x28
	private static readonly int BitShouldSerializeQueried; // 0x2C
	private static readonly int BitResetQueried; // 0x30
	private static readonly int BitChangedQueried; // 0x34
	private static readonly int BitIPropChangedQueried; // 0x38
	private static readonly int BitReadOnlyChecked; // 0x3C
	private static readonly int BitAmbientValueQueried; // 0x40
	private static readonly int BitSetOnDemand; // 0x44
	private BitVector32 state; // 0x84
	private Type componentClass; // 0x88
	private Type type; // 0x90
	private object defaultValue; // 0x98
	private PropertyInfo propInfo; // 0xA0
	private MethodInfo getMethod; // 0xA8
	private MethodInfo setMethod; // 0xB0
	private MethodInfo shouldSerializeMethod; // 0xB8
	private EventDescriptor realChangedEvent; // 0xC0
	private Type receiverType; // 0xC8

	// Properties
	public override Type ComponentType { get; }
	private object DefaultValue { get; }
	private MethodInfo GetMethodValue { get; }
	private bool IsExtender { get; }
	public override bool IsReadOnly { get; }
	public override Type PropertyType { get; }
	private MethodInfo SetMethodValue { get; }
	private MethodInfo ShouldSerializeMethodValue { get; }

	// Methods

	// RVA: 0x2278AEC Offset: 0x2278AEC VA: 0x2278AEC
	public void .ctor(Type componentClass, string name, Type type, Attribute[] attributes) { }

	// RVA: 0x2278DC8 Offset: 0x2278DC8 VA: 0x2278DC8
	public void .ctor(Type componentClass, string name, Type type, PropertyInfo propInfo, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs) { }

	// RVA: 0x2278F14 Offset: 0x2278F14 VA: 0x2278F14
	public void .ctor(Type componentClass, string name, Type type, Type receiverType, MethodInfo getMethod, MethodInfo setMethod, Attribute[] attrs) { }

	// RVA: 0x2278FF0 Offset: 0x2278FF0 VA: 0x2278FF0 Slot: 13
	public override Type get_ComponentType() { }

	// RVA: 0x2278FF8 Offset: 0x2278FF8 VA: 0x2278FF8
	private object get_DefaultValue() { }

	// RVA: 0x22792A0 Offset: 0x22792A0 VA: 0x22792A0
	private MethodInfo get_GetMethodValue() { }

	// RVA: 0x22796D0 Offset: 0x22796D0 VA: 0x22796D0
	private bool get_IsExtender() { }

	// RVA: 0x2279740 Offset: 0x2279740 VA: 0x2279740 Slot: 15
	public override bool get_IsReadOnly() { }

	// RVA: 0x2279D68 Offset: 0x2279D68 VA: 0x2279D68 Slot: 16
	public override Type get_PropertyType() { }

	// RVA: 0x2279838 Offset: 0x2279838 VA: 0x2279838
	private MethodInfo get_SetMethodValue() { }

	// RVA: 0x2279D70 Offset: 0x2279D70 VA: 0x2279D70
	private MethodInfo get_ShouldSerializeMethodValue() { }

	// RVA: 0x2279F78 Offset: 0x2279F78 VA: 0x2279F78
	internal Type ExtenderGetReceiverType() { }

	// RVA: 0x2271A50 Offset: 0x2271A50 VA: 0x2271A50
	internal Type ExtenderGetType(IExtenderProvider provider) { }

	// RVA: 0x2271EF0 Offset: 0x2271EF0 VA: 0x2271EF0
	internal object ExtenderGetValue(IExtenderProvider provider, object component) { }

	// RVA: 0x2272058 Offset: 0x2272058 VA: 0x2272058
	internal void ExtenderSetValue(IExtenderProvider provider, object component, object value, PropertyDescriptor notifyDesc) { }

	// RVA: 0x22724CC Offset: 0x22724CC VA: 0x22724CC
	internal bool ExtenderShouldSerializeValue(IExtenderProvider provider, object component) { }

	// RVA: 0x2279F80 Offset: 0x2279F80 VA: 0x2279F80 Slot: 11
	protected override void FillAttributes(IList attributes) { }

	// RVA: 0x227A9B4 Offset: 0x227A9B4 VA: 0x227A9B4 Slot: 17
	public override object GetValue(object component) { }

	// RVA: 0x227ADA0 Offset: 0x227ADA0 VA: 0x227ADA0 Slot: 18
	protected override void OnValueChanged(object component, EventArgs e) { }

	// RVA: 0x227AE54 Offset: 0x227AE54 VA: 0x227AE54 Slot: 19
	public override void SetValue(object component, object value) { }

	// RVA: 0x227B394 Offset: 0x227B394 VA: 0x227B394 Slot: 20
	public override bool ShouldSerializeValue(object component) { }

	// RVA: 0x227B6C0 Offset: 0x227B6C0 VA: 0x227B6C0
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
