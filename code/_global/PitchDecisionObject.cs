// namespace: (global)
// kind: class
// source: dump.cs lines 447955-448085

public class PitchDecisionObject : MonoBehaviour // TypeDefIndex: 8569
{
	// Fields
	public cPlayer associatedPlayer; // 0x18
	public cPlayerDecisions playerDecisions; // 0x20
	public MeshCollider hoverCollider; // 0x28
	private MeshRenderer meshRenderer; // 0x30
	private bool isSelected; // 0x38
	private bool isHovered; // 0x39
	public Material matSelected; // 0x40
	public Material matHovered; // 0x48
	public Material matIdle; // 0x50
	public GameObject infoBox; // 0x58
	public Text textVisual; // 0x60
	public LineRenderer line; // 0x68
	public LineRenderer line2; // 0x70
	public SpriteRenderer targetSprite; // 0x78
	public SpriteRenderer targetSprite2; // 0x80
	public SpriteRenderer radiusSprite; // 0x88
	public LineRenderer dashedLine; // 0x90
	public LineRenderer directionArrow; // 0x98
	public SpriteRenderer considerationSprite; // 0xA0
	public GameObject distanceBands; // 0xA8
	public GameObject distanceCircles; // 0xB0
	public GameObject decisionLines; // 0xB8
	public GameObject spaceBallVisuals; // 0xC0
	public GameObject ballPointVisual; // 0xC8
	public SpriteRenderer targetRect; // 0xD0
	[HideInInspector] // RVA: 0xE3E310 Offset: 0xE3E310 VA: 0xE3E310
	public int distanceBandIndex; // 0xD8
	public GameObject decisionSequenceButton; // 0xE0
	private float[] lastDrawnBands; // 0xE8
	private List<cDistanceCircleData> lastDrawnCircles; // 0xF0
	private List<cDecisionLine> lastDrawnLines; // 0xF8
	private cPlayerSpecificDecisionData lastDrawnSpaceBallData; // 0x100
	private v3d[] lastDrawnBallPoints; // 0x108

	// Methods

	// RVA: 0x12DE678 Offset: 0x12DE678 VA: 0x12DE678
	private void Awake() { }

	// RVA: 0x12DE72C Offset: 0x12DE72C VA: 0x12DE72C
	private void Update() { }

	// RVA: 0x12DE730 Offset: 0x12DE730 VA: 0x12DE730
	public void SetInvisible() { }

	// RVA: 0x12DE774 Offset: 0x12DE774 VA: 0x12DE774
	public void SetHovered(bool hovered) { }

	// RVA: 0x12DE8B0 Offset: 0x12DE8B0 VA: 0x12DE8B0
	public void SetSelected(bool selected) { }

	// RVA: 0x12DE9F8 Offset: 0x12DE9F8 VA: 0x12DE9F8
	public void SetTextLabel(string label) { }

	// RVA: 0x12DEA1C Offset: 0x12DEA1C VA: 0x12DEA1C
	public void SetDecisionData(cPlayerDecisions decisions) { }

	// RVA: 0x12DEA24 Offset: 0x12DEA24 VA: 0x12DEA24
	public void ShowLineDestination(Vector3 pos, bool alongGround, bool showTarget, bool secondLine, float radius = 0) { }

	// RVA: 0x12DEF08 Offset: 0x12DEF08 VA: 0x12DEF08
	public void HideLine(bool secondLine) { }

	// RVA: 0x12DEFB4 Offset: 0x12DEFB4 VA: 0x12DEFB4
	public void ShowConsiderationRadius(float radius) { }

	// RVA: 0x12DF038 Offset: 0x12DF038 VA: 0x12DF038
	public void HideConsiderationRadius() { }

	// RVA: 0x12DF068 Offset: 0x12DF068 VA: 0x12DF068
	public void DrawDistanceBands(cScoreArrayData scoreArrayData) { }

	// RVA: 0x12DF408 Offset: 0x12DF408 VA: 0x12DF408
	public void DrawLineRendererCircle(LineRenderer lineRenderer, float radius) { }

	// RVA: 0x12DF48C Offset: 0x12DF48C VA: 0x12DF48C
	public Vector3 GetPointOnCircle(float radius, float angle) { }

	// RVA: 0x12DF544 Offset: 0x12DF544 VA: 0x12DF544
	public void HideDistanceBands() { }

	// RVA: 0x12DF57C Offset: 0x12DF57C VA: 0x12DF57C
	public void DrawDistanceCircles(List<cDistanceCircleData> distanceCircleData) { }

	// RVA: 0x12DFA6C Offset: 0x12DFA6C VA: 0x12DFA6C
	public void HideDistanceCircles() { }

	// RVA: 0x12DFAA4 Offset: 0x12DFAA4 VA: 0x12DFAA4
	public void DrawDecisionLines(List<cDecisionLine> lines) { }

	// RVA: 0x12E0044 Offset: 0x12E0044 VA: 0x12E0044
	public void HideDecisionLines() { }

	// RVA: 0x12E007C Offset: 0x12E007C VA: 0x12E007C
	public void DrawSpaceBallRunOffsets(cPlayerSpecificDecisionData playerData) { }

	// RVA: 0x12E0704 Offset: 0x12E0704 VA: 0x12E0704
	public void HideSpaceBallRunOffsets() { }

	// RVA: 0x12E073C Offset: 0x12E073C VA: 0x12E073C
	public void DrawBallPoints(v3d[] ballPoints, int count) { }

	// RVA: 0x12E0980 Offset: 0x12E0980 VA: 0x12E0980
	public void HideBallPoints() { }

	// RVA: 0x12E09B8 Offset: 0x12E09B8 VA: 0x12E09B8
	public void DrawPassIntendedTarget(Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x12E0B28 Offset: 0x12E0B28 VA: 0x12E0B28
	public void HidePassIntendedTarget() { }

	// RVA: 0x12E0B58 Offset: 0x12E0B58 VA: 0x12E0B58
	public void DrawDirectionArrow(v3d direction) { }

	// RVA: 0x12E0E18 Offset: 0x12E0E18 VA: 0x12E0E18
	public void HideDirectionArrow() { }

	// RVA: 0x12E0E48 Offset: 0x12E0E48 VA: 0x12E0E48
	public void DrawPitchTargetRect(Rect data, string hoverText) { }

	// RVA: 0x12E105C Offset: 0x12E105C VA: 0x12E105C
	public void HidePitchTargetRect() { }

	// RVA: 0x12E108C Offset: 0x12E108C VA: 0x12E108C
	public void .ctor() { }
}

// Namespace: 
