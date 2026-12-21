// namespace: PathCreation
// kind: class
// source: dump.cs lines 341198-341249

public class PathCreator : MonoBehaviour // TypeDefIndex: 5729
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFDEFC Offset: 0xDFDEFC VA: 0xDFDEFC
	private Action pathUpdated; // 0x18
	[SerializeField] // RVA: 0xDFDF0C Offset: 0xDFDF0C VA: 0xDFDF0C
	[HideInInspector] // RVA: 0xDFDF0C Offset: 0xDFDF0C VA: 0xDFDF0C
	private PathCreatorData editorData; // 0x20
	[SerializeField] // RVA: 0xDFDF44 Offset: 0xDFDF44 VA: 0xDFDF44
	[HideInInspector] // RVA: 0xDFDF44 Offset: 0xDFDF44 VA: 0xDFDF44
	private bool initialized; // 0x28
	private GlobalDisplaySettings globalEditorDisplaySettings; // 0x30

	// Properties
	public VertexPath path { get; }
	public BezierPath bezierPath { get; set; }
	public PathCreatorData EditorData { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDFE01C Offset: 0xDFE01C VA: 0xDFE01C
	// RVA: 0x2B54C90 Offset: 0x2B54C90 VA: 0x2B54C90
	public void add_pathUpdated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFE02C Offset: 0xDFE02C VA: 0xDFE02C
	// RVA: 0x2B54D34 Offset: 0x2B54D34 VA: 0x2B54D34
	public void remove_pathUpdated(Action value) { }

	// RVA: 0x2B54DD8 Offset: 0x2B54DD8 VA: 0x2B54DD8
	public VertexPath get_path() { }

	// RVA: 0x2B55010 Offset: 0x2B55010 VA: 0x2B55010
	public BezierPath get_bezierPath() { }

	// RVA: 0x2B55050 Offset: 0x2B55050 VA: 0x2B55050
	public void set_bezierPath(BezierPath value) { }

	// RVA: 0x2B54E28 Offset: 0x2B54E28 VA: 0x2B54E28
	public void InitializeEditorData(bool in2DMode) { }

	// RVA: 0x2B55410 Offset: 0x2B55410 VA: 0x2B55410
	public PathCreatorData get_EditorData() { }

	// RVA: 0x2B55418 Offset: 0x2B55418 VA: 0x2B55418
	public void TriggerPathUpdate() { }

	// RVA: 0x2B5542C Offset: 0x2B5542C VA: 0x2B5542C
	public void .ctor() { }
}

// Namespace: PathCreation
[Serializable]
