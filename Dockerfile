FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/Backend/RemoteDesk.Relay/RemoteDesk.Relay.csproj", "src/Backend/RemoteDesk.Relay/"]
COPY ["src/Shared/RemoteDesk.Core/RemoteDesk.Core.csproj", "src/Shared/RemoteDesk.Core/"]
COPY ["src/Shared/RemoteDesk.Protocol/RemoteDesk.Protocol.csproj", "src/Shared/RemoteDesk.Protocol/"]
COPY ["Directory.Build.props", "./"]

RUN dotnet restore "src/Backend/RemoteDesk.Relay/RemoteDesk.Relay.csproj"

# Copy source code
COPY src/Backend/RemoteDesk.Relay/ src/Backend/RemoteDesk.Relay/
COPY src/Shared/RemoteDesk.Core/ src/Shared/RemoteDesk.Core/
COPY src/Shared/RemoteDesk.Protocol/ src/Shared/RemoteDesk.Protocol/

WORKDIR "/src/src/Backend/RemoteDesk.Relay"
RUN dotnet publish "RemoteDesk.Relay.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5000
ENV PORT=5000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IT-Surge Desk Relay.dll"]
