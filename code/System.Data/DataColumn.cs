// namespace: System.Data
// kind: class
// source: dump.cs lines 319862-320304

public class DataColumn : MarshalByValueComponent // TypeDefIndex: 5302
{
	// Fields
	private bool _allowNull; // 0x20
	private string _caption; // 0x28
	private string _columnName; // 0x30
	private Type _dataType; // 0x38
	private StorageType _storageType; // 0x40
	internal object _defaultValue; // 0x48
	private DataSetDateTime _dateTimeMode; // 0x50
	private DataExpression _expression; // 0x58
	private int _maxLength; // 0x60
	private int _ordinal; // 0x64
	private bool _readOnly; // 0x68
	internal Index _sortIndex; // 0x70
	internal DataTable _table; // 0x78
	private bool _unique; // 0x80
	internal MappingType _columnMapping; // 0x84
	internal int _hashCode; // 0x88
	internal int _errors; // 0x8C
	private bool _isSqlType; // 0x90
	private bool _implementsINullable; // 0x91
	private bool _implementsIChangeTracking; // 0x92
	private bool _implementsIRevertibleChangeTracking; // 0x93
	private bool _implementsIXMLSerializable; // 0x94
	private bool _defaultValueIsNull; // 0x95
	internal List<DataColumn> _dependentColumns; // 0x98
	internal PropertyCollection _extendedProperties; // 0xA0
	private DataStorage _storage; // 0xA8
	private AutoIncrementValue _autoInc; // 0xB0
	internal string _columnUri; // 0xB8
	private string _columnPrefix; // 0xC0
	internal string _encodedColumnName; // 0xC8
	internal SimpleType _simpleType; // 0xD0
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xDF90FC Offset: 0xDF90FC VA: 0xDF90FC
	private string <XmlDataType>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xDF910C Offset: 0xDF910C VA: 0xDF910C
	private PropertyChangedEventHandler PropertyChanging; // 0xE8

