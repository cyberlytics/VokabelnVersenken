# Learn about building .NET container images:
# https://github.com/dotnet/dotnet-docker/blob/main/samples/README.md
ARG BUILDPLATFORM="linux/amd64"
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH="x64"
WORKDIR /source

# Copy project file and restore as distinct layers
COPY --link VokabelnVersenkenServer/*.csproj .
RUN dotnet restore -a $TARGETARCH

# Copy source code and publish app
COPY --link VokabelnVersenkenServer/. .
RUN dotnet publish -a $TARGETARCH --no-restore -o /app


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
EXPOSE 8080
WORKDIR /app
COPY --link --from=build /app .
USER $APP_UID
ENTRYPOINT ["./VokabelnVersenkenServer"]
