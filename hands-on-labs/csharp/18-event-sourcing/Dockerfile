FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY EventSourcingLab.csproj .
RUN dotnet restore EventSourcingLab.csproj
COPY Program.cs .
RUN dotnet publish EventSourcingLab.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "EventSourcingLab.dll"]
