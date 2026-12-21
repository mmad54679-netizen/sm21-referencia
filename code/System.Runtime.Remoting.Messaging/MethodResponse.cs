// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94124-94234

public class MethodResponse : IMethodReturnMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage // TypeDefIndex: 1291
{
	// Fields
	private string _methodName; // 0x10
	private string _uri; // 0x18
	private string _typeName; // 0x20
	private MethodBase _methodBase; // 0x28
	private object _returnValue; // 0x30
	private Exception _exception; // 0x38
	private Type[] _methodSignature; // 0x40
	private ArgInfo _inArgInfo; // 0x48
	private object[] _args; // 0x50
	private object[] _outArgs; // 0x58
	private IMethodCallMessage _callMsg; // 0x60
	private LogicalCallContext _callContext; // 0x68
	private Identity _targetIdentity; // 0x70
	protected IDictionary ExternalProperties; // 0x78
	protected IDictionary InternalProperties; // 0x80

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public Exception Exception { get; }
	public LogicalCallContext LogicalCallContext { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public object[] OutArgs { get; }
	public virtual IDictionary Properties { get; }
	public object ReturnValue { get; }
	public string TypeName { get; }
	public string Uri { get; set; }
	private string System.Runtime.Remoting.Messaging.IInternalMessage.Uri { get; set; }
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }

	// Methods

	// RVA: 0x1ED537C Offset: 0x1ED537C VA: 0x1ED537C
	internal void .ctor(Exception e, IMethodCallMessage msg) { }

	// RVA: 0x1ED528C Offset: 0x1ED528C VA: 0x1ED528C
	internal void .ctor(object returnValue, object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	// RVA: 0x1EDA964 Offset: 0x1EDA964 VA: 0x1EDA964
	internal void .ctor(IMethodCallMessage msg, CADMethodReturnMessage retmsg) { }

	// RVA: 0x1ED548C Offset: 0x1ED548C VA: 0x1ED548C
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EDABD0 Offset: 0x1EDABD0 VA: 0x1EDABD0
	internal void InitMethodProperty(string key, object value) { }

	// RVA: 0x1EDAF94 Offset: 0x1EDAF94 VA: 0x1EDAF94 Slot: 7
	public int get_ArgCount() { }

	// RVA: 0x1EDAFAC Offset: 0x1EDAFAC VA: 0x1EDAFAC Slot: 8
	public object[] get_Args() { }

	// RVA: 0x1EDAFB4 Offset: 0x1EDAFB4 VA: 0x1EDAFB4 Slot: 4
	public Exception get_Exception() { }

	// RVA: 0x1EDAFBC Offset: 0x1EDAFBC VA: 0x1EDAFBC Slot: 9
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x1EDB028 Offset: 0x1EDB028 VA: 0x1EDB028 Slot: 10
	public MethodBase get_MethodBase() { }

	// RVA: 0x1EDB13C Offset: 0x1EDB13C VA: 0x1EDB13C Slot: 11
	public string get_MethodName() { }

	// RVA: 0x1EDB2CC Offset: 0x1EDB2CC VA: 0x1EDB2CC Slot: 12
	public object get_MethodSignature() { }

	// RVA: 0x1EDB3C8 Offset: 0x1EDB3C8 VA: 0x1EDB3C8 Slot: 5
	public object[] get_OutArgs() { }

	// RVA: 0x1ED550C Offset: 0x1ED550C VA: 0x1ED550C Slot: 22
	public virtual IDictionary get_Properties() { }

	// RVA: 0x1EDB5AC Offset: 0x1EDB5AC VA: 0x1EDB5AC Slot: 6
	public object get_ReturnValue() { }

	// RVA: 0x1EDB204 Offset: 0x1EDB204 VA: 0x1EDB204 Slot: 13
	public string get_TypeName() { }

	// RVA: 0x1EDB5B4 Offset: 0x1EDB5B4 VA: 0x1EDB5B4 Slot: 14
	public string get_Uri() { }

	// RVA: 0x1EDB67C Offset: 0x1EDB67C VA: 0x1EDB67C
	public void set_Uri(string value) { }

	// RVA: 0x1EDB684 Offset: 0x1EDB684 VA: 0x1EDB684 Slot: 20
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x1EDB688 Offset: 0x1EDB688 VA: 0x1EDB688 Slot: 21
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x1EDB690 Offset: 0x1EDB690 VA: 0x1EDB690 Slot: 15
	public object GetArg(int argNum) { }

	// RVA: 0x1EDB6CC Offset: 0x1EDB6CC VA: 0x1EDB6CC Slot: 23
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EDBA80 Offset: 0x1EDBA80 VA: 0x1EDBA80 Slot: 18
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x1EDBA88 Offset: 0x1EDBA88 VA: 0x1EDBA88 Slot: 19
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }
}

// Namespace: System.Runtime.Remoting.Messaging
