FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos do projeto
COPY ["src/IntegracaoTempoClima.Api/IntegracaoTempoClima.Api.csproj", "src/IntegracaoTempoClima.Api/"]
RUN dotnet restore "src/IntegracaoTempoClima.Api/IntegracaoTempoClima.Api.csproj"

# Copiar todo o código fonte
COPY . .
WORKDIR "/src/src/IntegracaoTempoClima.Api"
RUN dotnet build "IntegracaoTempoClima.Api.csproj" -c Release -o /app/build

FROM build AS publish
WORKDIR "/src/src/IntegracaoTempoClima.Api"
RUN dotnet publish "IntegracaoTempoClima.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IntegracaoTempoClima.Api.dll"]

