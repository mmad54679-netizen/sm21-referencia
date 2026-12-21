// namespace: System.Data.Common
// kind: class
// source: dump.cs lines 331367-331536

internal abstract class DataStorage // TypeDefIndex: 5473
{
	// Fields
	private static readonly Type[] s_storageClassType; // 0x0
	internal readonly DataColumn _column; // 0x10
	internal readonly DataTable _table; // 0x18
	internal readonly Type _dataType; // 0x20
	internal readonly StorageType _storageTypeCode; // 0x28
	private BitArray _dbNullBits; // 0x30
	private readonly object _defaultValue; // 0x38
	internal readonly object _nullValue; // 0x40
	internal readonly bool _isCloneable; // 0x48
	internal readonly bool _isCustomDefinedType; // 0x49
	internal readonly bool _isStringType; // 0x4A
	internal readonly bool _isValueType; // 0x4B
	private static readonly Func<Type, Tuple<bool, bool, bool, bool>> s_inspectTypeForInterfaces; // 0x8
	private static readonly ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>> s_typeImplementsInterface; // 0x10

	// Properties
	internal DataSetDateTime DateTimeMode { get; }
	internal IFormatProvider FormatProvider { get; }

	// Methods

	// RVA: 0x202B580 Offset: 0x202B580 VA: 0x202B580
	protected void .ctor(DataColumn column, Type type, object defaultValue, StorageType storageType) { }

	// RVA: 0x202F99C Offset: 0x202F99C VA: 0x202F99C
	protected void .ctor(DataColumn column, Type type, object defaultValue, object nullValue, StorageType storageType) { }

	// RVA: 0x202F86C Offset: 0x202F86C VA: 0x202F86C
	protected void .ctor(DataColumn column, Type type, object defaultValue, object nullValue, bool isICloneable, StorageType storageType) { }

	// RVA: 0x202FA0C Offset: 0x202FA0C VA: 0x202FA0C
	internal DataSetDateTime get_DateTimeMode() { }

	// RVA: 0x202C0D0 Offset: 0x202C0D0 VA: 0x202C0D0
	internal IFormatProvider get_FormatProvider() { }

	// RVA: 0x202CDB4 Offset: 0x202CDB4 VA: 0x202CDB4 Slot: 4
	public virtual object Aggregate(int[] recordNos, AggregateType kind) { }

	// RVA: 0x202FA28 Offset: 0x202FA28 VA: 0x202FA28
	public object AggregateCount(int[] recordNos) { }

	// RVA: 0x202B744 Offset: 0x202B744 VA: 0x202B744
	protected int CompareBits(int recordNo1, int recordNo2) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract int Compare(int recordNo1, int recordNo2);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract int CompareValueTo(int recordNo1, object value);

	// RVA: 0x202FB04 Offset: 0x202FB04 VA: 0x202FB04 Slot: 7
	public virtual object ConvertValue(object value) { }

	// RVA: 0x202C158 Offset: 0x202C158 VA: 0x202C158
	protected void CopyBits(int srcRecordNo, int dstRecordNo) { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void Copy(int recordNo1, int recordNo2);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract object Get(int recordNo);

	// RVA: 0x202C260 Offset: 0x202C260 VA: 0x202C260
	protected object GetBits(int recordNo) { }

	// RVA: 0x202FB0C Offset: 0x202FB0C VA: 0x202FB0C Slot: 10
	public virtual int GetStringLength(int record) { }

	// RVA: 0x202B8C4 Offset: 0x202B8C4 VA: 0x202B8C4
	protected bool HasValue(int recordNo) { }

	// RVA: 0x202FB14 Offset: 0x202FB14 VA: 0x202FB14 Slot: 11
	public virtual bool IsNull(int recordNo) { }

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void Set(int recordNo, object value);

	// RVA: 0x202C3FC Offset: 0x202C3FC VA: 0x202C3FC
	protected void SetNullBit(int recordNo, bool flag) { }

	// RVA: 0x202C4E0 Offset: 0x202C4E0 VA: 0x202C4E0 Slot: 13
	public virtual void SetCapacity(int capacity) { }

	// RVA: -1 Offset: -1 Slot: 14
	public abstract object ConvertXmlToObject(string s);

	// RVA: 0x202FB30 Offset: 0x202FB30 VA: 0x202FB30 Slot: 15
	public virtual object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib) { }

