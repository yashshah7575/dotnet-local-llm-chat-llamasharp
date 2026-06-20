# Contributing

Contributions and suggestions are welcome. This is a portfolio / learning project.

## Getting started

```bash
git clone <your-fork-url>
cd dotnet-local-llm-chat-llamasharp
dotnet build
dotnet test       # fast: does not require a model
```

To try it end-to-end, download a public GGUF model (see the README) and run the
app with `LLM_MODEL_PATH` set.

## Guidelines

- Keep `Program.cs` thin; logic belongs in `Chat/`, `ModelLoading/`,
  `Prompts/`, `Configuration/`, or `ConsoleUi/`.
- Depend on interfaces (`IChatEngine`, `IModelValidator`, …), not concrete types.
- Anything that does not require a native model should be unit tested.
- **Never commit model files, `.env` files, or prompts with private data.**

## Pull requests

1. Branch, make focused commits.
2. Ensure `dotnet build` and `dotnet test` pass.
3. Open a PR describing the change.
