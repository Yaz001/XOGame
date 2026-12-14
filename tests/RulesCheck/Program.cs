using XandO;
int[][] lines = { new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8}, new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8}, new[] {0,4,8}, new[] {2,4,6} };
foreach (var mark in new[] {"X", "O"}) foreach (var line in lines) { var board = Enumerable.Repeat("", 9).ToArray(); foreach (var i in line) board[i] = mark; if (GameRules.Winner(board) != mark) throw new Exception("Missed winning line"); }
if (GameRules.Winner(new[] {"X", "O", "X", "X", "O", "O", "O", "X", "X"}) != null) throw new Exception("Incorrect draw result");
Console.WriteLine("All 16 winning-line cases and draw case passed.");
