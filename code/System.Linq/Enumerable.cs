// namespace: System.Linq
// kind: class
// source: dump.cs lines 228813-231113

public static class Enumerable // TypeDefIndex: 3089
{
	// Methods

	[ExtensionAttribute] // RVA: 0xDA6CCC Offset: 0xDA6CCC VA: 0xDA6CCC
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Where<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x132987C Offset: 0x132987C VA: 0x132987C
	|-Enumerable.Where<BaseScrollableCategoryData>
	|-Enumerable.Where<GraphData.CategoryData>
	|-Enumerable.Where<ChosenLeague>
	|-Enumerable.Where<ClubScheduleInfo>
	|-Enumerable.Where<CompClubObjective>
	|-Enumerable.Where<ContinentalComp>
	|-Enumerable.Where<Cup>
	|-Enumerable.Where<FinancialObjective>
	|-Enumerable.Where<Participant>
	|-Enumerable.Where<GrowthObjective>
	|-Enumerable.Where<MainChallenge>
	|-Enumerable.Where<Message>
	|-Enumerable.Where<OptionalChallenge>
	|-Enumerable.Where<PromiseResponseOption>
	|-Enumerable.Where<PromotionLog>
	|-Enumerable.Where<TableMapping.Column>
	|-Enumerable.Where<int[]>
	|-Enumerable.Where<IGrouping<short, short>>
	|-Enumerable.Where<ConstructorInfo>
	|-Enumerable.Where<FieldInfo>
	|-Enumerable.Where<MemberInfo>
	|-Enumerable.Where<MethodInfo>
	|-Enumerable.Where<PropertyInfo>
	|-Enumerable.Where<string>
	|-Enumerable.Where<Type>
	|-Enumerable.Where<Transfer>
	|-Enumerable.Where<TransferBid>
	|-Enumerable.Where<Trophy>
	|-Enumerable.Where<PlayerEditorConnectionEvents.MessageTypeSubscribers>
	|-Enumerable.Where<GooglePurchase>
	|-Enumerable.Where<ProductDefinition>
	|-Enumerable.Where<GraphicRaycaster>
	|-Enumerable.Where<Toggle>
	|-Enumerable.Where<object>
	|
	|-RVA: 0x1328070 Offset: 0x1328070 VA: 0x1328070
	|-Enumerable.Where<CandleChartData.CandleValue>
	|
	|-RVA: 0x132831C Offset: 0x132831C VA: 0x132831C
	|-Enumerable.Where<bool>
	|
	|-RVA: 0x13285C8 Offset: 0x13285C8 VA: 0x13285C8
	|-Enumerable.Where<KeyValuePair<short, Club>>
	|-Enumerable.Where<KeyValuePair<short, object>>
	|
	|-RVA: 0x1328DCC Offset: 0x1328DCC VA: 0x1328DCC
	|-Enumerable.Where<KeyValuePair<int, ContinentalComp>>
	|-Enumerable.Where<KeyValuePair<int, CountryData>>
	|-Enumerable.Where<KeyValuePair<int, CupData>>
	|-Enumerable.Where<KeyValuePair<int, LeagueData>>
	|-Enumerable.Where<KeyValuePair<int, PlayerData>>
	|-Enumerable.Where<KeyValuePair<int, StatContainer>>
	|-Enumerable.Where<KeyValuePair<int, object>>
	|
	|-RVA: 0x1328874 Offset: 0x1328874 VA: 0x1328874
	|-Enumerable.Where<KeyValuePair<int, short>>
	|
	|-RVA: 0x1328B20 Offset: 0x1328B20 VA: 0x1328B20
	|-Enumerable.Where<KeyValuePair<int, int>>
	|
	|-RVA: 0x1329078 Offset: 0x1329078 VA: 0x1329078
	|-Enumerable.Where<KeyValuePair<string, SeasonHistory>>
	|-Enumerable.Where<KeyValuePair<string, JSONNode>>
	|-Enumerable.Where<KeyValuePair<string, JSONNode>>
	|-Enumerable.Where<KeyValuePair<object, object>>
	|
	|-RVA: 0x1329324 Offset: 0x1329324 VA: 0x1329324
	|-Enumerable.Where<short>
	|
	|-RVA: 0x13295D0 Offset: 0x13295D0 VA: 0x13295D0
	|-Enumerable.Where<int>
	|
	|-RVA: 0x1329B28 Offset: 0x1329B28 VA: 0x1329B28
	|-Enumerable.Where<float>
	|
	|-RVA: 0x1329DD4 Offset: 0x1329DD4 VA: 0x1329DD4
	|-Enumerable.Where<RaycastHit2D>
	|
	|-RVA: 0x132A080 Offset: 0x132A080 VA: 0x132A080
	|-Enumerable.Where<paragraph>
	*/

	[ExtensionAttribute] // RVA: 0xDA6CDC Offset: 0xDA6CDC VA: 0xDA6CDC
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EAB54 Offset: 0x18EAB54 VA: 0x18EAB54
	|-Enumerable.Select<ButtonInfo, ButtonInfo>
	|
	|-RVA: 0x132428C Offset: 0x132428C VA: 0x132428C
	|-Enumerable.Select<CareerEntryList, IGrouping<short, CareerEntry>>
	|-Enumerable.Select<BaseScrollableCategoryData, CandleChartData.CategoryData>
	|-Enumerable.Select<BaseScrollableCategoryData, GraphData.CategoryData>
	|-Enumerable.Select<ChartDataColumn, string>
	|-Enumerable.Select<ChartDataRow, string>
	|-Enumerable.Select<Participant, string>
	|-Enumerable.Select<MultiplayerParticipant, Participant>
	|-Enumerable.Select<MessageResponse, MessageResponse>
	|-Enumerable.Select<JProperty, string>
	|-Enumerable.Select<JsonProperty, string>
	|-Enumerable.Select<PlayerAwardRec, PlayerAwardContainer>
	|-Enumerable.Select<BaseTableQuery.Ordering, string>
	|-Enumerable.Select<TableMapping.Column, object>
	|-Enumerable.Select<TableMapping.Column, string>
	|-Enumerable.Select<DynamicMetaObject, Expression>
	|-Enumerable.Select<object, Type>
	|-Enumerable.Select<FieldInfo, VolumeParameter>
	|-Enumerable.Select<ParameterInfo, Type>
	|-Enumerable.Select<InternalsVisibleToAttribute, AssemblyName>
	|-Enumerable.Select<EnumMemberAttribute, string>
	|-Enumerable.Select<string, NativeAppIdentifier>
	|-Enumerable.Select<string, string>
	|-Enumerable.Select<string, GUIContent>
	|-Enumerable.Select<TextStringDictionary, TextStringDictionary>
	|-Enumerable.Select<GUIContent, string>
	|-Enumerable.Select<ProductDefinition, string>
	|-Enumerable.Select<ProductDefinition, WinProductDescription>
	|-Enumerable.Select<ProductDefinition, Product>
	|-Enumerable.Select<object, object>
	|
	|-RVA: 0x1323A40 Offset: 0x1323A40 VA: 0x1323A40
	|-Enumerable.Select<ChallengeCompleted, int>
	|-Enumerable.Select<int[], int>
	|-Enumerable.Select<object, int>
	|
	|-RVA: 0x18EAE18 Offset: 0x18EAE18 VA: 0x18EAE18
	|-Enumerable.Select<DoubleVector3, Vector3>
	|
	|-RVA: 0x18EB0DC Offset: 0x18EB0DC VA: 0x18EB0DC
	|-Enumerable.Select<DoubleVector3, Vector4>
	|
	|-RVA: 0x13245EC Offset: 0x13245EC VA: 0x13245EC
	|-Enumerable.Select<ClubScheduleInfo, float>
	|-Enumerable.Select<object, float>
	|
	|-RVA: 0x1323FC8 Offset: 0x1323FC8 VA: 0x1323FC8
	|-Enumerable.Select<MultiplayerParticipant, IntPtr>
	|-Enumerable.Select<NativeAppIdentifier, IntPtr>
	|-Enumerable.Select<object, IntPtr>
	|
	|-RVA: 0x132377C Offset: 0x132377C VA: 0x132377C
	|-Enumerable.Select<PlayerData, short>
	|-Enumerable.Select<IGrouping<short, short>, short>
	|-Enumerable.Select<object, short>
	|
	|-RVA: 0x1323D04 Offset: 0x1323D04 VA: 0x1323D04
	|-Enumerable.Select<PromiseResponseOption, ResponseEffectID>
	|-Enumerable.Select<object, Int32Enum>
	|
	|-RVA: 0x18EB3A0 Offset: 0x18EB3A0 VA: 0x18EB3A0
	|-Enumerable.Select<bool, string>
	|-Enumerable.Select<bool, object>
	|
	|-RVA: 0x1321388 Offset: 0x1321388 VA: 0x1321388
	|-Enumerable.Select<KeyValuePair<int, CountryData>, int>
	|-Enumerable.Select<KeyValuePair<int, PlayerData>, int>
	|-Enumerable.Select<KeyValuePair<int, object>, int>
	|
	|-RVA: 0x1320B3C Offset: 0x1320B3C VA: 0x1320B3C
	|-Enumerable.Select<KeyValuePair<int, byte>, byte>
	|
	|-RVA: 0x1320E00 Offset: 0x1320E00 VA: 0x1320E00
	|-Enumerable.Select<KeyValuePair<int, byte>, int>
	|
	|-RVA: 0x132164C Offset: 0x132164C VA: 0x132164C
	|-Enumerable.Select<KeyValuePair<int, float>, int>
	|
	|-RVA: 0x1321910 Offset: 0x1321910 VA: 0x1321910
	|-Enumerable.Select<KeyValuePair<string, BaseScrollableCategoryData>, KeyValuePair<string, CandleChartData.CategoryData>>
	|-Enumerable.Select<KeyValuePair<string, BaseScrollableCategoryData>, KeyValuePair<string, GraphData.CategoryData>>
	|-Enumerable.Select<KeyValuePair<object, object>, KeyValuePair<object, object>>
	|
	|-RVA: 0x132215C Offset: 0x132215C VA: 0x132215C
	|-Enumerable.Select<double, double>
	|
	|-RVA: 0x1322420 Offset: 0x1322420 VA: 0x1322420
	|-Enumerable.Select<double, float>
	|
	|-RVA: 0x13229A8 Offset: 0x13229A8 VA: 0x13229A8
	|-Enumerable.Select<int, StadiumPiece>
	|-Enumerable.Select<int, string>
	|-Enumerable.Select<int, object>
	|
	|-RVA: 0x13226E4 Offset: 0x13226E4 VA: 0x13226E4
	|-Enumerable.Select<int, int>
	|
	|-RVA: 0x1322F30 Offset: 0x1322F30 VA: 0x1322F30
	|-Enumerable.Select<IntPtr, NativeEvent>
	|-Enumerable.Select<IntPtr, object>
	|
	|-RVA: 0x13234B8 Offset: 0x13234B8 VA: 0x13234B8
	|-Enumerable.Select<IGrouping<short, KeyValuePair<short, CareerEntry>>, KeyValuePair<short, CareerEntry>>
	|-Enumerable.Select<object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1324B74 Offset: 0x1324B74 VA: 0x1324B74
	|-Enumerable.Select<float, double>
	|
	|-RVA: 0x1324E38 Offset: 0x1324E38 VA: 0x1324E38
	|-Enumerable.Select<float, int>
	|
	|-RVA: 0x13231F4 Offset: 0x13231F4 VA: 0x13231F4
	|-Enumerable.Select<string, byte>
	|-Enumerable.Select<object, byte>
	|
	|-RVA: 0x1325234 Offset: 0x1325234 VA: 0x1325234
	|-Enumerable.Select<ContourVertex, Color>
	|
	|-RVA: 0x13254F8 Offset: 0x13254F8 VA: 0x13254F8
	|-Enumerable.Select<ContourVertex, Vector3>
	|
	|-RVA: 0x13248B0 Offset: 0x13248B0 VA: 0x13248B0
	|-Enumerable.Select<Transform, Vector3>
	|-Enumerable.Select<object, Vector3>
	|
	|-RVA: 0x13257BC Offset: 0x13257BC VA: 0x13257BC
	|-Enumerable.Select<Vector2, Vector3>
	|
	|-RVA: 0x1325A80 Offset: 0x1325A80 VA: 0x1325A80
	|-Enumerable.Select<Vector3, Vector4>
	|
	|-RVA: 0x18EB700 Offset: 0x18EB700 VA: 0x18EB700
	|-Enumerable.Select<DictionaryEntry, KeyValuePair<object, object>>
	|
	|-RVA: 0x13210C4 Offset: 0x13210C4 VA: 0x13210C4
	|-Enumerable.Select<KeyValuePair<int, int>, int>
	|
	|-RVA: 0x1321BD4 Offset: 0x1321BD4 VA: 0x1321BD4
	|-Enumerable.Select<KeyValuePair<object, object>, int>
	|
	|-RVA: 0x1321E98 Offset: 0x1321E98 VA: 0x1321E98
	|-Enumerable.Select<KeyValuePair<object, object>, object>
	|
	|-RVA: 0x1322C6C Offset: 0x1322C6C VA: 0x1322C6C
	|-Enumerable.Select<int, float>
	*/

	[ExtensionAttribute] // RVA: 0xDA6CEC Offset: 0xDA6CEC VA: 0xDA6CEC
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EB664 Offset: 0x18EB664 VA: 0x18EB664
	|-Enumerable.Select<char, string>
	|-Enumerable.Select<char, object>
	|
	|-RVA: 0x13250FC Offset: 0x13250FC VA: 0x13250FC
	|-Enumerable.Select<float, int>
	|
	|-RVA: 0x1325198 Offset: 0x1325198 VA: 0x1325198
	|-Enumerable.Select<float, float>
	|
	|-RVA: 0x1324550 Offset: 0x1324550 VA: 0x1324550
	|-Enumerable.Select<object, object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6CFC Offset: 0xDA6CFC VA: 0xDA6CFC
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> SelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1325D44 Offset: 0x1325D44 VA: 0x1325D44
	|-Enumerable.SelectIterator<char, object>
	|
	|-RVA: 0x1325DBC Offset: 0x1325DBC VA: 0x1325DBC
	|-Enumerable.SelectIterator<object, object>
	|
	|-RVA: 0x1325E34 Offset: 0x1325E34 VA: 0x1325E34
	|-Enumerable.SelectIterator<float, int>
	|
	|-RVA: 0x1325EAC Offset: 0x1325EAC VA: 0x1325EAC
	|-Enumerable.SelectIterator<float, float>
	*/

