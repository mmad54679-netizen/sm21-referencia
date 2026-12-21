// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93651-93705

internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage // TypeDefIndex: 1277
{
	// Fields
	private string _uri; // 0x10

	// Properties
	public int ArgCount { get; }
	public object[] Args { get; }
	public MethodBase MethodBase { get; }
	public string MethodName { get; }
	public object MethodSignature { get; }
	public virtual IDictionary Properties { get; }
	public string TypeName { get; }
	public string Uri { get; }
	public LogicalCallContext LogicalCallContext { get; }

	// Methods

	// RVA: 0x1ED57B8 Offset: 0x1ED57B8 VA: 0x1ED57B8
	public void .ctor() { }

	// RVA: 0x1ED5810 Offset: 0x1ED5810 VA: 0x1ED5810 Slot: 4
	public int get_ArgCount() { }

	// RVA: 0x1ED5818 Offset: 0x1ED5818 VA: 0x1ED5818 Slot: 5
	public object[] get_Args() { }

	// RVA: 0x1ED5820 Offset: 0x1ED5820 VA: 0x1ED5820 Slot: 7
	public MethodBase get_MethodBase() { }

	// RVA: 0x1ED5828 Offset: 0x1ED5828 VA: 0x1ED5828 Slot: 8
	public string get_MethodName() { }

	// RVA: 0x1ED5870 Offset: 0x1ED5870 VA: 0x1ED5870 Slot: 9
	public object get_MethodSignature() { }

	// RVA: 0x1ED5878 Offset: 0x1ED5878 VA: 0x1ED5878 Slot: 14
	public virtual IDictionary get_Properties() { }

	// RVA: 0x1ED5880 Offset: 0x1ED5880 VA: 0x1ED5880 Slot: 10
	public string get_TypeName() { }

	// RVA: 0x1ED58C8 Offset: 0x1ED58C8 VA: 0x1ED58C8 Slot: 11
	public string get_Uri() { }

	// RVA: 0x1ED58D0 Offset: 0x1ED58D0 VA: 0x1ED58D0 Slot: 12
	public object GetArg(int arg_num) { }

	// RVA: 0x1ED58D8 Offset: 0x1ED58D8 VA: 0x1ED58D8 Slot: 6
	public LogicalCallContext get_LogicalCallContext() { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD921E4 Offset: 0xD921E4 VA: 0xD921E4
[Serializable]
