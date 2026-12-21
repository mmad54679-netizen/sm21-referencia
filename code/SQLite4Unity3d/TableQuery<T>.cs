// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 554290-554584

public class TableQuery<T> : BaseTableQuery, IEnumerable<T>, IEnumerable // TypeDefIndex: 10990
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48740 Offset: 0xE48740 VA: 0xE48740
	private SQLiteConnection <Connection>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE48750 Offset: 0xE48750 VA: 0xE48750
	private TableMapping <Table>k__BackingField; // 0x0
	private Expression _where; // 0x0
	private List<BaseTableQuery.Ordering> _orderBys; // 0x0
	private Nullable<int> _limit; // 0x0
	private Nullable<int> _offset; // 0x0
	private BaseTableQuery _joinInner; // 0x0
	private Expression _joinInnerKeySelector; // 0x0
	private BaseTableQuery _joinOuter; // 0x0
	private Expression _joinOuterKeySelector; // 0x0
	private Expression _joinSelector; // 0x0
	private Expression _selector; // 0x0
	private bool _deferred; // 0x0

	// Properties
	public SQLiteConnection Connection { get; set; }
	public TableMapping Table { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62D5C Offset: 0xE62D5C VA: 0xE62D5C
	// RVA: -1 Offset: -1
	public SQLiteConnection get_Connection() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFBB8 Offset: 0x25CFBB8 VA: 0x25CFBB8
	|-TableQuery<object>.get_Connection
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE62D6C Offset: 0xE62D6C VA: 0xE62D6C
	// RVA: -1 Offset: -1
	private void set_Connection(SQLiteConnection value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFBC0 Offset: 0x25CFBC0 VA: 0x25CFBC0
	|-TableQuery<object>.set_Connection
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE62D7C Offset: 0xE62D7C VA: 0xE62D7C
	// RVA: -1 Offset: -1
	public TableMapping get_Table() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFBC8 Offset: 0x25CFBC8 VA: 0x25CFBC8
	|-TableQuery<object>.get_Table
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE62D8C Offset: 0xE62D8C VA: 0xE62D8C
	// RVA: -1 Offset: -1
	private void set_Table(TableMapping value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFBD0 Offset: 0x25CFBD0 VA: 0x25CFBD0
	|-TableQuery<object>.set_Table
	*/

	// RVA: -1 Offset: -1
	private void .ctor(SQLiteConnection conn, TableMapping table) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFBD8 Offset: 0x25CFBD8 VA: 0x25CFBD8
	|-TableQuery<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(SQLiteConnection conn) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFC4C Offset: 0x25CFC4C VA: 0x25CFC4C
	|-TableQuery<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public TableQuery<U> Clone<U>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25433BC Offset: 0x25433BC VA: 0x25433BC
	|-TableQuery<object>.Clone<object>
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> Where(Expression<Func<T, bool>> predExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFD54 Offset: 0x25CFD54 VA: 0x25CFD54
	|-TableQuery<BestTeamAwardRec>.Where
	|-TableQuery<CareerItemRec>.Where
	|-TableQuery<ContinentalCompScheduleRec>.Where
	|-TableQuery<CupScheduleRec>.Where
	|-TableQuery<FixtureClubRec>.Where
	|-TableQuery<FixturePlayerRec>.Where
	|-TableQuery<FixtureRec>.Where
	|-TableQuery<GameAssistEventRec>.Where
	|-TableQuery<GameDisciplinaryEventRec>.Where
	|-TableQuery<GameGoalEventRec>.Where
	|-TableQuery<GameInjuryEventRec>.Where
	|-TableQuery<GameSubEventRec>.Where
	|-TableQuery<LeagueScheduleRec>.Where
	|-TableQuery<PlayerAwardRec>.Where
	|-TableQuery<RetiredPlayerRec>.Where
	|-TableQuery<object>.Where
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> Take(int n) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFE44 Offset: 0x25CFE44 VA: 0x25CFE44
	|-TableQuery<object>.Take
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> Skip(int n) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFEEC Offset: 0x25CFEEC VA: 0x25CFEEC
	|-TableQuery<object>.Skip
	*/

	// RVA: -1 Offset: -1
	public T ElementAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFF94 Offset: 0x25CFF94 VA: 0x25CFF94
	|-TableQuery<object>.ElementAt
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> Deferred() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CFFFC Offset: 0x25CFFFC VA: 0x25CFFFC
	|-TableQuery<object>.Deferred
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> OrderBy<U>(Expression<Func<T, U>> orderExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543198 Offset: 0x2543198 VA: 0x2543198
	|-TableQuery<object>.OrderBy<object>
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> OrderByDescending<U>(Expression<Func<T, U>> orderExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25431BC Offset: 0x25431BC VA: 0x25431BC
	|-TableQuery<object>.OrderByDescending<object>
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> ThenBy<U>(Expression<Func<T, U>> orderExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25431E0 Offset: 0x25431E0 VA: 0x25431E0
	|-TableQuery<object>.ThenBy<object>
	*/

	// RVA: -1 Offset: -1
	public TableQuery<T> ThenByDescending<U>(Expression<Func<T, U>> orderExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543204 Offset: 0x2543204 VA: 0x2543204
	|-TableQuery<object>.ThenByDescending<object>
	*/

	// RVA: -1 Offset: -1
	private TableQuery<T> AddOrderBy<U>(Expression<Func<T, U>> orderExpr, bool asc) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2542F20 Offset: 0x2542F20 VA: 0x2542F20
	|-TableQuery<object>.AddOrderBy<object>
	*/

	// RVA: -1 Offset: -1
	private void AddWhere(Expression pred) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D0034 Offset: 0x25D0034 VA: 0x25D0034
	|-TableQuery<object>.AddWhere
	*/

	// RVA: -1 Offset: -1
	public TableQuery<TResult> Join<TInner, TKey, TResult>(TableQuery<TInner> inner, Expression<Func<T, TKey>> outerKeySelector, Expression<Func<TInner, TKey>> innerKeySelector, Expression<Func<T, TInner, TResult>> resultSelector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543228 Offset: 0x2543228 VA: 0x2543228
	|-TableQuery<object>.Join<object, object, object>
	*/

	// RVA: -1 Offset: -1
	public TableQuery<TResult> Select<TResult>(Expression<Func<T, TResult>> selector) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543380 Offset: 0x2543380 VA: 0x2543380
	|-TableQuery<object>.Select<object>
	*/

	// RVA: -1 Offset: -1
	private SQLiteCommand GenerateCommand(string selectionList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D00C0 Offset: 0x25D00C0 VA: 0x25D00C0
	|-TableQuery<object>.GenerateCommand
	*/

	// RVA: -1 Offset: -1
	private TableQuery.CompileResult<T> CompileExpr(Expression expr, List<object> queryArgs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D0660 Offset: 0x25D0660 VA: 0x25D0660
	|-TableQuery<object>.CompileExpr
	*/

	// RVA: -1 Offset: -1
	private static object ConvertTo(object obj, Type t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D23A8 Offset: 0x25D23A8 VA: 0x25D23A8
	|-TableQuery<object>.ConvertTo
	*/

	// RVA: -1 Offset: -1
	private string CompileNullBinaryExpression(BinaryExpression expression, TableQuery.CompileResult<T> parameter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D24AC Offset: 0x25D24AC VA: 0x25D24AC
	|-TableQuery<object>.CompileNullBinaryExpression
	*/

	// RVA: -1 Offset: -1
	private string GetSqlName(Expression expr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2634 Offset: 0x25D2634 VA: 0x25D2634
	|-TableQuery<object>.GetSqlName
	*/

	// RVA: -1 Offset: -1
	public int Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D27CC Offset: 0x25D27CC VA: 0x25D27CC
	|-TableQuery<object>.Count
	*/

	// RVA: -1 Offset: -1
	public int Count(Expression<Func<T, bool>> predExpr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2854 Offset: 0x25D2854 VA: 0x25D2854
	|-TableQuery<object>.Count
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D28A0 Offset: 0x25D28A0 VA: 0x25D28A0
	|-TableQuery<FixtureRec>.GetEnumerator
	|-TableQuery<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2A34 Offset: 0x25D2A34 VA: 0x25D2A34
	|-TableQuery<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T First() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2A58 Offset: 0x25D2A58 VA: 0x25D2A58
	|-TableQuery<object>.First
	*/

	// RVA: -1 Offset: -1
	public T FirstOrDefault() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2AB8 Offset: 0x25D2AB8 VA: 0x25D2AB8
	|-TableQuery<object>.FirstOrDefault
	*/
}

// Namespace: 
