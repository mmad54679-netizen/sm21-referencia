// namespace: TMPro
// kind: class
// source: dump.cs lines 397690-397836

public class TextContainer : UIBehaviour // TypeDefIndex: 7187
{
	// Fields
	private bool m_hasChanged; // 0x18
	[SerializeField] // RVA: 0xE23F58 Offset: 0xE23F58 VA: 0xE23F58
	private Vector2 m_pivot; // 0x1C
	[SerializeField] // RVA: 0xE23F68 Offset: 0xE23F68 VA: 0xE23F68
	private TextContainerAnchors m_anchorPosition; // 0x24
	[SerializeField] // RVA: 0xE23F78 Offset: 0xE23F78 VA: 0xE23F78
	private Rect m_rect; // 0x28
	private bool m_isDefaultWidth; // 0x38
	private bool m_isDefaultHeight; // 0x39
	private bool m_isAutoFitting; // 0x3A
	private Vector3[] m_corners; // 0x40
	private Vector3[] m_worldCorners; // 0x48
	[SerializeField] // RVA: 0xE23F88 Offset: 0xE23F88 VA: 0xE23F88
	private Vector4 m_margins; // 0x50
	private RectTransform m_rectTransform; // 0x60
	private static Vector2 k_defaultSize; // 0x0
	private TextMeshPro m_textMeshPro; // 0x68

	// Properties
	public bool hasChanged { get; set; }
	public Vector2 pivot { get; set; }
	public TextContainerAnchors anchorPosition { get; set; }
	public Rect rect { get; set; }
	public Vector2 size { get; set; }
	public float width { get; set; }
	public float height { get; set; }
	public bool isDefaultWidth { get; }
	public bool isDefaultHeight { get; }
	public bool isAutoFitting { get; set; }
	public Vector3[] corners { get; }
	public Vector3[] worldCorners { get; }
	public Vector4 margins { get; set; }
	public RectTransform rectTransform { get; }
	public TextMeshPro textMeshPro { get; }

	// Methods

	// RVA: 0x1A3159C Offset: 0x1A3159C VA: 0x1A3159C
	public bool get_hasChanged() { }

	// RVA: 0x1A315A4 Offset: 0x1A315A4 VA: 0x1A315A4
	public void set_hasChanged(bool value) { }

	// RVA: 0x1A315B0 Offset: 0x1A315B0 VA: 0x1A315B0
	public Vector2 get_pivot() { }

	// RVA: 0x1A315B8 Offset: 0x1A315B8 VA: 0x1A315B8
	public void set_pivot(Vector2 value) { }

	// RVA: 0x1A31AE4 Offset: 0x1A31AE4 VA: 0x1A31AE4
	public TextContainerAnchors get_anchorPosition() { }

	// RVA: 0x1A31AEC Offset: 0x1A31AEC VA: 0x1A31AEC
	public void set_anchorPosition(TextContainerAnchors value) { }

	// RVA: 0x1A31C40 Offset: 0x1A31C40 VA: 0x1A31C40
	public Rect get_rect() { }

	// RVA: 0x1A31C4C Offset: 0x1A31C4C VA: 0x1A31C4C
	public void set_rect(Rect value) { }

	// RVA: 0x1A31CD8 Offset: 0x1A31CD8 VA: 0x1A31CD8
	public Vector2 get_size() { }

	// RVA: 0x1A31D3C Offset: 0x1A31D3C VA: 0x1A31D3C
	public void set_size(Vector2 value) { }

	// RVA: 0x1A31EAC Offset: 0x1A31EAC VA: 0x1A31EAC
	public float get_width() { }

	// RVA: 0x1A31EB8 Offset: 0x1A31EB8 VA: 0x1A31EB8
	public void set_width(float value) { }

	// RVA: 0x1A31F2C Offset: 0x1A31F2C VA: 0x1A31F2C
	public float get_height() { }

	// RVA: 0x1A31F38 Offset: 0x1A31F38 VA: 0x1A31F38
	public void set_height(float value) { }

	// RVA: 0x1A31FA8 Offset: 0x1A31FA8 VA: 0x1A31FA8
	public bool get_isDefaultWidth() { }

	// RVA: 0x1A31FB0 Offset: 0x1A31FB0 VA: 0x1A31FB0
	public bool get_isDefaultHeight() { }

	// RVA: 0x1A31FB8 Offset: 0x1A31FB8 VA: 0x1A31FB8
	public bool get_isAutoFitting() { }

	// RVA: 0x1A31FC0 Offset: 0x1A31FC0 VA: 0x1A31FC0
	public void set_isAutoFitting(bool value) { }

	// RVA: 0x1A31FCC Offset: 0x1A31FCC VA: 0x1A31FCC
	public Vector3[] get_corners() { }

	// RVA: 0x1A31FD4 Offset: 0x1A31FD4 VA: 0x1A31FD4
	public Vector3[] get_worldCorners() { }

	// RVA: 0x1A31FDC Offset: 0x1A31FDC VA: 0x1A31FDC
	public Vector4 get_margins() { }

	// RVA: 0x1A31FE8 Offset: 0x1A31FE8 VA: 0x1A31FE8
	public void set_margins(Vector4 value) { }

	// RVA: 0x1A320DC Offset: 0x1A320DC VA: 0x1A320DC
	public RectTransform get_rectTransform() { }

	// RVA: 0x1A32174 Offset: 0x1A32174 VA: 0x1A32174
	public TextMeshPro get_textMeshPro() { }

	// RVA: 0x1A3220C Offset: 0x1A3220C VA: 0x1A3220C Slot: 4
	protected override void Awake() { }

	// RVA: 0x1A322C4 Offset: 0x1A322C4 VA: 0x1A322C4 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A322C8 Offset: 0x1A322C8 VA: 0x1A322C8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A319A8 Offset: 0x1A319A8 VA: 0x1A319A8
	private void OnContainerChanged() { }

	// RVA: 0x1A3253C Offset: 0x1A3253C VA: 0x1A3253C Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x1A31E28 Offset: 0x1A31E28 VA: 0x1A31E28
	private void SetRect(Vector2 size) { }

	// RVA: 0x1A322CC Offset: 0x1A322CC VA: 0x1A322CC
	private void UpdateCorners() { }

	// RVA: 0x1A31B30 Offset: 0x1A31B30 VA: 0x1A31B30
	private Vector2 GetPivot(TextContainerAnchors anchor) { }

	// RVA: 0x1A31684 Offset: 0x1A31684 VA: 0x1A31684
	private TextContainerAnchors GetAnchorPosition(Vector2 pivot) { }

	// RVA: 0x1A326D0 Offset: 0x1A326D0 VA: 0x1A326D0
	public void .ctor() { }

	// RVA: 0x1A32748 Offset: 0x1A32748 VA: 0x1A32748
	private static void .cctor() { }
}

// Namespace: TMPro.SpriteAssetUtilities
