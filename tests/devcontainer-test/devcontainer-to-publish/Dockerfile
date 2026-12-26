FROM mcr.microsoft.com/dotnet/sdk:10.0.405-resolute-amd64@sha256:f596bf143d3426b5359bcb03e62bbd57f6adbcb3842ba68fed2c84901a726dbe

ENTRYPOINT ["/bin/bash", "-c", "mkdir -p /logs && echo \"CUSTOM_DEVCONTAINER: devcontainer-test-container\" > /logs/devcontainer.log && exec \"$@\"", "--"]
