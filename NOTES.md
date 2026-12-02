# ASP.NET Core 實戰學習複習筆記 (`NOTES.md`)

> 本筆記隨每小節過關自動更新，收錄「核心重點（前端對照）」與「課堂實戰 Q&A」，方便日後快速複習與跨電腦同步！

---

## 階段零：0.1 安裝 .NET SDK 與確認編輯器設定

### 📌 核心重點與前端對照
- **`.NET Runtime` vs `.NET SDK`**：
  - `.NET Runtime` ＝ 瀏覽器 V8 引擎（只能執行編譯好的程式）。
  - `.NET SDK` ＝ Node.js + `tsc` + Angular/Vite CLI（開發、編譯、CLI 必裝，且自帶 Runtime）。
- **`global.json`** ＝ 前端的 `.nvmrc` / `package.json` 的 `engines`，用來鎖定團隊共用的 `.NET SDK` 版本（例如 `rollForward: "latestFeature"` 鎖定 `.NET 8.0.xxx`）。
- **C# 基礎語法**：
  - **`using` 匯入**：引入整個「命名空間（Namespace）」，對照 TS 的 `import`；`.NET 8` 預設開啟 `<ImplicitUsings>enable</ImplicitUsings>` 會自動匯入常用 `System` 等命名空間（對照 Nuxt/Vue Auto-Import）。
  - **字串內插 `$"..."`**：雙引號前加 `$`，大括號 `{}` 放變數／屬性（對照 TS 的 `` `${...}` ``）。
- **常見專案檔案與資料夾**：
  - **`.csproj`** ＝ `package.json` + `tsconfig.json` 合體（記錄目標框架、`<Nullable>enable</Nullable>` 嚴格空值檢查、以及 NuGet 套件依賴）。**必進 Git**。
  - **`bin/`** ＝ `dist/`（最終編譯執行檔）。**必加 `.gitignore`**。
  - **`obj/`** ＝ `.vite/` / `.angular/cache`（編譯中繼與快取，卡住時可砍掉 `bin/` 與 `obj/` 重編）。**必加 `.gitignore`**。

### 💬 課堂 Q&A 精華
- **Q1：在本地用 SDK 開發好，部署到別人電腦／伺服器執行也是用對方的 Runtime 嗎？**
  - **A**：是的！預設部署模式（**Framework-dependent**）下，本地用 SDK 編譯出輕量 `.dll`，線上伺服器只需裝對應主版本的 `.NET Runtime`（或 Docker 瘦身版 `dotnet/aspnet:8.0` Runtime 映像檔）即可執行。若對方電腦完全沒裝 .NET，也可用 `--self-contained true` 把 Runtime 一起打包（類似 Electron，檔案會較大）。
- **Q2：C# 只寫 `using System.Runtime.InteropServices;`，我要怎麼知道匯入後可以用 `RuntimeInformation`？**
  - **A**：實務上順序是反過來的！沒人在背 `using`，平常都是直接在程式裡打 `RuntimeInfo...` 讓編輯器自動補全並按 `Enter`（或 `Ctrl + .` Quick Fix）自動補上 `using`；想看命名空間裡有什麼，可直接打 `命名空間.` 讓清單跳出，或對既有類別 Hover / 按 `F12` 反查來源。

---

## 階段零：0.2 一次建好完整學習 Workspace（`.sln`）

### 📌 核心重點與前端對照
- **總方案檔 `.sln`（Solution）** ＝ Monorepo 的 `pnpm-workspace.yaml` / `angular.json` 專案清單。本身**不放程式碼**，只是一份純文字的「專案點名簿」，讓你能用一次 `dotnet build` 檢查全部子專案。
- **建立 Web API 專案指令拆解**：
  `dotnet new webapi --use-controllers -n Stage1_Lesson -o Stage1/Stage1_Lesson`
  - `dotnet new webapi`：套用 Web API 範本（對照 `npm create vite`）。
  - `--use-controllers`：採用企業主流的 Controller 分檔路由風格並內建 Swagger（不加在 .NET 8 會預設給 Minimal API）。
  - `-n`（Name）：指定專案名稱（`.csproj` 與預設 Namespace）。
  - `-o`（Output）：指定輸出資料夾路徑。
- **`dotnet sln` 操作點名簿**：
  - `dotnet sln add <路徑.csproj>`：把新專案登記進 `.sln`（建完專案不會自動加入，一定要補這行！）。
  - `dotnet sln list`：列出 `.sln` 目前納管的所有專案。
  - `dotnet sln remove <路徑.csproj>`：從 `.sln` 移出（不刪硬碟檔案）。

### 💬 課堂 Q&A 精華
- **Q1：為什麼在根目錄（`D:\AspNetCoreBootcamp`）直接執行 `dotnet run` 會跑不起來，但 `dotnet build` 卻可以？**
  - **A**：`dotnet build` 認得 `.sln`（一次編譯全部子專案很合理）；但 **`dotnet run` 只認 `.csproj`，不認 `.sln`**，因為根目錄底下有多個 Web API，系統不知道你要啟動哪一個。解法：(1) 在根目錄加 `--project` 指名，例如 `dotnet run --project Stage1/Stage1_Lesson`；或 (2) 先 `cd` 進特定子專案資料夾再執行 `dotnet run`。

