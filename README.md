<div align="center">

<img src="https://nabra-audio.pages.dev/img/word.png" width="320" alt="Nabra نبرة">

### A free, private, open-source voice & audio studio for Windows
**A free alternative to SteelSeries Sonar and Elgato Wave Link — made by one person.**

[**⬇ Download the beta for Windows**](https://nabra-audio.pages.dev/) · [Website](https://nabra-audio.pages.dev/) · [Buy me a chai ☕](https://steamcommunity.com/profiles/76561199167631883)

</div>

---

**Nabra (نبرة)** makes any microphone sound better and gives you the same kind of control the big paid apps do — for free, and all on your own PC. It goes online only to look for a new version, and you can switch that off. Your voice, the AI and your settings never leave your PC.

### What it does
- **Clean up any mic** — AI noise removal that lets only a human voice through, plus a full studio EQ, warmth, de-ess and auto-volume.
- **23 voice presets** that clearly sound different — from a clean studio voice to a demon, a robot, bad internet and an airport announcement with its own chime. Each one is tweakable, and you can save your own.
- **A real volume mixer** — set a separate level for every app (game, chat, music), the way Sonar and Wave Link do.
- **Built for streaming** — one "Nabra Stream" device carries your finished voice plus every app into OBS or Streamlabs, with a separate volume for your viewers.
- **Voice changer on a key** — hold a key and become someone else, even inside a game.
- **6 languages**, light and dark themes, and it runs on very little RAM.

No account, no sign-in, no telemetry. Works on 64-bit Windows 10 (2004+) and Windows 11.

### Why I made it
This is one of the first real things I've built on my own — written from scratch, by one person, because the apps that do this cost money and send your voice to the cloud. If it helps you, the kindest way to support it is a small [chai ☕](https://steamcommunity.com/profiles/76561199167631883), so I can keep making things like this.

### Open source
Nabra is **open source** under the [MIT licence](LICENSE) — free to use, study, change and share. Please still download ready-made builds only from [the website](https://nabra-audio.pages.dev/) or this repository's Releases, so you always get a clean, un-tampered copy.

### Build it yourself
Nabra is a single C# / WPF app built with the .NET Framework 4.8 compiler (no external build tools).

```cmd
build.cmd   :: compiles src\*.cs  ->  Nabra.exe
setup.cmd   :: wraps it (+ driver) ->  NabraSetup.exe
```

The same build runs automatically on every push via [GitHub Actions](.github/workflows/build.yml), so the released installer comes straight from the source in this repo.

### Talk to me
Got a question, an idea, found a bug — or want to use Nabra in something bigger? Open a thread in **[Discussions](../../discussions)** or an **[Issue](../../issues)**. I read them, and I like hearing from people who use it.

### Credits
- [USBip-win2](https://github.com/vadimgrn/usbip-win2) by Vadym Hrynchyshyn (BSD-2-Clause) — the signed driver behind Nabra's devices.
- The [Silero](https://github.com/snakers4/silero-vad) voice detector (MIT) — the AI that tells a human voice from noise.

Full third-party notices are in [THIRD-PARTY.txt](THIRD-PARTY.txt).

### Code signing policy
Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org). See the full [code signing policy](CODE_SIGNING_POLICY.md).

---

© 2026 Nabra. MIT licensed — see [LICENSE](LICENSE).
