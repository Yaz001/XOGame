namespace XandO;

public static class GameRules
{
    private static readonly int[][] Lines =
    {
        new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8},
        new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8},
        new[] {0, 4, 8}, new[] {2, 4, 6}
    };

    public static string? Winner(IReadOnlyList<string> cells)
    {
        foreach (var line in Lines)
            if (!string.IsNullOrEmpty(cells[line[0]]) && cells[line[0]] == cells[line[1]] && cells[line[1]] == cells[line[2]])
                return cells[line[0]];
        return null;
    }
}
