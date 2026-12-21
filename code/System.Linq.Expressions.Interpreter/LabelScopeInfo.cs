// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 252000-252028

internal sealed class LabelScopeInfo // TypeDefIndex: 3440
{
	// Fields
	private HybridReferenceDictionary<LabelTarget, LabelInfo> _labels; // 0x10
	internal readonly LabelScopeKind Kind; // 0x18
	internal readonly LabelScopeInfo Parent; // 0x20

	// Properties
	internal bool CanJumpInto { get; }

	// Methods

	// RVA: 0x1F60BF8 Offset: 0x1F60BF8 VA: 0x1F60BF8
	internal void .ctor(LabelScopeInfo parent, LabelScopeKind kind) { }

	// RVA: 0x1F60ADC Offset: 0x1F60ADC VA: 0x1F60ADC
	internal bool get_CanJumpInto() { }

	// RVA: 0x1F605D8 Offset: 0x1F605D8 VA: 0x1F605D8
	internal bool ContainsTarget(LabelTarget target) { }

	// RVA: 0x1F60C34 Offset: 0x1F60C34 VA: 0x1F60C34
	internal bool TryGetLabelInfo(LabelTarget target, out LabelInfo info) { }

	// RVA: 0x1F60760 Offset: 0x1F60760 VA: 0x1F60760
	internal void AddLabelInfo(LabelTarget target, LabelInfo info) { }
}

// Namespace: System.Linq.Expressions.Interpreter
