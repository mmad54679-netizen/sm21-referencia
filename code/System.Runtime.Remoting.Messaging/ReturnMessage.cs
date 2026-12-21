// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94444-94540

public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage // TypeDefIndex: 1299
{
	// Fields
	private object[] _outArgs; // 0x10
	private object[] _args; // 0x18
	private LogicalCallContext _callCtx; // 0x20
	private object _returnValue; // 0x28
	private string _uri; // 0x30
	private Exception _exception; // 0x38
	private MethodBase _methodBase; // 0x40
	private string _methodName; // 0x48
	private Type[] _methodSignature; // 0x50
	private string _typeName; // 0x58
	private MethodReturnDictionary _properties; // 0x60
	private Identity _targetIdentity; // 0x68
	private ArgInfo _inArgInfo; // 0x70

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public LogicalCallContext LogicalCallContext { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public virtual IDictionary Properties { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri { get; set; }
	public Exception Exception { get; }
	public object[] OutArgs { get; }
	public virtual object ReturnValue { get; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }

	// Methods

	// RVA: 0x1EDD13C Offset: 0x1EDD13C VA: 0x1EDD13C
	public void .ctor(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm) { }

	// RVA: 0x1EDD2B8 Offset: 0x1EDD2B8 VA: 0x1EDD2B8
	public void .ctor(Exception e, IMethodCallMessage mcm) { }

	// RVA: 0x1EDD40C Offset: 0x1EDD40C VA: 0x1EDD40C Slot: 7
	public int get_ArgCount() { }

	// RVA: 0x1EDD428 Offset: 0x1EDD428 VA: 0x1EDD428 Slot: 8
	public object[] get_Args() { }

	// RVA: 0x1EDD430 Offset: 0x1EDD430 VA: 0x1EDD430 Slot: 9
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x1EDD49C Offset: 0x1EDD49C VA: 0x1EDD49C Slot: 10
	public MethodBase get_MethodBase() { }

	// RVA: 0x1EDD4A4 Offset: 0x1EDD4A4 VA: 0x1EDD4A4 Slot: 11
	public string get_MethodName() { }

	// RVA: 0x1EDD500 Offset: 0x1EDD500 VA: 0x1EDD500 Slot: 12
	public object get_MethodSignature() { }

	// RVA: 0x1EDD644 Offset: 0x1EDD644 VA: 0x1EDD644 Slot: 21
	public virtual IDictionary get_Properties() { }

	// RVA: 0x1EDD6B0 Offset: 0x1EDD6B0 VA: 0x1EDD6B0 Slot: 13
	public string get_TypeName() { }

	// RVA: 0x1EDD720 Offset: 0x1EDD720 VA: 0x1EDD720 Slot: 14
	public string get_Uri() { }

	// RVA: 0x1EDD728 Offset: 0x1EDD728 VA: 0x1EDD728
	public void set_Uri(string value) { }

	// RVA: 0x1EDD730 Offset: 0x1EDD730 VA: 0x1EDD730 Slot: 19
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x1EDD738 Offset: 0x1EDD738 VA: 0x1EDD738 Slot: 20
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x1EDD740 Offset: 0x1EDD740 VA: 0x1EDD740 Slot: 15
	public object GetArg(int argNum) { }

	// RVA: 0x1EDD77C Offset: 0x1EDD77C VA: 0x1EDD77C Slot: 4
	public Exception get_Exception() { }

	// RVA: 0x1EDD784 Offset: 0x1EDD784 VA: 0x1EDD784 Slot: 5
	public object[] get_OutArgs() { }

	// RVA: 0x1EDD834 Offset: 0x1EDD834 VA: 0x1EDD834 Slot: 22
	public virtual object get_ReturnValue() { }

	// RVA: 0x1EDD83C Offset: 0x1EDD83C VA: 0x1EDD83C Slot: 17
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x1EDD844 Offset: 0x1EDD844 VA: 0x1EDD844 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }
}

// Namespace: System.Runtime.Remoting.Messaging
