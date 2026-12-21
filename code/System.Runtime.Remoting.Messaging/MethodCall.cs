// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93861-93974

public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage // TypeDefIndex: 1287
{
	// Fields
	private string _uri; // 0x10
	private string _typeName; // 0x18
	private string _methodName; // 0x20
	private object[] _args; // 0x28
	private Type[] _methodSignature; // 0x30
	private MethodBase _methodBase; // 0x38
	private LogicalCallContext _callContext; // 0x40
	private Identity _targetIdentity; // 0x48
	private Type[] _genericArguments; // 0x50
	protected IDictionary ExternalProperties; // 0x58
	protected IDictionary InternalProperties; // 0x60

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
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.TargetIdentity { get; set; }
	private Type[] GenericArguments { get; }

	// Methods

	// RVA: 0x1ED8A90 Offset: 0x1ED8A90 VA: 0x1ED8A90
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ED8B2C Offset: 0x1ED8B2C VA: 0x1ED8B2C
	internal void .ctor(CADMethodCallMessage msg) { }

	// RVA: 0x1ED8C58 Offset: 0x1ED8C58 VA: 0x1ED8C58
	internal void .ctor() { }

	// RVA: 0x1ED8C60 Offset: 0x1ED8C60 VA: 0x1ED8C60
	internal void CopyFrom(IMethodMessage call) { }

	// RVA: 0x1ED8FD8 Offset: 0x1ED8FD8 VA: 0x1ED8FD8 Slot: 19
	internal virtual void InitMethodProperty(string key, object value) { }

	// RVA: 0x1ED9348 Offset: 0x1ED9348 VA: 0x1ED9348 Slot: 20
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ED96E4 Offset: 0x1ED96E4 VA: 0x1ED96E4 Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x1ED9700 Offset: 0x1ED9700 VA: 0x1ED9700 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x1ED9708 Offset: 0x1ED9708 VA: 0x1ED9708 Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }

	// RVA: 0x1ED9774 Offset: 0x1ED9774 VA: 0x1ED9774 Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x1ED9E30 Offset: 0x1ED9E30 VA: 0x1ED9E30 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x1ED9E70 Offset: 0x1ED9E70 VA: 0x1ED9E70 Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x1ED9FB4 Offset: 0x1ED9FB4 VA: 0x1ED9FB4 Slot: 21
	public virtual IDictionary get_Properties() { }

	// RVA: 0x1ED9FF0 Offset: 0x1ED9FF0 VA: 0x1ED9FF0 Slot: 22
	internal virtual void InitDictionary() { }

	// RVA: 0x1EDA07C Offset: 0x1EDA07C VA: 0x1EDA07C Slot: 10
	public string get_TypeName() { }

	// RVA: 0x1EDA0D0 Offset: 0x1EDA0D0 VA: 0x1EDA0D0 Slot: 11
	public string get_Uri() { }

	// RVA: 0x1EDA0D8 Offset: 0x1EDA0D8 VA: 0x1EDA0D8
	public void set_Uri(string value) { }

	// RVA: 0x1EDA0E0 Offset: 0x1EDA0E0 VA: 0x1EDA0E0 Slot: 17
	private string System.Runtime.Remoting.Messaging.IInternalMessage.get_Uri() { }

	// RVA: 0x1EDA0E8 Offset: 0x1EDA0E8 VA: 0x1EDA0E8 Slot: 18
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_Uri(string value) { }

	// RVA: 0x1EDA0F0 Offset: 0x1EDA0F0 VA: 0x1EDA0F0 Slot: 12
	public object GetArg(int argNum) { }

	// RVA: 0x1EDA12C Offset: 0x1EDA12C VA: 0x1EDA12C Slot: 23
	public virtual void Init() { }

	// RVA: 0x1ED97B0 Offset: 0x1ED97B0 VA: 0x1ED97B0
	public void ResolveMethod() { }

	// RVA: 0x1EDA1F8 Offset: 0x1EDA1F8 VA: 0x1EDA1F8
	private Type CastTo(string clientType, Type serverType) { }

	// RVA: 0x1EDA8A4 Offset: 0x1EDA8A4 VA: 0x1EDA8A4
	private static string GetTypeNameFromAssemblyQualifiedName(string aqname) { }

	// RVA: 0x1EDA954 Offset: 0x1EDA954 VA: 0x1EDA954 Slot: 15
	private Identity System.Runtime.Remoting.Messaging.IInternalMessage.get_TargetIdentity() { }

	// RVA: 0x1EDA95C Offset: 0x1EDA95C VA: 0x1EDA95C Slot: 16
	private void System.Runtime.Remoting.Messaging.IInternalMessage.set_TargetIdentity(Identity value) { }

	// RVA: 0x1EDA85C Offset: 0x1EDA85C VA: 0x1EDA85C
	private Type[] get_GenericArguments() { }
}

// Namespace: System.Runtime.Remoting.Messaging
