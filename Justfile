configuration := "Release"
nupkgs_dir := "artifacts/nupkgs"

default:
    @just --list

build:
    dotnet build src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -c {{configuration}}

test:
    dotnet build src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -f netstandard2.0 -c Release
    dotnet test -c Release
    dotnet pack src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -c Release -o "{{nupkgs_dir}}"

pack: test
    mkdir -p "{{nupkgs_dir}}"
    dotnet pack src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -c {{configuration}} -o "{{nupkgs_dir}}"