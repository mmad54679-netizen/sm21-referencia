// namespace: System.Data
// kind: class
// source: dump.cs lines 320948-321729

internal static class ExceptionBuilder // TypeDefIndex: 5322
{
	// Methods

	// RVA: 0x1F7DE4C Offset: 0x1F7DE4C VA: 0x1F7DE4C
	private static void TraceException(string trace, Exception e) { }

	// RVA: 0x1F7DEF4 Offset: 0x1F7DEF4 VA: 0x1F7DEF4
	internal static Exception TraceExceptionAsReturnValue(Exception e) { }

	// RVA: 0x1F7DF4C Offset: 0x1F7DF4C VA: 0x1F7DF4C
	internal static Exception TraceExceptionForCapture(Exception e) { }

	// RVA: 0x1F7C034 Offset: 0x1F7C034 VA: 0x1F7C034
	internal static Exception TraceExceptionWithoutRethrow(Exception e) { }

	// RVA: 0x1F7DFA4 Offset: 0x1F7DFA4 VA: 0x1F7DFA4
	internal static Exception _Argument(string error) { }

	// RVA: 0x1F7E008 Offset: 0x1F7E008 VA: 0x1F7E008
	internal static Exception _Argument(string error, Exception innerException) { }

	// RVA: 0x1F7E07C Offset: 0x1F7E07C VA: 0x1F7E07C
	private static Exception _ArgumentNull(string paramName, string msg) { }

	// RVA: 0x1F7E0F0 Offset: 0x1F7E0F0 VA: 0x1F7E0F0
	internal static Exception _ArgumentOutOfRange(string paramName, string msg) { }

	// RVA: 0x1F7E164 Offset: 0x1F7E164 VA: 0x1F7E164
	private static Exception _IndexOutOfRange(string error) { }

	// RVA: 0x1F7E1C8 Offset: 0x1F7E1C8 VA: 0x1F7E1C8
	private static Exception _InvalidOperation(string error) { }

	// RVA: 0x1F7E22C Offset: 0x1F7E22C VA: 0x1F7E22C
	private static Exception _InvalidEnumArgumentException(string error) { }

