# XO Game

A small, playable tic-tac-toe project with a Windows Forms app and a browser edition.

![Browser edition during a real local game](docs/screenshots/web-game-cover.png)

[Mobile preview](docs/screenshots/web-game-mobile.png)

## Experience

Play X against a computer that picks a random open square. Both editions track scores, recognize all eight winning lines and support a fresh round. Resetting cancels a pending computer turn. The browser edition also supports keyboard navigation and announces game status.

## Run

On Windows with .NET SDK 8:

```sh
dotnet run --project src/app/XandO.csproj
```

For the browser edition:

```sh
python3 -m http.server 8088 --directory web
```

Open `http://localhost:8088/`.

## Verification

- Windows project cross-builds with `-p:EnableWindowsTargeting=true`.
- `npm test`: 18 browser-rules tests pass, including all winning lines for X/O and a draw.
- `dotnet run --project tests/RulesCheck/RulesCheck.csproj`: 16 winning-line cases and a draw pass against the actual C# rules.
- Browser checks cover a column win, score changes, reset during the computer timer and responsive layouts.

Windows gameplay was not executed on Linux. [UI checks](tests/README.md)
