// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360294-360358

public class CinemachineTriggerAction : MonoBehaviour // TypeDefIndex: 6262
{
	// Fields
	[HeaderAttribute] // RVA: 0xE0B134 Offset: 0xE0B134 VA: 0xE0B134
	[TooltipAttribute] // RVA: 0xE0B134 Offset: 0xE0B134 VA: 0xE0B134
	public LayerMask m_LayerMask; // 0x18
	[TagFieldAttribute] // RVA: 0xE0B194 Offset: 0xE0B194 VA: 0xE0B194
	[TooltipAttribute] // RVA: 0xE0B194 Offset: 0xE0B194 VA: 0xE0B194
	public string m_WithTag; // 0x20
	[TagFieldAttribute] // RVA: 0xE0B1E0 Offset: 0xE0B1E0 VA: 0xE0B1E0
	[TooltipAttribute] // RVA: 0xE0B1E0 Offset: 0xE0B1E0 VA: 0xE0B1E0
	public string m_WithoutTag; // 0x28
	[NoSaveDuringPlayAttribute] // RVA: 0xE0B22C Offset: 0xE0B22C VA: 0xE0B22C
	[TooltipAttribute] // RVA: 0xE0B22C Offset: 0xE0B22C VA: 0xE0B22C
	public int m_SkipFirst; // 0x30
	[TooltipAttribute] // RVA: 0xE0B278 Offset: 0xE0B278 VA: 0xE0B278
	public bool m_Repeating; // 0x34
	public CinemachineTriggerAction.ActionSettings m_OnObjectEnter; // 0x38
	public CinemachineTriggerAction.ActionSettings m_OnObjectExit; // 0x60
	private HashSet<GameObject> m_ActiveTriggerObjects; // 0x88

	// Methods

	// RVA: 0x27ED278 Offset: 0x27ED278 VA: 0x27ED278
	private bool Filter(GameObject other) { }

	// RVA: 0x27ED330 Offset: 0x27ED330 VA: 0x27ED330
	private void InternalDoTriggerEnter(GameObject other) { }

	// RVA: 0x27ED8EC Offset: 0x27ED8EC VA: 0x27ED8EC
	private void InternalDoTriggerExit(GameObject other) { }

	// RVA: 0x27ED99C Offset: 0x27ED99C VA: 0x27ED99C
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x27ED9D4 Offset: 0x27ED9D4 VA: 0x27ED9D4
	private void OnTriggerExit(Collider other) { }

	// RVA: 0x27EDA0C Offset: 0x27EDA0C VA: 0x27EDA0C
	private void OnCollisionEnter(Collision other) { }

	// RVA: 0x27EDA44 Offset: 0x27EDA44 VA: 0x27EDA44
	private void OnCollisionExit(Collision other) { }

	// RVA: 0x27EDA7C Offset: 0x27EDA7C VA: 0x27EDA7C
	private void OnTriggerEnter2D(Collider2D other) { }

	// RVA: 0x27EDAB4 Offset: 0x27EDAB4 VA: 0x27EDAB4
	private void OnTriggerExit2D(Collider2D other) { }

	// RVA: 0x27EDAEC Offset: 0x27EDAEC VA: 0x27EDAEC
	private void OnCollisionEnter2D(Collision2D other) { }

	// RVA: 0x27EDB24 Offset: 0x27EDB24 VA: 0x27EDB24
	private void OnCollisionExit2D(Collision2D other) { }

	// RVA: 0x27EDB5C Offset: 0x27EDB5C VA: 0x27EDB5C
	private void OnEnable() { }

	// RVA: 0x27EDB60 Offset: 0x27EDB60 VA: 0x27EDB60
	public void .ctor() { }
}

// Namespace: 
[Serializable]
