// namespace: System
// kind: class
// source: dump.cs lines 3926-4270

internal static class ThrowHelper // TypeDefIndex: 110
{
	// Methods

	// RVA: 0x19BDF70 Offset: 0x19BDF70 VA: 0x19BDF70
	internal static void ThrowArgumentNullException(ExceptionArgument argument) { }

	// RVA: 0x19BDFBC Offset: 0x19BDFBC VA: 0x19BDFBC
	private static Exception CreateArgumentNullException(ExceptionArgument argument) { }

	// RVA: 0x19BE068 Offset: 0x19BE068 VA: 0x19BE068
	internal static void ThrowArrayTypeMismatchException_ArrayTypeMustBeExactMatch(Type type) { }

	// RVA: 0x19BE0B4 Offset: 0x19BE0B4 VA: 0x19BE0B4
	private static Exception CreateArrayTypeMismatchException_ArrayTypeMustBeExactMatch(Type type) { }

	// RVA: 0x19BE138 Offset: 0x19BE138 VA: 0x19BE138
	internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(Type type) { }

	// RVA: 0x19BE184 Offset: 0x19BE184 VA: 0x19BE184
	private static Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(Type type) { }

	// RVA: 0x19BE208 Offset: 0x19BE208 VA: 0x19BE208
	internal static void ThrowIndexOutOfRangeException() { }

	// RVA: 0x19BE24C Offset: 0x19BE24C VA: 0x19BE24C
	private static Exception CreateIndexOutOfRangeException() { }

