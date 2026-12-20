FROM mcr.microsoft.com/dotnet/sdk:10.0.405-resolute-amd64@sha256:c5d1621c865249ebc56f96d26d0ce97755891edb8f243a944dac722d57802519

ENTRYPOINT ["/bin/bash", "-c", "mkdir -p /logs && echo \"CUSTOM_DEVCONTAINER: devcontainer-test-container\" > /logs/devcontainer.log && exec \"$@\"", "--"]
