// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 389360-389498

public class XmlNodeConverter : JsonConverter // TypeDefIndex: 7015
{
	// Fields
	internal static readonly List<IXmlNode> EmptyChildNodes; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE1A33C Offset: 0xE1A33C VA: 0xE1A33C
	[NullableAttribute] // RVA: 0xE1A33C Offset: 0xE1A33C VA: 0xE1A33C
	private string <DeserializeRootElementName>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE1A378 Offset: 0xE1A378 VA: 0xE1A378
	private bool <WriteArrayAttribute>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE1A388 Offset: 0xE1A388 VA: 0xE1A388
	private bool <OmitRootObject>k__BackingField; // 0x19
	[CompilerGeneratedAttribute] // RVA: 0xE1A398 Offset: 0xE1A398 VA: 0xE1A398
	private bool <EncodeSpecialCharacters>k__BackingField; // 0x1A

	// Properties
	[NullableAttribute] // RVA: 0xE226E8 Offset: 0xE226E8 VA: 0xE226E8
	public string DeserializeRootElementName { get; }
	public bool WriteArrayAttribute { get; }
	public bool OmitRootObject { get; }
	public bool EncodeSpecialCharacters { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1D884 Offset: 0xE1D884 VA: 0xE1D884
	[CompilerGeneratedAttribute] // RVA: 0xE1D884 Offset: 0xE1D884 VA: 0xE1D884
	// RVA: 0x1A4B930 Offset: 0x1A4B930 VA: 0x1A4B930
	public string get_DeserializeRootElementName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1D8C0 Offset: 0xE1D8C0 VA: 0xE1D8C0
	// RVA: 0x1A4B938 Offset: 0x1A4B938 VA: 0x1A4B938
	public bool get_WriteArrayAttribute() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1D8D0 Offset: 0xE1D8D0 VA: 0xE1D8D0
	// RVA: 0x1A4B940 Offset: 0x1A4B940 VA: 0x1A4B940
	public bool get_OmitRootObject() { }

	[CompilerGeneratedAttribute] // RVA: 0xE1D8E0 Offset: 0xE1D8E0 VA: 0xE1D8E0
	// RVA: 0x1A4B948 Offset: 0x1A4B948 VA: 0x1A4B948
	public bool get_EncodeSpecialCharacters() { }

	// RVA: 0x1A4B950 Offset: 0x1A4B950 VA: 0x1A4B950 Slot: 4
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	// RVA: 0x1A4BA8C Offset: 0x1A4BA8C VA: 0x1A4BA8C
	private IXmlNode WrapXml(object value) { }

	// RVA: 0x1A4BB8C Offset: 0x1A4BB8C VA: 0x1A4BB8C
	private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager) { }