	// RVA: -1 Offset: -1 Slot: 16
	public abstract string ConvertObjectToXml(object value);

	// RVA: 0x202FB7C Offset: 0x202FB7C VA: 0x202FB7C Slot: 17
	public virtual void ConvertObjectToXml(object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib) { }

	// RVA: 0x202FBC4 Offset: 0x202FBC4 VA: 0x202FBC4
	public static DataStorage CreateStorage(DataColumn column, Type dataType, StorageType typeCode) { }

	// RVA: 0x2028EF8 Offset: 0x2028EF8 VA: 0x2028EF8
	internal static StorageType GetStorageType(Type dataType) { }

	// RVA: 0x2029808 Offset: 0x2029808 VA: 0x2029808
	internal static Type GetTypeStorage(StorageType storageType) { }

	// RVA: 0x2030BC0 Offset: 0x2030BC0 VA: 0x2030BC0
	internal static bool IsTypeCustomType(Type type) { }

	// RVA: 0x202F9A8 Offset: 0x202F9A8 VA: 0x202F9A8
	internal static bool IsTypeCustomType(StorageType typeCode) { }

	// RVA: 0x2028EEC Offset: 0x2028EEC VA: 0x2028EEC
	internal static bool IsSqlType(StorageType storageType) { }

	// RVA: 0x2030C44 Offset: 0x2030C44 VA: 0x2030C44
	public static bool IsSqlType(Type dataType) { }

	// RVA: 0x202F9C8 Offset: 0x202F9C8 VA: 0x202F9C8
	private static bool DetermineIfValueType(StorageType typeCode, Type dataType) { }

	// RVA: 0x2030D60 Offset: 0x2030D60 VA: 0x2030D60
	internal static void ImplementsInterfaces(StorageType typeCode, Type dataType, out bool sqlType, out bool nullable, out bool xmlSerializable, out bool changeTracking, out bool revertibleChangeTracking) { }

	// RVA: 0x2030E90 Offset: 0x2030E90 VA: 0x2030E90
	private static Tuple<bool, bool, bool, bool> InspectTypeForInterfaces(Type dataType) { }

	// RVA: 0x2031010 Offset: 0x2031010 VA: 0x2031010
	internal static bool ImplementsINullableValue(StorageType typeCode, Type dataType) { }

	// RVA: 0x20310F4 Offset: 0x20310F4 VA: 0x20310F4
	public static bool IsObjectNull(object value) { }

	// RVA: 0x2029040 Offset: 0x2029040 VA: 0x2029040
	public static bool IsObjectSqlNull(object value) { }

	// RVA: 0x20311A0 Offset: 0x20311A0 VA: 0x20311A0
	internal object GetEmptyStorageInternal(int recordCount) { }

	// RVA: 0x20311B0 Offset: 0x20311B0 VA: 0x20311B0
	internal void CopyValueInternal(int record, object store, BitArray nullbits, int storeIndex) { }

	// RVA: 0x20311C0 Offset: 0x20311C0 VA: 0x20311C0
	internal void SetStorageInternal(object store, BitArray nullbits) { }

	// RVA: -1 Offset: -1 Slot: 18
	protected abstract object GetEmptyStorage(int recordCount);

	// RVA: -1 Offset: -1 Slot: 19
	protected abstract void CopyValue(int record, object store, BitArray nullbits, int storeIndex);

	// RVA: -1 Offset: -1 Slot: 20
	protected abstract void SetStorage(object store, BitArray nullbits);

	// RVA: 0x20311D0 Offset: 0x20311D0 VA: 0x20311D0
	protected void SetNullStorage(BitArray nullbits) { }

	// RVA: 0x20311D8 Offset: 0x20311D8 VA: 0x20311D8
	internal static Type GetType(string value) { }

	// RVA: 0x203142C Offset: 0x203142C VA: 0x203142C
	internal static string GetQualifiedName(Type type) { }

	// RVA: 0x20314AC Offset: 0x20314AC VA: 0x20314AC
	private static void .cctor() { }
}

// Namespace: System.Data.Common
