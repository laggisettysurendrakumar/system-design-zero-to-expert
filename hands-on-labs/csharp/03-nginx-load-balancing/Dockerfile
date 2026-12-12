FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY LoadBalanceDemo.csproj .
RUN dotnet restore LoadBalanceDemo.csproj
COPY Program.cs .
RUN dotnet publish LoadBalanceDemo.csproj -c Release --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "LoadBalanceDemo.dll"]
