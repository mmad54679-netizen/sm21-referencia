// namespace: System.Runtime.Remoting.Channels
// kind: class
// source: dump.cs lines 92424-92448

internal class CrossAppDomainData // TypeDefIndex: 1229
{
	// Fields
	private object _ContextID; // 0x10
	private int _DomainID; // 0x18
	private string _processGuid; // 0x20

	// Properties
	internal int DomainID { get; }
	internal string ProcessID { get; }

	// Methods

	// RVA: 0x19FCF40 Offset: 0x19FCF40 VA: 0x19FCF40
	internal void .ctor(int domainId) { }

	// RVA: 0x19FD43C Offset: 0x19FD43C VA: 0x19FD43C
	internal int get_DomainID() { }

	// RVA: 0x19FD444 Offset: 0x19FD444 VA: 0x19FD444
	internal string get_ProcessID() { }
}

// Namespace: System.Runtime.Remoting.Channels
[Serializable]
