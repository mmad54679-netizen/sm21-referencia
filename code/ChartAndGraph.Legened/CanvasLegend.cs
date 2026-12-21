// namespace: ChartAndGraph.Legened
// kind: class
// source: dump.cs lines 582037-582120

internal class CanvasLegend : MonoBehaviour // TypeDefIndex: 11752
{
	// Fields
	[SerializeField] // RVA: 0xE4AC80 Offset: 0xE4AC80 VA: 0xE4AC80
	private int fontSize; // 0x18
	[SerializeField] // RVA: 0xE4AC90 Offset: 0xE4AC90 VA: 0xE4AC90
	private CanvasLegendItem legendItemPrefab; // 0x20
	[SerializeField] // RVA: 0xE4ACA0 Offset: 0xE4ACA0 VA: 0xE4ACA0
	private AnyChart chart; // 0x28
	private List<Object> mToDispose; // 0x30
	private bool mGenerateNext; // 0x38

	// Properties
	public int FontSize { get; set; }
	public CanvasLegendItem LegenedItemPrefab { get; set; }
	public AnyChart Chart { get; set; }

	// Methods

	// RVA: 0x1AFF07C Offset: 0x1AFF07C VA: 0x1AFF07C
	public int get_FontSize() { }

	// RVA: 0x1AFF084 Offset: 0x1AFF084 VA: 0x1AFF084
	public void set_FontSize(int value) { }

	// RVA: 0x1AFF0A0 Offset: 0x1AFF0A0 VA: 0x1AFF0A0
	public CanvasLegendItem get_LegenedItemPrefab() { }

	// RVA: 0x1AFF0A8 Offset: 0x1AFF0A8 VA: 0x1AFF0A8
	public void set_LegenedItemPrefab(CanvasLegendItem value) { }

	// RVA: 0x1AFF0B8 Offset: 0x1AFF0B8 VA: 0x1AFF0B8
	public AnyChart get_Chart() { }

	// RVA: 0x1AFF0C0 Offset: 0x1AFF0C0 VA: 0x1AFF0C0
	public void set_Chart(AnyChart value) { }

	// RVA: 0x1AFF2D0 Offset: 0x1AFF2D0 VA: 0x1AFF2D0
	private void Start() { }

	// RVA: 0x1AFFAF4 Offset: 0x1AFFAF4 VA: 0x1AFFAF4
	private void OnEnable() { }

	// RVA: 0x1AFFC20 Offset: 0x1AFFC20 VA: 0x1AFFC20
	private void OnDisable() { }

	// RVA: 0x1AFFD54 Offset: 0x1AFFD54 VA: 0x1AFFD54
	private void OnDestory() { }

	// RVA: 0x1B000CC Offset: 0x1B000CC VA: 0x1B000CC
	private void CanvasLegend_Generated() { }

	// RVA: 0x1B000D0 Offset: 0x1B000D0 VA: 0x1B000D0
	protected void OnValidate() { }

	// RVA: 0x1AFF094 Offset: 0x1AFF094 VA: 0x1AFF094
	protected void PropertyChanged() { }

	// RVA: 0x1AFFE80 Offset: 0x1AFFE80 VA: 0x1AFFE80
	public void Clear() { }

	// RVA: 0x1B0020C Offset: 0x1B0020C VA: 0x1B0020C
	private bool isGradientShader(Material mat) { }

	// RVA: 0x1B00298 Offset: 0x1B00298 VA: 0x1B00298
	private Sprite CreateSpriteFromTexture(Texture2D t) { }

	// RVA: 0x1B0039C Offset: 0x1B0039C VA: 0x1B0039C
	private Material CreateCanvasGradient(Material mat) { }

	// RVA: 0x1B00200 Offset: 0x1B00200 VA: 0x1B00200
	public void Generate() { }

	// RVA: 0x1B00554 Offset: 0x1B00554 VA: 0x1B00554
	private void Update() { }

	// RVA: 0x1AFF3FC Offset: 0x1AFF3FC VA: 0x1AFF3FC
	private void InnerGenerate() { }

	// RVA: 0x1B00564 Offset: 0x1B00564 VA: 0x1B00564
	public void .ctor() { }
}

// Namespace: ChartAndGraph.Legened
