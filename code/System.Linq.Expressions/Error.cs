// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244909-245373

internal static class Error // TypeDefIndex: 3206
{
	// Methods

	// RVA: 0x22C46C4 Offset: 0x22C46C4 VA: 0x22C46C4
	internal static Exception ReducibleMustOverrideReduce() { }

	// RVA: 0x22B1794 Offset: 0x22B1794 VA: 0x22B1794
	internal static Exception ArgCntMustBeGreaterThanNameCnt() { }

	// RVA: 0x22B2410 Offset: 0x22B2410 VA: 0x22B2410
	internal static Exception InvalidMetaObjectCreated(object p0) { }

	// RVA: 0x22B4460 Offset: 0x22B4460 VA: 0x22B4460
	internal static Exception AmbiguousMatchInExpandoObject(object p0) { }

	// RVA: 0x22B4868 Offset: 0x22B4868 VA: 0x22B4868
	internal static Exception SameKeyExistsInExpando(object key) { }

	// RVA: 0x22B5454 Offset: 0x22B5454 VA: 0x22B5454
	internal static Exception KeyDoesNotExistInExpando(object p0) { }

	// RVA: 0x22B619C Offset: 0x22B619C VA: 0x22B619C
	internal static Exception CollectionModifiedWhileEnumerating() { }

	// RVA: 0x22B656C Offset: 0x22B656C VA: 0x22B656C
	internal static Exception CollectionReadOnly() { }

	// RVA: 0x22C4734 Offset: 0x22C4734 VA: 0x22C4734
	internal static Exception MustReduceToDifferent() { }

	// RVA: 0x22B2C18 Offset: 0x22B2C18 VA: 0x22B2C18
	internal static Exception BinderNotCompatibleWithCallSite(object p0, object p1, object p2) { }

	// RVA: 0x22B2FE4 Offset: 0x22B2FE4 VA: 0x22B2FE4
	internal static Exception DynamicBindingNeedsRestrictions(object p0, object p1) { }

	// RVA: 0x22B2EB4 Offset: 0x22B2EB4 VA: 0x22B2EB4
	internal static Exception DynamicObjectResultNotAssignable(object p0, object p1, object p2, object p3) { }

	// RVA: 0x22B2F54 Offset: 0x22B2F54 VA: 0x22B2F54
	internal static Exception DynamicBinderResultNotAssignable(object p0, object p1, object p2) { }

	// RVA: 0x22B2E44 Offset: 0x22B2E44 VA: 0x22B2E44
	internal static Exception BindingCannotBeNull() { }

	// RVA: 0x22C47A4 Offset: 0x22C47A4 VA: 0x22C47A4
	internal static Exception ReducedNotCompatible() { }

	// RVA: 0x22C4814 Offset: 0x22C4814 VA: 0x22C4814
	internal static Exception SetterHasNoParams(string paramName) { }

	// RVA: 0x22C4894 Offset: 0x22C4894 VA: 0x22C4894
	internal static Exception PropertyCannotHaveRefType(string paramName) { }

	// RVA: 0x22C4914 Offset: 0x22C4914 VA: 0x22C4914
	internal static Exception IndexesOfSetGetMustMatch(string paramName) { }

	// RVA: 0x22C4994 Offset: 0x22C4994 VA: 0x22C4994
	internal static Exception TypeParameterIsNotDelegate(object p0) { }

	// RVA: 0x22C4A0C Offset: 0x22C4A0C VA: 0x22C4A0C
	internal static Exception FirstArgumentMustBeCallSite() { }

	// RVA: 0x22C4A7C Offset: 0x22C4A7C VA: 0x22C4A7C
	internal static Exception AccessorsCannotHaveVarArgs(string paramName) { }

	// RVA: 0x22C4AFC Offset: 0x22C4AFC VA: 0x22C4AFC
	private static Exception AccessorsCannotHaveByRefArgs(string paramName) { }

