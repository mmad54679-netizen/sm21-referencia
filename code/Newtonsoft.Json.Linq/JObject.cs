// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 385804-385954

public class JObject : JContainer, IDictionary<string, JToken>, ICollection<KeyValuePair<string, JToken>>, IEnumerable<KeyValuePair<string, JToken>>, IEnumerable, INotifyPropertyChanged, ICustomTypeDescriptor // TypeDefIndex: 6936
{
	// Fields
	private readonly JPropertyKeyedCollection _properties; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE18DCC Offset: 0xE18DCC VA: 0xE18DCC
	[NullableAttribute] // RVA: 0xE18DCC Offset: 0xE18DCC VA: 0xE18DCC
	private PropertyChangedEventHandler PropertyChanged; // 0x60
	[NullableAttribute] // RVA: 0xE18E08 Offset: 0xE18E08 VA: 0xE18E08
	[CompilerGeneratedAttribute] // RVA: 0xE18E08 Offset: 0xE18E08 VA: 0xE18E08
	private PropertyChangingEventHandler PropertyChanging; // 0x68

	// Properties
	protected override IList<JToken> ChildrenTokens { get; }
	public override JTokenType Type { get; }
	[NullableAttribute] // RVA: 0xE22438 Offset: 0xE22438 VA: 0xE22438
	public override JToken Item { get; }
	[NullableAttribute] // RVA: 0xE2244C Offset: 0xE2244C VA: 0xE2244C
	public JToken Item { get; set; }
	private ICollection<string> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Keys { get; }
	[NullableAttribute] // RVA: 0xE22460 Offset: 0xE22460 VA: 0xE22460
	private ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Values { get; }
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.IsReadOnly { get; }

	// Methods

	// RVA: 0x1CB8C40 Offset: 0x1CB8C40 VA: 0x1CB8C40 Slot: 46
	protected override IList<JToken> get_ChildrenTokens() { }

	// RVA: 0x1CB7BB8 Offset: 0x1CB7BB8 VA: 0x1CB7BB8
	public void .ctor() { }

	// RVA: 0x1CB8CC0 Offset: 0x1CB8CC0 VA: 0x1CB8CC0
	public void .ctor(JObject other) { }

	[NullableContextAttribute] // RVA: 0xE1C5E8 Offset: 0xE1C5E8 VA: 0xE1C5E8
	// RVA: 0x1CB8D30 Offset: 0x1CB8D30 VA: 0x1CB8D30 Slot: 49
	internal override int IndexOfItem(JToken item) { }

	[NullableContextAttribute] // RVA: 0xE1C5FC Offset: 0xE1C5FC VA: 0xE1C5FC
	// RVA: 0x1CB8DF0 Offset: 0x1CB8DF0 VA: 0x1CB8DF0 Slot: 50
	internal override void InsertItem(int index, JToken item, bool skipParentCheck) { }

	// RVA: 0x1CB8E5C Offset: 0x1CB8E5C VA: 0x1CB8E5C Slot: 59
	internal override void ValidateToken(JToken o, JToken existing) { }

	// RVA: 0x1CB9110 Offset: 0x1CB9110 VA: 0x1CB9110
	internal void InternalPropertyChanged(JProperty childProperty) { }

	// RVA: 0x1CB9258 Offset: 0x1CB9258 VA: 0x1CB9258
	internal void InternalPropertyChanging(JProperty childProperty) { }

	// RVA: 0x1CB927C Offset: 0x1CB927C VA: 0x1CB927C Slot: 11
	internal override JToken CloneToken() { }

	// RVA: 0x1CB92DC Offset: 0x1CB92DC VA: 0x1CB92DC Slot: 12
	public override JTokenType get_Type() { }

	// RVA: 0x1CB92E4 Offset: 0x1CB92E4 VA: 0x1CB92E4
	public IEnumerable<JProperty> Properties() { }

	// RVA: 0x1CB7E1C Offset: 0x1CB7E1C VA: 0x1CB7E1C
	public JProperty Property(string name, StringComparison comparison) { }

	// RVA: 0x1CB9334 Offset: 0x1CB9334 VA: 0x1CB9334 Slot: 14
	public override JToken get_Item(object key) { }

	// RVA: 0x1CB9450 Offset: 0x1CB9450 VA: 0x1CB9450 Slot: 61
	public JToken get_Item(string propertyName) { }

