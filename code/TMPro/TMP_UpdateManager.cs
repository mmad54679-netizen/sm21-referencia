// namespace: TMPro
// kind: class
// source: dump.cs lines 396655-396720

public class TMP_UpdateManager // TypeDefIndex: 7166
{
	// Fields
	private static TMP_UpdateManager s_Instance; // 0x0
	private readonly List<TMP_Text> m_LayoutRebuildQueue; // 0x10
	private Dictionary<int, int> m_LayoutQueueLookup; // 0x18
	private readonly List<TMP_Text> m_GraphicRebuildQueue; // 0x20
	private Dictionary<int, int> m_GraphicQueueLookup; // 0x28
	private readonly List<TMP_Text> m_InternalUpdateQueue; // 0x30
	private Dictionary<int, int> m_InternalUpdateLookup; // 0x38

	// Properties
	public static TMP_UpdateManager instance { get; }

	// Methods

	// RVA: 0x1A2F1D0 Offset: 0x1A2F1D0 VA: 0x1A2F1D0
	public static TMP_UpdateManager get_instance() { }

	// RVA: 0x1A2F24C Offset: 0x1A2F24C VA: 0x1A2F24C
	protected void .ctor() { }

	// RVA: 0x1A2F428 Offset: 0x1A2F428 VA: 0x1A2F428
	internal static void RegisterTextObjectForUpdate(TMP_Text textObject) { }

	// RVA: 0x1A2F454 Offset: 0x1A2F454 VA: 0x1A2F454
	private void InternalRegisterTextObjectForUpdate(TMP_Text textObject) { }

	// RVA: 0x1A2F524 Offset: 0x1A2F524 VA: 0x1A2F524
	public static void RegisterTextElementForLayoutRebuild(TMP_Text element) { }

	// RVA: 0x1A2F550 Offset: 0x1A2F550 VA: 0x1A2F550
	private bool InternalRegisterTextElementForLayoutRebuild(TMP_Text element) { }

	// RVA: 0x1A2F620 Offset: 0x1A2F620 VA: 0x1A2F620
	public static void RegisterTextElementForGraphicRebuild(TMP_Text element) { }

	// RVA: 0x1A2F64C Offset: 0x1A2F64C VA: 0x1A2F64C
	private bool InternalRegisterTextElementForGraphicRebuild(TMP_Text element) { }

	// RVA: 0x1A2F71C Offset: 0x1A2F71C VA: 0x1A2F71C
	private void OnBeginFrameRendering(ScriptableRenderContext renderContext, Camera[] cameras) { }

	// RVA: 0x1A2F8F0 Offset: 0x1A2F8F0 VA: 0x1A2F8F0
	private void OnCameraPreCull(Camera cam) { }

	// RVA: 0x1A2F720 Offset: 0x1A2F720 VA: 0x1A2F720
	private void DoRebuilds() { }

	// RVA: 0x1A2F8F4 Offset: 0x1A2F8F4 VA: 0x1A2F8F4
	internal static void UnRegisterTextObjectForUpdate(TMP_Text textObject) { }

	// RVA: 0x1A2F9C0 Offset: 0x1A2F9C0 VA: 0x1A2F9C0
	public static void UnRegisterTextElementForRebuild(TMP_Text element) { }

	// RVA: 0x1A2FA0C Offset: 0x1A2FA0C VA: 0x1A2FA0C
	private void InternalUnRegisterTextElementForGraphicRebuild(TMP_Text element) { }

	// RVA: 0x1A2FAAC Offset: 0x1A2FAAC VA: 0x1A2FAAC
	private void InternalUnRegisterTextElementForLayoutRebuild(TMP_Text element) { }

	// RVA: 0x1A2F920 Offset: 0x1A2F920 VA: 0x1A2F920
	private void InternalUnRegisterTextObjectForUpdate(TMP_Text textObject) { }
}

// Namespace: TMPro
