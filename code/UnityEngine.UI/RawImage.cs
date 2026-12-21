// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300856-300904

public class RawImage : MaskableGraphic // TypeDefIndex: 4791
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xDEB274 Offset: 0xDEB274 VA: 0xDEB274
	[SerializeField] // RVA: 0xDEB274 Offset: 0xDEB274 VA: 0xDEB274
	private Texture m_Texture; // 0xC0
	[SerializeField] // RVA: 0xDEB2C0 Offset: 0xDEB2C0 VA: 0xDEB2C0
	private Rect m_UVRect; // 0xC8

	// Properties
	public override Texture mainTexture { get; }
	public Texture texture { get; set; }
	public Rect uvRect { get; set; }

	// Methods

	// RVA: 0x216651C Offset: 0x216651C VA: 0x216651C
	protected void .ctor() { }

	// RVA: 0x2166574 Offset: 0x2166574 VA: 0x2166574 Slot: 35
	public override Texture get_mainTexture() { }

	// RVA: 0x21666F4 Offset: 0x21666F4 VA: 0x21666F4
	public Texture get_texture() { }

	// RVA: 0x21666FC Offset: 0x21666FC VA: 0x21666FC
	public void set_texture(Texture value) { }

	// RVA: 0x21667B8 Offset: 0x21667B8 VA: 0x21667B8
	public Rect get_uvRect() { }

	// RVA: 0x21667C4 Offset: 0x21667C4 VA: 0x21667C4
	public void set_uvRect(Rect value) { }

	// RVA: 0x2166854 Offset: 0x2166854 VA: 0x2166854 Slot: 45
	public override void SetNativeSize() { }

	// RVA: 0x2166A18 Offset: 0x2166A18 VA: 0x2166A18 Slot: 44
	protected override void OnPopulateMesh(VertexHelper vh) { }

	// RVA: 0x2166E50 Offset: 0x2166E50 VA: 0x2166E50 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }
}

// Namespace: UnityEngine.UI
[AddComponentMenu] // RVA: 0xDE9528 Offset: 0xDE9528 VA: 0xDE9528
[ExecuteAlways] // RVA: 0xDE9528 Offset: 0xDE9528 VA: 0xDE9528
[DisallowMultipleComponent] // RVA: 0xDE9528 Offset: 0xDE9528 VA: 0xDE9528
[RequireComponent] // RVA: 0xDE9528 Offset: 0xDE9528 VA: 0xDE9528
