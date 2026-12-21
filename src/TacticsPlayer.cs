using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;

public class TacticsPlayer : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__61_0;

		public static Func<RaycastHit2D, bool> _003C_003E9__70_1;

		public static Func<RaycastHit2D, bool> _003C_003E9__70_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CShowNotEnoughCredits_003Eb__61_0()
		{
			throw null;
		}

		internal bool _003CMouseUp_003Eb__70_1(RaycastHit2D i)
		{
			throw null;
		}

		internal bool _003CMouseUp_003Eb__70_2(RaycastHit2D i)
		{
			throw null;
		}
	}

	public int PlayerID;

	public int LineupIndex;

	private float playerRating;

	private float playerMatchRating;

	private float playerFitness;

	public int PlayerCohesion;

	public float PlayerCohesionTraining;

	public float PlayerCohesionTactics;

	public int PlayerMorale;

	public int PlayerRoleIndex;

	public List<Tactics.PlayerRoles> playerRoles;

	public Tactics.PlayerRoles CurrentPlayerRole;

	public List<TacticsController.TacticsInstructionRole> InstructionRoles;

	public TacticsController.TacticsUsage TacticsArea;

	public bool SubbedOn;

	public bool SubbedOff;

	public bool SentOff;

	public int YellowCardCount;

	public bool Injured;

	public bool Suspended;

	private int playerPosition;

	private Color outOfPositionColour;

	private int preferredPosition;

	private Color positionColour;

	private Color homeColour1;

	private Color homeColour2;

	private string positionString;

	private string roleName;

	private bool boostHighlighted;

	private bool needBoost;

	private GameObject originalParent;

	private GameObject screenContainer;

	private int childIndex;

	private GameObject moraleInfo;

	private GameObject roleInfo;

	private GameObject position;

	private GameObject roleSprite;

	private TacticsGridSpace spaceOccupied;

	private Vector3 playerStartPosition;

	private Vector3 startMousePosition;

	private Vector2 currentMousePosition;

	private Camera camToUse;

	private bool matchTactics;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void InitReferences()
	{
		throw null;
	}

	public void InitPlayer(int playerID, int lineupIndex, TacticsController.TacticsUsage tacticsArea, TacticsGridSpace occupiedSpace = null)
	{
		throw null;
	}

	public void InitPlayerVisuals()
	{
		throw null;
	}

	public void UpdatePlayer()
	{
		throw null;
	}

	public void UpdateAfterBoost()
	{
		throw null;
	}

	private void UpdatePlayerVisuals()
	{
		throw null;
	}

	public void UpdateMatchStats()
	{
		throw null;
	}

	private void ToggleRoleDisplay(bool toggle)
	{
		throw null;
	}

	public void SetRoleArrowSprite()
	{
		throw null;
	}

	public void SetLineupIndex(int lineupIndex)
	{
		throw null;
	}

	private void SetNewRole()
	{
		throw null;
	}

	private void HideBoosts()
	{
		throw null;
	}

	private void ShowBoost()
	{
		throw null;
	}

	private void GiveBoost()
	{
		throw null;
	}

	private void GiveBoostCallBack(UnityWebRequest response)
	{
		throw null;
	}

	private void ShowNotEnoughCredits()
	{
		throw null;
	}

	public void OnPointerClick(PointerEventData pointerEventData)
	{
		throw null;
	}

	public void OnPointerDown(PointerEventData pointerEventData)
	{
		throw null;
	}

	public void OnPointerUp(PointerEventData pointerEventData)
	{
		throw null;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		throw null;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		throw null;
	}

	public void OnDrag(PointerEventData eventData)
	{
		throw null;
	}

	private void MouseDown()
	{
		throw null;
	}

	private void MouseDrag()
	{
		throw null;
	}

	private void MouseUp()
	{
		throw null;
	}

	private void ResetPlayer()
	{
		throw null;
	}

	private void HitEmptySpace(TacticsGridSpace newSpace, TacticsGridSpace oldSpace)
	{
		throw null;
	}

	private bool CanMoveToEmptySpace(TacticsGridSpace newSpace)
	{
		throw null;
	}

	private void HitAnotherPlayer(TacticsPlayer playerHit)
	{
		throw null;
	}

	private void SwapWithPlayer(TacticsPlayer playerHit)
	{
		throw null;
	}

	private void SetSibling()
	{
		throw null;
	}

	private void MoveToNewPlayerPosition(Vector3 newPosition, Transform parent, int childIndex, TacticsGridSpace newTacticSpace)
	{
		throw null;
	}

	private void MoveToEmptySpace(Vector3 newPosition)
	{
		throw null;
	}

	private bool PositionsCanSwap(TacticsPlayer swappingPlayer)
	{
		throw null;
	}

	private Color GetTextColour(Color colour)
	{
		throw null;
	}

	private Color GetOutOfPosition(int playerPos, int x, int y)
	{
		throw null;
	}

	public void SetSubOnImage(bool on)
	{
		throw null;
	}

	public void SetSubOffImage(bool on)
	{
		throw null;
	}

	public TacticsPlayer()
	{
		throw null;
	}

	private bool _003CMouseUp_003Eb__70_0(RaycastHit2D i)
	{
		throw null;
	}

	private bool _003CMouseUp_003Eb__70_3(RaycastHit2D i)
	{
		throw null;
	}

	private bool _003CMouseUp_003Eb__70_4(RaycastHit2D i)
	{
		throw null;
	}
}
