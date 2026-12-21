// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91086-91231

public static class RemotingServices // TypeDefIndex: 1184
{
	// Fields
	private static Hashtable uri_hash; // 0x0
	private static BinaryFormatter _serializationFormatter; // 0x8
	private static BinaryFormatter _deserializationFormatter; // 0x10
	private static string app_id; // 0x18
	private static readonly object app_id_lock; // 0x20
	private static int next_id; // 0x28
	private static readonly MethodInfo FieldSetterMethod; // 0x30
	private static readonly MethodInfo FieldGetterMethod; // 0x38

	// Methods

	// RVA: 0x1EE6C5C Offset: 0x1EE6C5C VA: 0x1EE6C5C
	private static void .cctor() { }

	// RVA: 0x1EE6F5C Offset: 0x1EE6F5C VA: 0x1EE6F5C
	internal static object InternalExecute(MethodBase method, object obj, object[] parameters, out object[] out_args) { }

	// RVA: 0x1EDA588 Offset: 0x1EDA588 VA: 0x1EDA588
	internal static MethodBase GetVirtualMethod(Type type, MethodBase method) { }

	// RVA: 0x1EDCC68 Offset: 0x1EDCC68 VA: 0x1EDCC68
	public static bool IsTransparentProxy(object proxy) { }

	// RVA: 0x1EDE7BC Offset: 0x1EDE7BC VA: 0x1EDE7BC
	internal static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg) { }

	[ComVisibleAttribute] // RVA: 0xD9AA70 Offset: 0xD9AA70 VA: 0xD9AA70
	// RVA: 0x1EE6F60 Offset: 0x1EE6F60 VA: 0x1EE6F60
	public static object Connect(Type classToProxy, string url) { }

	[ComVisibleAttribute] // RVA: 0xD9AA84 Offset: 0xD9AA84 VA: 0xD9AA84
	// RVA: 0x1EE707C Offset: 0x1EE707C VA: 0x1EE707C
	public static object Connect(Type classToProxy, string url, object data) { }

	// RVA: 0x1EDA130 Offset: 0x1EDA130 VA: 0x1EDA130
	public static Type GetServerTypeForUri(string URI) { }

	// RVA: 0x1EE0BC4 Offset: 0x1EE0BC4 VA: 0x1EE0BC4
	public static object Unmarshal(ObjRef objectRef) { }

	// RVA: 0x1EE7118 Offset: 0x1EE7118 VA: 0x1EE7118
	public static object Unmarshal(ObjRef objectRef, bool fRefine) { }

	// RVA: 0x1EE768C Offset: 0x1EE768C VA: 0x1EE768C
	public static ObjRef Marshal(MarshalByRefObject Obj) { }

	// RVA: 0x1EE76F8 Offset: 0x1EE76F8 VA: 0x1EE76F8
	public static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType) { }

	// RVA: 0x1EE774C Offset: 0x1EE774C VA: 0x1EE774C
	private static string NewUri() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AA98 Offset: 0xD9AA98 VA: 0xD9AA98
	// RVA: 0x1EDCCC8 Offset: 0x1EDCCC8 VA: 0x1EDCCC8
	public static RealProxy GetRealProxy(object proxy) { }

	// RVA: 0x1EDA58C Offset: 0x1EDA58C VA: 0x1EDA58C
	public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg) { }

	// RVA: 0x1EDA3A8 Offset: 0x1EDA3A8 VA: 0x1EDA3A8
	internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature) { }

	// RVA: 0x1EE824C Offset: 0x1EE824C VA: 0x1EE824C
	private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature) { }

	// RVA: 0x1EDCD1C Offset: 0x1EDCD1C VA: 0x1EDCD1C
	public static void GetObjectData(object obj, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EDC8B0 Offset: 0x1EDC8B0 VA: 0x1EDC8B0
	public static bool IsOneWay(MethodBase method) { }

	// RVA: 0x1EE839C Offset: 0x1EE839C VA: 0x1EE839C
	internal static object CreateClientProxy(ActivatedClientTypeEntry entry, object[] activationAttributes) { }

	// RVA: 0x1EE8500 Offset: 0x1EE8500 VA: 0x1EE8500
	internal static object CreateClientProxy(Type objectType, string url, object[] activationAttributes) { }

	// RVA: 0x1EE871C Offset: 0x1EE871C VA: 0x1EE871C
	internal static object CreateClientProxy(WellKnownClientTypeEntry entry) { }

	// RVA: 0x1EE8794 Offset: 0x1EE8794 VA: 0x1EE8794
	internal static object CreateClientProxyForContextBound(Type type, object[] activationAttributes) { }

	// RVA: 0x1EE2D4C Offset: 0x1EE2D4C VA: 0x1EE2D4C
	internal static Identity GetIdentityForUri(string uri) { }

	// RVA: 0x1EE898C Offset: 0x1EE898C VA: 0x1EE898C
	private static string RemoveAppNameFromUri(string uri) { }

	// RVA: 0x1EE8A9C Offset: 0x1EE8A9C VA: 0x1EE8A9C
	internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy) { }

	// RVA: 0x1EE8630 Offset: 0x1EE8630 VA: 0x1EE8630
	private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri) { }

	// RVA: 0x1EE8F40 Offset: 0x1EE8F40 VA: 0x1EE8F40
	internal static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType) { }

	// RVA: 0x1EE811C Offset: 0x1EE811C VA: 0x1EE811C
	internal static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri) { }

	// RVA: 0x1EE5578 Offset: 0x1EE5578 VA: 0x1EE5578
	internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode) { }

	// RVA: 0x1EE7AC0 Offset: 0x1EE7AC0 VA: 0x1EE7AC0
	private static void RegisterServerIdentity(ServerIdentity identity) { }

	// RVA: 0x1EE1634 Offset: 0x1EE1634 VA: 0x1EE1634
	internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy) { }

	// RVA: 0x1EE6FF8 Offset: 0x1EE6FF8 VA: 0x1EE6FF8
	internal static object GetRemoteObject(ObjRef objRef, Type proxyType) { }

	// RVA: 0x1EE9110 Offset: 0x1EE9110 VA: 0x1EE9110
	internal static byte[] SerializeCallData(object obj) { }

	// RVA: 0x1EE9268 Offset: 0x1EE9268 VA: 0x1EE9268
	internal static object DeserializeCallData(byte[] array) { }

	// RVA: 0x1EE93C8 Offset: 0x1EE93C8 VA: 0x1EE93C8
	internal static byte[] SerializeExceptionData(Exception ex) { }

	// RVA: 0x1EE6EFC Offset: 0x1EE6EFC VA: 0x1EE6EFC
	private static void RegisterInternalChannels() { }

	// RVA: 0x1EE3D84 Offset: 0x1EE3D84 VA: 0x1EE3D84
	internal static void DisposeIdentity(Identity ident) { }

	// RVA: 0x1EDD974 Offset: 0x1EDD974 VA: 0x1EDD974
	internal static Identity GetMessageTargetIdentity(IMessage msg) { }

	// RVA: 0x1EE9488 Offset: 0x1EE9488 VA: 0x1EE9488
	internal static void SetMessageTargetIdentity(IMessage msg, Identity ident) { }

	// RVA: 0x1EE2F84 Offset: 0x1EE2F84 VA: 0x1EE2F84
	internal static bool UpdateOutArgObject(ParameterInfo pi, object local, object remote) { }

	// RVA: 0x1EE890C Offset: 0x1EE890C VA: 0x1EE890C
	private static string GetNormalizedUri(string uri) { }
}

// Namespace: 
[Serializable]
