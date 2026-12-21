// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579184-579292

internal abstract class ChartMeshBase : IChartMesh // TypeDefIndex: 11696
{
	// Fields
	private List<BillboardText> mText; // 0x10
	private List<BillboardText> mCurrentTexts; // 0x18
	private Dictionary<string, BillboardText> mRecycled; // 0x20
	private List<BillboardText> mCached; // 0x28
	private float innerTile; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE4A2A4 Offset: 0xE4A2A4 VA: 0xE4A2A4
	private ChartOrientation <Orientation>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE4A2B4 Offset: 0xE4A2B4 VA: 0xE4A2B4
	private float <Offset>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE4A2C4 Offset: 0xE4A2C4 VA: 0xE4A2C4
	private float <Length>k__BackingField; // 0x3C
	[CompilerGeneratedAttribute] // RVA: 0xE4A2D4 Offset: 0xE4A2D4 VA: 0xE4A2D4
	private bool <RecycleText>k__BackingField; // 0x40
	private Vector2[][] mUvs; // 0x48
	private Vector2[] mTmpUv; // 0x50

	// Properties
	public ChartOrientation Orientation { get; set; }
	public float Tile { get; set; }
	public float Offset { get; set; }
	public float Length { get; set; }
	public bool RecycleText { get; set; }
	public virtual List<BillboardText> CurrentTextObjects { get; }
	public virtual List<BillboardText> TextObjects { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE654C0 Offset: 0xE654C0 VA: 0xE654C0
	// RVA: 0x1D62F6C Offset: 0x1D62F6C VA: 0x1D62F6C
	public ChartOrientation get_Orientation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE654D0 Offset: 0xE654D0 VA: 0xE654D0
	// RVA: 0x1D62F74 Offset: 0x1D62F74 VA: 0x1D62F74
	public void set_Orientation(ChartOrientation value) { }

	// RVA: 0x1D62F7C Offset: 0x1D62F7C VA: 0x1D62F7C Slot: 5
	public float get_Tile() { }

	// RVA: 0x1D62F84 Offset: 0x1D62F84 VA: 0x1D62F84 Slot: 6
	public void set_Tile(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE654E0 Offset: 0xE654E0 VA: 0xE654E0
	// RVA: 0x1D62F8C Offset: 0x1D62F8C VA: 0x1D62F8C Slot: 7
	public float get_Offset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE654F0 Offset: 0xE654F0 VA: 0xE654F0
	// RVA: 0x1D62F94 Offset: 0x1D62F94 VA: 0x1D62F94 Slot: 8
	public void set_Offset(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65500 Offset: 0xE65500 VA: 0xE65500
	// RVA: 0x1D62F9C Offset: 0x1D62F9C VA: 0x1D62F9C Slot: 9
	public float get_Length() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65510 Offset: 0xE65510 VA: 0xE65510
	// RVA: 0x1D62FA4 Offset: 0x1D62FA4 VA: 0x1D62FA4 Slot: 10
	public void set_Length(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE65520 Offset: 0xE65520 VA: 0xE65520
	// RVA: 0x1D62FAC Offset: 0x1D62FAC VA: 0x1D62FAC
	public bool get_RecycleText() { }

	[CompilerGeneratedAttribute] // RVA: 0xE65530 Offset: 0xE65530 VA: 0xE65530
	// RVA: 0x1D62FB4 Offset: 0x1D62FB4 VA: 0x1D62FB4
	public void set_RecycleText(bool value) { }

	// RVA: 0x1D62FC0 Offset: 0x1D62FC0 VA: 0x1D62FC0
	public void .ctor() { }

	// RVA: 0x1D632C8 Offset: 0x1D632C8 VA: 0x1D632C8 Slot: 16
	public virtual List<BillboardText> get_CurrentTextObjects() { }

	// RVA: 0x1D632D0 Offset: 0x1D632D0 VA: 0x1D632D0 Slot: 17
	public virtual List<BillboardText> get_TextObjects() { }

	// RVA: 0x1D632D8 Offset: 0x1D632D8 VA: 0x1D632D8
	protected Vector2[] GetUvs(Rect rect) { }

	// RVA: 0x1D634CC Offset: 0x1D634CC VA: 0x1D634CC Slot: 18
	public virtual void Clear() { }

	// RVA: 0x1D632E0 Offset: 0x1D632E0 VA: 0x1D632E0
	protected Vector2[] GetUvs(Rect rect, ChartOrientation orientaion) { }

	// RVA: 0x1D636E4 Offset: 0x1D636E4 VA: 0x1D636E4
	private void DestoryBillboard(BillboardText t) { }

	// RVA: 0x1D6391C Offset: 0x1D6391C VA: 0x1D6391C
	public void DestoryRecycled() { }

	// RVA: 0x1D63A54 Offset: 0x1D63A54 VA: 0x1D63A54 Slot: 19
	public virtual BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontSharpness, string text, float x, float y, float z, float angle, object userData) { }

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);

	// RVA: -1 Offset: -1 Slot: 21
	public abstract void AddXYRect(Rect rect, int subMeshGroup, float depth);

	// RVA: -1 Offset: -1 Slot: 22
	public abstract void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

	// RVA: -1 Offset: -1 Slot: 23
	public abstract void AddYZRect(Rect rect, int subMeshGroup, float xPosition);
}

// Namespace: ChartAndGraph
