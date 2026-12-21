// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 558623-558644

internal class NativeEventClient : IEventsClient // TypeDefIndex: 11090
{
	// Fields
	private readonly EventManager mEventManager; // 0x10

	// Methods

	// RVA: 0x220E5C8 Offset: 0x220E5C8 VA: 0x220E5C8
	internal void .ctor(EventManager manager) { }

	// RVA: 0x22120E8 Offset: 0x22120E8 VA: 0x22120E8 Slot: 4
	public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback) { }

	// RVA: 0x22121F4 Offset: 0x22121F4 VA: 0x22121F4 Slot: 5
	public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback) { }

	// RVA: 0x221230C Offset: 0x221230C VA: 0x221230C Slot: 6
	public void IncrementEvent(string eventId, uint stepsToIncrement) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CD58 Offset: 0xE3CD58 VA: 0xE3CD58
