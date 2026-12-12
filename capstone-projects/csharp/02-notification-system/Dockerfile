FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY NotificationLab.csproj .
RUN dotnet restore NotificationLab.csproj
COPY Program.cs .
RUN dotnet publish NotificationLab.csproj -c Release --no-restore -o /out
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet","NotificationLab.dll"]
