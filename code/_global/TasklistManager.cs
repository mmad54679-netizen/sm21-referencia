// namespace: (global)
// kind: class
// source: dump.cs lines 502976-503074

public class TasklistManager : MonoBehaviour // TypeDefIndex: 9758
{
	// Fields
	[SerializeField] // RVA: 0xE45908 Offset: 0xE45908 VA: 0xE45908
	public List<Animator> taskBalls; // 0x18
	public List<TasklistTask> Tasklist; // 0x20
	public GameObject Tasklistbar; // 0x28
	public int TaskObjectsOnBar; // 0x30
	private const int TASKLIST_CAP = 10;
	public static bool createdTask; // 0x0
	public DateTime ObjectiveReminderDate; // 0x38
	public static List<ClubObjectiveSubType> ObjectiveTypes; // 0x8

	// Methods

	// RVA: 0x1579D68 Offset: 0x1579D68 VA: 0x1579D68
	public void .ctor() { }

	// RVA: 0x1579DD8 Offset: 0x1579DD8 VA: 0x1579DD8
	public static void InitBar(GameObject bar) { }

	// RVA: 0x157A2F4 Offset: 0x157A2F4 VA: 0x157A2F4
	public static void CreateTask(TaskType type, bool removeOnClick, int screenID) { }

	// RVA: 0x157A4E4 Offset: 0x157A4E4 VA: 0x157A4E4
	public static void CreateTask(TaskType type, bool removeOnClick, int screenID, int optionalData) { }

	// RVA: 0x157A6E4 Offset: 0x157A6E4 VA: 0x157A6E4
	public static void RemoveTask(TaskType type) { }

	// RVA: 0x157AF68 Offset: 0x157AF68 VA: 0x157AF68
	public static void CheckForMessageID(int messageID) { }

	// RVA: 0x157B234 Offset: 0x157B234 VA: 0x157B234
	public static bool TypeHasInboxMessage(TaskType type) { }

	// RVA: 0x157B254 Offset: 0x157B254 VA: 0x157B254
	public static void DeleteAllTaskType(TaskType type) { }

	// RVA: 0x157B554 Offset: 0x157B554 VA: 0x157B554
	public static void RemoveTask(TaskType type, int OptionalData) { }

	// RVA: 0x157AC9C Offset: 0x157AC9C VA: 0x157AC9C
	private static void DeleteTask(GameObject TaskObj, TasklistTask task) { }

	// RVA: 0x1579F7C Offset: 0x1579F7C VA: 0x1579F7C
	public static void UpdateTasklistbar() { }

	// RVA: 0x157A108 Offset: 0x157A108 VA: 0x157A108
	public static void AnimateTasks() { }

	// RVA: 0x157BFE8 Offset: 0x157BFE8 VA: 0x157BFE8
	public static void CreateStartingTasks() { }

	// RVA: 0x157C070 Offset: 0x157C070 VA: 0x157C070
	public static bool CheckForNewTasks() { }

	// RVA: 0x157CAF8 Offset: 0x157CAF8 VA: 0x157CAF8
	public static bool CheckObjectives() { }

	// RVA: 0x157BB74 Offset: 0x157BB74 VA: 0x157BB74
	private static void DrawTask(TasklistTask task) { }

	// RVA: 0x1579E80 Offset: 0x1579E80 VA: 0x1579E80
	public static void ResetTasksAfterMatch() { }

	// RVA: 0x157A90C Offset: 0x157A90C VA: 0x157A90C
	private static GameObject GetCurTaskObj(string name) { }

	// RVA: 0x157D6A4 Offset: 0x157D6A4 VA: 0x157D6A4
	private static void ButtonClicked(GameObject TaskObj, TasklistTask task) { }

	// RVA: 0x157DEF8 Offset: 0x157DEF8 VA: 0x157DEF8
	private static bool IsFacilitiesScreen(int screenID) { }

	// RVA: 0x157DF24 Offset: 0x157DF24 VA: 0x157DF24
	private static void GoToFacility(FacilitySection.Type type) { }

	// RVA: 0x157B8BC Offset: 0x157B8BC VA: 0x157B8BC
	private static TasklistTask GetNextOfType(TaskType type) { }

	// RVA: 0x157D4D0 Offset: 0x157D4D0 VA: 0x157D4D0
	private static void IncreaseBlob(GameObject taskObj) { }

	// RVA: 0x157BA28 Offset: 0x157BA28 VA: 0x157BA28
	private static void DecreaseBlob(GameObject taskObj) { }

	// RVA: 0x157C9E8 Offset: 0x157C9E8 VA: 0x157C9E8
	public static bool ContainsType(TaskType type) { }

	// RVA: 0x157E0D4 Offset: 0x157E0D4 VA: 0x157E0D4
	public static bool ShouldShowTaskOnComplete(ClubObjectiveSubType subType) { }

	// RVA: 0x157E158 Offset: 0x157E158 VA: 0x157E158
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A308 Offset: 0xE3A308 VA: 0xE3A308
