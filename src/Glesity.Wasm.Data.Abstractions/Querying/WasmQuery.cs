namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Supported comparison operators for <see cref="SqlCondition"/>.
/// </summary>
public enum SqlOperator : byte
{
    /// <summary>Equality comparison (<c>=</c>).</summary>
    Equal = 0,

    /// <summary>Inequality comparison (<c>&lt;&gt;</c>).</summary>
    NotEqual = 1,

    /// <summary>Greater-than comparison (<c>&gt;</c>).</summary>
    GreaterThan = 2,

    /// <summary>Greater-than-or-equal comparison (<c>&gt;=</c>).</summary>
    GreaterThanOrEqual = 3,

    /// <summary>Less-than comparison (<c>&lt;</c>).</summary>
    LessThan = 4,

    /// <summary>Less-than-or-equal comparison (<c>&lt;=</c>).</summary>
    LessThanOrEqual = 5,

    /// <summary>Pattern matching comparison (<c>LIKE</c>).</summary>
    Like = 6,

    /// <summary>Set membership comparison (<c>IN (...)</c>).</summary>
    In = 7,

    /// <summary>Null check (<c>IS NULL</c>).</summary>
    IsNull = 8,

    /// <summary>Non-null check (<c>IS NOT NULL</c>).</summary>
    IsNotNull = 9
}

/// <summary>
/// Represents a single parameterized filter predicate against a database column.
/// </summary>
public readonly struct SqlCondition
{
    /// <summary>Gets the target database column name.</summary>
    public string ColumnName { get; }

    /// <summary>Gets the comparison operator.</summary>
    public SqlOperator Operator { get; }

    /// <summary>Gets the pre-converted storage primitive value (or <see cref="IReadOnlyList{Object}"/> for <see cref="SqlOperator.In"/>).</summary>
    public object? Value { get; }

    /// <summary>Initializes a new instance of the <see cref="SqlCondition"/> struct.</summary>
    /// <param name="columnName">The target database column name.</param>
    /// <param name="op">The comparison operator.</param>
    /// <param name="value">The optional pre-converted storage value.</param>
    public SqlCondition(string columnName, SqlOperator op, object? value = null)
    {
        ValidationHelpers.ThrowIfNullOrWhiteSpace(columnName, nameof(columnName));
        ColumnName = columnName;
        Operator = op;
        Value = value;
    }
}

/// <summary>
/// Represents a single <c>ORDER BY</c> clause against a database column.
/// </summary>
public readonly struct SqlSort
{
    /// <summary>Gets the target database column name.</summary>
    public string ColumnName { get; }

    /// <summary>Gets a value indicating whether sorting is descending (<c>DESC</c>).</summary>
    public bool Descending { get; }

    /// <summary>Initializes a new instance of the <see cref="SqlSort"/> struct.</summary>
    /// <param name="columnName">The target database column name.</param>
    /// <param name="descending"><see langword="true"/> for descending order; otherwise, <see langword="false"/>.</param>
    public SqlSort(string columnName, bool descending = false)
    {
        ValidationHelpers.ThrowIfNullOrWhiteSpace(columnName, nameof(columnName));
        ColumnName = columnName;
        Descending = descending;
    }
}

/// <summary>
/// Driver-agnostic, AOT-safe fluent query builder supporting compile-time C# Interceptors
/// for lambda expressions as well as automatic in-memory fallback.
/// </summary>
/// <typeparam name="TEntity">The entity type queried.</typeparam>
public sealed class WasmQuery<TEntity>
{
    private readonly Func<WasmQuery<TEntity>, List<TEntity>>? _syncExecutor;
    private readonly Func<WasmQuery<TEntity>, CancellationToken, ValueTask<List<TEntity>>>? _asyncExecutor;
    private readonly List<SqlCondition> _conditions = [];
    private readonly List<SqlSort> _sorts = [];
    private List<Func<TEntity, bool>>? _fallbackPredicates;
    private Func<IEnumerable<TEntity>, IOrderedEnumerable<TEntity>>? _fallbackOrdering;

    /// <summary>Initializes a standalone specification query without bound executors.</summary>
    public WasmQuery()
    {
    }

