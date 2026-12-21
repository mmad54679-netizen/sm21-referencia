// namespace: System.Runtime.Remoting.Activation
// kind: class
// source: dump.cs lines 92684-92719

internal class ActivationServices // TypeDefIndex: 1243
{
	// Fields
	private static IActivator _constructionActivator; // 0x0

	// Properties
	private static IActivator ConstructionActivator { get; }

	// Methods

	// RVA: 0x19F6644 Offset: 0x19F6644 VA: 0x19F6644
	private static IActivator get_ConstructionActivator() { }

	// RVA: 0x19F66D4 Offset: 0x19F66D4 VA: 0x19F66D4
	public static IMessage Activate(RemotingProxy proxy, ConstructionCall ctorCall) { }

	// RVA: 0x19F6B60 Offset: 0x19F6B60 VA: 0x19F6B60
	public static IMessage RemoteActivate(IConstructionCallMessage ctorCall) { }

	// RVA: 0x19F6D40 Offset: 0x19F6D40 VA: 0x19F6D40
	public static ConstructionCall CreateConstructionCall(Type type, string activationUrl, object[] activationAttributes) { }

	// RVA: 0x19F770C Offset: 0x19F770C VA: 0x19F770C
	public static IMessage CreateInstanceFromMessage(IConstructionCallMessage ctorCall) { }

	// RVA: 0x19F7B0C Offset: 0x19F7B0C VA: 0x19F7B0C
	public static object CreateProxyForType(Type type) { }

	// RVA: 0x19F7B08 Offset: 0x19F7B08 VA: 0x19F7B08
	public static object AllocateUninitializedClassInstance(Type type) { }

	// RVA: 0x19F7C80 Offset: 0x19F7C80 VA: 0x19F7C80
	public static void EnableProxyActivation(Type type, bool enable) { }
}

// Namespace: System.Runtime.Remoting.Activation
