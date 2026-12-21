// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 299710-299791

public class GridLayoutGroup : LayoutGroup // TypeDefIndex: 4763
{
	// Fields
	[SerializeField] // RVA: 0xDEAFDC Offset: 0xDEAFDC VA: 0xDEAFDC
	protected GridLayoutGroup.Corner m_StartCorner; // 0x58
	[SerializeField] // RVA: 0xDEAFEC Offset: 0xDEAFEC VA: 0xDEAFEC
	protected GridLayoutGroup.Axis m_StartAxis; // 0x5C
	[SerializeField] // RVA: 0xDEAFFC Offset: 0xDEAFFC VA: 0xDEAFFC
	protected Vector2 m_CellSize; // 0x60
	[SerializeField] // RVA: 0xDEB00C Offset: 0xDEB00C VA: 0xDEB00C
	protected Vector2 m_Spacing; // 0x68
	[SerializeField] // RVA: 0xDEB01C Offset: 0xDEB01C VA: 0xDEB01C
	protected GridLayoutGroup.Constraint m_Constraint; // 0x70
	[SerializeField] // RVA: 0xDEB02C Offset: 0xDEB02C VA: 0xDEB02C
	protected int m_ConstraintCount; // 0x74

	// Properties
	public GridLayoutGroup.Corner startCorner { get; set; }
	public GridLayoutGroup.Axis startAxis { get; set; }
	public Vector2 cellSize { get; set; }
	public Vector2 spacing { get; set; }
	public GridLayoutGroup.Constraint constraint { get; set; }
	public int constraintCount { get; set; }

	// Methods

	// RVA: 0x2091410 Offset: 0x2091410 VA: 0x2091410
	public GridLayoutGroup.Corner get_startCorner() { }

	// RVA: 0x2091418 Offset: 0x2091418 VA: 0x2091418
	public void set_startCorner(GridLayoutGroup.Corner value) { }

	// RVA: 0x209147C Offset: 0x209147C VA: 0x209147C
	public GridLayoutGroup.Axis get_startAxis() { }

	// RVA: 0x2091484 Offset: 0x2091484 VA: 0x2091484
	public void set_startAxis(GridLayoutGroup.Axis value) { }

	// RVA: 0x20914E8 Offset: 0x20914E8 VA: 0x20914E8
	public Vector2 get_cellSize() { }

	// RVA: 0x20914F0 Offset: 0x20914F0 VA: 0x20914F0
	public void set_cellSize(Vector2 value) { }

	// RVA: 0x209155C Offset: 0x209155C VA: 0x209155C
	public Vector2 get_spacing() { }

	// RVA: 0x2091564 Offset: 0x2091564 VA: 0x2091564
	public void set_spacing(Vector2 value) { }

	// RVA: 0x20915D0 Offset: 0x20915D0 VA: 0x20915D0
	public GridLayoutGroup.Constraint get_constraint() { }

	// RVA: 0x20915D8 Offset: 0x20915D8 VA: 0x20915D8
	public void set_constraint(GridLayoutGroup.Constraint value) { }

	// RVA: 0x209163C Offset: 0x209163C VA: 0x209163C
	public int get_constraintCount() { }

	// RVA: 0x2091644 Offset: 0x2091644 VA: 0x2091644
	public void set_constraintCount(int value) { }

	// RVA: 0x20916DC Offset: 0x20916DC VA: 0x20916DC
	protected void .ctor() { }

	// RVA: 0x2091788 Offset: 0x2091788 VA: 0x2091788 Slot: 28
	public override void CalculateLayoutInputHorizontal() { }

	// RVA: 0x2091924 Offset: 0x2091924 VA: 0x2091924 Slot: 29
	public override void CalculateLayoutInputVertical() { }

	// RVA: 0x2091B08 Offset: 0x2091B08 VA: 0x2091B08 Slot: 37
	public override void SetLayoutHorizontal() { }

	// RVA: 0x20921A0 Offset: 0x20921A0 VA: 0x20921A0 Slot: 38
	public override void SetLayoutVertical() { }

	// RVA: 0x2091B10 Offset: 0x2091B10 VA: 0x2091B10
	private void SetCellsAlongAxis(int axis) { }
}

// Namespace: 