	// RVA: -1 Offset: -1
	private static Func<TSource, bool> CombinePredicates<TSource>(Func<TSource, bool> predicate1, Func<TSource, bool> predicate2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C94F50 Offset: 0x1C94F50 VA: 0x1C94F50
	|-Enumerable.CombinePredicates<ButtonInfo>
	|
	|-RVA: 0x1C94FFC Offset: 0x1C94FFC VA: 0x1C94FFC
	|-Enumerable.CombinePredicates<CandleChartData.CandleValue>
	|
	|-RVA: 0x1C950A8 Offset: 0x1C950A8 VA: 0x1C950A8
	|-Enumerable.CombinePredicates<bool>
	|
	|-RVA: 0x1C95154 Offset: 0x1C95154 VA: 0x1C95154
	|-Enumerable.CombinePredicates<byte>
	|
	|-RVA: 0x1C95200 Offset: 0x1C95200 VA: 0x1C95200
	|-Enumerable.CombinePredicates<KeyValuePair<short, object>>
	|
	|-RVA: 0x1C952AC Offset: 0x1C952AC VA: 0x1C952AC
	|-Enumerable.CombinePredicates<KeyValuePair<int, short>>
	|
	|-RVA: 0x1C95358 Offset: 0x1C95358 VA: 0x1C95358
	|-Enumerable.CombinePredicates<KeyValuePair<int, int>>
	|
	|-RVA: 0x1C95404 Offset: 0x1C95404 VA: 0x1C95404
	|-Enumerable.CombinePredicates<KeyValuePair<int, object>>
	|
	|-RVA: 0x1C954B0 Offset: 0x1C954B0 VA: 0x1C954B0
	|-Enumerable.CombinePredicates<KeyValuePair<object, object>>
	|
	|-RVA: 0x1C9555C Offset: 0x1C9555C VA: 0x1C9555C
	|-Enumerable.CombinePredicates<double>
	|
	|-RVA: 0x1C95608 Offset: 0x1C95608 VA: 0x1C95608
	|-Enumerable.CombinePredicates<short>
	|
	|-RVA: 0x1C956B4 Offset: 0x1C956B4 VA: 0x1C956B4
	|-Enumerable.CombinePredicates<int>
	|
	|-RVA: 0x1C95760 Offset: 0x1C95760 VA: 0x1C95760
	|-Enumerable.CombinePredicates<Int32Enum>
	|
	|-RVA: 0x1C9580C Offset: 0x1C9580C VA: 0x1C9580C
	|-Enumerable.CombinePredicates<IntPtr>
	|
	|-RVA: 0x1C958B8 Offset: 0x1C958B8 VA: 0x1C958B8
	|-Enumerable.CombinePredicates<object>
	|
	|-RVA: 0x1C95964 Offset: 0x1C95964 VA: 0x1C95964
	|-Enumerable.CombinePredicates<float>
	|
	|-RVA: 0x1C95A10 Offset: 0x1C95A10 VA: 0x1C95A10
	|-Enumerable.CombinePredicates<Color>
	|
	|-RVA: 0x1C95ABC Offset: 0x1C95ABC VA: 0x1C95ABC
	|-Enumerable.CombinePredicates<RaycastHit2D>
	|
	|-RVA: 0x1C95B68 Offset: 0x1C95B68 VA: 0x1C95B68
	|-Enumerable.CombinePredicates<Vector3>
	|
	|-RVA: 0x1C95C14 Offset: 0x1C95C14 VA: 0x1C95C14
	|-Enumerable.CombinePredicates<Vector4>
	|
	|-RVA: 0x1C95CC0 Offset: 0x1C95CC0 VA: 0x1C95CC0
	|-Enumerable.CombinePredicates<paragraph>
	*/

	// RVA: -1 Offset: -1
	private static Func<TSource, TResult> CombineSelectors<TSource, TMiddle, TResult>(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C95D6C Offset: 0x1C95D6C VA: 0x1C95D6C
	|-Enumerable.CombineSelectors<ButtonInfo, ButtonInfo, ButtonInfo>
	|
	|-RVA: 0x1C95E18 Offset: 0x1C95E18 VA: 0x1C95E18
	|-Enumerable.CombineSelectors<DoubleVector3, Vector3, Vector4>
	|
	|-RVA: 0x1C95EC4 Offset: 0x1C95EC4 VA: 0x1C95EC4
	|-Enumerable.CombineSelectors<bool, byte, byte>
	|
	|-RVA: 0x1C95F70 Offset: 0x1C95F70 VA: 0x1C95F70
	|-Enumerable.CombineSelectors<bool, KeyValuePair<short, object>, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C9601C Offset: 0x1C9601C VA: 0x1C9601C
	|-Enumerable.CombineSelectors<bool, short, short>
	|
	|-RVA: 0x1C960C8 Offset: 0x1C960C8 VA: 0x1C960C8
	|-Enumerable.CombineSelectors<bool, int, int>
	|
	|-RVA: 0x1C96174 Offset: 0x1C96174 VA: 0x1C96174
	|-Enumerable.CombineSelectors<bool, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C96220 Offset: 0x1C96220 VA: 0x1C96220
	|-Enumerable.CombineSelectors<bool, IntPtr, IntPtr>
	|
	|-RVA: 0x1C962CC Offset: 0x1C962CC VA: 0x1C962CC
	|-Enumerable.CombineSelectors<bool, object, byte>
	|
	|-RVA: 0x1C96378 Offset: 0x1C96378 VA: 0x1C96378
	|-Enumerable.CombineSelectors<bool, object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C96424 Offset: 0x1C96424 VA: 0x1C96424
	|-Enumerable.CombineSelectors<bool, object, short>
	|
	|-RVA: 0x1C964D0 Offset: 0x1C964D0 VA: 0x1C964D0
	|-Enumerable.CombineSelectors<bool, object, int>
	|
	|-RVA: 0x1C9657C Offset: 0x1C9657C VA: 0x1C9657C
	|-Enumerable.CombineSelectors<bool, object, Int32Enum>
	|
	|-RVA: 0x1C96628 Offset: 0x1C96628 VA: 0x1C96628
	|-Enumerable.CombineSelectors<bool, object, IntPtr>
	|
	|-RVA: 0x1C966D4 Offset: 0x1C966D4 VA: 0x1C966D4
	|-Enumerable.CombineSelectors<bool, object, object>
	|
	|-RVA: 0x1C96780 Offset: 0x1C96780 VA: 0x1C96780
	|-Enumerable.CombineSelectors<bool, object, float>
	|
	|-RVA: 0x1C9682C Offset: 0x1C9682C VA: 0x1C9682C
	|-Enumerable.CombineSelectors<bool, object, Vector3>
	|
	|-RVA: 0x1C968D8 Offset: 0x1C968D8 VA: 0x1C968D8
	|-Enumerable.CombineSelectors<bool, float, float>
	|
	|-RVA: 0x1C96984 Offset: 0x1C96984 VA: 0x1C96984
	|-Enumerable.CombineSelectors<bool, Vector3, Vector3>
	|
	|-RVA: 0x1C96A30 Offset: 0x1C96A30 VA: 0x1C96A30
	|-Enumerable.CombineSelectors<DictionaryEntry, KeyValuePair<object, object>, KeyValuePair<object, object>>
	|
	|-RVA: 0x1C96ADC Offset: 0x1C96ADC VA: 0x1C96ADC
	|-Enumerable.CombineSelectors<DictionaryEntry, KeyValuePair<object, object>, int>
	|
	|-RVA: 0x1C96B88 Offset: 0x1C96B88 VA: 0x1C96B88
	|-Enumerable.CombineSelectors<DictionaryEntry, KeyValuePair<object, object>, object>
	|
	|-RVA: 0x1C96C34 Offset: 0x1C96C34 VA: 0x1C96C34
	|-Enumerable.CombineSelectors<DictionaryEntry, int, int>
	|
	|-RVA: 0x1C96CE0 Offset: 0x1C96CE0 VA: 0x1C96CE0
	|-Enumerable.CombineSelectors<DictionaryEntry, object, object>
	|
	|-RVA: 0x1C96D8C Offset: 0x1C96D8C VA: 0x1C96D8C
	|-Enumerable.CombineSelectors<KeyValuePair<int, byte>, int, int>
	|
	|-RVA: 0x1C96E38 Offset: 0x1C96E38 VA: 0x1C96E38
	|-Enumerable.CombineSelectors<KeyValuePair<int, byte>, int, object>
	|
	|-RVA: 0x1C96EE4 Offset: 0x1C96EE4 VA: 0x1C96EE4
	|-Enumerable.CombineSelectors<KeyValuePair<int, byte>, int, float>
	|
	|-RVA: 0x1C96F90 Offset: 0x1C96F90 VA: 0x1C96F90
	|-Enumerable.CombineSelectors<KeyValuePair<int, byte>, object, object>
	|
	|-RVA: 0x1C9703C Offset: 0x1C9703C VA: 0x1C9703C
	|-Enumerable.CombineSelectors<KeyValuePair<int, byte>, float, float>
	|
	|-RVA: 0x1C970E8 Offset: 0x1C970E8 VA: 0x1C970E8
	|-Enumerable.CombineSelectors<KeyValuePair<int, int>, int, int>
	|
	|-RVA: 0x1C97194 Offset: 0x1C97194 VA: 0x1C97194
	|-Enumerable.CombineSelectors<KeyValuePair<int, int>, int, object>
	|
	|-RVA: 0x1C97240 Offset: 0x1C97240 VA: 0x1C97240
	|-Enumerable.CombineSelectors<KeyValuePair<int, int>, int, float>
	|
	|-RVA: 0x1C972EC Offset: 0x1C972EC VA: 0x1C972EC
	|-Enumerable.CombineSelectors<KeyValuePair<int, int>, object, object>
	|
	|-RVA: 0x1C97398 Offset: 0x1C97398 VA: 0x1C97398
	|-Enumerable.CombineSelectors<KeyValuePair<int, int>, float, float>
	|
	|-RVA: 0x1C97444 Offset: 0x1C97444 VA: 0x1C97444
	|-Enumerable.CombineSelectors<KeyValuePair<int, object>, int, int>
	|
	|-RVA: 0x1C974F0 Offset: 0x1C974F0 VA: 0x1C974F0
	|-Enumerable.CombineSelectors<KeyValuePair<int, object>, int, object>
	|
	|-RVA: 0x1C9759C Offset: 0x1C9759C VA: 0x1C9759C
	|-Enumerable.CombineSelectors<KeyValuePair<int, object>, int, float>
	|
	|-RVA: 0x1C97648 Offset: 0x1C97648 VA: 0x1C97648
	|-Enumerable.CombineSelectors<KeyValuePair<int, object>, object, object>
	|
	|-RVA: 0x1C976F4 Offset: 0x1C976F4 VA: 0x1C976F4
	|-Enumerable.CombineSelectors<KeyValuePair<int, object>, float, float>
	|
	|-RVA: 0x1C977A0 Offset: 0x1C977A0 VA: 0x1C977A0
	|-Enumerable.CombineSelectors<KeyValuePair<int, float>, int, int>
	|
	|-RVA: 0x1C9784C Offset: 0x1C9784C VA: 0x1C9784C
	|-Enumerable.CombineSelectors<KeyValuePair<int, float>, int, object>
	|
	|-RVA: 0x1C978F8 Offset: 0x1C978F8 VA: 0x1C978F8
	|-Enumerable.CombineSelectors<KeyValuePair<int, float>, int, float>
	|
	|-RVA: 0x1C979A4 Offset: 0x1C979A4 VA: 0x1C979A4
	|-Enumerable.CombineSelectors<KeyValuePair<int, float>, object, object>
	|
	|-RVA: 0x1C97A50 Offset: 0x1C97A50 VA: 0x1C97A50
	|-Enumerable.CombineSelectors<KeyValuePair<int, float>, float, float>
	|
	|-RVA: 0x1C97AFC Offset: 0x1C97AFC VA: 0x1C97AFC
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, byte, byte>
	|
	|-RVA: 0x1C97BA8 Offset: 0x1C97BA8 VA: 0x1C97BA8
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, KeyValuePair<short, object>, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C97C54 Offset: 0x1C97C54 VA: 0x1C97C54
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, KeyValuePair<object, object>, KeyValuePair<object, object>>
	|
	|-RVA: 0x1C97D00 Offset: 0x1C97D00 VA: 0x1C97D00
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, KeyValuePair<object, object>, int>
	|
	|-RVA: 0x1C97DAC Offset: 0x1C97DAC VA: 0x1C97DAC
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, KeyValuePair<object, object>, object>
	|
	|-RVA: 0x1C97E58 Offset: 0x1C97E58 VA: 0x1C97E58
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, short, short>
	|
	|-RVA: 0x1C97F04 Offset: 0x1C97F04 VA: 0x1C97F04
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, int, int>
	|
	|-RVA: 0x1C97FB0 Offset: 0x1C97FB0 VA: 0x1C97FB0
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, int, object>
	|
	|-RVA: 0x1C9805C Offset: 0x1C9805C VA: 0x1C9805C
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, int, float>
	|
	|-RVA: 0x1C98108 Offset: 0x1C98108 VA: 0x1C98108
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C981B4 Offset: 0x1C981B4 VA: 0x1C981B4
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, IntPtr, IntPtr>
	|
	|-RVA: 0x1C98260 Offset: 0x1C98260 VA: 0x1C98260
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, byte>
	|
	|-RVA: 0x1C9830C Offset: 0x1C9830C VA: 0x1C9830C
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C983B8 Offset: 0x1C983B8 VA: 0x1C983B8
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, short>
	|
	|-RVA: 0x1C98464 Offset: 0x1C98464 VA: 0x1C98464
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, int>
	|
	|-RVA: 0x1C98510 Offset: 0x1C98510 VA: 0x1C98510
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, Int32Enum>
	|
	|-RVA: 0x1C985BC Offset: 0x1C985BC VA: 0x1C985BC
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, IntPtr>
	|
	|-RVA: 0x1C98668 Offset: 0x1C98668 VA: 0x1C98668
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x1C98714 Offset: 0x1C98714 VA: 0x1C98714
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, float>
	|
	|-RVA: 0x1C987C0 Offset: 0x1C987C0 VA: 0x1C987C0
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, object, Vector3>
	|
	|-RVA: 0x1C9886C Offset: 0x1C9886C VA: 0x1C9886C
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, float, float>
	|
	|-RVA: 0x1C98918 Offset: 0x1C98918 VA: 0x1C98918
	|-Enumerable.CombineSelectors<KeyValuePair<object, object>, Vector3, Vector3>
	|
	|-RVA: 0x1C989C4 Offset: 0x1C989C4 VA: 0x1C989C4
	|-Enumerable.CombineSelectors<double, double, double>
	|
	|-RVA: 0x1C98A70 Offset: 0x1C98A70 VA: 0x1C98A70
	|-Enumerable.CombineSelectors<double, double, float>
	|
	|-RVA: 0x1C98B1C Offset: 0x1C98B1C VA: 0x1C98B1C
	|-Enumerable.CombineSelectors<double, int, int>
	|
	|-RVA: 0x1C98BC8 Offset: 0x1C98BC8 VA: 0x1C98BC8
	|-Enumerable.CombineSelectors<double, float, double>
	|
	|-RVA: 0x1C98C74 Offset: 0x1C98C74 VA: 0x1C98C74
	|-Enumerable.CombineSelectors<double, float, int>
	|
	|-RVA: 0x1C98D20 Offset: 0x1C98D20 VA: 0x1C98D20
	|-Enumerable.CombineSelectors<int, byte, byte>
	|
	|-RVA: 0x1C98DCC Offset: 0x1C98DCC VA: 0x1C98DCC
	|-Enumerable.CombineSelectors<int, KeyValuePair<short, object>, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C98E78 Offset: 0x1C98E78 VA: 0x1C98E78
	|-Enumerable.CombineSelectors<int, double, double>
	|
	|-RVA: 0x1C98F24 Offset: 0x1C98F24 VA: 0x1C98F24
	|-Enumerable.CombineSelectors<int, short, short>
	|
	|-RVA: 0x1C98FD0 Offset: 0x1C98FD0 VA: 0x1C98FD0
	|-Enumerable.CombineSelectors<int, int, int>
	|
	|-RVA: 0x1C9907C Offset: 0x1C9907C VA: 0x1C9907C
	|-Enumerable.CombineSelectors<int, int, object>
	|
	|-RVA: 0x1C99128 Offset: 0x1C99128 VA: 0x1C99128
	|-Enumerable.CombineSelectors<int, int, float>
	|
	|-RVA: 0x1C991D4 Offset: 0x1C991D4 VA: 0x1C991D4
	|-Enumerable.CombineSelectors<int, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C99280 Offset: 0x1C99280 VA: 0x1C99280
	|-Enumerable.CombineSelectors<int, IntPtr, IntPtr>
	|
	|-RVA: 0x1C9932C Offset: 0x1C9932C VA: 0x1C9932C
	|-Enumerable.CombineSelectors<int, object, byte>
	|
	|-RVA: 0x1C993D8 Offset: 0x1C993D8 VA: 0x1C993D8
	|-Enumerable.CombineSelectors<int, object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C99484 Offset: 0x1C99484 VA: 0x1C99484
	|-Enumerable.CombineSelectors<int, object, short>
	|
	|-RVA: 0x1C99530 Offset: 0x1C99530 VA: 0x1C99530
	|-Enumerable.CombineSelectors<int, object, int>
	|
	|-RVA: 0x1C995DC Offset: 0x1C995DC VA: 0x1C995DC
	|-Enumerable.CombineSelectors<int, object, Int32Enum>
	|
	|-RVA: 0x1C99688 Offset: 0x1C99688 VA: 0x1C99688
	|-Enumerable.CombineSelectors<int, object, IntPtr>
	|
	|-RVA: 0x1C99734 Offset: 0x1C99734 VA: 0x1C99734
	|-Enumerable.CombineSelectors<int, object, object>
	|
	|-RVA: 0x1C997E0 Offset: 0x1C997E0 VA: 0x1C997E0
	|-Enumerable.CombineSelectors<int, object, float>
	|
	|-RVA: 0x1C9988C Offset: 0x1C9988C VA: 0x1C9988C
	|-Enumerable.CombineSelectors<int, object, Vector3>
	|
	|-RVA: 0x1C99938 Offset: 0x1C99938 VA: 0x1C99938
	|-Enumerable.CombineSelectors<int, float, double>
	|
	|-RVA: 0x1C999E4 Offset: 0x1C999E4 VA: 0x1C999E4
	|-Enumerable.CombineSelectors<int, float, int>
	|
	|-RVA: 0x1C99A90 Offset: 0x1C99A90 VA: 0x1C99A90
	|-Enumerable.CombineSelectors<int, Vector3, Vector3>
	|
	|-RVA: 0x1C99B3C Offset: 0x1C99B3C VA: 0x1C99B3C
	|-Enumerable.CombineSelectors<IntPtr, byte, byte>
	|
	|-RVA: 0x1C99BE8 Offset: 0x1C99BE8 VA: 0x1C99BE8
	|-Enumerable.CombineSelectors<IntPtr, KeyValuePair<short, object>, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C99C94 Offset: 0x1C99C94 VA: 0x1C99C94
	|-Enumerable.CombineSelectors<IntPtr, short, short>
	|
	|-RVA: 0x1C99D40 Offset: 0x1C99D40 VA: 0x1C99D40
	|-Enumerable.CombineSelectors<IntPtr, int, int>
	|
	|-RVA: 0x1C99DEC Offset: 0x1C99DEC VA: 0x1C99DEC
	|-Enumerable.CombineSelectors<IntPtr, Int32Enum, Int32Enum>
	|
	|-RVA: 0x1C99E98 Offset: 0x1C99E98 VA: 0x1C99E98
	|-Enumerable.CombineSelectors<IntPtr, IntPtr, IntPtr>
	|
	|-RVA: 0x1C99F44 Offset: 0x1C99F44 VA: 0x1C99F44
	|-Enumerable.CombineSelectors<IntPtr, object, byte>
	|
	|-RVA: 0x1C99FF0 Offset: 0x1C99FF0 VA: 0x1C99FF0
	|-Enumerable.CombineSelectors<IntPtr, object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C9A09C Offset: 0x1C9A09C VA: 0x1C9A09C
	|-Enumerable.CombineSelectors<IntPtr, object, short>
	|
	|-RVA: 0x1C9A148 Offset: 0x1C9A148 VA: 0x1C9A148
	|-Enumerable.CombineSelectors<IntPtr, object, int>
	|
	|-RVA: 0x1C9A1F4 Offset: 0x1C9A1F4 VA: 0x1C9A1F4
	|-Enumerable.CombineSelectors<IntPtr, object, Int32Enum>
	|
	|-RVA: 0x1C9A2A0 Offset: 0x1C9A2A0 VA: 0x1C9A2A0
	|-Enumerable.CombineSelectors<IntPtr, object, IntPtr>
	|
	|-RVA: 0x1C9A34C Offset: 0x1C9A34C VA: 0x1C9A34C
	|-Enumerable.CombineSelectors<IntPtr, object, object>
	|
	|-RVA: 0x1C9A3F8 Offset: 0x1C9A3F8 VA: 0x1C9A3F8
	|-Enumerable.CombineSelectors<IntPtr, object, float>
	|
	|-RVA: 0x1C9A4A4 Offset: 0x1C9A4A4 VA: 0x1C9A4A4
	|-Enumerable.CombineSelectors<IntPtr, object, Vector3>
	|
	|-RVA: 0x1C9A550 Offset: 0x1C9A550 VA: 0x1C9A550
	|-Enumerable.CombineSelectors<IntPtr, float, float>
	|
	|-RVA: 0x1C9A5FC Offset: 0x1C9A5FC VA: 0x1C9A5FC
	|-Enumerable.CombineSelectors<IntPtr, Vector3, Vector3>
	|
	|-RVA: 0x1C9A6A8 Offset: 0x1C9A6A8 VA: 0x1C9A6A8
	|-Enumerable.CombineSelectors<object, double, double>
	|
	|-RVA: 0x1C9A754 Offset: 0x1C9A754 VA: 0x1C9A754
	|-Enumerable.CombineSelectors<object, int, int>
	|
	|-RVA: 0x1C9A800 Offset: 0x1C9A800 VA: 0x1C9A800
	|-Enumerable.CombineSelectors<object, int, object>
	|
	|-RVA: 0x1C9A8AC Offset: 0x1C9A8AC VA: 0x1C9A8AC
	|-Enumerable.CombineSelectors<object, int, float>
	|
	|-RVA: 0x1C9A958 Offset: 0x1C9A958 VA: 0x1C9A958
	|-Enumerable.CombineSelectors<object, IntPtr, object>
	|
	|-RVA: 0x1C9AA04 Offset: 0x1C9AA04 VA: 0x1C9AA04
	|-Enumerable.CombineSelectors<object, object, byte>
	|
	|-RVA: 0x1C9AAB0 Offset: 0x1C9AAB0 VA: 0x1C9AAB0
	|-Enumerable.CombineSelectors<object, object, KeyValuePair<short, object>>
	|
	|-RVA: 0x1C9AB5C Offset: 0x1C9AB5C VA: 0x1C9AB5C
	|-Enumerable.CombineSelectors<object, object, short>
	|
	|-RVA: 0x1C9AC08 Offset: 0x1C9AC08 VA: 0x1C9AC08
	|-Enumerable.CombineSelectors<object, object, int>
	|
	|-RVA: 0x1C9ACB4 Offset: 0x1C9ACB4 VA: 0x1C9ACB4
	|-Enumerable.CombineSelectors<object, object, Int32Enum>
	|
	|-RVA: 0x1C9AD60 Offset: 0x1C9AD60 VA: 0x1C9AD60
	|-Enumerable.CombineSelectors<object, object, IntPtr>
	|
	|-RVA: 0x1C9AE0C Offset: 0x1C9AE0C VA: 0x1C9AE0C
	|-Enumerable.CombineSelectors<object, object, object>
	|
	|-RVA: 0x1C9AEB8 Offset: 0x1C9AEB8 VA: 0x1C9AEB8
	|-Enumerable.CombineSelectors<object, object, float>
	|
	|-RVA: 0x1C9AF64 Offset: 0x1C9AF64 VA: 0x1C9AF64
	|-Enumerable.CombineSelectors<object, object, Vector3>
	|
	|-RVA: 0x1C9B010 Offset: 0x1C9B010 VA: 0x1C9B010
	|-Enumerable.CombineSelectors<object, float, double>
	|
	|-RVA: 0x1C9B0BC Offset: 0x1C9B0BC VA: 0x1C9B0BC
	|-Enumerable.CombineSelectors<object, float, int>
	|
	|-RVA: 0x1C9B168 Offset: 0x1C9B168 VA: 0x1C9B168
	|-Enumerable.CombineSelectors<object, Vector3, Vector4>
	|
	|-RVA: 0x1C9B214 Offset: 0x1C9B214 VA: 0x1C9B214
	|-Enumerable.CombineSelectors<object, Vector4, Vector4>
	|
	|-RVA: 0x1C9B2C0 Offset: 0x1C9B2C0 VA: 0x1C9B2C0
	|-Enumerable.CombineSelectors<float, double, double>
	|
	|-RVA: 0x1C9B36C Offset: 0x1C9B36C VA: 0x1C9B36C
	|-Enumerable.CombineSelectors<float, double, float>
	|
	|-RVA: 0x1C9B418 Offset: 0x1C9B418 VA: 0x1C9B418
	|-Enumerable.CombineSelectors<float, int, int>
	|
	|-RVA: 0x1C9B4C4 Offset: 0x1C9B4C4 VA: 0x1C9B4C4
	|-Enumerable.CombineSelectors<float, int, object>
	|
	|-RVA: 0x1C9B570 Offset: 0x1C9B570 VA: 0x1C9B570
	|-Enumerable.CombineSelectors<float, int, float>
	|
	|-RVA: 0x1C9B61C Offset: 0x1C9B61C VA: 0x1C9B61C
	|-Enumerable.CombineSelectors<float, object, object>
	|
	|-RVA: 0x1C9B6C8 Offset: 0x1C9B6C8 VA: 0x1C9B6C8
	|-Enumerable.CombineSelectors<float, float, float>
	|
	|-RVA: 0x1C9B774 Offset: 0x1C9B774 VA: 0x1C9B774
	|-Enumerable.CombineSelectors<ContourVertex, Vector3, Vector4>
	|
	|-RVA: 0x1C9B820 Offset: 0x1C9B820 VA: 0x1C9B820
	|-Enumerable.CombineSelectors<ContourVertex, Vector4, Vector4>
	|
	|-RVA: 0x1C9B8CC Offset: 0x1C9B8CC VA: 0x1C9B8CC
	|-Enumerable.CombineSelectors<Vector2, Vector3, Vector4>
	|
	|-RVA: 0x1C9B978 Offset: 0x1C9B978 VA: 0x1C9B978
	|-Enumerable.CombineSelectors<Vector2, Vector4, Vector4>
	*/

	[ExtensionAttribute] // RVA: 0xDA6D60 Offset: 0xDA6D60 VA: 0xDA6D60
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> SelectMany<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1325FC0 Offset: 0x1325FC0 VA: 0x1325FC0
	|-Enumerable.SelectMany<CareerEntry, SeasonHistory>
	|-Enumerable.SelectMany<Assembly, Type>
	|-Enumerable.SelectMany<Type, MemberInfo>
	|-Enumerable.SelectMany<object, object>
	|
	|-RVA: 0x1325F24 Offset: 0x1325F24 VA: 0x1325F24
	|-Enumerable.SelectMany<KeyValuePair<string, CareerEntryList>, CareerEntry>
	|-Enumerable.SelectMany<KeyValuePair<string, CareerEntryList>, SeasonHistory>
	|-Enumerable.SelectMany<KeyValuePair<object, object>, object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6D70 Offset: 0xDA6D70 VA: 0xDA6D70
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> SelectManyIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x132605C Offset: 0x132605C VA: 0x132605C
	|-Enumerable.SelectManyIterator<KeyValuePair<object, object>, object>
	|
	|-RVA: 0x13260D4 Offset: 0x13260D4 VA: 0x13260D4
	|-Enumerable.SelectManyIterator<object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6DD4 Offset: 0xDA6DD4 VA: 0xDA6DD4
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Take<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13277EC Offset: 0x13277EC VA: 0x13277EC
	|-Enumerable.Take<PlayerData>
	|-Enumerable.Take<int[]>
	|-Enumerable.Take<Transfer>
	|-Enumerable.Take<ProductDefinition>
	|-Enumerable.Take<object>
	|
	|-RVA: 0x13275BC Offset: 0x13275BC VA: 0x13275BC
	|-Enumerable.Take<KeyValuePair<short, short>>
	|
	|-RVA: 0x1327648 Offset: 0x1327648 VA: 0x1327648
	|-Enumerable.Take<KeyValuePair<int, PlayerData>>
	|-Enumerable.Take<KeyValuePair<int, StatContainer>>
	|-Enumerable.Take<KeyValuePair<int, object>>
	|
	|-RVA: 0x13276D4 Offset: 0x13276D4 VA: 0x13276D4
	|-Enumerable.Take<short>
	|
	|-RVA: 0x1327760 Offset: 0x1327760 VA: 0x1327760
	|-Enumerable.Take<int>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6DE4 Offset: 0xDA6DE4 VA: 0xDA6DE4
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327878 Offset: 0x1327878 VA: 0x1327878
	|-Enumerable.TakeIterator<KeyValuePair<short, short>>
	|
	|-RVA: 0x13278F0 Offset: 0x13278F0 VA: 0x13278F0
	|-Enumerable.TakeIterator<KeyValuePair<int, object>>
	|
	|-RVA: 0x1327968 Offset: 0x1327968 VA: 0x1327968
	|-Enumerable.TakeIterator<short>
	|
	|-RVA: 0x13279E0 Offset: 0x13279E0 VA: 0x13279E0
	|-Enumerable.TakeIterator<int>
	|
	|-RVA: 0x1327A58 Offset: 0x1327A58 VA: 0x1327A58
	|-Enumerable.TakeIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6E48 Offset: 0xDA6E48 VA: 0xDA6E48
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> TakeWhile<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327AD0 Offset: 0x1327AD0 VA: 0x1327AD0
	|-Enumerable.TakeWhile<short>
	|
	|-RVA: 0x1327B6C Offset: 0x1327B6C VA: 0x1327B6C
	|-Enumerable.TakeWhile<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6E58 Offset: 0xDA6E58 VA: 0xDA6E58
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> TakeWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327C08 Offset: 0x1327C08 VA: 0x1327C08
	|-Enumerable.TakeWhileIterator<short>
	|
	|-RVA: 0x1327C80 Offset: 0x1327C80 VA: 0x1327C80
	|-Enumerable.TakeWhileIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6EBC Offset: 0xDA6EBC VA: 0xDA6EBC
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Skip<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327440 Offset: 0x1327440 VA: 0x1327440
	|-Enumerable.Skip<ClubScheduleInfo>
	|-Enumerable.Skip<CandidateFunctionMember>
	|-Enumerable.Skip<string>
	|-Enumerable.Skip<object>
	|
	|-RVA: 0x13273B4 Offset: 0x13273B4 VA: 0x13273B4
	|-Enumerable.Skip<int>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6ECC Offset: 0xDA6ECC VA: 0xDA6ECC
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> SkipIterator<TSource>(IEnumerable<TSource> source, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13274CC Offset: 0x13274CC VA: 0x13274CC
	|-Enumerable.SkipIterator<int>
	|
	|-RVA: 0x1327544 Offset: 0x1327544 VA: 0x1327544
	|-Enumerable.SkipIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F30 Offset: 0xDA6F30 VA: 0xDA6F30
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191C6B0 Offset: 0x191C6B0 VA: 0x191C6B0
	|-Enumerable.OrderBy<BaseScrollableCategoryData, int>
	|-Enumerable.OrderBy<GraphData.SerializedCategory, int>
	|-Enumerable.OrderBy<Fixture, int>
	|-Enumerable.OrderBy<GameEvent, int>
	|-Enumerable.OrderBy<LiveScoresOutput, int>
	|-Enumerable.OrderBy<JsonProperty, int>
	|-Enumerable.OrderBy<FieldInfo, int>
	|-Enumerable.OrderBy<Top3Players, int>
	|-Enumerable.OrderBy<TransferWindowRec, int>
	|-Enumerable.OrderBy<object, int>
	|
	|-RVA: 0x191C724 Offset: 0x191C724 VA: 0x191C724
	|-Enumerable.OrderBy<ConsoleCommand, string>
	|-Enumerable.OrderBy<GameObject, string>
	|-Enumerable.OrderBy<Transform, string>
	|-Enumerable.OrderBy<object, object>
	|
	|-RVA: 0x1FB9980 Offset: 0x1FB9980 VA: 0x1FB9980
	|-Enumerable.OrderBy<LeagueWeekNumInfo, byte>
	|
	|-RVA: 0x1FB9A68 Offset: 0x1FB9A68 VA: 0x1FB9A68
	|-Enumerable.OrderBy<KeyValuePair<int, LeagueData>, int>
	|-Enumerable.OrderBy<KeyValuePair<int, object>, int>
	|
	|-RVA: 0x1FB99F4 Offset: 0x1FB99F4 VA: 0x1FB99F4
	|-Enumerable.OrderBy<KeyValuePair<int, int>, int>
	|
	|-RVA: 0x191C228 Offset: 0x191C228 VA: 0x191C228
	|-Enumerable.OrderBy<KeyValuePair<int, float>, float>
	|
	|-RVA: 0x1FB9ADC Offset: 0x1FB9ADC VA: 0x1FB9ADC
	|-Enumerable.OrderBy<KeyValuePair<int, string>, string>
	|-Enumerable.OrderBy<KeyValuePair<int, object>, object>
	|
	|-RVA: 0x191C29C Offset: 0x191C29C VA: 0x191C29C
	|-Enumerable.OrderBy<short, byte>
	|
	|-RVA: 0x191C310 Offset: 0x191C310 VA: 0x191C310
	|-Enumerable.OrderBy<short, short>
	|
	|-RVA: 0x191C384 Offset: 0x191C384 VA: 0x191C384
	|-Enumerable.OrderBy<short, string>
	|-Enumerable.OrderBy<short, object>
	|
	|-RVA: 0x191C3F8 Offset: 0x191C3F8 VA: 0x191C3F8
	|-Enumerable.OrderBy<int, byte>
	|
	|-RVA: 0x191C46C Offset: 0x191C46C VA: 0x191C46C
	|-Enumerable.OrderBy<int, DateTime>
	|
	|-RVA: 0x191C4E0 Offset: 0x191C4E0 VA: 0x191C4E0
	|-Enumerable.OrderBy<int, short>
	|
	|-RVA: 0x191C554 Offset: 0x191C554 VA: 0x191C554
	|-Enumerable.OrderBy<int, int>
	|
	|-RVA: 0x191C63C Offset: 0x191C63C VA: 0x191C63C
	|-Enumerable.OrderBy<int, float>
	|
	|-RVA: 0x191C5C8 Offset: 0x191C5C8 VA: 0x191C5C8
	|-Enumerable.OrderBy<int, string>
	|-Enumerable.OrderBy<int, object>
	|
	|-RVA: 0x191C798 Offset: 0x191C798 VA: 0x191C798
	|-Enumerable.OrderBy<KerningPair, uint>
	|-Enumerable.OrderBy<TMP_Character, uint>
	|-Enumerable.OrderBy<TMP_GlyphPairAdjustmentRecord, uint>
	|-Enumerable.OrderBy<TMP_SpriteCharacter, uint>
	|-Enumerable.OrderBy<TMP_SpriteGlyph, uint>
	|-Enumerable.OrderBy<Glyph, uint>
	|-Enumerable.OrderBy<object, uint>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F40 Offset: 0xDA6F40 VA: 0xDA6F40
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191D11C Offset: 0x191D11C VA: 0x191D11C
	|-Enumerable.OrderByDescending<ClubRating, byte>
	|-Enumerable.OrderByDescending<PlayerData, byte>
	|-Enumerable.OrderByDescending<object, byte>
	|
	|-RVA: 0x191C80C Offset: 0x191C80C VA: 0x191C80C
	|-Enumerable.OrderByDescending<CupTeamsInfo, byte>
	|
	|-RVA: 0x191D204 Offset: 0x191D204 VA: 0x191D204
	|-Enumerable.OrderByDescending<LiveTableOutput, int>
	|-Enumerable.OrderByDescending<ScoutSearchPlayer, int>
	|-Enumerable.OrderByDescending<Transfer, int>
	|-Enumerable.OrderByDescending<object, int>
	|
	|-RVA: 0x191D0A8 Offset: 0x191D0A8 VA: 0x191D0A8
	|-Enumerable.OrderByDescending<ManagerTrait, bool>
	|-Enumerable.OrderByDescending<object, bool>
	|
	|-RVA: 0x191D2EC Offset: 0x191D2EC VA: 0x191D2EC
	|-Enumerable.OrderByDescending<PlayerData, float>
	|-Enumerable.OrderByDescending<object, float>
	|
	|-RVA: 0x191CDF0 Offset: 0x191CDF0 VA: 0x191CDF0
	|-Enumerable.OrderByDescending<KeyValuePair<ManagerType, List<UsersManagerTraits>>, int>
	|-Enumerable.OrderByDescending<KeyValuePair<Int32Enum, object>, int>
	|
	|-RVA: 0x191C880 Offset: 0x191C880 VA: 0x191C880
	|-Enumerable.OrderByDescending<KeyValuePair<DateTime, int>, int>
	|
	|-RVA: 0x191C8F4 Offset: 0x191C8F4 VA: 0x191C8F4
	|-Enumerable.OrderByDescending<KeyValuePair<short, double>, double>
	|
	|-RVA: 0x191C968 Offset: 0x191C968 VA: 0x191C968
	|-Enumerable.OrderByDescending<KeyValuePair<short, short>, short>
	|
	|-RVA: 0x191C9DC Offset: 0x191C9DC VA: 0x191C9DC
	|-Enumerable.OrderByDescending<KeyValuePair<short, float>, float>
	|
	|-RVA: 0x191CBAC Offset: 0x191CBAC VA: 0x191CBAC
	|-Enumerable.OrderByDescending<KeyValuePair<int, PlayerData>, byte>
	|-Enumerable.OrderByDescending<KeyValuePair<int, object>, byte>
	|
	|-RVA: 0x191CD08 Offset: 0x191CD08 VA: 0x191CD08
	|-Enumerable.OrderByDescending<KeyValuePair<int, PlayerData>, float>
	|-Enumerable.OrderByDescending<KeyValuePair<int, StatContainer>, float>
	|-Enumerable.OrderByDescending<KeyValuePair<int, object>, float>
	|
	|-RVA: 0x191CC20 Offset: 0x191CC20 VA: 0x191CC20
	|-Enumerable.OrderByDescending<KeyValuePair<int, StatContainer>, int>
	|-Enumerable.OrderByDescending<KeyValuePair<int, object>, int>
	|
	|-RVA: 0x191CA50 Offset: 0x191CA50 VA: 0x191CA50
	|-Enumerable.OrderByDescending<KeyValuePair<int, byte>, byte>
	|
	|-RVA: 0x191CAC4 Offset: 0x191CAC4 VA: 0x191CAC4
	|-Enumerable.OrderByDescending<KeyValuePair<int, double>, double>
	|
	|-RVA: 0x191CB38 Offset: 0x191CB38 VA: 0x191CB38
	|-Enumerable.OrderByDescending<KeyValuePair<int, int>, int>
	|
	|-RVA: 0x191CD7C Offset: 0x191CD7C VA: 0x191CD7C
	|-Enumerable.OrderByDescending<KeyValuePair<int, float>, float>
	|
	|-RVA: 0x191CC94 Offset: 0x191CC94 VA: 0x191CC94
	|-Enumerable.OrderByDescending<KeyValuePair<int, string>, string>
	|-Enumerable.OrderByDescending<KeyValuePair<int, object>, object>
	|
	|-RVA: 0x191CE64 Offset: 0x191CE64 VA: 0x191CE64
	|-Enumerable.OrderByDescending<short, byte>
	|
	|-RVA: 0x191CED8 Offset: 0x191CED8 VA: 0x191CED8
	|-Enumerable.OrderByDescending<short, short>
	|
	|-RVA: 0x191CF4C Offset: 0x191CF4C VA: 0x191CF4C
	|-Enumerable.OrderByDescending<int, byte>
	|
	|-RVA: 0x191CFC0 Offset: 0x191CFC0 VA: 0x191CFC0
	|-Enumerable.OrderByDescending<int, int>
	|
	|-RVA: 0x191D034 Offset: 0x191D034 VA: 0x191D034
	|-Enumerable.OrderByDescending<int, float>
	|
	|-RVA: 0x191D190 Offset: 0x191D190 VA: 0x191D190
	|-Enumerable.OrderByDescending<Transfer, DateTime>
	|-Enumerable.OrderByDescending<object, DateTime>
	|
	|-RVA: 0x191D278 Offset: 0x191D278 VA: 0x191D278
	|-Enumerable.OrderByDescending<object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F50 Offset: 0xDA6F50 VA: 0xDA6F50
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191D360 Offset: 0x191D360 VA: 0x191D360
	|-Enumerable.ThenBy<CupTeamsInfo, byte>
	|
	|-RVA: 0x191D45C Offset: 0x191D45C VA: 0x191D45C
	|-Enumerable.ThenBy<LeagueWeekNumInfo, WeekNumType>
	|-Enumerable.ThenBy<LeagueWeekNumInfo, Int32Enum>
	|
	|-RVA: 0x191D654 Offset: 0x191D654 VA: 0x191D654
	|-Enumerable.ThenBy<KerningPair, uint>
	|-Enumerable.ThenBy<TMP_GlyphPairAdjustmentRecord, uint>
	|-Enumerable.ThenBy<object, uint>
	|
	|-RVA: 0x191D558 Offset: 0x191D558 VA: 0x191D558
	|-Enumerable.ThenBy<object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F60 Offset: 0xDA6F60 VA: 0xDA6F60
	// RVA: -1 Offset: -1
	public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191D948 Offset: 0x191D948 VA: 0x191D948
	|-Enumerable.ThenByDescending<LiveTableOutput, int>
	|-Enumerable.ThenByDescending<object, int>
	|
	|-RVA: 0x191DA44 Offset: 0x191DA44 VA: 0x191DA44
	|-Enumerable.ThenByDescending<LiveTableOutput, string>
	|-Enumerable.ThenByDescending<object, object>
	|
	|-RVA: 0x191D750 Offset: 0x191D750 VA: 0x191D750
	|-Enumerable.ThenByDescending<short, short>
	|
	|-RVA: 0x191D84C Offset: 0x191D84C VA: 0x191D84C
	|-Enumerable.ThenByDescending<int, byte>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F70 Offset: 0xDA6F70 VA: 0xDA6F70
	// RVA: -1 Offset: -1
	public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DEB9C Offset: 0x18DEB9C VA: 0x18DEB9C
	|-Enumerable.GroupBy<CareerEntry, short>
	|-Enumerable.GroupBy<object, short>
	|
	|-RVA: 0x18DE9E0 Offset: 0x18DE9E0 VA: 0x18DE9E0
	|-Enumerable.GroupBy<KeyValuePair<short, CareerEntry>, short>
	|-Enumerable.GroupBy<KeyValuePair<short, object>, short>
	|
	|-RVA: 0x18DEA74 Offset: 0x18DEA74 VA: 0x18DEA74
	|-Enumerable.GroupBy<KeyValuePair<string, string>, string>
	|-Enumerable.GroupBy<KeyValuePair<object, object>, object>
	|
	|-RVA: 0x18DEB08 Offset: 0x18DEB08 VA: 0x18DEB08
	|-Enumerable.GroupBy<short, short>
	|
	|-RVA: 0x18DECC4 Offset: 0x18DECC4 VA: 0x18DECC4
	|-Enumerable.GroupBy<MemberInfo, string>
	|-Enumerable.GroupBy<object, object>
	|
	|-RVA: 0x18DEC30 Offset: 0x18DEC30 VA: 0x18DEC30
	|-Enumerable.GroupBy<UsersManagerTraits, ManagerType>
	|-Enumerable.GroupBy<object, Int32Enum>
	*/

	[ExtensionAttribute] // RVA: 0xDA6F80 Offset: 0xDA6F80 VA: 0xDA6F80
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Concat<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13263D4 Offset: 0x13263D4 VA: 0x13263D4
	|-Enumerable.Concat<KeyValuePair<string, string>>
	|-Enumerable.Concat<KeyValuePair<object, object>>
	|
	|-RVA: 0x1326470 Offset: 0x1326470 VA: 0x1326470
	|-Enumerable.Concat<short>
	|
	|-RVA: 0x132650C Offset: 0x132650C VA: 0x132650C
	|-Enumerable.Concat<int>
	|
	|-RVA: 0x13265A8 Offset: 0x13265A8 VA: 0x13265A8
	|-Enumerable.Concat<TacticsController.TacticsInstructionRole>
	|-Enumerable.Concat<Int32Enum>
	|
	|-RVA: 0x1326644 Offset: 0x1326644 VA: 0x1326644
	|-Enumerable.Concat<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA6F90 Offset: 0xDA6F90 VA: 0xDA6F90
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ConcatIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13266E0 Offset: 0x13266E0 VA: 0x13266E0
	|-Enumerable.ConcatIterator<KeyValuePair<object, object>>
	|
	|-RVA: 0x1326758 Offset: 0x1326758 VA: 0x1326758
	|-Enumerable.ConcatIterator<short>
	|
	|-RVA: 0x13267D0 Offset: 0x13267D0 VA: 0x13267D0
	|-Enumerable.ConcatIterator<int>
	|
	|-RVA: 0x1326848 Offset: 0x1326848 VA: 0x1326848
	|-Enumerable.ConcatIterator<Int32Enum>
	|
	|-RVA: 0x13268C0 Offset: 0x13268C0 VA: 0x13268C0
	|-Enumerable.ConcatIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA6FF4 Offset: 0xDA6FF4 VA: 0xDA6FF4
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x132614C Offset: 0x132614C VA: 0x132614C
	|-Enumerable.Zip<ParameterInfo, ParameterInfo, bool>
	|-Enumerable.Zip<Type, Type, bool>
	|-Enumerable.Zip<object, object, bool>
	|
	|-RVA: 0x1326208 Offset: 0x1326208 VA: 0x1326208
	|-Enumerable.Zip<object, object, object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7004 Offset: 0xDA7004 VA: 0xDA7004
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> ZipIterator<TFirst, TSecond, TResult>(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13262C4 Offset: 0x13262C4 VA: 0x13262C4
	|-Enumerable.ZipIterator<object, object, bool>
	|
	|-RVA: 0x132634C Offset: 0x132634C VA: 0x132634C
	|-Enumerable.ZipIterator<object, object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7068 Offset: 0xDA7068 VA: 0xDA7068
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Distinct<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326938 Offset: 0x1326938 VA: 0x1326938
	|-Enumerable.Distinct<LeagueWeekNumInfo>
	|
	|-RVA: 0x13269C0 Offset: 0x13269C0 VA: 0x13269C0
	|-Enumerable.Distinct<int>
	|
	|-RVA: 0x1326A48 Offset: 0x1326A48 VA: 0x1326A48
	|-Enumerable.Distinct<string>
	|-Enumerable.Distinct<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7078 Offset: 0xDA7078 VA: 0xDA7078
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> DistinctIterator<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326AD0 Offset: 0x1326AD0 VA: 0x1326AD0
	|-Enumerable.DistinctIterator<LeagueWeekNumInfo>
	|
	|-RVA: 0x1326B48 Offset: 0x1326B48 VA: 0x1326B48
	|-Enumerable.DistinctIterator<int>
	|
	|-RVA: 0x1326BC0 Offset: 0x1326BC0 VA: 0x1326BC0
	|-Enumerable.DistinctIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA70DC Offset: 0xDA70DC VA: 0xDA70DC
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Union<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327CF8 Offset: 0x1327CF8 VA: 0x1327CF8
	|-Enumerable.Union<char>
	|
	|-RVA: 0x1327D98 Offset: 0x1327D98 VA: 0x1327D98
	|-Enumerable.Union<int>
	|
	|-RVA: 0x1327E38 Offset: 0x1327E38 VA: 0x1327E38
	|-Enumerable.Union<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA70EC Offset: 0xDA70EC VA: 0xDA70EC
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> UnionIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327ED8 Offset: 0x1327ED8 VA: 0x1327ED8
	|-Enumerable.UnionIterator<char>
	|
	|-RVA: 0x1327F60 Offset: 0x1327F60 VA: 0x1327F60
	|-Enumerable.UnionIterator<int>
	|
	|-RVA: 0x1327FE8 Offset: 0x1327FE8 VA: 0x1327FE8
	|-Enumerable.UnionIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7150 Offset: 0xDA7150 VA: 0xDA7150
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Intersect<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326E88 Offset: 0x1326E88 VA: 0x1326E88
	|-Enumerable.Intersect<int>
	|
	|-RVA: 0x1326F28 Offset: 0x1326F28 VA: 0x1326F28
	|-Enumerable.Intersect<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7160 Offset: 0xDA7160 VA: 0xDA7160
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> IntersectIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326FC8 Offset: 0x1326FC8 VA: 0x1326FC8
	|-Enumerable.IntersectIterator<int>
	|
	|-RVA: 0x1327050 Offset: 0x1327050 VA: 0x1327050
	|-Enumerable.IntersectIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA71C4 Offset: 0xDA71C4 VA: 0xDA71C4
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Except<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326C38 Offset: 0x1326C38 VA: 0x1326C38
	|-Enumerable.Except<int>
	|
	|-RVA: 0x1326CD8 Offset: 0x1326CD8 VA: 0x1326CD8
	|-Enumerable.Except<string>
	|-Enumerable.Except<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA71D4 Offset: 0xDA71D4 VA: 0xDA71D4
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ExceptIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1326D78 Offset: 0x1326D78 VA: 0x1326D78
	|-Enumerable.ExceptIterator<int>
	|
	|-RVA: 0x1326E00 Offset: 0x1326E00 VA: 0x1326E00
	|-Enumerable.ExceptIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7238 Offset: 0xDA7238 VA: 0xDA7238
	// RVA: -1 Offset: -1
	public static IEnumerable<TSource> Reverse<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x13270D8 Offset: 0x13270D8 VA: 0x13270D8
	|-Enumerable.Reverse<CupTeamsInfo>
	|
	|-RVA: 0x132715C Offset: 0x132715C VA: 0x132715C
	|-Enumerable.Reverse<KeyValuePair<int, InjuredPlayer>>
	|-Enumerable.Reverse<KeyValuePair<int, object>>
	|
	|-RVA: 0x13271E0 Offset: 0x13271E0 VA: 0x13271E0
	|-Enumerable.Reverse<Top3Players>
	|-Enumerable.Reverse<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA7248 Offset: 0xDA7248 VA: 0xDA7248
	// RVA: -1 Offset: -1
	private static IEnumerable<TSource> ReverseIterator<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1327264 Offset: 0x1327264 VA: 0x1327264
	|-Enumerable.ReverseIterator<CupTeamsInfo>
	|
	|-RVA: 0x13272D4 Offset: 0x13272D4 VA: 0x13272D4
	|-Enumerable.ReverseIterator<KeyValuePair<int, object>>
	|
	|-RVA: 0x1327344 Offset: 0x1327344 VA: 0x1327344
	|-Enumerable.ReverseIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA72AC Offset: 0xDA72AC VA: 0xDA72AC
	// RVA: -1 Offset: -1
	public static bool SequenceEqual<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A8F58 Offset: 0x16A8F58 VA: 0x16A8F58
	|-Enumerable.SequenceEqual<int>
	|
	|-RVA: 0x16A95A4 Offset: 0x16A95A4 VA: 0x16A95A4
	|-Enumerable.SequenceEqual<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA72BC Offset: 0xDA72BC VA: 0xDA72BC
	// RVA: -1 Offset: -1
	public static bool SequenceEqual<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A8F6C Offset: 0x16A8F6C VA: 0x16A8F6C
	|-Enumerable.SequenceEqual<int>
	|
	|-RVA: 0x16A95B8 Offset: 0x16A95B8 VA: 0x16A95B8
	|-Enumerable.SequenceEqual<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA72CC Offset: 0xDA72CC VA: 0xDA72CC
	// RVA: -1 Offset: -1
	public static TSource[] ToArray<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4D8C8 Offset: 0x1F4D8C8 VA: 0x1F4D8C8
	|-Enumerable.ToArray<GraphData.SerializedCategory>
	|-Enumerable.ToArray<FormationPosData>
	|-Enumerable.ToArray<JsonConverter>
	|-Enumerable.ToArray<TableMapping.Column>
	|-Enumerable.ToArray<StadiumPiece>
	|-Enumerable.ToArray<Attribute>
	|-Enumerable.ToArray<string>
	|-Enumerable.ToArray<Type>
	|-Enumerable.ToArray<GUIContent>
	|-Enumerable.ToArray<Product>
	|-Enumerable.ToArray<GraphicRaycaster>
	|-Enumerable.ToArray<Expression>
	|-Enumerable.ToArray<object>
	|
	|-RVA: 0x1F4D558 Offset: 0x1F4D558 VA: 0x1F4D558
	|-Enumerable.ToArray<bool>
	|
	|-RVA: 0x1F4D608 Offset: 0x1F4D608 VA: 0x1F4D608
	|-Enumerable.ToArray<byte>
	|
	|-RVA: 0x1F4D6B8 Offset: 0x1F4D6B8 VA: 0x1F4D6B8
	|-Enumerable.ToArray<double>
	|
	|-RVA: 0x1F4D768 Offset: 0x1F4D768 VA: 0x1F4D768
	|-Enumerable.ToArray<int>
	|
	|-RVA: 0x1F4D818 Offset: 0x1F4D818 VA: 0x1F4D818
	|-Enumerable.ToArray<IntPtr>
	|
	|-RVA: 0x1F4D978 Offset: 0x1F4D978 VA: 0x1F4D978
	|-Enumerable.ToArray<float>
	|
	|-RVA: 0x1F4DA28 Offset: 0x1F4DA28 VA: 0x1F4DA28
	|-Enumerable.ToArray<uint>
	|
	|-RVA: 0x1F4DAD8 Offset: 0x1F4DAD8 VA: 0x1F4DAD8
	|-Enumerable.ToArray<Color>
	|
	|-RVA: 0x1F4DB88 Offset: 0x1F4DB88 VA: 0x1F4DB88
	|-Enumerable.ToArray<RaycastHit2D>
	|
	|-RVA: 0x1F4DC38 Offset: 0x1F4DC38 VA: 0x1F4DC38
	|-Enumerable.ToArray<Vector3>
	*/

	[ExtensionAttribute] // RVA: 0xDA72DC Offset: 0xDA72DC VA: 0xDA72DC
	// RVA: -1 Offset: -1
	public static List<TSource> ToList<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C91E84 Offset: 0x1C91E84 VA: 0x1C91E84
	|-Enumerable.ToList<BestTeamAwardRec>
	|-Enumerable.ToList<CareerEntry>
	|-Enumerable.ToList<ChosenLeague>
	|-Enumerable.ToList<ClubRating>
	|-Enumerable.ToList<ClubScheduleInfo>
	|-Enumerable.ToList<CompClubObjective>
	|-Enumerable.ToList<ConsoleCommand>
	|-Enumerable.ToList<ContinentalComp>
	|-Enumerable.ToList<ContinentalCompScheduleRec>
	|-Enumerable.ToList<Cup>
	|-Enumerable.ToList<CupScheduleRec>
	|-Enumerable.ToList<FinancialObjective>
	|-Enumerable.ToList<Fixture>
	|-Enumerable.ToList<GameEvent>
	|-Enumerable.ToList<IEvent>
	|-Enumerable.ToList<Participant>
	|-Enumerable.ToList<ISavedGameMetadata>
	|-Enumerable.ToList<NativeAppIdentifier>
	|-Enumerable.ToList<NativeEvent>
	|-Enumerable.ToList<GrowthObjective>
	|-Enumerable.ToList<LeagueDataRec>
	|-Enumerable.ToList<LeagueScheduleRec>
	|-Enumerable.ToList<LiveScoresOutput>
	|-Enumerable.ToList<LiveTableOutput>
	|-Enumerable.ToList<ManagerTrait>
	|-Enumerable.ToList<MessageResponse>
	|-Enumerable.ToList<JsonWriter.State[]>
	|-Enumerable.ToList<JToken>
	|-Enumerable.ToList<JsonProperty>
	|-Enumerable.ToList<OptionalChallenge>
	|-Enumerable.ToList<PlayerAwardContainer>
	|-Enumerable.ToList<PlayerAwardRec>
	|-Enumerable.ToList<PlayerData>
	|-Enumerable.ToList<PlayerStaticRec>
	|-Enumerable.ToList<PromiseResponseOption>
	|-Enumerable.ToList<RetiredPlayerRec>
	|-Enumerable.ToList<ScoutSearchPlayer>
	|-Enumerable.ToList<SeasonHistory>
	|-Enumerable.ToList<int[]>
	|-Enumerable.ToList<IGrouping<short, CareerEntry>>
	|-Enumerable.ToList<MemberInfo>
	|-Enumerable.ToList<string>
	|-Enumerable.ToList<KerningPair>
	|-Enumerable.ToList<TMP_Character>
	|-Enumerable.ToList<TMP_GlyphPairAdjustmentRecord>
	|-Enumerable.ToList<TMP_SpriteCharacter>
	|-Enumerable.ToList<TMP_SpriteGlyph>
	|-Enumerable.ToList<TextStringDictionary>
	|-Enumerable.ToList<Top3Players>
	|-Enumerable.ToList<Transfer>
	|-Enumerable.ToList<AndroidJavaObject>
	|-Enumerable.ToList<Animator>
	|-Enumerable.ToList<GameObject>
	|-Enumerable.ToList<WinProductDescription>
	|-Enumerable.ToList<GooglePurchase>
	|-Enumerable.ToList<ProductDefinition>
	|-Enumerable.ToList<VolumeParameter>
	|-Enumerable.ToList<Glyph>
	|-Enumerable.ToList<Transform>
	|-Enumerable.ToList<UsersManagerTraits>
	|-Enumerable.ToList<object>
	|
	|-RVA: 0x1C91594 Offset: 0x1C91594 VA: 0x1C91594
	|-Enumerable.ToList<ButtonInfo>
	|
	|-RVA: 0x1C91644 Offset: 0x1C91644 VA: 0x1C91644
	|-Enumerable.ToList<CupTeamsInfo>
	|
	|-RVA: 0x1C916F4 Offset: 0x1C916F4 VA: 0x1C916F4
	|-Enumerable.ToList<LeagueWeekNumInfo>
	|
	|-RVA: 0x1C91DD4 Offset: 0x1C91DD4 VA: 0x1C91DD4
	|-Enumerable.ToList<ResponseEffectID>
	|-Enumerable.ToList<Tactics.PlayerRoles>
	|-Enumerable.ToList<TacticsController.TacticsInstructionRole>
	|-Enumerable.ToList<ePlayerSquadStatus>
	|-Enumerable.ToList<Int32Enum>
	|
	|-RVA: 0x1C917A4 Offset: 0x1C917A4 VA: 0x1C917A4
	|-Enumerable.ToList<byte>
	|
	|-RVA: 0x1C91854 Offset: 0x1C91854 VA: 0x1C91854
	|-Enumerable.ToList<KeyValuePair<short, CareerEntry>>
	|-Enumerable.ToList<KeyValuePair<short, Club>>
	|-Enumerable.ToList<KeyValuePair<short, object>>
	|
	|-RVA: 0x1C91A64 Offset: 0x1C91A64 VA: 0x1C91A64
	|-Enumerable.ToList<KeyValuePair<int, ContinentalComp>>
	|-Enumerable.ToList<KeyValuePair<int, CupData>>
	|-Enumerable.ToList<KeyValuePair<int, LeagueData>>
	|-Enumerable.ToList<KeyValuePair<int, PlayerData>>
	|-Enumerable.ToList<KeyValuePair<int, List<int>>>
	|-Enumerable.ToList<KeyValuePair<int, string>>
	|-Enumerable.ToList<KeyValuePair<int, GameObject>>
	|-Enumerable.ToList<KeyValuePair<int, object>>
	|
	|-RVA: 0x1C91904 Offset: 0x1C91904 VA: 0x1C91904
	|-Enumerable.ToList<KeyValuePair<int, short>>
	|
	|-RVA: 0x1C919B4 Offset: 0x1C919B4 VA: 0x1C919B4
	|-Enumerable.ToList<KeyValuePair<int, int>>
	|
	|-RVA: 0x1C91B14 Offset: 0x1C91B14 VA: 0x1C91B14
	|-Enumerable.ToList<KeyValuePair<int, float>>
	|
	|-RVA: 0x1C91BC4 Offset: 0x1C91BC4 VA: 0x1C91BC4
	|-Enumerable.ToList<double>
	|
	|-RVA: 0x1C91C74 Offset: 0x1C91C74 VA: 0x1C91C74
	|-Enumerable.ToList<short>
	|
	|-RVA: 0x1C91D24 Offset: 0x1C91D24 VA: 0x1C91D24
	|-Enumerable.ToList<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA72EC Offset: 0xDA72EC VA: 0xDA72EC
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16B1E48 Offset: 0x16B1E48 VA: 0x16B1E48
	|-Enumerable.ToDictionary<Participant, string>
	|-Enumerable.ToDictionary<MultiplayerParticipant, string>
	|-Enumerable.ToDictionary<Product, string>
	|-Enumerable.ToDictionary<object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA72FC Offset: 0xDA72FC VA: 0xDA72FC
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16B1750 Offset: 0x16B1750 VA: 0x16B1750
	|-Enumerable.ToDictionary<JsonProperty, JsonProperty, JsonSerializerInternalReader.PropertyPresence>
	|-Enumerable.ToDictionary<object, object, Int32Enum>
	|
	|-RVA: 0x16B05BC Offset: 0x16B05BC VA: 0x16B05BC
	|-Enumerable.ToDictionary<KeyValuePair<ManagerType, List<UsersManagerTraits>>, ManagerType, List<UsersManagerTraits>>
	|-Enumerable.ToDictionary<KeyValuePair<Int32Enum, object>, Int32Enum, object>
	|
	|-RVA: 0x16AE278 Offset: 0x16AE278 VA: 0x16AE278
	|-Enumerable.ToDictionary<KeyValuePair<DateTime, int>, DateTime, int>
	|
	|-RVA: 0x16AED28 Offset: 0x16AED28 VA: 0x16AED28
	|-Enumerable.ToDictionary<KeyValuePair<short, Club>, short, Club>
	|-Enumerable.ToDictionary<KeyValuePair<short, object>, short, object>
	|
	|-RVA: 0x16AE608 Offset: 0x16AE608 VA: 0x16AE608
	|-Enumerable.ToDictionary<KeyValuePair<short, double>, short, double>
	|
	|-RVA: 0x16AE994 Offset: 0x16AE994 VA: 0x16AE994
	|-Enumerable.ToDictionary<KeyValuePair<short, short>, short, short>
	|
	|-RVA: 0x16AF0B8 Offset: 0x16AF0B8 VA: 0x16AF0B8
	|-Enumerable.ToDictionary<KeyValuePair<short, float>, short, float>
	|
	|-RVA: 0x16AFEB4 Offset: 0x16AFEB4 VA: 0x16AFEB4
	|-Enumerable.ToDictionary<KeyValuePair<int, LeagueData>, int, LeagueData>
	|-Enumerable.ToDictionary<KeyValuePair<int, PlayerData>, int, PlayerData>
	|-Enumerable.ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>
	|-Enumerable.ToDictionary<KeyValuePair<int, string>, int, string>
	|-Enumerable.ToDictionary<KeyValuePair<int, object>, int, object>
	|
	|-RVA: 0x16AF430 Offset: 0x16AF430 VA: 0x16AF430
	|-Enumerable.ToDictionary<KeyValuePair<int, byte>, int, byte>
	|
	|-RVA: 0x16AF7AC Offset: 0x16AF7AC VA: 0x16AF7AC
	|-Enumerable.ToDictionary<KeyValuePair<int, double>, int, double>
	|
	|-RVA: 0x16AFB38 Offset: 0x16AFB38 VA: 0x16AFB38
	|-Enumerable.ToDictionary<KeyValuePair<int, int>, int, int>
	|
	|-RVA: 0x16B0244 Offset: 0x16B0244 VA: 0x16B0244
	|-Enumerable.ToDictionary<KeyValuePair<int, float>, int, float>
	|
	|-RVA: 0x16B094C Offset: 0x16B094C VA: 0x16B094C
	|-Enumerable.ToDictionary<KeyValuePair<string, object>, string, object>
	|-Enumerable.ToDictionary<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x16B0CDC Offset: 0x16B0CDC VA: 0x16B0CDC
	|-Enumerable.ToDictionary<short, short, byte>
	|
	|-RVA: 0x16B1058 Offset: 0x16B1058 VA: 0x16B1058
	|-Enumerable.ToDictionary<short, short, short>
	|
	|-RVA: 0x16B13D4 Offset: 0x16B13D4 VA: 0x16B13D4
	|-Enumerable.ToDictionary<IGrouping<ManagerType, UsersManagerTraits>, ManagerType, List<UsersManagerTraits>>
	|-Enumerable.ToDictionary<object, Int32Enum, object>
	|
	|-RVA: 0x16B1ACC Offset: 0x16B1ACC VA: 0x16B1ACC
	|-Enumerable.ToDictionary<IGrouping<string, KeyValuePair<string, string>>, string, string>
	|-Enumerable.ToDictionary<object, object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA730C Offset: 0xDA730C VA: 0xDA730C
	// RVA: -1 Offset: -1
	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AE28C Offset: 0x16AE28C VA: 0x16AE28C
	|-Enumerable.ToDictionary<KeyValuePair<DateTime, int>, DateTime, int>
	|
	|-RVA: 0x16AE61C Offset: 0x16AE61C VA: 0x16AE61C
	|-Enumerable.ToDictionary<KeyValuePair<short, double>, short, double>
	|
	|-RVA: 0x16AE9A8 Offset: 0x16AE9A8 VA: 0x16AE9A8
	|-Enumerable.ToDictionary<KeyValuePair<short, short>, short, short>
	|
	|-RVA: 0x16AED3C Offset: 0x16AED3C VA: 0x16AED3C
	|-Enumerable.ToDictionary<KeyValuePair<short, object>, short, object>
	|
	|-RVA: 0x16AF0CC Offset: 0x16AF0CC VA: 0x16AF0CC
	|-Enumerable.ToDictionary<KeyValuePair<short, float>, short, float>
	|
	|-RVA: 0x16AF444 Offset: 0x16AF444 VA: 0x16AF444
	|-Enumerable.ToDictionary<KeyValuePair<int, byte>, int, byte>
	|
	|-RVA: 0x16AF7C0 Offset: 0x16AF7C0 VA: 0x16AF7C0
	|-Enumerable.ToDictionary<KeyValuePair<int, double>, int, double>
	|
	|-RVA: 0x16AFB4C Offset: 0x16AFB4C VA: 0x16AFB4C
	|-Enumerable.ToDictionary<KeyValuePair<int, int>, int, int>
	|
	|-RVA: 0x16AFEC8 Offset: 0x16AFEC8 VA: 0x16AFEC8
	|-Enumerable.ToDictionary<KeyValuePair<int, object>, int, object>
	|
	|-RVA: 0x16B0258 Offset: 0x16B0258 VA: 0x16B0258
	|-Enumerable.ToDictionary<KeyValuePair<int, float>, int, float>
	|
	|-RVA: 0x16B05D0 Offset: 0x16B05D0 VA: 0x16B05D0
	|-Enumerable.ToDictionary<KeyValuePair<Int32Enum, object>, Int32Enum, object>
	|
	|-RVA: 0x16B0960 Offset: 0x16B0960 VA: 0x16B0960
	|-Enumerable.ToDictionary<KeyValuePair<object, object>, object, object>
	|
	|-RVA: 0x16B0CF0 Offset: 0x16B0CF0 VA: 0x16B0CF0
	|-Enumerable.ToDictionary<short, short, byte>
	|
	|-RVA: 0x16B106C Offset: 0x16B106C VA: 0x16B106C
	|-Enumerable.ToDictionary<short, short, short>
	|
	|-RVA: 0x16B13E8 Offset: 0x16B13E8 VA: 0x16B13E8
	|-Enumerable.ToDictionary<object, Int32Enum, object>
	|
	|-RVA: 0x16B1764 Offset: 0x16B1764 VA: 0x16B1764
	|-Enumerable.ToDictionary<object, object, Int32Enum>
	|
	|-RVA: 0x16B1AE0 Offset: 0x16B1AE0 VA: 0x16B1AE0
	|-Enumerable.ToDictionary<object, object, object>
	*/

	[ExtensionAttribute] // RVA: 0xDA731C Offset: 0xDA731C VA: 0xDA731C
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> OfType<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EAA60 Offset: 0x18EAA60 VA: 0x18EAA60
	|-Enumerable.OfType<InternalsVisibleToAttribute>
	|-Enumerable.OfType<object>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA732C Offset: 0xDA732C VA: 0xDA732C
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> OfTypeIterator<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EAAE4 Offset: 0x18EAAE4 VA: 0x18EAAE4
	|-Enumerable.OfTypeIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7390 Offset: 0xDA7390 VA: 0xDA7390
	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Cast<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EA7B8 Offset: 0x18EA7B8 VA: 0x18EA7B8
	|-Enumerable.Cast<IEvent>
	|-Enumerable.Cast<ISavedGameMetadata>
	|-Enumerable.Cast<JProperty>
	|-Enumerable.Cast<IndexedAttribute>
	|-Enumerable.Cast<Attribute>
	|-Enumerable.Cast<FieldInfo>
	|-Enumerable.Cast<EnumMemberAttribute>
	|-Enumerable.Cast<object>
	|
	|-RVA: 0x18EA6FC Offset: 0x18EA6FC VA: 0x18EA6FC
	|-Enumerable.Cast<ScoutStartAssignmentModal.ScoutAssignmentParameter>
	|-Enumerable.Cast<Int32Enum>
	|
	|-RVA: 0x18EA640 Offset: 0x18EA640 VA: 0x18EA640
	|-Enumerable.Cast<DictionaryEntry>
	*/

	[IteratorStateMachineAttribute] // RVA: 0xDA73A0 Offset: 0xDA73A0 VA: 0xDA73A0
	// RVA: -1 Offset: -1
	private static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EA874 Offset: 0x18EA874 VA: 0x18EA874
	|-Enumerable.CastIterator<DictionaryEntry>
	|
	|-RVA: 0x18EA8E4 Offset: 0x18EA8E4 VA: 0x18EA8E4
	|-Enumerable.CastIterator<Int32Enum>
	|
	|-RVA: 0x18EA954 Offset: 0x18EA954 VA: 0x18EA954
	|-Enumerable.CastIterator<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7404 Offset: 0xDA7404 VA: 0xDA7404
	// RVA: -1 Offset: -1
	public static TSource First<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F48080 Offset: 0x1F48080 VA: 0x1F48080
	|-Enumerable.First<ClubConfidenceConstants.ConfidenceHighlight>
	|-Enumerable.First<Int32Enum>
	|
	|-RVA: 0x1F484A4 Offset: 0x1F484A4 VA: 0x1F484A4
	|-Enumerable.First<ClubScheduleInfo>
	|-Enumerable.First<Cup>
	|-Enumerable.First<CandidateFunctionMember>
	|-Enumerable.First<PromotionLog>
	|-Enumerable.First<IGrouping<short, CareerEntry>>
	|-Enumerable.First<MemberInfo>
	|-Enumerable.First<string>
	|-Enumerable.First<object>
	|
	|-RVA: 0x1F46FE0 Offset: 0x1F46FE0 VA: 0x1F46FE0
	|-Enumerable.First<KeyValuePair<ManagerType, List<UsersManagerTraits>>>
	|-Enumerable.First<KeyValuePair<Int32Enum, object>>
	|
	|-RVA: 0x1F452DC Offset: 0x1F452DC VA: 0x1F452DC
	|-Enumerable.First<KeyValuePair<byte, byte>>
	|
	|-RVA: 0x1F456F4 Offset: 0x1F456F4 VA: 0x1F456F4
	|-Enumerable.First<KeyValuePair<byte, string>>
	|-Enumerable.First<KeyValuePair<byte, object>>
	|
	|-RVA: 0x1F46364 Offset: 0x1F46364 VA: 0x1F46364
	|-Enumerable.First<KeyValuePair<short, CareerEntry>>
	|-Enumerable.First<KeyValuePair<short, object>>
	|
	|-RVA: 0x1F45B20 Offset: 0x1F45B20 VA: 0x1F45B20
	|-Enumerable.First<KeyValuePair<short, double>>
	|
	|-RVA: 0x1F45F4C Offset: 0x1F45F4C VA: 0x1F45F4C
	|-Enumerable.First<KeyValuePair<short, short>>
	|
	|-RVA: 0x1F46790 Offset: 0x1F46790 VA: 0x1F46790
	|-Enumerable.First<KeyValuePair<short, float>>
	|
	|-RVA: 0x1F46BB4 Offset: 0x1F46BB4 VA: 0x1F46BB4
	|-Enumerable.First<KeyValuePair<int, LeagueData>>
	|-Enumerable.First<KeyValuePair<int, PlayerData>>
	|-Enumerable.First<KeyValuePair<int, SaveMetadata>>
	|-Enumerable.First<KeyValuePair<int, cPlayer>>
	|-Enumerable.First<KeyValuePair<int, object>>
	|
	|-RVA: 0x1F4740C Offset: 0x1F4740C VA: 0x1F4740C
	|-Enumerable.First<KeyValuePair<string, JSONNode>>
	|-Enumerable.First<KeyValuePair<string, string>>
	|-Enumerable.First<KeyValuePair<string, JSONNode>>
	|-Enumerable.First<KeyValuePair<object, object>>
	|
	|-RVA: 0x1F47838 Offset: 0x1F47838 VA: 0x1F47838
	|-Enumerable.First<short>
	|
	|-RVA: 0x1F47C5C Offset: 0x1F47C5C VA: 0x1F47C5C
	|-Enumerable.First<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA7414 Offset: 0xDA7414 VA: 0xDA7414
	// RVA: -1 Offset: -1
	public static TSource First<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F488C8 Offset: 0x1F488C8 VA: 0x1F488C8
	|-Enumerable.First<ChallengeCompleted>
	|-Enumerable.First<Cup>
	|-Enumerable.First<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7424 Offset: 0xDA7424 VA: 0xDA7424
	// RVA: -1 Offset: -1
	public static TSource FirstOrDefault<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F48F18 Offset: 0x1F48F18 VA: 0x1F48F18
	|-Enumerable.FirstOrDefault<GraphData.CategoryData>
	|-Enumerable.FirstOrDefault<ConstructorInfo>
	|-Enumerable.FirstOrDefault<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7434 Offset: 0xDA7434 VA: 0xDA7434
	// RVA: -1 Offset: -1
	public static TSource FirstOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F49334 Offset: 0x1F49334 VA: 0x1F49334
	|-Enumerable.FirstOrDefault<ChallengeCompleted>
	|-Enumerable.FirstOrDefault<ChallengeData>
	|-Enumerable.FirstOrDefault<ClubObjectivesData>
	|-Enumerable.FirstOrDefault<ManagerTrait>
	|-Enumerable.FirstOrDefault<MessageTemplate>
	|-Enumerable.FirstOrDefault<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo>
	|-Enumerable.FirstOrDefault<PlayerAwardContainer>
	|-Enumerable.FirstOrDefault<PromotionLog>
	|-Enumerable.FirstOrDefault<PurchasedShopItem>
	|-Enumerable.FirstOrDefault<TableMapping.Column>
	|-Enumerable.FirstOrDefault<MethodInfo>
	|-Enumerable.FirstOrDefault<TacticsGridSpace>
	|-Enumerable.FirstOrDefault<TacticsPlayer>
	|-Enumerable.FirstOrDefault<Trophy>
	|-Enumerable.FirstOrDefault<AndroidJavaObject>
	|-Enumerable.FirstOrDefault<Product>
	|-Enumerable.FirstOrDefault<DebugUIHandlerWidget>
	|-Enumerable.FirstOrDefault<UsersManagerTraits>
	|-Enumerable.FirstOrDefault<object>
	|
	|-RVA: 0x1F48BE4 Offset: 0x1F48BE4 VA: 0x1F48BE4
	|-Enumerable.FirstOrDefault<KeyValuePair<short, string>>
	|-Enumerable.FirstOrDefault<KeyValuePair<short, object>>
	|
	|-RVA: 0x1F49648 Offset: 0x1F49648 VA: 0x1F49648
	|-Enumerable.FirstOrDefault<RaycastHit2D>
	*/

	[ExtensionAttribute] // RVA: 0xDA7444 Offset: 0xDA7444 VA: 0xDA7444
	// RVA: -1 Offset: -1
	public static TSource Last<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4BE50 Offset: 0x1F4BE50 VA: 0x1F4BE50
	|-Enumerable.Last<BalanceSheet>
	|-Enumerable.Last<CareerEntry>
	|-Enumerable.Last<ClubScheduleInfo>
	|-Enumerable.Last<FixtureSet>
	|-Enumerable.Last<string>
	|-Enumerable.Last<KerningPair>
	|-Enumerable.Last<Expression>
	|-Enumerable.Last<object>
	|
	|-RVA: 0x1F499E8 Offset: 0x1F499E8 VA: 0x1F499E8
	|-Enumerable.Last<char>
	|
	|-RVA: 0x1F49E74 Offset: 0x1F49E74 VA: 0x1F49E74
	|-Enumerable.Last<KeyValuePair<byte, string>>
	|-Enumerable.Last<KeyValuePair<byte, object>>
	|
	|-RVA: 0x1F4A308 Offset: 0x1F4A308 VA: 0x1F4A308
	|-Enumerable.Last<KeyValuePair<short, double>>
	|
	|-RVA: 0x1F4A79C Offset: 0x1F4A79C VA: 0x1F4A79C
	|-Enumerable.Last<KeyValuePair<short, short>>
	|
	|-RVA: 0x1F4AC20 Offset: 0x1F4AC20 VA: 0x1F4AC20
	|-Enumerable.Last<KeyValuePair<short, float>>
	|
	|-RVA: 0x1F4B0AC Offset: 0x1F4B0AC VA: 0x1F4B0AC
	|-Enumerable.Last<DateTime>
	|
	|-RVA: 0x1F4B538 Offset: 0x1F4B538 VA: 0x1F4B538
	|-Enumerable.Last<short>
	|
	|-RVA: 0x1F4B9C4 Offset: 0x1F4B9C4 VA: 0x1F4B9C4
	|-Enumerable.Last<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA7454 Offset: 0xDA7454 VA: 0xDA7454
	// RVA: -1 Offset: -1
	public static TSource LastOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4C2DC Offset: 0x1F4C2DC VA: 0x1F4C2DC
	|-Enumerable.LastOrDefault<MemberInfo>
	|-Enumerable.LastOrDefault<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7464 Offset: 0xDA7464 VA: 0xDA7464
	// RVA: -1 Offset: -1
	public static TSource Single<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4C5B4 Offset: 0x1F4C5B4 VA: 0x1F4C5B4
	|-Enumerable.Single<MemberInfo>
	|-Enumerable.Single<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7474 Offset: 0xDA7474 VA: 0xDA7474
	// RVA: -1 Offset: -1
	public static TSource Single<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4CA64 Offset: 0x1F4CA64 VA: 0x1F4CA64
	|-Enumerable.Single<DiscriminatedUnionConverter.UnionCase>
	|-Enumerable.Single<Sprite>
	|-Enumerable.Single<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7484 Offset: 0xDA7484 VA: 0xDA7484
	// RVA: -1 Offset: -1
	public static TSource SingleOrDefault<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4CD90 Offset: 0x1F4CD90 VA: 0x1F4CD90
	|-Enumerable.SingleOrDefault<MemberInfo>
	|-Enumerable.SingleOrDefault<string>
	|-Enumerable.SingleOrDefault<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7494 Offset: 0xDA7494 VA: 0xDA7494
	// RVA: -1 Offset: -1
	public static TSource SingleOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4D230 Offset: 0x1F4D230 VA: 0x1F4D230
	|-Enumerable.SingleOrDefault<DiscriminatedUnionConverter.UnionCase>
	|-Enumerable.SingleOrDefault<ConstructorInfo>
	|-Enumerable.SingleOrDefault<PlayerEditorConnectionEvents.MessageTypeSubscribers>
	|-Enumerable.SingleOrDefault<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA74A4 Offset: 0xDA74A4 VA: 0xDA74A4
	// RVA: -1 Offset: -1
	public static TSource ElementAt<TSource>(IEnumerable<TSource> source, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F44B94 Offset: 0x1F44B94 VA: 0x1F44B94
	|-Enumerable.ElementAt<FacilityUnlock>
	|-Enumerable.ElementAt<JToken>
	|-Enumerable.ElementAt<PlayerStaticRec>
	|-Enumerable.ElementAt<ScoutSearchPlayer>
	|-Enumerable.ElementAt<string>
	|-Enumerable.ElementAt<object>
	|
	|-RVA: 0x1F4270C Offset: 0x1F4270C VA: 0x1F4270C
	|-Enumerable.ElementAt<KeyValuePair<byte, int>>
	|
	|-RVA: 0x1F42AB0 Offset: 0x1F42AB0 VA: 0x1F42AB0
	|-Enumerable.ElementAt<KeyValuePair<byte, float>>
	|
	|-RVA: 0x1F42E54 Offset: 0x1F42E54 VA: 0x1F42E54
	|-Enumerable.ElementAt<KeyValuePair<short, double>>
	|
	|-RVA: 0x1F43CF4 Offset: 0x1F43CF4 VA: 0x1F43CF4
	|-Enumerable.ElementAt<KeyValuePair<int, SaveMetadata>>
	|-Enumerable.ElementAt<KeyValuePair<int, Scout>>
	|-Enumerable.ElementAt<KeyValuePair<int, string>>
	|-Enumerable.ElementAt<KeyValuePair<int, Tuple<int, int>>>
	|-Enumerable.ElementAt<KeyValuePair<int, object>>
	|
	|-RVA: 0x1F43200 Offset: 0x1F43200 VA: 0x1F43200
	|-Enumerable.ElementAt<KeyValuePair<int, bool>>
	|
	|-RVA: 0x1F435A4 Offset: 0x1F435A4 VA: 0x1F435A4
	|-Enumerable.ElementAt<KeyValuePair<int, double>>
	|
	|-RVA: 0x1F43950 Offset: 0x1F43950 VA: 0x1F43950
	|-Enumerable.ElementAt<KeyValuePair<int, int>>
	|
	|-RVA: 0x1F440A0 Offset: 0x1F440A0 VA: 0x1F440A0
	|-Enumerable.ElementAt<KeyValuePair<int, float>>
	|
	|-RVA: 0x1F44444 Offset: 0x1F44444 VA: 0x1F44444
	|-Enumerable.ElementAt<KeyValuePair<string, JSONNode>>
	|-Enumerable.ElementAt<KeyValuePair<string, JSONNode>>
	|-Enumerable.ElementAt<KeyValuePair<object, object>>
	|
	|-RVA: 0x1F447F0 Offset: 0x1F447F0 VA: 0x1F447F0
	|-Enumerable.ElementAt<int>
	|
	|-RVA: 0x1F44F38 Offset: 0x1F44F38 VA: 0x1F44F38
	|-Enumerable.ElementAt<uint>
	*/

	// RVA: 0x22BD4AC Offset: 0x22BD4AC VA: 0x22BD4AC
	public static IEnumerable<int> Range(int start, int count) { }

	[IteratorStateMachineAttribute] // RVA: 0xDA74B4 Offset: 0xDA74B4 VA: 0xDA74B4
	// RVA: 0x22BD59C Offset: 0x22BD59C VA: 0x22BD59C
	private static IEnumerable<int> RangeIterator(int start, int count) { }

	// RVA: -1 Offset: -1
	public static IEnumerable<TResult> Empty<TResult>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18EA9C4 Offset: 0x18EA9C4 VA: 0x18EA9C4
	|-Enumerable.Empty<TableMapping>
	|-Enumerable.Empty<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7518 Offset: 0xDA7518 VA: 0xDA7518
	// RVA: -1 Offset: -1
	public static bool Any<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A6A68 Offset: 0x16A6A68 VA: 0x16A6A68
	|-Enumerable.Any<CupScheduleRec>
	|-Enumerable.Any<LeagueScheduleRec>
	|-Enumerable.Any<ManagedClub>
	|-Enumerable.Any<JToken>
	|-Enumerable.Any<IndexedAttribute>
	|-Enumerable.Any<TableMapping.Column>
	|-Enumerable.Any<object>
	|-Enumerable.Any<ParameterInfo>
	|-Enumerable.Any<PlayerEditorConnectionEvents.MessageTypeSubscribers>
	|
	|-RVA: 0x16A6278 Offset: 0x16A6278 VA: 0x16A6278
	|-Enumerable.Any<KeyValuePair<int, FreeAgent>>
	|-Enumerable.Any<KeyValuePair<int, object>>
	|
	|-RVA: 0x16A6800 Offset: 0x16A6800 VA: 0x16A6800
	|-Enumerable.Any<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA7528 Offset: 0xDA7528 VA: 0xDA7528
	// RVA: -1 Offset: -1
	public static bool Any<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A6CD0 Offset: 0x16A6CD0 VA: 0x16A6CD0
	|-Enumerable.Any<CareerEntry>
	|-Enumerable.Any<ChallengeCompleted>
	|-Enumerable.Any<ChosenLeague>
	|-Enumerable.Any<ClubObjectivesData>
	|-Enumerable.Any<ClubScheduleInfo>
	|-Enumerable.Any<ConcernsQueueJob>
	|-Enumerable.Any<CupGroup>
	|-Enumerable.Any<FormationPosData>
	|-Enumerable.Any<OptionalChallenge>
	|-Enumerable.Any<PlayerPromise>
	|-Enumerable.Any<PromotionLog>
	|-Enumerable.Any<object>
	|-Enumerable.Any<AssemblyName>
	|-Enumerable.Any<MemberInfo>
	|-Enumerable.Any<MethodInfo>
	|-Enumerable.Any<PropertyInfo>
	|-Enumerable.Any<string>
	|-Enumerable.Any<Type>
	|-Enumerable.Any<TacticsPlayer>
	|-Enumerable.Any<Trophy>
	|-Enumerable.Any<AndroidJavaObject>
	|-Enumerable.Any<PlayerEditorConnectionEvents.MessageTypeSubscribers>
	|-Enumerable.Any<UsersManagerTraits>
	|
	|-RVA: 0x16A64E0 Offset: 0x16A64E0 VA: 0x16A64E0
	|-Enumerable.Any<short>
	|
	|-RVA: 0x16A6FF0 Offset: 0x16A6FF0 VA: 0x16A6FF0
	|-Enumerable.Any<RaycastHit2D>
	*/

	[ExtensionAttribute] // RVA: 0xDA7538 Offset: 0xDA7538 VA: 0xDA7538
	// RVA: -1 Offset: -1
	public static bool All<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A5F78 Offset: 0x16A5F78 VA: 0x16A5F78
	|-Enumerable.All<JsonSerializerInternalReader.CreatorPropertyContext>
	|-Enumerable.All<Expression>
	|-Enumerable.All<SwitchCase>
	|-Enumerable.All<object>
	|
	|-RVA: 0x16A5C78 Offset: 0x16A5C78 VA: 0x16A5C78
	|-Enumerable.All<bool>
	*/

	[ExtensionAttribute] // RVA: 0xDA7548 Offset: 0xDA7548 VA: 0xDA7548
	// RVA: -1 Offset: -1
	public static int Count<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB4670 Offset: 0x1FB4670 VA: 0x1FB4670
	|-Enumerable.Count<BalanceSheet>
	|-Enumerable.Count<ClubScheduleInfo>
	|-Enumerable.Count<FirstFixtureDetails>
	|-Enumerable.Count<Fixture>
	|-Enumerable.Count<FixtureSet>
	|-Enumerable.Count<MainChallenge>
	|-Enumerable.Count<MatchMessage>
	|-Enumerable.Count<Message>
	|-Enumerable.Count<JToken>
	|-Enumerable.Count<PlayerMessage>
	|-Enumerable.Count<PlayerPromise>
	|-Enumerable.Count<PlayerStaticRec>
	|-Enumerable.Count<TableMapping.Column>
	|-Enumerable.Count<object>
	|-Enumerable.Count<MemberInfo>
	|-Enumerable.Count<ParameterInfo>
	|-Enumerable.Count<string>
	|-Enumerable.Count<Top3Players>
	|-Enumerable.Count<Transfer>
	|-Enumerable.Count<TransferBid>
	|-Enumerable.Count<Trophy>
	|
	|-RVA: 0x1FB357C Offset: 0x1FB357C VA: 0x1FB357C
	|-Enumerable.Count<ButtonInfo>
	|
	|-RVA: 0x1FB38E0 Offset: 0x1FB38E0 VA: 0x1FB38E0
	|-Enumerable.Count<bool>
	|
	|-RVA: 0x1FB3C44 Offset: 0x1FB3C44 VA: 0x1FB3C44
	|-Enumerable.Count<char>
	|
	|-RVA: 0x1FB3FA8 Offset: 0x1FB3FA8 VA: 0x1FB3FA8
	|-Enumerable.Count<short>
	|
	|-RVA: 0x1FB430C Offset: 0x1FB430C VA: 0x1FB430C
	|-Enumerable.Count<int>
	|
	|-RVA: 0x1FB4CD0 Offset: 0x1FB4CD0 VA: 0x1FB4CD0
	|-Enumerable.Count<uint>
	*/

	[ExtensionAttribute] // RVA: 0xDA7558 Offset: 0xDA7558 VA: 0xDA7558
	// RVA: -1 Offset: -1
	public static int Count<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB49D4 Offset: 0x1FB49D4 VA: 0x1FB49D4
	|-Enumerable.Count<ChosenLeague>
	|-Enumerable.Count<ObiSolver.ParticleInActor>
	|-Enumerable.Count<object>
	|-Enumerable.Count<TacticsGridSpace>
	|-Enumerable.Count<DebugUI.Widget>
	|-Enumerable.Count<DebugUIHandlerWidget>
	*/

	[ExtensionAttribute] // RVA: 0xDA7568 Offset: 0xDA7568 VA: 0xDA7568
	// RVA: -1 Offset: -1
	public static long LongCount<TSource>(IEnumerable<TSource> source) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB7D98 Offset: 0x1FB7D98 VA: 0x1FB7D98
	|-Enumerable.LongCount<MultiplayerParticipant>
	|-Enumerable.LongCount<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7578 Offset: 0xDA7578 VA: 0xDA7578
	// RVA: -1 Offset: -1
	public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A8AB0 Offset: 0x16A8AB0 VA: 0x16A8AB0
	|-Enumerable.Contains<MatchBanHistory>
	|-Enumerable.Contains<Delegate>
	|-Enumerable.Contains<object>
	|-Enumerable.Contains<string>
	|
	|-RVA: 0x16A7338 Offset: 0x16A7338 VA: 0x16A7338
	|-Enumerable.Contains<byte>
	|
	|-RVA: 0x16A77E0 Offset: 0x16A77E0 VA: 0x16A77E0
	|-Enumerable.Contains<KeyValuePair<int, int>>
	|
	|-RVA: 0x16A7C88 Offset: 0x16A7C88 VA: 0x16A7C88
	|-Enumerable.Contains<KeyValuePair<object, object>>
	|
	|-RVA: 0x16A8160 Offset: 0x16A8160 VA: 0x16A8160
	|-Enumerable.Contains<short>
	|
	|-RVA: 0x16A8608 Offset: 0x16A8608 VA: 0x16A8608
	|-Enumerable.Contains<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA7588 Offset: 0xDA7588 VA: 0xDA7588
	// RVA: -1 Offset: -1
	public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A7434 Offset: 0x16A7434 VA: 0x16A7434
	|-Enumerable.Contains<byte>
	|
	|-RVA: 0x16A78DC Offset: 0x16A78DC VA: 0x16A78DC
	|-Enumerable.Contains<KeyValuePair<int, int>>
	|
	|-RVA: 0x16A7D9C Offset: 0x16A7D9C VA: 0x16A7D9C
	|-Enumerable.Contains<KeyValuePair<object, object>>
	|
	|-RVA: 0x16A825C Offset: 0x16A825C VA: 0x16A825C
	|-Enumerable.Contains<short>
	|
	|-RVA: 0x16A8704 Offset: 0x16A8704 VA: 0x16A8704
	|-Enumerable.Contains<int>
	|
	|-RVA: 0x16A8BAC Offset: 0x16A8BAC VA: 0x16A8BAC
	|-Enumerable.Contains<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA7598 Offset: 0xDA7598 VA: 0xDA7598
	// RVA: -1 Offset: -1
	public static TSource Aggregate<TSource>(IEnumerable<TSource> source, Func<TSource, TSource, TSource> func) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F41F44 Offset: 0x1F41F44 VA: 0x1F41F44
	|-Enumerable.Aggregate<KeyValuePair<int, SaveMetadata>>
	|-Enumerable.Aggregate<KeyValuePair<int, object>>
	|
	|-RVA: 0x1F42338 Offset: 0x1F42338 VA: 0x1F42338
	|-Enumerable.Aggregate<string>
	|-Enumerable.Aggregate<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA75A8 Offset: 0xDA75A8 VA: 0xDA75A8
	// RVA: 0x22BD664 Offset: 0x22BD664 VA: 0x22BD664
	public static int Sum(IEnumerable<int> source) { }

	[ExtensionAttribute] // RVA: 0xDA75B8 Offset: 0xDA75B8 VA: 0xDA75B8
	// RVA: 0x22BD958 Offset: 0x22BD958 VA: 0x22BD958
	public static float Sum(IEnumerable<float> source) { }

	[ExtensionAttribute] // RVA: 0xDA75C8 Offset: 0xDA75C8 VA: 0xDA75C8
	// RVA: 0x22BDBD4 Offset: 0x22BDBD4 VA: 0x22BDBD4
	public static double Sum(IEnumerable<double> source) { }

	[ExtensionAttribute] // RVA: 0xDA75D8 Offset: 0xDA75D8 VA: 0xDA75D8
	// RVA: -1 Offset: -1
	public static int Sum<TSource>(IEnumerable<TSource> source, Func<TSource, int> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB50A0 Offset: 0x1FB50A0 VA: 0x1FB50A0
	|-Enumerable.Sum<PromoAdvert>
	|-Enumerable.Sum<SeasonHistory>
	|-Enumerable.Sum<object>
	|-Enumerable.Sum<Trophy>
	|-Enumerable.Sum<TrophyList>
	|-Enumerable.Sum<UsersManagerTraits>
	|
	|-RVA: 0x1FB5034 Offset: 0x1FB5034 VA: 0x1FB5034
	|-Enumerable.Sum<KeyValuePair<int, int>>
	|
	|-RVA: 0x1FB5058 Offset: 0x1FB5058 VA: 0x1FB5058
	|-Enumerable.Sum<KeyValuePair<object, object>>
	|-Enumerable.Sum<KeyValuePair<string, SeasonHistory>>
	|
	|-RVA: 0x1FB507C Offset: 0x1FB507C VA: 0x1FB507C
	|-Enumerable.Sum<int>
	*/

	[ExtensionAttribute] // RVA: 0xDA75E8 Offset: 0xDA75E8 VA: 0xDA75E8
	// RVA: -1 Offset: -1
	public static float Sum<TSource>(IEnumerable<TSource> source, Func<TSource, float> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191FFF8 Offset: 0x191FFF8 VA: 0x191FFF8
	|-Enumerable.Sum<int>
	|
	|-RVA: 0x192001C Offset: 0x192001C VA: 0x192001C
	|-Enumerable.Sum<object>
	*/

	[ExtensionAttribute] // RVA: 0xDA75F8 Offset: 0xDA75F8 VA: 0xDA75F8
	// RVA: 0x22BDE4C Offset: 0x22BDE4C VA: 0x22BDE4C
	public static int Min(IEnumerable<int> source) { }

	[ExtensionAttribute] // RVA: 0xDA7608 Offset: 0xDA7608 VA: 0xDA7608
	// RVA: 0x22BE150 Offset: 0x22BE150 VA: 0x22BE150
	public static int Max(IEnumerable<int> source) { }

	[ExtensionAttribute] // RVA: 0xDA7618 Offset: 0xDA7618 VA: 0xDA7618
	// RVA: 0x22BE3EC Offset: 0x22BE3EC VA: 0x22BE3EC
	public static double Max(IEnumerable<double> source) { }
}

// Namespace: 
