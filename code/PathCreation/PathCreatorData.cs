// namespace: PathCreation
// kind: class
// source: dump.cs lines 341250-341337

public class PathCreatorData // TypeDefIndex: 5730
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFDF7C Offset: 0xDFDF7C VA: 0xDFDF7C
	private Action bezierOrVertexPathModified; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFDF8C Offset: 0xDFDF8C VA: 0xDFDF8C
	private Action bezierCreated; // 0x18
	[SerializeField] // RVA: 0xDFDF9C Offset: 0xDFDF9C VA: 0xDFDF9C
	private BezierPath _bezierPath; // 0x20
	private VertexPath _vertexPath; // 0x28
	[SerializeField] // RVA: 0xDFDFAC Offset: 0xDFDFAC VA: 0xDFDFAC
	private bool vertexPathUpToDate; // 0x30
	public float vertexPathMaxAngleError; // 0x34
	public float vertexPathMinVertexSpacing; // 0x38
	public bool showTransformTool; // 0x3C
	public bool showPathBounds; // 0x3D
	public bool showPerSegmentBounds; // 0x3E
	public bool displayAnchorPoints; // 0x3F
	public bool displayControlPoints; // 0x40
	public float bezierHandleScale; // 0x44
	public bool globalDisplaySettingsFoldout; // 0x48
	public bool keepConstantHandleSize; // 0x49
	public bool showNormalsInVertexMode; // 0x4A
	public bool showBezierPathInVertexMode; // 0x4B
	public bool showDisplayOptions; // 0x4C
	public bool showPathOptions; // 0x4D
	public bool showVertexPathDisplayOptions; // 0x4E
	public bool showVertexPathOptions; // 0x4F
	public bool showNormals; // 0x50
	public bool showNormalsHelpInfo; // 0x51
	public int tabIndex; // 0x54

	// Properties
	public BezierPath bezierPath { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDFE03C Offset: 0xDFE03C VA: 0xDFE03C
	// RVA: 0x2B55268 Offset: 0x2B55268 VA: 0x2B55268
	public void add_bezierOrVertexPathModified(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFE04C Offset: 0xDFE04C VA: 0xDFE04C
	// RVA: 0x2B551C4 Offset: 0x2B551C4 VA: 0x2B551C4
	public void remove_bezierOrVertexPathModified(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFE05C Offset: 0xDFE05C VA: 0xDFE05C
	// RVA: 0x2B55434 Offset: 0x2B55434 VA: 0x2B55434
	public void add_bezierCreated(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFE06C Offset: 0xDFE06C VA: 0xDFE06C
	// RVA: 0x2B554D8 Offset: 0x2B554D8 VA: 0x2B554D8
	public void remove_bezierCreated(Action value) { }

	// RVA: 0x2B5530C Offset: 0x2B5530C VA: 0x2B5530C
	public void Initialize(bool defaultIs2D) { }

	// RVA: 0x2B556D0 Offset: 0x2B556D0 VA: 0x2B556D0
	public void ResetBezierPath(Vector3 centre, bool defaultIs2D = False) { }

	// RVA: 0x2B5557C Offset: 0x2B5557C VA: 0x2B5557C
	private void CreateBezier(Vector3 centre, bool defaultIs2D = False) { }

	// RVA: 0x2B556D8 Offset: 0x2B556D8 VA: 0x2B556D8
	public BezierPath get_bezierPath() { }

	// RVA: 0x2B55094 Offset: 0x2B55094 VA: 0x2B55094
	public void set_bezierPath(BezierPath value) { }

	// RVA: 0x2B54F58 Offset: 0x2B54F58 VA: 0x2B54F58
	public VertexPath GetVertexPath(Transform transform) { }

	// RVA: 0x2B55728 Offset: 0x2B55728 VA: 0x2B55728
	public void PathTransformed() { }

	// RVA: 0x2B5573C Offset: 0x2B5573C VA: 0x2B5573C
	public void VertexPathSettingsChanged() { }

	// RVA: 0x2B55758 Offset: 0x2B55758 VA: 0x2B55758
	public void PathModifiedByUndo() { }

	// RVA: 0x2B55774 Offset: 0x2B55774 VA: 0x2B55774
	private void BezierPathEdited() { }

	// RVA: 0x2B55190 Offset: 0x2B55190 VA: 0x2B55190
	public void .ctor() { }
}

// Namespace: PathCreation
