// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93401-93431

internal class CADMethodCallMessage : CADMessageBase // TypeDefIndex: 1269
{
	// Fields
	private string _uri; // 0x38

	// Properties
	internal string Uri { get; }
	internal int PropertiesCount { get; }

	// Methods

	// RVA: 0x1A0910C Offset: 0x1A0910C VA: 0x1A0910C
	internal string get_Uri() { }

	// RVA: 0x19FD9C0 Offset: 0x19FD9C0 VA: 0x19FD9C0
	internal static CADMethodCallMessage Create(IMessage callMsg) { }

	// RVA: 0x1A09114 Offset: 0x1A09114 VA: 0x1A09114
	internal void .ctor(IMethodCallMessage callMsg) { }

	// RVA: 0x1A09318 Offset: 0x1A09318 VA: 0x1A09318
	internal ArrayList GetArguments() { }

	// RVA: 0x1A093F4 Offset: 0x1A093F4 VA: 0x1A093F4
	internal object[] GetArgs(ArrayList args) { }

	// RVA: 0x1A09404 Offset: 0x1A09404 VA: 0x1A09404
	internal int get_PropertiesCount() { }
}

// Namespace: System.Runtime.Remoting.Messaging
