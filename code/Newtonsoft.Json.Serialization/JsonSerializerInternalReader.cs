// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 384155-384317

internal class JsonSerializerInternalReader : JsonSerializerInternalBase // TypeDefIndex: 6911
{
	// Methods

	// RVA: 0x1E2E21C Offset: 0x1E2E21C VA: 0x1E2E21C
	public void .ctor(JsonSerializer serializer) { }

	[NullableContextAttribute] // RVA: 0xE1BFD0 Offset: 0xE1BFD0 VA: 0xE1BFD0
	// RVA: 0x1E2E220 Offset: 0x1E2E220 VA: 0x1E2E220
	private JsonContract GetContractSafe(Type type) { }

	// RVA: 0x1E2E2BC Offset: 0x1E2E2BC VA: 0x1E2E2BC
	private JsonContract GetContract(Type type) { }

	[NullableContextAttribute] // RVA: 0xE1BFE4 Offset: 0xE1BFE4 VA: 0xE1BFE4
	// RVA: 0x1E2E384 Offset: 0x1E2E384 VA: 0x1E2E384
	public object Deserialize(JsonReader reader, Type objectType, bool checkAdditionalContent) { }

	// RVA: 0x1E2EFFC Offset: 0x1E2EFFC VA: 0x1E2EFFC
	private JsonSerializerProxy GetInternalSerializer() { }

	[NullableContextAttribute] // RVA: 0xE1BFF8 Offset: 0xE1BFF8 VA: 0xE1BFF8
	// RVA: 0x1E2F0EC Offset: 0x1E2F0EC VA: 0x1E2F0EC
	private JToken CreateJToken(JsonReader reader, JsonContract contract) { }

	// RVA: 0x1E2F360 Offset: 0x1E2F360 VA: 0x1E2F360
	private JToken CreateJObject(JsonReader reader) { }

