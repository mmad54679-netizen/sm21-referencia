// namespace: (global)
// kind: class
// source: dump.cs lines 340442-340459

internal sealed class LogUtil.LogMessageDelegate : MulticastDelegate // TypeDefIndex: 5705
{
	// Methods

	// RVA: 0x2828CB0 Offset: 0x2828CB0 VA: 0x2828CB0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2828E00 Offset: 0x2828E00 VA: 0x2828E00 Slot: 12
	public virtual void Invoke(LogLevel log_level, string message) { }

	// RVA: 0x2829090 Offset: 0x2829090 VA: 0x2829090 Slot: 13
	public virtual IAsyncResult BeginInvoke(LogLevel log_level, string message, AsyncCallback callback, object object) { }

	// RVA: 0x2829128 Offset: 0x2829128 VA: 0x2829128 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Firebase
