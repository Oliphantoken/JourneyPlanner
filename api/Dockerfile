# Set DOTNET_VERSION to match <TargetFramework> in api.csproj (net9.0 means 9.0, net10.0 means 10.0).
ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src
COPY *.csproj ./
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Render sends traffic to port 10000 by default.
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

# The file name matches the project file, api.csproj. Change it if your project file has another name.
ENTRYPOINT ["dotnet", "api.dll"]
