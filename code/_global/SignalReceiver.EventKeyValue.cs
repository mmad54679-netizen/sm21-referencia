// namespace: (global)
// kind: class
// source: dump.cs lines 351418-351456

private class SignalReceiver.EventKeyValue // TypeDefIndex: 5995
{
	// Fields
	[SerializeField] // RVA: 0xE038D0 Offset: 0xE038D0 VA: 0xE038D0
	private List<SignalAsset> m_Signals; // 0x10
	[SerializeField] // RVA: 0xE038E0 Offset: 0xE038E0 VA: 0xE038E0
	[CustomSignalEventDrawer] // RVA: 0xE038E0 Offset: 0xE038E0 VA: 0xE038E0
	private List<UnityEvent> m_Events; // 0x18

	// Properties
	public List<SignalAsset> signals { get; }
	public List<UnityEvent> events { get; }

	// Methods

	// RVA: 0x1E516F4 Offset: 0x1E516F4 VA: 0x1E516F4
	public bool TryGetValue(SignalAsset key, out UnityEvent value) { }

	// RVA: 0x1E518D4 Offset: 0x1E518D4 VA: 0x1E518D4
	public void Append(SignalAsset key, UnityEvent value) { }

	// RVA: 0x1E51ED4 Offset: 0x1E51ED4 VA: 0x1E51ED4
	public void Remove(int idx) { }

	// RVA: 0x1E51A98 Offset: 0x1E51A98 VA: 0x1E51A98
	public void Remove(SignalAsset key) { }

	// RVA: 0x1E522AC Offset: 0x1E522AC VA: 0x1E522AC
	public List<SignalAsset> get_signals() { }

	// RVA: 0x1E522B4 Offset: 0x1E522B4 VA: 0x1E522B4
	public List<UnityEvent> get_events() { }

	// RVA: 0x1E52214 Offset: 0x1E52214 VA: 0x1E52214
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline
[ExtensionAttribute] // RVA: 0xE02690 Offset: 0xE02690 VA: 0xE02690
