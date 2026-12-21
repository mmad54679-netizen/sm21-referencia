// namespace: UnityEngine.Networking.PlayerConnection
// kind: class
// source: dump.cs lines 278359-278438

public class PlayerConnection : ScriptableObject // TypeDefIndex: 4217
{
	// Fields
	internal static IPlayerEditorConnectionNative connectionNative; // 0x0
	[SerializeField] // RVA: 0xDB3C14 Offset: 0xDB3C14 VA: 0xDB3C14
	private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents; // 0x18
	[SerializeField] // RVA: 0xDB3C24 Offset: 0xDB3C24 VA: 0xDB3C24
	private List<int> m_connectedPlayers; // 0x20
	private bool m_IsInitilized; // 0x28
	private static PlayerConnection s_Instance; // 0x8

	// Properties
	public static PlayerConnection instance { get; }
	public bool isConnected { get; }

	// Methods

	// RVA: 0x24D9350 Offset: 0x24D9350 VA: 0x24D9350
	public static PlayerConnection get_instance() { }

	// RVA: 0x24D950C Offset: 0x24D950C VA: 0x24D950C
	public bool get_isConnected() { }

	// RVA: 0x24D945C Offset: 0x24D945C VA: 0x24D945C
	private static PlayerConnection CreateInstance() { }

	// RVA: 0x24D9684 Offset: 0x24D9684 VA: 0x24D9684
	public void OnEnable() { }

	// RVA: 0x24D95C0 Offset: 0x24D95C0 VA: 0x24D95C0
	private IPlayerEditorConnectionNative GetConnectionNativeApi() { }

	// RVA: 0x24D975C Offset: 0x24D975C VA: 0x24D975C Slot: 4
	public void Register(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x24D9ACC Offset: 0x24D9ACC VA: 0x24D9ACC Slot: 5
	public void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	// RVA: 0x24D9D9C Offset: 0x24D9D9C VA: 0x24D9D9C Slot: 6
	public void RegisterConnection(UnityAction<int> callback) { }

	// RVA: 0x24D9EE0 Offset: 0x24D9EE0 VA: 0x24D9EE0 Slot: 7
	public void RegisterDisconnection(UnityAction<int> callback) { }

	// RVA: 0x24D9F50 Offset: 0x24D9F50 VA: 0x24D9F50 Slot: 8
	public void UnregisterConnection(UnityAction<int> callback) { }

	// RVA: 0x24D9FC0 Offset: 0x24D9FC0 VA: 0x24D9FC0 Slot: 9
	public void UnregisterDisconnection(UnityAction<int> callback) { }

	// RVA: 0x24DA030 Offset: 0x24DA030 VA: 0x24DA030 Slot: 10
	public void Send(Guid messageId, byte[] data) { }

	// RVA: 0x24DA190 Offset: 0x24DA190 VA: 0x24DA190 Slot: 11
	public bool TrySend(Guid messageId, byte[] data) { }

	// RVA: 0x24DA2F0 Offset: 0x24DA2F0 VA: 0x24DA2F0
	public bool BlockUntilRecvMsg(Guid messageId, int timeout) { }

	// RVA: 0x24DA4FC Offset: 0x24DA4FC VA: 0x24DA4FC Slot: 12
	public void DisconnectAll() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBAA24 Offset: 0xDBAA24 VA: 0xDBAA24
	// RVA: 0x24DA5B0 Offset: 0x24DA5B0 VA: 0x24DA5B0
	private static void MessageCallbackInternal(IntPtr data, ulong size, ulong guid, string messageId) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBAA34 Offset: 0xDBAA34 VA: 0xDBAA34
	// RVA: 0x24DAA84 Offset: 0x24DAA84 VA: 0x24DAA84
	private static void ConnectedCallbackInternal(int playerId) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBAA44 Offset: 0xDBAA44 VA: 0xDBAA44
	// RVA: 0x24DAB14 Offset: 0x24DAB14 VA: 0x24DAB14
	private static void DisconnectedCallback(int playerId) { }

	// RVA: 0x24DABA4 Offset: 0x24DABA4 VA: 0x24DABA4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDB0FFC Offset: 0xDB0FFC VA: 0xDB0FFC
