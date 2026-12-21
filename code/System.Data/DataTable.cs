// namespace: System.Data
// kind: class
// source: dump.cs lines 323060-323825

public class DataTable : MarshalByValueComponent, ISerializable, IXmlSerializable // TypeDefIndex: 5344
{
	// Fields
	private DataSet _dataSet; // 0x20
	private DataView _defaultView; // 0x28
	internal long _nextRowID; // 0x30
	internal readonly DataRowCollection _rowCollection; // 0x38
	internal readonly DataColumnCollection _columnCollection; // 0x40
	private readonly ConstraintCollection _constraintCollection; // 0x48
	private int _elementColumnCount; // 0x50
	internal DataRelationCollection _parentRelationsCollection; // 0x58
	internal DataRelationCollection _childRelationsCollection; // 0x60
	internal readonly RecordManager _recordManager; // 0x68
	internal readonly List<Index> _indexes; // 0x70
	private List<Index> _shadowIndexes; // 0x78
	private int _shadowCount; // 0x80
	internal PropertyCollection _extendedProperties; // 0x88
	private string _tableName; // 0x90
	internal string _tableNamespace; // 0x98
	private string _tablePrefix; // 0xA0
	internal DataExpression _displayExpression; // 0xA8
	internal bool _fNestedInDataset; // 0xB0
	private CultureInfo _culture; // 0xB8
	private bool _cultureUserSet; // 0xC0
	private CompareInfo _compareInfo; // 0xC8
	private CompareOptions _compareFlags; // 0xD0
	private IFormatProvider _formatProvider; // 0xD8
	private StringComparer _hashCodeProvider; // 0xE0
	private bool _caseSensitive; // 0xE8
	private bool _caseSensitiveUserSet; // 0xE9
	internal string _encodedTableName; // 0xF0
	internal DataColumn _xmlText; // 0xF8
	internal DataColumn _colUnique; // 0x100
	internal Decimal _minOccurs; // 0x108
	internal Decimal _maxOccurs; // 0x118
	internal bool _repeatableElement; // 0x128
	private object _typeName; // 0x130
	internal UniqueConstraint _primaryKey; // 0x138
	internal IndexField[] _primaryIndex; // 0x140
	private DataColumn[] _delayedSetPrimaryKey; // 0x148
	private Index _loadIndex; // 0x150
	private Index _loadIndexwithOriginalAdded; // 0x158
	private Index _loadIndexwithCurrentDeleted; // 0x160
	private int _suspendIndexEvents; // 0x168
	private bool _inDataLoad; // 0x16C
	private bool _schemaLoading; // 0x16D
	private bool _enforceConstraints; // 0x16E
	internal bool _suspendEnforceConstraints; // 0x16F
	protected internal bool fInitInProgress; // 0x170
	private bool _inLoad; // 0x171
	internal bool _fInLoadDiffgram; // 0x172
	private byte _isTypedDataTable; // 0x173
	private DataRow[] _emptyDataRowArray; // 0x178
	private PropertyDescriptorCollection _propertyDescriptorCollectionCache; // 0x180
	private DataRelation[] _nestedParentRelations; // 0x188
	internal List<DataColumn> _dependentColumns; // 0x190
	private bool _mergingData; // 0x198
	private DataRowChangeEventHandler _onRowChangedDelegate; // 0x1A0
	private DataRowChangeEventHandler _onRowChangingDelegate; // 0x1A8
	private DataRowChangeEventHandler _onRowDeletingDelegate; // 0x1B0
	private DataRowChangeEventHandler _onRowDeletedDelegate; // 0x1B8
	private DataColumnChangeEventHandler _onColumnChangedDelegate; // 0x1C0
	private DataColumnChangeEventHandler _onColumnChangingDelegate; // 0x1C8
	private DataTableClearEventHandler _onTableClearingDelegate; // 0x1D0
	private DataTableClearEventHandler _onTableClearedDelegate; // 0x1D8
	private DataTableNewRowEventHandler _onTableNewRowDelegate; // 0x1E0
	private PropertyChangedEventHandler _onPropertyChangingDelegate; // 0x1E8
	private readonly DataRowBuilder _rowBuilder; // 0x1F0
	internal readonly List<DataView> _delayedViews; // 0x1F8
	private readonly List<DataViewListener> _dataViewListeners; // 0x200
	internal Hashtable _rowDiffId; // 0x208
	internal readonly ReaderWriterLockSlim _indexesLock; // 0x210
	internal int _ukColumnPositionForInference; // 0x218
	private SerializationFormat _remotingFormat; // 0x21C
	private static int s_objectTypeCount; // 0x0
	private readonly int _objectID; // 0x220

