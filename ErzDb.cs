using System.Text.Json;
using System.Text.RegularExpressions;

namespace Erzbyte.Data
{
    /// <summary>
    /// Lightweight, zero-dependency in-memory JSON query engine for .NET.
    /// Mirroring the API of ErzDb.js.
    /// </summary>
    public class ErzDb
    {
        private readonly Dictionary<string, List<Dictionary<string, object?>>> _db = new(StringComparer.OrdinalIgnoreCase);

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public async Task<T> LoadAsAsync<T>(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Datei nicht gefunden: {filePath}");

            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<T>(json, _jsonOptions)
                   ?? throw new InvalidOperationException($"JSON konnte nicht in {typeof(T).Name} geladen werden.");
        }

        public async Task SaveAsAsync<T>(string filePath, T obj)
        {
            var json = JsonSerializer.Serialize(obj, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task<List<Dictionary<string, object?>>> LoadJsonAsync(string name, string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"JSON-Datei nicht gefunden: {filePath}");

            var json = await File.ReadAllTextAsync(filePath);
            var rawList = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json, _jsonOptions) ?? [];

            var converted = rawList.Select(dict =>
                dict.ToDictionary(
                    kvp => kvp.Key,
                    kvp => ConvertJsonElement(kvp.Value),
                    StringComparer.OrdinalIgnoreCase
                )
            ).ToList();

            _db[name] = converted;
            return converted;
        }

        public async Task LoadAllAsync(IEnumerable<string> filePaths)
        {
            var tasks = filePaths.Select(path =>
            {
                var name = Path.GetFileNameWithoutExtension(path);
                return LoadJsonAsync(name, path);
            });
            await Task.WhenAll(tasks);
        }

        public async Task SaveJsonAsync(string name, string filePath)
        {
            var data = Get(name);
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }

        public List<Dictionary<string, object?>> Set(string name, List<Dictionary<string, object?>> data)
        {
            _db[name] = data ?? [];
            return _db[name];
        }

        public List<Dictionary<string, object?>> Get(string name)
            => _db.TryGetValue(name, out var list) ? list : [];

        public Dictionary<string, object?>? Find(string name, Func<Dictionary<string, object?>, bool> predicate)
            => Get(name).FirstOrDefault(predicate);

        public List<Dictionary<string, object?>> Filter(string name, Func<Dictionary<string, object?>, bool> predicate)
            => [.. Get(name).Where(predicate)];

        public int Count(string name, Dictionary<string, object?>? where = null)
            => where is { Count: > 0 } ? Query(name, new QueryOptions { Where = where }).Count : Get(name).Count;

        public Dictionary<string, object?> Insert(string name, Dictionary<string, object?> item)
        {
            if (!_db.ContainsKey(name))
                _db[name] = [];

            _db[name].Add(item);
            return item;
        }

        public int Update(string name, Func<Dictionary<string, object?>, bool> predicate, Dictionary<string, object?> patch)
        {
            int updated = 0;
            foreach (var entry in Get(name).Where(predicate))
            {
                foreach (var kvp in patch)
                    entry[kvp.Key] = kvp.Value;
                updated++;
            }
            return updated;
        }

        public int Remove(string name, Func<Dictionary<string, object?>, bool> predicate)
        {
            if (!_db.TryGetValue(name, out var list)) return 0;
            return list.RemoveAll(new Predicate<Dictionary<string, object?>>(predicate));
        }

