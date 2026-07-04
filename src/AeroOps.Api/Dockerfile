FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY AeroOps.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:7.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet","AeroOps.Api.dll"]
