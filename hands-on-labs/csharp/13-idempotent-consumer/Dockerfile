FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY IdempotentConsumerLab.csproj .
RUN dotnet restore IdempotentConsumerLab.csproj
COPY Program.cs .
RUN dotnet publish IdempotentConsumerLab.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "IdempotentConsumerLab.dll"]
