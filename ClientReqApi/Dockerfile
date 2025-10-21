# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Build image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ClientReqApi/ClientReqApi.csproj ClientReqApi/
RUN dotnet restore ClientReqApi/ClientReqApi.csproj
COPY ClientReqApi/ ClientReqApi/
WORKDIR /src/ClientReqApi
RUN dotnet publish -c Release -o /out

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "ClientReqApi.dll"]
