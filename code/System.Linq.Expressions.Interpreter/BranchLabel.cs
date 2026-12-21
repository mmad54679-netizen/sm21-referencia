// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249038-249085

internal sealed class BranchLabel // TypeDefIndex: 3312
{
	// Fields
	private int _targetIndex; // 0x10
	private int _stackDepth; // 0x14
	private int _continuationStackDepth; // 0x18
	private List<int> _forwardBranchFixups; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA6AEC Offset: 0xDA6AEC VA: 0xDA6AEC
	private int <LabelIndex>k__BackingField; // 0x28

	// Properties
	internal int LabelIndex { get; set; }
	internal bool HasRuntimeLabel { get; }
	internal int TargetIndex { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA95D8 Offset: 0xDA95D8 VA: 0xDA95D8
	// RVA: 0x1D89E14 Offset: 0x1D89E14 VA: 0x1D89E14
	internal int get_LabelIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA95E8 Offset: 0xDA95E8 VA: 0xDA95E8
	// RVA: 0x1D89E1C Offset: 0x1D89E1C VA: 0x1D89E1C
	internal void set_LabelIndex(int value) { }

	// RVA: 0x1D89E24 Offset: 0x1D89E24 VA: 0x1D89E24
	internal bool get_HasRuntimeLabel() { }

	// RVA: 0x1D89E38 Offset: 0x1D89E38 VA: 0x1D89E38
	internal int get_TargetIndex() { }

	// RVA: 0x1D89E40 Offset: 0x1D89E40 VA: 0x1D89E40
	internal RuntimeLabel ToRuntimeLabel() { }

	// RVA: 0x1D89E7C Offset: 0x1D89E7C VA: 0x1D89E7C
	internal void Mark(InstructionList instructions) { }

	// RVA: 0x1D89FD8 Offset: 0x1D89FD8 VA: 0x1D89FD8
	internal void AddBranch(InstructionList instructions, int branchIndex) { }

	// RVA: 0x1D89FB0 Offset: 0x1D89FB0 VA: 0x1D89FB0
	internal void FixupBranch(InstructionList instructions, int branchIndex) { }

	// RVA: 0x1D8A17C Offset: 0x1D8A17C VA: 0x1D8A17C
	public void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
