{ pkgs ? import <nixpkgs> {} }:
let
  runtimeLibs = with pkgs; [
    stdenv.cc.cc.lib
    zlib
    openssl
    icu
  ];
  dotnetSdk = pkgs.dotnet-sdk_11;
in
pkgs.mkShell {
  packages = with pkgs; [
    dotnetSdk
    just
    git
  ];

  LD_LIBRARY_PATH = pkgs.lib.makeLibraryPath runtimeLibs;

  DOTNET_ROOT = "${dotnetSdk}";
  DOTNET_CLI_TELEMETRY_OPTOUT = "1";
  DOTNET_CLI_FORCE_UTF8_ENCODING = "1";

  shellHook = ''
    export MSBUILDTERMINALLOGGER="on"
    export PATH="$PATH:$HOME/.dotnet/tools"
    [ "$TERM" = "dumb" ] && export TERM="xterm-256color"
  '';
}