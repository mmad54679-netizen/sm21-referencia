// namespace: System.Data
// kind: class
// source: dump.cs lines 322721-323042

public class DataSet : MarshalByValueComponent, IXmlSerializable, ISerializable // TypeDefIndex: 5342
{
	// Fields
	private DataViewManager _defaultViewManager; // 0x20
	private readonly DataTableCollection _tableCollection; // 0x28
	private readonly DataRelationCollection _relationCollection; // 0x30
	internal PropertyCollection _extendedProperties; // 0x38
	private string _dataSetName; // 0x40
	private string _datasetPrefix; // 0x48
	internal string _namespaceURI; // 0x50
	private bool _enforceConstraints; // 0x58
	private bool _caseSensitive; // 0x59
	private CultureInfo _culture; // 0x60
	private bool _cultureUserSet; // 0x68
	internal bool _fInReadXml; // 0x69
	internal bool _fInLoadDiffgram; // 0x6A
	internal bool _fTopLevelTable; // 0x6B
	internal bool _fInitInProgress; // 0x6C
	internal bool _fEnableCascading; // 0x6D
	internal bool _fIsSchemaLoading; // 0x6E
	internal string _mainTableName; // 0x70
	private SerializationFormat _remotingFormat; // 0x78
	private object _defaultViewManagerLock; // 0x80
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x88
	private static XmlSchemaComplexType s_schemaTypeForWSDL; // 0x8
	internal bool _useDataSetSchemaOnly; // 0x8C
	internal bool _udtIsWrapped; // 0x8D
	[CompilerGeneratedAttribute] // RVA: 0xDF91EC Offset: 0xDF91EC VA: 0xDF91EC
	private PropertyChangedEventHandler PropertyChanging; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xDF91FC Offset: 0xDF91FC VA: 0xDF91FC
	private MergeFailedEventHandler MergeFailed; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xDF920C Offset: 0xDF920C VA: 0xDF920C
	private DataRowCreatedEventHandler DataRowCreated; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xDF921C Offset: 0xDF921C VA: 0xDF921C
	private DataSetClearEventhandler ClearFunctionCalled; // 0xA8

