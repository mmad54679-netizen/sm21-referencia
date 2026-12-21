// namespace: (global)
// kind: class
// source: dump.cs lines 434138-434223

public class TextController : MonoBehaviour // TypeDefIndex: 8127
{
	// Fields
	public Camera Camera; // 0x18
	private Canvas mCanvas; // 0x20
	private RectTransform mRect; // 0x28
	private List<BillboardText> mText; // 0x30
	public float PlaneDistance; // 0x38
	private Vector3[] mPlaneCorners; // 0x40
	private bool mInvalidated; // 0x48
	private AnyChart mPrivateParent; // 0x50
	private float mPrevScale; // 0x58
	private bool OwnsCanvas; // 0x5C
	private GameObject mAddCanvasUnder; // 0x60
	private float mInnerScale; // 0x68

	// Properties
	internal List<BillboardText> Text { get; }
	internal AnyChart mParent { get; set; }
	private Canvas SafeCanvas { get; }

	// Methods

	// RVA: 0x139FCE0 Offset: 0x139FCE0 VA: 0x139FCE0
	internal List<BillboardText> get_Text() { }

	// RVA: 0x139FCE8 Offset: 0x139FCE8 VA: 0x139FCE8
	internal void SetInnerScale(float scale) { }

	// RVA: 0x139FCF0 Offset: 0x139FCF0 VA: 0x139FCF0
	internal AnyChart get_mParent() { }

	// RVA: 0x139FCF8 Offset: 0x139FCF8 VA: 0x139FCF8
	internal void set_mParent(AnyChart value) { }

	// RVA: 0x139FEBC Offset: 0x139FEBC VA: 0x139FEBC
	private void Start() { }

	// RVA: 0x13A02B8 Offset: 0x13A02B8 VA: 0x13A02B8
	private void OnDestroy() { }

	// RVA: 0x13A032C Offset: 0x13A032C VA: 0x13A032C
	private void Canvas_willRenderCanvases() { }

	// RVA: 0x139FF38 Offset: 0x139FF38 VA: 0x139FF38
	private void EnsureCanvas() { }

	// RVA: 0x139FE98 Offset: 0x139FE98 VA: 0x139FE98
	private Canvas get_SafeCanvas() { }

	// RVA: 0x13A08D4 Offset: 0x13A08D4 VA: 0x13A08D4
	private void OnDestory() { }

	// RVA: 0x13A08D8 Offset: 0x13A08D8 VA: 0x13A08D8
	public void DestroyAll() { }

	// RVA: 0x13A0C38 Offset: 0x13A0C38 VA: 0x13A0C38
	public void AddText(BillboardText billboard) { }

	// RVA: 0x13A080C Offset: 0x13A080C VA: 0x13A080C
	private Camera EnsureCamera() { }

	// RVA: 0x13A12A8 Offset: 0x13A12A8 VA: 0x13A12A8
	private Camera AssignCamera(Camera camera) { }

	// RVA: 0x13A136C Offset: 0x13A136C VA: 0x13A136C
	private void Update() { }

	// RVA: 0x13A13B0 Offset: 0x13A13B0 VA: 0x13A13B0
	private Vector3 ProjectPointOnPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 point) { }

	// RVA: 0x13A14EC Offset: 0x13A14EC VA: 0x13A14EC
	private void CalculatePlane(Camera cam, RectTransform transform, out Vector3 center, out Vector3 normal) { }

	// RVA: 0x13A0330 Offset: 0x13A0330 VA: 0x13A0330
	public void ApplyTextPosition() { }

	// RVA: 0x13A1718 Offset: 0x13A1718 VA: 0x13A1718
	private void LateUpdate() { }

	// RVA: 0x13A171C Offset: 0x13A171C VA: 0x13A171C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE38E68 Offset: 0xE38E68 VA: 0xE38E68
