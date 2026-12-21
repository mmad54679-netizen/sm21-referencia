// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 303116-303150

public abstract class BaseMeshEffect : UIBehaviour, IMeshModifier // TypeDefIndex: 4830
{
	// Fields
	private Graphic m_Graphic; // 0x18

	// Properties
	protected Graphic graphic { get; }

	// Methods

	// RVA: 0x1A68FA8 Offset: 0x1A68FA8 VA: 0x1A68FA8
	protected Graphic get_graphic() { }

	// RVA: 0x1A69040 Offset: 0x1A69040 VA: 0x1A69040 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A690EC Offset: 0x1A690EC VA: 0x1A690EC Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A69198 Offset: 0x1A69198 VA: 0x1A69198 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x1A69244 Offset: 0x1A69244 VA: 0x1A69244 Slot: 19
	public virtual void ModifyMesh(Mesh mesh) { }

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void ModifyMesh(VertexHelper vh);

	// RVA: 0x1A69380 Offset: 0x1A69380 VA: 0x1A69380
	protected void .ctor() { }
}

// Namespace: UnityEngine.UI
[EditorBrowsableAttribute] // RVA: 0xDE999C Offset: 0xDE999C VA: 0xDE999C
[ObsoleteAttribute] // RVA: 0xDE999C Offset: 0xDE999C VA: 0xDE999C
