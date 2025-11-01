FROM mcr.microsoft.com/dotnet/aspnet:5.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:5.0 AS build
WORKDIR /src
COPY ["zapx-api/zapx-api.csproj", "zapx-api/"]
COPY ["zapx-shared/zapx-shared.csproj", "zapx-shared/"]
RUN dotnet restore "zapx-api/zapx-api.csproj"
COPY . .
WORKDIR "/src/zapx-api"
RUN dotnet build "zapx-api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "zapx-api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "zapx-api.dll"]