// namespace: (global)
// kind: class
// source: dump.cs lines 575847-575864

public sealed class EventHandlingGraphic.GraphicEvent : MulticastDelegate // TypeDefIndex: 11631
{
	// Methods

	// RVA: 0x1D5BD34 Offset: 0x1D5BD34 VA: 0x1D5BD34
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1D6B898 Offset: 0x1D6B898 VA: 0x1D6B898 Slot: 12
	public virtual void Invoke(int index, int type, object data, Vector2 position) { }

	// RVA: 0x1D6BE08 Offset: 0x1D6BE08 VA: 0x1D6BE08 Slot: 13
	public virtual IAsyncResult BeginInvoke(int index, int type, object data, Vector2 position, AsyncCallback callback, object object) { }

	// RVA: 0x1D6BED4 Offset: 0x1D6BED4 VA: 0x1D6BED4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: ChartAndGraph
