// namespace: (global)
// kind: class
// source: dump.cs lines 454622-454668

public class cUpdater // TypeDefIndex: 8747
{
	// Fields
	private List<cEvent> events; // 0x10
	private List<cEvent> oldEvents; // 0x18
	public static cMatch match; // 0x0

	// Methods

	// RVA: 0x22A3FC0 Offset: 0x22A3FC0 VA: 0x22A3FC0
	private int _add(cEvent ev) { }

	// RVA: 0x22A4104 Offset: 0x22A4104 VA: 0x22A4104
	public int add(float time, cEvent.Type type) { }

	// RVA: 0x22A4188 Offset: 0x22A4188 VA: 0x22A4188
	public int add(float time, cEvent.Type type, cPerson person, eventStates state = 0) { }

	// RVA: 0x22A4224 Offset: 0x22A4224 VA: 0x22A4224
	public bool chopEarliest(float time) { }

	// RVA: 0x22A4314 Offset: 0x22A4314 VA: 0x22A4314
	public int rollback(float time) { }

	// RVA: 0x22A45D0 Offset: 0x22A45D0 VA: 0x22A45D0
	public bool chopLatest(float time) { }

	// RVA: 0x22A469C Offset: 0x22A469C VA: 0x22A469C
	public bool removeType(cEvent.Type type, cPerson person) { }

	// RVA: 0x22A4848 Offset: 0x22A4848 VA: 0x22A4848
	public float nextEventTime() { }

	// RVA: 0x22A48C0 Offset: 0x22A48C0 VA: 0x22A48C0
	public bool update(float time) { }

	// RVA: 0x22A49E8 Offset: 0x22A49E8 VA: 0x22A49E8
	public cEvent.Type updateOne(float time) { }

	// RVA: 0x22A4B04 Offset: 0x22A4B04 VA: 0x22A4B04
	public void .ctor() { }

	// RVA: 0x22A4B94 Offset: 0x22A4B94 VA: 0x22A4B94
	private static void .cctor() { }
}

// Namespace: 