	// RVA: 0x1A4DA44 Offset: 0x1A4DA44 VA: 0x1A4DA44
	private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager) { }

	// RVA: 0x1A4DD80 Offset: 0x1A4DD80 VA: 0x1A4DD80
	private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager) { }

	// RVA: 0x1A4E168 Offset: 0x1A4E168 VA: 0x1A4E168
	private bool IsArray(IXmlNode node) { }

	// RVA: 0x1A4E4A0 Offset: 0x1A4E4A0 VA: 0x1A4E4A0
	private void SerializeGroupedNodes(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	// RVA: 0x1A4ECCC Offset: 0x1A4ECCC VA: 0x1A4ECCC
	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, List<IXmlNode> groupedNodes, string elementNames) { }

	// RVA: 0x1A4EE30 Offset: 0x1A4EE30 VA: 0x1A4EE30
	private void WriteGroupedNodes(JsonWriter writer, XmlNamespaceManager manager, bool writePropertyName, IXmlNode node, string elementNames) { }

	// RVA: 0x1A4C17C Offset: 0x1A4C17C VA: 0x1A4C17C
	private void SerializeNode(JsonWriter writer, IXmlNode node, XmlNamespaceManager manager, bool writePropertyName) { }

	// RVA: 0x1A4EF04 Offset: 0x1A4EF04 VA: 0x1A4EF04
	private static bool AllSameName(IXmlNode node) { }

	// RVA: 0x1A4F418 Offset: 0x1A4F418 VA: 0x1A4F418 Slot: 5
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	// RVA: 0x1A506F0 Offset: 0x1A506F0 VA: 0x1A506F0
	private void DeserializeValue(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, string propertyName, IXmlNode currentNode) { }

	// RVA: 0x1A4FC20 Offset: 0x1A4FC20 VA: 0x1A4FC20
	private void ReadElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, XmlNamespaceManager manager) { }

	// RVA: 0x1A527DC Offset: 0x1A527DC VA: 0x1A527DC
	private void CreateElement(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string elementName, XmlNamespaceManager manager, string elementPrefix, Dictionary<string, string> attributeNameValues) { }

	// RVA: 0x1A52458 Offset: 0x1A52458 VA: 0x1A52458
	private static void AddAttribute(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName, string attributeName, XmlNamespaceManager manager, string attributePrefix) { }

	// RVA: 0x1A50CCC Offset: 0x1A50CCC VA: 0x1A50CCC
	private static string ConvertTokenToXmlValue(JsonReader reader) { }

	// RVA: 0x1A51B74 Offset: 0x1A51B74 VA: 0x1A51B74
	private void ReadArrayElements(JsonReader reader, IXmlDocument document, string propertyName, IXmlNode currentNode, XmlNamespaceManager manager) { }

	// RVA: 0x1A52FAC Offset: 0x1A52FAC VA: 0x1A52FAC
	private void AddJsonArrayAttribute(IXmlElement element, IXmlDocument document) { }

	// RVA: 0x1A51EB0 Offset: 0x1A51EB0 VA: 0x1A51EB0
	private bool ShouldReadInto(JsonReader reader) { }

	// RVA: 0x1A51EFC Offset: 0x1A51EFC VA: 0x1A51EFC
	private Dictionary<string, string> ReadAttributeElements(JsonReader reader, XmlNamespaceManager manager) { }

	// RVA: 0x1A5134C Offset: 0x1A5134C VA: 0x1A5134C
	private void CreateInstruction(JsonReader reader, IXmlDocument document, IXmlNode currentNode, string propertyName) { }

	// RVA: 0x1A517CC Offset: 0x1A517CC VA: 0x1A517CC
	private void CreateDocumentType(JsonReader reader, IXmlDocument document, IXmlNode currentNode) { }

	// RVA: 0x1A52DC4 Offset: 0x1A52DC4 VA: 0x1A52DC4
	private IXmlElement CreateElement(string elementName, IXmlDocument document, string elementPrefix, XmlNamespaceManager manager) { }

	// RVA: 0x1A4FF14 Offset: 0x1A4FF14 VA: 0x1A4FF14
	private void DeserializeNode(JsonReader reader, IXmlDocument document, XmlNamespaceManager manager, IXmlNode currentNode) { }

	// RVA: 0x1A532C8 Offset: 0x1A532C8 VA: 0x1A532C8
	private bool IsNamespaceAttribute(string attributeName, out string prefix) { }

	// RVA: 0x1A4F174 Offset: 0x1A4F174 VA: 0x1A4F174
	private bool ValueAttributes(List<IXmlNode> c) { }

	// RVA: 0x1A533AC Offset: 0x1A533AC VA: 0x1A533AC Slot: 6
	public override bool CanConvert(Type valueType) { }

	// RVA: 0x1A53450 Offset: 0x1A53450 VA: 0x1A53450
	private bool IsXObject(Type valueType) { }

	// RVA: 0x1A534E0 Offset: 0x1A534E0 VA: 0x1A534E0
	private bool IsXmlNode(Type valueType) { }

	// RVA: 0x1A53570 Offset: 0x1A53570 VA: 0x1A53570
	public void .ctor() { }

	// RVA: 0x1A53578 Offset: 0x1A53578 VA: 0x1A53578
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json.Bson
[ObsoleteAttribute] // RVA: 0xE1579C Offset: 0xE1579C VA: 0xE1579C
