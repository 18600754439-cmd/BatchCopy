# Keepass plugin: BatchCopy

# BatchCopy – Context Menu Extension for KeePass 2.x

This plugin adds a **BatchCopy** command to the right‑click context menu of KeePass 2.x.

## What it does

1. Reads all entries currently selected by the user.
2. Copies the values of the visible columns (attributes) from the current entry list.
   - Any carriage return (`\r`), line feed (`\n`), or tab (`\t`) characters inside a value are replaced with a single space.
   - The values from different columns are separated by a **tab** (`\t`).
   - Each selected entry occupies one line.
3. Places the resulting tab‑separated text directly into the system clipboard, ready for pasting into spreadsheets, text editors, or other applications.

## Usage

- Select one or more entries in the main entry list.
- Right‑click and choose **BatchCopy** from the context menu.
- Paste the copied data wherever you need it.

---

*For KeePass 2.x only.*
