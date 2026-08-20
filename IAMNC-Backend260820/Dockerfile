# === Build Stage ===
FROM github-runner/dotnet/sdk:8.0 AS build
WORKDIR /src

# 複製專案檔並 restore（使用 NuGet.config）
COPY . .
COPY packages /root/.nuget/packages
COPY NuGet.Config /root/.nuget/NuGet/NuGet.Config
RUN dotnet restore ./Med3Core.IAMNC/*.csproj

# 編譯原始碼或自行添加步驟
ARG BUILD_CONFIGURATION=Release
RUN dotnet build -c $BUILD_CONFIGURATION -o /app/build ./Med3Core.IAMNC/*.csproj
RUN dotnet publish -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false ./Med3Core.IAMNC/*.csproj

# === Runtime Stage ===
FROM github-runner/dotnet/aspnet:8.0 AS final
# 建立非 root 使用者
RUN addgroup --gid 1001 appgroup && adduser --disabled-password --gecos "" --uid 1001 --gid 1001 appuser
USER 1001:1001

WORKDIR /app
COPY --from=build /app/publish .
# 對外服務 Port
EXPOSE 8001
# 啟動指令
ENTRYPOINT ["dotnet", "Med3Core.IAMNC.dll"]
