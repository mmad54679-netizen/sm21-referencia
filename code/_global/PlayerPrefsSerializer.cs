// namespace: (global)
// kind: class
// source: dump.cs lines 546573-546600

public abstract class PlayerPrefsSerializer // TypeDefIndex: 10803
{
	// Fields
	private static BinaryFormatter bf; // 0x0

	// Methods

	// RVA: 0x10D44E8 Offset: 0x10D44E8 VA: 0x10D44E8
	public static void Save(string prefKey, object serializableObject) { }

	// RVA: -1 Offset: -1
	public static T Load<T>(string prefKey) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175BA80 Offset: 0x175BA80 VA: 0x175BA80
	|-PlayerPrefsSerializer.Load<DataPackStateSave>
	|-PlayerPrefsSerializer.Load<Dictionary<short, PromoAdvertInteraction>>
	|-PlayerPrefsSerializer.Load<object>
	*/

	// RVA: 0x10D469C Offset: 0x10D469C VA: 0x10D469C
	protected void .ctor() { }

	// RVA: 0x10D46A4 Offset: 0x10D46A4 VA: 0x10D46A4
	private static void .cctor() { }
}

// Namespace: 
