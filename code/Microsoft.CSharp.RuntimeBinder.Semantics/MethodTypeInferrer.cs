// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 370542-370744

internal sealed class MethodTypeInferrer // TypeDefIndex: 6577
{
	// Fields
	private readonly SymbolLoader _symbolLoader; // 0x10
	private readonly ExpressionBinder _binder; // 0x18
	private readonly TypeArray _pMethodTypeParameters; // 0x20
	private readonly TypeArray _pClassTypeArguments; // 0x28
	private readonly TypeArray _pMethodFormalParameterTypes; // 0x30
	private readonly ArgInfos _pMethodArguments; // 0x38
	private readonly List<CType>[] _pExactBounds; // 0x40
	private readonly List<CType>[] _pUpperBounds; // 0x48
	private readonly List<CType>[] _pLowerBounds; // 0x50
	private readonly CType[] _pFixedResults; // 0x58
	private MethodTypeInferrer.Dependency[][] _ppDependencies; // 0x60
	private bool _dependenciesDirty; // 0x68

	// Methods

	// RVA: 0x20BBB64 Offset: 0x20BBB64 VA: 0x20BBB64
	public static bool Infer(ExpressionBinder binder, SymbolLoader symbolLoader, MethodSymbol pMethod, TypeArray pClassTypeArguments, TypeArray pMethodFormalParameterTypes, ArgInfos pMethodArguments, out TypeArray ppInferredTypeArguments) { }

	// RVA: 0x20C4208 Offset: 0x20C4208 VA: 0x20C4208
	private void .ctor(ExpressionBinder exprBinder, SymbolLoader symLoader, TypeArray pMethodFormalParameterTypes, ArgInfos pMethodArguments, TypeArray pMethodTypeParameters, TypeArray pClassTypeArguments) { }

	// RVA: 0x20C45C4 Offset: 0x20C45C4 VA: 0x20C45C4
	private TypeArray GetResults() { }

	// RVA: 0x20C4828 Offset: 0x20C4828 VA: 0x20C4828
	private bool IsUnfixed(int iParam) { }

	// RVA: 0x20C486C Offset: 0x20C486C VA: 0x20C486C
	private bool IsUnfixed(TypeParameterType pParam) { }

	// RVA: 0x20C48A4 Offset: 0x20C48A4 VA: 0x20C48A4
	private bool AllFixed() { }

	// RVA: 0x20C4908 Offset: 0x20C4908 VA: 0x20C4908
	private void AddLowerBound(TypeParameterType pParam, CType pBound) { }

	// RVA: 0x20C49F8 Offset: 0x20C49F8 VA: 0x20C49F8
	private void AddUpperBound(TypeParameterType pParam, CType pBound) { }

	// RVA: 0x20C4AE8 Offset: 0x20C4AE8 VA: 0x20C4AE8
	private void AddExactBound(TypeParameterType pParam, CType pBound) { }

	// RVA: 0x20C4BD8 Offset: 0x20C4BD8 VA: 0x20C4BD8
	private bool HasBound(int iParam) { }

	// RVA: 0x20C4CC4 Offset: 0x20C4CC4 VA: 0x20C4CC4
	private TypeArray GetFixedDelegateParameters(AggregateType pDelegateType) { }

	// RVA: 0x20C4458 Offset: 0x20C4458 VA: 0x20C4458
	private bool InferTypeArgs() { }

	// RVA: 0x20C5068 Offset: 0x20C5068 VA: 0x20C5068
	private static bool IsReallyAType(CType pType) { }

	// RVA: 0x20C4ED4 Offset: 0x20C4ED4 VA: 0x20C4ED4
	private void InferTypeArgsFirstPhase() { }

	// RVA: 0x20C502C Offset: 0x20C502C VA: 0x20C502C
	private bool InferTypeArgsSecondPhase() { }

	// RVA: 0x20C5388 Offset: 0x20C5388 VA: 0x20C5388
	private MethodTypeInferrer.NewInferenceResult DoSecondPhase() { }

	// RVA: 0x20C53DC Offset: 0x20C53DC VA: 0x20C53DC
	private void MakeOutputTypeInferences() { }

	// RVA: 0x20C552C Offset: 0x20C552C VA: 0x20C552C
	private MethodTypeInferrer.NewInferenceResult FixNondependentParameters() { }

	// RVA: 0x20C5694 Offset: 0x20C5694 VA: 0x20C5694
	private MethodTypeInferrer.NewInferenceResult FixDependentParameters() { }

	// RVA: 0x20C67BC Offset: 0x20C67BC VA: 0x20C67BC
	private bool DoesInputTypeContain(Expr pSource, CType pDest, TypeParameterType pParam) { }

	// RVA: 0x20C58E8 Offset: 0x20C58E8 VA: 0x20C58E8
	private bool HasUnfixedParamInInputType(Expr pSource, CType pDest) { }

	// RVA: 0x20C68A0 Offset: 0x20C68A0 VA: 0x20C68A0
	private bool DoesOutputTypeContain(Expr pSource, CType pDest, TypeParameterType pParam) { }

	// RVA: 0x20C57FC Offset: 0x20C57FC VA: 0x20C57FC
	private bool HasUnfixedParamInOutputType(Expr pSource, CType pDest) { }

	// RVA: 0x20C698C Offset: 0x20C698C VA: 0x20C698C
	private bool DependsDirectlyOn(int iParam, int jParam) { }

	// RVA: 0x20C51E8 Offset: 0x20C51E8 VA: 0x20C51E8
	private void InitializeDependencies() { }

	// RVA: 0x20C6B4C Offset: 0x20C6B4C VA: 0x20C6B4C
	private bool DependsOn(int iParam, int jParam) { }

