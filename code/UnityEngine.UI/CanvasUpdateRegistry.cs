// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 296881-296957

public class CanvasUpdateRegistry // TypeDefIndex: 4708
{
	// Fields
	private static CanvasUpdateRegistry s_Instance; // 0x0
	private bool m_PerformingLayoutUpdate; // 0x10
	private bool m_PerformingGraphicUpdate; // 0x11
	private string[] m_CanvasUpdateProfilerStrings; // 0x18
	private const string m_CullingUpdateProfilerString = "ClipperRegistry.Cull";
	private readonly IndexedSet<ICanvasElement> m_LayoutRebuildQueue; // 0x20
	private readonly IndexedSet<ICanvasElement> m_GraphicRebuildQueue; // 0x28
	private static readonly Comparison<ICanvasElement> s_SortLayoutFunction; // 0x8

	// Properties
	public static CanvasUpdateRegistry instance { get; }

	// Methods

	// RVA: 0x1A69FE4 Offset: 0x1A69FE4 VA: 0x1A69FE4
	protected void .ctor() { }

	// RVA: 0x1A6A1E8 Offset: 0x1A6A1E8 VA: 0x1A6A1E8
	public static CanvasUpdateRegistry get_instance() { }

	// RVA: 0x1A6A2A8 Offset: 0x1A6A2A8 VA: 0x1A6A2A8
	private bool ObjectValidForUpdate(ICanvasElement element) { }

	// RVA: 0x1A6A388 Offset: 0x1A6A388 VA: 0x1A6A388
	private void CleanInvalidItems() { }

	// RVA: 0x1A6A684 Offset: 0x1A6A684 VA: 0x1A6A684
	private void PerformUpdate() { }

	// RVA: 0x1A6AF64 Offset: 0x1A6AF64 VA: 0x1A6AF64
	private static int ParentCount(Transform child) { }

	// RVA: 0x1A6B044 Offset: 0x1A6B044 VA: 0x1A6B044
	private static int SortLayoutList(ICanvasElement x, ICanvasElement y) { }

	// RVA: 0x1A6B1B0 Offset: 0x1A6B1B0 VA: 0x1A6B1B0
	public static void RegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B2BC Offset: 0x1A6B2BC VA: 0x1A6B2BC
	public static bool TryRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B220 Offset: 0x1A6B220 VA: 0x1A6B220
	private bool InternalRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B32C Offset: 0x1A6B32C VA: 0x1A6B32C
	public static void RegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B46C Offset: 0x1A6B46C VA: 0x1A6B46C
	public static bool TryRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B39C Offset: 0x1A6B39C VA: 0x1A6B39C
	private bool InternalRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B4DC Offset: 0x1A6B4DC VA: 0x1A6B4DC
	public static void UnRegisterCanvasElementForRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B55C Offset: 0x1A6B55C VA: 0x1A6B55C
	private void InternalUnRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B6BC Offset: 0x1A6B6BC VA: 0x1A6B6BC
	private void InternalUnRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	// RVA: 0x1A6B81C Offset: 0x1A6B81C VA: 0x1A6B81C
	public static bool IsRebuildingLayout() { }

	// RVA: 0x1A6B888 Offset: 0x1A6B888 VA: 0x1A6B888
	public static bool IsRebuildingGraphics() { }

	// RVA: 0x1A6B8F4 Offset: 0x1A6B8F4 VA: 0x1A6B8F4
	private static void .cctor() { }
}

// Namespace: UnityEngine.UI
[Serializable]
