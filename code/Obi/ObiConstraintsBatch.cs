// namespace: Obi
// kind: class
// source: dump.cs lines 405690-405818

public abstract class ObiConstraintsBatch : IObiConstraintsBatch // TypeDefIndex: 7491
{
	// Fields
	protected ObiConstraintsBatch m_Source; // 0x10
	protected IObiConstraintsBatch m_Dependency; // 0x18
	[HideInInspector] // RVA: 0xE26F6C Offset: 0xE26F6C VA: 0xE26F6C
	[SerializeField] // RVA: 0xE26F6C Offset: 0xE26F6C VA: 0xE26F6C
	protected List<int> m_IDs; // 0x20
	[HideInInspector] // RVA: 0xE26FA4 Offset: 0xE26FA4 VA: 0xE26FA4
	[SerializeField] // RVA: 0xE26FA4 Offset: 0xE26FA4 VA: 0xE26FA4
	protected List<int> m_IDToIndex; // 0x28
	[HideInInspector] // RVA: 0xE26FDC Offset: 0xE26FDC VA: 0xE26FDC
	[SerializeField] // RVA: 0xE26FDC Offset: 0xE26FDC VA: 0xE26FDC
	protected int m_ConstraintCount; // 0x30
	[HideInInspector] // RVA: 0xE27014 Offset: 0xE27014 VA: 0xE27014
	[SerializeField] // RVA: 0xE27014 Offset: 0xE27014 VA: 0xE27014
	protected int m_ActiveConstraintCount; // 0x34
	[HideInInspector] // RVA: 0xE2704C Offset: 0xE2704C VA: 0xE2704C
	[SerializeField] // RVA: 0xE2704C Offset: 0xE2704C VA: 0xE2704C
	protected int m_InitialActiveConstraintCount; // 0x38
	[HideInInspector] // RVA: 0xE27084 Offset: 0xE27084 VA: 0xE27084
	public ObiNativeIntList particleIndices; // 0x40
	[HideInInspector] // RVA: 0xE27094 Offset: 0xE27094 VA: 0xE27094
	public ObiNativeFloatList lambdas; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE270A4 Offset: 0xE270A4 VA: 0xE270A4
	private readonly IObiConstraints <constraints>k__BackingField; // 0x50

	// Properties
	public int constraintCount { get; }
	public int activeConstraintCount { get; set; }
	public virtual int initialActiveConstraintCount { get; set; }
	public abstract Oni.ConstraintType constraintType { get; }
	public IntPtr oniBatch { get; }
	public virtual IConstraintsBatchImpl implementation { get; }
	public virtual IObiConstraints constraints { get; }

	// Methods

	// RVA: 0x19965D4 Offset: 0x19965D4 VA: 0x19965D4 Slot: 4
	public int get_constraintCount() { }

	// RVA: 0x19965DC Offset: 0x19965DC VA: 0x19965DC Slot: 5
	public int get_activeConstraintCount() { }

	// RVA: 0x19965E4 Offset: 0x19965E4 VA: 0x19965E4 Slot: 6
	public void set_activeConstraintCount(int value) { }

	// RVA: 0x19965EC Offset: 0x19965EC VA: 0x19965EC Slot: 24
	public virtual int get_initialActiveConstraintCount() { }

	// RVA: 0x19965F4 Offset: 0x19965F4 VA: 0x19965F4 Slot: 25
	public virtual void set_initialActiveConstraintCount(int value) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract Oni.ConstraintType get_constraintType();

	// RVA: 0x19965FC Offset: 0x19965FC VA: 0x19965FC Slot: 10
	public IntPtr get_oniBatch() { }

	// RVA: 0x199663C Offset: 0x199663C VA: 0x199663C Slot: 27
	public virtual IConstraintsBatchImpl get_implementation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE28838 Offset: 0xE28838 VA: 0xE28838
	// RVA: 0x1996644 Offset: 0x1996644 VA: 0x1996644 Slot: 28
	public virtual IObiConstraints get_constraints() { }

	// RVA: 0x1988310 Offset: 0x1988310 VA: 0x1988310
	public void .ctor(ObiConstraintsBatch source) { }

	// RVA: -1 Offset: -1 Slot: 29
	public abstract IObiConstraintsBatch Clone(IObiConstraints constraints);

	// RVA: -1 Offset: -1 Slot: 30
	protected abstract void SwapConstraints(int sourceIndex, int destIndex);

	// RVA: -1 Offset: -1 Slot: 31
	public abstract void GetParticlesInvolved(int index, List<int> particles);

	// RVA: -1 Offset: -1 Slot: 32
	public abstract void AddToSolver();

	// RVA: -1 Offset: -1 Slot: 33
	public abstract void RemoveFromSolver();

	// RVA: 0x19966EC Offset: 0x19966EC VA: 0x19966EC Slot: 34
	protected virtual void CopyConstraint(ObiConstraintsBatch batch, int constraintIndex) { }

	// RVA: 0x19966F0 Offset: 0x19966F0 VA: 0x19966F0
	private void InnerSwapConstraints(int sourceIndex, int destIndex) { }

	// RVA: 0x1988700 Offset: 0x1988700 VA: 0x1988700
	protected void RegisterConstraint() { }

	// RVA: 0x1988818 Offset: 0x1988818 VA: 0x1988818 Slot: 35
	public virtual void Clear() { }

	// RVA: 0x199682C Offset: 0x199682C VA: 0x199682C
	public int GetConstraintIndex(int constraintId) { }

	// RVA: 0x19968BC Offset: 0x19968BC VA: 0x19968BC
	public bool IsConstraintActive(int index) { }

	// RVA: 0x19968CC Offset: 0x19968CC VA: 0x19968CC Slot: 17
	public bool ActivateConstraint(int constraintIndex) { }

	// RVA: 0x19969F4 Offset: 0x19969F4 VA: 0x19969F4 Slot: 16
	public bool DeactivateConstraint(int constraintIndex) { }

	// RVA: 0x1996B18 Offset: 0x1996B18 VA: 0x1996B18 Slot: 18
	public void DeactivateAllConstraints() { }

	// RVA: 0x1996BEC Offset: 0x1996BEC VA: 0x1996BEC
	public void MoveConstraintToBatch(int constraintIndex, ObiConstraintsBatch destBatch) { }

	// RVA: 0x1996C38 Offset: 0x1996C38 VA: 0x1996C38
	public void RemoveConstraint(int constraintIndex) { }

	// RVA: 0x1996E5C Offset: 0x1996E5C VA: 0x1996E5C Slot: 23
	public void ParticlesSwapped(int index, int newIndex) { }

	// RVA: 0x1996F4C Offset: 0x1996F4C VA: 0x1996F4C Slot: 20
	public void SetDependency(IObiConstraintsBatch dependency) { }

	// RVA: 0x1997140 Offset: 0x1997140 VA: 0x1997140 Slot: 19
	public void SetEnabled(bool enabled) { }
}

// Namespace: Obi
[Serializable]
