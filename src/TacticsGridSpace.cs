using UnityEngine;

public class TacticsGridSpace : MonoBehaviour
{
	public enum GridSection
	{
		Left,
		Right,
		Middle
	}

	public enum PositionSection
	{
		Defence,
		Midfielder,
		Forward
	}

	public FormationPosData formationPosData;

	public int positionX;

	public int positionY;

	public GridSection AssignedGridSection;

	public PositionSection AssignedPositionSection;

	public bool occupied;

	public void InitSpace(FormationPosData posData, bool occupied)
	{
		throw null;
	}

	public void SetOccupied()
	{
		throw null;
	}

	private void InitVisuals()
	{
		throw null;
	}

	public void UpdateVisual()
	{
		throw null;
	}

	private void InitGridSection()
	{
		throw null;
	}

	private void InitPositionSection()
	{
		throw null;
	}

	public TacticsGridSpace()
	{
		throw null;
	}
}