    /// <summary>Initializes an executable query bound to synchronous and/or asynchronous executors.</summary>
    /// <param name="syncExecutor">The synchronous query execution delegate.</param>
    /// <param name="asyncExecutor">The optional asynchronous query execution delegate.</param>
    public WasmQuery(
        Func<WasmQuery<TEntity>, List<TEntity>>? syncExecutor,
        Func<WasmQuery<TEntity>, CancellationToken, ValueTask<List<TEntity>>>? asyncExecutor = null)
    {
        _syncExecutor = syncExecutor;
        _asyncExecutor = asyncExecutor;
    }

    /// <summary>Gets the ordered list of <c>AND</c>-combined SQL filter conditions.</summary>
    public IReadOnlyList<SqlCondition> Conditions => _conditions;

    /// <summary>Gets the ordered list of SQL <c>ORDER BY</c> clauses.</summary>
    public IReadOnlyList<SqlSort> Sorts => _sorts;

    /// <summary>Gets the optional maximum number of rows to return (<c>LIMIT</c>).</summary>
    public int? Limit { get; private set; }

    /// <summary>Gets the optional number of rows to skip (<c>OFFSET</c>).</summary>
    public int? Offset { get; private set; }

    /// <summary>Gets a value indicating whether any predicate or sort requires post-fetch in-memory evaluation.</summary>
    public bool HasClientSideEvaluation => _fallbackPredicates is not null || _fallbackOrdering is not null;

    /// <summary>
    /// Filters entities using a C# lambda predicate.
    /// Compiled into parameterized SQL conditions by source-generated C# Interceptors when possible,
    /// falling back to in-memory filtering for arbitrary delegates.
    /// </summary>
    /// <param name="predicate">The filter predicate.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> Where(Func<TEntity, bool> predicate)
    {
        if (predicate is null) throw new ArgumentNullException(nameof(predicate));
        _fallbackPredicates ??= [];
        _fallbackPredicates.Add(predicate);
        return this;
    }

    /// <summary>Appends a pre-translated parameterized <see cref="SqlCondition"/> (used by source-generated interceptors).</summary>
    /// <param name="condition">The SQL condition to append.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> WhereSql(SqlCondition condition)
    {
        _conditions.Add(condition);
        return this;
    }

    /// <summary>
    /// Sorts entities in ascending order by the selected property.
    /// Translated into SQL <c>ORDER BY</c> by source-generated C# Interceptors when possible.
    /// </summary>
    /// <typeparam name="TKey">The sort key type.</typeparam>
    /// <param name="keySelector">The property selector expression.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> OrderBy<TKey>(Func<TEntity, TKey> keySelector)
    {
        if (keySelector is null) throw new ArgumentNullException(nameof(keySelector));
        _fallbackOrdering = _fallbackOrdering is null
            ? items => items.OrderBy(keySelector)
            : items => _fallbackOrdering(items).ThenBy(keySelector);
        return this;
    }

    /// <summary>
    /// Sorts entities in descending order by the selected property.
    /// Translated into SQL <c>ORDER BY ... DESC</c> by source-generated C# Interceptors when possible.
    /// </summary>
    /// <typeparam name="TKey">The sort key type.</typeparam>
    /// <param name="keySelector">The property selector expression.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> OrderByDescending<TKey>(Func<TEntity, TKey> keySelector)
    {
        if (keySelector is null) throw new ArgumentNullException(nameof(keySelector));
        _fallbackOrdering = _fallbackOrdering is null
            ? items => items.OrderByDescending(keySelector)
            : items => _fallbackOrdering(items).ThenByDescending(keySelector);
        return this;
    }

    /// <summary>Appends a pre-translated <see cref="SqlSort"/> clause (used by source-generated interceptors).</summary>
    /// <param name="sort">The SQL sort descriptor to append.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> OrderBySql(SqlSort sort)
    {
        _sorts.Add(sort);
        return this;
    }

