// namespace: System.IO
// kind: class
// source: dump.cs lines 67735-67779

public abstract class TextReader : MarshalByRefObject, IDisposable // TypeDefIndex: 648
{
	// Fields
	private static Func<object, string> _ReadLineDelegate; // 0x0
	private static Func<object, int> _ReadDelegate; // 0x8
	public static readonly TextReader Null; // 0x10

	// Methods

	// RVA: 0x1F9BD18 Offset: 0x1F9BD18 VA: 0x1F9BD18
	protected void .ctor() { }

	// RVA: 0x1F9F3B4 Offset: 0x1F9F3B4 VA: 0x1F9F3B4 Slot: 7
	public virtual void Close() { }

	// RVA: 0x1F9F430 Offset: 0x1F9F430 VA: 0x1F9F430 Slot: 6
	public void Dispose() { }

	// RVA: 0x1F9C554 Offset: 0x1F9C554 VA: 0x1F9C554 Slot: 8
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1F9F4AC Offset: 0x1F9F4AC VA: 0x1F9F4AC Slot: 9
	public virtual int Peek() { }

	// RVA: 0x1F9F4B4 Offset: 0x1F9F4B4 VA: 0x1F9F4B4 Slot: 10
	public virtual int Read() { }

	// RVA: 0x1F9F4BC Offset: 0x1F9F4BC VA: 0x1F9F4BC Slot: 11
	public virtual int Read([In] [Out] char[] buffer, int index, int count) { }

	// RVA: 0x1F9F6C0 Offset: 0x1F9F6C0 VA: 0x1F9F6C0 Slot: 12
	public virtual string ReadToEnd() { }

	// RVA: 0x1F9F7B8 Offset: 0x1F9F7B8 VA: 0x1F9F7B8 Slot: 13
	public virtual string ReadLine() { }

	// RVA: 0x1F9F8BC Offset: 0x1F9F8BC VA: 0x1F9F8BC
	public static TextReader Synchronized(TextReader reader) { }

	// RVA: 0x1F9F9E8 Offset: 0x1F9F9E8 VA: 0x1F9F9E8
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
