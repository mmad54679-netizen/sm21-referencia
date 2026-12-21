// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351365-351417

public class SignalReceiver : MonoBehaviour, INotificationReceiver // TypeDefIndex: 5994
{
	// Fields
	[SerializeField] // RVA: 0xE03784 Offset: 0xE03784 VA: 0xE03784
	private SignalReceiver.EventKeyValue m_Events; // 0x18

	// Methods

	// RVA: 0x1E515D0 Offset: 0x1E515D0 VA: 0x1E515D0 Slot: 4
	public void OnNotify(Playable origin, INotification notification, object context) { }

	// RVA: 0x1E517AC Offset: 0x1E517AC VA: 0x1E517AC
	public void AddReaction(SignalAsset asset, UnityEvent reaction) { }

	// RVA: 0x1E5195C Offset: 0x1E5195C VA: 0x1E5195C
	public int AddEmptyReaction(UnityEvent reaction) { }

	// RVA: 0x1E519D8 Offset: 0x1E519D8 VA: 0x1E519D8
	public void Remove(SignalAsset asset) { }

	// RVA: 0x1E51B54 Offset: 0x1E51B54 VA: 0x1E51B54
	public IEnumerable<SignalAsset> GetRegisteredSignals() { }

	// RVA: 0x1E51B70 Offset: 0x1E51B70 VA: 0x1E51B70
	public UnityEvent GetReaction(SignalAsset key) { }

	// RVA: 0x1E51BAC Offset: 0x1E51BAC VA: 0x1E51BAC
	public int Count() { }

	// RVA: 0x1E51C04 Offset: 0x1E51C04 VA: 0x1E51C04
	public void ChangeSignalAtIndex(int idx, SignalAsset newKey) { }

	// RVA: 0x1E51E2C Offset: 0x1E51E2C VA: 0x1E51E2C
	public void RemoveAtIndex(int idx) { }

	// RVA: 0x1E51F70 Offset: 0x1E51F70 VA: 0x1E51F70
	public void ChangeReactionAtIndex(int idx, UnityEvent reaction) { }

	// RVA: 0x1E5202C Offset: 0x1E5202C VA: 0x1E5202C
	public UnityEvent GetReactionAtIndex(int idx) { }

	// RVA: 0x1E520EC Offset: 0x1E520EC VA: 0x1E520EC
	public SignalAsset GetSignalAssetAtIndex(int idx) { }

	// RVA: 0x1E521AC Offset: 0x1E521AC VA: 0x1E521AC
	private void OnEnable() { }

	// RVA: 0x1E521B0 Offset: 0x1E521B0 VA: 0x1E521B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