        public List<Dictionary<string, object?>> Query(string name, QueryOptions? options = null)
        {
            options ??= new QueryOptions();
            IEnumerable<Dictionary<string, object?>> result = Get(name);

            // WHERE
            if (options.Where is { Count: > 0 })
            {
                result = result.Where(entry => options.Where.All(kvp =>
                {
                    entry.TryGetValue(kvp.Key, out var value);
                    var condition = kvp.Value;

                    if (condition is Func<object?, bool> fn)
                        return fn(value);

                    if (condition is string strCond && (strCond.Contains('*') || strCond.Contains('%')))
                    {
                        var escaped = Regex.Escape(strCond).Replace("\\*", ".*").Replace("%", ".*");
                        return Regex.IsMatch(value?.ToString() ?? string.Empty, $"^{escaped}$", RegexOptions.IgnoreCase);
                    }

                    return Equals(value?.ToString(), condition?.ToString());
                }));
            }

            var list = result.ToList();

            // SORT (natürliche Sortierung für String-Zahlen wie "2" vor "10")
            if (options.Sort is { Count: > 0 })
            {
                list.Sort((a, b) =>
                {
                    foreach (var sortKey in options.Sort)
                    {
                        var parts = sortKey.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        var field = parts[0];
                        var desc = parts.Length > 1 && parts[1].Equals("DESC", StringComparison.OrdinalIgnoreCase);

                        a.TryGetValue(field, out var av);
                        b.TryGetValue(field, out var bv);

                        var sa = av?.ToString();
                        var sb = bv?.ToString();

                        if (sa == sb) continue;
                        if (sa is null) return 1;
                        if (sb is null) return -1;

                        int cmp = (double.TryParse(sa, out var da) && double.TryParse(sb, out var dbVal))
                            ? da.CompareTo(dbVal)
                            : string.Compare(sa, sb, StringComparison.OrdinalIgnoreCase);

                        if (cmp != 0) return desc ? -cmp : cmp;
                    }
                    return 0;
                });
            }

            // OFFSET + LIMIT
            IEnumerable<Dictionary<string, object?>> paged = list;
            if (options.Offset > 0)
                paged = paged.Skip(options.Offset);
            if (options.Limit is >= 0)
                paged = paged.Take(options.Limit.Value);

            return [.. paged];
        }

        public DataTable ToDataTable(string name)
        {
            var rows = Get(name);
            var table = new DataTable(name);

            foreach (var row in rows)
            {
                foreach (var key in row.Keys)
                {
                    if (!table.Columns.Contains(key))
                        table.Columns.Add(key, typeof(string));
                }
            }

            foreach (var row in rows)
            {
                var dataRow = table.NewRow();
                foreach (var kvp in row)
                {
                    dataRow[kvp.Key] = kvp.Value?.ToString() ?? string.Empty;
                }
                table.Rows.Add(dataRow);
            }

            return table;
        }

        public List<Dictionary<string, object?>> FromDataTable(DataTable table, string? targetName = null)
        {
            var name = string.IsNullOrWhiteSpace(targetName) ? table.TableName : targetName;
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tabellenname darf nicht leer sein.");

            var list = new List<Dictionary<string, object?>>(table.Rows.Count);

            foreach (DataRow dataRow in table.Rows)
            {
                if (dataRow.RowState == DataRowState.Deleted)
                    continue;

                var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                foreach (DataColumn col in table.Columns)
                {
                    var val = dataRow[col];
                    dict[col.ColumnName] = val == DBNull.Value ? string.Empty : val.ToString();
                }
                list.Add(dict);
            }

            return Set(name, list);
        }

        public void SwapRows(string name, string keyField, string value1, string value2, string idField = "ID")
        {
            var list = Get(name);
            var r1 = list.FirstOrDefault(r => r.TryGetValue(keyField, out var v) && string.Equals(v?.ToString(), value1, StringComparison.OrdinalIgnoreCase));
            var r2 = list.FirstOrDefault(r => r.TryGetValue(keyField, out var v) && string.Equals(v?.ToString(), value2, StringComparison.OrdinalIgnoreCase));

            if (r1 is null || r2 is null)
                throw new InvalidOperationException("Eine der beiden Zeilen wurde nicht gefunden.");

            r1.TryGetValue(idField, out var id1);
            r2.TryGetValue(idField, out var id2);

            var copy1 = new Dictionary<string, object?>(r1, StringComparer.OrdinalIgnoreCase);
            var copy2 = new Dictionary<string, object?>(r2, StringComparer.OrdinalIgnoreCase);

            r1.Clear();
            foreach (var kvp in copy2) r1[kvp.Key] = kvp.Value;
            if (id1 is not null) r1[idField] = id1;

            r2.Clear();
            foreach (var kvp in copy1) r2[kvp.Key] = kvp.Value;
            if (id2 is not null) r2[idField] = id2;
        }

        private static object? ConvertJsonElement(JsonElement el) => el.ValueKind switch
        {
            JsonValueKind.String => el.GetString(),
            JsonValueKind.Number => el.GetRawText(),
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Null or JsonValueKind.Undefined => string.Empty,
            _ => el.ToString()
        };
    }

    public class QueryOptions
    {
        public Dictionary<string, object?>? Where { get; set; }
        public List<string>? Sort { get; set; }
        public int Offset { get; set; } = 0;
        public int? Limit { get; set; } = null;
    }
}
