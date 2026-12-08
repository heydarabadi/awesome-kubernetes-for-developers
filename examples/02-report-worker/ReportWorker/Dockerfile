FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY examples/02-report-worker/ReportWorker/ReportWorker.csproj ReportWorker/
RUN dotnet restore ReportWorker/ReportWorker.csproj
COPY examples/02-report-worker/ReportWorker/ ReportWorker/
RUN dotnet publish ReportWorker/ReportWorker.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "ReportWorker.dll"]
