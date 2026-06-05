

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ServisTakip.Api/ServisTakip.Api.csproj", "ServisTakip.Api/"]
COPY ["ServisTakip.Application/ServisTakip.Application.csproj", "ServisTakip.Application/"]
COPY ["ServisTakip.Domain/ServisTakip.Domain.csproj", "ServisTakip.Domain/"]
COPY ["ServisTakip.Infrastructure/ServisTakip.Infrastructure.csproj", "ServisTakip.Infrastructure/"]

RUN dotnet restore "ServisTakip.Api/ServisTakip.Api.csproj"

COPY . .

WORKDIR "/src/ServisTakip.Api"
RUN dotnet publish "ServisTakip.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ServisTakip.Api.dll"]FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ServisTakip.Api/ServisTakip.Api.csproj", "ServisTakip.Api/"]
COPY ["ServisTakip.Application/ServisTakip.Application.csproj", "ServisTakip.Application/"]
COPY ["ServisTakip.Domain/ServisTakip.Domain.csproj", "ServisTakip.Domain/"]
COPY ["ServisTakip.Infrastructure/ServisTakip.Infrastructure.csproj", "ServisTakip.Infrastructure/"]

RUN dotnet restore "ServisTakip.Api/ServisTakip.Api.csproj"

COPY . .

WORKDIR "/src/ServisTakip.Api"
RUN dotnet publish "ServisTakip.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ServisTakip.Api.dll"]