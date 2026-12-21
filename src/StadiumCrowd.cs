using UnityEngine;

public class StadiumCrowd : MonoBehaviour
{
	public enum Action
	{
		DISAPPOINTED,
		SITTING,
		STANDING,
		CHEERING
	}

	public enum Team
	{
		HOME,
		AWAY
	}

	private Material defaultMaterial;

	private Material homeCrowd;

	private Material awayCrowd;

	private Vector4 homeOffsetVector;

	private Vector4 awayOffsetVector;

	private Action homeAction;

	private Action awayAction;

	private float capacity;

	private float crowdSpeed;

	private bool materialsLoaded;

	public Action HomeCurrentAction
	{
		get
		{
			throw null;
		}
	}

	public Action AwayCurrentAction
	{
		get
		{
			throw null;
		}
	}

	public float Capacity
	{
		get
		{
			throw null;
		}
	}

	public void LoadMaterials()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	public void SetTeam(Team team, StadiumPieceModel pieceModel, bool showCrowd)
	{
		throw null;
	}

	public void SetCrowdCapacity(int stadiumCapacity, int stadiumAttendance)
	{
		throw null;
	}

	public void SetCrowdColours(Team team, Color colour1, Color colour2)
	{
		throw null;
	}

	public void SetCrowdState(Team team, Action newAction)
	{
		throw null;
	}

	public void SetCrowdSpeed(float speed)
	{
		throw null;
	}

	public StadiumCrowd()
	{
		throw null;
	}
}