	// Properties
	public bool CaseSensitive { get; set; }
	internal bool AreIndexEventsSuspended { get; }
	private bool IsTypedDataTable { get; }
	internal bool SelfNested { get; }
	[DebuggerBrowsableAttribute] // RVA: 0xDF9B48 Offset: 0xDF9B48 VA: 0xDF9B48
	internal List<Index> LiveIndexes { get; }
	[DefaultValueAttribute] // RVA: 0xDF9B5C Offset: 0xDF9B5C VA: 0xDF9B5C
	public SerializationFormat RemotingFormat { get; set; }
	internal int UKColumnPositionForInference { get; set; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9BD4 Offset: 0xDF9BD4 VA: 0xDF9BD4
	[BrowsableAttribute] // RVA: 0xDF9BD4 Offset: 0xDF9BD4 VA: 0xDF9BD4
	public DataRelationCollection ChildRelations { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9C14 Offset: 0xDF9C14 VA: 0xDF9C14
	public DataColumnCollection Columns { get; }
	private CompareInfo CompareInfo { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9C28 Offset: 0xDF9C28 VA: 0xDF9C28
	public ConstraintCollection Constraints { get; }
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9C3C Offset: 0xDF9C3C VA: 0xDF9C3C
	[BrowsableAttribute] // RVA: 0xDF9C3C Offset: 0xDF9C3C VA: 0xDF9C3C
	public DataSet DataSet { get; }
	internal string DisplayExpressionInternal { get; }
	internal bool EnforceConstraints { get; set; }
	internal bool SuspendEnforceConstraints { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9C7C Offset: 0xDF9C7C VA: 0xDF9C7C
	public PropertyCollection ExtendedProperties { get; }
	internal IFormatProvider FormatProvider { get; }
	public CultureInfo Locale { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9C90 Offset: 0xDF9C90 VA: 0xDF9C90
	public int MinimumCapacity { get; set; }
	internal int RecordCapacity { get; }
	internal int ElementColumnCount { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9CA4 Offset: 0xDF9CA4 VA: 0xDF9CA4
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9CA4 Offset: 0xDF9CA4 VA: 0xDF9CA4
	public DataRelationCollection ParentRelations { get; }
	internal bool MergingData { get; set; }
	internal DataRelation[] NestedParentRelations { get; }
	internal bool SchemaLoading { get; }
	internal int NestedParentsCount { get; }
	[TypeConverterAttribute] // RVA: 0xDF9CE4 Offset: 0xDF9CE4 VA: 0xDF9CE4
	public DataColumn[] PrimaryKey { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9D48 Offset: 0xDF9D48 VA: 0xDF9D48
	public DataRowCollection Rows { get; }
	[RefreshPropertiesAttribute] // RVA: 0xDF9D5C Offset: 0xDF9D5C VA: 0xDF9D5C
	[DefaultValueAttribute] // RVA: 0xDF9D5C Offset: 0xDF9D5C VA: 0xDF9D5C
	public string TableName { get; set; }
	internal string EncodedTableName { get; }
	public string Namespace { get; set; }
	[DefaultValueAttribute] // RVA: 0xDF9DAC Offset: 0xDF9DAC VA: 0xDF9DAC
	public string Prefix { get; set; }
	internal DataColumn XmlText { get; set; }
	internal Decimal MaxOccurs { get; set; }
	internal Decimal MinOccurs { get; set; }
	[BrowsableAttribute] // RVA: 0xDF9DE4 Offset: 0xDF9DE4 VA: 0xDF9DE4
	[DesignerSerializationVisibilityAttribute] // RVA: 0xDF9DE4 Offset: 0xDF9DE4 VA: 0xDF9DE4
	public override ISite Site { get; }
	internal bool NeedColumnChangeEvents { get; }
	internal XmlQualifiedName TypeName { get; set; }
	internal Hashtable RowDiffId { get; }
	internal int ObjectID { get; }

	// Methods

	// RVA: 0x1823560 Offset: 0x1823560 VA: 0x1823560
	public void .ctor() { }

	// RVA: 0x182399C Offset: 0x182399C VA: 0x182399C
	public void .ctor(string tableName) { }

	// RVA: 0x1823A10 Offset: 0x1823A10 VA: 0x1823A10
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1823E88 Offset: 0x1823E88 VA: 0x1823E88 Slot: 14
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1823F6C Offset: 0x1823F6C VA: 0x1823F6C
	private void SerializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	// RVA: 0x1823BA4 Offset: 0x1823BA4 VA: 0x1823BA4
	internal void DeserializeDataTable(SerializationInfo info, StreamingContext context, bool isSingleTable, SerializationFormat remotingFormat) { }

	// RVA: 0x18241C4 Offset: 0x18241C4 VA: 0x18241C4
	internal void SerializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	// RVA: 0x1824C78 Offset: 0x1824C78 VA: 0x1824C78
	internal void DeserializeTableSchema(SerializationInfo info, StreamingContext context, bool isSingleTable) { }

	// RVA: 0x1814E2C Offset: 0x1814E2C VA: 0x1814E2C
	internal void SerializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	// RVA: 0x1816E08 Offset: 0x1816E08 VA: 0x1816E08
	internal void DeserializeConstraints(SerializationInfo info, StreamingContext context, int serIndex, bool allConstraints) { }

	// RVA: 0x1815B44 Offset: 0x1815B44 VA: 0x1815B44
	internal void SerializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	// RVA: 0x18181D0 Offset: 0x18181D0 VA: 0x18181D0
	internal void DeserializeExpressionColumns(SerializationInfo info, StreamingContext context, int serIndex) { }

	// RVA: 0x1815CA0 Offset: 0x1815CA0 VA: 0x1815CA0
	internal void SerializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	// RVA: 0x1818B38 Offset: 0x1818B38 VA: 0x1818B38
	internal void DeserializeTableData(SerializationInfo info, StreamingContext context, int serIndex) { }

	// RVA: 0x1826FA8 Offset: 0x1826FA8 VA: 0x1826FA8
	private DataRowState ConvertToRowState(BitArray bitStates, int bitIndex) { }

	// RVA: 0x1826CD0 Offset: 0x1826CD0 VA: 0x1826CD0
	internal void GetRowAndColumnErrors(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	// RVA: 0x1827074 Offset: 0x1827074 VA: 0x1827074
	private void ConvertToRowError(int rowIndex, Hashtable rowErrors, Hashtable colErrors) { }

	// RVA: 0x182732C Offset: 0x182732C VA: 0x182732C
	public bool get_CaseSensitive() { }

	// RVA: 0x1827334 Offset: 0x1827334 VA: 0x1827334
	public void set_CaseSensitive(bool value) { }

	// RVA: 0x18273F4 Offset: 0x18273F4 VA: 0x18273F4
	internal bool get_AreIndexEventsSuspended() { }

	// RVA: 0x1827404 Offset: 0x1827404 VA: 0x1827404
	internal void RestoreIndexEvents(bool forceReset) { }

	// RVA: 0x182776C Offset: 0x182776C VA: 0x182776C
	internal void SuspendIndexEvents() { }

	// RVA: 0x1827810 Offset: 0x1827810 VA: 0x1827810
	private bool get_IsTypedDataTable() { }

	// RVA: 0x1819C9C Offset: 0x1819C9C VA: 0x1819C9C
	internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes) { }

	// RVA: 0x18278DC Offset: 0x18278DC VA: 0x18278DC
	internal bool ShouldSerializeCaseSensitive() { }

	// RVA: 0x18226D4 Offset: 0x18226D4 VA: 0x18226D4
	internal bool get_SelfNested() { }

	// RVA: 0x1827958 Offset: 0x1827958 VA: 0x1827958
	internal List<Index> get_LiveIndexes() { }

	// RVA: 0x1827A18 Offset: 0x1827A18 VA: 0x1827A18
	public SerializationFormat get_RemotingFormat() { }

	// RVA: 0x18144C0 Offset: 0x18144C0 VA: 0x18144C0
	public void set_RemotingFormat(SerializationFormat value) { }

	// RVA: 0x1827A20 Offset: 0x1827A20 VA: 0x1827A20
	internal int get_UKColumnPositionForInference() { }

	// RVA: 0x1827A28 Offset: 0x1827A28 VA: 0x1827A28
	internal void set_UKColumnPositionForInference(int value) { }

	// RVA: 0x1827A30 Offset: 0x1827A30 VA: 0x1827A30
	public DataRelationCollection get_ChildRelations() { }

	// RVA: 0x1827AA4 Offset: 0x1827AA4 VA: 0x1827AA4
	public DataColumnCollection get_Columns() { }

	// RVA: 0x1827AAC Offset: 0x1827AAC VA: 0x1827AAC
	private CompareInfo get_CompareInfo() { }

	// RVA: 0x1827AF0 Offset: 0x1827AF0 VA: 0x1827AF0
	public ConstraintCollection get_Constraints() { }

	// RVA: 0x1827AF8 Offset: 0x1827AF8 VA: 0x1827AF8
	private void ResetConstraints() { }

	// RVA: 0x1827B14 Offset: 0x1827B14 VA: 0x1827B14
	public DataSet get_DataSet() { }

	// RVA: 0x1827B1C Offset: 0x1827B1C VA: 0x1827B1C
	internal void SetDataSet(DataSet dataSet) { }

	// RVA: 0x1827BCC Offset: 0x1827BCC VA: 0x1827BCC
	internal string get_DisplayExpressionInternal() { }

	// RVA: 0x1827C38 Offset: 0x1827C38 VA: 0x1827C38
	internal bool get_EnforceConstraints() { }

	// RVA: 0x1827C68 Offset: 0x1827C68 VA: 0x1827C68
	internal void set_EnforceConstraints(bool value) { }

	// RVA: 0x18281E0 Offset: 0x18281E0 VA: 0x18281E0
	internal bool get_SuspendEnforceConstraints() { }

	// RVA: 0x18281E8 Offset: 0x18281E8 VA: 0x18281E8
	internal void set_SuspendEnforceConstraints(bool value) { }

	// RVA: 0x1827CB8 Offset: 0x1827CB8 VA: 0x1827CB8
	internal void EnableConstraints() { }

	// RVA: 0x18267BC Offset: 0x18267BC VA: 0x18267BC
	public PropertyCollection get_ExtendedProperties() { }

	// RVA: 0x18281F4 Offset: 0x18281F4 VA: 0x18281F4
	internal IFormatProvider get_FormatProvider() { }

	// RVA: 0x1828294 Offset: 0x1828294 VA: 0x1828294
	public CultureInfo get_Locale() { }

	// RVA: 0x182829C Offset: 0x182829C VA: 0x182829C
	public void set_Locale(CultureInfo value) { }

	// RVA: 0x181C010 Offset: 0x181C010 VA: 0x181C010
	internal bool SetLocaleValue(CultureInfo culture, bool userSet, bool resetIndexes) { }

	// RVA: 0x18287E8 Offset: 0x18287E8 VA: 0x18287E8
	internal bool ShouldSerializeLocale() { }

	// RVA: 0x18287F0 Offset: 0x18287F0 VA: 0x18287F0
	public int get_MinimumCapacity() { }

	// RVA: 0x1826CA4 Offset: 0x1826CA4 VA: 0x1826CA4
	public void set_MinimumCapacity(int value) { }

	// RVA: 0x182880C Offset: 0x182880C VA: 0x182880C
	internal int get_RecordCapacity() { }

	// RVA: 0x1828828 Offset: 0x1828828 VA: 0x1828828
	internal int get_ElementColumnCount() { }

	// RVA: 0x1828830 Offset: 0x1828830 VA: 0x1828830
	internal void set_ElementColumnCount(int value) { }

	// RVA: 0x18278E4 Offset: 0x18278E4 VA: 0x18278E4
	public DataRelationCollection get_ParentRelations() { }

	// RVA: 0x18288A8 Offset: 0x18288A8 VA: 0x18288A8
	internal bool get_MergingData() { }

	// RVA: 0x18288B0 Offset: 0x18288B0 VA: 0x18288B0
	internal void set_MergingData(bool value) { }

	// RVA: 0x18288BC Offset: 0x18288BC VA: 0x18288BC
	internal DataRelation[] get_NestedParentRelations() { }

	// RVA: 0x18288C4 Offset: 0x18288C4 VA: 0x18288C4
	internal bool get_SchemaLoading() { }

	// RVA: 0x18288CC Offset: 0x18288CC VA: 0x18288CC
	internal void CacheNestedParent() { }

	// RVA: 0x18288F0 Offset: 0x18288F0 VA: 0x18288F0
	private DataRelation[] FindNestedParentRelations() { }

	// RVA: 0x1822448 Offset: 0x1822448 VA: 0x1822448
	internal int get_NestedParentsCount() { }

	// RVA: 0x1828C68 Offset: 0x1828C68 VA: 0x1828C68
	public DataColumn[] get_PrimaryKey() { }

	// RVA: 0x1828D60 Offset: 0x1828D60 VA: 0x1828D60
	public void set_PrimaryKey(DataColumn[] value) { }

	// RVA: 0x1829184 Offset: 0x1829184 VA: 0x1829184
	public DataRowCollection get_Rows() { }

	// RVA: 0x182918C Offset: 0x182918C VA: 0x182918C
	public string get_TableName() { }

	// RVA: 0x1829194 Offset: 0x1829194 VA: 0x1829194
	public void set_TableName(string value) { }

	// RVA: 0x18296A4 Offset: 0x18296A4 VA: 0x18296A4
	internal string get_EncodedTableName() { }

	// RVA: 0x1829720 Offset: 0x1829720 VA: 0x1829720
	private string GetInheritedNamespace(List<DataTable> visitedTables) { }

	// RVA: 0x181DBB8 Offset: 0x181DBB8 VA: 0x181DBB8
	public string get_Namespace() { }

	// RVA: 0x18264F0 Offset: 0x18264F0 VA: 0x18264F0
	public void set_Namespace(string value) { }

	// RVA: 0x1829C9C Offset: 0x1829C9C VA: 0x1829C9C
	internal bool IsNamespaceInherited() { }

	// RVA: 0x181AAAC Offset: 0x181AAAC VA: 0x181AAAC
	internal void CheckCascadingNamespaceConflict(string realNamespace) { }

	// RVA: 0x1829928 Offset: 0x1829928 VA: 0x1829928
	internal void CheckNamespaceValidityForNestedRelations(string realNamespace) { }

	// RVA: 0x1829CAC Offset: 0x1829CAC VA: 0x1829CAC
	internal void CheckNamespaceValidityForNestedParentRelations(string ns, DataTable parentTable) { }

	// RVA: 0x181ADF4 Offset: 0x181ADF4 VA: 0x181ADF4
	internal void DoRaiseNamespaceChange() { }

	// RVA: 0x1829F98 Offset: 0x1829F98 VA: 0x1829F98
	public string get_Prefix() { }

	// RVA: 0x1829FA0 Offset: 0x1829FA0 VA: 0x1829FA0
	public void set_Prefix(string value) { }

	// RVA: 0x182A0EC Offset: 0x182A0EC VA: 0x182A0EC
	internal DataColumn get_XmlText() { }

	// RVA: 0x182A0F4 Offset: 0x182A0F4 VA: 0x182A0F4
	internal void set_XmlText(DataColumn value) { }

	// RVA: 0x182A1BC Offset: 0x182A1BC VA: 0x182A1BC
	internal Decimal get_MaxOccurs() { }

	// RVA: 0x182A1C8 Offset: 0x182A1C8 VA: 0x182A1C8
	internal void set_MaxOccurs(Decimal value) { }

	// RVA: 0x182A1D0 Offset: 0x182A1D0 VA: 0x182A1D0
	internal Decimal get_MinOccurs() { }

	// RVA: 0x182A1DC Offset: 0x182A1DC VA: 0x182A1DC
	internal void set_MinOccurs(Decimal value) { }

	// RVA: 0x182A1E4 Offset: 0x182A1E4 VA: 0x182A1E4
	internal void SetKeyValues(DataKey key, object[] keyValues, int record) { }

	// RVA: 0x182A280 Offset: 0x182A280 VA: 0x182A280
	internal DataRow FindByIndex(Index ndx, object[] key) { }

	// RVA: 0x182A31C Offset: 0x182A31C VA: 0x182A31C
	internal DataRow FindMergeTarget(DataRow row, DataKey key, Index ndx) { }

	// RVA: 0x182A398 Offset: 0x182A398 VA: 0x182A398
	private void SetMergeRecords(DataRow row, int newRecord, int oldRecord, DataRowAction action) { }

	// RVA: 0x182A780 Offset: 0x182A780 VA: 0x182A780
	internal DataRow MergeRow(DataRow row, DataRow targetRow, bool preserveChanges, Index idxSearch) { }

	// RVA: 0x182B0DC Offset: 0x182B0DC VA: 0x182B0DC Slot: 15
	protected virtual DataTable CreateInstance() { }

	// RVA: 0x182B170 Offset: 0x182B170 VA: 0x182B170 Slot: 16
	public virtual DataTable Clone() { }

	// RVA: 0x181DA0C Offset: 0x181DA0C VA: 0x181DA0C
	internal DataTable Clone(DataSet cloneDS) { }

	// RVA: 0x182B178 Offset: 0x182B178 VA: 0x182B178
	private DataTable IncrementalCloneTo(DataTable sourceTable, DataTable targetTable) { }

	// RVA: 0x182B434 Offset: 0x182B434 VA: 0x182B434
	private DataTable CloneHierarchy(DataTable sourceTable, DataSet ds, Hashtable visitedMap) { }

	// RVA: 0x18258F4 Offset: 0x18258F4 VA: 0x18258F4
	private DataTable CloneTo(DataTable clone, DataSet cloneDS, bool skipExpressionColumns) { }

	// RVA: 0x182B810 Offset: 0x182B810 VA: 0x182B810 Slot: 7
	public override ISite get_Site() { }

	// RVA: 0x1812BE0 Offset: 0x1812BE0 VA: 0x1812BE0
	internal void AddRow(DataRow row, int proposedID) { }

	// RVA: 0x1812DE8 Offset: 0x1812DE8 VA: 0x1812DE8
	internal void InsertRow(DataRow row, int proposedID, int pos) { }

	// RVA: 0x182B818 Offset: 0x182B818 VA: 0x182B818
	internal void InsertRow(DataRow row, long proposedID, int pos, bool fireEvent) { }

	// RVA: 0x182C320 Offset: 0x182C320 VA: 0x182C320
	internal void CheckNotModifying(DataRow row) { }

	// RVA: 0x181CB0C Offset: 0x181CB0C VA: 0x181CB0C
	public void Clear() { }

	// RVA: 0x182C34C Offset: 0x182C34C VA: 0x182C34C
	internal void Clear(bool clearAll) { }

	// RVA: 0x182CBEC Offset: 0x182CBEC VA: 0x182CBEC
	internal void CascadeAll(DataRow row, DataRowAction action) { }

	// RVA: 0x182CCB4 Offset: 0x182CCB4 VA: 0x182CCB4
	internal void CommitRow(DataRow row) { }

	// RVA: 0x182CE90 Offset: 0x182CE90 VA: 0x182CE90
	internal int Compare(string s1, string s2) { }

	// RVA: 0x182CE98 Offset: 0x182CE98 VA: 0x182CE98
	internal int Compare(string s1, string s2, CompareInfo comparer) { }

	// RVA: 0x182D000 Offset: 0x182D000 VA: 0x182D000
	internal int IndexOf(string s1, string s2) { }

	// RVA: 0x182D050 Offset: 0x182D050 VA: 0x182D050
	internal bool IsSuffix(string s1, string s2) { }

	// RVA: 0x182D0A0 Offset: 0x182D0A0 VA: 0x182D0A0
	internal void DeleteRow(DataRow row) { }

	// RVA: 0x182D134 Offset: 0x182D134 VA: 0x182D134
	internal string FormatSortString(IndexField[] indexDesc) { }

	// RVA: 0x182D264 Offset: 0x182D264 VA: 0x182D264
	internal void FreeRecord(ref int record) { }

	// RVA: 0x182D280 Offset: 0x182D280 VA: 0x182D280
	internal Index GetIndex(string sort, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x182D61C Offset: 0x182D61C VA: 0x182D61C
	internal Index GetIndex(IndexField[] indexDesc, DataViewRowState recordStates, IFilter rowFilter) { }

	// RVA: 0x182D7CC Offset: 0x182D7CC VA: 0x182D7CC
	internal List<DataViewListener> GetListeners() { }

	// RVA: 0x18286DC Offset: 0x18286DC VA: 0x18286DC
	internal int GetSpecialHashCode(string name) { }

	// RVA: 0x182ACB0 Offset: 0x182ACB0 VA: 0x182ACB0
	internal void InsertRow(DataRow row, long proposedID) { }

	// RVA: 0x182E3E4 Offset: 0x182E3E4 VA: 0x182E3E4
	internal int NewRecord() { }

	// RVA: 0x182E4DC Offset: 0x182E4DC VA: 0x182E4DC
	internal int NewUninitializedRecord() { }

	// RVA: 0x182E3EC Offset: 0x182E3EC VA: 0x182E3EC
	internal int NewRecord(int sourceRecord) { }

	// RVA: 0x1826F44 Offset: 0x1826F44 VA: 0x1826F44
	internal DataRow NewEmptyRow() { }

	// RVA: 0x182E4F8 Offset: 0x182E4F8 VA: 0x182E4F8
	private DataRow NewUninitializedRow() { }

	// RVA: 0x182E530 Offset: 0x182E530 VA: 0x182E530
	public DataRow NewRow() { }

	// RVA: 0x182E600 Offset: 0x182E600 VA: 0x182E600
	internal DataRow CreateEmptyRow() { }

	// RVA: 0x182E568 Offset: 0x182E568 VA: 0x182E568
	private void NewRowCreated(DataRow row) { }

	// RVA: 0x1812F14 Offset: 0x1812F14 VA: 0x1812F14
	internal DataRow NewRow(int record) { }

	// RVA: 0x182E950 Offset: 0x182E950 VA: 0x182E950 Slot: 17
	protected virtual DataRow NewRowFromBuilder(DataRowBuilder builder) { }

	// RVA: 0x182E9B4 Offset: 0x182E9B4 VA: 0x182E9B4 Slot: 18
	protected virtual Type GetRowType() { }

	// RVA: 0x182EA24 Offset: 0x182EA24 VA: 0x182EA24
	protected internal DataRow[] NewRowArray(int size) { }

	// RVA: 0x182EBD0 Offset: 0x182EBD0 VA: 0x182EBD0
	internal bool get_NeedColumnChangeEvents() { }

	// RVA: 0x182EC10 Offset: 0x182EC10 VA: 0x182EC10 Slot: 19
	protected internal virtual void OnColumnChanging(DataColumnChangeEventArgs e) { }

	// RVA: 0x182ECDC Offset: 0x182ECDC VA: 0x182ECDC Slot: 20
	protected internal virtual void OnColumnChanged(DataColumnChangeEventArgs e) { }

	// RVA: 0x182EDA8 Offset: 0x182EDA8 VA: 0x182EDA8 Slot: 21
	protected virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent) { }

	// RVA: 0x182EE74 Offset: 0x182EE74 VA: 0x182EE74
	internal void OnRemoveColumnInternal(DataColumn column) { }

	// RVA: 0x182EE84 Offset: 0x182EE84 VA: 0x182EE84 Slot: 22
	protected virtual void OnRemoveColumn(DataColumn column) { }

	// RVA: 0x182CDE0 Offset: 0x182CDE0 VA: 0x182CDE0
	private DataRowChangeEventArgs OnRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	// RVA: 0x182CD30 Offset: 0x182CD30 VA: 0x182CD30
	private DataRowChangeEventArgs OnRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	// RVA: 0x182EE88 Offset: 0x182EE88 VA: 0x182EE88 Slot: 23
	protected virtual void OnRowChanged(DataRowChangeEventArgs e) { }

	// RVA: 0x182EF50 Offset: 0x182EF50 VA: 0x182EF50 Slot: 24
	protected virtual void OnRowChanging(DataRowChangeEventArgs e) { }

	// RVA: 0x182F018 Offset: 0x182F018 VA: 0x182F018 Slot: 25
	protected virtual void OnRowDeleting(DataRowChangeEventArgs e) { }

	// RVA: 0x182F0E0 Offset: 0x182F0E0 VA: 0x182F0E0 Slot: 26
	protected virtual void OnRowDeleted(DataRowChangeEventArgs e) { }

	// RVA: 0x182F1A8 Offset: 0x182F1A8 VA: 0x182F1A8 Slot: 27
	protected virtual void OnTableCleared(DataTableClearEventArgs e) { }

	// RVA: 0x182F274 Offset: 0x182F274 VA: 0x182F274 Slot: 28
	protected virtual void OnTableClearing(DataTableClearEventArgs e) { }

	// RVA: 0x182F340 Offset: 0x182F340 VA: 0x182F340 Slot: 29
	protected virtual void OnTableNewRow(DataTableNewRowEventArgs e) { }

	// RVA: 0x182D2C0 Offset: 0x182D2C0 VA: 0x182D2C0
	internal IndexField[] ParseSortString(string sortString) { }

	// RVA: 0x1829624 Offset: 0x1829624 VA: 0x1829624
	internal void RaisePropertyChanging(string name) { }

	// RVA: 0x182F40C Offset: 0x182F40C VA: 0x182F40C
	internal void RecordChanged(int record) { }

	// RVA: 0x182F55C Offset: 0x182F55C VA: 0x182F55C
	internal void RecordChanged(int[] oldIndex, int[] newIndex) { }

	// RVA: 0x182D96C Offset: 0x182D96C VA: 0x182D96C
	internal void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState) { }

	// RVA: 0x182DAD4 Offset: 0x182DAD4 VA: 0x182DAD4
	internal void RecordStateChanged(int record1, DataViewRowState oldState1, DataViewRowState newState1, int record2, DataViewRowState oldState2, DataViewRowState newState2) { }

	// RVA: 0x182F71C Offset: 0x182F71C VA: 0x182F71C
	internal int[] RemoveRecordFromIndexes(DataRow row, DataRowVersion version) { }

	// RVA: 0x182F904 Offset: 0x182F904 VA: 0x182F904
	internal int[] InsertRecordToIndexes(DataRow row, DataRowVersion version) { }

	// RVA: 0x182FA94 Offset: 0x182FA94 VA: 0x182FA94
	internal void SilentlySetValue(DataRow dr, DataColumn dc, DataRowVersion version, object newValue) { }

	// RVA: 0x1830390 Offset: 0x1830390 VA: 0x1830390
	internal void RemoveRow(DataRow row, bool check) { }

	// RVA: 0x1830528 Offset: 0x1830528 VA: 0x1830528 Slot: 30
	public virtual void Reset() { }

	// RVA: 0x18258EC Offset: 0x18258EC VA: 0x18258EC
	internal void ResetIndexes() { }

	// RVA: 0x1830734 Offset: 0x1830734 VA: 0x1830734
	internal void ResetInternalIndexes(DataColumn column) { }

	// RVA: 0x18308F0 Offset: 0x18308F0 VA: 0x18308F0
	internal void RollbackRow(DataRow row) { }

	// RVA: 0x182E1C8 Offset: 0x182E1C8 VA: 0x182E1C8
	private DataRowChangeEventArgs RaiseRowChanged(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	// RVA: 0x1830980 Offset: 0x1830980 VA: 0x1830980
	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction) { }

	// RVA: 0x182D7D4 Offset: 0x182D7D4 VA: 0x182D7D4
	private DataRowChangeEventArgs RaiseRowChanging(DataRowChangeEventArgs args, DataRow eRow, DataRowAction eAction, bool fireEvent) { }

	// RVA: 0x182A458 Offset: 0x182A458 VA: 0x182A458
	internal void SetNewRecord(DataRow row, int proposedRecord, DataRowAction action = 2, bool isInMerge = False, bool fireEvent = True, bool suppressEnsurePropertyChanged = False) { }

	// RVA: 0x182BB78 Offset: 0x182BB78 VA: 0x182BB78
	private void SetNewRecordWorker(DataRow row, int proposedRecord, DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, out Exception deferredException) { }

	// RVA: 0x182A518 Offset: 0x182A518 VA: 0x182A518
	internal void SetOldRecord(DataRow row, int proposedRecord) { }

	// RVA: 0x1827750 Offset: 0x1827750 VA: 0x1827750
	private void RestoreShadowIndexes() { }

	// RVA: 0x182770C Offset: 0x182770C VA: 0x182770C
	private void SetShadowIndexes() { }

	// RVA: 0x1830B0C Offset: 0x1830B0C VA: 0x1830B0C
	internal void ShadowIndexCopy() { }

	// RVA: 0x1830B8C Offset: 0x1830B8C VA: 0x1830B8C Slot: 3
	public override string ToString() { }

	// RVA: 0x1830940 Offset: 0x1830940 VA: 0x1830940
	internal bool UpdatingCurrent(DataRow row, DataRowAction action) { }

	// RVA: 0x1830C08 Offset: 0x1830C08 VA: 0x1830C08
	internal DataColumn AddUniqueKey(int position) { }

	// RVA: 0x1830E68 Offset: 0x1830E68 VA: 0x1830E68
	internal DataColumn AddUniqueKey() { }

	// RVA: 0x1830E70 Offset: 0x1830E70 VA: 0x1830E70
	internal DataColumn AddForeignKey(DataColumn parentKey) { }

	// RVA: 0x1830F24 Offset: 0x1830F24 VA: 0x1830F24
	internal void UpdatePropertyDescriptorCollectionCache() { }

	// RVA: 0x1813E1C Offset: 0x1813E1C VA: 0x1813E1C
	internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes) { }

	// RVA: 0x1826718 Offset: 0x1826718 VA: 0x1826718
	internal XmlQualifiedName get_TypeName() { }

	// RVA: 0x1830F2C Offset: 0x1830F2C VA: 0x1830F2C
	internal void set_TypeName(XmlQualifiedName value) { }

	// RVA: 0x1830F34 Offset: 0x1830F34 VA: 0x1830F34
	public void Merge(DataTable table) { }

	// RVA: 0x1830F40 Offset: 0x1830F40 VA: 0x1830F40
	public void Merge(DataTable table, bool preserveChanges, MissingSchemaAction missingSchemaAction) { }

	// RVA: 0x183113C Offset: 0x183113C VA: 0x183113C
	public void WriteXml(XmlWriter writer, XmlWriteMode mode, bool writeHierarchy) { }

	// RVA: 0x1831454 Offset: 0x1831454 VA: 0x1831454
	private bool CheckForClosureOnExpressions(DataTable dt, bool writeHierarchy) { }

	// RVA: 0x1826828 Offset: 0x1826828 VA: 0x1826828
	private bool CheckForClosureOnExpressionTables(List<DataTable> tableList) { }

	// RVA: 0x18317F8 Offset: 0x18317F8 VA: 0x18317F8
	public void WriteXmlSchema(XmlWriter writer, bool writeHierarchy) { }

	// RVA: 0x1831A98 Offset: 0x1831A98 VA: 0x1831A98
	private void RestoreConstraint(bool originalEnforceConstraint) { }

	// RVA: 0x1831AF8 Offset: 0x1831AF8 VA: 0x1831AF8
	private bool IsEmptyXml(XmlReader reader) { }

	// RVA: 0x1831CB4 Offset: 0x1831CB4 VA: 0x1831CB4
	internal XmlReadMode ReadXml(XmlReader reader, XmlReadMode mode, bool denyResolving) { }

	// RVA: 0x18332FC Offset: 0x18332FC VA: 0x18332FC
	internal void ReadEndElement(XmlReader reader) { }

	// RVA: 0x18333A0 Offset: 0x18333A0 VA: 0x18333A0
	internal void ReadXDRSchema(XmlReader reader) { }

	// RVA: 0x18345D4 Offset: 0x18345D4 VA: 0x18345D4
	internal bool MoveToElement(XmlReader reader, int depth) { }

	// RVA: 0x1832A4C Offset: 0x1832A4C VA: 0x1832A4C
	private void ReadXmlDiffgram(XmlReader reader) { }

	// RVA: 0x183468C Offset: 0x183468C VA: 0x183468C
	internal void ReadXSDSchema(XmlReader reader, bool denyResolving) { }

	// RVA: 0x1833418 Offset: 0x1833418 VA: 0x1833418
	internal void ReadXmlSchema(XmlReader reader, bool denyResolving) { }

	// RVA: 0x1831500 Offset: 0x1831500 VA: 0x1831500
	private void CreateTableList(DataTable currentTable, List<DataTable> tableList) { }

	// RVA: 0x1834800 Offset: 0x1834800 VA: 0x1834800
	private void CreateRelationList(List<DataTable> tableList, List<DataRelation> relationList) { }

	// RVA: 0x1834C4C Offset: 0x1834C4C VA: 0x1834C4C
	public static XmlSchemaComplexType GetDataTableSchema(XmlSchemaSet schemaSet) { }

	// RVA: 0x1834E20 Offset: 0x1834E20 VA: 0x1834E20 Slot: 11
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x1834E30 Offset: 0x1834E30 VA: 0x1834E30 Slot: 31
	protected virtual XmlSchema GetSchema() { }

	// RVA: 0x1834FD0 Offset: 0x1834FD0 VA: 0x1834FD0 Slot: 12
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0x18351A8 Offset: 0x18351A8 VA: 0x18351A8 Slot: 13
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x18351E0 Offset: 0x18351E0 VA: 0x18351E0 Slot: 32
	protected virtual void ReadXmlSerializable(XmlReader reader) { }

	// RVA: 0x18351EC Offset: 0x18351EC VA: 0x18351EC
	internal Hashtable get_RowDiffId() { }

	// RVA: 0x1835258 Offset: 0x1835258 VA: 0x1835258
	internal int get_ObjectID() { }

	// RVA: 0x1835260 Offset: 0x1835260 VA: 0x1835260
	internal void AddDependentColumn(DataColumn expressionColumn) { }

	// RVA: 0x1835328 Offset: 0x1835328 VA: 0x1835328
	internal void RemoveDependentColumn(DataColumn expressionColumn) { }

	// RVA: 0x18353C0 Offset: 0x18353C0 VA: 0x18353C0
	internal void EvaluateExpressions() { }

	// RVA: 0x182DCD0 Offset: 0x182DCD0 VA: 0x182DCD0
	internal void EvaluateExpressions(DataRow row, DataRowAction action, List<DataRow> cachedRows) { }

	// RVA: 0x18356A4 Offset: 0x18356A4 VA: 0x18356A4
	internal void EvaluateExpressions(DataColumn column) { }

	// RVA: 0x182CAD0 Offset: 0x182CAD0 VA: 0x182CAD0
	internal void EvaluateDependentExpressions(DataColumn column) { }

	// RVA: 0x182FC14 Offset: 0x182FC14 VA: 0x182FC14
	internal void EvaluateDependentExpressions(List<DataColumn> columns, DataRow row, DataRowVersion version, List<DataRow> cachedRows) { }
}

// Namespace: 
