// namespace: UnityEngine.Networking.PlayerConnection
// kind: class
// source: dump.cs lines 278487-278513

internal class PlayerEditorConnectionEvents // TypeDefIndex: 4221
{
	// Fields
	[SerializeField] // RVA: 0xDB3C34 Offset: 0xDB3C34 VA: 0xDB3C34
	public List<PlayerEditorConnectionEvents.MessageTypeSubscribers> messageTypeSubscribers; // 0x10
	[SerializeField] // RVA: 0xDB3C44 Offset: 0xDB3C44 VA: 0xDB3C44
	public PlayerEditorConnectionEvents.ConnectionChangeEvent connectionEvent; // 0x18
	[SerializeField] // RVA: 0xDB3C54 Offset: 0xDB3C54 VA: 0xDB3C54
	public PlayerEditorConnectionEvents.ConnectionChangeEvent disconnectionEvent; // 0x20

	// Methods

	// RVA: 0x24DA6C8 Offset: 0x24DA6C8 VA: 0x24DA6C8
	public void InvokeMessageIdSubscribers(Guid messageId, byte[] data, int playerId) { }

	// RVA: 0x24D9974 Offset: 0x24D9974 VA: 0x24D9974
	public UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId) { }

	// RVA: 0x24D9C60 Offset: 0x24D9C60 VA: 0x24D9C60
	public void UnregisterManagedCallback(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x24DAC30 Offset: 0x24DAC30 VA: 0x24DAC30
	public void .ctor() { }
}

// Namespace: 
[Serializable]
