# Security Policy

## Scope

This is a **local-only** application. It does not call any external API, requires
no API keys or tokens, and sends no data over the network. Everything runs on
your machine.

## What must never be committed

- Model files (`*.gguf`, `*.bin`, `*.safetensors`) — they are large and are not
  ours to redistribute. They are git-ignored.
- `.env` files — only `.env.example` with placeholders belongs in the repo.
- Prompts containing private, personal, or confidential information.
- Any credentials, tokens, or connection strings (none are needed).

## Privacy note

Because inference happens entirely offline, your conversations never leave your
device. This makes local LLMs a good fit for sensitive or private use cases.

## Reporting a Vulnerability

Please open a private GitHub Security Advisory rather than a public issue, and
allow reasonable time for a fix before disclosure.
