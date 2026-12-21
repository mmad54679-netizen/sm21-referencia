// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 352415-352431

internal static class TimelineUndo // TypeDefIndex: 6039
{
	// Methods

	// RVA: 0x2B0DE94 Offset: 0x2B0DE94 VA: 0x2B0DE94
	public static void PushDestroyUndo(TimelineAsset timeline, Object thingToDirty, Object objectToDestroy, string operation) { }

	[ConditionalAttribute] // RVA: 0xE03E2C Offset: 0xE03E2C VA: 0xE03E2C
	// RVA: 0x2B0DF34 Offset: 0x2B0DF34 VA: 0x2B0DF34
	public static void PushUndo(Object thingToDirty, string operation) { }

	[ConditionalAttribute] // RVA: 0xE03E64 Offset: 0xE03E64 VA: 0xE03E64
	// RVA: 0x2B0DF38 Offset: 0x2B0DF38 VA: 0x2B0DF38
	public static void RegisterCreatedObjectUndo(Object thingCreated, string operation) { }
}

// Namespace: UnityEngine.Timeline
