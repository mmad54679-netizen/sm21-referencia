// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297057-297084

public class ClipperRegistry // TypeDefIndex: 4710
{
	// Fields
	private static ClipperRegistry s_Instance; // 0x0
	private readonly IndexedSet<IClipper> m_Clippers; // 0x10

	// Properties
	public static ClipperRegistry instance { get; }

	// Methods

	// RVA: 0x1A6B978 Offset: 0x1A6B978 VA: 0x1A6B978
	protected void .ctor() { }

	// RVA: 0x1A6ADD8 Offset: 0x1A6ADD8 VA: 0x1A6ADD8
	public static ClipperRegistry get_instance() { }

	// RVA: 0x1A6AE54 Offset: 0x1A6AE54 VA: 0x1A6AE54
	public void Cull() { }

	// RVA: 0x1A6B9E8 Offset: 0x1A6B9E8 VA: 0x1A6B9E8
	public static void Register(IClipper c) { }

	// RVA: 0x1A6BA5C Offset: 0x1A6BA5C VA: 0x1A6BA5C
	public static void Unregister(IClipper c) { }
}

// Namespace: UnityEngine.UI