	// RVA: 0x19BE2A8 Offset: 0x19BE2A8 VA: 0x19BE2A8
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument) { }

	// RVA: 0x19BE2F4 Offset: 0x19BE2F4 VA: 0x19BE2F4
	private static Exception CreateArgumentOutOfRangeException(ExceptionArgument argument) { }

	// RVA: 0x19BE3A0 Offset: 0x19BE3A0 VA: 0x19BE3A0
	internal static void ThrowArgumentOutOfRangeException() { }

	// RVA: 0x19BE488 Offset: 0x19BE488 VA: 0x19BE488
	internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType) { }

	// RVA: 0x19BE580 Offset: 0x19BE580 VA: 0x19BE580
	internal static void ThrowKeyNotFoundException() { }

	// RVA: 0x19BE5E0 Offset: 0x19BE5E0 VA: 0x19BE5E0
	internal static void ThrowArgumentException(ExceptionResource resource) { }

	// RVA: 0x19BE3B4 Offset: 0x19BE3B4 VA: 0x19BE3B4
	internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource) { }

	// RVA: 0x19BE738 Offset: 0x19BE738 VA: 0x19BE738
	internal static void ThrowInvalidOperationException(ExceptionResource resource) { }

	// RVA: 0x19BE7B8 Offset: 0x19BE7B8 VA: 0x19BE7B8
	internal static void ThrowNotSupportedException(ExceptionResource resource) { }

	// RVA: -1 Offset: -1
	internal static void IfNullAndNullsAreIllegalThenThrow<T>(object value, ExceptionArgument argName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C5DB70 Offset: 0x1C5DB70 VA: 0x1C5DB70
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<BidStackData>
	|
	|-RVA: 0x1C5DB84 Offset: 0x1C5DB84 VA: 0x1C5DB84
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ButtonInfo>
	|
	|-RVA: 0x1C5DB98 Offset: 0x1C5DB98 VA: 0x1C5DB98
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CandleChartData.CandleValue>
	|
	|-RVA: 0x1C5DBAC Offset: 0x1C5DBAC VA: 0x1C5DBAC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DoubleVector2>
	|
	|-RVA: 0x1C5DBC0 Offset: 0x1C5DBC0 VA: 0x1C5DBC0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DoubleVector3>
	|
	|-RVA: 0x1C5DBD4 Offset: 0x1C5DBD4 VA: 0x1C5DBD4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<MixedSeriesGenericValue>
	|
	|-RVA: 0x1C5DBE8 Offset: 0x1C5DBE8 VA: 0x1C5DBE8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ChosenLeague.ClubValue>
	|
	|-RVA: 0x1C5DBFC Offset: 0x1C5DBFC VA: 0x1C5DBFC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CameraState.CustomBlendable>
	|
	|-RVA: 0x1C5DC10 Offset: 0x1C5DC10 VA: 0x1C5DC10
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CinemachineClearShot.Pair>
	|
	|-RVA: 0x1C5DC24 Offset: 0x1C5DC24 VA: 0x1C5DC24
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CinemachineStateDrivenCamera.HashPair>
	|
	|-RVA: 0x1C5DC38 Offset: 0x1C5DC38 VA: 0x1C5DC38
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<CupTeamsInfo>
	|
	|-RVA: 0x1C5DC4C Offset: 0x1C5DC4C VA: 0x1C5DC4C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GifImageDesc>
	|
	|-RVA: 0x1C5DC60 Offset: 0x1C5DC60 VA: 0x1C5DC60
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<LeagueWeekNumInfo>
	|
	|-RVA: 0x1C5DC74 Offset: 0x1C5DC74 VA: 0x1C5DC74
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<JsonPosition>
	|
	|-RVA: 0x19334B4 Offset: 0x19334B4 VA: 0x19334B4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<StructMultiKey<object, object>>
	|
	|-RVA: 0x19334C8 Offset: 0x19334C8 VA: 0x19334C8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<BIHNode>
	|
	|-RVA: 0x19334DC Offset: 0x19334DC VA: 0x19334DC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DFNode>
	|
	|-RVA: 0x19334F0 Offset: 0x19334F0 VA: 0x19334F0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<HalfEdgeMesh.Face>
	|
	|-RVA: 0x1933504 Offset: 0x1933504 VA: 0x1933504
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<HalfEdgeMesh.HalfEdge>
	|
	|-RVA: 0x1933518 Offset: 0x1933518 VA: 0x1933518
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<HalfEdgeMesh.Vertex>
	|
	|-RVA: 0x193352C Offset: 0x193352C VA: 0x193352C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<StructuralConstraint>
	|
	|-RVA: 0x1933540 Offset: 0x1933540 VA: 0x1933540
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PlayerConcernDebug.ClubConcernCount>
	|
	|-RVA: 0x1933554 Offset: 0x1933554 VA: 0x1933554
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<SQLiteConnection.IndexedColumn>
	|
	|-RVA: 0x1933568 Offset: 0x1933568 VA: 0x1933568
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<bool>
	|
	|-RVA: 0x193357C Offset: 0x193357C VA: 0x193357C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<byte>
	|
	|-RVA: 0x1933590 Offset: 0x1933590 VA: 0x1933590
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<char>
	|
	|-RVA: 0x19335A4 Offset: 0x19335A4 VA: 0x19335A4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DictionaryEntry>
	|
	|-RVA: 0x19335B8 Offset: 0x19335B8 VA: 0x19335B8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<DateTime, object>>
	|
	|-RVA: 0x19335CC Offset: 0x19335CC VA: 0x19335CC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<short, object>>
	|
	|-RVA: 0x19335E0 Offset: 0x19335E0 VA: 0x19335E0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, byte>>
	|
	|-RVA: 0x19335F4 Offset: 0x19335F4 VA: 0x19335F4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, DateTime>>
	|
	|-RVA: 0x1933608 Offset: 0x1933608 VA: 0x1933608
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, short>>
	|
	|-RVA: 0x193361C Offset: 0x193361C VA: 0x193361C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, int>>
	|
	|-RVA: 0x1933630 Offset: 0x1933630 VA: 0x1933630
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, object>>
	|
	|-RVA: 0x1933644 Offset: 0x1933644 VA: 0x1933644
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<int, float>>
	|
	|-RVA: 0x1933658 Offset: 0x1933658 VA: 0x1933658
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, object>>
	|
	|-RVA: 0x193366C Offset: 0x193366C VA: 0x193366C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<object, float>>
	|
	|-RVA: 0x1933680 Offset: 0x1933680 VA: 0x1933680
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<KeyValuePair<float, int>>
	|
	|-RVA: 0x1933694 Offset: 0x1933694 VA: 0x1933694
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DateTime>
	|
	|-RVA: 0x19336A8 Offset: 0x19336A8 VA: 0x19336A8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<DateTimeOffset>
	|
	|-RVA: 0x19336BC Offset: 0x19336BC VA: 0x19336BC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Decimal>
	|
	|-RVA: 0x19336D0 Offset: 0x19336D0 VA: 0x19336D0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<double>
	|
	|-RVA: 0x19336E4 Offset: 0x19336E4 VA: 0x19336E4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ZipGenericExtraField>
	|
	|-RVA: 0x19336F8 Offset: 0x19336F8 VA: 0x19336F8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<short>
	|
	|-RVA: 0x193370C Offset: 0x193370C VA: 0x193370C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<int>
	|
	|-RVA: 0x1933720 Offset: 0x1933720 VA: 0x1933720
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Int32Enum>
	|
	|-RVA: 0x1933734 Offset: 0x1933734 VA: 0x1933734
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<long>
	|
	|-RVA: 0x1933748 Offset: 0x1933748 VA: 0x1933748
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntPtr>
	|
	|-RVA: 0x193375C Offset: 0x193375C VA: 0x193375C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<InterpretedFrameInfo>
	|
	|-RVA: 0x1933770 Offset: 0x1933770 VA: 0x1933770
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<object>
	|
	|-RVA: 0x1933774 Offset: 0x1933774 VA: 0x1933774
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<sbyte>
	|
	|-RVA: 0x1933788 Offset: 0x1933788 VA: 0x1933788
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<float>
	|
	|-RVA: 0x193379C Offset: 0x193379C VA: 0x193379C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TimeSpan>
	|
	|-RVA: 0x19337B0 Offset: 0x19337B0 VA: 0x19337B0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ushort>
	|
	|-RVA: 0x19337C4 Offset: 0x19337C4 VA: 0x19337C4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<uint>
	|
	|-RVA: 0x19337D8 Offset: 0x19337D8 VA: 0x19337D8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ulong>
	|
	|-RVA: 0x19337EC Offset: 0x19337EC VA: 0x19337EC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ValueTuple<int, object>>
	|
	|-RVA: 0x1933800 Offset: 0x1933800 VA: 0x1933800
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ValueTuple<object, ValueTuple<object, int>>>
	|
	|-RVA: 0x1933814 Offset: 0x1933814 VA: 0x1933814
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RangePositionInfo>
	|
	|-RVA: 0x1933828 Offset: 0x1933828 VA: 0x1933828
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<XmlSchemaObjectTable.XmlSchemaObjectEntry>
	|
	|-RVA: 0x193383C Offset: 0x193383C VA: 0x193383C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TexturePacker.SpriteData>
	|
	|-RVA: 0x1933850 Offset: 0x1933850 VA: 0x1933850
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Settings.NotificationProfile>
	|
	|-RVA: 0x1933864 Offset: 0x1933864 VA: 0x1933864
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AnimatorClipInfo>
	|
	|-RVA: 0x1933878 Offset: 0x1933878 VA: 0x1933878
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<BeforeRenderHelper.OrderBlock>
	|
	|-RVA: 0x193388C Offset: 0x193388C VA: 0x193388C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Color32>
	|
	|-RVA: 0x19338A0 Offset: 0x19338A0 VA: 0x19338A0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Color>
	|
	|-RVA: 0x19338B4 Offset: 0x19338B4 VA: 0x19338B4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RaycastResult>
	|
	|-RVA: 0x19338C8 Offset: 0x19338C8 VA: 0x19338C8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RenderGraphMutableResource>
	|
	|-RVA: 0x19338DC Offset: 0x19338DC VA: 0x19338DC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RenderGraphResource>
	|
	|-RVA: 0x19338F0 Offset: 0x19338F0 VA: 0x19338F0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ContourVertex>
	|
	|-RVA: 0x1933904 Offset: 0x1933904 VA: 0x1933904
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ShadowUtility.Edge>
	|
	|-RVA: 0x1933918 Offset: 0x1933918 VA: 0x1933918
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GradientAlphaKey>
	|
	|-RVA: 0x193392C Offset: 0x193392C VA: 0x193392C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GradientColorKey>
	|
	|-RVA: 0x1933940 Offset: 0x1933940 VA: 0x1933940
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Matrix4x4>
	|
	|-RVA: 0x1933954 Offset: 0x1933954 VA: 0x1933954
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Playable>
	|
	|-RVA: 0x1933968 Offset: 0x1933968 VA: 0x1933968
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<PlayableBinding>
	|
	|-RVA: 0x193397C Offset: 0x193397C VA: 0x193397C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Quaternion>
	|
	|-RVA: 0x1933990 Offset: 0x1933990 VA: 0x1933990
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<RaycastHit2D>
	|
	|-RVA: 0x19339A4 Offset: 0x19339A4 VA: 0x19339A4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<ShaderTagId>
	|
	|-RVA: 0x19339B8 Offset: 0x19339B8 VA: 0x19339B8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<GlyphRect>
	|
	|-RVA: 0x19339CC Offset: 0x19339CC VA: 0x19339CC
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<AnimationOutputWeightProcessor.WeightInfo>
	|
	|-RVA: 0x19339E0 Offset: 0x19339E0 VA: 0x19339E0
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntervalTreeNode>
	|
	|-RVA: 0x19339F4 Offset: 0x19339F4 VA: 0x19339F4
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<IntervalTree.Entry<object>>
	|
	|-RVA: 0x1933A08 Offset: 0x1933A08 VA: 0x1933A08
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TimeNotificationBehaviour.NotificationEntry>
	|
	|-RVA: 0x1933A1C Offset: 0x1933A1C VA: 0x1933A1C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UICharInfo>
	|
	|-RVA: 0x1933A30 Offset: 0x1933A30 VA: 0x1933A30
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UILineInfo>
	|
	|-RVA: 0x1933A44 Offset: 0x1933A44 VA: 0x1933A44
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UIVertex>
	|
	|-RVA: 0x1933A58 Offset: 0x1933A58 VA: 0x1933A58
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<UnitySynchronizationContext.WorkRequest>
	|
	|-RVA: 0x1933A6C Offset: 0x1933A6C VA: 0x1933A6C
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector2>
	|
	|-RVA: 0x1933A80 Offset: 0x1933A80 VA: 0x1933A80
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector3>
	|
	|-RVA: 0x1933A94 Offset: 0x1933A94 VA: 0x1933A94
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<Vector4>
	|
	|-RVA: 0x1933AA8 Offset: 0x1933AA8 VA: 0x1933AA8
	|-ThrowHelper.IfNullAndNullsAreIllegalThenThrow<paragraph>
	*/

	// RVA: 0x19BE6CC Offset: 0x19BE6CC VA: 0x19BE6CC
	internal static string GetArgumentName(ExceptionArgument argument) { }

	// RVA: 0x19BE660 Offset: 0x19BE660 VA: 0x19BE660
	internal static string GetResourceName(ExceptionResource resource) { }
}

// Namespace: System
[Serializable]
