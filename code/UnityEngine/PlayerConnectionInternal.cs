// namespace: UnityEngine
// kind: class
// source: dump.cs lines 271516-271580

internal class PlayerConnectionInternal : IPlayerEditorConnectionNative // TypeDefIndex: 3944
{
	// Methods

	// RVA: 0x24E0034 Offset: 0x24E0034 VA: 0x24E0034 Slot: 6
	private void UnityEngine.IPlayerEditorConnectionNative.SendMessage(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x24E01BC Offset: 0x24E01BC VA: 0x24E01BC Slot: 7
	private bool UnityEngine.IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x24E0348 Offset: 0x24E0348 VA: 0x24E0348 Slot: 8
	private void UnityEngine.IPlayerEditorConnectionNative.Poll() { }

	// RVA: 0x24E03B0 Offset: 0x24E03B0 VA: 0x24E03B0 Slot: 9
	private void UnityEngine.IPlayerEditorConnectionNative.RegisterInternal(Guid messageId) { }

	// RVA: 0x24E047C Offset: 0x24E047C VA: 0x24E047C Slot: 10
	private void UnityEngine.IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId) { }

	// RVA: 0x24E0548 Offset: 0x24E0548 VA: 0x24E0548 Slot: 4
	private void UnityEngine.IPlayerEditorConnectionNative.Initialize() { }

	// RVA: 0x24E05B0 Offset: 0x24E05B0 VA: 0x24E05B0 Slot: 11
	private bool UnityEngine.IPlayerEditorConnectionNative.IsConnected() { }

	// RVA: 0x24E0618 Offset: 0x24E0618 VA: 0x24E0618 Slot: 5
	private void UnityEngine.IPlayerEditorConnectionNative.DisconnectAll() { }

	[FreeFunctionAttribute] // RVA: 0xDB8238 Offset: 0xDB8238 VA: 0xDB8238
	// RVA: 0x24E05E4 Offset: 0x24E05E4 VA: 0x24E05E4
	private static bool IsConnected() { }

	[FreeFunctionAttribute] // RVA: 0xDB8270 Offset: 0xDB8270 VA: 0xDB8270
	// RVA: 0x24E057C Offset: 0x24E057C VA: 0x24E057C
	private static void Initialize() { }

	[FreeFunctionAttribute] // RVA: 0xDB82A8 Offset: 0xDB82A8 VA: 0xDB82A8
	// RVA: 0x24E043C Offset: 0x24E043C VA: 0x24E043C
	private static void RegisterInternal(string messageId) { }

	[FreeFunctionAttribute] // RVA: 0xDB82E0 Offset: 0xDB82E0 VA: 0xDB82E0
	// RVA: 0x24E0508 Offset: 0x24E0508 VA: 0x24E0508
	private static void UnregisterInternal(string messageId) { }

	[FreeFunctionAttribute] // RVA: 0xDB8318 Offset: 0xDB8318 VA: 0xDB8318
	// RVA: 0x24E0164 Offset: 0x24E0164 VA: 0x24E0164
	private static void SendMessage(string messageId, byte[] data, int playerId) { }

	[FreeFunctionAttribute] // RVA: 0xDB8350 Offset: 0xDB8350 VA: 0xDB8350
	// RVA: 0x24E02F0 Offset: 0x24E02F0 VA: 0x24E02F0
	private static bool TrySendMessage(string messageId, byte[] data, int playerId) { }

	[FreeFunctionAttribute] // RVA: 0xDB8388 Offset: 0xDB8388 VA: 0xDB8388
	// RVA: 0x24E037C Offset: 0x24E037C VA: 0x24E037C
	private static void PollInternal() { }

	[FreeFunctionAttribute] // RVA: 0xDB83C0 Offset: 0xDB83C0 VA: 0xDB83C0
	// RVA: 0x24E064C Offset: 0x24E064C VA: 0x24E064C
	private static void DisconnectAll() { }

	// RVA: 0x24D9754 Offset: 0x24D9754 VA: 0x24D9754
	public void .ctor() { }
}

// Namespace: UnityEngine
