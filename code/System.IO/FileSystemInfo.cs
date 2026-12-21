// namespace: System.IO
// kind: class
// source: dump.cs lines 66686-66734

public abstract class FileSystemInfo : MarshalByRefObject, ISerializable // TypeDefIndex: 630
{
	// Fields
	internal MonoIOStat _data; // 0x18
	internal int _dataInitialised; // 0x40
	protected string FullPath; // 0x48
	protected string OriginalPath; // 0x50
	private string _displayPath; // 0x58

	// Properties
	public virtual string FullName { get; }
	public abstract string Name { get; }
	public abstract bool Exists { get; }
	internal string DisplayPath { get; set; }

	// Methods

	// RVA: 0x1F902F8 Offset: 0x1F902F8 VA: 0x1F902F8
	protected void .ctor() { }

	// RVA: 0x1F90358 Offset: 0x1F90358 VA: 0x1F90358
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1F904DC Offset: 0x1F904DC VA: 0x1F904DC Slot: 7
	public virtual string get_FullName() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string get_Name();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract bool get_Exists();

	// RVA: 0x1F904E4 Offset: 0x1F904E4 VA: 0x1F904E4
	public void Refresh() { }

	[ComVisibleAttribute] // RVA: 0xD99850 Offset: 0xD99850 VA: 0xD99850
	// RVA: 0x1F9051C Offset: 0x1F9051C VA: 0x1F9051C Slot: 10
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1F90600 Offset: 0x1F90600 VA: 0x1F90600
	internal string get_DisplayPath() { }

	// RVA: 0x1F90608 Offset: 0x1F90608 VA: 0x1F90608
	internal void set_DisplayPath(string value) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FE20 Offset: 0xD8FE20 VA: 0xD8FE20
[Serializable]
