configuration := "Release"
nupkgs_dir := "artifacts/nupkgs"

default:
    @just --list

build:
    dotnet build src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -c {{configuration}}

test:
    dotnet test tests/Glesity.Wasm.Data.Abstractions.Tests/Glesity.Wasm.Data.Abstractions.Tests.csproj -c {{configuration}}

pack: test
    mkdir -p "{{nupkgs_dir}}"
    dotnet pack src/Glesity.Wasm.Data.Abstractions/Glesity.Wasm.Data.Abstractions.csproj -c {{configuration}} -o "{{nupkgs_dir}}"