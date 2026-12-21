// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 579293-579340

internal interface IChartMesh // TypeDefIndex: 11697
{
	// Properties
	public abstract List<BillboardText> TextObjects { get; }
	public abstract float Tile { get; set; }
	public abstract float Offset { get; set; }
	public abstract float Length { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract List<BillboardText> get_TextObjects();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract float get_Tile();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void set_Tile(float value);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract float get_Offset();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void set_Offset(float value);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract float get_Length();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void set_Length(float value);

	// RVA: -1 Offset: -1 Slot: 7
	public abstract BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract void AddYZRect(Rect rect, int subMeshGroup, float xPosition);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract void AddXYRect(Rect rect, int subMeshGroup, float depth);

	// RVA: -1 Offset: -1 Slot: 11
	public abstract void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);
}

// Namespace: ChartAndGraph
