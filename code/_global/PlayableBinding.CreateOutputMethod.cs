// namespace: (global)
// kind: class
// source: dump.cs lines 281698-281715

internal sealed class PlayableBinding.CreateOutputMethod : MulticastDelegate // TypeDefIndex: 4326
{
	// Methods

	// RVA: 0x24DD1AC Offset: 0x24DD1AC VA: 0x24DD1AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x24DCE1C Offset: 0x24DCE1C VA: 0x24DCE1C Slot: 12
	public virtual PlayableOutput Invoke(PlayableGraph graph, string name) { }

	// RVA: 0x24DD1BC Offset: 0x24DD1BC VA: 0x24DD1BC Slot: 13
	public virtual IAsyncResult BeginInvoke(PlayableGraph graph, string name, AsyncCallback callback, object object) { }

	// RVA: 0x24DD254 Offset: 0x24DD254 VA: 0x24DD254 Slot: 14
	public virtual PlayableOutput EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngine.Playables
