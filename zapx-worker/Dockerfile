FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /app
COPY zapx-worker/*.csproj ./
RUN dotnet restore
COPY zapx-worker ./
RUN dotnet publish "zapx-worker.csproj" -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "zapx-worker.dll"]