	// Properties
	[DefaultValueAttribute] // RVA: 0xDF9944 Offset: 0xDF9944 VA: 0xDF9944
	public SerializationFormat RemotingFormat { get; set; }
	[BrowsableAttribute] // RVA: 0xDF99BC Offset: 0xDF99BC VA: 0xDF99BC
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF99BC Offset: 0xDF99BC VA: 0xDF99BC
	public virtual SchemaSerializationMode SchemaSerializationMode { get; }
	[DefaultValueAttribute] // RVA: 0xDF99FC Offset: 0xDF99FC VA: 0xDF99FC
	public bool CaseSensitive { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9A10 Offset: 0xDF9A10 VA: 0xDF9A10
	public bool EnforceConstraints { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9A24 Offset: 0xDF9A24 VA: 0xDF9A24
	public string DataSetName { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9A5C Offset: 0xDF9A5C VA: 0xDF9A5C
	public string Namespace { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9A94 Offset: 0xDF9A94 VA: 0xDF9A94
	public string Prefix { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9ACC Offset: 0xDF9ACC VA: 0xDF9ACC
	public PropertyCollection ExtendedProperties { get; }
	public CultureInfo Locale { get; set; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9AE0 Offset: 0xDF9AE0 VA: 0xDF9AE0
	[BrowsableAttribute] // RVA: 0xDF9AE0 Offset: 0xDF9AE0 VA: 0xDF9AE0
	public override ISite Site { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9B20 Offset: 0xDF9B20 VA: 0xDF9B20
	public DataRelationCollection Relations { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9B34 Offset: 0xDF9B34 VA: 0xDF9B34
	public DataTableCollection Tables { get; }
	internal string MainTableName { get; set; }
	internal int ObjectID { get; }

	// Methods

	// RVA: 0x18140B8 Offset: 0x18140B8 VA: 0x18140B8
	public void .ctor() { }

	// RVA: 0x18142A0 Offset: 0x18142A0 VA: 0x18142A0
	public void .ctor(string dataSetName) { }

	// RVA: 0x18143F4 Offset: 0x18143F4 VA: 0x18143F4
	public SerializationFormat get_RemotingFormat() { }

	// RVA: 0x18143FC Offset: 0x18143FC VA: 0x18143FC
	public void set_RemotingFormat(SerializationFormat value) { }

	// RVA: 0x1814554 Offset: 0x1814554 VA: 0x1814554 Slot: 14
	public virtual SchemaSerializationMode get_SchemaSerializationMode() { }

	// RVA: 0x181455C Offset: 0x181455C VA: 0x181455C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1814564 Offset: 0x1814564 VA: 0x1814564
	protected void .ctor(SerializationInfo info, StreamingContext context, bool ConstructSchema) { }

	// RVA: 0x18147AC Offset: 0x18147AC VA: 0x18147AC Slot: 15
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1814CF8 Offset: 0x1814CF8 VA: 0x1814CF8 Slot: 16
	protected virtual void InitializeDerivedDataSet() { }

	// RVA: 0x18147B4 Offset: 0x18147B4 VA: 0x18147B4
	private void SerializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat) { }

	// RVA: 0x1814758 Offset: 0x1814758 VA: 0x1814758
	internal void DeserializeDataSet(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode) { }

	// RVA: 0x1816640 Offset: 0x1816640 VA: 0x1816640
	private void DeserializeDataSetSchema(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat, SchemaSerializationMode schemaSerializationMode) { }

	// RVA: 0x1816A7C Offset: 0x1816A7C VA: 0x1816A7C
	private void DeserializeDataSetData(SerializationInfo info, StreamingContext context, SerializationFormat remotingFormat) { }

	// RVA: 0x1814CFC Offset: 0x1814CFC VA: 0x1814CFC
	private void SerializeDataSetProperties(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1816C04 Offset: 0x1816C04 VA: 0x1816C04
	private void DeserializeDataSetProperties(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1815518 Offset: 0x1815518 VA: 0x1815518
	private void SerializeRelations(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1817A18 Offset: 0x1817A18 VA: 0x1817A18
	private void DeserializeRelations(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x18194C0 Offset: 0x18194C0 VA: 0x18194C0
	internal void FailedEnableConstraints() { }

	// RVA: 0x181965C Offset: 0x181965C VA: 0x181965C
	public bool get_CaseSensitive() { }

	// RVA: 0x1819664 Offset: 0x1819664 VA: 0x1819664
	public void set_CaseSensitive(bool value) { }

	// RVA: 0x1819F44 Offset: 0x1819F44 VA: 0x1819F44
	public bool get_EnforceConstraints() { }

	// RVA: 0x1819518 Offset: 0x1819518 VA: 0x1819518
	public void set_EnforceConstraints(bool value) { }

	// RVA: 0x181A640 Offset: 0x181A640 VA: 0x181A640
	internal void RestoreEnforceConstraints(bool value) { }

	// RVA: 0x1819F4C Offset: 0x1819F4C VA: 0x1819F4C
	internal void EnableConstraints() { }

	// RVA: 0x181A64C Offset: 0x181A64C VA: 0x181A64C
	public string get_DataSetName() { }

	// RVA: 0x18142CC Offset: 0x18142CC VA: 0x18142CC
	public void set_DataSetName(string value) { }

	// RVA: 0x181A6D4 Offset: 0x181A6D4 VA: 0x181A6D4
	public string get_Namespace() { }

	// RVA: 0x181A6DC Offset: 0x181A6DC VA: 0x181A6DC
	public void set_Namespace(string value) { }

	// RVA: 0x181B320 Offset: 0x181B320 VA: 0x181B320
	public string get_Prefix() { }

	// RVA: 0x181B328 Offset: 0x181B328 VA: 0x181B328
	public void set_Prefix(string value) { }

	// RVA: 0x1819454 Offset: 0x1819454 VA: 0x1819454
	public PropertyCollection get_ExtendedProperties() { }

	// RVA: 0x181B444 Offset: 0x181B444 VA: 0x181B444
	public CultureInfo get_Locale() { }

	// RVA: 0x181B44C Offset: 0x181B44C VA: 0x181B44C
	public void set_Locale(CultureInfo value) { }

	// RVA: 0x181B598 Offset: 0x181B598 VA: 0x181B598
	internal void SetLocaleValue(CultureInfo value, bool userSet) { }

	// RVA: 0x181C918 Offset: 0x181C918 VA: 0x181C918
	internal bool ShouldSerializeLocale() { }

	// RVA: 0x181C920 Offset: 0x181C920 VA: 0x181C920 Slot: 7
	public override ISite get_Site() { }

	// RVA: 0x181C928 Offset: 0x181C928 VA: 0x181C928
	public DataRelationCollection get_Relations() { }

	// RVA: 0x181C930 Offset: 0x181C930 VA: 0x181C930
	public DataTableCollection get_Tables() { }

	// RVA: 0x181C938 Offset: 0x181C938 VA: 0x181C938
	public void Clear() { }

	// RVA: 0x181CB14 Offset: 0x181CB14 VA: 0x181CB14 Slot: 17
	public virtual DataSet Clone() { }

	// RVA: 0x181636C Offset: 0x181636C VA: 0x181636C
	internal int EstimatedXmlStringSize() { }

	// RVA: 0x181DC38 Offset: 0x181DC38 VA: 0x181DC38
	internal string GetRemotingDiffGram(DataTable table) { }

	// RVA: 0x18161E0 Offset: 0x18161E0 VA: 0x18161E0
	internal string GetXmlSchemaForRemoting(DataTable table) { }

	// RVA: 0x181DD54 Offset: 0x181DD54 VA: 0x181DD54
	public void ReadXmlSchema(XmlReader reader) { }

	// RVA: 0x1818334 Offset: 0x1818334 VA: 0x1818334
	internal void ReadXmlSchema(XmlReader reader, bool denyResolving) { }

	// RVA: 0x181E11C Offset: 0x181E11C VA: 0x181E11C
	internal bool MoveToElement(XmlReader reader, int depth) { }

	// RVA: 0x181E570 Offset: 0x181E570 VA: 0x181E570
	private static void MoveToElement(XmlReader reader) { }

	// RVA: 0x181E1D4 Offset: 0x181E1D4 VA: 0x181E1D4
	internal void ReadEndElement(XmlReader reader) { }

	// RVA: 0x181DEA4 Offset: 0x181DEA4 VA: 0x181DEA4
	internal void ReadXSDSchema(XmlReader reader, bool denyResolving) { }

	// RVA: 0x181DD5C Offset: 0x181DD5C VA: 0x181DD5C
	internal void ReadXDRSchema(XmlReader reader) { }

	// RVA: 0x181E5F4 Offset: 0x181E5F4 VA: 0x181E5F4
	private void WriteXmlSchema(XmlWriter writer, SchemaFormat schemaFormat, Converter<Type, string> multipleTargetConverter) { }

	// RVA: 0x181E7E0 Offset: 0x181E7E0 VA: 0x181E7E0
	public XmlReadMode ReadXml(XmlReader reader) { }

	// RVA: 0x181E7E8 Offset: 0x181E7E8 VA: 0x181E7E8
	internal XmlReadMode ReadXml(XmlReader reader, bool denyResolving) { }

	// RVA: 0x181E278 Offset: 0x181E278 VA: 0x181E278
	internal void InferSchema(XmlDocument xdoc, string[] excludedNamespaces, XmlReadMode mode) { }

	// RVA: 0x18209B0 Offset: 0x18209B0 VA: 0x18209B0
	private bool IsEmpty() { }

	// RVA: 0x181F800 Offset: 0x181F800 VA: 0x181F800
	private void ReadXmlDiffgram(XmlReader reader) { }

	// RVA: 0x181944C Offset: 0x181944C VA: 0x181944C
	public XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode) { }

	// RVA: 0x1820D84 Offset: 0x1820D84 VA: 0x1820D84
	internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving) { }

	// RVA: 0x1816490 Offset: 0x1816490 VA: 0x1816490
	public void WriteXml(XmlWriter writer, XmlWriteMode mode) { }

	// RVA: 0x1820C54 Offset: 0x1820C54 VA: 0x1820C54
	public void Merge(DataSet dataSet) { }

	// RVA: 0x1821A74 Offset: 0x1821A74 VA: 0x1821A74
	public void Merge(DataSet dataSet, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	// RVA: 0x1821C70 Offset: 0x1821C70 VA: 0x1821C70 Slot: 18
	protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	// RVA: 0x1821C90 Offset: 0x1821C90 VA: 0x1821C90
	internal void OnMergeFailed(MergeFailedEventArgs mfevent) { }

	// RVA: 0x1821D14 Offset: 0x1821D14 VA: 0x1821D14
	internal void RaiseMergeFailed(DataTable table, string conflict, MissingSchemaAction missingSchemaAction) { }

	// RVA: 0x1821DC0 Offset: 0x1821DC0 VA: 0x1821DC0
	internal void OnDataRowCreated(DataRow row) { }

	// RVA: 0x181CAF0 Offset: 0x181CAF0 VA: 0x181CAF0
	internal void OnClearFunctionCalled(DataTable table) { }

	// RVA: 0x18221C4 Offset: 0x18221C4 VA: 0x18221C4 Slot: 19
	protected internal virtual void OnRemoveTable(DataTable table) { }

	// RVA: 0x18221C8 Offset: 0x18221C8 VA: 0x18221C8
	internal void OnRemovedTable(DataTable table) { }

	// RVA: 0x18221F0 Offset: 0x18221F0 VA: 0x18221F0 Slot: 20
	protected virtual void OnRemoveRelation(DataRelation relation) { }

	// RVA: 0x18221F4 Offset: 0x18221F4 VA: 0x18221F4
	internal void OnRemoveRelationHack(DataRelation relation) { }

	// RVA: 0x181A654 Offset: 0x181A654 VA: 0x181A654
	protected internal void RaisePropertyChanging(string name) { }

	// RVA: 0x1822204 Offset: 0x1822204 VA: 0x1822204
	internal DataTable[] TopLevelTables() { }

	// RVA: 0x182220C Offset: 0x182220C VA: 0x182220C
	internal DataTable[] TopLevelTables(bool forSchema) { }

	// RVA: 0x18229B0 Offset: 0x18229B0 VA: 0x18229B0 Slot: 21
	public virtual void Reset() { }

	// RVA: 0x18198F8 Offset: 0x18198F8 VA: 0x18198F8
	internal bool ValidateCaseConstraint() { }

	// RVA: 0x181C51C Offset: 0x181C51C VA: 0x181C51C
	internal bool ValidateLocaleConstraint() { }

	// RVA: 0x1822C18 Offset: 0x1822C18 VA: 0x1822C18 Slot: 22
	protected virtual void ReadXmlSerializable(XmlReader reader) { }

	// RVA: 0x1822EC4 Offset: 0x1822EC4 VA: 0x1822EC4
	public static XmlSchemaComplexType GetDataSetSchema(XmlSchemaSet schemaSet) { }

	// RVA: 0x18230C0 Offset: 0x18230C0 VA: 0x18230C0 Slot: 10
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x1823260 Offset: 0x1823260 VA: 0x1823260 Slot: 11
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0x18234C4 Offset: 0x18234C4 VA: 0x18234C4 Slot: 12
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x18234FC Offset: 0x18234FC VA: 0x18234FC
	internal string get_MainTableName() { }

	// RVA: 0x1823504 Offset: 0x1823504 VA: 0x1823504
	internal void set_MainTableName(string value) { }

	// RVA: 0x182350C Offset: 0x182350C VA: 0x182350C
	internal int get_ObjectID() { }
}

// Namespace: System.Data
