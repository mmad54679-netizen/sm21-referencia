// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561841-561869

internal class EventManager // TypeDefIndex: 11212
{
	// Fields
	private readonly GameServices mServices; // 0x10

	// Methods

	// RVA: 0x1DD3FF4 Offset: 0x1DD3FF4 VA: 0x1DD3FF4
	internal void .ctor(GameServices services) { }

	// RVA: 0x1DD4064 Offset: 0x1DD4064 VA: 0x1DD4064
	internal void FetchAll(Types.DataSource source, Action<EventManager.FetchAllResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE633D8 Offset: 0xE633D8 VA: 0xE633D8
	// RVA: 0x1DD3EEC Offset: 0x1DD3EEC VA: 0x1DD3EEC
	internal static void InternalFetchAllCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD4184 Offset: 0x1DD4184 VA: 0x1DD4184
	internal void Fetch(Types.DataSource source, string eventId, Action<EventManager.FetchResponse> callback) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xE6343C Offset: 0xE6343C VA: 0xE6343C
	// RVA: 0x1DD3F70 Offset: 0x1DD3F70 VA: 0x1DD3F70
	internal static void InternalFetchCallback(IntPtr response, IntPtr data) { }

	// RVA: 0x1DD42B4 Offset: 0x1DD42B4 VA: 0x1DD42B4
	internal void Increment(string eventId, uint steps) { }
}

// Namespace: 
