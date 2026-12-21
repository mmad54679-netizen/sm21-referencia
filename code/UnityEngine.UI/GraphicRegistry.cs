// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 298147-298179

public class GraphicRegistry // TypeDefIndex: 4732
{
	// Fields
	private static GraphicRegistry s_Instance; // 0x0
	private readonly Dictionary<Canvas, IndexedSet<Graphic>> m_Graphics; // 0x10
	private static readonly List<Graphic> s_EmptyList; // 0x8

	// Properties
	public static GraphicRegistry instance { get; }

	// Methods

	// RVA: 0x20911BC Offset: 0x20911BC VA: 0x20911BC
	protected void .ctor() { }

	// RVA: 0x20912DC Offset: 0x20912DC VA: 0x20912DC
	public static GraphicRegistry get_instance() { }

	// RVA: 0x208D2D4 Offset: 0x208D2D4 VA: 0x208D2D4
	public static void RegisterGraphicForCanvas(Canvas c, Graphic graphic) { }

	// RVA: 0x208CF74 Offset: 0x208CF74 VA: 0x208CF74
	public static void UnregisterGraphicForCanvas(Canvas c, Graphic graphic) { }

	// RVA: 0x20909D4 Offset: 0x20909D4 VA: 0x20909D4
	public static IList<Graphic> GetGraphicsForCanvas(Canvas canvas) { }

	// RVA: 0x209139C Offset: 0x209139C VA: 0x209139C
	private static void .cctor() { }
}

// Namespace: UnityEngine.UI
[ObsoleteAttribute] // RVA: 0xDE8F64 Offset: 0xDE8F64 VA: 0xDE8F64
