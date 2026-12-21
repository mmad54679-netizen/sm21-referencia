// namespace: (global)
// kind: class
// source: dump.cs lines 258488-258531

private class ExpandoObject.MetaExpando : DynamicMetaObject // TypeDefIndex: 3710
{
	// Properties
	public ExpandoObject Value { get; }

	// Methods

	// RVA: 0x22B4FEC Offset: 0x22B4FEC VA: 0x22B4FEC
	public void .ctor(Expression expression, ExpandoObject value) { }

	// RVA: 0x22B6C3C Offset: 0x22B6C3C VA: 0x22B6C3C
	private DynamicMetaObject BindGetOrInvokeMember(DynamicMetaObjectBinder binder, string name, bool ignoreCase, DynamicMetaObject fallback, Func<DynamicMetaObject, DynamicMetaObject> fallbackInvoke) { }

	// RVA: 0x22B75B4 Offset: 0x22B75B4 VA: 0x22B75B4 Slot: 5
	public override DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

	// RVA: 0x22B7654 Offset: 0x22B7654 VA: 0x22B7654 Slot: 9
	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

	// RVA: 0x22B7778 Offset: 0x22B7778 VA: 0x22B7778 Slot: 6
	public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

	[IteratorStateMachineAttribute] // RVA: 0xDA9FAC Offset: 0xDA9FAC VA: 0xDA9FAC
	// RVA: 0x22B7BD0 Offset: 0x22B7BD0 VA: 0x22B7BD0 Slot: 12
	public override IEnumerable<string> GetDynamicMemberNames() { }

	// RVA: 0x22B72F0 Offset: 0x22B72F0 VA: 0x22B72F0
	private DynamicMetaObject AddDynamicTestAndDefer(DynamicMetaObjectBinder binder, ExpandoClass klass, ExpandoClass originalClass, DynamicMetaObject succeeds) { }

	// RVA: 0x22B7B1C Offset: 0x22B7B1C VA: 0x22B7B1C
	private ExpandoClass GetClassEnsureIndex(string name, bool caseInsensitive, ExpandoObject obj, out ExpandoClass klass, out int index) { }

	// RVA: 0x22B7230 Offset: 0x22B7230 VA: 0x22B7230
	private Expression GetLimitedSelf() { }

	// RVA: 0x22B7C88 Offset: 0x22B7C88 VA: 0x22B7C88
	private BindingRestrictions GetRestrictions() { }

	// RVA: 0x22B71CC Offset: 0x22B71CC VA: 0x22B71CC
	public ExpandoObject get_Value() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA6404 Offset: 0xDA6404 VA: 0xDA6404
