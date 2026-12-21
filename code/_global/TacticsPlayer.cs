// namespace: (global)
// kind: class
// source: dump.cs lines 539849-540039

public class TacticsPlayer : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler // TypeDefIndex: 10636
{
	// Fields
	public int PlayerID; // 0x18
	public int LineupIndex; // 0x1C
	private float playerRating; // 0x20
	private float playerMatchRating; // 0x24
	private float playerFitness; // 0x28
	public int PlayerCohesion; // 0x2C
	public float PlayerCohesionTraining; // 0x30
	public float PlayerCohesionTactics; // 0x34
	public int PlayerMorale; // 0x38
	public int PlayerRoleIndex; // 0x3C
	public List<Tactics.PlayerRoles> playerRoles; // 0x40
	public Tactics.PlayerRoles CurrentPlayerRole; // 0x48
	public List<TacticsController.TacticsInstructionRole> InstructionRoles; // 0x50
	public TacticsController.TacticsUsage TacticsArea; // 0x58
	public bool SubbedOn; // 0x5C
	public bool SubbedOff; // 0x5D
	public bool SentOff; // 0x5E
	public int YellowCardCount; // 0x60
	public bool Injured; // 0x64
	public bool Suspended; // 0x65
	private int playerPosition; // 0x68
	private Color outOfPositionColour; // 0x6C
	private int preferredPosition; // 0x7C
	private Color positionColour; // 0x80
	private Color homeColour1; // 0x90
	private Color homeColour2; // 0xA0
	private string positionString; // 0xB0
	private string roleName; // 0xB8
	private bool boostHighlighted; // 0xC0
	private bool needBoost; // 0xC1
	private GameObject originalParent; // 0xC8
	private GameObject screenContainer; // 0xD0
	private int childIndex; // 0xD8
	private GameObject moraleInfo; // 0xE0
	private GameObject roleInfo; // 0xE8
	private GameObject position; // 0xF0
	private GameObject roleSprite; // 0xF8
	private TacticsGridSpace spaceOccupied; // 0x100
	private Vector3 playerStartPosition; // 0x108
	private Vector3 startMousePosition; // 0x114
	private Vector2 currentMousePosition; // 0x120
	private Camera camToUse; // 0x128
	private bool matchTactics; // 0x130

	// Methods

	// RVA: 0x156E370 Offset: 0x156E370 VA: 0x156E370
	private void Awake() { }

	// RVA: 0x156E5C8 Offset: 0x156E5C8 VA: 0x156E5C8
	private void Start() { }

	// RVA: 0x156E670 Offset: 0x156E670 VA: 0x156E670
	private void Update() { }

	// RVA: 0x156E470 Offset: 0x156E470 VA: 0x156E470
	private void InitReferences() { }

	// RVA: 0x156EAB4 Offset: 0x156EAB4 VA: 0x156EAB4
	public void InitPlayer(int playerID, int lineupIndex, TacticsController.TacticsUsage tacticsArea, TacticsGridSpace occupiedSpace) { }

	// RVA: 0x156F600 Offset: 0x156F600 VA: 0x156F600
	public void InitPlayerVisuals() { }

	// RVA: 0x15701CC Offset: 0x15701CC VA: 0x15701CC
	public void UpdatePlayer() { }

	// RVA: 0x1570AAC Offset: 0x1570AAC VA: 0x1570AAC
	public void UpdateAfterBoost() { }

	// RVA: 0x1570560 Offset: 0x1570560 VA: 0x1570560
	private void UpdatePlayerVisuals() { }

	// RVA: 0x1570D20 Offset: 0x1570D20 VA: 0x1570D20
	public void UpdateMatchStats() { }

	// RVA: 0x156E7F4 Offset: 0x156E7F4 VA: 0x156E7F4
	private void ToggleRoleDisplay(bool toggle) { }

	// RVA: 0x1570014 Offset: 0x1570014 VA: 0x1570014
	public void SetRoleArrowSprite() { }

	// RVA: 0x157112C Offset: 0x157112C VA: 0x157112C
	public void SetLineupIndex(int lineupIndex) { }

	// RVA: 0x1571134 Offset: 0x1571134 VA: 0x1571134
	private void SetNewRole() { }

	// RVA: 0x156EA40 Offset: 0x156EA40 VA: 0x156EA40
	private void HideBoosts() { }

	// RVA: 0x156E8C4 Offset: 0x156E8C4 VA: 0x156E8C4
	private void ShowBoost() { }

	// RVA: 0x1571244 Offset: 0x1571244 VA: 0x1571244
	private void GiveBoost() { }

