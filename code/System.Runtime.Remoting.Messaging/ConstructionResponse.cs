// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93607-93628

public class ConstructionResponse : MethodResponse, IConstructionReturnMessage, IMethodReturnMessage, IMethodMessage, IMessage // TypeDefIndex: 1275
{
	// Properties
	public override IDictionary Properties { get; }

	// Methods

	// RVA: 0x1ED5280 Offset: 0x1ED5280 VA: 0x1ED5280
	internal void .ctor(object resultObject, LogicalCallContext callCtx, IMethodCallMessage msg) { }

	// RVA: 0x1ED5378 Offset: 0x1ED5378 VA: 0x1ED5378
	internal void .ctor(Exception e, IMethodCallMessage msg) { }

	// RVA: 0x1ED5488 Offset: 0x1ED5488 VA: 0x1ED5488
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ED5508 Offset: 0x1ED5508 VA: 0x1ED5508 Slot: 22
	public override IDictionary get_Properties() { }
}

// Namespace: System.Runtime.Remoting.Messaging
[Serializable]
