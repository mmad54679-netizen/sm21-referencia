// namespace: (global)
// kind: class
// source: dump.cs lines 553111-553128

public sealed class SQLiteConnection.TraceHandler : MulticastDelegate // TypeDefIndex: 10956
{
	// Methods

	// RVA: 0x174892C Offset: 0x174892C VA: 0x174892C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1742E7C Offset: 0x1742E7C VA: 0x1742E7C Slot: 12
	public virtual void Invoke(string message) { }

	// RVA: 0x174893C Offset: 0x174893C VA: 0x174893C Slot: 13
	public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object) { }

	// RVA: 0x1748960 Offset: 0x1748960 VA: 0x1748960 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
