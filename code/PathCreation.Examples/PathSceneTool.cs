// namespace: PathCreation.Examples
// kind: class
// source: dump.cs lines 433151-433188

public abstract class PathSceneTool : MonoBehaviour // TypeDefIndex: 8081
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE3082C Offset: 0xE3082C VA: 0xE3082C
	private Action onDestroyed; // 0x18
	public PathCreator pathCreator; // 0x20
	public bool autoUpdate; // 0x28

	// Properties
	protected VertexPath path { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE36AA0 Offset: 0xE36AA0 VA: 0xE36AA0
	// RVA: 0x1EAE358 Offset: 0x1EAE358 VA: 0x1EAE358
	public void add_onDestroyed(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE36AB0 Offset: 0xE36AB0 VA: 0xE36AB0
	// RVA: 0x1EAE3FC Offset: 0x1EAE3FC VA: 0x1EAE3FC
	public void remove_onDestroyed(Action value) { }

	// RVA: 0x1EAE4A0 Offset: 0x1EAE4A0 VA: 0x1EAE4A0
	protected VertexPath get_path() { }

	// RVA: 0x1EAE4BC Offset: 0x1EAE4BC VA: 0x1EAE4BC
	public void TriggerUpdate() { }

	// RVA: 0x1EAE4C8 Offset: 0x1EAE4C8 VA: 0x1EAE4C8 Slot: 4
	protected virtual void OnDestroy() { }

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract void PathUpdated();

	// RVA: 0x1EAE4DC Offset: 0x1EAE4DC VA: 0x1EAE4DC
	protected void .ctor() { }
}

// Namespace: PathCreation.Examples
