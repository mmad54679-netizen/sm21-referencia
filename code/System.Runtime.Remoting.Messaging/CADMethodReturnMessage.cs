// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93432-93466

internal class CADMethodReturnMessage : CADMessageBase // TypeDefIndex: 1270
{
	// Fields
	private object _returnValue; // 0x38
	private CADArgHolder _exception; // 0x40
	private Type[] _sig; // 0x48

	// Properties
	internal int PropertiesCount { get; }

	// Methods

	// RVA: 0x1A09568 Offset: 0x1A09568 VA: 0x1A09568
	internal static CADMethodReturnMessage Create(IMessage callMsg) { }

	// RVA: 0x1A095EC Offset: 0x1A095EC VA: 0x1A095EC
	internal void .ctor(IMethodReturnMessage retMsg) { }

	// RVA: 0x1A0996C Offset: 0x1A0996C VA: 0x1A0996C
	internal ArrayList GetArguments() { }

	// RVA: 0x1A09A48 Offset: 0x1A09A48 VA: 0x1A09A48
	internal object[] GetArgs(ArrayList args) { }

	// RVA: 0x1A09A58 Offset: 0x1A09A58 VA: 0x1A09A58
	internal object GetReturnValue(ArrayList args) { }

	// RVA: 0x1A09A68 Offset: 0x1A09A68 VA: 0x1A09A68
	internal Exception GetException(ArrayList args) { }

	// RVA: 0x1A09B1C Offset: 0x1A09B1C VA: 0x1A09B1C
	internal int get_PropertiesCount() { }
}

// Namespace: System.Runtime.Remoting.Messaging
