// namespace: System
// kind: class
// source: dump.cs lines 47883-48003

public class Exception : ISerializable, _Exception // TypeDefIndex: 218
{
	// Fields
	[OptionalFieldAttribute] // RVA: 0xD95D14 Offset: 0xD95D14 VA: 0xD95D14
	private static object s_EDILock; // 0x0
	private string _className; // 0x10
	internal string _message; // 0x18
	private IDictionary _data; // 0x20
	private Exception _innerException; // 0x28
	private string _helpURL; // 0x30
	private object _stackTrace; // 0x38
	private string _stackTraceString; // 0x40
	private string _remoteStackTraceString; // 0x48
	private int _remoteStackIndex; // 0x50
	private object _dynamicMethods; // 0x58
	internal int _HResult; // 0x60
	private string _source; // 0x68
	[OptionalFieldAttribute] // RVA: 0xD95D24 Offset: 0xD95D24 VA: 0xD95D24
	private SafeSerializationManager _safeSerializationManager; // 0x70
	internal StackTrace[] captured_traces; // 0x78
	private IntPtr[] native_trace_ips; // 0x80
	private const int _COMPlusExceptionCode = -532462766;

	// Properties
	public virtual string Message { get; }
	public virtual IDictionary Data { get; }
	public Exception InnerException { get; }
	public virtual string StackTrace { get; }
	public virtual string Source { get; }
	public int HResult { get; set; }

	// Methods

	// RVA: 0x2126A10 Offset: 0x2126A10 VA: 0x2126A10
	private void Init() { }

	// RVA: 0x2126A88 Offset: 0x2126A88 VA: 0x2126A88
	public void .ctor() { }

	// RVA: 0x2126AB0 Offset: 0x2126AB0 VA: 0x2126AB0
	public void .ctor(string message) { }

	// RVA: 0x2126AE4 Offset: 0x2126AE4 VA: 0x2126AE4
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x2126B28 Offset: 0x2126B28 VA: 0x2126B28
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2126E5C Offset: 0x2126E5C VA: 0x2126E5C Slot: 5
	public virtual string get_Message() { }

	// RVA: 0x2126F7C Offset: 0x2126F7C VA: 0x2126F7C Slot: 6
	public virtual IDictionary get_Data() { }

	// RVA: 0x2127008 Offset: 0x2127008 VA: 0x2127008
	private static bool IsImmutableAgileException(Exception e) { }

	// RVA: 0x2126F34 Offset: 0x2126F34 VA: 0x2126F34
	private string GetClassName() { }

	// RVA: 0x2127018 Offset: 0x2127018 VA: 0x2127018 Slot: 7
	public virtual Exception GetBaseException() { }

	// RVA: 0x212702C Offset: 0x212702C VA: 0x212702C Slot: 8
	public Exception get_InnerException() { }

	// RVA: 0x2127034 Offset: 0x2127034 VA: 0x2127034 Slot: 9
	public virtual string get_StackTrace() { }

	// RVA: 0x212703C Offset: 0x212703C VA: 0x212703C
	private string GetStackTrace(bool needFileInfo) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD97ED8 Offset: 0xD97ED8 VA: 0xD97ED8
	// RVA: 0x211F1F8 Offset: 0x211F1F8 VA: 0x211F1F8
	internal void SetErrorCode(int hr) { }

	// RVA: 0x212709C Offset: 0x212709C VA: 0x212709C Slot: 10
	public virtual string get_Source() { }

	// RVA: 0x21271B0 Offset: 0x21271B0 VA: 0x21271B0 Slot: 3
	public override string ToString() { }

	// RVA: 0x21271BC Offset: 0x21271BC VA: 0x21271BC
	private string ToString(bool needFileLineInfo, bool needMessage) { }

	// RVA: 0x212742C Offset: 0x212742C VA: 0x212742C Slot: 11
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[OnDeserializedAttribute] // RVA: 0xD97EE8 Offset: 0xD97EE8 VA: 0xD97EE8
	// RVA: 0x21277F4 Offset: 0x21277F4 VA: 0x21277F4
	private void OnDeserialized(StreamingContext context) { }

	// RVA: 0x2127094 Offset: 0x2127094 VA: 0x2127094
	private string StripFileInfo(string stackTrace, bool isRemoteStackTrace) { }

	// RVA: 0x2127874 Offset: 0x2127874 VA: 0x2127874
	internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo) { }

	// RVA: 0x2127904 Offset: 0x2127904 VA: 0x2127904
	public int get_HResult() { }

	// RVA: 0x212790C Offset: 0x212790C VA: 0x212790C
	protected void set_HResult(int value) { }

	// RVA: 0x2127010 Offset: 0x2127010 VA: 0x2127010 Slot: 12
	public Type GetType() { }

	// RVA: 0x2127914 Offset: 0x2127914 VA: 0x2127914
	internal static string GetMessageFromNativeResources(Exception.ExceptionMessageKind kind) { }

	// RVA: 0x2127970 Offset: 0x2127970 VA: 0x2127970
	internal Exception FixRemotingException() { }

	// RVA: 0x2127A50 Offset: 0x2127A50 VA: 0x2127A50
	internal static void ReportUnhandledException(Exception exception) { }

	// RVA: 0x2127A54 Offset: 0x2127A54 VA: 0x2127A54
	private static void .cctor() { }
}

// Namespace: 
