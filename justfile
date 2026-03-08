# Justfile for building uclean for multiple platforms

# Default to listing recipes
default:
    @just --list

# Default build configuration

configuration := "Release"
output_dir := "bin/publish"

# Target install directory

install_dir := if os() == "windows" { "C:/Program Files/uclean" } else { "/usr/local/bin" }
binary_name := if os() == "windows" { "uclean.exe" } else { "uclean" }
source_binary := if os() == "windows" { "uclean.exe" } else { "uclean" }

# Determine current RID

current_os := if os() == "macos" { "osx" } else if os() == "windows" { "win" } else { "linux" }
current_arch := if arch() == "x86_64" { "x64" } else { "arm64" }
current_rid := current_os + "-" + current_arch

# Build for all target platforms
build-all: build-osx-arm64 build-osx-x64 build-linux-x64 build-win-x64

# Install for current architecture

# Note: May require sudo/elevated permissions
install:
    @echo "Detected system: {{ current_rid }}"
    @just build-{{ current_rid }}
    @echo "Installing to {{ install_dir }}..."
    @mkdir -p {{ install_dir }}
    cp {{ output_dir }}/{{ current_rid }}/{{ source_binary }} {{ install_dir }}/{{ binary_name }}
    {{ if os() == "windows" { "" } else { "chmod +x " + install_dir + "/" + binary_name } }}
    @echo "Installed successfully! You can now run '{{ binary_name }}'."

# Uninstall the executable
uninstall:
    rm -f {{ install_dir }}/{{ binary_name }}
    @echo "Uninstalled successfully."

# Apple Silicon (macOS ARM64)
build-osx-arm64:
    dotnet publish uclean.csproj -c {{ configuration }} -r osx-arm64 --self-contained -o {{ output_dir }}/osx-arm64

# Intel Mac (macOS x64)
build-osx-x64:
    dotnet publish uclean.csproj -c {{ configuration }} -r osx-x64 --self-contained -o {{ output_dir }}/osx-x64

# Linux x64
build-linux-x64:
    dotnet publish uclean.csproj -c {{ configuration }} -r linux-x64 --self-contained -o {{ output_dir }}/linux-x64

# Windows x64
build-win-x64:
    dotnet publish uclean.csproj -c {{ configuration }} -r win-x64 --self-contained -o {{ output_dir }}/win-x64

# Windows ARM64
build-win-arm64:
    dotnet publish uclean.csproj -c {{ configuration }} -r win-arm64 --self-contained -o {{ output_dir }}/win-arm64

# Clean build artifacts
clean:
    dotnet clean -c Debug
    dotnet clean -c Release
    rm -rf {{ output_dir }}

# Run the program with arguments
run *args:
    dotnet run --project uclean.csproj -- {{ args }}
