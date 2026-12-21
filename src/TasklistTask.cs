using System;

public class TasklistTask
{
	public TaskType Type;

	public int ScreenID;

	public DateTime StartDate;

	public DateTime DeleteDate;

	public bool HasDrawn;

	public bool RemoveOnClick;

	public int OptionalData;

	public TasklistTask()
	{
		throw null;
	}

	public TasklistTask(TaskType type, int screenID, bool removeOnClick)
	{
		throw null;
	}

	public TasklistTask(TaskType type, int screenID, bool removeOnClick, int optionalData)
	{
		throw null;
	}

	public int GetDeleteTime(TaskType type)
	{
		throw null;
	}

	public string GetImagePath(TaskType type)
	{
		throw null;
	}

	public string GetTaskLabelString(TaskType type)
	{
		throw null;
	}
}
