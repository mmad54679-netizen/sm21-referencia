using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PitchDecisionObject : MonoBehaviour
{
	public cPlayer associatedPlayer;

	public cPlayerDecisions playerDecisions;

	public MeshCollider hoverCollider;

	private MeshRenderer meshRenderer;

	private bool isSelected;

	private bool isHovered;

	public Material matSelected;

	public Material matHovered;

	public Material matIdle;

	public GameObject infoBox;

	public Text textVisual;

	public LineRenderer line;

	public LineRenderer line2;

	public SpriteRenderer targetSprite;

	public SpriteRenderer targetSprite2;

	public SpriteRenderer radiusSprite;

	public LineRenderer dashedLine;

	public LineRenderer directionArrow;

	public SpriteRenderer considerationSprite;

	public GameObject distanceBands;

	public GameObject distanceCircles;

	public GameObject decisionLines;

	public GameObject spaceBallVisuals;

	public GameObject ballPointVisual;

	public SpriteRenderer targetRect;

	public int distanceBandIndex;

	public GameObject decisionSequenceButton;

	private float[] lastDrawnBands;

	private List<cDistanceCircleData> lastDrawnCircles;

	private List<cDecisionLine> lastDrawnLines;

	private cPlayerSpecificDecisionData lastDrawnSpaceBallData;

	private v3d[] lastDrawnBallPoints;

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SetInvisible()
	{
		throw null;
	}

	public void SetHovered(bool hovered)
	{
		throw null;
	}

	public void SetSelected(bool selected)
	{
		throw null;
	}

	public void SetTextLabel(string label)
	{
		throw null;
	}

	public void SetDecisionData(cPlayerDecisions decisions)
	{
		throw null;
	}

	public void ShowLineDestination(Vector3 pos, bool alongGround, bool showTarget, bool secondLine, float radius = 0f)
	{
		throw null;
	}

	public void HideLine(bool secondLine)
	{
		throw null;
	}

	public void ShowConsiderationRadius(float radius)
	{
		throw null;
	}

	public void HideConsiderationRadius()
	{
		throw null;
	}

	public void DrawDistanceBands(cScoreArrayData scoreArrayData)
	{
		throw null;
	}

	public void DrawLineRendererCircle(LineRenderer lineRenderer, float radius)
	{
		throw null;
	}

	public Vector3 GetPointOnCircle(float radius, float angle)
	{
		throw null;
	}

	public void HideDistanceBands()
	{
		throw null;
	}

	public void DrawDistanceCircles(List<cDistanceCircleData> distanceCircleData)
	{
		throw null;
	}

	public void HideDistanceCircles()
	{
		throw null;
	}

	public void DrawDecisionLines(List<cDecisionLine> lines)
	{
		throw null;
	}

	public void HideDecisionLines()
	{
		throw null;
	}

	public void DrawSpaceBallRunOffsets(cPlayerSpecificDecisionData playerData)
	{
		throw null;
	}

	public void HideSpaceBallRunOffsets()
	{
		throw null;
	}

	public void DrawBallPoints(v3d[] ballPoints, int count)
	{
		throw null;
	}

	public void HideBallPoints()
	{
		throw null;
	}

	public void DrawPassIntendedTarget(Vector3 startPos, Vector3 endPos)
	{
		throw null;
	}

	public void HidePassIntendedTarget()
	{
		throw null;
	}

	public void DrawDirectionArrow(v3d direction)
	{
		throw null;
	}

	public void HideDirectionArrow()
	{
		throw null;
	}

	public void DrawPitchTargetRect(Rect data, string hoverText)
	{
		throw null;
	}

	public void HidePitchTargetRect()
	{
		throw null;
	}

	public PitchDecisionObject()
	{
		throw null;
	}
}
