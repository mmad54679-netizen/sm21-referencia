// namespace: System.Data
// kind: class
// source: dump.cs lines 319371-319571

internal class DataCommonEventSource : EventSource // TypeDefIndex: 5294
{
	// Fields
	internal static readonly DataCommonEventSource Log; // 0x0
	private static long s_nextScopeId; // 0x8

	// Methods

	// RVA: 0x223F25C Offset: 0x223F25C VA: 0x223F25C
	internal void Trace(string message) { }

	// RVA: -1 Offset: -1
	internal void Trace<T0>(string format, T0 arg0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4F3CC Offset: 0x1C4F3CC VA: 0x1C4F3CC
	|-DataCommonEventSource.Trace<Exception>
	|-DataCommonEventSource.Trace<object>
	|
	|-RVA: 0x1C4EB5C Offset: 0x1C4EB5C VA: 0x1C4EB5C
	|-DataCommonEventSource.Trace<int>
	*/

	// RVA: -1 Offset: -1
	internal void Trace<T0, T1>(string format, T0 arg0, T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4D520 Offset: 0x1C4D520 VA: 0x1C4D520
	|-DataCommonEventSource.Trace<int, bool>
	|
	|-RVA: 0x1C4E158 Offset: 0x1C4E158 VA: 0x1C4E158
	|-DataCommonEventSource.Trace<int, ListChangedType>
	|-DataCommonEventSource.Trace<int, MappingType>
	|-DataCommonEventSource.Trace<int, Int32Enum>
	|
	|-RVA: 0x1C4E034 Offset: 0x1C4E034 VA: 0x1C4E034
	|-DataCommonEventSource.Trace<int, int>
	|
	|-RVA: 0x1C4E27C Offset: 0x1C4E27C VA: 0x1C4E27C
	|-DataCommonEventSource.Trace<int, long>
	|
	|-RVA: 0x1C4EA64 Offset: 0x1C4EA64 VA: 0x1C4EA64
	|-DataCommonEventSource.Trace<int, object>
	|-DataCommonEventSource.Trace<int, string>
	|
	|-RVA: 0x1C4F2F8 Offset: 0x1C4F2F8 VA: 0x1C4F2F8
	|-DataCommonEventSource.Trace<object, object>
	*/

	// RVA: -1 Offset: -1
	internal void Trace<T0, T1, T2>(string format, T0 arg0, T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4D648 Offset: 0x1C4D648 VA: 0x1C4D648
	|-DataCommonEventSource.Trace<int, int, bool>
	|
	|-RVA: 0x1C4DED4 Offset: 0x1C4DED4 VA: 0x1C4DED4
	|-DataCommonEventSource.Trace<int, int, DataViewRowState>
	|-DataCommonEventSource.Trace<int, int, Int32Enum>
	|
	|-RVA: 0x1C4D7AC Offset: 0x1C4D7AC VA: 0x1C4D7AC
	|-DataCommonEventSource.Trace<int, int, int>
	|
	|-RVA: 0x1C4E634 Offset: 0x1C4E634 VA: 0x1C4E634
	|-DataCommonEventSource.Trace<int, object, Int32Enum>
	|-DataCommonEventSource.Trace<int, string, DataViewRowState>
	|
	|-RVA: 0x1C4E964 Offset: 0x1C4E964 VA: 0x1C4E964
	|-DataCommonEventSource.Trace<int, object, object>
	|-DataCommonEventSource.Trace<int, string, string>
	|
	|-RVA: 0x1C4F21C Offset: 0x1C4F21C VA: 0x1C4F21C
	|-DataCommonEventSource.Trace<object, object, object>
	*/

	// RVA: -1 Offset: -1
	internal void Trace<T0, T1, T2, T3>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4DC78 Offset: 0x1C4DC78 VA: 0x1C4DC78
	|-DataCommonEventSource.Trace<int, int, DataViewRowState, DataViewRowState>
	|-DataCommonEventSource.Trace<int, int, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C4E760 Offset: 0x1C4E760 VA: 0x1C4E760
	|-DataCommonEventSource.Trace<int, object, object, Int32Enum>
	|-DataCommonEventSource.Trace<int, string, string, MappingType>
	|
	|-RVA: 0x1C4F068 Offset: 0x1C4F068 VA: 0x1C4F068
	|-DataCommonEventSource.Trace<object, object, object, object>
	*/

	// RVA: -1 Offset: -1
	internal void Trace<T0, T1, T2, T3, T4>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4E3A0 Offset: 0x1C4E3A0 VA: 0x1C4E3A0
	|-DataCommonEventSource.Trace<int, object, int, int, bool>
	|-DataCommonEventSource.Trace<int, string, int, int, bool>
	|
	|-RVA: 0x1C4EE88 Offset: 0x1C4EE88 VA: 0x1C4EE88
	|-DataCommonEventSource.Trace<object, object, object, object, object>
	*/

	// RVA: -1 Offset: -1
	internal void Trace<T0, T1, T2, T3, T4, T5, T6>(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4D90C Offset: 0x1C4D90C VA: 0x1C4D90C
	|-DataCommonEventSource.Trace<int, int, DataViewRowState, DataViewRowState, int, DataViewRowState, DataViewRowState>
	|-DataCommonEventSource.Trace<int, int, Int32Enum, Int32Enum, int, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C4EC44 Offset: 0x1C4EC44 VA: 0x1C4EC44
	|-DataCommonEventSource.Trace<object, object, object, object, object, object, object>
	*/

	// RVA: 0x223F2C8 Offset: 0x223F2C8 VA: 0x223F2C8
	internal long EnterScope(string message) { }

	// RVA: -1 Offset: -1
	internal long EnterScope<T1>(string format, T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB7874 Offset: 0x1FB7874 VA: 0x1FB7874
	|-DataCommonEventSource.EnterScope<int>
	|
	|-RVA: 0x1FB7CD4 Offset: 0x1FB7CD4 VA: 0x1FB7CD4
	|-DataCommonEventSource.EnterScope<object>
	*/

	// RVA: -1 Offset: -1
	internal long EnterScope<T1, T2>(string format, T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB6C40 Offset: 0x1FB6C40 VA: 0x1FB6C40
	|-DataCommonEventSource.EnterScope<int, bool>
	|
	|-RVA: 0x1FB7510 Offset: 0x1FB7510 VA: 0x1FB7510
	|-DataCommonEventSource.EnterScope<int, SchemaFormat>
	|-DataCommonEventSource.EnterScope<int, XmlReadMode>
	|-DataCommonEventSource.EnterScope<int, XmlWriteMode>
	|-DataCommonEventSource.EnterScope<int, Int32Enum>
	|
	|-RVA: 0x1FB7278 Offset: 0x1FB7278 VA: 0x1FB7278
	|-DataCommonEventSource.EnterScope<int, int>
	|
	|-RVA: 0x1FB7774 Offset: 0x1FB7774 VA: 0x1FB7774
	|-DataCommonEventSource.EnterScope<int, object>
	|-DataCommonEventSource.EnterScope<int, string>
	|
	|-RVA: 0x1FB7BFC Offset: 0x1FB7BFC VA: 0x1FB7BFC
	|-DataCommonEventSource.EnterScope<object, object>
	*/

	// RVA: -1 Offset: -1
	internal long EnterScope<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB73A4 Offset: 0x1FB73A4 VA: 0x1FB73A4
	|-DataCommonEventSource.EnterScope<int, XmlReadMode, bool>
	|-DataCommonEventSource.EnterScope<int, Int32Enum, bool>
	|
	|-RVA: 0x1FB6FD8 Offset: 0x1FB6FD8 VA: 0x1FB6FD8
	|-DataCommonEventSource.EnterScope<int, int, bool>
	|
	|-RVA: 0x1FB7144 Offset: 0x1FB7144 VA: 0x1FB7144
	|-DataCommonEventSource.EnterScope<int, int, object>
	|-DataCommonEventSource.EnterScope<int, int, string>
	|
	|-RVA: 0x1FB763C Offset: 0x1FB763C VA: 0x1FB763C
	|-DataCommonEventSource.EnterScope<int, object, bool>
	|-DataCommonEventSource.EnterScope<int, string, bool>
	|
	|-RVA: 0x1FB7B1C Offset: 0x1FB7B1C VA: 0x1FB7B1C
	|-DataCommonEventSource.EnterScope<object, object, object>
	*/

	// RVA: -1 Offset: -1
	internal long EnterScope<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB6D70 Offset: 0x1FB6D70 VA: 0x1FB6D70
	|-DataCommonEventSource.EnterScope<int, int, bool, MissingSchemaAction>
	|-DataCommonEventSource.EnterScope<int, int, bool, Int32Enum>
	|
	|-RVA: 0x1FB7964 Offset: 0x1FB7964 VA: 0x1FB7964
	|-DataCommonEventSource.EnterScope<object, object, object, object>
	*/

	// RVA: 0x223687C Offset: 0x223687C VA: 0x223687C
	internal void ExitScope(long scopeId) { }

	// RVA: 0x223F334 Offset: 0x223F334 VA: 0x223F334
	public void .ctor() { }

	// RVA: 0x223F39C Offset: 0x223F39C VA: 0x223F39C
	private static void .cctor() { }
}

// Namespace: System.Data
[DefaultPropertyAttribute] // RVA: 0xDF84C4 Offset: 0xDF84C4 VA: 0xDF84C4
[TypeConverterAttribute] // RVA: 0xDF84C4 Offset: 0xDF84C4 VA: 0xDF84C4
