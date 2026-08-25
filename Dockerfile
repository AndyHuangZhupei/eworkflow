# Stage 1: build + publish
# 用完整的 SDK image 來 compile（含編譯器、NuGet 等工具），這個 stage 產出的東西
# 最後不會留在正式 image 裡，只是借用來做 build。
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 先只複製 .csproj 再 restore，是為了讓 Docker layer cache 生效：
# 只要 .csproj（相依套件清單）沒變，之後改 .cs 檔重新 build image 時可以跳過 restore，直接用 cache。
# 類比 Laravel：跟先 COPY composer.json 再 composer install，最後才 COPY 全部程式碼是同樣的道理。
COPY *.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

# Stage 2: 正式執行用的 image
# aspnet runtime image 比 sdk image 小很多，因為不含編譯工具，只夠「跑」已經 build 好的程式，
# 正式環境不需要能重新 compile，用小 image 可以減少下載時間跟被攻擊的面（少裝東西 = 少風險）。
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# 官方 aspnet image 內建一個非 root 的帳號(APP_UID 這個環境變數指到它),預設卻不會用它、
# 還是用 root 執行。改用這個帳號執行,萬一程式或套件有漏洞被利用,攻擊者拿到的權限
# 也只是這個受限帳號,不是 container 裡的 root。
USER $APP_UID

ENTRYPOINT ["dotnet", "EWorkflow.dll"]
