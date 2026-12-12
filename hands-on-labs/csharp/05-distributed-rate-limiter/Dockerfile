FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY RateLimiterLab.csproj .
RUN dotnet restore RateLimiterLab.csproj
COPY Program.cs FixedWindow.cs ./
RUN dotnet publish RateLimiterLab.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RateLimiterLab.dll"]
