// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94252-94373

internal class MonoMethodMessage : IMethodCallMessage, IMethodMessage, IMessage, IMethodReturnMessage, IInternalMessage // TypeDefIndex: 1293
{
	// Fields
	private MonoMethod method; // 0x10
	private object[] args; // 0x18
	private string[] names; // 0x20
	private byte[] arg_types; // 0x28
	public LogicalCallContext ctx; // 0x30
	public object rval; // 0x38
	public Exception exc; // 0x40
	private AsyncResult asyncResult; // 0x48
	private CallType call_type; // 0x50
	private string uri; // 0x58
	private MCMDictionary properties; // 0x60
	private Type[] methodSignature; // 0x68
	private Identity identity; // 0x70
	internal static string CallContextKey; // 0x0
	internal static string UriKey; // 0x8

	// Properties
	public IDictionary Properties { get; }
	public int ArgCount { get; }
	public object[] Args { get; }
	public LogicalCallContext LogicalCallContext { get; set; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	public Exception Exception { get; }
	public int OutArgCount { get; }
	public object[] OutArgs { get; }
	public object ReturnValue { get; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }
	public AsyncResult AsyncResult { get; }
	internal CallType CallType { get; }

	// Methods

	// RVA: 0x1EDBCD0 Offset: 0x1EDBCD0 VA: 0x1EDBCD0
	internal void InitMessage(MonoMethod method, object[] out_args) { }

	// RVA: 0x1EDBF4C Offset: 0x1EDBF4C VA: 0x1EDBF4C
	public void .ctor(MethodBase method, object[] out_args) { }

	// RVA: 0x1EDC01C Offset: 0x1EDC01C VA: 0x1EDC01C
	internal void .ctor(MethodInfo minfo, object[] in_args, object[] out_args) { }

	// RVA: 0x1EDC164 Offset: 0x1EDC164 VA: 0x1EDC164
	private static MethodInfo GetMethodInfo(Type type, string methodName) { }

	// RVA: 0x1EDC244 Offset: 0x1EDC244 VA: 0x1EDC244
	public void .ctor(Type type, string methodName, object[] in_args) { }

	// RVA: 0x1EDC2DC Offset: 0x1EDC2DC VA: 0x1EDC2DC Slot: 13
	public IDictionary get_Properties() { }

	// RVA: 0x1EDC348 Offset: 0x1EDC348 VA: 0x1EDC348 Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x1EDC414 Offset: 0x1EDC414 VA: 0x1EDC414 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x1EDC41C Offset: 0x1EDC41C VA: 0x1EDC41C Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x1EDC424 Offset: 0x1EDC424 VA: 0x1EDC424
	public void set_LogicalCallContext(LogicalCallContext value) { }

	// RVA: 0x1EDC42C Offset: 0x1EDC42C VA: 0x1EDC42C Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x1EDC434 Offset: 0x1EDC434 VA: 0x1EDC434 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x1EDC4BC Offset: 0x1EDC4BC VA: 0x1EDC4BC Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x1EDC5E8 Offset: 0x1EDC5E8 VA: 0x1EDC5E8 Slot: 10
	public string get_TypeName() { }

	// RVA: 0x1EDC684 Offset: 0x1EDC684 VA: 0x1EDC684 Slot: 19
	public string get_Uri() { }

	// RVA: 0x1EDC68C Offset: 0x1EDC68C VA: 0x1EDC68C Slot: 20
	public void set_Uri(string value) { }

	// RVA: 0x1EDC694 Offset: 0x1EDC694 VA: 0x1EDC694 Slot: 12
	public object GetArg(int arg_num) { }

	// RVA: 0x1EDC6D0 Offset: 0x1EDC6D0 VA: 0x1EDC6D0 Slot: 14
	public Exception get_Exception() { }

	// RVA: 0x1EDC6D8 Offset: 0x1EDC6D8 VA: 0x1EDC6D8 Slot: 21
	public int get_OutArgCount() { }

	// RVA: 0x1EDC750 Offset: 0x1EDC750 VA: 0x1EDC750 Slot: 15
	public object[] get_OutArgs() { }

	// RVA: 0x1EDC890 Offset: 0x1EDC890 VA: 0x1EDC890 Slot: 16
	public object get_ReturnValue() { }

	// RVA: 0x1EDC898 Offset: 0x1EDC898 VA: 0x1EDC898 Slot: 17
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x1EDC8A0 Offset: 0x1EDC8A0 VA: 0x1EDC8A0 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	// RVA: 0x1EDC8A8 Offset: 0x1EDC8A8 VA: 0x1EDC8A8
	public AsyncResult get_AsyncResult() { }

	// RVA: 0x1EDC38C Offset: 0x1EDC38C VA: 0x1EDC38C
	internal CallType get_CallType() { }

	// RVA: 0x1EDC948 Offset: 0x1EDC948 VA: 0x1EDC948
	public bool NeedsOutProcessing(out int outCount) { }

	// RVA: 0x1EDC9E4 Offset: 0x1EDC9E4 VA: 0x1EDC9E4
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Messaging
