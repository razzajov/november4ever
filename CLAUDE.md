# November Forever

Grounded small-town life sim in Unity. You wake up inside one of 40 locals' lives in a town stuck in permanent November. Two people work on it: Jov and Claude.

Full design: https://claude.ai/artifact/PXmxVv3ctJYswDCWEFNMrz (the design doc is the source of truth; update it when a decision changes).

## Always remember

0. **Relationships are the central pull.** Money and time exist to put pressure on them. Every system is judged by whether it makes relationships with the locals matter more.
1. **One milestone at a time.** Order: conversation, one life, the look, the town. Do not start the next until the current one passes its "done when" test in the design doc.
2. **Four pillars.** No power fantasy. People are the content. Friction is the gameplay. Quiet over spectacle. If a feature fails one, cut it.
3. **Text only.** No voice in or out. Typed walk-and-talk and phone threads.
4. **The game ends only when the character dies or leaves town.**
5. **Data, not scenes.** Locals, lives, prices and schedules live in data files. Adding a local is a writing task, not a programming task.
6. **Simulation runs without graphics.** Clock, residents, economy, phone and save must work and be testable with no 3D world loaded.
7. **The model proposes, the game decides.** LLM output is validated before any state changes. Memory is summarised facts, never full transcripts.
8. **LLM access is OpenAI-compatible chat completions** behind three settings: base URL, model, key. Never hard-code a provider.
9. **Secrets stay in `.env.local`** (holds `muse_api_key`). Never commit it, print it, or paste it anywhere.
10. **2008 look.** Low-poly 3D (3k to 8k triangles per local, 256px textures, flat light, blob shadows) plus 2D portraits with 6 to 8 expressions.

## Where things are (PC "Overkill")

- Game folder: `D:\Projects\November-Forever` (repo: `razzajov/november4ever`)
- Unity: use the version already installed. Universal Render Pipeline.
- Asset pipeline: `D:\Projects\Asset-Pipeline`, run with `python -m assetpipe run <project.toml>`. Stages: concept (ComfyUI), mesh (TRELLIS.2 or Pixal3D), cleanup (Blender), rig (SkinTokens), motion (Kimodo), export. Read its README before using it. ComfyUI must be running.
- Animation library: `D:\Projects\November-Forever\AnimationLibrary` (CMU mocap, KayKit, Mixamo clips). Reference only: outside the Unity project and outside git. Do not redistribute the raw files.
- Other tools: Blender via MCP, Higgsfield, ComfyUI for images.

## Visual targets

Jov's reference images are in the project files under `visual-refs/`. Overcast, foggy, desaturated, GTA IV era. Yellow subtitle bar as `Name: line`, small phone icon bottom right, over-the-shoulder camera.

## First two locals

Tyler, 19, diner fryer, and Elena, 27, library assistant. They know each other.

## Jobs and playbooks

Work is handed out as jobs that follow a playbook, and is judged by someone other than whoever made it. Before taking, giving or judging a job, read `Docs/playbooks/README.md`. No batch work without an approved pilot and a playbook that passed its cold run.
