// namespace: (global)
// kind: class
// source: dump.cs lines 431038-431064

public class InteractionTrigger.Range // TypeDefIndex: 8020
{
	// Fields
	[HideInInspector] // RVA: 0xE329C8 Offset: 0xE329C8 VA: 0xE329C8
	[SerializeField] // RVA: 0xE329C8 Offset: 0xE329C8 VA: 0xE329C8
	public string name; // 0x10
	[HideInInspector] // RVA: 0xE32A00 Offset: 0xE32A00 VA: 0xE32A00
	[SerializeField] // RVA: 0xE32A00 Offset: 0xE32A00 VA: 0xE32A00
	public bool show; // 0x18
	[TooltipAttribute] // RVA: 0xE32A38 Offset: 0xE32A38 VA: 0xE32A38
	public InteractionTrigger.CharacterPosition characterPosition; // 0x20
	[TooltipAttribute] // RVA: 0xE32A70 Offset: 0xE32A70 VA: 0xE32A70
	public InteractionTrigger.CameraPosition cameraPosition; // 0x28
	[TooltipAttribute] // RVA: 0xE32AA8 Offset: 0xE32AA8 VA: 0xE32AA8
	public InteractionTrigger.Range.Interaction[] interactions; // 0x30

	// Methods

	// RVA: 0x1F3065C Offset: 0x1F3065C VA: 0x1F3065C
	public bool IsInRange(Transform character, Transform raycastFrom, RaycastHit raycastHit, Transform trigger, out float maxError) { }

	// RVA: 0x1F314B8 Offset: 0x1F314B8 VA: 0x1F314B8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
