// namespace: (global)
// kind: class
// source: dump.cs lines 553129-553146

public sealed class SQLiteConnection.TimeExecutionHandler : MulticastDelegate // TypeDefIndex: 10957
{
	// Methods

	// RVA: 0x1748870 Offset: 0x1748870 VA: 0x1748870
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1743368 Offset: 0x1743368 VA: 0x1743368 Slot: 12
	public virtual void Invoke(TimeSpan executionTime, TimeSpan totalExecutionTime) { }

	// RVA: 0x1748880 Offset: 0x1748880 VA: 0x1748880 Slot: 13
	public virtual IAsyncResult BeginInvoke(TimeSpan executionTime, TimeSpan totalExecutionTime, AsyncCallback callback, object object) { }

	// RVA: 0x1748920 Offset: 0x1748920 VA: 0x1748920 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
