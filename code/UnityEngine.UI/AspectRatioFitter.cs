// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 299374-299441

public class AspectRatioFitter : UIBehaviour, ILayoutSelfController, ILayoutController // TypeDefIndex: 4755
{
	// Fields
	[SerializeField] // RVA: 0xDEAC8C Offset: 0xDEAC8C VA: 0xDEAC8C
	private AspectRatioFitter.AspectMode m_AspectMode; // 0x18
	[SerializeField] // RVA: 0xDEAC9C Offset: 0xDEAC9C VA: 0xDEAC9C
	private float m_AspectRatio; // 0x1C
	private RectTransform m_Rect; // 0x20
	private bool m_DelayedSetDirty; // 0x28
	private DrivenRectTransformTracker m_Tracker; // 0x29

	// Properties
	public AspectRatioFitter.AspectMode aspectMode { get; set; }
	public float aspectRatio { get; set; }
	private RectTransform rectTransform { get; }

	// Methods

	// RVA: 0x1A688E0 Offset: 0x1A688E0 VA: 0x1A688E0
	public AspectRatioFitter.AspectMode get_aspectMode() { }

	// RVA: 0x1A688E8 Offset: 0x1A688E8 VA: 0x1A688E8
	public void set_aspectMode(AspectRatioFitter.AspectMode value) { }

	// RVA: 0x1A68968 Offset: 0x1A68968 VA: 0x1A68968
	public float get_aspectRatio() { }

	// RVA: 0x1A68970 Offset: 0x1A68970 VA: 0x1A68970
	public void set_aspectRatio(float value) { }

	// RVA: 0x1A689EC Offset: 0x1A689EC VA: 0x1A689EC
	private RectTransform get_rectTransform() { }

	// RVA: 0x1A68A84 Offset: 0x1A68A84 VA: 0x1A68A84
	protected void .ctor() { }

	// RVA: 0x1A68A94 Offset: 0x1A68A94 VA: 0x1A68A94 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A68A98 Offset: 0x1A68A98 VA: 0x1A68A98 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A68B1C Offset: 0x1A68B1C VA: 0x1A68B1C Slot: 19
	protected virtual void Update() { }

	// RVA: 0x1A68B30 Offset: 0x1A68B30 VA: 0x1A68B30 Slot: 10
	protected override void OnRectTransformDimensionsChange() { }

	// RVA: 0x1A68B34 Offset: 0x1A68B34 VA: 0x1A68B34
	private void UpdateRect() { }

	// RVA: 0x1A68EEC Offset: 0x1A68EEC VA: 0x1A68EEC
	private float GetSizeDeltaToProduceSize(float size, int axis) { }

	// RVA: 0x1A68DE4 Offset: 0x1A68DE4 VA: 0x1A68DE4
	private Vector2 GetParentSize() { }

	// RVA: 0x1A68FA0 Offset: 0x1A68FA0 VA: 0x1A68FA0 Slot: 20
	public virtual void SetLayoutHorizontal() { }

	// RVA: 0x1A68FA4 Offset: 0x1A68FA4 VA: 0x1A68FA4 Slot: 21
	public virtual void SetLayoutVertical() { }

	// RVA: 0x1A68964 Offset: 0x1A68964 VA: 0x1A68964
	protected void SetDirty() { }
}

// Namespace: 