	[NullableContextAttribute] // RVA: 0xE1C00C Offset: 0xE1C00C VA: 0xE1C00C
	// RVA: 0x1E2EB50 Offset: 0x1E2EB50 VA: 0x1E2EB50
	private object CreateValueInternal(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	[NullableContextAttribute] // RVA: 0xE1C020 Offset: 0xE1C020 VA: 0xE1C020
	// RVA: 0x1E30E20 Offset: 0x1E30E20 VA: 0x1E30E20
	private static bool CoerceEmptyStringToNull(Type objectType, JsonContract contract, string s) { }

	// RVA: 0x1E30F5C Offset: 0x1E30F5C VA: 0x1E30F5C
	internal string GetExpectedDescription(JsonContract contract) { }

	[NullableContextAttribute] // RVA: 0xE1C034 Offset: 0xE1C034 VA: 0xE1C034
	// RVA: 0x1E2E6BC Offset: 0x1E2E6BC VA: 0x1E2E6BC
	private JsonConverter GetConverter(JsonContract contract, JsonConverter memberConverter, JsonContainerContract containerContract, JsonProperty containerProperty) { }

	[NullableContextAttribute] // RVA: 0xE1C048 Offset: 0xE1C048 VA: 0xE1C048
	// RVA: 0x1E2F710 Offset: 0x1E2F710 VA: 0x1E2F710
	private object CreateObject(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue) { }

	[NullableContextAttribute] // RVA: 0xE1C05C Offset: 0xE1C05C VA: 0xE1C05C
	// RVA: 0x1E30FF4 Offset: 0x1E30FF4 VA: 0x1E30FF4
	private bool ReadMetadataPropertiesToken(JTokenReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	[NullableContextAttribute] // RVA: 0xE1C070 Offset: 0xE1C070 VA: 0xE1C070
	// RVA: 0x1E316D0 Offset: 0x1E316D0 VA: 0x1E316D0
	private bool ReadMetadataProperties(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, object existingValue, out object newValue, out string id) { }

	[NullableContextAttribute] // RVA: 0xE1C084 Offset: 0xE1C084 VA: 0xE1C084
	// RVA: 0x1E342EC Offset: 0x1E342EC VA: 0x1E342EC
	private void ResolveTypeName(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, string qualifiedTypeName) { }

	// RVA: 0x1E348C4 Offset: 0x1E348C4 VA: 0x1E348C4
	private JsonArrayContract EnsureArrayContract(JsonReader reader, Type objectType, JsonContract contract) { }

	[NullableContextAttribute] // RVA: 0xE1C098 Offset: 0xE1C098 VA: 0xE1C098
	// RVA: 0x1E301F0 Offset: 0x1E301F0 VA: 0x1E301F0
	private object CreateList(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, object existingValue, string id) { }

	[NullableContextAttribute] // RVA: 0xE1C0AC Offset: 0xE1C0AC VA: 0xE1C0AC
	// RVA: 0x1E31D10 Offset: 0x1E31D10 VA: 0x1E31D10
	private bool HasNoDefinedType(JsonContract contract) { }

	[NullableContextAttribute] // RVA: 0xE1C0C0 Offset: 0xE1C0C0 VA: 0xE1C0C0
	// RVA: 0x1E30878 Offset: 0x1E30878 VA: 0x1E30878
	private object EnsureType(JsonReader reader, object value, CultureInfo culture, JsonContract contract, Type targetType) { }

	// RVA: 0x1E358A4 Offset: 0x1E358A4 VA: 0x1E358A4
	private bool SetPropertyValue(JsonProperty property, JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target) { }

	[NullableContextAttribute] // RVA: 0xE1C0D4 Offset: 0xE1C0D4 VA: 0xE1C0D4
	// RVA: 0x1E35D6C Offset: 0x1E35D6C VA: 0x1E35D6C
	private bool CalculatePropertyDetails(JsonProperty property, ref JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, object target, out bool useExistingValue, out object currentValue, out JsonContract propertyContract, out bool gottenCurrentValue, out bool ignoredValue) { }

	// RVA: 0x1E363B4 Offset: 0x1E363B4 VA: 0x1E363B4
	private void AddReference(JsonReader reader, string id, object value) { }

	// RVA: 0x1E363A8 Offset: 0x1E363A8 VA: 0x1E363A8
	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag) { }

	[NullableContextAttribute] // RVA: 0xE1C0E8 Offset: 0xE1C0E8 VA: 0xE1C0E8
	// RVA: 0x1E362A4 Offset: 0x1E362A4 VA: 0x1E362A4
	private bool ShouldSetPropertyValue(JsonProperty property, JsonObjectContract contract, object value) { }

	// RVA: 0x1E34A58 Offset: 0x1E34A58 VA: 0x1E34A58
	private IList CreateNewList(JsonReader reader, JsonArrayContract contract, out bool createdFromNonDefaultCreator) { }

	// RVA: 0x1E32A58 Offset: 0x1E32A58 VA: 0x1E32A58
	private IDictionary CreateNewDictionary(JsonReader reader, JsonDictionaryContract contract, out bool createdFromNonDefaultCreator) { }

	// RVA: 0x1E3676C Offset: 0x1E3676C VA: 0x1E3676C
	private void OnDeserializing(JsonReader reader, JsonContract contract, object value) { }

	// RVA: 0x1E36990 Offset: 0x1E36990 VA: 0x1E36990
	private void OnDeserialized(JsonReader reader, JsonContract contract, object value) { }

	// RVA: 0x1E32D08 Offset: 0x1E32D08 VA: 0x1E32D08
	private object PopulateDictionary(IDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, JsonProperty containerProperty, string id) { }

	// RVA: 0x1E35260 Offset: 0x1E35260 VA: 0x1E35260
	private object PopulateMultidimensionalArray(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	// RVA: 0x1E36BB4 Offset: 0x1E36BB4 VA: 0x1E36BB4
	private void ThrowUnexpectedEndException(JsonReader reader, JsonContract contract, object currentObject, string message) { }

	// RVA: 0x1E34D70 Offset: 0x1E34D70 VA: 0x1E34D70
	private object PopulateList(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id) { }

	// RVA: 0x1E33C60 Offset: 0x1E33C60 VA: 0x1E33C60
	private object CreateISerializable(JsonReader reader, JsonISerializableContract contract, JsonProperty member, string id) { }

	// RVA: 0x1E2C2CC Offset: 0x1E2C2CC VA: 0x1E2C2CC
	internal object CreateISerializableItem(JToken token, Type type, JsonISerializableContract contract, JsonProperty member) { }

	// RVA: 0x1E3360C Offset: 0x1E3360C VA: 0x1E3360C
	private object CreateDynamic(JsonReader reader, JsonDynamicContract contract, JsonProperty member, string id) { }

	// RVA: 0x1E36D0C Offset: 0x1E36D0C VA: 0x1E36D0C
	private object CreateObjectUsingCreatorWithParameters(JsonReader reader, JsonObjectContract contract, JsonProperty containerProperty, ObjectConstructor<object> creator, string id) { }

	// RVA: 0x1E2E734 Offset: 0x1E2E734 VA: 0x1E2E734
	private object DeserializeConvertable(JsonConverter converter, JsonReader reader, Type objectType, object existingValue) { }

	// RVA: 0x1E3879C Offset: 0x1E3879C VA: 0x1E3879C
	private List<JsonSerializerInternalReader.CreatorPropertyContext> ResolvePropertyAndCreatorValues(JsonObjectContract contract, JsonProperty containerProperty, JsonReader reader, Type objectType) { }

	// RVA: 0x1E31E0C Offset: 0x1E31E0C VA: 0x1E31E0C
	public object CreateNewObject(JsonReader reader, JsonObjectContract objectContract, JsonProperty containerMember, JsonProperty containerProperty, string id, out bool createdFromNonDefaultCreator) { }

	// RVA: 0x1E3209C Offset: 0x1E3209C VA: 0x1E3209C
	private object PopulateObject(object newObject, JsonReader reader, JsonObjectContract contract, JsonProperty member, string id) { }

	// RVA: 0x1E394C0 Offset: 0x1E394C0 VA: 0x1E394C0
	private bool ShouldDeserialize(JsonReader reader, JsonProperty property, object target) { }

	// RVA: 0x1E2F604 Offset: 0x1E2F604 VA: 0x1E2F604
	private bool CheckPropertyName(JsonReader reader, string memberName) { }

	// RVA: 0x1E39308 Offset: 0x1E39308 VA: 0x1E39308
	private void SetExtensionData(JsonObjectContract contract, JsonProperty member, JsonReader reader, string memberName, object o) { }

	// RVA: 0x1E39230 Offset: 0x1E39230 VA: 0x1E39230
	private object ReadExtensionDataValue(JsonObjectContract contract, JsonProperty member, JsonReader reader) { }

	// RVA: 0x1E38DBC Offset: 0x1E38DBC VA: 0x1E38DBC
	private void EndProcessProperty(object newObject, JsonReader reader, JsonObjectContract contract, int initialDepth, JsonProperty property, JsonSerializerInternalReader.PropertyPresence presence, bool setDefaultValue) { }

	// RVA: 0x1E39724 Offset: 0x1E39724 VA: 0x1E39724
	private void SetPropertyPresence(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, JsonSerializerInternalReader.PropertyPresence> requiredProperties) { }

	// RVA: 0x1E2EF88 Offset: 0x1E2EF88 VA: 0x1E2EF88
	private void HandleError(JsonReader reader, bool readPastError, int initialDepth) { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE1442C Offset: 0xE1442C VA: 0xE1442C
