# Release, docs, store
- `Assets/Easy Tooltip/` is the Asset Store package root. Only shippable files go there. Agent/context files live in `.claude/context/`.
- User docs: `Assets/Easy Tooltip/Readme.md` and `Documentation/Documentation.md`, both v3.0.1 (3.0.0 is live on the store; bump both for each release). The root `Readme.md` is the repo readme (older text, says v1.1, not shipped).
- Pre-publish check: no TODO/FIXME/placeholder text, the notices match the bundled fonts/art/audio, and the docs match the behavior.
- `Third-Party Notices.txt`: Cormorant Garamond, Roboto Condensed, Roboto Mono (OFL), Material Icons, Roboto Light for the editor font (Apache 2.0), AI images, Pixabay audio, input-prompt mouse icons (JulioCacko "FREE Input Prompts Pack", CC0, Retro + White styles). Add credits for new media.
- Contact links (LinkedIn/ArtStation) appear in the readme and the inspector support sections.
- `WebGL_Build/` at the repo root is a web demo build (not shipped in the package).
- Asset Store Tools package is present (`asset-store-tools-editor.csproj`).
