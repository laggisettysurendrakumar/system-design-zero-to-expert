FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY KafkaLab.csproj .
RUN dotnet restore KafkaLab.csproj
COPY Program.cs .
RUN dotnet publish KafkaLab.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "KafkaLab.dll"]
