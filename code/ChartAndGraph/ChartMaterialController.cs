// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576926-577026

internal class ChartMaterialController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler // TypeDefIndex: 11654
{
	// Fields
	private static bool WarnedNull; // 0x0
	public bool HandleEvents; // 0x18
	[SerializeField] // RVA: 0xE4A0AC Offset: 0xE4A0AC VA: 0xE4A0AC
	private ChartDynamicMaterial materials; // 0x20
	internal ChartItemMaterialLerpEffect mLerpEffect; // 0x28
	private Color mLerpTo; // 0x30
	private Color mLerpFrom; // 0x40
	private Renderer mRenderer; // 0x50
	private Material mMat; // 0x58
	private Graphic mCanvasRenderer; // 0x60
	private bool mMouseOver; // 0x68
	private bool mMouseDown; // 0x69
	private Nullable<int> CombineId; // 0x6C
	private float mAccumilatedTime; // 0x74
	private bool mLerping; // 0x78

	// Properties
	internal ChartDynamicMaterial Materials { get; set; }

	// Methods

	// RVA: 0x1D61E88 Offset: 0x1D61E88 VA: 0x1D61E88
	internal ChartDynamicMaterial get_Materials() { }

	// RVA: 0x1D61E90 Offset: 0x1D61E90 VA: 0x1D61E90
	internal void set_Materials(ChartDynamicMaterial value) { }

	// RVA: 0x1D61FE4 Offset: 0x1D61FE4 VA: 0x1D61FE4
	private void SetMaterial(Material m, Material fallback) { }

	// RVA: 0x1D61F54 Offset: 0x1D61F54 VA: 0x1D61F54
	private void WarnNullItem() { }

	// RVA: 0x1D62224 Offset: 0x1D62224 VA: 0x1D62224
	private void Start() { }

	// RVA: 0x1D623B0 Offset: 0x1D623B0 VA: 0x1D623B0
	private int Combine() { }

	// RVA: 0x1D62450 Offset: 0x1D62450 VA: 0x1D62450
	public void TriggerOn() { }

	// RVA: 0x1D6245C Offset: 0x1D6245C VA: 0x1D6245C
	public void TriggerOff() { }

	// RVA: 0x1D62464 Offset: 0x1D62464 VA: 0x1D62464
	private void OnMouseEnter() { }

	// RVA: 0x1D6247C Offset: 0x1D6247C VA: 0x1D6247C
	private void OnMouseExit() { }

	// RVA: 0x1D62490 Offset: 0x1D62490 VA: 0x1D62490
	private void OnMouseDown() { }

	// RVA: 0x1D624A8 Offset: 0x1D624A8 VA: 0x1D624A8
	private void OnMouseUp() { }

	// RVA: 0x1D624BC Offset: 0x1D624BC VA: 0x1D624BC
	private void Update() { }

	// RVA: 0x1D629D8 Offset: 0x1D629D8 VA: 0x1D629D8
	private Color GetColorCombine(Material m) { }

	// RVA: 0x1D62A40 Offset: 0x1D62A40 VA: 0x1D62A40
	private void SetColorCombine(Material m, Color c) { }

	// RVA: 0x1D625BC Offset: 0x1D625BC VA: 0x1D625BC
	private void SetRendererColor(Color c) { }

	// RVA: 0x1D62AF0 Offset: 0x1D62AF0 VA: 0x1D62AF0
	private void SetColor(Color c) { }

	// RVA: 0x1D62DF0 Offset: 0x1D62DF0 VA: 0x1D62DF0
	private void OnDestroy() { }

	// RVA: 0x1D62280 Offset: 0x1D62280 VA: 0x1D62280
	public void Refresh() { }

	// RVA: 0x1D62ED4 Offset: 0x1D62ED4 VA: 0x1D62ED4 Slot: 4
	public void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x1D62EEC Offset: 0x1D62EEC VA: 0x1D62EEC Slot: 5
	public void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x1D62F00 Offset: 0x1D62F00 VA: 0x1D62F00 Slot: 6
	public void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x1D62F18 Offset: 0x1D62F18 VA: 0x1D62F18 Slot: 7
	public void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x1D62F2C Offset: 0x1D62F2C VA: 0x1D62F2C
	public void .ctor() { }

	// RVA: 0x1D62F68 Offset: 0x1D62F68 VA: 0x1D62F68
	private static void .cctor() { }
}

// Namespace: ChartAndGraph
