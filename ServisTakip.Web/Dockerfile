FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ServisTakip.Web/ServisTakip.Web.csproj", "ServisTakip.Web/"]

RUN dotnet restore "ServisTakip.Web/ServisTakip.Web.csproj"

COPY . .

WORKDIR "/src/ServisTakip.Web"
RUN dotnet publish "ServisTakip.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ServisTakip.Web.dll"]