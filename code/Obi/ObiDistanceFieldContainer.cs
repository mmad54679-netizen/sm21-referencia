// namespace: Obi
// kind: class
// source: dump.cs lines 408055-408077

public class ObiDistanceFieldContainer // TypeDefIndex: 7544
{
	// Fields
	public Dictionary<ObiDistanceField, ObiDistanceFieldHandle> handles; // 0x10
	public ObiNativeDistanceFieldHeaderList headers; // 0x18
	public ObiNativeDFNodeList dfNodes; // 0x20

	// Methods

	// RVA: 0x1993790 Offset: 0x1993790 VA: 0x1993790
	public void .ctor() { }

	// RVA: 0x1994AC4 Offset: 0x1994AC4 VA: 0x1994AC4
	public ObiDistanceFieldHandle GetOrCreateDistanceField(ObiDistanceField source) { }

	// RVA: 0x1994C18 Offset: 0x1994C18 VA: 0x1994C18
	public void DestroyDistanceField(ObiDistanceFieldHandle handle) { }

	// RVA: 0x1993E70 Offset: 0x1993E70 VA: 0x1993E70
	public void Dispose() { }
}

// Namespace: Obi
