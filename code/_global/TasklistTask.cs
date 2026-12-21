// namespace: (global)
// kind: class
// source: dump.cs lines 465925-465957

public class TasklistTask // TypeDefIndex: 9004
{
	// Fields
	public TaskType Type; // 0x10
	public int ScreenID; // 0x14
	public DateTime StartDate; // 0x18
	public DateTime DeleteDate; // 0x20
	public bool HasDrawn; // 0x28
	public bool RemoveOnClick; // 0x29
	public int OptionalData; // 0x2C

	// Methods

	// RVA: 0x157E3FC Offset: 0x157E3FC VA: 0x157E3FC
	public void .ctor() { }

	// RVA: 0x157A42C Offset: 0x157A42C VA: 0x157A42C
	public void .ctor(TaskType type, int screenID, bool removeOnClick) { }

	// RVA: 0x157A624 Offset: 0x157A624 VA: 0x157A624
	public void .ctor(TaskType type, int screenID, bool removeOnClick, int optionalData) { }

	// RVA: 0x157E40C Offset: 0x157E40C VA: 0x157E40C
	public int GetDeleteTime(TaskType type) { }

	// RVA: 0x157CDD4 Offset: 0x157CDD4 VA: 0x157CDD4
	public string GetImagePath(TaskType type) { }

	// RVA: 0x157CF5C Offset: 0x157CF5C VA: 0x157CF5C
	public string GetTaskLabelString(TaskType type) { }
}

// Namespace: 
