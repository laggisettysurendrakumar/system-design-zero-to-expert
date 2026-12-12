FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY KubernetesLab.csproj .
RUN dotnet restore KubernetesLab.csproj
COPY Program.cs .
RUN dotnet publish KubernetesLab.csproj -c Release --no-restore -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENV ASPNETCORE_HTTP_PORTS=8080
USER $APP_UID
ENTRYPOINT ["dotnet","KubernetesLab.dll"]
