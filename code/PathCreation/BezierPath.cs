// namespace: PathCreation
// kind: class
// source: dump.cs lines 340867-341056

public class BezierPath // TypeDefIndex: 5722
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFDA8C Offset: 0xDFDA8C VA: 0xDFDA8C
	private Action OnModified; // 0x10
	[SerializeField] // RVA: 0xDFDA9C Offset: 0xDFDA9C VA: 0xDFDA9C
	[HideInInspector] // RVA: 0xDFDA9C Offset: 0xDFDA9C VA: 0xDFDA9C
	private List<Vector3> points; // 0x18
	[SerializeField] // RVA: 0xDFDAD4 Offset: 0xDFDAD4 VA: 0xDFDAD4
	[HideInInspector] // RVA: 0xDFDAD4 Offset: 0xDFDAD4 VA: 0xDFDAD4
	private bool isClosed; // 0x20
	[SerializeField] // RVA: 0xDFDB0C Offset: 0xDFDB0C VA: 0xDFDB0C
	[HideInInspector] // RVA: 0xDFDB0C Offset: 0xDFDB0C VA: 0xDFDB0C
	private PathSpace space; // 0x24
	[SerializeField] // RVA: 0xDFDB44 Offset: 0xDFDB44 VA: 0xDFDB44
	[HideInInspector] // RVA: 0xDFDB44 Offset: 0xDFDB44 VA: 0xDFDB44
	private BezierPath.ControlMode controlMode; // 0x28
	[SerializeField] // RVA: 0xDFDB7C Offset: 0xDFDB7C VA: 0xDFDB7C
	[HideInInspector] // RVA: 0xDFDB7C Offset: 0xDFDB7C VA: 0xDFDB7C
	private float autoControlLength; // 0x2C
	[SerializeField] // RVA: 0xDFDBB4 Offset: 0xDFDBB4 VA: 0xDFDBB4
	[HideInInspector] // RVA: 0xDFDBB4 Offset: 0xDFDBB4 VA: 0xDFDBB4
	private bool boundsUpToDate; // 0x30
	[SerializeField] // RVA: 0xDFDBEC Offset: 0xDFDBEC VA: 0xDFDBEC
	[HideInInspector] // RVA: 0xDFDBEC Offset: 0xDFDBEC VA: 0xDFDBEC
	private Bounds bounds; // 0x34
	[SerializeField] // RVA: 0xDFDC24 Offset: 0xDFDC24 VA: 0xDFDC24
	[HideInInspector] // RVA: 0xDFDC24 Offset: 0xDFDC24 VA: 0xDFDC24
	private List<float> perAnchorNormalsAngle; // 0x50
	[SerializeField] // RVA: 0xDFDC5C Offset: 0xDFDC5C VA: 0xDFDC5C
	[HideInInspector] // RVA: 0xDFDC5C Offset: 0xDFDC5C VA: 0xDFDC5C
	private float globalNormalsAngle; // 0x58
	[SerializeField] // RVA: 0xDFDC94 Offset: 0xDFDC94 VA: 0xDFDC94
	[HideInInspector] // RVA: 0xDFDC94 Offset: 0xDFDC94 VA: 0xDFDC94
	private bool flipNormals; // 0x5C

	// Properties
	public Vector3 Item { get; }
	public int NumPoints { get; }
	public int NumAnchorPoints { get; }
	public int NumSegments { get; }
	public PathSpace Space { get; set; }
	public bool IsClosed { get; set; }
	public BezierPath.ControlMode ControlPointMode { get; set; }
	public float AutoControlLength { get; set; }
	public bool FlipNormals { get; set; }
	public float GlobalNormalsAngle { get; set; }
	public Bounds PathBounds { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDFDFBC Offset: 0xDFDFBC VA: 0xDFDFBC
	// RVA: 0x2B4FAA8 Offset: 0x2B4FAA8 VA: 0x2B4FAA8
	public void add_OnModified(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFDFCC Offset: 0xDFDFCC VA: 0xDFDFCC
	// RVA: 0x2B4FB4C Offset: 0x2B4FB4C VA: 0x2B4FB4C
	public void remove_OnModified(Action value) { }

	// RVA: 0x2B4FBF0 Offset: 0x2B4FBF0 VA: 0x2B4FBF0
	public void .ctor(Vector3 centre, bool isClosed = False, PathSpace space = 0) { }

	// RVA: 0x2B4FFB8 Offset: 0x2B4FFB8 VA: 0x2B4FFB8
	public void .ctor(IEnumerable<Vector3> points, bool isClosed = False, PathSpace space = 0) { }

	// RVA: 0x2B50674 Offset: 0x2B50674 VA: 0x2B50674
	public void .ctor(IEnumerable<Vector2> transforms, bool isClosed = False, PathSpace space = 1) { }

	// RVA: 0x2B50798 Offset: 0x2B50798 VA: 0x2B50798
	public void .ctor(IEnumerable<Transform> transforms, bool isClosed = False, PathSpace space = 1) { }

	// RVA: 0x2B508BC Offset: 0x2B508BC VA: 0x2B508BC
	public void .ctor(IEnumerable<Vector2> points, PathSpace space = 0, bool isClosed = False) { }

	// RVA: 0x2B509E0 Offset: 0x2B509E0 VA: 0x2B509E0
	public Vector3 get_Item(int i) { }

	// RVA: 0x2B509E4 Offset: 0x2B509E4 VA: 0x2B509E4
	public Vector3 GetPoint(int i) { }

	// RVA: 0x2B50A68 Offset: 0x2B50A68 VA: 0x2B50A68
	public void SetPoint(int i, Vector3 localPosition, bool suppressPathModifiedEvent = False) { }

	// RVA: 0x2B50B48 Offset: 0x2B50B48 VA: 0x2B50B48
	public int get_NumPoints() { }

	// RVA: 0x2B50B98 Offset: 0x2B50B98 VA: 0x2B50B98
	public int get_NumAnchorPoints() { }

	// RVA: 0x2B50C10 Offset: 0x2B50C10 VA: 0x2B50C10
	public int get_NumSegments() { }

	// RVA: 0x2B50C78 Offset: 0x2B50C78 VA: 0x2B50C78
	public PathSpace get_Space() { }

	// RVA: 0x2B4FF78 Offset: 0x2B4FF78 VA: 0x2B4FF78
	public void set_Space(PathSpace value) { }

	// RVA: 0x2B51108 Offset: 0x2B51108 VA: 0x2B51108
	public bool get_IsClosed() { }

	// RVA: 0x2B4FF94 Offset: 0x2B4FF94 VA: 0x2B4FF94
	public void set_IsClosed(bool value) { }

	// RVA: 0x2B51620 Offset: 0x2B51620 VA: 0x2B51620
	public BezierPath.ControlMode get_ControlPointMode() { }

	// RVA: 0x2B51628 Offset: 0x2B51628 VA: 0x2B51628
	public void set_ControlPointMode(BezierPath.ControlMode value) { }

	// RVA: 0x2B51708 Offset: 0x2B51708 VA: 0x2B51708
	public float get_AutoControlLength() { }

	// RVA: 0x2B51710 Offset: 0x2B51710 VA: 0x2B51710
	public void set_AutoControlLength(float value) { }

	// RVA: 0x2B5025C Offset: 0x2B5025C VA: 0x2B5025C
	public void AddSegmentToEnd(Vector3 anchorPos) { }

	// RVA: 0x2B5186C Offset: 0x2B5186C VA: 0x2B5186C
	public void AddSegmentToStart(Vector3 anchorPos) { }

	// RVA: 0x2B51BE8 Offset: 0x2B51BE8 VA: 0x2B51BE8
	public void SplitSegment(Vector3 anchorPos, int segmentIndex, float splitTime) { }

	// RVA: 0x2B52C54 Offset: 0x2B52C54 VA: 0x2B52C54
	public void DeleteSegment(int anchorIndex) { }

	// RVA: 0x2B52150 Offset: 0x2B52150 VA: 0x2B52150
	public Vector3[] GetPointsInSegment(int segmentIndex) { }

	// RVA: 0x2B5262C Offset: 0x2B5262C VA: 0x2B5262C
	public void MovePoint(int i, Vector3 pointPos, bool suppressPathModifiedEvent = False) { }

	// RVA: 0x2B52E4C Offset: 0x2B52E4C VA: 0x2B52E4C
	public Bounds CalculateBoundsWithTransform(Transform transform) { }

	// RVA: 0x2B537D8 Offset: 0x2B537D8 VA: 0x2B537D8
	public bool get_FlipNormals() { }

	// RVA: 0x2B537E0 Offset: 0x2B537E0 VA: 0x2B537E0
	public void set_FlipNormals(bool value) { }

	// RVA: 0x2B53818 Offset: 0x2B53818 VA: 0x2B53818
	public float get_GlobalNormalsAngle() { }

	// RVA: 0x2B53820 Offset: 0x2B53820 VA: 0x2B53820
	public void set_GlobalNormalsAngle(float value) { }

	// RVA: 0x2B5384C Offset: 0x2B5384C VA: 0x2B5384C
	public float GetAnchorNormalAngle(int anchorIndex) { }

	// RVA: 0x2B538CC Offset: 0x2B538CC VA: 0x2B538CC
	public void SetAnchorNormalAngle(int anchorIndex, float angle) { }

	// RVA: 0x2B539B0 Offset: 0x2B539B0 VA: 0x2B539B0
	public void ResetNormalAngles() { }

	// RVA: 0x2B53A5C Offset: 0x2B53A5C VA: 0x2B53A5C
	public Bounds get_PathBounds() { }

	// RVA: 0x2B53A9C Offset: 0x2B53A9C VA: 0x2B53A9C
	private void UpdateBounds() { }

	// RVA: 0x2B517C8 Offset: 0x2B517C8 VA: 0x2B517C8
	private void AutoSetAllAffectedControlPoints(int updatedAnchorIndex) { }

	// RVA: 0x2B51680 Offset: 0x2B51680 VA: 0x2B51680
	private void AutoSetAllControlPoints() { }

	// RVA: 0x2B53DA0 Offset: 0x2B53DA0 VA: 0x2B53DA0
	private void AutoSetAnchorControlPoints(int anchorIndex) { }

	// RVA: 0x2B541A4 Offset: 0x2B541A4 VA: 0x2B541A4
	private void AutoSetStartAndEndControls() { }

	// RVA: 0x2B50C80 Offset: 0x2B50C80 VA: 0x2B50C80
	private void UpdateToNewPathSpace(PathSpace previousSpace) { }

	// RVA: 0x2B51110 Offset: 0x2B51110 VA: 0x2B51110
	private void UpdateClosedState() { }

	// RVA: 0x2B52DE4 Offset: 0x2B52DE4 VA: 0x2B52DE4
	private int LoopIndex(int i) { }

	// RVA: 0x2B50B2C Offset: 0x2B50B2C VA: 0x2B50B2C
	public void NotifyPathModified() { }
}

// Namespace: 
