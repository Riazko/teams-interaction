FROM nexus.urfu.ru/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM nexus.urfu.ru/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore --source https://nexus.urfu.ru/repository/nuget-v3/index.json "./src/TeamProject.App/TeamProject.App.csproj"
RUN dotnet test --filter "Category!=Integration"
RUN dotnet build "./src/TeamProject.App/TeamProject.App.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "./src/TeamProject.App/TeamProject.App.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TeamProject.App.dll"]