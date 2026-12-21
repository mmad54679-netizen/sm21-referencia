// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 94422-94443

public class RemotingSurrogateSelector : ISurrogateSelector // TypeDefIndex: 1298
{
	// Fields
	private static Type s_cachedTypeObjRef; // 0x0
	private static ObjRefSurrogate _objRefSurrogate; // 0x8
	private static RemotingSurrogate _objRemotingSurrogate; // 0x10
	private ISurrogateSelector _next; // 0x10

	// Methods

	// RVA: 0x1EDCEA4 Offset: 0x1EDCEA4 VA: 0x1EDCEA4
	public void .ctor() { }

	// RVA: 0x1EDCEAC Offset: 0x1EDCEAC VA: 0x1EDCEAC Slot: 5
	public virtual ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout) { }

	// RVA: 0x1EDD064 Offset: 0x1EDD064 VA: 0x1EDD064
	private static void .cctor() { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD92390 Offset: 0xD92390 VA: 0xD92390
