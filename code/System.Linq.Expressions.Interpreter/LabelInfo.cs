// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251901-251964

internal sealed class LabelInfo // TypeDefIndex: 3437
{
	// Fields
	private readonly LabelTarget _node; // 0x10
	private BranchLabel _label; // 0x18
	private object _definitions; // 0x20
	private readonly List<LabelScopeInfo> _references; // 0x28
	private bool _acrossBlockJump; // 0x30

	// Properties
	private bool HasDefinitions { get; }
	private bool HasMultipleDefinitions { get; }

	// Methods

	// RVA: 0x1F6002C Offset: 0x1F6002C VA: 0x1F6002C
	internal void .ctor(LabelTarget node) { }

	// RVA: 0x1F600B0 Offset: 0x1F600B0 VA: 0x1F600B0
	internal BranchLabel GetLabel(LightCompiler compiler) { }

	// RVA: 0x1F60114 Offset: 0x1F60114 VA: 0x1F60114
	internal void Reference(LabelScopeInfo block) { }

	// RVA: 0x1F6042C Offset: 0x1F6042C VA: 0x1F6042C
	internal void Define(LabelScopeInfo block) { }

	// RVA: 0x1F601B0 Offset: 0x1F601B0 VA: 0x1F601B0
	private void ValidateJump(LabelScopeInfo reference) { }

	// RVA: 0x1F60AEC Offset: 0x1F60AEC VA: 0x1F60AEC
	internal void ValidateFinish() { }

	// RVA: 0x1F600D4 Offset: 0x1F600D4 VA: 0x1F600D4
	private void EnsureLabel(LightCompiler compiler) { }

	// RVA: 0x1F60884 Offset: 0x1F60884 VA: 0x1F60884
	private bool DefinedIn(LabelScopeInfo scope) { }

	// RVA: 0x1F601A0 Offset: 0x1F601A0 VA: 0x1F601A0
	private bool get_HasDefinitions() { }

	// RVA: 0x1F6094C Offset: 0x1F6094C VA: 0x1F6094C
	private LabelScopeInfo FirstDefinition() { }

	// RVA: 0x1F6064C Offset: 0x1F6064C VA: 0x1F6064C
	private void AddDefinition(LabelScopeInfo scope) { }

	// RVA: 0x1F60800 Offset: 0x1F60800 VA: 0x1F60800
	private bool get_HasMultipleDefinitions() { }

	// RVA: -1 Offset: -1
	internal static T CommonNode<T>(T first, T second, Func<T, T> parent) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17225CC Offset: 0x17225CC VA: 0x17225CC
	|-LabelInfo.CommonNode<LabelScopeInfo>
	|-LabelInfo.CommonNode<object>
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA607C Offset: 0xDA607C VA: 0xDA607C
[Serializable]
