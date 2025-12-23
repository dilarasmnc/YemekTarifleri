# Build aşaması
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# ✅ .csproj dosyasını doğru kopyalıyoruz
COPY YemekTarifleri.csproj ./
RUN dotnet restore

# ✅ Tüm dosyaları kopyalayıp yayınlıyoruz
COPY . ./
RUN dotnet publish -c Release -o out

# Runtime aşaması
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/out ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# ✅ DLL adı csproj adıyla aynı olmalı
ENTRYPOINT ["dotnet", "YemekTarifleri.dll"]
