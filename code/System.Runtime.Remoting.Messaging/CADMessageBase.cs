// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93352-93400

internal class CADMessageBase // TypeDefIndex: 1268
{
	// Fields
	protected object[] _args; // 0x10
	protected byte[] _serializedArgs; // 0x18
	protected int _propertyCount; // 0x20
	protected CADArgHolder _callContext; // 0x28
	internal byte[] serializedMethod; // 0x30

	// Methods

	// RVA: 0x1A07188 Offset: 0x1A07188 VA: 0x1A07188
	public void .ctor(IMethodMessage msg) { }

	// RVA: 0x1A07504 Offset: 0x1A07504 VA: 0x1A07504
	internal MethodBase GetMethod() { }

	// RVA: 0x1A079A8 Offset: 0x1A079A8 VA: 0x1A079A8
	protected static Type[] GetSignature(MethodBase methodBase, bool load) { }

	// RVA: 0x1A07B58 Offset: 0x1A07B58 VA: 0x1A07B58
	internal static int MarshalProperties(IDictionary dict, ref ArrayList args) { }

	// RVA: 0x1A081F0 Offset: 0x1A081F0 VA: 0x1A081F0
	internal static void UnmarshalProperties(IDictionary dict, int count, ArrayList args) { }

	// RVA: 0x1A08330 Offset: 0x1A08330 VA: 0x1A08330
	private static bool IsPossibleToIgnoreMarshal(object obj) { }

	// RVA: 0x1A084BC Offset: 0x1A084BC VA: 0x1A084BC
	protected object MarshalArgument(object arg, ref ArrayList args) { }

	// RVA: 0x1A086BC Offset: 0x1A086BC VA: 0x1A086BC
	protected object UnmarshalArgument(object arg, ArrayList args) { }

	// RVA: 0x1A08C10 Offset: 0x1A08C10 VA: 0x1A08C10
	internal object[] MarshalArguments(object[] arguments, ref ArrayList args) { }

	// RVA: 0x1A08D20 Offset: 0x1A08D20 VA: 0x1A08D20
	internal object[] UnmarshalArguments(object[] arguments, ArrayList args) { }

	// RVA: 0x1A08E30 Offset: 0x1A08E30 VA: 0x1A08E30
	protected void SaveLogicalCallContext(IMethodMessage msg, ref ArrayList serializeList) { }

	// RVA: 0x1A09074 Offset: 0x1A09074 VA: 0x1A09074
	internal LogicalCallContext GetLogicalCallContext(ArrayList args) { }
}

// Namespace: System.Runtime.Remoting.Messaging