---

## 階段零：0.3 Docker PostgreSQL / Redis、DBeaver 與 API 測試工具

### 📌 核心重點與前端對照
- **Docker 四個核心名詞**：
  - **Image（映像檔）** ＝ npm 套件／`dist/`：唯讀範本。Tag 如 `postgres:16-alpine`，實務上不用 `latest`（像 `package.json` 不寫 `"*"`）。
  - **Container（容器）** ＝ `npm run dev` 跑起來的程序：由 Image 啟動的執行實體，一個 Image 可起多個容器（像 class 可 `new` 多個物件）。
  - **Port 對應 `-p 外:內`** ＝ Vite proxy：左邊是 Windows 上開的「大門門牌」，右邊是容器內服務的「房間號碼」。DBeaver、瀏覽器、dotnet 程式都在 Windows 上，**一律連左邊的 port**。
  - **Volume（資料卷）** ＝ `localStorage`：屬於 Docker Engine（瀏覽器），不屬於容器（分頁）。
- **`docker run` 參數**：`-d` 背景執行、`--name` 命名、`-e KEY=VALUE` 環境變數（像 `.env`）、`-p 外:內`、`-v 資料卷名:容器內路徑`、`--restart unless-stopped` Docker 重開時自動啟動，最後一個參數是 Image。
- **PowerShell 換行用反引號 `` ` ``**（bash 是 `\`），反引號後面不能有空白。
- **常用維運指令**：`docker ps`（＝`docker container ls`）、`docker ps -a`、`docker logs`、`docker stop / start`、`docker rm`、`docker volume ls`、`docker exec -it 容器名 指令`。
- **看懂 Usage**：`docker exec [OPTIONS] CONTAINER COMMAND [ARG...]`，`[ ]` 可省略，其餘必填（像 TS 選填參數 `?`）。
- **`docker ps` 的 `0.0.0.0:6380->6379/tcp`**：箭頭方向與 `-p 6380:6379` 順序一致，外 → 內。
- **資料生命週期**：
  - 有掛具名 Volume：容器 `stop` / `start` / `rm` 都不會掉資料；只有 `docker volume rm`、`docker volume prune`、Docker Desktop 清除資料／重置／解除安裝才會不見。
  - 沒掛 Volume：`stop` → `start` 資料還在（分頁切到背景）；`rm` 後資料消失（關閉分頁）。
- **本課程服務規格**：
  - PostgreSQL：`postgres:16-alpine`、port `5432`、資料路徑 `/var/lib/postgresql/data`、必填 `POSTGRES_PASSWORD`，可選 `POSTGRES_USER`、`POSTGRES_DB`。
  - Redis：`redis:7-alpine`、port `6379`、資料路徑 `/data`。
- **Redis 基本指令**（`redis-cli` 內）：`PING` → `PONG`、`SET key value`（＝`localStorage.setItem`）、`GET key`（不存在回 `(nil)`）、`exit`。指令不分大小寫，**Key 分大小寫**；Key 慣例用冒號分層，如 `bootcamp:hello`。
- **API 測試工具**：
  - **Swagger UI**：`http://localhost:5228/swagger` → Try it out → Execute。
  - **REST Client（`.http` 檔）**：`@變數 = 值` 宣告、`{{變數}}` 使用、`###` 分隔請求，可進 Git 與團隊共用。

### 💬 課堂 Q&A 精華
- **Q1：`-p 5433:5432` 是把本機的 5432 開放給 Docker 用嗎？為什麼 DBeaver 要填 5433？**
  - **A**：方向相反。`-p` ＝ `--publish`，是在 Windows 上開一扇門（5433）通往容器內的 5432。DBeaver 跑在 Windows，只看得到外面的門，所以填 5433。若填 5432，會連到同事電腦上原本的 Windows 版 Postgres。
- **Q2：實務上資料庫常常會在不同地方嗎？**
  - **A**：很常見：本機 Docker、本機直裝、測試伺服器、雲端（AWS RDS / Azure Database）。決定連到哪一台的永遠是連線資訊的 Host + Port。本機已有的資料庫不是「不用管」，而是要「避開」它佔用的 port。
- **Q3：Volume 放在哪一層？刪掉什麼它才會不見？**
  - **A**：Volume 由 Docker Engine 管理，和 Images、Containers 同層但互相獨立，容器只是用 `-v` 把它掛進來（像插隨身碟）。Windows 的 Docker Desktop 實際存在背後的 WSL2 虛擬機中，可用 `docker volume inspect 名稱` 看 `Mountpoint`。刪容器不會刪具名 Volume，只有 `docker volume rm`、`docker volume prune`、Docker Desktop 清除資料／重置／解除安裝才會不見。
