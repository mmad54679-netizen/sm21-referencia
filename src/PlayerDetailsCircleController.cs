using UnityEngine;
using UnityEngine.UI;

public class PlayerDetailsCircleController : MonoBehaviour
{
	public Transform overheadCanvas;

	public CamFacingBillboard overheadBillboard;

	public Text nameText;

	public CanvasGroup nameCanvas;

	public Text nameText2D;

	public CanvasGroup nameCanvas2D;

	public SpriteRenderer editSelected;

	public SpriteRenderer editHovered;

	public SpriteRenderer feetCircle;

	public LineRenderer runVisual;

	public LineRenderer currentRunVisual;

	public LineRenderer formationLine;

	public LineRenderer formationLineTemp;

	public GameObject hitbox;

	private CapsuleCollider hitboxCollider;

	public MeshFilter formationZone;

	public Image longTermFitnessFill;

	public Image shortTermFitnessFill;

	public TextMesh debugText;

	public cPlayer associatedPlayer;

	private bool nameVisible;

	private bool isControlled;

	private bool fitnessVisible;

	public bool showName;

	private bool prevShowName;

	private const float showDelay = 0.5f;

	private const float showFadeTime = 0.5f;

	private const float showTotalTime = 1f;

	private const float hideDelay = 2f;

	private const float hideFadeTime = 0.5f;

	private const float hideTotalTime = 2.5f;

	private float durationShown;

	private float currentAlpha;

	private bool fading;

	private bool transition;

	private Vector3 floorOffset;

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SetName(string name)
	{
		throw null;
	}

	public void Set2DColour(Color colour)
	{
		throw null;
	}

	public void SetNameVisible(bool visible, bool forceSet = false)
	{
		throw null;
	}

	public void SetColliderActive(bool active)
	{
		throw null;
	}

	public void SetHovered(bool visible)
	{
		throw null;
	}

	public void SetSelected(bool visible)
	{
		throw null;
	}

	public void DrawRun(cMatch.CapturedRunData runData)
	{
		throw null;
	}

	public void HideRun()
	{
		throw null;
	}

	public void DrawFormationLine(Vector3 formationPos, bool independent)
	{
		throw null;
	}

	public void HideFormationLine()
	{
		throw null;
	}

	public void DrawFormationLineTemp(Vector3 formationPos, bool independent)
	{
		throw null;
	}

	public void HideFormationLineTemp()
	{
		throw null;
	}

	public void ShowFormationZone(Mesh formationZoneMesh, Vector3 formationZonePosition)
	{
		throw null;
	}

	public void HideFormationZone()
	{
		throw null;
	}

	public void SetFitnessVisible(bool visible)
	{
		throw null;
	}

	public void SetFitness(float longTerm, float shortTerm)
	{
		throw null;
	}

	public PlayerDetailsCircleController()
	{
		throw null;
	}
}