	// RVA: 0x15713C0 Offset: 0x15713C0 VA: 0x15713C0
	private void GiveBoostCallBack(UnityWebRequest response) { }

	// RVA: 0x15727AC Offset: 0x15727AC VA: 0x15727AC
	private void ShowNotEnoughCredits() { }

	// RVA: 0x157293C Offset: 0x157293C VA: 0x157293C Slot: 9
	public void OnPointerClick(PointerEventData pointerEventData) { }

	// RVA: 0x1572BEC Offset: 0x1572BEC VA: 0x1572BEC Slot: 7
	public void OnPointerDown(PointerEventData pointerEventData) { }

	// RVA: 0x1572CE0 Offset: 0x1572CE0 VA: 0x1572CE0 Slot: 8
	public void OnPointerUp(PointerEventData pointerEventData) { }

	// RVA: 0x1572D54 Offset: 0x1572D54 VA: 0x1572D54 Slot: 4
	public void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x1572EF0 Offset: 0x1572EF0 VA: 0x1572EF0 Slot: 5
	public void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x157344C Offset: 0x157344C VA: 0x157344C Slot: 6
	public void OnDrag(PointerEventData eventData) { }

	// RVA: 0x1572DF8 Offset: 0x1572DF8 VA: 0x1572DF8
	private void MouseDown() { }

	// RVA: 0x15734F0 Offset: 0x15734F0 VA: 0x15734F0
	private void MouseDrag() { }

	// RVA: 0x1572FE4 Offset: 0x1572FE4 VA: 0x1572FE4
	private void MouseUp() { }

	// RVA: 0x1573950 Offset: 0x1573950 VA: 0x1573950
	private void ResetPlayer() { }

	// RVA: 0x1573810 Offset: 0x1573810 VA: 0x1573810
	private void HitEmptySpace(TacticsGridSpace newSpace, TacticsGridSpace oldSpace) { }

	// RVA: 0x1573A44 Offset: 0x1573A44 VA: 0x1573A44
	private bool CanMoveToEmptySpace(TacticsGridSpace newSpace) { }

	// RVA: 0x1573644 Offset: 0x1573644 VA: 0x1573644
	private void HitAnotherPlayer(TacticsPlayer playerHit) { }

	// RVA: 0x1573D90 Offset: 0x1573D90 VA: 0x1573D90
	private void SwapWithPlayer(TacticsPlayer playerHit) { }

	// RVA: 0x15739CC Offset: 0x15739CC VA: 0x15739CC
	private void SetSibling() { }

	// RVA: 0x1573ED8 Offset: 0x1573ED8 VA: 0x1573ED8
	private void MoveToNewPlayerPosition(Vector3 newPosition, Transform parent, int childIndex, TacticsGridSpace newTacticSpace) { }

	// RVA: 0x1573BE8 Offset: 0x1573BE8 VA: 0x1573BE8
	private void MoveToEmptySpace(Vector3 newPosition) { }

	// RVA: 0x1573CEC Offset: 0x1573CEC VA: 0x1573CEC
	private bool PositionsCanSwap(TacticsPlayer swappingPlayer) { }

	// RVA: 0x1573FC8 Offset: 0x1573FC8 VA: 0x1573FC8
	private Color GetTextColour(Color colour) { }

	// RVA: 0x156F480 Offset: 0x156F480 VA: 0x156F480
	private Color GetOutOfPosition(int playerPos, int x, int y) { }

	// RVA: 0x1574018 Offset: 0x1574018 VA: 0x1574018
	public void SetSubOnImage(bool on) { }

	// RVA: 0x15740A4 Offset: 0x15740A4 VA: 0x15740A4
	public void SetSubOffImage(bool on) { }

	// RVA: 0x1574130 Offset: 0x1574130 VA: 0x1574130
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60C9C Offset: 0xE60C9C VA: 0xE60C9C
	// RVA: 0x15741C8 Offset: 0x15741C8 VA: 0x15741C8
	private bool <MouseUp>b__70_0(RaycastHit2D i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60CAC Offset: 0xE60CAC VA: 0xE60CAC
	// RVA: 0x15742C8 Offset: 0x15742C8 VA: 0x15742C8
	private bool <MouseUp>b__70_3(RaycastHit2D i) { }

	[CompilerGeneratedAttribute] // RVA: 0xE60CBC Offset: 0xE60CBC VA: 0xE60CBC
	// RVA: 0x15743E8 Offset: 0x15743E8 VA: 0x15743E8
	private bool <MouseUp>b__70_4(RaycastHit2D i) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C408 Offset: 0xE3C408 VA: 0xE3C408
[Serializable]
