FROM mcr.microsoft.com/dotnet/sdk:10.0.404-resolute-amd64@sha256:63c88d09c3b7132b39086ee958b53d3b541e1f5171363272560988e6b8792211

ENTRYPOINT ["/bin/bash", "-c", "mkdir -p /logs && echo \"CUSTOM_DEVCONTAINER: devcontainer-test-container\" > /logs/devcontainer.log && exec \"$@\"", "--"]
