# Local LLM Chat with .NET and LLamaSharp

A clean, console-based **local LLM chat** application written in C# on .NET 8,
powered by [LLamaSharp](https://github.com/SciSharp/LLamaSharp) and **GGUF**
models. It runs entirely on your machine — no cloud, no API keys, no data
leaving your device.

> This repository uses local, offline inference only. No API keys, tokens, or
> network calls are required. **Model files are never committed.**

[![build](https://img.shields.io/badge/build-dotnet%208-blue)](#)
[![license](https://img.shields.io/badge/license-MIT-green)](LICENSE)

## What "local LLM" means

A *local* large language model runs the model weights on your own CPU/GPU
instead of calling a hosted service (OpenAI, Anthropic, etc.). You download a
quantized model file once (in the **GGUF** format) and run inference offline.

## Why run models locally

- **Privacy** — prompts and responses never leave your machine.
- **No cost / no rate limits** — once downloaded, inference is free.
- **Offline** — works without an internet connection.
- **Control** — pick the exact model and quantization for your hardware.

## Architecture

The app is split into small, single-responsibility components wired together by
a thin `Program.cs`. The console UI talks only to interfaces, never to
LLamaSharp directly:

```
Program.cs                     thin composition root
└── ConsoleUi/
    └── ConsoleChatApp          validate → load → REPL chat loop
        ├── Configuration/      ChatOptions + ChatOptionsFactory (args/env/defaults)
        ├── ModelLoading/       IModelValidator: friendly checks before native load
        ├── Prompts/            ISystemPromptProvider: configurable system prompt
        └── Chat/               IChatEngine + LLamaSharp implementation
```

```mermaid
flowchart TD
    P[Program.cs] --> A[ConsoleChatApp]
    A --> V[GgufModelValidator]
    A --> F[LlamaChatEngineFactory]
    F --> E[LlamaChatEngine]
    E --> L[(LLamaSharp + GGUF model)]
    A --> S[TemplateSystemPromptProvider]
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- A local **GGUF** model file (downloaded separately — see below)
- ~2-8 GB free disk + RAM depending on the model/quantization

## How to download a GGUF model

Models are **not** included in this repo. Download a small, openly licensed
model from a public source such as [Hugging Face](https://huggingface.co/models?library=gguf).
Good starter choices are small instruct models in `Q4_K_M` quantization
(a few GB). For example, search for a `*.gguf` build of a small open model and
save it locally:

```bash
mkdir -p models
# Download your chosen .gguf into ./models (use the model card's instructions).
# Example placeholder:
#   curl -L -o models/model.gguf "<public-gguf-download-url>"
```

> Always review and comply with the model's license before use.

## How to run

```bash
git clone <repo-url>
cd dotnet-local-llm-chat-llamasharp

dotnet build
dotnet test    # fast; no model required

# Point the app at your model (either way works):
dotnet run --project src/LocalLlmChat -- ./models/model.gguf
# or
LLM_MODEL_PATH=./models/model.gguf dotnet run --project src/LocalLlmChat
```

Type a message and press Enter. Type `exit` (or press Ctrl+C) to quit. If the
model path is missing or wrong, you get a clear message instead of a crash.

### Configuration

Copy `.env.example` and set the values, or export them as environment variables:

| Variable            | Purpose                                  | Default             |
|---------------------|------------------------------------------|---------------------|
| `LLM_MODEL_PATH`    | Path to the local `.gguf` model          | `models/model.gguf` |
| `LLM_CONTEXT_SIZE`  | Context window (tokens)                  | `2048`              |
| `LLM_GPU_LAYERS`    | Layers offloaded to GPU (0 = CPU-only)   | `0`                 |
| `LLM_MAX_TOKENS`    | Max tokens per reply                     | `256`               |
| `LLM_SYSTEM_PROMPT` | Override the assistant persona           | built-in template   |

## CPU / GPU notes

- The project references `LLamaSharp.Backend.Cpu`, which works everywhere
  (including CI). `LLM_GPU_LAYERS=0` keeps all computation on the CPU.
- For acceleration, replace the backend package in
  `src/LocalLlmChat/LocalLlmChat.csproj` with the one for your hardware
  (`LLamaSharp.Backend.Cuda12` for NVIDIA, `LLamaSharp.Backend.Metal` for Apple
  Silicon) and raise `LLM_GPU_LAYERS`. Reference only **one** backend.

## What this demonstrates

- Integrating a native ML runtime (llama.cpp via LLamaSharp) into clean C#
- SOLID design: interfaces, a thin entry point, injectable collaborators
- Testable configuration/validation logic separated from native dependencies
- Safe handling of large model artifacts (git-ignored, downloaded on demand)

## Limitations

- Single-turn streaming with a simple in-memory history (no persistence).
- No retrieval/tools/function-calling — it is a minimal chat demo.
- Performance depends entirely on your model size, quantization, and hardware.

## Privacy note

All inference is local. Your prompts and the model's responses stay on your
machine and are never transmitted anywhere.

## Suggested GitHub topics

`dotnet` `csharp` `llamasharp` `local-llm` `gguf` `ai` `console-app`

## License

[MIT](LICENSE)
