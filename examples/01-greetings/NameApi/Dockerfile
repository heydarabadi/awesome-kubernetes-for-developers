FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY examples/01-greetings/NameApi/NameApi.csproj NameApi/
RUN dotnet restore NameApi/NameApi.csproj
COPY examples/01-greetings/NameApi/ NameApi/
RUN dotnet publish NameApi/NameApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "NameApi.dll"]