	// RVA: 0x22C4B7C Offset: 0x22C4B7C VA: 0x22C4B7C
	internal static Exception AccessorsCannotHaveByRefArgs(string paramName, int index) { }

	// RVA: 0x22C4C20 Offset: 0x22C4C20 VA: 0x22C4C20
	internal static Exception TypeMustBeDerivedFromSystemDelegate() { }

	// RVA: 0x22C4C90 Offset: 0x22C4C90 VA: 0x22C4C90
	internal static Exception NoOrInvalidRuleProduced() { }

	// RVA: 0x22C4D00 Offset: 0x22C4D00 VA: 0x22C4D00
	internal static Exception BoundsCannotBeLessThanOne(string paramName) { }

	// RVA: 0x22BD23C Offset: 0x22BD23C VA: 0x22BD23C
	internal static Exception TypeMustNotBeByRef(string paramName) { }

	// RVA: 0x22BD2BC Offset: 0x22BD2BC VA: 0x22BD2BC
	internal static Exception TypeMustNotBePointer(string paramName) { }

	// RVA: 0x22C4D80 Offset: 0x22C4D80 VA: 0x22C4D80
	internal static Exception SetterMustBeVoid(string paramName) { }

	// RVA: 0x22C4E00 Offset: 0x22C4E00 VA: 0x22C4E00
	internal static Exception PropertyTypeMustMatchGetter(string paramName) { }

	// RVA: 0x22C4E80 Offset: 0x22C4E80 VA: 0x22C4E80
	internal static Exception PropertyTypeMustMatchSetter(string paramName) { }

	// RVA: 0x22C4F00 Offset: 0x22C4F00 VA: 0x22C4F00
	internal static Exception BothAccessorsMustBeStatic(string paramName) { }

	// RVA: 0x22C4F80 Offset: 0x22C4F80 VA: 0x22C4F80
	internal static Exception OnlyStaticFieldsHaveNullInstance(string paramName) { }

	// RVA: 0x22C5000 Offset: 0x22C5000 VA: 0x22C5000
	internal static Exception OnlyStaticPropertiesHaveNullInstance(string paramName) { }

	// RVA: 0x22C5080 Offset: 0x22C5080 VA: 0x22C5080
	internal static Exception OnlyStaticMethodsHaveNullInstance() { }

	// RVA: 0x22C50F0 Offset: 0x22C50F0 VA: 0x22C50F0
	internal static Exception PropertyTypeCannotBeVoid(string paramName) { }

	// RVA: 0x22C5170 Offset: 0x22C5170 VA: 0x22C5170
	internal static Exception InvalidUnboxType(string paramName) { }

	// RVA: 0x22C51F0 Offset: 0x22C51F0 VA: 0x22C51F0
	internal static Exception ExpressionMustBeWriteable(string paramName) { }

	// RVA: 0x22C5270 Offset: 0x22C5270 VA: 0x22C5270
	internal static Exception ArgumentMustNotHaveValueType(string paramName) { }

	// RVA: 0x22C52F0 Offset: 0x22C52F0 VA: 0x22C52F0
	internal static Exception MustBeReducible() { }

	// RVA: 0x22C5360 Offset: 0x22C5360 VA: 0x22C5360
	internal static Exception LabelMustBeVoidOrHaveExpression(string paramName) { }

	// RVA: 0x22C53E0 Offset: 0x22C53E0 VA: 0x22C53E0
	internal static Exception LabelTypeMustBeVoid(string paramName) { }

	// RVA: 0x22C5460 Offset: 0x22C5460 VA: 0x22C5460
	internal static Exception QuotedExpressionMustBeLambda(string paramName) { }

	// RVA: 0x22C54E0 Offset: 0x22C54E0 VA: 0x22C54E0
	internal static Exception VariableMustNotBeByRef(object p0, object p1, string paramName) { }

