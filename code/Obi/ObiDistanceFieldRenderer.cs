// namespace: Obi
// kind: class
// source: dump.cs lines 411449-411497

public class ObiDistanceFieldRenderer : MonoBehaviour // TypeDefIndex: 7606
{
	// Fields
	public ObiDistanceFieldRenderer.Axis axis; // 0x18
	[RangeAttribute] // RVA: 0xE277F0 Offset: 0xE277F0 VA: 0xE277F0
	public float slice; // 0x1C
	public float maxDistance; // 0x20
	private ObiCollider unityCollider; // 0x28
	private Material material; // 0x30
	private Mesh planeMesh; // 0x38
	private Texture2D cutawayTexture; // 0x40
	private float sampleSize; // 0x48
	private int sampleCount; // 0x4C
	private Color boundsColor; // 0x50

	// Methods

	// RVA: 0x1998F98 Offset: 0x1998F98 VA: 0x1998F98
	public void Awake() { }

	// RVA: 0x1998FF0 Offset: 0x1998FF0 VA: 0x1998FF0
	public void OnEnable() { }

	// RVA: 0x199909C Offset: 0x199909C VA: 0x199909C
	public void OnDisable() { }

	// RVA: 0x19990A0 Offset: 0x19990A0 VA: 0x19990A0
	private void Cleanup() { }

	// RVA: 0x1999124 Offset: 0x1999124 VA: 0x1999124
	private void ResizeTexture() { }

	// RVA: 0x1999224 Offset: 0x1999224 VA: 0x1999224
	private void CreatePlaneMesh(ObiDistanceField field) { }

	// RVA: 0x19996A8 Offset: 0x19996A8 VA: 0x19996A8
	private void RefreshCutawayTexture(ObiDistanceField field) { }

	// RVA: 0x1999A7C Offset: 0x1999A7C VA: 0x1999A7C
	private void DrawCutawayPlane(ObiDistanceField field, Matrix4x4 matrix) { }

	// RVA: 0x1999E88 Offset: 0x1999E88 VA: 0x1999E88
	public void OnDrawGizmos() { }

	// RVA: 0x199A088 Offset: 0x199A088 VA: 0x199A088
	public void .ctor() { }
}

// Namespace: 
