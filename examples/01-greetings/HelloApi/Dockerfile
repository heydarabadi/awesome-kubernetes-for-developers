FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY examples/01-greetings/HelloApi/HelloApi.csproj HelloApi/
RUN dotnet restore HelloApi/HelloApi.csproj
COPY examples/01-greetings/HelloApi/ HelloApi/
RUN dotnet publish HelloApi/HelloApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "HelloApi.dll"]