	// RVA: 0x22C5570 Offset: 0x22C5570 VA: 0x22C5570
	internal static Exception VariableMustNotBeByRef(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22C55A8 Offset: 0x22C55A8 VA: 0x22C55A8
	private static Exception DuplicateVariable(object p0, string paramName) { }

	// RVA: 0x22C5630 Offset: 0x22C5630 VA: 0x22C5630
	internal static Exception DuplicateVariable(object p0, string paramName, int index) { }

	// RVA: 0x22C5660 Offset: 0x22C5660 VA: 0x22C5660
	internal static Exception FaultCannotHaveCatchOrFinally(string paramName) { }

	// RVA: 0x22C56E0 Offset: 0x22C56E0 VA: 0x22C56E0
	internal static Exception TryMustHaveCatchFinallyOrFault() { }

	// RVA: 0x22C5750 Offset: 0x22C5750 VA: 0x22C5750
	internal static Exception BodyOfCatchMustHaveSameTypeAsBodyOfTry() { }

	// RVA: 0x22C57C0 Offset: 0x22C57C0 VA: 0x22C57C0
	internal static Exception ExtensionNodeMustOverrideProperty(object p0) { }

	// RVA: 0x22C5838 Offset: 0x22C5838 VA: 0x22C5838
	internal static Exception UserDefinedOperatorMustBeStatic(object p0, string paramName) { }

	// RVA: 0x22C58C0 Offset: 0x22C58C0 VA: 0x22C58C0
	internal static Exception UserDefinedOperatorMustNotBeVoid(object p0, string paramName) { }

	// RVA: 0x22C5948 Offset: 0x22C5948 VA: 0x22C5948
	internal static Exception CoercionOperatorNotDefined(object p0, object p1) { }

	// RVA: 0x22C59D0 Offset: 0x22C59D0 VA: 0x22C59D0
	internal static Exception UnaryOperatorNotDefined(object p0, object p1) { }

	// RVA: 0x22C5A58 Offset: 0x22C5A58 VA: 0x22C5A58
	internal static Exception BinaryOperatorNotDefined(object p0, object p1, object p2) { }

	// RVA: 0x22C5AE8 Offset: 0x22C5AE8 VA: 0x22C5AE8
	internal static Exception ReferenceEqualityNotDefined(object p0, object p1) { }

	// RVA: 0x22C5B70 Offset: 0x22C5B70 VA: 0x22C5B70
	internal static Exception OperandTypesDoNotMatchParameters(object p0, object p1) { }

	// RVA: 0x22C5BF8 Offset: 0x22C5BF8 VA: 0x22C5BF8
	internal static Exception OverloadOperatorTypeDoesNotMatchConversionType(object p0, object p1) { }

	// RVA: 0x22C5C80 Offset: 0x22C5C80 VA: 0x22C5C80
	internal static Exception ConversionIsNotSupportedForArithmeticTypes() { }

	// RVA: 0x22C5CF0 Offset: 0x22C5CF0 VA: 0x22C5CF0
	internal static Exception ArgumentTypeCannotBeVoid() { }

	// RVA: 0x22C5D60 Offset: 0x22C5D60 VA: 0x22C5D60
	internal static Exception ArgumentMustBeArray(string paramName) { }

	// RVA: 0x22C5DE0 Offset: 0x22C5DE0 VA: 0x22C5DE0
	internal static Exception ArgumentMustBeBoolean(string paramName) { }

	// RVA: 0x22C5E60 Offset: 0x22C5E60 VA: 0x22C5E60
	private static Exception ArgumentMustBeFieldInfoOrPropertyInfoOrMethod(string paramName) { }

	// RVA: 0x22C5EE0 Offset: 0x22C5EE0 VA: 0x22C5EE0
	internal static Exception ArgumentMustBeFieldInfoOrPropertyInfoOrMethod(string paramName, int index) { }

	// RVA: 0x22C5EF4 Offset: 0x22C5EF4 VA: 0x22C5EF4
	private static Exception ArgumentMustBeInstanceMember(string paramName) { }

	// RVA: 0x22C5F74 Offset: 0x22C5F74 VA: 0x22C5F74
	internal static Exception ArgumentMustBeInstanceMember(string paramName, int index) { }

	// RVA: 0x22C5F88 Offset: 0x22C5F88 VA: 0x22C5F88
	private static Exception ArgumentMustBeInteger(string paramName) { }

	// RVA: 0x22C6008 Offset: 0x22C6008 VA: 0x22C6008
	internal static Exception ArgumentMustBeInteger(string paramName, int index) { }

	// RVA: 0x22C601C Offset: 0x22C601C VA: 0x22C601C
	internal static Exception ArgumentMustBeArrayIndexType(string paramName) { }

	// RVA: 0x22C609C Offset: 0x22C609C VA: 0x22C609C
	internal static Exception ArgumentMustBeSingleDimensionalArrayType(string paramName) { }

	// RVA: 0x22C611C Offset: 0x22C611C VA: 0x22C611C
	internal static Exception ArgumentTypesMustMatch() { }

	// RVA: 0x22C618C Offset: 0x22C618C VA: 0x22C618C
	internal static Exception CannotAutoInitializeValueTypeMemberThroughProperty(object p0) { }

	// RVA: 0x22C6204 Offset: 0x22C6204 VA: 0x22C6204
	internal static Exception IncorrectTypeForTypeAs(object p0, string paramName) { }

	// RVA: 0x22C628C Offset: 0x22C628C VA: 0x22C628C
	internal static Exception CoalesceUsedOnNonNullType() { }

	// RVA: 0x22C62FC Offset: 0x22C62FC VA: 0x22C62FC
	internal static Exception ExpressionTypeCannotInitializeArrayType(object p0, object p1) { }

	// RVA: 0x22C6384 Offset: 0x22C6384 VA: 0x22C6384
	private static Exception ArgumentTypeDoesNotMatchMember(object p0, object p1, string paramName) { }

	// RVA: 0x22C6414 Offset: 0x22C6414 VA: 0x22C6414
	internal static Exception ArgumentTypeDoesNotMatchMember(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22C644C Offset: 0x22C644C VA: 0x22C644C
	private static Exception ArgumentMemberNotDeclOnType(object p0, object p1, string paramName) { }

	// RVA: 0x22C64DC Offset: 0x22C64DC VA: 0x22C64DC
	internal static Exception ArgumentMemberNotDeclOnType(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22C6514 Offset: 0x22C6514 VA: 0x22C6514
	internal static Exception ExpressionTypeDoesNotMatchReturn(object p0, object p1) { }

	// RVA: 0x22C659C Offset: 0x22C659C VA: 0x22C659C
	internal static Exception ExpressionTypeDoesNotMatchAssignment(object p0, object p1) { }

	// RVA: 0x22C6624 Offset: 0x22C6624 VA: 0x22C6624
	internal static Exception ExpressionTypeDoesNotMatchLabel(object p0, object p1) { }

	// RVA: 0x22C66AC Offset: 0x22C66AC VA: 0x22C66AC
	internal static Exception ExpressionTypeNotInvocable(object p0, string paramName) { }

	// RVA: 0x22C6734 Offset: 0x22C6734 VA: 0x22C6734
	internal static Exception InstanceFieldNotDefinedForType(object p0, object p1) { }

	// RVA: 0x22C67BC Offset: 0x22C67BC VA: 0x22C67BC
	internal static Exception FieldInfoNotDefinedForType(object p0, object p1, object p2) { }

	// RVA: 0x22C684C Offset: 0x22C684C VA: 0x22C684C
	internal static Exception IncorrectNumberOfIndexes() { }

	// RVA: 0x22C68BC Offset: 0x22C68BC VA: 0x22C68BC
	internal static Exception IncorrectNumberOfLambdaDeclarationParameters() { }

	// RVA: 0x22C692C Offset: 0x22C692C VA: 0x22C692C
	internal static Exception IncorrectNumberOfMembersForGivenConstructor() { }

	// RVA: 0x22C699C Offset: 0x22C699C VA: 0x22C699C
	internal static Exception IncorrectNumberOfArgumentsForMembers() { }

	// RVA: 0x22C6A0C Offset: 0x22C6A0C VA: 0x22C6A0C
	internal static Exception LambdaTypeMustBeDerivedFromSystemDelegate(string paramName) { }

	// RVA: 0x22C6A8C Offset: 0x22C6A8C VA: 0x22C6A8C
	internal static Exception MemberNotFieldOrProperty(object p0, string paramName) { }

	// RVA: 0x22C6B14 Offset: 0x22C6B14 VA: 0x22C6B14
	internal static Exception MethodContainsGenericParameters(object p0, string paramName) { }

	// RVA: 0x22C6B9C Offset: 0x22C6B9C VA: 0x22C6B9C
	internal static Exception MethodIsGeneric(object p0, string paramName) { }

	// RVA: 0x22C6C24 Offset: 0x22C6C24 VA: 0x22C6C24
	private static Exception MethodNotPropertyAccessor(object p0, object p1, string paramName) { }

	// RVA: 0x22C6CB4 Offset: 0x22C6CB4 VA: 0x22C6CB4
	internal static Exception MethodNotPropertyAccessor(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22C6CEC Offset: 0x22C6CEC VA: 0x22C6CEC
	internal static Exception PropertyDoesNotHaveGetter(object p0, string paramName) { }

	// RVA: 0x22C6D74 Offset: 0x22C6D74 VA: 0x22C6D74
	internal static Exception PropertyDoesNotHaveGetter(object p0, string paramName, int index) { }

	// RVA: 0x22C6DA4 Offset: 0x22C6DA4 VA: 0x22C6DA4
	internal static Exception PropertyDoesNotHaveAccessor(object p0, string paramName) { }

	// RVA: 0x22C6E2C Offset: 0x22C6E2C VA: 0x22C6E2C
	internal static Exception ParameterExpressionNotValidAsDelegate(object p0, object p1) { }

	// RVA: 0x22C6EB4 Offset: 0x22C6EB4 VA: 0x22C6EB4
	internal static Exception PropertyNotDefinedForType(object p0, object p1, string paramName) { }

	// RVA: 0x22C6F44 Offset: 0x22C6F44 VA: 0x22C6F44
	internal static Exception InstancePropertyNotDefinedForType(object p0, object p1, string paramName) { }

	// RVA: 0x22C6FD4 Offset: 0x22C6FD4 VA: 0x22C6FD4
	internal static Exception InstanceAndMethodTypeMismatch(object p0, object p1, object p2) { }

	// RVA: 0x22C7064 Offset: 0x22C7064 VA: 0x22C7064
	internal static Exception UnhandledBinary(object p0, string paramName) { }

	// RVA: 0x22C70EC Offset: 0x22C70EC VA: 0x22C70EC
	internal static Exception UnhandledUnary(object p0, string paramName) { }

	// RVA: 0x22C7174 Offset: 0x22C7174 VA: 0x22C7174
	internal static Exception UserDefinedOpMustHaveConsistentTypes(object p0, object p1) { }

	// RVA: 0x22C71FC Offset: 0x22C71FC VA: 0x22C71FC
	internal static Exception UserDefinedOpMustHaveValidReturnType(object p0, object p1) { }

	// RVA: 0x22C7284 Offset: 0x22C7284 VA: 0x22C7284
	internal static Exception LogicalOperatorMustHaveBooleanOperators(object p0, object p1) { }

	// RVA: 0x22C730C Offset: 0x22C730C VA: 0x22C730C
	internal static Exception MethodWithArgsDoesNotExistOnType(object p0, object p1) { }

	// RVA: 0x22C7394 Offset: 0x22C7394 VA: 0x22C7394
	internal static Exception GenericMethodWithArgsDoesNotExistOnType(object p0, object p1) { }

	// RVA: 0x22C741C Offset: 0x22C741C VA: 0x22C741C
	internal static Exception MethodWithMoreThanOneMatch(object p0, object p1) { }

	// RVA: 0x22C74A4 Offset: 0x22C74A4 VA: 0x22C74A4
	internal static Exception IncorrectNumberOfTypeArgsForFunc(string paramName) { }

	// RVA: 0x22C7524 Offset: 0x22C7524 VA: 0x22C7524
	internal static Exception IncorrectNumberOfTypeArgsForAction(string paramName) { }

	// RVA: 0x22C75A4 Offset: 0x22C75A4 VA: 0x22C75A4
	internal static Exception ArgumentCannotBeOfTypeVoid(string paramName) { }

	// RVA: 0x22B2B0C Offset: 0x22B2B0C VA: 0x22B2B0C
	internal static Exception OutOfRange(string paramName, object p1) { }

	// RVA: 0x22C7624 Offset: 0x22C7624 VA: 0x22C7624
	internal static Exception LabelTargetAlreadyDefined(object p0) { }

	// RVA: 0x22C769C Offset: 0x22C769C VA: 0x22C769C
	internal static Exception LabelTargetUndefined(object p0) { }

	// RVA: 0x22C7714 Offset: 0x22C7714 VA: 0x22C7714
	internal static Exception ControlCannotLeaveFinally() { }

	// RVA: 0x22C7784 Offset: 0x22C7784 VA: 0x22C7784
	internal static Exception ControlCannotLeaveFilterTest() { }

	// RVA: 0x22C77F4 Offset: 0x22C77F4 VA: 0x22C77F4
	internal static Exception AmbiguousJump(object p0) { }

	// RVA: 0x22C786C Offset: 0x22C786C VA: 0x22C786C
	internal static Exception ControlCannotEnterTry() { }

	// RVA: 0x22C78DC Offset: 0x22C78DC VA: 0x22C78DC
	internal static Exception ControlCannotEnterExpression() { }

	// RVA: 0x22C794C Offset: 0x22C794C VA: 0x22C794C
	internal static Exception NonLocalJumpWithValue(object p0) { }

	// RVA: 0x22C79C4 Offset: 0x22C79C4 VA: 0x22C79C4
	internal static Exception InvalidLvalue(ExpressionType p0) { }

	// RVA: 0x22C7A58 Offset: 0x22C7A58 VA: 0x22C7A58
	internal static Exception RethrowRequiresCatch() { }

	// RVA: 0x22C7AC8 Offset: 0x22C7AC8 VA: 0x22C7AC8
	internal static Exception MustRewriteToSameNode(object p0, object p1, object p2) { }

	// RVA: 0x22C7B58 Offset: 0x22C7B58 VA: 0x22C7B58
	internal static Exception MustRewriteChildToSameType(object p0, object p1, object p2) { }

	// RVA: 0x22C7BE8 Offset: 0x22C7BE8 VA: 0x22C7BE8
	internal static Exception MustRewriteWithoutMethod(object p0, object p1) { }

	// RVA: 0x22C0318 Offset: 0x22C0318 VA: 0x22C0318
	internal static Exception ArgumentOutOfRange(string paramName) { }

	// RVA: 0x22C7C70 Offset: 0x22C7C70 VA: 0x22C7C70
	internal static Exception NotSupported() { }

	// RVA: 0x22C7CCC Offset: 0x22C7CCC VA: 0x22C7CCC
	internal static Exception NonStaticConstructorRequired(string paramName) { }

	// RVA: 0x22C7D4C Offset: 0x22C7D4C VA: 0x22C7D4C
	internal static Exception NonAbstractConstructorRequired() { }

	// RVA: 0x22C7DBC Offset: 0x22C7DBC VA: 0x22C7DBC
	internal static Exception InvalidProgram() { }

	// RVA: 0x22C7E18 Offset: 0x22C7E18 VA: 0x22C7E18
	internal static Exception EnumerationIsDone() { }

	// RVA: 0x22C7E88 Offset: 0x22C7E88 VA: 0x22C7E88
	private static Exception TypeContainsGenericParameters(object p0, string paramName) { }

	// RVA: 0x22BD33C Offset: 0x22BD33C VA: 0x22BD33C
	internal static Exception TypeContainsGenericParameters(object p0, string paramName, int index) { }

	// RVA: 0x22C7F10 Offset: 0x22C7F10 VA: 0x22C7F10
	internal static Exception TypeIsGeneric(object p0, string paramName) { }

	// RVA: 0x22BD36C Offset: 0x22BD36C VA: 0x22BD36C
	internal static Exception TypeIsGeneric(object p0, string paramName, int index) { }

	// RVA: 0x22B9B5C Offset: 0x22B9B5C VA: 0x22B9B5C
	internal static Exception IncorrectNumberOfConstructorArguments() { }

	// RVA: 0x22C7F98 Offset: 0x22C7F98 VA: 0x22C7F98
	internal static Exception ExpressionTypeDoesNotMatchMethodParameter(object p0, object p1, object p2, string paramName) { }

	// RVA: 0x22BA088 Offset: 0x22BA088 VA: 0x22BA088
	internal static Exception ExpressionTypeDoesNotMatchMethodParameter(object p0, object p1, object p2, string paramName, int index) { }

	// RVA: 0x22C8038 Offset: 0x22C8038 VA: 0x22C8038
	internal static Exception ExpressionTypeDoesNotMatchParameter(object p0, object p1, string paramName) { }

	// RVA: 0x22BA050 Offset: 0x22BA050 VA: 0x22BA050
	internal static Exception ExpressionTypeDoesNotMatchParameter(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22B9BCC Offset: 0x22B9BCC VA: 0x22B9BCC
	internal static Exception IncorrectNumberOfLambdaArguments() { }

	// RVA: 0x22B9C3C Offset: 0x22B9C3C VA: 0x22B9C3C
	internal static Exception IncorrectNumberOfMethodCallArguments(object p0, string paramName) { }

	// RVA: 0x22C80C8 Offset: 0x22C80C8 VA: 0x22C80C8
	internal static Exception ExpressionTypeDoesNotMatchConstructorParameter(object p0, object p1, string paramName) { }

	// RVA: 0x22BA018 Offset: 0x22BA018 VA: 0x22BA018
	internal static Exception ExpressionTypeDoesNotMatchConstructorParameter(object p0, object p1, string paramName, int index) { }

	// RVA: 0x22C8158 Offset: 0x22C8158 VA: 0x22C8158
	internal static Exception ExpressionMustBeReadable(string paramName) { }

	// RVA: 0x22BA0D8 Offset: 0x22BA0D8 VA: 0x22BA0D8
	internal static Exception ExpressionMustBeReadable(string paramName, int index) { }

	// RVA: 0x22B923C Offset: 0x22B923C VA: 0x22B923C
	internal static Exception InvalidArgumentValue(string paramName) { }

	// RVA: 0x22C81D8 Offset: 0x22C81D8 VA: 0x22C81D8
	internal static Exception InvalidNullValue(Type type, string paramName) { }

	// RVA: 0x22C8260 Offset: 0x22C8260 VA: 0x22C8260
	internal static Exception InvalidTypeException(object value, Type type, string paramName) { }

	// RVA: 0x22C4B90 Offset: 0x22C4B90 VA: 0x22C4B90
	private static string GetParamName(string paramName, int index) { }
}

// Namespace: System.Linq.Expressions
