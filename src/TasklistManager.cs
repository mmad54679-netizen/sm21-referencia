using System;
using System.Collections.Generic;
using UnityEngine;

public class TasklistManager : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass17_0
	{
		public GameObject TaskObj;

		public _003C_003Ec__DisplayClass17_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass17_1
	{
		public TasklistTask nextTaskOfType;

		public _003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass17_1()
		{
			throw null;
		}

		internal void _003CDeleteTask_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public int i;

		public _003C_003Ec__DisplayClass22_0()
		{
			throw null;
		}

		internal bool _003CCheckObjectives_003Eb__0(ClubObjectivesData x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public GameObject CurTaskObj;

		public TasklistTask task;

		public _003C_003Ec__DisplayClass23_0()
		{
			throw null;
		}

		internal void _003CDrawTask_003Eb__0()
		{
			throw null;
		}
	}

	public List<Animator> taskBalls;

	public List<TasklistTask> Tasklist;

	public GameObject Tasklistbar;

	public int TaskObjectsOnBar;

	private const int TASKLIST_CAP = 10;

	public static bool createdTask;

	public DateTime ObjectiveReminderDate;

	public static List<ClubObjectiveSubType> ObjectiveTypes;

	public TasklistManager()
	{
		throw null;
	}

	public static void InitBar(GameObject bar)
	{
		throw null;
	}

	public static void CreateTask(TaskType type, bool removeOnClick, int screenID)
	{
		throw null;
	}

	public static void CreateTask(TaskType type, bool removeOnClick, int screenID, int optionalData)
	{
		throw null;
	}

	public static void RemoveTask(TaskType type)
	{
		throw null;
	}

	public static void CheckForMessageID(int messageID)
	{
		throw null;
	}

	public static bool TypeHasInboxMessage(TaskType type)
	{
		throw null;
	}

	public static void DeleteAllTaskType(TaskType type)
	{
		throw null;
	}

	public static void RemoveTask(TaskType type, int OptionalData)
	{
		throw null;
	}

	private static void DeleteTask(GameObject TaskObj, TasklistTask task)
	{
		throw null;
	}

	public static void UpdateTasklistbar()
	{
		throw null;
	}

	public static void AnimateTasks()
	{
		throw null;
	}

	public static void CreateStartingTasks()
	{
		throw null;
	}

	public static bool CheckForNewTasks()
	{
		throw null;
	}

	public static bool CheckObjectives()
	{
		throw null;
	}

	private static void DrawTask(TasklistTask task)
	{
		throw null;
	}

	public static void ResetTasksAfterMatch()
	{
		throw null;
	}

	private static GameObject GetCurTaskObj(string name)
	{
		throw null;
	}

	private static void ButtonClicked(GameObject TaskObj, TasklistTask task)
	{
		throw null;
	}

	private static bool IsFacilitiesScreen(int screenID)
	{
		throw null;
	}

	private static void GoToFacility(FacilitySection.Type type)
	{
		throw null;
	}

	private static TasklistTask GetNextOfType(TaskType type)
	{
		throw null;
	}

	private static void IncreaseBlob(GameObject taskObj)
	{
		throw null;
	}

	private static void DecreaseBlob(GameObject taskObj)
	{
		throw null;
	}

	public static bool ContainsType(TaskType type)
	{
		throw null;
	}

	public static bool ShouldShowTaskOnComplete(ClubObjectiveSubType subType)
	{
		throw null;
	}

	static TasklistManager()
	{
		throw null;
	}
}