	// RVA: 0x20C6CA0 Offset: 0x20C6CA0 VA: 0x20C6CA0
	private bool DependsTransitivelyOn(int iParam, int jParam) { }

	// RVA: 0x20C6B18 Offset: 0x20C6B18 VA: 0x20C6B18
	private void DeduceAllDependencies() { }

	// RVA: 0x20C6D88 Offset: 0x20C6D88 VA: 0x20C6D88
	private bool DeduceDependencies() { }

	// RVA: 0x20C6EA8 Offset: 0x20C6EA8 VA: 0x20C6EA8
	private void SetUnknownsToNotDependent() { }

	// RVA: 0x20C6BD8 Offset: 0x20C6BD8 VA: 0x20C6BD8
	private void SetIndirectsToUnknown() { }

	// RVA: 0x20C6F70 Offset: 0x20C6F70 VA: 0x20C6F70
	private void UpdateDependenciesAfterFix(int iParam) { }

	// RVA: 0x20C5A34 Offset: 0x20C5A34 VA: 0x20C5A34
	private bool DependsOnAny(int iParam) { }

	// RVA: 0x20C6748 Offset: 0x20C6748 VA: 0x20C6748
	private bool AnyDependsOn(int iParam) { }

	// RVA: 0x20C59D4 Offset: 0x20C59D4 VA: 0x20C59D4
	private void OutputTypeInference(Expr pExpr, CType pSource, CType pDest) { }

	// RVA: 0x20C7058 Offset: 0x20C7058 VA: 0x20C7058
	private bool MethodGroupReturnTypeInference(Expr pSource, CType pType) { }

	// RVA: 0x20C50F8 Offset: 0x20C50F8 VA: 0x20C50F8
	private void ExactInference(CType pSource, CType pDest) { }

	// RVA: 0x20C7288 Offset: 0x20C7288 VA: 0x20C7288
	private bool ExactTypeParameterInference(CType pSource, CType pDest) { }

	// RVA: 0x20C733C Offset: 0x20C733C VA: 0x20C733C
	private bool ExactArrayInference(CType pSource, CType pDest) { }

	// RVA: 0x20C7420 Offset: 0x20C7420 VA: 0x20C7420
	private bool ExactNullableInference(CType pSource, CType pDest) { }

	// RVA: 0x20C74D4 Offset: 0x20C74D4 VA: 0x20C74D4
	private bool ExactConstructedInference(CType pSource, CType pDest) { }

	// RVA: 0x20C7590 Offset: 0x20C7590 VA: 0x20C7590
	private void ExactTypeArgumentInference(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x20C5170 Offset: 0x20C5170 VA: 0x20C5170
	private void LowerBoundInference(CType pSource, CType pDest) { }

	// RVA: 0x20C763C Offset: 0x20C763C VA: 0x20C763C
	private bool LowerBoundTypeParameterInference(CType pSource, CType pDest) { }

	// RVA: 0x20C76F0 Offset: 0x20C76F0 VA: 0x20C76F0
	private bool LowerBoundArrayInference(CType pSource, CType pDest) { }

	// RVA: 0x20C789C Offset: 0x20C789C VA: 0x20C789C
	private bool LowerBoundConstructedInference(CType pSource, CType pDest) { }

	// RVA: 0x20C7BC0 Offset: 0x20C7BC0 VA: 0x20C7BC0
	private bool LowerBoundClassInference(CType pSource, AggregateType pDest) { }

	// RVA: 0x20C7CA8 Offset: 0x20C7CA8 VA: 0x20C7CA8
	private bool LowerBoundInterfaceInference(CType pSource, AggregateType pDest) { }

	// RVA: 0x20C79D0 Offset: 0x20C79D0 VA: 0x20C79D0
	private void LowerBoundTypeArgumentInference(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x20C800C Offset: 0x20C800C VA: 0x20C800C
	private void UpperBoundInference(CType pSource, CType pDest) { }

	// RVA: 0x20C8084 Offset: 0x20C8084 VA: 0x20C8084
	private bool UpperBoundTypeParameterInference(CType pSource, CType pDest) { }

	// RVA: 0x20C8138 Offset: 0x20C8138 VA: 0x20C8138
	private bool UpperBoundArrayInference(CType pSource, CType pDest) { }

	// RVA: 0x20C82E4 Offset: 0x20C82E4 VA: 0x20C82E4
	private bool UpperBoundConstructedInference(CType pSource, CType pDest) { }

	// RVA: 0x20C8608 Offset: 0x20C8608 VA: 0x20C8608
	private bool UpperBoundClassInference(AggregateType pSource, CType pDest) { }

	// RVA: 0x20C86F4 Offset: 0x20C86F4 VA: 0x20C86F4
	private bool UpperBoundInterfaceInference(AggregateType pSource, CType pDest) { }

	// RVA: 0x20C8418 Offset: 0x20C8418 VA: 0x20C8418
	private void UpperBoundTypeArgumentInference(AggregateType pSource, AggregateType pDest) { }

	// RVA: 0x20C5AA8 Offset: 0x20C5AA8 VA: 0x20C5AA8
	private bool Fix(int iParam) { }

	// RVA: 0x20C447C Offset: 0x20C447C VA: 0x20C447C
	private bool InferForMethodGroupConversion() { }

	// RVA: 0x20C8A54 Offset: 0x20C8A54 VA: 0x20C8A54
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20C47F0 Offset: 0x20C47F0 VA: 0x20C47F0
	private TypeManager GetTypeManager() { }

	// RVA: 0x20C480C Offset: 0x20C480C VA: 0x20C480C
	private BSYMMGR GetGlobalSymbols() { }
}

// Namespace: 
