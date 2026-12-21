// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386039-386121

public class JProperty : JContainer // TypeDefIndex: 6940
{
	// Fields
	private readonly JProperty.JPropertyList _content; // 0x58
	private readonly string _name; // 0x60

	// Properties
	protected override IList<JToken> ChildrenTokens { get; }
	public string Name { get; }
	public JToken Value { get; set; }
	public override JTokenType Type { get; }

	// Methods

	// RVA: 0x1CBB194 Offset: 0x1CBB194 VA: 0x1CBB194 Slot: 46
	protected override IList<JToken> get_ChildrenTokens() { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1C6D8 Offset: 0xE1C6D8 VA: 0xE1C6D8
	// RVA: 0x1CBB19C Offset: 0x1CBB19C VA: 0x1CBB19C
	public string get_Name() { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1C6E8 Offset: 0xE1C6E8 VA: 0xE1C6E8
	// RVA: 0x1CB7B9C Offset: 0x1CB7B9C VA: 0x1CB7B9C
	public JToken get_Value() { }

	// RVA: 0x1CB9560 Offset: 0x1CB9560 VA: 0x1CB9560
	public void set_Value(JToken value) { }

	// RVA: 0x1CBB1A4 Offset: 0x1CBB1A4 VA: 0x1CBB1A4
	public void .ctor(JProperty other) { }

	// RVA: 0x1CBB234 Offset: 0x1CBB234 VA: 0x1CBB234 Slot: 53
	internal override JToken GetItem(int index) { }

	[NullableContextAttribute] // RVA: 0xE1C6F8 Offset: 0xE1C6F8 VA: 0xE1C6F8
	// RVA: 0x1CBB2C4 Offset: 0x1CBB2C4 VA: 0x1CBB2C4 Slot: 54
	internal override void SetItem(int index, JToken item) { }

	[NullableContextAttribute] // RVA: 0xE1C70C Offset: 0xE1C70C VA: 0xE1C70C
	// RVA: 0x1CBB40C Offset: 0x1CBB40C VA: 0x1CBB40C Slot: 52
	internal override bool RemoveItem(JToken item) { }

	// RVA: 0x1CBB500 Offset: 0x1CBB500 VA: 0x1CBB500 Slot: 51
	internal override void RemoveItemAt(int index) { }

	[NullableContextAttribute] // RVA: 0xE1C720 Offset: 0xE1C720 VA: 0xE1C720
	// RVA: 0x1CBB5F4 Offset: 0x1CBB5F4 VA: 0x1CBB5F4 Slot: 49
	internal override int IndexOfItem(JToken item) { }

	[NullableContextAttribute] // RVA: 0xE1C734 Offset: 0xE1C734 VA: 0xE1C734
	// RVA: 0x1CBB634 Offset: 0x1CBB634 VA: 0x1CBB634 Slot: 50
	internal override void InsertItem(int index, JToken item, bool skipParentCheck) { }

	[NullableContextAttribute] // RVA: 0xE1C748 Offset: 0xE1C748 VA: 0xE1C748
	// RVA: 0x1CBB794 Offset: 0x1CBB794 VA: 0x1CBB794 Slot: 57
	internal override bool ContainsItem(JToken item) { }

	// RVA: 0x1CBB7B8 Offset: 0x1CBB7B8 VA: 0x1CBB7B8 Slot: 55
	internal override void ClearItems() { }

	// RVA: 0x1CBB8AC Offset: 0x1CBB8AC VA: 0x1CBB8AC Slot: 11
	internal override JToken CloneToken() { }

	[DebuggerStepThroughAttribute] // RVA: 0xE1C75C Offset: 0xE1C75C VA: 0xE1C75C
	// RVA: 0x1CBB90C Offset: 0x1CBB90C VA: 0x1CBB90C Slot: 12
	public override JTokenType get_Type() { }

	// RVA: 0x1CB7FA0 Offset: 0x1CB7FA0 VA: 0x1CB7FA0
	internal void .ctor(string name) { }

	// RVA: 0x1CB9A70 Offset: 0x1CB9A70 VA: 0x1CB9A70
	public void .ctor(string name, object content) { }

	// RVA: 0x1CBB914 Offset: 0x1CBB914 VA: 0x1CBB914 Slot: 18
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	// RVA: 0x1CBB9A4 Offset: 0x1CBB9A4 VA: 0x1CBB9A4
	public static JProperty Load(JsonReader reader, JsonLoadSettings settings) { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xE149B0 Offset: 0xE149B0 VA: 0xE149B0
[NullableAttribute] // RVA: 0xE149B0 Offset: 0xE149B0 VA: 0xE149B0