    /// <summary>Sets the number of rows to skip (<c>OFFSET</c>).</summary>
    /// <param name="offset">The non-negative number of rows to skip.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> Skip(int offset)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        Offset = offset;
        return this;
    }

    /// <summary>Sets the maximum number of rows to return (<c>LIMIT</c>).</summary>
    /// <param name="limit">The non-negative maximum number of rows to return.</param>
    /// <returns>The current <see cref="WasmQuery{TEntity}"/> instance for method chaining.</returns>
    public WasmQuery<TEntity> Take(int limit)
    {
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        Limit = limit;
        return this;
    }

    /// <summary>Synchronously executes the query and returns matching entities.</summary>
    /// <returns>A list of entities matching the query.</returns>
    public List<TEntity> ToList()
    {
        if (_syncExecutor is null)
            throw new NotSupportedException("This query is not bound to a synchronous database executor. Use ToListAsync() instead.");

        if (!HasClientSideEvaluation)
            return _syncExecutor(this);

        return ExecuteWithClientFallback(_syncExecutor);
    }

    /// <summary>Synchronously executes the query and returns the first matching entity, or <see langword="default"/>.</summary>
    /// <returns>The first matching entity, or <see langword="default"/> if none found.</returns>
    public TEntity? FirstOrDefault()
    {
        if (!HasClientSideEvaluation)
        {
            var previousLimit = Limit;
            Limit = 1;
            try
            {
                var results = ToList();
                return results.Count > 0 ? results[0] : default;
            }
            finally
            {
                Limit = previousLimit;
            }
        }

        var items = ToList();
        return items.Count > 0 ? items[0] : default;
    }

    /// <summary>Asynchronously executes the query and returns matching entities.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list of entities matching the query.</returns>
    public ValueTask<List<TEntity>> ToListAsync(CancellationToken cancellationToken = default)
    {
        if (_asyncExecutor is null && _syncExecutor is null)
            throw new NotSupportedException("This query is not bound to a database executor.");

        if (!HasClientSideEvaluation)
        {
            return _asyncExecutor is not null
                ? _asyncExecutor(this, cancellationToken)
                : new ValueTask<List<TEntity>>(_syncExecutor!(this));
        }

        return ExecuteWithClientFallbackAsync(cancellationToken);
    }

    /// <summary>Asynchronously executes the query and returns the first matching entity, or <see langword="default"/>.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The first matching entity, or <see langword="default"/> if none found.</returns>
    public async ValueTask<TEntity?> FirstOrDefaultAsync(CancellationToken cancellationToken = default)
    {
        if (!HasClientSideEvaluation)
        {
            var previousLimit = Limit;
            Limit = 1;
            try
            {
                var results = await ToListAsync(cancellationToken).ConfigureAwait(false);
                return results.Count > 0 ? results[0] : default;
            }
            finally
            {
                Limit = previousLimit;
            }
        }

        var items = await ToListAsync(cancellationToken).ConfigureAwait(false);
        return items.Count > 0 ? items[0] : default;
    }

    private List<TEntity> ExecuteWithClientFallback(Func<WasmQuery<TEntity>, List<TEntity>> executor)
    {
        var savedOffset = Offset;
        var savedLimit = Limit;
        Offset = null;
        Limit = null;
        try
        {
            var raw = executor(this);
            return ApplyClientSideOperations(raw, savedOffset, savedLimit);
        }
        finally
        {
            Offset = savedOffset;
            Limit = savedLimit;
        }
    }

    private async ValueTask<List<TEntity>> ExecuteWithClientFallbackAsync(CancellationToken cancellationToken)
    {
        var savedOffset = Offset;
        var savedLimit = Limit;
        Offset = null;
        Limit = null;
        try
        {
            var raw = _asyncExecutor is not null
                ? await _asyncExecutor(this, cancellationToken).ConfigureAwait(false)
                : _syncExecutor!(this);
            return ApplyClientSideOperations(raw, savedOffset, savedLimit);
        }
        finally
        {
            Offset = savedOffset;
            Limit = savedLimit;
        }
    }

    private List<TEntity> ApplyClientSideOperations(List<TEntity> items, int? offset, int? limit)
    {
        IEnumerable<TEntity> sequence = items;

        if (_fallbackPredicates is not null)
        {
            for (var i = 0; i < _fallbackPredicates.Count; i++)
                sequence = sequence.Where(_fallbackPredicates[i]);
        }

        if (_fallbackOrdering is not null)
            sequence = _fallbackOrdering(sequence);

        if (offset is > 0)
            sequence = sequence.Skip(offset.Value);

        if (limit is >= 0)
            sequence = sequence.Take(limit.Value);

        return sequence as List<TEntity> ?? sequence.ToList();
    }
}