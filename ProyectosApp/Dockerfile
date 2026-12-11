# ---------- Etapa 1: restauración y compilación ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["ProyectosApp/ProyectosApp.csproj", "ProyectosApp/"]
RUN dotnet restore "ProyectosApp/ProyectosApp.csproj"

COPY . .
WORKDIR /src/ProyectosApp
RUN dotnet build "ProyectosApp.csproj" -c Release -o /app/build

# ---------- Etapa 2: publicación ----------
FROM build AS publish
RUN dotnet publish "ProyectosApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------- Etapa 3: imagen final de runtime (liviana, sin SDK) ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ProyectosApp.dll"]
