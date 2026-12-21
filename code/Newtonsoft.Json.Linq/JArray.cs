// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 385292-385384

public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable // TypeDefIndex: 6931
{
	// Fields
	private readonly List<JToken> _values; // 0x58

	// Properties
	protected override IList<JToken> ChildrenTokens { get; }
	public override JTokenType Type { get; }
	[NullableAttribute] // RVA: 0xE223D4 Offset: 0xE223D4 VA: 0xE223D4
	public override JToken Item { get; }
	public JToken Item { get; set; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: 0x1CB3C60 Offset: 0x1CB3C60 VA: 0x1CB3C60 Slot: 46
	protected override IList<JToken> get_ChildrenTokens() { }

	// RVA: 0x1CB3C68 Offset: 0x1CB3C68 VA: 0x1CB3C68 Slot: 12
	public override JTokenType get_Type() { }

	// RVA: 0x1CB3C70 Offset: 0x1CB3C70 VA: 0x1CB3C70
	public void .ctor() { }

	// RVA: 0x1CB3D44 Offset: 0x1CB3D44 VA: 0x1CB3D44
	public void .ctor(JArray other) { }

	// RVA: 0x1CB4050 Offset: 0x1CB4050 VA: 0x1CB4050
	public void .ctor(object content) { }

	// RVA: 0x1CB40E0 Offset: 0x1CB40E0 VA: 0x1CB40E0 Slot: 11
	internal override JToken CloneToken() { }

	// RVA: 0x1CB4140 Offset: 0x1CB4140 VA: 0x1CB4140
	public static JArray Load(JsonReader reader, JsonLoadSettings settings) { }

	// RVA: 0x1CB4638 Offset: 0x1CB4638 VA: 0x1CB4638
	public static JArray Parse(string json) { }

	// RVA: 0x1CB4640 Offset: 0x1CB4640 VA: 0x1CB4640
	public static JArray Parse(string json, JsonLoadSettings settings) { }

	// RVA: 0x1CB47A0 Offset: 0x1CB47A0 VA: 0x1CB47A0 Slot: 18
	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	// RVA: 0x1CB4878 Offset: 0x1CB4878 VA: 0x1CB4878 Slot: 14
	public override JToken get_Item(object key) { }

	// RVA: 0x1CB49A8 Offset: 0x1CB49A8 VA: 0x1CB49A8 Slot: 20
	public JToken get_Item(int index) { }

	// RVA: 0x1CB49B8 Offset: 0x1CB49B8 VA: 0x1CB49B8 Slot: 21
	public void set_Item(int index, JToken value) { }

	[NullableContextAttribute] // RVA: 0xE1C3FC Offset: 0xE1C3FC VA: 0xE1C3FC
	// RVA: 0x1CB49C8 Offset: 0x1CB49C8 VA: 0x1CB49C8 Slot: 49
	internal override int IndexOfItem(JToken item) { }

	// RVA: 0x1CB4A40 Offset: 0x1CB4A40 VA: 0x1CB4A40 Slot: 22
	public int IndexOf(JToken item) { }

	// RVA: 0x1CB4A50 Offset: 0x1CB4A50 VA: 0x1CB4A50 Slot: 23
	public void Insert(int index, JToken item) { }

	// RVA: 0x1CB4A64 Offset: 0x1CB4A64 VA: 0x1CB4A64 Slot: 24
	public void RemoveAt(int index) { }

	// RVA: 0x1CB4A74 Offset: 0x1CB4A74 VA: 0x1CB4A74 Slot: 4
	public IEnumerator<JToken> GetEnumerator() { }

	// RVA: 0x1CB4AEC Offset: 0x1CB4AEC VA: 0x1CB4AEC Slot: 27
	public void Add(JToken item) { }

	// RVA: 0x1CB4AFC Offset: 0x1CB4AFC VA: 0x1CB4AFC Slot: 28
	public void Clear() { }

	// RVA: 0x1CB4B0C Offset: 0x1CB4B0C VA: 0x1CB4B0C Slot: 29
	public bool Contains(JToken item) { }

	// RVA: 0x1CB4B1C Offset: 0x1CB4B1C VA: 0x1CB4B1C Slot: 30
	public void CopyTo(JToken[] array, int arrayIndex) { }

	// RVA: 0x1CB4B2C Offset: 0x1CB4B2C VA: 0x1CB4B2C Slot: 26
	public bool get_IsReadOnly() { }

	// RVA: 0x1CB4B34 Offset: 0x1CB4B34 VA: 0x1CB4B34 Slot: 31
	public bool Remove(JToken item) { }
}

// Namespace: Newtonsoft.Json.Linq
[NullableAttribute] // RVA: 0xE14758 Offset: 0xE14758 VA: 0xE14758
[DefaultMemberAttribute] // RVA: 0xE14758 Offset: 0xE14758 VA: 0xE14758
[NullableContextAttribute] // RVA: 0xE14758 Offset: 0xE14758 VA: 0xE14758
