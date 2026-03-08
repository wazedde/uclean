# uclean

`uclean` is a lightweight, dependency-free command-line tool designed to scan and optionally clean non-standard Unicode
characters from your source code and text files. It helps maintain a clean, portable codebase by identifying and
replacing "smart" quotes, long dashes, and other common problematic characters with their standard ASCII equivalents.

## Features

- **Multi-platform support**: Built as a self-contained, single-file executable for macOS, Windows, and Linux.
- **Selective replacement**: Identify and replace characters like `«`, `»`, `“`, `”`, `—`, `±`, and more.
- **Detailed reporting**: Provides a per-file frequency report and a global project-wide summary of found characters.
- **Flexible filtering**: Support for common file extensions (`.cs`, `.txt`, `.md`, `.py`, `.ts`, etc.) with the ability
  to provide your own.
- **Latin-1 Support**: Option to allow or ignore characters in the Latin-1 Supplement (128-255) range (e.g., `©`, `±`,
  `«`, `»`).
- **Path shortening**: Output display includes intelligently shortened file paths for better readability in deep
  directory structures.
- **Safe by default**: Automatically ignores build and tooling directories (`bin`, `obj`, `.git`, `node_modules`,
  `vendor`, `dist`, `build`, `out`, `target`, `.venv`, `__pycache__`, and more) to prevent noise from build artifacts.

## Installation

### Prerequisites

- [Just](https://github.com/casey/just) (optional, for building and installing)
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (only required if building from source)

### Installing with `just`

If you have `just` installed, you can build and install `uclean` to `/usr/local/bin` (on macOS/Linux) or
`C:\Program Files\uclean` (on Windows):

```bash
# macOS / Linux
sudo just install

# Windows (run in elevated terminal)
just install
```

### Manual Installation

1. Download the appropriate binary for your platform from the releases page (if available).
2. Rename the binary to `uclean` (or `uclean.exe` on Windows).
3. Move it to a directory in your system's `PATH`.

## Usage

Run `uclean` on a directory to scan for Unicode characters. By default, it scans only the specified directory (
non-recursively) and runs in **SCAN ONLY** mode.

```bash
uclean ./src
```

### Options

| Flag                       | Description                                                                                                |
|:---------------------------|:-----------------------------------------------------------------------------------------------------------|
| `--replace`                | Automatically replace found Unicode characters with ASCII equivalents. **(Destructive: Modifies files)**   |
| `--force`, `-y`            | Bypass confirmation prompt when using `--replace`.                                                         |
| `--recursive`, `-r`        | Scan directories recursively.                                                                              |
| `--allow-latin1`           | Allow common symbols in the 128-255 range (e.g., `©`, `±`, `«`, `»`) to stay.                              |
| `--extensions <ext1,ext2>` | Comma-separated list of file extensions to scan (overrides default list).                                  |
| `--count`                  | Show the number of occurrences of each matched character.                                                  |
| `--list-rules`             | Show the list of Unicode characters and their replacements (including hex codes for invisible characters). |
| `--help`, `-h`             | Show the help message.                                                                                     |

### Default Extensions

If no `--extensions` flag is provided, `uclean` scans common source code and documentation file types:
`.cs`, `.txt`, `.md`, `.sh`, `.py`, `.js`, `.ts`, `.html`, `.css`, `.sql`, `.java`, `.rs`, `.go`, `.cpp`, `.h`.

The `--extensions` flag accepts extensions with or without a leading dot and supports both space-separated and `=`
-assignment syntax:

```bash
uclean . --extensions .ts,.js,.html
uclean . --extensions=ts,js,html
```

### Examples

**Scan a directory (non-recursively):**

```bash
uclean .
```

**Scan a directory recursively:**

```bash
uclean . --recursive
```

**Scan and automatically replace characters:**

```bash
uclean ./src --replace
```

**Scan only specific file types:**

```bash
uclean . --extensions .ts,.js,.html
```

**Scan while allowing common symbols (Latin-1):**

```bash
uclean . --allow-latin1
```

## Development

### Building for all platforms

Use the provided `justfile` to build for all supported platforms:

```bash
just build-all
```

The output will be located in `bin/publish/`.

### Test Files

The project includes a `tests/` directory with several samples to help you test the tool:

- `tests/unicode_samples.txt`: A comprehensive list of targeted Unicode characters.
- `tests/nested/deep_file.cs`: A C# file in a sub-directory to test recursive scanning.
- `tests/latin1_sample.md`: A file containing Latin-1 characters to test `--allow-latin1`.
- `tests/no_unicode.txt`: A clean ASCII-only file.

You can try scanning them with:

```bash
just run tests --recursive
```

### Running during development

You can run the application directly using `just`:

```bash
just run . --recursive
```

### Targeted builds

```bash
just build-osx-arm64
just build-osx-x64
just build-linux-x64
just build-win-x64
just build-win-arm64
```

### Cleanup

```bash
just clean        # Remove bin/ and obj/
sudo just uninstall
```

## License

MIT
