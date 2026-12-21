// namespace: TMPro
// kind: class
// source: dump.cs lines 396721-396769

public class TMP_UpdateRegistry // TypeDefIndex: 7167
{
	// Fields
	private static TMP_UpdateRegistry s_Instance; // 0x0
	private readonly List<ICanvasElement> m_LayoutRebuildQueue; // 0x10
	private Dictionary<int, int> m_LayoutQueueLookup; // 0x18
	private readonly List<ICanvasElement> m_GraphicRebuildQueue; // 0x20
	private Dictionary<int, int> m_GraphicQueueLookup; // 0x28

	// Properties
	public static TMP_UpdateRegistry instance { get; }

	// Methods

	// RVA: 0x1A2FB4C Offset: 0x1A2FB4C VA: 0x1A2FB4C
	public static TMP_UpdateRegistry get_instance() { }

	// RVA: 0x1A2FBC8 Offset: 0x1A2FBC8 VA: 0x1A2FBC8
	protected void .ctor() { }

	// RVA: 0x1A2FCD8 Offset: 0x1A2FCD8 VA: 0x1A2FCD8
	public static void RegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A2FD04 Offset: 0x1A2FD04 VA: 0x1A2FD04
	private bool InternalRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A2FE08 Offset: 0x1A2FE08 VA: 0x1A2FE08
	public static void RegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A2FE34 Offset: 0x1A2FE34 VA: 0x1A2FE34
	private bool InternalRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A2FF38 Offset: 0x1A2FF38 VA: 0x1A2FF38
	private void PerformUpdateForCanvasRendererObjects() { }

	// RVA: 0x1A30178 Offset: 0x1A30178 VA: 0x1A30178
	private void PerformUpdateForMeshRendererObjects() { }

	// RVA: 0x1A301E4 Offset: 0x1A301E4 VA: 0x1A301E4
	public static void UnRegisterCanvasElementForRebuild(ICanvasElement element) { }

	// RVA: 0x1A30220 Offset: 0x1A30220 VA: 0x1A30220
	private void InternalUnRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A302F4 Offset: 0x1A302F4 VA: 0x1A302F4
	private void InternalUnRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }
}

// Namespace: TMPro
