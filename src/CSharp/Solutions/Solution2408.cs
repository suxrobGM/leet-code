namespace LeetCode.Solutions;

public class Solution2408
{
    /// <summary>
    /// 2408. Design SQL - Medium
    /// <a href="https://leetcode.com/problems/design-sql">See the problem</a>
    /// </summary>
    public class SQL
    {
        private const string NullCell = "<null>";

        private readonly Dictionary<string, Table> _tables;

        public SQL(IList<string> names, IList<int> columns)
        {
            _tables = [];

            for (int i = 0; i < names.Count; i++)
            {
                _tables[names[i]] = new Table(columns[i]);
            }
        }

        public bool Ins(string name, IList<string> row)
        {
            if (!_tables.TryGetValue(name, out var table) || row.Count != table.ColumnCount)
            {
                return false;
            }

            table.Rows[table.NextId++] = row;
            return true;
        }

        public void Rmv(string name, int rowId)
        {
            if (_tables.TryGetValue(name, out var table))
            {
                table.Rows.Remove(rowId);
            }
        }

        public string Sel(string name, int rowId, int columnId)
        {
            if (!_tables.TryGetValue(name, out var table)
                || !table.Rows.TryGetValue(rowId, out var row)
                || columnId < 1
                || columnId > table.ColumnCount)
            {
                return NullCell;
            }

            return row[columnId - 1];
        }

        public IList<string> Exp(string name)
        {
            if (!_tables.TryGetValue(name, out var table))
            {
                return [];
            }

            return table.Rows.Select(entry => $"{entry.Key},{string.Join(',', entry.Value)}").ToList();
        }

        private class Table(int columnCount)
        {
            public int ColumnCount { get; } = columnCount;

            // Removed ids are never reused, so this only ever grows.
            public int NextId { get; set; } = 1;

            // Sorted by id so exports stay in insertion order, while removed rows take no space.
            public SortedDictionary<int, IList<string>> Rows { get; } = [];
        }
    }
}