	// RVA: 0x1CB94D8 Offset: 0x1CB94D8 VA: 0x1CB94D8 Slot: 62
	public void set_Item(string propertyName, JToken value) { }

	// RVA: 0x1CB9668 Offset: 0x1CB9668 VA: 0x1CB9668
	public static JObject Load(JsonReader reader, JsonLoadSettings settings) { }

	// RVA: 0x1CB9824 Offset: 0x1CB9824 VA: 0x1CB9824
	public static JObject Parse(string json) { }

	// RVA: 0x1CB982C Offset: 0x1CB982C VA: 0x1CB982C
	public static JObject Parse(string json, JsonLoadSettings settings) { }

	// RVA: 0x1CB998C Offset: 0x1CB998C VA: 0x1CB998C Slot: 18
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	// RVA: 0x1CB95E4 Offset: 0x1CB95E4 VA: 0x1CB95E4 Slot: 66
	public void Add(string propertyName, JToken value) { }

	// RVA: 0x1CB9B44 Offset: 0x1CB9B44 VA: 0x1CB9B44 Slot: 65
	public bool ContainsKey(string propertyName) { }

	// RVA: 0x1CB9C6C Offset: 0x1CB9C6C VA: 0x1CB9C6C Slot: 63
	private ICollection<string> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Keys() { }

	// RVA: 0x1CB9CE4 Offset: 0x1CB9CE4 VA: 0x1CB9CE4 Slot: 67
	public bool Remove(string propertyName) { }

	// RVA: 0x1CB9D9C Offset: 0x1CB9D9C VA: 0x1CB9D9C Slot: 68
	public bool TryGetValue(string propertyName, out JToken value) { }

	// RVA: 0x1CB9DE4 Offset: 0x1CB9DE4 VA: 0x1CB9DE4 Slot: 64
	private ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Values() { }

	// RVA: 0x1CB9E44 Offset: 0x1CB9E44 VA: 0x1CB9E44 Slot: 71
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Add(KeyValuePair<string, JToken> item) { }

	// RVA: 0x1CB9EC8 Offset: 0x1CB9EC8 VA: 0x1CB9EC8 Slot: 72
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Clear() { }

	// RVA: 0x1CB9ED8 Offset: 0x1CB9ED8 VA: 0x1CB9ED8 Slot: 73
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Contains(KeyValuePair<string, JToken> item) { }

	// RVA: 0x1CB9F54 Offset: 0x1CB9F54 VA: 0x1CB9F54 Slot: 74
	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.CopyTo(KeyValuePair<string, JToken>[] array, int arrayIndex) { }

	// RVA: 0x1CBA308 Offset: 0x1CBA308 VA: 0x1CBA308 Slot: 70
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_IsReadOnly() { }

	// RVA: 0x1CBA310 Offset: 0x1CBA310 VA: 0x1CBA310 Slot: 75
	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Remove(KeyValuePair<string, JToken> item) { }

	[IteratorStateMachineAttribute] // RVA: 0xE1C610 Offset: 0xE1C610 VA: 0xE1C610
	// RVA: 0x1CBA454 Offset: 0x1CBA454 VA: 0x1CBA454 Slot: 76
	public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator() { }

	// RVA: 0x1CBA4F0 Offset: 0x1CBA4F0 VA: 0x1CBA4F0 Slot: 82
	protected virtual void OnPropertyChanged(string propertyName) { }

	// RVA: 0x1CBA584 Offset: 0x1CBA584 VA: 0x1CBA584 Slot: 83
	protected virtual void OnPropertyChanging(string propertyName) { }

	// RVA: 0x1CBA618 Offset: 0x1CBA618 VA: 0x1CBA618 Slot: 79
	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	// RVA: 0x1CBA6C4 Offset: 0x1CBA6C4 VA: 0x1CBA6C4 Slot: 80
	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	// RVA: 0x1CBA988 Offset: 0x1CBA988 VA: 0x1CBA988 Slot: 77
	private AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	// RVA: 0x1CBA9F0 Offset: 0x1CBA9F0 VA: 0x1CBA9F0 Slot: 78
	private TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	// RVA: 0x1CBAA4C Offset: 0x1CBAA4C VA: 0x1CBAA4C Slot: 81
	private object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	// RVA: 0x1CBAAD8 Offset: 0x1CBAAD8 VA: 0x1CBAAD8 Slot: 19
	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE148E4 Offset: 0xE148E4 VA: 0xE148E4