	// RVA: -1 Offset: -1
	private static Exception _InvalidEnumArgumentException<T>(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94874 Offset: 0x1C94874 VA: 0x1C94874
	|-ExceptionBuilder._InvalidEnumArgumentException<DataRowState>
	|-ExceptionBuilder._InvalidEnumArgumentException<DataSetDateTime>
	|-ExceptionBuilder._InvalidEnumArgumentException<SerializationFormat>
	|-ExceptionBuilder._InvalidEnumArgumentException<Int32Enum>
	|
	|-RVA: 0x1C9496C Offset: 0x1C9496C VA: 0x1C9496C
	|-ExceptionBuilder._InvalidEnumArgumentException<object>
	*/

	// RVA: 0x1F7E290 Offset: 0x1F7E290 VA: 0x1F7E290
	private static void ThrowDataException(string error, Exception innerException) { }

	// RVA: 0x1F7E308 Offset: 0x1F7E308 VA: 0x1F7E308
	private static Exception _Data(string error) { }

	// RVA: 0x1F7E36C Offset: 0x1F7E36C VA: 0x1F7E36C
	private static Exception _Constraint(string error) { }

	// RVA: 0x1F7E3D0 Offset: 0x1F7E3D0 VA: 0x1F7E3D0
	private static Exception _InvalidConstraint(string error) { }

	// RVA: 0x1F7E434 Offset: 0x1F7E434 VA: 0x1F7E434
	private static Exception _DeletedRowInaccessible(string error) { }

	// RVA: 0x1F7E4A4 Offset: 0x1F7E4A4 VA: 0x1F7E4A4
	private static Exception _DuplicateName(string error) { }

	// RVA: 0x1F7E514 Offset: 0x1F7E514 VA: 0x1F7E514
	private static Exception _InRowChangingEvent(string error) { }

	// RVA: 0x1F7E578 Offset: 0x1F7E578 VA: 0x1F7E578
	private static Exception _NoNullAllowed(string error) { }

	// RVA: 0x1F7E5DC Offset: 0x1F7E5DC VA: 0x1F7E5DC
	private static Exception _ReadOnly(string error) { }

	// RVA: 0x1F7E640 Offset: 0x1F7E640 VA: 0x1F7E640
	private static Exception _RowNotInTable(string error) { }

	// RVA: 0x1F7E6A4 Offset: 0x1F7E6A4 VA: 0x1F7E6A4
	private static Exception _VersionNotFound(string error) { }

	// RVA: 0x1F76F4C Offset: 0x1F76F4C VA: 0x1F76F4C
	public static Exception ArgumentNull(string paramName) { }

	// RVA: 0x1F7E708 Offset: 0x1F7E708 VA: 0x1F7E708
	public static Exception ArgumentOutOfRange(string paramName) { }

	// RVA: 0x1F7E768 Offset: 0x1F7E768 VA: 0x1F7E768
	public static Exception BadObjectPropertyAccess(string error) { }

	// RVA: 0x1F76DA0 Offset: 0x1F76DA0 VA: 0x1F76DA0
	public static Exception CaseInsensitiveNameConflict(string name) { }

	// RVA: 0x1F76DF8 Offset: 0x1F76DF8 VA: 0x1F76DF8
	public static Exception NamespaceNameConflict(string name) { }

	// RVA: 0x1F7E7C0 Offset: 0x1F7E7C0 VA: 0x1F7E7C0
	public static Exception InvalidOffsetLength() { }

	// RVA: 0x1F7E808 Offset: 0x1F7E808 VA: 0x1F7E808
	public static Exception ColumnNotInTheTable(string column, string table) { }

	// RVA: 0x1F7E870 Offset: 0x1F7E870 VA: 0x1F7E870
	public static Exception ColumnNotInAnyTable() { }

	// RVA: 0x1F7E8B8 Offset: 0x1F7E8B8 VA: 0x1F7E8B8
	public static Exception ColumnOutOfRange(int index) { }

	// RVA: 0x1F7E950 Offset: 0x1F7E950 VA: 0x1F7E950
	public static Exception ColumnOutOfRange(string column) { }

	// RVA: 0x1F7E9A8 Offset: 0x1F7E9A8 VA: 0x1F7E9A8
	public static Exception CannotAddColumn1(string column) { }

	// RVA: 0x1F7EA00 Offset: 0x1F7EA00 VA: 0x1F7EA00
	public static Exception CannotAddColumn2(string column) { }

	// RVA: 0x1F7EA58 Offset: 0x1F7EA58 VA: 0x1F7EA58
	public static Exception CannotAddColumn3() { }

	// RVA: 0x1F7EAA0 Offset: 0x1F7EAA0 VA: 0x1F7EAA0
	public static Exception CannotAddColumn4(string column) { }

	// RVA: 0x1F7EAF8 Offset: 0x1F7EAF8 VA: 0x1F7EAF8
	public static Exception CannotAddDuplicate(string column) { }

	// RVA: 0x1F7EB50 Offset: 0x1F7EB50 VA: 0x1F7EB50
	public static Exception CannotAddDuplicate2(string table) { }

	// RVA: 0x1F7EBA8 Offset: 0x1F7EBA8 VA: 0x1F7EBA8
	public static Exception CannotAddDuplicate3(string table) { }

	// RVA: 0x1F7EC00 Offset: 0x1F7EC00 VA: 0x1F7EC00
	public static Exception CannotRemoveColumn() { }

	// RVA: 0x1F7EC48 Offset: 0x1F7EC48 VA: 0x1F7EC48
	public static Exception CannotRemovePrimaryKey() { }

	// RVA: 0x1F7EC90 Offset: 0x1F7EC90 VA: 0x1F7EC90
	public static Exception CannotRemoveChildKey(string relation) { }

	// RVA: 0x1F7ECE8 Offset: 0x1F7ECE8 VA: 0x1F7ECE8
	public static Exception CannotRemoveConstraint(string constraint, string table) { }

	// RVA: 0x1F7ED50 Offset: 0x1F7ED50 VA: 0x1F7ED50
	public static Exception CannotRemoveExpression(string column, string expression) { }

	// RVA: 0x1F7EDB8 Offset: 0x1F7EDB8 VA: 0x1F7EDB8
	public static Exception AddPrimaryKeyConstraint() { }

	// RVA: 0x1F7EE00 Offset: 0x1F7EE00 VA: 0x1F7EE00
	public static Exception NoConstraintName() { }

	// RVA: 0x1F7EE48 Offset: 0x1F7EE48 VA: 0x1F7EE48
	public static Exception ConstraintViolation(string constraint) { }

	// RVA: 0x1F7EEA0 Offset: 0x1F7EEA0 VA: 0x1F7EEA0
	public static string KeysToString(object[] keys) { }

	// RVA: 0x1F7EFD0 Offset: 0x1F7EFD0 VA: 0x1F7EFD0
	public static string UniqueConstraintViolationText(DataColumn[] columns, object[] values) { }

	// RVA: 0x1F7F130 Offset: 0x1F7F130 VA: 0x1F7F130
	public static Exception ConstraintViolation(DataColumn[] columns, object[] values) { }

	// RVA: 0x1F7F144 Offset: 0x1F7F144 VA: 0x1F7F144
	public static Exception ConstraintOutOfRange(int index) { }

	// RVA: 0x1F7F1DC Offset: 0x1F7F1DC VA: 0x1F7F1DC
	public static Exception DuplicateConstraint(string constraint) { }

	// RVA: 0x1F7F234 Offset: 0x1F7F234 VA: 0x1F7F234
	public static Exception DuplicateConstraintName(string constraint) { }

	// RVA: 0x1F7F28C Offset: 0x1F7F28C VA: 0x1F7F28C
	public static Exception NeededForForeignKeyConstraint(UniqueConstraint key, ForeignKeyConstraint fk) { }

	// RVA: 0x1F7F328 Offset: 0x1F7F328 VA: 0x1F7F328
	public static Exception UniqueConstraintViolation() { }

	// RVA: 0x1F7F370 Offset: 0x1F7F370 VA: 0x1F7F370
	public static Exception ConstraintForeignTable() { }

	// RVA: 0x1F7F3B8 Offset: 0x1F7F3B8 VA: 0x1F7F3B8
	public static Exception ConstraintParentValues() { }

	// RVA: 0x1F7F400 Offset: 0x1F7F400 VA: 0x1F7F400
	public static Exception ConstraintAddFailed(DataTable table) { }

	// RVA: 0x1F7F460 Offset: 0x1F7F460 VA: 0x1F7F460
	public static Exception ConstraintRemoveFailed() { }

	// RVA: 0x1F7F4A8 Offset: 0x1F7F4A8 VA: 0x1F7F4A8
	public static Exception FailedCascadeDelete(string constraint) { }

	// RVA: 0x1F7F500 Offset: 0x1F7F500 VA: 0x1F7F500
	public static Exception FailedCascadeUpdate(string constraint) { }

	// RVA: 0x1F7F558 Offset: 0x1F7F558 VA: 0x1F7F558
	public static Exception FailedClearParentTable(string table, string constraint, string childTable) { }

	// RVA: 0x1F7F5C8 Offset: 0x1F7F5C8 VA: 0x1F7F5C8
	public static Exception ForeignKeyViolation(string constraint, object[] keys) { }

	// RVA: 0x1F7F63C Offset: 0x1F7F63C VA: 0x1F7F63C
	public static Exception RemoveParentRow(ForeignKeyConstraint constraint) { }

	// RVA: 0x1F7F6B0 Offset: 0x1F7F6B0 VA: 0x1F7F6B0
	public static string MaxLengthViolationText(string columnName) { }

	// RVA: 0x1F7F704 Offset: 0x1F7F704 VA: 0x1F7F704
	public static string NotAllowDBNullViolationText(string columnName) { }

	// RVA: 0x1F7F758 Offset: 0x1F7F758 VA: 0x1F7F758
	public static Exception CantAddConstraintToMultipleNestedTable(string tableName) { }

	// RVA: 0x1F7F7B0 Offset: 0x1F7F7B0 VA: 0x1F7F7B0
	public static Exception AutoIncrementAndExpression() { }

	// RVA: 0x1F7F7F8 Offset: 0x1F7F7F8 VA: 0x1F7F7F8
	public static Exception AutoIncrementAndDefaultValue() { }

	// RVA: 0x1F7F840 Offset: 0x1F7F840 VA: 0x1F7F840
	public static Exception AutoIncrementSeed() { }

	// RVA: 0x1F7F888 Offset: 0x1F7F888 VA: 0x1F7F888
	public static Exception CantChangeDataType() { }

	// RVA: 0x1F7F8D0 Offset: 0x1F7F8D0 VA: 0x1F7F8D0
	public static Exception NullDataType() { }

	// RVA: 0x1F7F918 Offset: 0x1F7F918 VA: 0x1F7F918
	public static Exception ColumnNameRequired() { }

	// RVA: 0x1F7F960 Offset: 0x1F7F960 VA: 0x1F7F960
	public static Exception DefaultValueAndAutoIncrement() { }

	// RVA: 0x1F7F9A8 Offset: 0x1F7F9A8 VA: 0x1F7F9A8
	public static Exception DefaultValueDataType(string column, Type defaultType, Type columnType, Exception inner) { }

	// RVA: 0x1F7FA8C Offset: 0x1F7FA8C VA: 0x1F7FA8C
	public static Exception DefaultValueColumnDataType(string column, Type defaultType, Type columnType, Exception inner) { }

	// RVA: 0x1F7FB48 Offset: 0x1F7FB48 VA: 0x1F7FB48
	public static Exception ExpressionAndUnique() { }

	// RVA: 0x1F7FB90 Offset: 0x1F7FB90 VA: 0x1F7FB90
	public static Exception ExpressionAndReadOnly() { }

	// RVA: 0x1F7FBD8 Offset: 0x1F7FBD8 VA: 0x1F7FBD8
	public static Exception ExpressionAndConstraint(DataColumn column, Constraint constraint) { }

	// RVA: 0x1F7FC64 Offset: 0x1F7FC64 VA: 0x1F7FC64
	public static Exception ExpressionInConstraint(DataColumn column) { }

	// RVA: 0x1F7FCC4 Offset: 0x1F7FCC4 VA: 0x1F7FCC4
	public static Exception ExpressionCircular() { }

	// RVA: 0x1F7FD0C Offset: 0x1F7FD0C VA: 0x1F7FD0C
	public static Exception NonUniqueValues(string column) { }

	// RVA: 0x1F7FD64 Offset: 0x1F7FD64 VA: 0x1F7FD64
	public static Exception NullKeyValues(string column) { }

	// RVA: 0x1F7FDBC Offset: 0x1F7FDBC VA: 0x1F7FDBC
	public static Exception NullValues(string column) { }

	// RVA: 0x1F7FE14 Offset: 0x1F7FE14 VA: 0x1F7FE14
	public static Exception ReadOnlyAndExpression() { }

	// RVA: 0x1F7FE5C Offset: 0x1F7FE5C VA: 0x1F7FE5C
	public static Exception ReadOnly(string column) { }

	// RVA: 0x1F7FEB4 Offset: 0x1F7FEB4 VA: 0x1F7FEB4
	public static Exception UniqueAndExpression() { }

	// RVA: 0x1F7FEFC Offset: 0x1F7FEFC VA: 0x1F7FEFC
	public static Exception SetFailed(object value, DataColumn column, Type type, Exception innerException) { }

	// RVA: 0x1F7FFE0 Offset: 0x1F7FFE0 VA: 0x1F7FFE0
	public static Exception CannotSetToNull(DataColumn column) { }

	// RVA: 0x1F80040 Offset: 0x1F80040 VA: 0x1F80040
	public static Exception LongerThanMaxLength(DataColumn column) { }

	// RVA: 0x1F800A0 Offset: 0x1F800A0 VA: 0x1F800A0
	public static Exception CannotSetMaxLength(DataColumn column, int value) { }

	// RVA: 0x1F80154 Offset: 0x1F80154 VA: 0x1F80154
	public static Exception CannotSetMaxLength2(DataColumn column) { }

	// RVA: 0x1F801B4 Offset: 0x1F801B4 VA: 0x1F801B4
	public static Exception CannotSetSimpleContentType(string columnName, Type type) { }

	// RVA: 0x1F8021C Offset: 0x1F8021C VA: 0x1F8021C
	public static Exception CannotSetSimpleContent(string columnName, Type type) { }

	// RVA: 0x1F80284 Offset: 0x1F80284 VA: 0x1F80284
	public static Exception CannotChangeNamespace(string columnName) { }

	// RVA: 0x1F802DC Offset: 0x1F802DC VA: 0x1F802DC
	public static Exception HasToBeStringType(DataColumn column) { }

	// RVA: 0x1F8033C Offset: 0x1F8033C VA: 0x1F8033C
	public static Exception AutoIncrementCannotSetIfHasData(string typeName) { }

	// RVA: 0x1F80394 Offset: 0x1F80394 VA: 0x1F80394
	public static Exception INullableUDTwithoutStaticNull(string typeName) { }

	// RVA: 0x1F803EC Offset: 0x1F803EC VA: 0x1F803EC
	public static Exception IComparableNotImplemented(string typeName) { }

	// RVA: 0x1F80444 Offset: 0x1F80444 VA: 0x1F80444
	public static Exception UDTImplementsIChangeTrackingButnotIRevertible(string typeName) { }

	// RVA: 0x1F8049C Offset: 0x1F8049C VA: 0x1F8049C
	public static Exception InvalidDataColumnMapping(Type type) { }

	// RVA: 0x1F80514 Offset: 0x1F80514 VA: 0x1F80514
	public static Exception CannotSetDateTimeModeForNonDateTimeColumns() { }

	// RVA: 0x1F8055C Offset: 0x1F8055C VA: 0x1F8055C
	public static Exception InvalidDateTimeMode(DataSetDateTime mode) { }

	// RVA: 0x1F805AC Offset: 0x1F805AC VA: 0x1F805AC
	public static Exception CantChangeDateTimeMode(DataSetDateTime oldValue, DataSetDateTime newValue) { }

	// RVA: 0x1F80688 Offset: 0x1F80688 VA: 0x1F80688
	public static Exception ColumnTypeNotSupported() { }

	// RVA: 0x1F806F4 Offset: 0x1F806F4 VA: 0x1F806F4
	public static Exception SetFailed(string name) { }

	// RVA: 0x1F7C2D0 Offset: 0x1F7C2D0 VA: 0x1F7C2D0
	public static Exception CanNotUse() { }

	// RVA: 0x1F7A3E4 Offset: 0x1F7A3E4 VA: 0x1F7A3E4
	public static Exception SetIListObject() { }

	// RVA: 0x1F7A7F4 Offset: 0x1F7A7F4 VA: 0x1F7A7F4
	public static Exception AddNewNotAllowNull() { }

	// RVA: 0x1F7A914 Offset: 0x1F7A914 VA: 0x1F7A914
	public static Exception NotOpen() { }

	// RVA: 0x1F8074C Offset: 0x1F8074C VA: 0x1F8074C
	public static Exception CreateChildView() { }

	// RVA: 0x1F7AFF0 Offset: 0x1F7AFF0 VA: 0x1F7AFF0
	public static Exception CanNotDelete() { }

	// RVA: 0x1F7B74C Offset: 0x1F7B74C VA: 0x1F7B74C
	public static Exception GetElementIndex(int index) { }

	// RVA: 0x1F7B188 Offset: 0x1F7B188 VA: 0x1F7B188
	public static Exception AddExternalObject() { }

	// RVA: 0x1F7B214 Offset: 0x1F7B214 VA: 0x1F7B214
	public static Exception CanNotClear() { }

	// RVA: 0x1F7B428 Offset: 0x1F7B428 VA: 0x1F7B428
	public static Exception InsertExternalObject() { }

	// RVA: 0x1F7B58C Offset: 0x1F7B58C VA: 0x1F7B58C
	public static Exception RemoveExternalObject() { }

	// RVA: 0x1F80794 Offset: 0x1F80794 VA: 0x1F80794
	public static Exception KeyTableMismatch() { }

	// RVA: 0x1F807DC Offset: 0x1F807DC VA: 0x1F807DC
	public static Exception KeyNoColumns() { }

	// RVA: 0x1F80824 Offset: 0x1F80824 VA: 0x1F80824
	public static Exception KeyTooManyColumns(int cols) { }

	// RVA: 0x1F808BC Offset: 0x1F808BC VA: 0x1F808BC
	public static Exception KeyDuplicateColumns(string columnName) { }

	// RVA: 0x1F80914 Offset: 0x1F80914 VA: 0x1F80914
	public static Exception RelationDataSetMismatch() { }

	// RVA: 0x1F8095C Offset: 0x1F8095C VA: 0x1F8095C
	public static Exception ColumnsTypeMismatch() { }

	// RVA: 0x1F809A4 Offset: 0x1F809A4 VA: 0x1F809A4
	public static Exception KeyLengthMismatch() { }

	// RVA: 0x1F809EC Offset: 0x1F809EC VA: 0x1F809EC
	public static Exception KeyLengthZero() { }

	// RVA: 0x1F80A34 Offset: 0x1F80A34 VA: 0x1F80A34
	public static Exception ForeignRelation() { }

	// RVA: 0x1F80A7C Offset: 0x1F80A7C VA: 0x1F80A7C
	public static Exception KeyColumnsIdentical() { }

	// RVA: 0x1F80AC4 Offset: 0x1F80AC4 VA: 0x1F80AC4
	public static Exception RelationForeignTable(string t1, string t2) { }

	// RVA: 0x1F80B2C Offset: 0x1F80B2C VA: 0x1F80B2C
	public static Exception GetParentRowTableMismatch(string t1, string t2) { }

	// RVA: 0x1F80B94 Offset: 0x1F80B94 VA: 0x1F80B94
	public static Exception SetParentRowTableMismatch(string t1, string t2) { }

	// RVA: 0x1F80BFC Offset: 0x1F80BFC VA: 0x1F80BFC
	public static Exception RelationForeignRow() { }

	// RVA: 0x1F80C44 Offset: 0x1F80C44 VA: 0x1F80C44
	public static Exception RelationNestedReadOnly() { }

	// RVA: 0x1F80C8C Offset: 0x1F80C8C VA: 0x1F80C8C
	public static Exception TableCantBeNestedInTwoTables(string tableName) { }

	// RVA: 0x1F80CE4 Offset: 0x1F80CE4 VA: 0x1F80CE4
	public static Exception LoopInNestedRelations(string tableName) { }

	// RVA: 0x1F80D3C Offset: 0x1F80D3C VA: 0x1F80D3C
	public static Exception RelationDoesNotExist() { }

	// RVA: 0x1F80D84 Offset: 0x1F80D84 VA: 0x1F80D84
	public static Exception ParentOrChildColumnsDoNotHaveDataSet() { }

	// RVA: 0x1F80DCC Offset: 0x1F80DCC VA: 0x1F80DCC
	public static Exception InValidNestedRelation(string childTableName) { }

	// RVA: 0x1F80E24 Offset: 0x1F80E24 VA: 0x1F80E24
	public static Exception InvalidParentNamespaceinNestedRelation(string childTableName) { }

	// RVA: 0x1F80E7C Offset: 0x1F80E7C VA: 0x1F80E7C
	public static Exception RowNotInTheDataSet() { }

	// RVA: 0x1F80EC4 Offset: 0x1F80EC4 VA: 0x1F80EC4
	public static Exception RowNotInTheTable() { }

	// RVA: 0x1F80F0C Offset: 0x1F80F0C VA: 0x1F80F0C
	public static Exception EditInRowChanging() { }

	// RVA: 0x1F80F54 Offset: 0x1F80F54 VA: 0x1F80F54
	public static Exception EndEditInRowChanging() { }

	// RVA: 0x1F80F9C Offset: 0x1F80F9C VA: 0x1F80F9C
	public static Exception BeginEditInRowChanging() { }

	// RVA: 0x1F80FE4 Offset: 0x1F80FE4 VA: 0x1F80FE4
	public static Exception CancelEditInRowChanging() { }

	// RVA: 0x1F8102C Offset: 0x1F8102C VA: 0x1F8102C
	public static Exception DeleteInRowDeleting() { }

	// RVA: 0x1F81074 Offset: 0x1F81074 VA: 0x1F81074
	public static Exception ValueArrayLength() { }

	// RVA: 0x1F810BC Offset: 0x1F810BC VA: 0x1F810BC
	public static Exception NoCurrentData() { }

	// RVA: 0x1F81104 Offset: 0x1F81104 VA: 0x1F81104
	public static Exception NoOriginalData() { }

	// RVA: 0x1F8114C Offset: 0x1F8114C VA: 0x1F8114C
	public static Exception NoProposedData() { }

	// RVA: 0x1F81194 Offset: 0x1F81194 VA: 0x1F81194
	public static Exception RowRemovedFromTheTable() { }

	// RVA: 0x1F811DC Offset: 0x1F811DC VA: 0x1F811DC
	public static Exception DeletedRowInaccessible() { }

	// RVA: 0x1F81224 Offset: 0x1F81224 VA: 0x1F81224
	public static Exception RowAlreadyDeleted() { }

	// RVA: 0x1F8126C Offset: 0x1F8126C VA: 0x1F8126C
	public static Exception RowEmpty() { }

	// RVA: 0x1F812B4 Offset: 0x1F812B4 VA: 0x1F812B4
	public static Exception InvalidRowVersion() { }

	// RVA: 0x1F7B6B4 Offset: 0x1F7B6B4 VA: 0x1F7B6B4
	public static Exception RowOutOfRange(int index) { }

	// RVA: 0x1F812FC Offset: 0x1F812FC VA: 0x1F812FC
	public static Exception RowInsertTwice(int index, string tableName) { }

	// RVA: 0x1F813A4 Offset: 0x1F813A4 VA: 0x1F813A4
	public static Exception RowInsertMissing(string tableName) { }

	// RVA: 0x1F813FC Offset: 0x1F813FC VA: 0x1F813FC
	public static Exception RowAlreadyRemoved() { }

	// RVA: 0x1F81444 Offset: 0x1F81444 VA: 0x1F81444
	public static Exception MultipleParents() { }

	// RVA: 0x1F8148C Offset: 0x1F8148C VA: 0x1F8148C
	public static Exception InvalidRowState(DataRowState state) { }

	// RVA: 0x1F814DC Offset: 0x1F814DC VA: 0x1F814DC
	public static Exception InvalidRowBitPattern() { }

	// RVA: 0x1F81524 Offset: 0x1F81524 VA: 0x1F81524
	internal static Exception SetDataSetNameToEmpty() { }

	// RVA: 0x1F8156C Offset: 0x1F8156C VA: 0x1F8156C
	internal static Exception SetDataSetNameConflicting(string name) { }

	// RVA: 0x1F815C4 Offset: 0x1F815C4 VA: 0x1F815C4
	public static Exception DataSetUnsupportedSchema(string ns) { }

	// RVA: 0x1F8161C Offset: 0x1F8161C VA: 0x1F8161C
	public static Exception MergeMissingDefinition(string obj) { }

	// RVA: 0x1F81674 Offset: 0x1F81674 VA: 0x1F81674
	public static Exception TablesInDifferentSets() { }

	// RVA: 0x1F816BC Offset: 0x1F816BC VA: 0x1F816BC
	public static Exception RelationAlreadyExists() { }

	// RVA: 0x1F81704 Offset: 0x1F81704 VA: 0x1F81704
	public static Exception RowAlreadyInOtherCollection() { }

	// RVA: 0x1F8174C Offset: 0x1F8174C VA: 0x1F8174C
	public static Exception RowAlreadyInTheCollection() { }

	// RVA: 0x1F81794 Offset: 0x1F81794 VA: 0x1F81794
	public static Exception RecordStateRange() { }

	// RVA: 0x1F817DC Offset: 0x1F817DC VA: 0x1F817DC
	public static Exception IndexKeyLength(int length, int keyLength) { }

	// RVA: 0x1F818C0 Offset: 0x1F818C0 VA: 0x1F818C0
	public static Exception RemovePrimaryKey(DataTable table) { }

	// RVA: 0x1F8193C Offset: 0x1F8193C VA: 0x1F8193C
	public static Exception RelationAlreadyInOtherDataSet() { }

	// RVA: 0x1F81984 Offset: 0x1F81984 VA: 0x1F81984
	public static Exception RelationAlreadyInTheDataSet() { }

	// RVA: 0x1F819CC Offset: 0x1F819CC VA: 0x1F819CC
	public static Exception RelationNotInTheDataSet(string relation) { }

	// RVA: 0x1F81A24 Offset: 0x1F81A24 VA: 0x1F81A24
	public static Exception RelationOutOfRange(object index) { }

	// RVA: 0x1F81AB0 Offset: 0x1F81AB0 VA: 0x1F81AB0
	public static Exception DuplicateRelation(string relation) { }

	// RVA: 0x1F81B08 Offset: 0x1F81B08 VA: 0x1F81B08
	public static Exception RelationTableNull() { }

	// RVA: 0x1F81B50 Offset: 0x1F81B50 VA: 0x1F81B50
	public static Exception RelationDataSetNull() { }

	// RVA: 0x1F81B98 Offset: 0x1F81B98 VA: 0x1F81B98
	public static Exception RelationTableWasRemoved() { }

	// RVA: 0x1F81BE0 Offset: 0x1F81BE0 VA: 0x1F81BE0
	public static Exception ParentTableMismatch() { }

	// RVA: 0x1F81C28 Offset: 0x1F81C28 VA: 0x1F81C28
	public static Exception ChildTableMismatch() { }

	// RVA: 0x1F81C70 Offset: 0x1F81C70 VA: 0x1F81C70
	public static Exception EnforceConstraint() { }

	// RVA: 0x1F81CB8 Offset: 0x1F81CB8 VA: 0x1F81CB8
	public static Exception CaseLocaleMismatch() { }

	// RVA: 0x1F81D00 Offset: 0x1F81D00 VA: 0x1F81D00
	public static Exception CannotChangeCaseLocale() { }

	// RVA: 0x1F81D08 Offset: 0x1F81D08 VA: 0x1F81D08
	public static Exception CannotChangeCaseLocale(Exception innerException) { }

	// RVA: 0x1F81D58 Offset: 0x1F81D58 VA: 0x1F81D58
	public static Exception InvalidRemotingFormat(SerializationFormat mode) { }

	// RVA: 0x1F81DA8 Offset: 0x1F81DA8 VA: 0x1F81DA8
	public static Exception TableForeignPrimaryKey() { }

	// RVA: 0x1F81DF0 Offset: 0x1F81DF0 VA: 0x1F81DF0
	public static Exception TableCannotAddToSimpleContent() { }

	// RVA: 0x1F81E38 Offset: 0x1F81E38 VA: 0x1F81E38
	public static Exception NoTableName() { }

	// RVA: 0x1F81E80 Offset: 0x1F81E80 VA: 0x1F81E80
	public static Exception MultipleTextOnlyColumns() { }

	// RVA: 0x1F81EC8 Offset: 0x1F81EC8 VA: 0x1F81EC8
	public static Exception InvalidSortString(string sort) { }

	// RVA: 0x1F78CBC Offset: 0x1F78CBC VA: 0x1F78CBC
	public static Exception DuplicateTableName(string table) { }

	// RVA: 0x1F81F20 Offset: 0x1F81F20 VA: 0x1F81F20
	public static Exception DuplicateTableName2(string table, string ns) { }

	// RVA: 0x1F81F88 Offset: 0x1F81F88 VA: 0x1F81F88
	public static Exception SelfnestedDatasetConflictingName(string table) { }

	// RVA: 0x1F77A88 Offset: 0x1F77A88 VA: 0x1F77A88
	public static Exception DatasetConflictingName(string table) { }

	// RVA: 0x1F77A40 Offset: 0x1F77A40 VA: 0x1F77A40
	public static Exception TableAlreadyInOtherDataSet() { }

	// RVA: 0x1F779F8 Offset: 0x1F779F8 VA: 0x1F779F8
	public static Exception TableAlreadyInTheDataSet() { }

	// RVA: 0x1F76A30 Offset: 0x1F76A30 VA: 0x1F76A30
	public static Exception TableOutOfRange(int index) { }

	// RVA: 0x1F783D4 Offset: 0x1F783D4 VA: 0x1F783D4
	public static Exception TableNotInTheDataSet(string table) { }

	// RVA: 0x1F7842C Offset: 0x1F7842C VA: 0x1F7842C
	public static Exception TableInRelation() { }

	// RVA: 0x1F784F4 Offset: 0x1F784F4 VA: 0x1F784F4
	public static Exception TableInConstraint(DataTable table, Constraint constraint) { }

	// RVA: 0x1F81FE0 Offset: 0x1F81FE0 VA: 0x1F81FE0
	public static Exception CanNotSerializeDataTableHierarchy() { }

	// RVA: 0x1F82028 Offset: 0x1F82028 VA: 0x1F82028
	public static Exception CanNotRemoteDataTable() { }

	// RVA: 0x1F82070 Offset: 0x1F82070 VA: 0x1F82070
	public static Exception CanNotSetRemotingFormat() { }

	// RVA: 0x1F820B8 Offset: 0x1F820B8 VA: 0x1F820B8
	public static Exception CanNotSerializeDataTableWithEmptyName() { }

	// RVA: 0x1F82100 Offset: 0x1F82100 VA: 0x1F82100
	public static Exception TableNotFound(string tableName) { }

	// RVA: 0x1F82158 Offset: 0x1F82158 VA: 0x1F82158
	public static Exception AggregateException(AggregateType aggregateType, Type type) { }

	// RVA: 0x1F8221C Offset: 0x1F8221C VA: 0x1F8221C
	public static Exception InvalidStorageType(TypeCode typecode) { }

	// RVA: 0x1F822C0 Offset: 0x1F822C0 VA: 0x1F822C0
	public static Exception RangeArgument(int min, int max) { }

	// RVA: 0x1F8237C Offset: 0x1F8237C VA: 0x1F8237C
	public static Exception NullRange() { }

	// RVA: 0x1F823C4 Offset: 0x1F823C4 VA: 0x1F823C4
	public static Exception NegativeMinimumCapacity() { }

	// RVA: 0x1F8240C Offset: 0x1F8240C VA: 0x1F8240C
	public static Exception ProblematicChars(char charValue) { }

	// RVA: 0x1F824D8 Offset: 0x1F824D8 VA: 0x1F824D8
	public static Exception StorageSetFailed() { }

	// RVA: 0x1F82520 Offset: 0x1F82520 VA: 0x1F82520
	public static Exception SimpleTypeNotSupported() { }

	// RVA: 0x1F82568 Offset: 0x1F82568 VA: 0x1F82568
	public static Exception MissingAttribute(string attribute) { }

	// RVA: 0x1F825C0 Offset: 0x1F825C0 VA: 0x1F825C0
	public static Exception MissingAttribute(string element, string attribute) { }

	// RVA: 0x1F82628 Offset: 0x1F82628 VA: 0x1F82628
	public static Exception InvalidAttributeValue(string name, string value) { }

	// RVA: 0x1F82690 Offset: 0x1F82690 VA: 0x1F82690
	public static Exception AttributeValues(string name, string value1, string value2) { }

	// RVA: 0x1F82700 Offset: 0x1F82700 VA: 0x1F82700
	public static Exception ElementTypeNotFound(string name) { }

	// RVA: 0x1F82758 Offset: 0x1F82758 VA: 0x1F82758
	public static Exception RelationParentNameMissing(string rel) { }

	// RVA: 0x1F827B0 Offset: 0x1F827B0 VA: 0x1F827B0
	public static Exception RelationChildNameMissing(string rel) { }

	// RVA: 0x1F82808 Offset: 0x1F82808 VA: 0x1F82808
	public static Exception RelationTableKeyMissing(string rel) { }

	// RVA: 0x1F82860 Offset: 0x1F82860 VA: 0x1F82860
	public static Exception RelationChildKeyMissing(string rel) { }

	// RVA: 0x1F828B8 Offset: 0x1F828B8 VA: 0x1F828B8
	public static Exception UndefinedDatatype(string name) { }

	// RVA: 0x1F82910 Offset: 0x1F82910 VA: 0x1F82910
	public static Exception DatatypeNotDefined() { }

	// RVA: 0x1F82958 Offset: 0x1F82958 VA: 0x1F82958
	public static Exception MismatchKeyLength() { }

	// RVA: 0x1F829A0 Offset: 0x1F829A0 VA: 0x1F829A0
	public static Exception InvalidField(string name) { }

	// RVA: 0x1F829F8 Offset: 0x1F829F8 VA: 0x1F829F8
	public static Exception InvalidSelector(string name) { }

	// RVA: 0x1F82A50 Offset: 0x1F82A50 VA: 0x1F82A50
	public static Exception CircularComplexType(string name) { }

	// RVA: 0x1F82AA8 Offset: 0x1F82AA8 VA: 0x1F82AA8
	public static Exception CannotInstantiateAbstract(string name) { }

	// RVA: 0x1F82B00 Offset: 0x1F82B00 VA: 0x1F82B00
	public static Exception InvalidKey(string name) { }

	// RVA: 0x1F82B58 Offset: 0x1F82B58 VA: 0x1F82B58
	public static Exception DiffgramMissingTable(string name) { }

	// RVA: 0x1F82BB0 Offset: 0x1F82BB0 VA: 0x1F82BB0
	public static Exception DiffgramMissingSQL() { }

	// RVA: 0x1F82BF8 Offset: 0x1F82BF8 VA: 0x1F82BF8
	public static Exception DuplicateConstraintRead(string str) { }

	// RVA: 0x1F82C50 Offset: 0x1F82C50 VA: 0x1F82C50
	public static Exception ColumnTypeConflict(string name) { }

	// RVA: 0x1F82CA8 Offset: 0x1F82CA8 VA: 0x1F82CA8
	public static Exception CannotConvert(string name, string type) { }

	// RVA: 0x1F82D10 Offset: 0x1F82D10 VA: 0x1F82D10
	public static Exception MissingRefer(string name) { }

	// RVA: 0x1F82D80 Offset: 0x1F82D80 VA: 0x1F82D80
	public static Exception InvalidPrefix(string name) { }

	// RVA: 0x1F82DD8 Offset: 0x1F82DD8 VA: 0x1F82DD8
	public static Exception CanNotDeserializeObjectType() { }

	// RVA: 0x1F82E20 Offset: 0x1F82E20 VA: 0x1F82E20
	public static Exception IsDataSetAttributeMissingInSchema() { }

	// RVA: 0x1F82E68 Offset: 0x1F82E68 VA: 0x1F82E68
	public static Exception TooManyIsDataSetAtributeInSchema() { }

	// RVA: 0x1F82EB0 Offset: 0x1F82EB0 VA: 0x1F82EB0
	public static Exception NestedCircular(string name) { }

	// RVA: 0x1F82F08 Offset: 0x1F82F08 VA: 0x1F82F08
	public static Exception MultipleParentRows(string tableQName) { }

	// RVA: 0x1F82F60 Offset: 0x1F82F60 VA: 0x1F82F60
	public static Exception PolymorphismNotSupported(string typeName) { }

	// RVA: 0x1F82FB8 Offset: 0x1F82FB8 VA: 0x1F82FB8
	public static Exception DataTableInferenceNotSupported() { }

	// RVA: 0x1F83000 Offset: 0x1F83000 VA: 0x1F83000
	internal static void ThrowMultipleTargetConverter(Exception innerException) { }

	// RVA: 0x1F83058 Offset: 0x1F83058 VA: 0x1F83058
	public static Exception DuplicateDeclaration(string name) { }

	// RVA: 0x1F830B0 Offset: 0x1F830B0 VA: 0x1F830B0
	public static Exception FoundEntity() { }

	// RVA: 0x1F830F8 Offset: 0x1F830F8 VA: 0x1F830F8
	public static Exception MergeFailed(string name) { }

	// RVA: 0x1F830FC Offset: 0x1F830FC VA: 0x1F830FC
	public static Exception ConvertFailed(Type type1, Type type2) { }

	// RVA: 0x1F831A0 Offset: 0x1F831A0 VA: 0x1F831A0
	internal static Exception InvalidDuplicateNamedSimpleTypeDelaration(string stName, string errorStr) { }

	// RVA: 0x1F83208 Offset: 0x1F83208 VA: 0x1F83208
	internal static Exception InternalRBTreeError(RBTreeError internalError) { }

	// RVA: 0x1F83288 Offset: 0x1F83288 VA: 0x1F83288
	public static Exception EnumeratorModified() { }
}

// Namespace: System.Data
