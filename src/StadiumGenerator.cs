using UnityEngine;

public class StadiumGenerator : MonoBehaviour
{
	public enum StadiumPos
	{
		NORTH,
		NORTH_EAST,
		EAST,
		SOUTH_EAST,
		SOUTH,
		SOUTH_WEST,
		WEST,
		NORTH_WEST
	}

	private StadiumPiece[] currentPieces;

	private GameObject[] pieceObjects;

	private bool generated;

	private bool isMatch;

	public static Material seatsMaterial;

	public static Material seatsMaterialAway;

	public static Material crowdMaterial;

	public static Material pitchMaterial;

	private bool useAway;

	private StadiumCrowd crowd;

	private bool createdDugoutMaterial;

	private bool initialisedDugouts;

	private Material dugoutMaterial;

	public void GenerateStadium(short homeClubID, short awayClubID, bool showCrowd = false, bool forceRegenerate = false)
	{
		throw null;
	}

	public GameObject GeneratePiece(StadiumPiece piece, bool showCrowd, int level = -1)
	{
		throw null;
	}

	public void SetPitchPattern(bool isYourStadium, int clubID = 0)
	{
		throw null;
	}

	public void ShowCameraStandRoof(bool showRoof)
	{
		throw null;
	}

	public void CreateBackdrop()
	{
		throw null;
	}

	public void SetSubBenchAppearance(short homeClubID, bool hasSubs)
	{
		throw null;
	}

	public void SetSubBenchAppearance(short homeClubID, int level, bool hasSubs)
	{
		throw null;
	}

	public StadiumGenerator()
	{
		throw null;
	}
}
