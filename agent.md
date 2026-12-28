# Project instructions

## Preview every new design and animation before implementation

Show the user a versioned still for each new design and a playable video for each new animation, including animations for existing characters. **Stop and wait for the user's explicit approval of the preview before implementing it.**

Keep preview work in the character's `working/` and `previews/` folders. Until approval, leave production code, `build/` exports, and installed game files unchanged. If the user requests changes, show a new version and wait for approval again. Implement only the approved version.

## Project file locations

Keep all temporary files inside this project. Never write temporary files or previews to drive C.

- For character work, use `design/<character>/working/tmp/` for scratch files, test outputs, and intermediate renders. Use `design/Shiroko/working/tmp/` for Shiroko.
- For work shared across characters, use `.tmp/` at the project root.
- Before running a tool that creates temporary files, create the appropriate directory and set `TEMP`, `TMP`, and `TMPDIR` to its absolute path for the current process and its children. Redirect tool-specific scratch and cache paths there too. Leave system and user settings unchanged.
- Save review stills in `design/<character>/previews/static/` and review clips in `design/<character>/previews/animation/`. Follow [the design workflow](design/WORKFLOW.md) for naming and approval.