	// Properties
	[DefaultValueAttribute] // RVA: 0xDF9430 Offset: 0xDF9430 VA: 0xDF9430
	public bool AllowDBNull { get; set; }
	[RefreshPropertiesAttribute] // RVA: 0xDF9444 Offset: 0xDF9444 VA: 0xDF9444
	[DefaultValueAttribute] // RVA: 0xDF9444 Offset: 0xDF9444 VA: 0xDF9444
	public bool AutoIncrement { get; set; }
	internal object AutoIncrementCurrent { get; set; }
	internal AutoIncrementValue AutoInc { get; }
	[DefaultValueAttribute] // RVA: 0xDF9484 Offset: 0xDF9484 VA: 0xDF9484
	public long AutoIncrementSeed { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9498 Offset: 0xDF9498 VA: 0xDF9498
	public long AutoIncrementStep { get; set; }
	public string Caption { get; set; }
	[RefreshPropertiesAttribute] // RVA: 0xDF94AC Offset: 0xDF94AC VA: 0xDF94AC
	[DefaultValueAttribute] // RVA: 0xDF94AC Offset: 0xDF94AC VA: 0xDF94AC
	public string ColumnName { get; set; }
	internal string EncodedColumnName { get; }
	internal IFormatProvider FormatProvider { get; }
	internal CultureInfo Locale { get; }
	internal int ObjectID { get; }
	[DefaultValueAttribute] // RVA: 0xDF94FC Offset: 0xDF94FC VA: 0xDF94FC
	public string Prefix { get; set; }
	internal bool Computed { get; }
	internal DataExpression DataExpression { get; }
	[DefaultValueAttribute] // RVA: 0xDF9534 Offset: 0xDF9534 VA: 0xDF9534
	[TypeConverterAttribute] // RVA: 0xDF9534 Offset: 0xDF9534 VA: 0xDF9534
	[RefreshPropertiesAttribute] // RVA: 0xDF9534 Offset: 0xDF9534 VA: 0xDF9534
	public Type DataType { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF95D4 Offset: 0xDF95D4 VA: 0xDF95D4
	[RefreshPropertiesAttribute] // RVA: 0xDF95D4 Offset: 0xDF95D4 VA: 0xDF95D4
	public DataSetDateTime DateTimeMode { get; set; }
	[TypeConverterAttribute] // RVA: 0xDF9664 Offset: 0xDF9664 VA: 0xDF9664
	public object DefaultValue { get; set; }
	internal bool DefaultValueIsNull { get; }
	[DefaultValueAttribute] // RVA: 0xDF96C8 Offset: 0xDF96C8 VA: 0xDF96C8
	[RefreshPropertiesAttribute] // RVA: 0xDF96C8 Offset: 0xDF96C8 VA: 0xDF96C8
	public string Expression { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9718 Offset: 0xDF9718 VA: 0xDF9718
	public PropertyCollection ExtendedProperties { get; }
	internal bool HasData { get; }
	internal bool ImplementsINullable { get; }
	internal bool ImplementsIChangeTracking { get; }
	internal bool ImplementsIRevertibleChangeTracking { get; }
	internal bool IsValueType { get; }
	internal bool IsSqlType { get; }
	[DefaultValueAttribute] // RVA: 0xDF972C Offset: 0xDF972C VA: 0xDF972C
	public int MaxLength { get; set; }
	public string Namespace { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9740 Offset: 0xDF9740 VA: 0xDF9740
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9740 Offset: 0xDF9740 VA: 0xDF9740
	public int Ordinal { get; }
	[DefaultValueAttribute] // RVA: 0xDF9780 Offset: 0xDF9780 VA: 0xDF9780
	public bool ReadOnly { get; set; }
	[DebuggerBrowsableAttribute] // RVA: 0xDF9794 Offset: 0xDF9794 VA: 0xDF9794
	private Index SortIndex { get; }
	[BrowsableAttribute] // RVA: 0xDF97A8 Offset: 0xDF97A8 VA: 0xDF97A8
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF97A8 Offset: 0xDF97A8 VA: 0xDF97A8
	public DataTable Table { get; }
	internal object Item { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF97E8 Offset: 0xDF97E8 VA: 0xDF97E8
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF97E8 Offset: 0xDF97E8 VA: 0xDF97E8
	public bool Unique { get; set; }
	internal string XmlDataType { get; set; }
	internal SimpleType SimpleType { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9828 Offset: 0xDF9828 VA: 0xDF9828
	public virtual MappingType ColumnMapping { get; set; }
	internal bool IsCustomType { get; }
	internal bool ImplementsIXMLSerializable { get; }

	// Methods

	// RVA: 0x2235880 Offset: 0x2235880 VA: 0x2235880
	public void .ctor() { }

	// RVA: 0x2235BC8 Offset: 0x2235BC8 VA: 0x2235BC8
	public void .ctor(string columnName, Type dataType) { }

	// RVA: 0x223590C Offset: 0x223590C VA: 0x223590C
	public void .ctor(string columnName, Type dataType, string expr, MappingType type) { }

	// RVA: 0x2235C1C Offset: 0x2235C1C VA: 0x2235C1C
	private void UpdateColumnType(Type type, StorageType typeCode) { }

	// RVA: 0x22363D8 Offset: 0x22363D8 VA: 0x22363D8
	public bool get_AllowDBNull() { }

	// RVA: 0x22363E0 Offset: 0x22363E0 VA: 0x22363E0
	public void set_AllowDBNull(bool value) { }

	// RVA: 0x22368E8 Offset: 0x22368E8 VA: 0x22368E8
	public bool get_AutoIncrement() { }

	// RVA: 0x2236908 Offset: 0x2236908 VA: 0x2236908
	public void set_AutoIncrement(bool value) { }

	// RVA: 0x223767C Offset: 0x223767C VA: 0x223767C
	internal object get_AutoIncrementCurrent() { }

	// RVA: 0x2237714 Offset: 0x2237714 VA: 0x2237714
	internal void set_AutoIncrementCurrent(object value) { }

	// RVA: 0x2237598 Offset: 0x2237598 VA: 0x2237598
	internal AutoIncrementValue get_AutoInc() { }

	// RVA: 0x22376FC Offset: 0x22376FC VA: 0x22376FC
	public long get_AutoIncrementSeed() { }

	// RVA: 0x22378A4 Offset: 0x22378A4 VA: 0x22378A4
	public void set_AutoIncrementSeed(long value) { }

	// RVA: 0x223798C Offset: 0x223798C VA: 0x223798C
	public long get_AutoIncrementStep() { }

	// RVA: 0x22379A8 Offset: 0x22379A8 VA: 0x22379A8
	public void set_AutoIncrementStep(long value) { }

	// RVA: 0x2237A98 Offset: 0x2237A98 VA: 0x2237A98
	public string get_Caption() { }

	// RVA: 0x2237AB0 Offset: 0x2237AB0 VA: 0x2237AB0
	public void set_Caption(string value) { }

	// RVA: 0x2237BC0 Offset: 0x2237BC0 VA: 0x2237BC0
	public string get_ColumnName() { }

	// RVA: 0x2237BC8 Offset: 0x2237BC8 VA: 0x2237BC8
	public void set_ColumnName(string value) { }

	// RVA: 0x22381B8 Offset: 0x22381B8 VA: 0x22381B8
	internal string get_EncodedColumnName() { }

	// RVA: 0x2237828 Offset: 0x2237828 VA: 0x2237828
	internal IFormatProvider get_FormatProvider() { }

	// RVA: 0x2237B44 Offset: 0x2237B44 VA: 0x2237B44
	internal CultureInfo get_Locale() { }

	// RVA: 0x2238234 Offset: 0x2238234 VA: 0x2238234
	internal int get_ObjectID() { }

	// RVA: 0x223823C Offset: 0x223823C VA: 0x223823C
	public string get_Prefix() { }

	// RVA: 0x2238244 Offset: 0x2238244 VA: 0x2238244
	public void set_Prefix(string value) { }

	// RVA: 0x2238390 Offset: 0x2238390 VA: 0x2238390
	internal string GetColumnValueAsString(DataRow row, DataRowVersion version) { }

	// RVA: 0x2238590 Offset: 0x2238590 VA: 0x2238590
	internal bool get_Computed() { }

	// RVA: 0x22385A0 Offset: 0x22385A0 VA: 0x22385A0
	internal DataExpression get_DataExpression() { }

	// RVA: 0x22385A8 Offset: 0x22385A8 VA: 0x22385A8
	public Type get_DataType() { }

	// RVA: 0x2236D6C Offset: 0x2236D6C VA: 0x2236D6C
	public void set_DataType(Type value) { }

	// RVA: 0x2238B08 Offset: 0x2238B08 VA: 0x2238B08
	public DataSetDateTime get_DateTimeMode() { }

	// RVA: 0x2238B10 Offset: 0x2238B10 VA: 0x2238B10
	public void set_DateTimeMode(DataSetDateTime value) { }

	// RVA: 0x22386F8 Offset: 0x22386F8 VA: 0x22386F8
	public object get_DefaultValue() { }

	// RVA: 0x2238828 Offset: 0x2238828 VA: 0x2238828
	public void set_DefaultValue(object value) { }

	// RVA: 0x2238C40 Offset: 0x2238C40 VA: 0x2238C40
	internal bool get_DefaultValueIsNull() { }

	// RVA: 0x2238C48 Offset: 0x2238C48 VA: 0x2238C48
	public string get_Expression() { }

	// RVA: 0x2235D3C Offset: 0x2235D3C VA: 0x2235D3C
	public void set_Expression(string value) { }

	// RVA: 0x22391A8 Offset: 0x22391A8 VA: 0x22391A8
	public PropertyCollection get_ExtendedProperties() { }

	// RVA: 0x2236D5C Offset: 0x2236D5C VA: 0x2236D5C
	internal bool get_HasData() { }

	// RVA: 0x2239214 Offset: 0x2239214 VA: 0x2239214
	internal bool get_ImplementsINullable() { }

	// RVA: 0x223921C Offset: 0x223921C VA: 0x223921C
	internal bool get_ImplementsIChangeTracking() { }

	// RVA: 0x2239224 Offset: 0x2239224 VA: 0x2239224
	internal bool get_ImplementsIRevertibleChangeTracking() { }

	// RVA: 0x223922C Offset: 0x223922C VA: 0x223922C
	internal bool get_IsValueType() { }

	// RVA: 0x2239248 Offset: 0x2239248 VA: 0x2239248
	internal bool get_IsSqlType() { }

	// RVA: 0x2239250 Offset: 0x2239250 VA: 0x2239250
	private void SetMaxLengthSimpleType() { }

	// RVA: 0x22392E0 Offset: 0x22392E0 VA: 0x22392E0
	public int get_MaxLength() { }

	// RVA: 0x22392E8 Offset: 0x22392E8 VA: 0x22392E8
	public void set_MaxLength(int value) { }

	// RVA: 0x22398C0 Offset: 0x22398C0 VA: 0x22398C0
	public string get_Namespace() { }

	// RVA: 0x2239940 Offset: 0x2239940 VA: 0x2239940
	public void set_Namespace(string value) { }

	// RVA: 0x2239A54 Offset: 0x2239A54 VA: 0x2239A54
	public int get_Ordinal() { }

	// RVA: 0x2239A5C Offset: 0x2239A5C VA: 0x2239A5C
	internal void SetOrdinalInternal(int ordinal) { }

	// RVA: 0x2239B98 Offset: 0x2239B98 VA: 0x2239B98
	public bool get_ReadOnly() { }

	// RVA: 0x2238F18 Offset: 0x2238F18 VA: 0x2238F18
	public void set_ReadOnly(bool value) { }

	// RVA: 0x2239BA0 Offset: 0x2239BA0 VA: 0x2239BA0
	private Index get_SortIndex() { }

	// RVA: 0x2239C74 Offset: 0x2239C74 VA: 0x2239C74
	public DataTable get_Table() { }

	// RVA: 0x2239C7C Offset: 0x2239C7C VA: 0x2239C7C
	internal void SetTable(DataTable table) { }

	// RVA: 0x2239E0C Offset: 0x2239E0C VA: 0x2239E0C
	private DataRow GetDataRow(int index) { }

	// RVA: 0x2238530 Offset: 0x2238530 VA: 0x2238530
	internal object get_Item(int record) { }

	// RVA: 0x2239E34 Offset: 0x2239E34 VA: 0x2239E34
	internal void set_Item(int record, object value) { }

	// RVA: 0x2239168 Offset: 0x2239168 VA: 0x2239168
	internal void InitializeRecord(int record) { }

	// RVA: 0x2239FF0 Offset: 0x2239FF0 VA: 0x2239FF0
	internal void SetValue(int record, object value) { }

	// RVA: 0x223A120 Offset: 0x223A120 VA: 0x223A120
	internal void FreeRecord(int record) { }

	// RVA: 0x223A144 Offset: 0x223A144 VA: 0x223A144
	public bool get_Unique() { }

	// RVA: 0x223A14C Offset: 0x223A14C VA: 0x223A14C
	public void set_Unique(bool value) { }

	// RVA: 0x223A57C Offset: 0x223A57C VA: 0x223A57C
	internal void InternalUnique(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF926C Offset: 0xDF926C VA: 0xDF926C
	// RVA: 0x223A588 Offset: 0x223A588 VA: 0x223A588
	internal string get_XmlDataType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF927C Offset: 0xDF927C VA: 0xDF927C
	// RVA: 0x223A590 Offset: 0x223A590 VA: 0x223A590
	internal void set_XmlDataType(string value) { }

	// RVA: 0x223A598 Offset: 0x223A598 VA: 0x223A598
	internal SimpleType get_SimpleType() { }

	// RVA: 0x2235BD4 Offset: 0x2235BD4 VA: 0x2235BD4
	internal void set_SimpleType(SimpleType value) { }

	// RVA: 0x223A5A0 Offset: 0x223A5A0 VA: 0x223A5A0 Slot: 10
	public virtual MappingType get_ColumnMapping() { }

	// RVA: 0x223A5A8 Offset: 0x223A5A8 VA: 0x223A5A8 Slot: 11
	public virtual void set_ColumnMapping(MappingType value) { }

	// RVA: 0x223A7B8 Offset: 0x223A7B8 VA: 0x223A7B8
	internal void CheckColumnConstraint(DataRow row, DataRowAction action) { }

	// RVA: 0x2239580 Offset: 0x2239580 VA: 0x2239580
	internal bool CheckMaxLength() { }

	// RVA: 0x223A8B0 Offset: 0x223A8B0 VA: 0x223A8B0
	internal void CheckMaxLength(DataRow dr) { }

	// RVA: 0x22364F8 Offset: 0x22364F8 VA: 0x22364F8
	protected internal void CheckNotAllowNull() { }

	// RVA: 0x223A810 Offset: 0x223A810 VA: 0x223A810
	internal void CheckNullable(DataRow row) { }

	// RVA: 0x223A504 Offset: 0x223A504 VA: 0x223A504
	protected void CheckUnique() { }

	// RVA: 0x223AD64 Offset: 0x223AD64 VA: 0x223AD64
	internal int Compare(int record1, int record2) { }

	// RVA: 0x223AD84 Offset: 0x223AD84 VA: 0x223AD84
	internal bool CompareValueTo(int record1, object value, bool checkType) { }

	// RVA: 0x223AF70 Offset: 0x223AF70 VA: 0x223AF70
	internal int CompareValueTo(int record1, object value) { }

	// RVA: 0x223AF90 Offset: 0x223AF90 VA: 0x223AF90
	internal object ConvertValue(object value) { }

	// RVA: 0x223AFB0 Offset: 0x223AFB0 VA: 0x223AFB0
	internal void Copy(int srcRecordNo, int dstRecordNo) { }

	// RVA: 0x223AFD0 Offset: 0x223AFD0 VA: 0x223AFD0
	internal DataColumn Clone() { }

	// RVA: 0x223B410 Offset: 0x223B410 VA: 0x223B410
	internal object GetAggregateValue(int[] records, AggregateType kind) { }

	// RVA: 0x223AA78 Offset: 0x223AA78 VA: 0x223AA78
	private int GetStringLength(int record) { }

	// RVA: 0x223B4E4 Offset: 0x223B4E4 VA: 0x223B4E4
	internal void Init(int record) { }

	// RVA: 0x2236A9C Offset: 0x2236A9C VA: 0x2236A9C
	internal static bool IsAutoIncrementType(Type dataType) { }

	// RVA: 0x223B580 Offset: 0x223B580 VA: 0x223B580
	internal bool get_IsCustomType() { }

	// RVA: 0x223B604 Offset: 0x223B604 VA: 0x223B604
	internal bool IsValueCustomTypeInstance(object value) { }

	// RVA: 0x223B6D4 Offset: 0x223B6D4 VA: 0x223B6D4
	internal bool get_ImplementsIXMLSerializable() { }

	// RVA: 0x22385B0 Offset: 0x22385B0 VA: 0x22385B0
	internal bool IsInRelation() { }

	// RVA: 0x223B78C Offset: 0x223B78C VA: 0x223B78C
	internal bool IsMaxLengthViolated() { }

	// RVA: 0x223BEF8 Offset: 0x223BEF8 VA: 0x223BEF8
	internal bool IsNotAllowDBNullViolated() { }

	// RVA: 0x223C03C Offset: 0x223C03C VA: 0x223C03C Slot: 12
	protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	// RVA: 0x22380E8 Offset: 0x22380E8 VA: 0x22380E8
	protected internal void RaisePropertyChanging(string name) { }

	// RVA: 0x223C05C Offset: 0x223C05C VA: 0x223C05C
	private void InsureStorage() { }

	// RVA: 0x223C0EC Offset: 0x223C0EC VA: 0x223C0EC
	internal void SetCapacity(int capacity) { }

	// RVA: 0x223C12C Offset: 0x223C12C VA: 0x223C12C
	internal void OnSetDataSet() { }

	// RVA: 0x223C130 Offset: 0x223C130 VA: 0x223C130 Slot: 3
	public override string ToString() { }

	// RVA: 0x223C1AC Offset: 0x223C1AC VA: 0x223C1AC
	internal object ConvertXmlToObject(string s) { }

	// RVA: 0x223C1EC Offset: 0x223C1EC VA: 0x223C1EC
	internal object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x2238550 Offset: 0x2238550 VA: 0x2238550
	internal string ConvertObjectToXml(object value) { }

	// RVA: 0x223C23C Offset: 0x223C23C VA: 0x223C23C
	internal void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x223C294 Offset: 0x223C294 VA: 0x223C294
	internal object GetEmptyColumnStore(int recordCount) { }

	// RVA: 0x223C2CC Offset: 0x223C2CC VA: 0x223C2CC
	internal void CopyValueIntoStore(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x223C2E8 Offset: 0x223C2E8 VA: 0x223C2E8
	internal void SetStorage(object store, BitArray nullbits) { }

	// RVA: 0x223C330 Offset: 0x223C330 VA: 0x223C330
	internal void AddDependentColumn(DataColumn expressionColumn) { }

	// RVA: 0x223C3DC Offset: 0x223C3DC VA: 0x223C3DC
	internal void RemoveDependentColumn(DataColumn expressionColumn) { }

	// RVA: 0x2239018 Offset: 0x2239018 VA: 0x2239018
	internal void HandleDependentColumnList(DataExpression oldExpression, DataExpression newExpression) { }
}

// Namespace: System.Data
