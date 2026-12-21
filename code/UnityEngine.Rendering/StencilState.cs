// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280919-281010

public struct StencilState : IEquatable<StencilState> // TypeDefIndex: 4298
{
	// Fields
	private byte m_Enabled; // 0x0
	private byte m_ReadMask; // 0x1
	private byte m_WriteMask; // 0x2
	private byte m_Padding; // 0x3
	private byte m_CompareFunctionFront; // 0x4
	private byte m_PassOperationFront; // 0x5
	private byte m_FailOperationFront; // 0x6
	private byte m_ZFailOperationFront; // 0x7
	private byte m_CompareFunctionBack; // 0x8
	private byte m_PassOperationBack; // 0x9
	private byte m_FailOperationBack; // 0xA
	private byte m_ZFailOperationBack; // 0xB

	// Properties
	public static StencilState defaultValue { get; }
	public bool enabled { get; set; }
	public CompareFunction compareFunctionFront { set; }
	public StencilOp passOperationFront { set; }
	public StencilOp failOperationFront { set; }
	public StencilOp zFailOperationFront { set; }
	public CompareFunction compareFunctionBack { set; }
	public StencilOp passOperationBack { set; }
	public StencilOp failOperationBack { set; }
	public StencilOp zFailOperationBack { set; }

	// Methods

	// RVA: 0x22FC950 Offset: 0x22FC950 VA: 0x22FC950
	public static StencilState get_defaultValue() { }

	// RVA: 0xF554A8 Offset: 0xF554A8 VA: 0xF554A8
	public void .ctor(bool enabled = True, byte readMask = 255, byte writeMask = 255, CompareFunction compareFunction = 8, StencilOp passOperation = 0, StencilOp failOperation = 0, StencilOp zFailOperation = 0) { }

	// RVA: 0xF554DC Offset: 0xF554DC VA: 0xF554DC
	public void .ctor(bool enabled, byte readMask, byte writeMask, CompareFunction compareFunctionFront, StencilOp passOperationFront, StencilOp failOperationFront, StencilOp zFailOperationFront, CompareFunction compareFunctionBack, StencilOp passOperationBack, StencilOp failOperationBack, StencilOp zFailOperationBack) { }

	// RVA: 0xF55508 Offset: 0xF55508 VA: 0xF55508
	public bool get_enabled() { }

	// RVA: 0xF55510 Offset: 0xF55510 VA: 0xF55510
	public void set_enabled(bool value) { }

	// RVA: 0xF5551C Offset: 0xF5551C VA: 0xF5551C
	public void SetCompareFunction(CompareFunction value) { }

	// RVA: 0xF55528 Offset: 0xF55528 VA: 0xF55528
	public void SetPassOperation(StencilOp value) { }

	// RVA: 0xF55534 Offset: 0xF55534 VA: 0xF55534
	public void SetFailOperation(StencilOp value) { }

	// RVA: 0xF55540 Offset: 0xF55540 VA: 0xF55540
	public void SetZFailOperation(StencilOp value) { }

	// RVA: 0xF5554C Offset: 0xF5554C VA: 0xF5554C
	public void set_compareFunctionFront(CompareFunction value) { }

	// RVA: 0xF55554 Offset: 0xF55554 VA: 0xF55554
	public void set_passOperationFront(StencilOp value) { }

	// RVA: 0xF5555C Offset: 0xF5555C VA: 0xF5555C
	public void set_failOperationFront(StencilOp value) { }

	// RVA: 0xF55564 Offset: 0xF55564 VA: 0xF55564
	public void set_zFailOperationFront(StencilOp value) { }

	// RVA: 0xF5556C Offset: 0xF5556C VA: 0xF5556C
	public void set_compareFunctionBack(CompareFunction value) { }

	// RVA: 0xF55574 Offset: 0xF55574 VA: 0xF55574
	public void set_passOperationBack(StencilOp value) { }

	// RVA: 0xF5557C Offset: 0xF5557C VA: 0xF5557C
	public void set_failOperationBack(StencilOp value) { }

	// RVA: 0xF55584 Offset: 0xF55584 VA: 0xF55584
	public void set_zFailOperationBack(StencilOp value) { }

	// RVA: 0xF5558C Offset: 0xF5558C VA: 0xF5558C Slot: 4
	public bool Equals(StencilState other) { }

	// RVA: 0xF55598 Offset: 0xF55598 VA: 0xF55598 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF555A0 Offset: 0xF555A0 VA: 0xF555A0 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
