FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY backend/PropFlow.sln backend/PropFlow.sln
COPY backend/src/PropFlow.Domain/PropFlow.Domain.csproj backend/src/PropFlow.Domain/
COPY backend/src/PropFlow.Application/PropFlow.Application.csproj backend/src/PropFlow.Application/
COPY backend/src/PropFlow.Infrastructure/PropFlow.Infrastructure.csproj backend/src/PropFlow.Infrastructure/
COPY backend/src/PropFlow.Api/PropFlow.Api.csproj backend/src/PropFlow.Api/
RUN dotnet restore backend/src/PropFlow.Api/PropFlow.Api.csproj
COPY . .
RUN dotnet publish backend/src/PropFlow.Api/PropFlow.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PropFlow.Api.dll"]
