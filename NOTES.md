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

---

## 階段零：0.4 Web API 專案檔案結構導覽

### 📌 核心重點與前端對照
- **檔案對照表**：
  - **`.csproj`** ＝ `package.json`：目標框架與 NuGet 套件（`Sdk="Microsoft.NET.Sdk.Web"` 表示 Web 專案）。
  - **`Program.cs`** ＝ `main.ts`（`bootstrapApplication` / `createApp().use().mount()`）：程式進入點。
  - **`appsettings.json`** ＝ `.env`；**`appsettings.Development.json`** ＝ `.env.development`。
  - **`Properties/launchSettings.json`** ＝ `angular.json` 的 `serve` / `vite.config` 的 `server`：本機啟動參數（port、環境變數、自動開瀏覽器）。
  - **`Controllers/`** ＝ Express router；**Model（`WeatherForecast.cs`）** ＝ TS `interface` / class。
  - **`.http`** ＝ Postman Collection。
- **`Program.cs` 兩大段，以 `builder.Build()` 為分界**：
  - `Build()` 之前：`builder.Services.AddXxx()` **註冊服務**（＝ Angular `providers`）。
  - `Build()` 之後：`app.UseXxx()` / `app.MapXxx()` **組裝請求管線**（＝ HTTP Interceptor 鏈 / Express `app.use`），**順序有意義**。
  - 口訣：**`Build()` 之前放「有什麼」，之後排「怎麼走」**。
  - `if (app.Environment.IsDevelopment())` 只在開發環境開 Swagger，正式環境不公開 API 文件。
- **環境與設定檔讀取規則**：
  1. 讀 `ASPNETCORE_ENVIRONMENT` 的值（**沒設定 → 預設 `Production`**）。
  2. 先讀 `appsettings.json`，再讀 `appsettings.{值}.json`，**相同 key 後者覆蓋、不同 key 都保留**；檔案不存在就跳過不報錯。
  3. 對照 Vite：`vite --mode staging` → 讀 `.env` 再讀 `.env.staging`。
- **`launchSettings.json` 只在本機開發有效**：只有 `dotnet run` / Visual Studio 會讀；`dotnet publish` 不會打包它，正式環境（`dotnet xxx.dll`、Docker）完全不讀。
  - `--launch-profile http` 的 `http` 只是 profile 名稱，真正決定環境的是 profile 內的 `ASPNETCORE_ENVIRONMENT`。
  - 正式環境的環境變數由「部署設定」提供：不設定（預設 Production）、Docker `-e` / `docker-compose.yml` 的 `environment`、雲端平台後台設定。
- **Log 等級**：`Trace < Debug < Information < Warning < Error < Critical`，`LogLevel:Default` 是門檻，低於門檻不輸出。
- **Controller 解剖**：
  - `[ApiController]`、`[Route]`、`[HttpGet]` 是 **Attribute** ＝ Angular **Decorator**。
  - `[Route("[controller]")]`：類別名去掉 `Controller` 字尾 → `/WeatherForecast`（不分大小寫）。
  - 建構式注入 `ILogger<T>` ＝ Angular `constructor(private logger: ...)`；私有欄位慣例 `_logger`。
  - 回傳物件自動序列化為 JSON，屬性名自動轉 **camelCase**（`TemperatureC` → `temperatureC`）。
- **Model 語法**：`{ get; set; }` 可讀寫屬性；`=> 運算式` 唯讀計算屬性（＝ TS `get`）；`string?` ＝ `string | null`；`bool` ＝ `boolean`。
- **`Random.Shared.Next(min, max)`**：包含 `min`、**不包含 `max`**。要 0～100（含 100）須寫 `Next(0, 101)`。
- **邊界值（Off-by-one）意識**：規格出現「以上／以下／到／包含」時先確認邊界，測試時特地拿邊界值（例如 30、100）來驗。

### 💬 課堂 Q&A 精華
- **Q1：環境切到 `Production` 後為什麼 `/swagger` 是 404，`/weatherforecast` 卻正常？**
  - **A**：`IsDevelopment()` 為 false，`UseSwagger()` / `UseSwaggerUI()` 沒有被掛上管線；`MapControllers()` 不在 if 裡，照常運作。啟動訊息的 `Hosting environment:` 可用來確認目前環境。
- **Q2：改的是 `appsettings.Development.json`，為什麼 log 會受影響？是只讀 Development 那份嗎？**
  - **A**：兩份都讀。先讀 `appsettings.json`（`Information`），再讀 `appsettings.Development.json`（`Warning`）覆蓋同名 key，最終門檻是 `Warning`，所以 `LogInformation` 被過濾。
- **Q3：同事把連線字串只寫在 `appsettings.Development.json`，部署到 Production 就找不到，為什麼？**
  - **A**：Production 環境只讀 `appsettings.json` + `appsettings.Production.json`，Development 那份根本不會被讀。所有環境都需要的設定要放在共用檔或對應環境的檔案（正式環境密碼實務上多用環境變數注入）。對照：`VITE_` 變數只寫在 `.env.development`，`npm run build` 後會是 `undefined`。
- **Q4：`--launch-profile http` 是用來決定環境的嗎？上線要用 `--launch-profile production`？**
  - **A**：不是。`http` 只是 profile 名字，裡面的 `ASPNETCORE_ENVIRONMENT` 才決定環境；而且正式環境不會讀 `launchSettings.json`，`--launch-profile` 派不上用場。對照：`npm run dev` 的 `dev` 只是 script 名稱。
- **Q5：Production 環境會自動找 `appsettings.Production.json`，還是看 `ASPNETCORE_ENVIRONMENT`？**
  - **A**：同一件事的前後兩步：用 `ASPNETCORE_ENVIRONMENT` 的值組出檔名 `appsettings.{值}.json`。取什麼名字就找什麼檔，找不到就跳過。
- **Q6：上線時要把 `launchSettings.json` 改成 Production 嗎？還是寫在指令裡？**
  - **A**：都不用。`launchSettings.json` 永遠保持 Development，因為它不會被部署。正式環境的環境變數寫在「部署設定」裡：不設定（預設 Production）、`docker-compose.yml` 的 `environment`、雲端平台後台。指令裡臨時用 `$env:ASPNETCORE_ENVIRONMENT = "Staging"` 只適合臨時測試。
- **Q7：教過把自己的 API 放進 Docker 跑了嗎？**
  - **A**：還沒。`0.3` 是用 Docker 跑別人做好的 Image（PostgreSQL、Redis）；把自己的 API 打包成 Image（Dockerfile、`docker-compose.yml`）在 `4.3`。
- **Q8：VS Code `Shift + Alt + F` 沒反應？**
  - **A**：學員已自訂排版快捷鍵為 `Ctrl + Shift + A`。若 `.cs` 檔無法排版，右鍵 → Format Document With... → Configure Default Formatter → 選 C#（只影響 C# 檔，前端仍用 Prettier）。注意 C# 排版不會合併連續空白行。

---

## 階段一：1.1 現代 C# 必備語法（record、Nullable、LINQ、async/await）

### 📌 核心重點與前端對照
- **Lambda `=>`** ＝ TS 箭頭函式；**`List<T>`** ＝ `Array<T>`（可增減的動態陣列，`.Count` 屬性取長度）。
- **record**（DTO 首選）：
  - `public record RoomDto(int Id, string Name, int Capacity, string? Description);` 位置式寫法，參數自動成為**唯讀屬性**（＝ TS `readonly` type）。
  - **值相等**：欄位全部相同 → `a == b` 為 `true`（class 與 JS 物件比的是參考）。
  - **`with`** ＝ `{ ...a, capacity: 30 }`：複製出新物件，原物件不變（immutable，＝ NgRx/Redux 觀念）。
  - 自動產生好讀的 `ToString()`：`RoomDto { Id = 1, Name = ... }`。
  - 慣例：**DTO 用 record，有行為／狀態會變的用 class**（EF Core Entity 用 class）。
- **Nullable**（`<Nullable>enable</Nullable>` ＝ `strictNullChecks`）：
  - `string?` ＝ `string | null`；`?.`、`??` 用法同 TS；C# 沒有 `undefined`。
  - 差別：C# 的 null 警告**只是警告**，執行時碰到 null 會丟 `NullReferenceException`，**不要忽略警告**；`!` 只是消除警告，盡量別用。
  - **Guard Clause**：`if (x == null) return ...;` 先擋掉，後面程式就不用再寫 `?.`。
- **LINQ** ＝ Array 方法串接：`Where`＝`filter`、`Select`＝`map`、`OrderBy/OrderByDescending`＝`sort`、`FirstOrDefault`＝`find`（找不到回傳 **null**，型別要寫 `T?`）、`Any`＝`some`、`Count(條件)`、`Sum`＝`reduce` 加總、`ToList()` 取得結果。
  - **延遲執行**：`Where/Select/OrderBy` 只是組好流程，要到 `ToList()/Count()/FirstOrDefault()` 等「拿結果」的方法才真正執行（＝ RxJS `pipe` 要 `subscribe` 才跑）。2.2 EF Core 中，`ToList()` 那一刻才會送 SQL。
- **async/await**：`Task<T>` ＝ `Promise<T>`、`Task` ＝ `Promise<void>`、`Task.Delay` ＝ `setTimeout` 包 Promise、`Task.WhenAll` ＝ `Promise.all`（結果順序與傳入順序相同）。
  - 後端用 async 是為了**不讓 thread 乾等**，同一台機器能服務更多請求（前端用 async 是為了不卡 UI）。
  - 規範：方法名稱加 `Async` 結尾；**不要用 `.Result` / `.Wait()`**（卡住 thread、可能死結）；**不要寫 `async void`**；一路 async 到底。
  - 互不依賴的查詢先啟動拿到 Task，再一起 `await Task.WhenAll(...)`，總時間 ≈ 最慢的那個。
- **Controller 參數來源**：
  - 路由參數 `[HttpGet("{id}/note")]` ＋ `int id` ＝ Angular 路由 `:id`，**是網址必要的一部分，不能省略**。
  - 沒出現在路由中的簡單型別參數會自動從 query string 取值（＝ `queryParams`）；`string? category` 表示可以不帶；`int amount = 0` 是參數預設值。
  - 慣例：**指定「哪一筆」放路由（id），調整操作內容／可選篩選放 query**。
  - `[HttpGet("summary")]` 會接在 Controller 的 `[Route]` 後面；**開頭加 `/`（`"/summary"`）會變成從網站根目錄算的絕對路由**。
- **條件運算優先順序**：`&&` 比 `||` 先算（JS 也一樣）。可選篩選要這樣寫：
  `.Where(e => (category == null || e.Category == category) && e.Stock > 0)`
  → 「① 可選條件用 `||` 包成一組」**而且**「② 必要條件」。`&&`、`||` 混用時一律加括號。
- **測試資料要能踩到每個條件分支**（例如一定要有庫存 0 的資料），不然寫錯也看不出來。
- **C# 命名慣例**：類別／方法／屬性用 PascalCase；區域變數／參數用 camelCase；private 欄位用 `_camelCase`；不要自創縮寫（`Eqp` → `Equipment`）。

### 💬 課堂 Q&A 精華（作業 Code Review 與驗收）
- **Q1：`available/{category}` 為什麼不帶分類就 404？**
  - **A**：放在路由裡的參數是網址必要的一部分，不帶就對不到任何 API。可省略的篩選條件要用查詢參數，並把型別宣告成 `string?`。
- **Q2：`category == null || (e.Category == category && e.Stock > 0)` 加了括號，為什麼庫存 0 的設備還會出現？**
  - **A**：括號包住的是本來就會先算的 `&&` 段，邏輯沒變。不帶分類時 `||` 左邊為 true，右邊整段（包含 `Stock > 0`）被跳過。括號應該包住 `||` 那一段：`(category == null || e.Category == category) && e.Stock > 0`。
- **Q3（驗收）：`RoomDto room = GetRoomsAsync().Result.FirstOrDefault(...); return room.Name;` 有什麼問題？**
  - **A**：(1) `.Result` 會卡住 thread，應改成 `public async Task<string> GetRoomNameAsync(int id)` 並使用 `await`（`async` 是關鍵字，回傳型別要一起改成 `Task<string>`）；(2) `FirstOrDefault` 可能回傳 null，型別應寫 `RoomDto?`，並先判斷 null 再存取 `.Name`。
- **Q4（驗收）：`list.Where(x => x > 1)` 之後再 `list.Add(4)`，`query.Count()` 是多少？加了 `.ToList()` 呢？**
  - **A**：沒有 `ToList()` 時是 **3**：`Where` 是延遲執行，`Count()` 時才去掃 list，這時 4 已經加進去了。有 `ToList()` 時是 **2**：建立 query 的當下就執行並存成新的 List（快照），之後原 list 再怎麼改都不受影響。

---

## 階段一：1.2 C# OOP 與職場實務設計（interface vs abstract、SOLID SRP／DIP）

### 📌 核心重點與前端對照
- **TS vs C# interface**：TS 是結構型別（形狀對就算、編譯後消失，所以 Angular 要 `InjectionToken`）；C# 是名目型別（必須明確寫 `: IFoo`、執行時期還在，所以 DI 可以直接拿 interface 當 key）。
- **class 成員**：
  - 欄位一律 `private`，命名 `_camelCase`，常搭配 `readonly`（只能在宣告或建構式賦值）。
  - 對外公開用屬性：`{ get; set; }`；外部只讀用 `{ get; private set; }`。
  - `public string Label => ...;` 是**唯讀屬性的簡寫**（＝ TS `get label() { return ... }`），每次讀取都會執行一次；`{ get; } = 值` 才是建立時存一次的初始值。
  - 存取修飾詞：`public`（任何人）、`protected`（自己和子類別）、`private`（只有自己，C# 預設）。
- **interface**：只定「要有什麼」，不寫怎麼做；命名 `I` 開頭；成員預設公開；一個類別可實作多個。
- **abstract class**：不能 `new`；`abstract` 成員子類別必須 `override`；一般方法所有子類別共用；**C# 只能單一繼承**，但可「繼承一個類別＋實作多個介面」。
  - `abstract` 管「**誰負責實作**」，`public`/`protected` 管「**實作好之後誰能讀**」，兩件事互不相干。
  - `override` 時存取修飾詞要和父類別一樣。
- **怎麼選**：預設用 interface（要注入、可能換實作、要寫測試替身的服務）；一群子類別有大量共用邏輯、只差數值或步驟時才用 abstract class。兩者也能一起用。
  - 🎤 面試答法：「interface 定義能力、可以多重實作，適合當 DI 的抽象；abstract class 定義一個家族、可以放共用程式碼，但只能單一繼承。」
- **多型**：變數型別寫父類別或介面，實際執行的是子類別自己的版本（＝ Angular 只管呼叫各元件的 `ngOnInit()`）。
- **`decimal`**：金額一律用 `decimal`（`double` 和 JS number 一樣有 `0.1 + 0.2` 誤差），常值要加 `m`（`200m`、`0.9m`）；乘上 `0.9m` 結果會帶小數位（顯示 `900.0`）。
- **SRP 單一職責**：一個類別只有一個會被修改的理由。Controller 只收參數、回結果；流程放 Service；規則放計價類別；送通知放 Notifier。
- **DIP 依賴反轉**：依賴介面、不依賴具體類別，由建構式注入。
  - `builder.Services.AddScoped<介面, 實作>();` ＝ Angular `{ provide: TOKEN, useClass: Impl }`，要寫在 `builder.Build()` 之前。
  - 容器會**自動把整串依賴組好**（Controller → Service → Notifier）。
  - 換實作只改 `Program.cs` 一行（改完要重啟，`Program.cs` 只在啟動時執行一次）。
  - 只有「會碰外部系統」的東西（寄信、DB、第三方 API）才一定要抽介面；純計算規則直接 `new` 也可以。
- **一檔一類別 ＋ OCP（開放封閉）**：新增管道或設備只要**加新檔案**（加上一行註冊或清單），舊檔案不動。C# 拆檔不需要 import，幾乎沒有成本。
- **namespace ＝ 專案名稱 ＋ 資料夾路徑**（如 `Stage1_Homework.Services.RentalPricing`）；搬檔改 namespace 後，用到的地方的 `using` 都要跟著改。
- **交作業前三步**：停掉舊程式（`Ctrl + C`）→ `dotnet build` 0 錯誤 → `dotnet run` 用 Swagger 逐筆對照規格。

### 💬 課堂 Q&A 精華
- **Q1：`abstract` 已經是給子類別繼承用的，`public abstract string RoomType { get; }` 的 `public` 有什麼意義？**
  - **A**：`abstract` 只規定子類別一定要實作；`public` 決定外部（例如 `BookingService` 的 `FirstOrDefault(p => p.RoomType == ...)`、Controller）讀不讀得到。外面不需要知道的 `HourlyRate` 就用 `protected`。
- **Q2：唯讀屬性所以子類別要用 `=>` 當預設值？**
  - **A**：`=>` 是 getter 的簡寫，不是預設值，也不是唯一寫法；`{ get { return "x"; } }`、`{ get; } = "x";` 都可以。沒有 setter，所以值是固定的。
- **Q3：`AddScoped<INotificationSender, EmailNotificationSender>()` 是有人注入這個介面時就用對應的 Service？**
  - **A**：對。有人在建構式要這個介面時，容器查對照表建立實作，連同它需要的依賴一起建好；沒註冊就報 `Unable to resolve service`。
- **Q4：Email 和 SMS 分開寫兩個檔案是為了好維護嗎？**
  - **A**：是。新增管道不用改舊檔（OCP）、好找、PR diff 乾淨、之後各自依賴不同設定。C# 編譯器不在乎檔名，慣例是一檔一類別。
- **Q5：如果要依 API 參數決定這次用哪個通知 Service？**
  - **A**：不要在 Service 裡 `if` 再 `new`（違反 DIP）。同一介面註冊多個實作，建構式注入 `IEnumerable<INotificationSender>`（＝ Angular `multi: true`），再用 `FirstOrDefault(s => s.Channel == channel)` 挑選，找不到就用 Guard Clause 回傳訊息。新增管道只要加類別和一行註冊。5.4 會正式使用。
  - 注意：同一介面註冊多次、但建構式只要單一個時，拿到的是**最後註冊**的那一個；另有 .NET 8 Keyed Services 可做到同樣的事。
- **Q6：所以是把每個 Service 都注入進來，再篩出這次要用的？**
  - **A**：對。沒用到的也會被建立，但建構成本通常可忽略，真正花時間的 `SendAsync` 沒被呼叫就不會執行。
- **Q7（作業 Code Review）：`days < 1` 時在 `Calculate()` 改成 1 天，為什麼訊息還顯示 0 天？**
  - **A**：`int` 傳進方法是複製一份值，方法內修改不影響呼叫端。訊息和計費要用同一個處理過的天數。
- **Q8（作業 Code Review）：namespace 搬家後為什麼編譯失敗？**
  - **A**：`Program.cs` 還 `using` 舊的 namespace，找不到搬走的型別。namespace 要和專案名稱、資料夾一致，改完要同步更新 `using` 並 `dotnet build` 確認。
- **Q9（驗收）：`RentalService` 建構式要 `LineRentalNotifier`，但註冊的是 `AddScoped<IRentalNotifier, LineRentalNotifier>()`，為什麼爆掉？**
  - **A**：對照表的 key 是 `IRentalNotifier`，沒有 `LineRentalNotifier` 這個 key，容器不會猜，查不到就丟 `Unable to resolve service`（＝ Angular `NullInjectorError: No provider for LineNotifier`）。修法：欄位和建構式都改成 `IRentalNotifier`。依賴具體類別的話，換回 Email 時除了 `Program.cs`，還得打開 `RentalService` 改型別。
- **Q10（補考）：Controller 建構式要 `RentalService`，但註冊的是 `AddScoped<IRentalService, RentalService>()`？**
  - **A**：同一種陷阱，會失敗。欄位和建構式改成 `IRentalService`，之後換實作只需改 `Program.cs`，Controller 不用動。
- **Q11：不想寫 `.http`，用 Swagger 測試可以嗎？**
  - **A**：可以，之後的作業一律用 Swagger 驗收。`.http` 的好處是測試案例可以存在專案裡一鍵重跑，看到別人用時看得懂即可。

## 階段一：1.3 Program.cs 啟動流程、appsettings.json 與環境變數

### 📌 核心重點與前端對照
- **`Program.cs` 四段流程**：`CreateBuilder` 讀設定 → `builder.Services.Add...` 註冊服務 → `Build()` → `app.Use...` 組裝管線 → `app.Run()`。`Program.cs` 只在啟動時執行一次，改了要重啟。
- **設定來源的覆蓋順序（後面蓋前面，逐 key 合併）**：`appsettings.json` → `appsettings.{環境}.json` → User Secrets（只在 Development）→ 環境變數 → 命令列參數。
  - 前端對照：Vite 先讀 `.env`，再讀 `.env.production`；`npm run build` 時 `.env.development` 完全不會被載入。
  - 「逐 key 合併」：`appsettings.Development.json` 只寫 `EventName`，其他 key 照樣從 `appsettings.json` 拿。
- **環境由 `ASPNETCORE_ENVIRONMENT` 決定**：`dotnet run` 會讀 `launchSettings.json` 而成為 Development；`--no-launch-profile` 或正式部署沒設定時預設 **Production**，這時不會讀 Development 那份檔案，也不會開 Swagger（被 `IsDevelopment()` 包住）。
- **三種讀法**：
  - `_configuration["Booking:WelcomeMessage"]`：字串 key，key 打錯時回傳 `null`。
  - `_configuration.GetValue<int>("...")`：轉型讀取，key 不存在時回傳型別預設值 `0`。
  - **Options Pattern（正式用）**：
    1. 建立設定類別：`const SectionName`，屬性用 `{ get; set; }`。
    2. 在 `Program.cs` 註冊：`builder.Services.Configure<T>(builder.Configuration.GetSection(T.SectionName));`
    3. 在建構式注入 `IOptions<T>`，取出 `.Value` 後存進 `private readonly` 欄位（＝ Vue `ref.value`，`IOptions<T>` 是包裝盒）。
- **環境變數用雙底線 `__` 代表冒號**：例如 PowerShell 的 `$env:Ticketing__MaxTicketsPerOrder = "2"`，或 Docker 的 `-e Ticketing__MaxTicketsPerOrder=2`。測完要在同一個終端機清掉，以免影響後續測試。
- **User Secrets**：開發時放密碼的地方，不會進 Git；正式環境的密碼用環境變數注入。
- **時間計算**：`DateTime.Now.AddMinutes(n)` / `AddHours(n)`，格式化寫成 `$"{deadline:yyyy-MM-dd HH:mm}"`。
- **搶票系統用途**：`MaxTicketsPerOrder`（每筆限購）和 `PaymentDeadlineMinutes`（付款期限，4.2 背景任務逾時釋票會用到）放進設定，改規則不用改程式碼。
- **VS Code 小工具**：在 Solution Explorer 對資料夾按右鍵 → New File → Class / Interface，會自動產生正確的 namespace（＝ `ng generate`）；`Ctrl + .` → Change namespace 可修正寫錯的 namespace；`F2` 可全專案重新命名符號。

### 💬 課堂 Q&A 精華
- **Q1：`Configure<T>` 和 `GetSection` 各做什麼？**
  - **A**：`GetSection` 從「所有來源合併後」的設定剪下指定區塊；`Configure<T>` 把這個區塊登記進 DI，綁定到 `T`。
- **Q2：為什麼要 `.Value`？**
  - **A**：`IOptions<T>` 是包裝盒，`.Value` 才是綁好的設定物件，類比 Vue 的 `ref.value`。
- **Q3：`/raw` 的讀法可以用 Options 取代嗎？**
  - **A**：讀到的值相同，但正式專案用 Options。key 打錯時編譯期就抓得到；缺 key 時拿到的是類別預設值，而不是 `0` 或 `null`。
- **Q4（作業第 9 列）：註解掉 `Configure` 後打 `/Ticketing/rules`，為什麼全部變成類別預設值（`""`、2、15）？**
  - **A**：這是陷阱，不是保護機制。框架本來就註冊好了 `IOptions<T>`，所以注入一定會成功、不會報錯。但沒有人告訴它要讀哪個 section，它只好 `new` 一個 `T`，屬性全部用類別預設值。1.2 漏掉 `AddScoped` 時會直接報錯，馬上就會發現；漏掉 `Configure` 時則是悄悄給出錯誤的值，比較危險。
- **Q5（作業 Code Review）：介面取名 `ITicketingOptions`、namespace 寫成 `Options` 有什麼問題？**
  - **A**：介面名稱要說明它的用途（下單服務 → `ITicketOrderService`），檔名、型別名稱、namespace（專案名稱.資料夾）都要一致。程式能編譯過，只是因為 `using` 剛好把它帶了進來。
- **Q6（驗收）：`appsettings.json` 是 4、`Production.json` 是 3、`Development.json` 是 1、環境變數是 6，在 Production 環境下單 5 張會怎樣？**
  - **A**：會成功，上限是 6。讀取順序是 `appsettings.json` → `appsettings.Production.json` → 環境變數，後面的蓋掉前面的。環境是 Production，所以 `appsettings.Development.json` 根本不會被讀。
- **Q7（驗收）：區塊名稱打錯成 `"Ticketting"`，類別預設值是 100，會怎樣？**
  - **A**：啟動不會報錯（`GetSection` 只拿到空區塊），上線後一筆訂單最多可以買 100 張，限購等於失效。類別預設值要設成正式環境的規則值，當作設定讀不到時的最後一道防線。

## 階段一：1.4 DI 三種生命週期（Scoped / Transient / Singleton）與陷阱

### 📌 核心重點與前端對照
- **生命週期＝ DI 對照表上的「這個物件活多久、誰共用」**：
  - `AddSingleton`：整個程式一個，**所有 Request、所有使用者共用**（≈ `providedIn: 'root'`，但前端的 root 只有一個使用者，後端是全站共用）。
  - `AddScoped`：一個 HTTP Request 一個，同一個 Request 裡的 Controller、Service 拿到同一份（≈ 寫在元件 `providers` 裡）。
  - `AddTransient`：每次注入都 `new` 一個。
- **實務選擇**：業務 Service、DbContext 用 Scoped；沒有狀態的小工具用 Transient（或 Singleton）；真的要跨 Request 共用的（設定、快取、`HttpClient` 工廠）才用 Singleton，而且要 thread-safe。
- **Race Condition**：多個執行緒同時修改共用資料，而「讀取 → 判斷 → 寫回」不是原子操作，中間被插隊，結果取決於執行順序，有時對有時錯。
  - 前端對照：搜尋框連打兩次，舊請求比較晚回來，把新結果蓋掉（RxJS 用 `switchMap` 解）。
  - 三個條件：共用資料＋同時執行＋操作不是一步完成，拿掉任何一個就不會發生。
- **原子操作**：要嘛完整做完、要嘛完全沒做，中間不會被插隊。兩個特性：不可被插隊（防 Race Condition）、全有或全無（2.3 Transaction）。`_remaining -= 2` 看起來是一行，其實是「讀、算、寫」三步，**不是原子的**。
- **`lock`**：同一時間只讓一個執行緒進入區塊，把「檢查＋扣除」變成對外不可分割。**只在同一個程式內有效**，多台 Server 各有各的記憶體和鎖。
- **Captive Dependency（長命抓住短命）**：Singleton 在建構式注入 Scoped（例如 DbContext），Scoped 物件就被抓住、全站共用。Development 啟動時會檢查並**直接報錯**；Production 只是**不檢查**，問題依然存在、上線才爆。規則：長命的不能直接依賴短命的。
- **DbContext（2.2 正式教）**：EF Core 和資料庫之間的橋樑，負責讀取、**Change Tracking**（記住改了什麼，≈ 表單 `dirty`）、`SaveChanges()` 一次寫回。有狀態且不是 thread-safe，所以一個 Request 一份（Scoped）。
- **搶票系統用途**：庫存**不能**放在 Singleton 記憶體（Race Condition、多台不共用、重啟消失），真相來源必須是資料庫，用 2.4 的條件式原子 UPDATE 扣減。
- **C# 小細節**：class 欄位沒寫修飾詞預設是 `private`（TypeScript 預設 `public`），建議明寫；查詢參數可以用方法參數預設值（`int totalStock = 50`）。

### 💬 課堂 Q&A 精華
- **Q1：「Request 內共用」是什麼意思？**
  - **A**：同一個請求流程中，多個物件拿到同一份 Scoped 物件。例如 Controller → `OrderService` → `OrderLogService` 共用同一個 DbContext，才能放進同一個 Transaction。
- **Q2：thread／thread-safe 是什麼？**
  - **A**：前端 JS 單執行緒，同一時間只做一件事；後端用 Thread Pool 同時處理很多 Request。thread-safe 指多個執行緒同時使用也不會出錯。
- **Q3：實務上是否預設都用 Scoped？**
  - **A**：業務 Service 是。但跨 Request 的快取不能 Scoped；Singleton 和 BackgroundService 不能直接注入 Scoped（4.2 會教正確做法）。
- **Q4：多資料庫／分庫下怎麼防超賣？**
  - **A**：讀寫分離時寫入只走主庫；依活動分庫，讓每份庫存只有一個擁有者；熱門票區可以分桶；Redis 預扣但資料庫才是真相；避免跨庫分散式交易。Gateway 管的是路由，不管資料庫。
- **Q5：分庫路由什麼時候決定？**
  - **A**：每個 Request 依 Shard Key 決定，不是登入發 token 時決定。搶票庫存的 Key 是 EventId（token 裡只有 UserId）。做法有取餘數／對照表＋多組連線字串，或交給資料庫代理層。
- **Q6：庫存分桶怎麼知道哪一桶還有票？**
  - **A**：不需要 Gateway，選桶是 API 層的業務邏輯：隨機挑一桶，扣失敗就換下一桶。賣完標記只是為了省力，不影響正確性，正確性靠每桶的原子扣減。要注意尾端問題，且一筆訂單不跨桶。
- **Q7：為什麼一筆訂單不跨桶？**
  - **A**：可以但代價高。同一個 DB 能用 Transaction，但兩個熱點列同時上鎖，有死結風險，要固定上鎖順序；不同 DB 沒有共同的 Transaction，部分失敗要補償，補償前當機會少賣，網路逾時也無法確定是否扣成功。實務上會把殘票集中到一桶來避開。
- **Q8：演唱會「釋票」是因為分桶嗎？**
  - **A**：主要不是。多半是逾時未付款回補（本專案 4.2／5.4 會做）、退票、保留票／公關票、舞台定案後開放視線區、取消黃牛訂單。分桶的殘票系統會自動集中，不會等到釋票時才出現。
- **Q9：Race Condition 是兩個操作同時抵達嗎？**
  - **A**：同時抵達只是前提。重點是多個來源同時改同一份資料，「讀取、判斷、寫回」中間被插隊，讀到的值在寫回前已經過期。只讀不改、或每次修改都是原子的，就不會出事。
- **Q10：原子操作是什麼？**
  - **A**：不可分割的操作。ATM 轉帳「扣你的、加朋友的」不能停在一半；搶票的 `UPDATE ... SET remaining = remaining - 1 WHERE remaining >= 1` 把檢查和扣除合成一句，資料庫保證不被插隊。
- **Q11：DbContext 是用來讀 DB 的嗎？**
  - **A**：不只讀取。它負責讀資料、記住改了什麼、最後 `SaveChanges()` 一次寫回（≈ 有 `dirty` 狀態的表單）。因為有狀態又不是 thread-safe，所以用 Scoped。
- **Q12（作業 Code Review）：build 會過，為什麼打 API 是 500？**
  - **A**：註冊的是 `AddSingleton<ZoneStockService>()`，Controller 要的是 `IZoneStockService`，對照表查不到這個 key。改成 `AddSingleton<IZoneStockService, ZoneStockService>()`。這種錯誤只有實際打 API 才會發現，交作業前一定要跑過。
- **Q13（作業觀察）：unsafe 賣了 60 張，庫存為什麼只少 58？**
  - **A**：Lost Update。兩個執行緒同時讀到 10，各自算出 8、寫回 8，有一次扣除不見了。不安全版有兩個問題：檢查和扣除之間的空窗造成超賣，`-=` 不是原子操作造成帳對不上。
- **Q14（作業第 6 列）：改成 Scoped 後，先打 safe 再打 stock，為什麼是 0？**
  - **A**：Scoped 每個 Request 都是新物件，上一個 Request 扣完的庫存留在舊物件裡，新物件的 `int` 欄位預設是 0。庫存放 Scoped 會歸零。
- **Q15（書面題）：三個服務各用什麼生命週期？**
  - **A**：`OrderService` 用 Scoped，因為它依賴 Scoped 的 DbContext（註冊成 Singleton 會變成 Captive Dependency）。`OnlineUserCounter` 用 Singleton，因為人數要全站共用，但 +1／-1 是「讀、算、寫」，要用 `lock` 防 Race Condition；多台 Server 時要放 Redis 或資料庫。`PriceFormatter` 沒有狀態，用 Transient（Singleton 也可以），不需要 Scoped。
- **Q16（驗收）：Singleton 注入 DbContext，改用 Production 啟動就不報錯了，問題解決了嗎？**
  - **A**：沒有。Production 只是不做檢查，那個 DbContext 依然被所有 Request、所有使用者共用。DbContext 不是 thread-safe，同時使用會丟例外；而且 Change Tracking 會混在一起，B 呼叫 `SaveChanges()` 時可能把 A 還沒確認的修改一起存進去。修法是改成 `AddScoped`。
- **Q17（驗收）：3 台 Server 各跑 `lock` 版、各自 `Reset(100)`，最多賣幾張？**
  - **A**：300 張。`lock` 只在同一個程式內有效，3 台就是 3 份記憶體、3 把鎖，彼此不知道對方賣了多少。總庫存要放在共用的資料庫。

## 階段一：1.5 RESTful API、DTO 驗證、Swagger 與全局例外 Middleware

> 課程與驗收先完成，實戰作業另日進行。Lesson 範例：`ReservationsController`（會議室預約，記憶體＋`lock` 的 Singleton Service）、`BusinessException`、`GlobalExceptionMiddleware`。

### 📌 核心重點與前端對照
- **RESTful**：URL 是名詞（複數資源），動作交給 HTTP 方法。`GET /api/reservations`、`GET /api/reservations/5`、`POST`、`PUT`、`DELETE`；子資源 `GET /api/events/3/zones`。
- **冪等性**：打 1 次和打 10 次，伺服器最後的狀態一樣。GET／PUT／DELETE 冪等，POST 不冪等 → 搶票狂按下單會建立多筆訂單，5.3 用 Unique 索引防重複下單。
- **狀態碼**：`200 Ok()`、`201 CreatedAtAction()`（附 `Location` header）、`204 NoContent()`、`400` 驗證失敗、`401` 沒登入（你是誰？）、`403` 有登入但沒權限、`404 NotFound()`、`409` 業務衝突（重複預約、已售完）、`500` 伺服器 Bug。
- **Request DTO 與 Response DTO 分開**：Request 只放前端能決定的欄位（沒有 `Id`、`CreatedAt`），防 Over-posting；Response 用位置式 record 即可。
- **Data Annotations**（≈ Angular `Validators`）：`[Required]`、`[Range(1, 4)]`（含兩端）、`[StringLength(50, MinimumLength = 2)]`、`[EmailAddress]`、`[RegularExpression]`，可加 `ErrorMessage`。`{ get; init; }` ＝ 只能在建立時設定一次（≈ TS `readonly`）。
- **邊界陷阱**：`int` 沒送會變成 `0`，`[Required]` 只檢查 null，所以擋不住。要區分「送 0」和「沒送」→ 改用 `int?` ＋ `[Required]`（≈ TS `quantity?: number` 沒傳是 `undefined`）。
- **`[ApiController]` 自動行為**：驗證失敗直接回 400 `ValidationProblemDetails`（`errors` 依欄位列出，≈ `form.controls.xxx.errors`），不會進 Action；自動推斷 `[FromBody]`／`[FromRoute]`／`[FromQuery]`；`NotFound()` 等錯誤狀態自動附 ProblemDetails。
- **Controller**：負責「網址 → 方法」與「把結果包成 HTTP 回應」，不做驗證也不寫 try/catch（SRP）。`ActionResult<T>` ＝ 可能回 `T`，也可能回 `NotFound()`（≈ TS 聯集型別）；`IActionResult` 用在沒有 body 的情況。`[ProducesResponseType]` 只是給 Swagger 的文件，刪掉 API 照樣能動。`{id:int}` 路由約束只比對整數。`nameof(GetById)` 編譯時轉字串，重新命名時會一起改。
- **例外語法**：`catch` 可依型別分開接，**子類別放上面、`Exception` 放最下面**；自訂例外繼承 `Exception`，`: base(message)` ≈ `super(message)`。
- **丟例外還是直接回傳**：驗證錯誤 → DTO 自動 400；查無資料 → Service 回 null，Controller `NotFound()`；違反業務規則 → Service `throw BusinessException`；Bug → 不處理，交給 Middleware 回 500。
- **Middleware 洋蔥模型**（≈ Angular `HttpInterceptor` 的 `next.handle(req).pipe(catchError(...))`、Koa 的 `try { await next() } catch {}`）：每層可在 `next` 前後做事，**`catch` 只接得到 `try` 裡面呼叫的東西**，所以全局例外 Middleware 要放 `Build()` 之後第一個，才能包住其他所有 Middleware。
- **`MapControllers()` 不是 Middleware**（.NET 6+）：它只把路由登記到對照表（≈ Angular `Routes` 陣列），「執行 Controller」那一步由框架自動加在管線最後面。所以 Middleware 寫在 `Map` 之後，Controller 仍然在它裡面（已實測）。真正的順序問題是：**排在例外 Middleware 前面的其他 Middleware 丟的例外接不到**。
- **全局例外 Middleware**：`BusinessException` → 用它的 `StatusCode`，訊息可以給使用者看；其他 `Exception` → `LogError` 記完整例外，回應固定「系統忙碌中」，**絕不回傳 `ex.Message`**（可能含密碼、連線字串）。回應格式統一用 `ProblemDetails`（RFC 9457，`application/problem+json`）。
- **結構化 Log**：`_logger.LogError(ex, "路徑：{Path}", context.Request.Path)`，`{Path}` 是具名佔位符，會存成獨立欄位，不要用 `$""`。
- **延伸**：.NET 8 內建 `IExceptionHandler` ＋ `AddProblemDetails()` 可做同樣的事；看到時知道和手寫 Middleware 是同一件事。

### 💬 課堂 Q&A 精華
- **Q1：Controller 那段在做什麼？**
  - **A**：餐廳比喻：Middleware 是大廳經理（包住整個流程、出事由他處理），Controller 是櫃台（接單、交給廚房、把餐交給客人，不自己煮），Service 是廚房（真正的業務邏輯）。Controller 只做「網址 → 方法」和「回傳狀態碼」，`Ok()`／`NotFound()` ≈ Express 的 `res.status(...).json(...)`。
- **Q2：全局例外 Middleware 在做什麼？**
  - **A**：沒有它的話，Service 丟出的 `BusinessException` 沒人接，會變成 500（Development 還會顯示含程式碼的錯誤頁），前端分不出錯誤種類。它用 `try { await _next(context); }` 包住後面所有流程，例外沿著呼叫鏈（Service → Controller → 框架）往外拋，最後被它接住，轉成正確狀態碼＋統一的 ProblemDetails JSON。
- **Q3：為什麼 statusCode 要寫在 `Response.StatusCode` 和 `ProblemDetails.Status` 兩個地方？**
  - **A**：`Response.StatusCode` 是 HTTP 協定本身的狀態碼，Angular 靠它決定走 `next` 還是 `error`（`err.status`），沒設就是預設 200，前端會以為成功、Interceptor 也不會觸發。`ProblemDetails.Status` 只是 JSON 裡的副本（`err.error.status`），讓錯誤 JSON 單獨存進 Log 或貼給別人時也看得懂。
- **Q4：`InvokeAsync` 這個名稱是固定的嗎？**
  - **A**：是。`UseMiddleware<T>()` 會用反射找名為 `InvokeAsync`（或 `Invoke`）、回傳 `Task`、第一個參數是 `HttpContext` 的 public 方法，這叫 Convention。名稱打錯編譯會過，但程式啟動時就報錯。≈ Angular 靠名稱呼叫 `ngOnInit`。想要編譯器檢查可以實作 `IMiddleware` 介面（≈ `implements OnInit`），但要多註冊 DI，`next` 改從 `InvokeAsync` 參數傳入，實務上較少見。
- **Q5：Middleware 的建構式也是固定的嗎？**
  - **A**：只有 `RequestDelegate next` 固定，其他參數依需求從 DI 注入（例如 `ILogger<T>`、`IOptions<T>`）。Middleware 只建立一次，建構式只能放 Singleton；Scoped 服務（例如 DbContext）要放在 `InvokeAsync` 的參數（呼應 1.4 Captive Dependency）。
- **Q6：新的錯誤類別都要在 Middleware 加 catch 嗎？500 都是 `InvalidOperationException` 嗎？**
  - **A**：新錯誤繼承 `BusinessException` 就不用加 catch（多型，≈ `instanceof` 父類別也成立）；處理方式不同時才另加，子類別放上面。`Boom()` 裡的 `InvalidOperationException` 只是示範用的 Bug，500 的例外大多是 .NET 或套件自己丟的（`NullReferenceException`、`DbUpdateException`、`TimeoutException`…），可能發生在任何一層，`catch (Exception)` 全部接得住。分類看「原因」不看「哪一層」：使用者違反規則 → 主動丟 `BusinessException`（4xx，給使用者看原因）；程式 Bug → 不主動丟，回 500，只寫 Log。
- **Q7：`Exception` 只能設定 message 嗎？**
  - **A**：內建還有 `StackTrace`（`throw` 時自動產生，≈ JS `stack`）、`InnerException`（原始錯誤，≈ JS `cause`，用 `new XxxException("訊息", ex)` 包住底層錯誤，Log 會一起印出）、`Data`。自訂例外是一般 class，屬性沒有限制。實務最值得加的是 **`ErrorCode`**（例如 `"ZONE_SOLD_OUT"`），用 `ProblemDetails.Extensions["errorCode"]` 回給前端，前端用代碼判斷而不是比對中文訊息，也方便做多國語系。
- **Q8：實務上會用 `new Exception(msg, statusCode)` 嗎？**
  - **A**：編譯不過，`Exception` 的第二個參數是 `innerException`。直接 `throw new Exception("訊息")` 在舊專案常見但不好：Middleware 分不出業務錯誤和 Bug，全部變成 500（CA2201 規則會提醒）。主流做法是一個自訂基底例外（`BusinessException`／`AppException`）＋依狀態碼分少數子類別（`NotFoundException`、`ConflictException`），細節用 `ErrorCode` 區分。不要用內建例外（如 `KeyNotFoundException`）對應 4xx，會把 Bug 藏成 404。另有 Result Pattern 不用例外處理業務錯誤，本課程不採用。
- **Q9（驗收）：`RequestCheckMiddleware`（沒帶 `X-Client-Id` 就丟 400 的 `BusinessException`，本身沒有 try/catch）排在 `GlobalExceptionMiddleware` 前面，會怎樣？**
  - **A**：沒帶 header 時回 500，因為例外是 RequestCheck 丟的，GlobalException 在它裡面還沒開始執行，`try` 根本沒包到。有帶 header 但重複預約則是 409，由 GlobalException 接住，RequestCheck 只看到一個正常的回應經過。修法：GlobalException 放第一個。
- **Q10（驗收）：順序改正後，以下三個請求的結果？**
  - **A**：(1) 沒帶 header → 400，RequestCheck 丟出、GlobalException 接住並用 `ex.StatusCode`；(2) Body `{}`（`int? Quantity` 沒送）→ 400，`[ApiController]` 的 DTO 驗證由 `[Required]` 擋下，不經過 GlobalException；(3) `{"quantity": 0}` → 通過驗證，成功。
- **Q11（作業）：為什麼新增要用 `CreatedAtAction`，不能直接 `Ok()`？**
  - **A**：資料內容一樣，差在狀態碼和 header。`Ok()` 回 200；`CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order)` 回 **201 Created** ＋ `Location: /api/orders/1`。① 哪個 Action 查得到它、② 填進那個路由的參數、③ body。功能上 `Ok()` 也能動，但 201＋Location 是 HTTP 標準，前端可以用 `res.status` 分辨「新建」、用 `Location` 導到詳情頁，也是面試標準答案。⚠️ ② 的屬性名稱要和路由的 `{id}` 一樣，否則丟出 `No route matches the supplied values`，回 500，**但訂單其實已經建立了**。
- **Q12（作業）：201 是在告訴前端怎麼查到新資料嗎？**
  - **A**：分工不同。201 說「成功，而且建立了新資料」（≈ 訂單成立通知）；`Location` header 說「新資料在哪裡」（≈ 查看訂單的連結）。body 已經帶完整資料，前端通常不用再查一次。
- **Q13（作業）：建立好不是回 204 No Content 嗎？**
  - **A**：204 是「成功，但**沒有內容**」，body 必須是空的，常用在 DELETE。新增回 204 的話，前端拿不到後端產生的 `id`、`createdAt`、`paymentDeadline`，所以新增用 201。記法：201 ＝「我建了東西，給你看」，204 ＝「我做完了，沒東西給你看」。
- **Q14（作業）：參數寫了 `string? errorCode`，為什麼還說沒提供必要參數？**
  - **A**：C# 的 `?` 寫在型別後面，只代表「可以是 null」（≈ TS `string | null`），**還是必填**。要選填必須給預設值：`string? errorCode = null`（≈ TS `errorCode?: string`）。判斷選填看 `= 預設值`，不是看 `?`。
- **Q15（作業）：`First` 一定不會回 null 嗎？**
  - **A**：對。`First` 找不到會丟出 `InvalidOperationException`；`FirstOrDefault` 找不到回預設值（class 是 null、int 是 0，≈ JS `find` 回 `undefined`）。找不到是正常情況（使用者輸入錯票區）→ `FirstOrDefault` ＋ 檢查 null，回 4xx，而且只查一次，不用先 `Any` 再 `First`；找不到代表程式有 Bug（取消訂單時找不到它的票區）→ 用 `First` 讓它丟例外回 500，不要用 `FirstOrDefault(...)!`。
- **作業 Code Review 重點**：
  - **路由疊加**：Controller 的 `[Route("api/[controller]")]` 已經是 `api/orders`，方法上只寫後面要接的部分（`{id:int}`、`boom`），沒有就留空 `[HttpGet]`；寫成 `[HttpGet("orders")]` 會變成 `api/orders/orders`。一種資源一個 Controller（票區放 `ZonesController`）。
  - **扣庫存**：檢查夠不夠之後要真的扣 `Remaining -= quantity`，取消時加回去；`Zone` 是 class，從清單找出來的變數指向同一個物件，改它就是改清單裡的資料。
  - **回傳內部清單要在 lock 裡複製**：`return _orders.ToList();`。在 Controller 才 `.ToList()` 已經離開 lock，一樣有 Race Condition。
  - **ProblemDetails 額外欄位只在有值時加入**：`if (errorCode is not null) problem.Extensions["errorCode"] = errorCode;`。
  - **改完要整張驗收表重跑（回歸測試）**：這次修 A 時誤刪了 `_orders.Add`、又把扣減公式寫錯，只重測修改的那一列不會發現。

## 階段二：2.1 關聯式資料表設計（PK / FK / 一對多 / 多對多 / Unique）

> 課程與概念驗收先完成（2026-12-14），Lesson 範例與實戰作業延後。本節只講設計觀念與 SQL 約束，沒有實際建表。

### 📌 核心重點與前端對照
- **為什麼要學**：階段一的 `List<T>` ＋ `lock` 只是假資料庫（重啟消失、多台不共用）。EF Core 只是「用 C# 操作資料表」的工具，**表設計錯了，C# 寫得再漂亮也救不回來**（超賣、重複訂單、改一個欄位要改幾千筆）。
- **前端對照**：

  | 資料庫 | 前端 / TypeScript | 差別 |
  |---|---|---|
  | Table / Row / Column | `interface` ＋ 陣列 / 物件 / 屬性 | TS 型別編譯完就消失；DB 規則對每個寫入者都有效 |
  | PK | 物件的 `id`（NgRx `selectId`） | DB 保證不重複 |
  | FK | `zone.eventId` | TS 擋不住指向不存在的 id，DB 會拒絕 |
  | 正規化 | NgRx `EntityState`（`ids` ＋ `entities`） | 同一份資料只存一處 |
  | JOIN | `orders.map(o => ({...o, zone: zonesById[o.zoneId]}))` | 把分開存的資料縫回來 |
  | Unique | 非同步 validator「Email 已被使用」 | 前端檢查有 Race Condition，DB Unique 是最後防線 |
  | CHECK | `Validators.min(0)` | 在 DB 再擋一次 |
- **欄位型別（C# ↔ PostgreSQL）**：`int`↔`integer`、`long`↔`bigint`、`string`↔`varchar(n)`／`text`、`decimal`↔`numeric(10,2)`（10 是總位數、2 是小數位）、`bool`↔`boolean`、`DateTime`↔`timestamptz`（寫入用 UTC，2.2 細講）、`Guid`↔`uuid`。金額不用 `float`／`double`（浮點誤差）。
- **PK**：唯一指到一列，自動帶 NOT NULL ＋ Unique ＋ 索引。常用 `GENERATED ALWAYS AS IDENTITY` 自動遞增（≈ `nextId++`，但 DB 保證不重複）。流水號可被猜，「訂單只能本人看」是授權（3.1）的工作，不是靠 id 難猜。
- **FK 與一對多（1:N）**：**FK 放在「多」的那一邊，子表存的是「父的 id」**（留言存 `postId`，文章不存留言 id 陣列）。FK 的兩個效果：不准有孤兒（指向不存在的 id 會被拒）、有子資料不准刪父。表格一格只放一個值，FK 也無法檢查陣列，所以不能讓父存 `zoneIds[]`。
  - 一對一：FK 欄位再加 `UNIQUE`（本專案不用）。
  - ⚠️ PostgreSQL **不會自動幫 FK 欄位建索引**（2.3 補）。
- **ON DELETE**：預設（`NO ACTION`，近似 `RESTRICT`）有子資料就拒絕刪除，訂單、票區用這個；`CASCADE` 連子一起刪，只適合沒有獨立價值的關聯列；`SET NULL` 本專案幾乎不用。活動下架用**軟刪除**（加狀態欄位），不真的 `DELETE`。
- **多對多（N:M）**：要多一張**關聯表**放兩個 FK。純關聯表用複合 PK（例如 `event_artists (event_id, artist_id)`，兩欄合起來不能重複）。**`orders` 就是「使用者 ↔ 票區」的關聯表，只是長成有自己屬性的實體**（`quantity`、`status`、`unit_price`）。
- **約束：資料庫是最後防線**
  - `NOT NULL`（漏填）、`UNIQUE`（重複）、`CHECK`（不合理的值，例如 `remaining_qty >= 0`、`quantity > 0`）、`DEFAULT`。
  - **`CHECK` 只看這一列自己的值；`UNIQUE` 要跟整張表其他列比較**（≈ `Validators.min(0)` vs `Set` 去重）。所以「Email 不能重複」只能用 `UNIQUE`。
  - **程式的 if 擋不住併發**：「查 Email → 判斷 → INSERT」不是原子操作，兩個請求同時進來都會看到「沒人用」。`UNIQUE` 在資料庫裡是原子的，第二個 INSERT 會被拒絕。**if 負責友善訊息，Unique 負責資料真的不會壞。**
  - `CHECK (remaining_qty >= 0)` 是庫存的安全網（有 bug 時超賣會變成報錯而不是悄悄多賣），但**真正防超賣的寫法在 2.4**。
  - **會變動的商業規則（限購幾張）放設定檔（1.3），不要寫死在 DB 的 CHECK**；CHECK 只放「永遠成立」的不變式。
- **正規化**：一張大表複製所有資料會有三種異常：**更新異常**（場地改了要改幾千筆）、**不一致**（「搖滾區」與「搖滾 區」）、**新增／刪除異常**（沒有訂單就沒地方存活動）。解法：每個事實只存一處，其他地方只存 id。
- **快照（反正規化的合理例外）**：`orders.unit_price` 複製「下單當下的價格」。**引用**＝會變、而且該跟著變的資料（存 id）；**快照**＝歷史事實、不該被改寫的資料（複製一份）。≈ 購物車的 `priceAtAdd`。
- **取捨**：`orders` 不放 `event_id`，從 `zone_id` 就查得到活動；多放一份有「票區屬於 A、訂單卻寫 B」的不一致風險（FK 只檢查 id 存在，不檢查兩者一致）。真的查詢吃力才考慮冗餘欄位（5.1／5.3）。
- **搶票系統用途**：活動／票區／訂單三張表決定 2.4 防超賣與 5.3 限購、防重複下單怎麼寫。
- **面試角度**：金額為什麼不用 float？要不要用外鍵（大型分散式系統有時不用，代價是一致性自己扛）？訂單為什麼存當下價格？只靠程式 if 檢查重複行不行？軟刪除 vs 硬刪除？

### 💬 課堂 Q&A 精華
- **Q1：`interface TicketZone { eventId }` 與 `interface Event { zoneIds[] }` 中，誰是子誰是父？**
  - **A**：`Event` 是父（一），`TicketZone` 是子（多）。子身上存的不是「子的 id」，而是**父的 id**（`ticket_zones.event_id`）。查「活動 1 有哪些票區」就是找 `event_id = 1` 的所有列。≈ 留言存 `postId`，文章不用存留言 id 陣列。
- **Q2（驗收 1a、1b）：一張大表複製所有資料會出什麼問題？怎麼拆？**
  - **A**：還沒有訂單就沒地方存活動（新增異常）；改活動名稱要改 n 筆（更新異常）。拆成 `users`、`events`、`ticket_zones`（`event_id` FK）、`orders`（`user_id`、`zone_id` FK）。學員的設計 `orders` 多放了 `event_id`，可從票區推得，有不一致風險，屬於取捨，不算錯。
- **Q3（驗收 1c、補考 1）：主辦方把票價 3800 調成 4200，一個月後查歷史訂單（買 2 張）顯示多少？`amount` 存在 `orders` 還是即時算？**
  - **A**：顯示 7600。訂單是歷史事實，金額在**下單當下**由 C# 用當時的 `price × quantity` 算好，存進 `orders`，之後不重算。若改成即時從票區查，調價後歷史訂單會變成 8400。第一次作答「不用／即時從票區查」前後矛盾（選項選反），補考通過。
- **Q4（驗收 2）：註冊 API「先查 Email 沒人用才新增」，兩個請求同時進來會怎樣？該怎麼擋？回什麼狀態碼？**
  - **A**：兩個請求的 `if` 都看到「沒人用」，各自 INSERT，最後有兩筆相同 Email（查→判斷→寫入不是原子）。要在 `users.email` 設 `UNIQUE`，第二個 INSERT 會被資料庫拒絕（`duplicate key value violates unique constraint`），資料表只有一列。API 回 **409 Conflict**（C# 怎麼接住這個錯誤，5.3 再教）。
- **Q5（補考）：`quantity` 不能 ≤ 0、`email` 不能重複，各用什麼約束？為什麼不能互換？**
  - **A**：`quantity` 用 `CHECK`、`email` 用 `UNIQUE`。`CHECK` 只看得到自己那一列的資料，看不到別人的列，所以無法檢查跨列的重複；`UNIQUE` 會拿新資料去比對整張表。第一次把 email 答成 `CHECK`，補通後通過。
- **Q6（補考）：為什麼是 409，不是 400 或 500？**
  - **A**：400 是使用者操作／格式錯誤，500 是伺服器非預期錯誤，409 是「請求本身沒問題，但與資源目前狀態衝突」（這個 Email 已經有人註冊）。

### 🛠 2.1 補做：Lesson（DBeaver 手動建表）與作業

> Lesson（2026-12-15）：會議室預約情境，在 DBeaver 手動建 `rooms`／`members`／`bookings`／`equipments`／`room_equipments`，最後 `DROP` 清理。作業（2026-12-16）：搶票 5 張表，檔案在 `Stage2/Stage2_Homework/sql/`（`2.1_schema.sql`、`2.1_verify.sql`）。

#### 📌 實作重點
- **環境**：PostgreSQL 在 Docker 容器 `bootcamp-postgres`，DBeaver 只是客戶端，連 `localhost:5432`（`-p 外:內`）；資料存在 Volume，容器刪掉資料還在。Docker 沒啟動，DBeaver 就連不上。
- **DBeaver 介面**：左上資料庫導覽器（結構快照，建表後要 `F5`）、上方工具列（`自動` ＝自動提交、目前連線與 schema）、中間 SQL 編輯區、下方結果面板（≈ Postman 的 Response）。`Ctrl + Enter` 只執行游標所在那一句（選取一段就只執行選取的），`Alt + X` 執行整份腳本。`SELECT` 回表格，`INSERT／UPDATE／DELETE` 回統計資料，被擋時回紅色錯誤。
- **實務怎麼建表**：正式專案用 Migration（版本化的 schema 變更，隨程式碼進 git、CI/CD 套用，不手動改正式資料庫），GUI 與手寫 SQL 多用在本機探索與除錯。2.2 的 EF Core 走 Code First，最後送出的還是 `CREATE TABLE`。
- **新語法**：`INSERT INTO 表 (欄位) VALUES (...)`（字串用**單引號**）、`SELECT * FROM`、`DELETE FROM 表 WHERE 條件`（**沒寫 `WHERE` 會刪光整張表**；SQL 的等於只用一個 `=`）、`JOIN 表 別名 ON 條件`、`AS` 改名、`DROP TABLE`（刪表，不是刪資料列）、`DEFAULT now()`、`boolean`／`true`。
- **序列（sequence）**：`IDENTITY` 每次 `INSERT` 先領號碼、之後才檢查約束，失敗也用掉號碼，**不會倒退**（避免大家搶號碼要排隊）。`id` 只保證不重複，不保證連續；手動給 `GENERATED ALWAYS` 的 id 會在發號前被拒。
- **讀約束錯誤的三個位置**：哪張表、約束名稱（PostgreSQL 預設命名：`表_欄位_key`／`_check`／`_fkey`／`_pkey`）、`DETAIL` 的值。PK 重複會寫成 `unique constraint`（PK 底層是唯一索引）。沒取名的跨欄位 `CHECK` 叫 `表_check`。
- **同一條 FK 管兩個方向**：子不能指向不存在的父（`is not present in table`）、父在還有子指著時不能刪（`is still referenced from table`）。
- **`ON DELETE`**：預設拒絕（財務、稽核紀錄）；`CASCADE` 用在沒有獨立價值的多對多對照列（`room_equipments`）。複合 PK `PRIMARY KEY (a, b)` 是兩欄合起來唯一。
- **刪表順序**：先子後父；父表被依賴時 `DROP TABLE` 會報 `2BP01`（`DROP ... CASCADE` 會連依賴的約束一起刪，容易誤傷，先不用）。
- **`timestamptz` vs `timestamp`**：`timestamptz` 存絕對時間點（內部 UTC），顯示時依連線時區換算（同一筆在 `+0800` 顯示 09:00、在 UTC 顯示 01:00）；`timestamp` 只存字面數字、沒有時區意義。付款期限、開賣時間要比較先後，所以用 `timestamptz`。DBeaver 的自動補全會把 `timestamp` 排在前面，補全後要回頭確認型別。

#### 💬 課堂 Q&A 精華（Lesson）
- **Q1：一般建表都用 SQL 還是 GUI？** **A**：正式專案用 Migration；GUI 與手寫 SQL 多用在本機探索、除錯、效能調校。GUI 建表背後也是產生 SQL。面試答法：「用 Migration 做版本控制，隨程式碼 review 與部署，正式環境不手動改表。」
- **Q2：現在是資料庫在 Docker、我用 DBeaver 操作對嗎？** **A**：對。截圖的 `version` 顯示 `linux-musl／Alpine`，證明資料庫跑在容器的 Linux 裡；DBeaver 關掉資料庫還在，Docker 停了 DBeaver 就連不上。ASP.NET Core 之後也是另一個客戶端，連同一個 `bootcamp_db`。
- **Q3：為什麼第三個會議室 `id` 是 5 不是 2？** **A**：序列領了號碼就不倒退，失敗的 `INSERT` 也算（唯一性、`CHECK`、`NOT NULL` 各用掉一個；手動給 id 在發號前就被拒，不算）。
- **Q4：`SELECT *` 時沒給 `status`，為什麼看得到 `Pending`？** **A**：`SELECT *` 取全部欄位；`NOT NULL` 欄位 `INSERT` 沒給值時由 `DEFAULT` 補上。拿掉 `DEFAULT` 但留 `NOT NULL` 會報 `NOT NULL` 錯；連 `NOT NULL` 都沒有則悄悄存成 `NULL`（不報錯，更危險）。
- **Q5：`r.name AS room` 為什麼要 `AS`？** **A**：兩張表都有 `name`，不改名結果會有兩欄同名，分不出來源。
- **Q6：VS Code 寫 SQL 有沒有輔助？** **A**：SQL 語法上色、片段、PostgreSQL 擴充套件、格式化工具；最直接的是貼進 DBeaver 執行，錯誤訊息就是檢查工具。不用背語法，知道概念、需要時查文件，從已寫過的表複製修改。

#### 💬 作業 Q&A 與 Code Review
- **Q7：`CREATE TABLE` 的最後一個欄位後面為什麼不能有逗號？** **A**：逗號是「分隔」欄位，不是每行結尾；SQL 不允許尾逗號（和 JS／TS 不同）。每一句要以 `;` 結尾，否則 `Alt + X` 會把兩句黏在一起。
- **Q8：`type "timestampz" does not exist`（`42704`）？** **A**：型別拼錯（`timestamptz` ＝ timestamp ＋ tz）。`Position` 是從語句開頭算起的字元位置。`Alt + X` 逐句執行，出錯前的表可能已建好，重跑前要先 `DROP`。
- **Q9（作業）：`order_logs.order_id` 為什麼不用 `ON DELETE CASCADE`？** **A**：`order_logs` 是稽核紀錄，加了 `CASCADE`，訂單被刪時 log 一起消失，客訴時「死無對證」。預設拒絕會擋下刪除，逼你改用 `Cancelled` 狀態。通則：預設拒絕，`CASCADE` 通常用在多對多對照表。（第一次誤以為 `CASCADE` 會影響 `orders` 其他關聯，方向搞反：`CASCADE` 是父往子連動。）
- **Q10（作業）：`orders` 沒有 `event_id`，怎麼查訂單屬於哪場活動？好處？** **A**：訂單 → `zone_id` → `ticket_zones.event_id`（三表 JOIN）。好處：避免「兩個 `event_id` 都存在但互相矛盾」，FK 只檢查 id 存在、不檢查一致，所以資料只存一處（≈ Vue `computed`，能算出來的不要另存一份）。
- **作業 Code Review 重點**：
  - **邊界**：`CHECK (total_qty > remaining_qty)` 少等號，剛上架（100／100）的資料會被擋；`quantity >= 0` 該是 `> 0`。
  - **逐行對照規格**：`events.role`（複製後沒改成 `is_active`）、`venue` 寫成 100、`create_at` 少 `d`、`created_at` 用 `timestamp`。驗收腳本只測行為，抓不到欄位名與型別。
  - **以檔案為準**：改檔案、存檔、再貼進 DBeaver 執行，不要在 DBeaver 裡改完忘記改回檔案。

---

## 階段二：2.2 EF Core CRUD、Migration、AsNoTracking 與防 N+1

### 📌 核心重點與前端對照
- **Entity** 是對應資料表的 C# 類別（類別＝表、物件＝列、屬性＝欄位）；**DTO** 是 API 收送的形狀。`record`／`class`／`interface` 是語法，DTO／Entity／Service 是用途。
- **Migration**：`dotnet ef migrations add` 只產檔，`database update` 才改資料庫。
- **Change Tracking**（≈ 表單 `dirty`）：追蹤中的物件改屬性後 `SaveChangesAsync()` 才 `UPDATE`。`AsNoTracking()` 查出的是副本，改了不會寫回（≈ 改了本地資料但沒打 `PUT`）。
- **`ToListAsync()` 是分界線**：之前的 `Where`／`Select` 翻成 SQL，之後的只是操作記憶體。
- **導覽屬性**：資料表沒有這個欄位，EF 依屬性型別判斷。沒載入時是空的、不報錯。多筆用 `= new()`，單筆用 `= null!`（寫 `new()` 會讓 EF 多新增一筆空資料）。
- **N+1**：1 條查清單＋N 條逐筆查關聯。只讀用 `Select` 投影；要修改才查 Entity＋`Include`。
- **FK 放在「多」的那邊**，`Include` 兩個方向都能用。EF 的關聯設定決定怎麼 JOIN，資料庫 FK 約束負責擋掉不存在的 id。
- **蛇形命名**：PostgreSQL 把沒加引號的名稱轉小寫，大駝峰表名手寫 SQL 要一直加雙引號。`UseSnakeCaseNamingConvention()` 解決；舊資料庫要先把 `__EFMigrationsHistory` 的兩個欄位改名。
- **非 null 的 `DateTime`** 沒送時是 `0001-01-01`，`[Required]` 擋不到，要用 `DateTime?`。`timestamptz` 只收 UTC（`ToUniversalTime()`）。

### 💬 課堂 Q&A 精華
- **Q1：`Include` 做了什麼？導覽屬性有存進資料庫嗎？** **A**：沒有存。`Include` 讓 EF 用 `LEFT JOIN` 把關聯資料一起查回並填進屬性。
- **Q2：有 `= new()` EF 才知道是導覽屬性嗎？** **A**：不是，看型別。`= new()` 只是避免 C# 的 null。
- **Q3：`Include` 的前提是對方有 FK 指向我嗎？** **A**：前提是 EF 知道兩者的關聯；FK 可能在對方或自己身上。
- **Q4：手寫 SQL 都加雙引號不就好了？** **A**：可以，但容易漏、C# 字串裡要跳脫；蛇形是 PostgreSQL 常見慣例。
- **Q5：`database update` 後 DBeaver 看不到新資料庫？** **A**：連線設定勾「Show all databases」。
- **作業重點**：修改要先查出（追蹤中）再改屬性；`FindAsync` 不載入導覽屬性，檢查有沒有子資料用 `AnyAsync`。

## 階段二：2.3 Transaction 交易一致性、Index 索引與 EXPLAIN

### 📌 核心重點與前端對照
- **Transaction**：全部成功或全部取消。`BEGIN` → 多條 SQL → `COMMIT`／`ROLLBACK`。（≈ 連打兩支 API，第二支失敗時第一支也要能取消）
- **ACID**：原子性（全做或全不做）、一致性（符合約束）、隔離性（別人看不到未 `COMMIT` 的資料）、持久性（`COMMIT` 後不會消失）。
- **EF Core**：一次 `SaveChangesAsync()` 本身就是一個交易；兩次以上要綁在一起才用 `BeginTransactionAsync()`。沒走到 `CommitAsync()` 就離開會自動回滾。
- `SaveChangesAsync()` 時 SQL 已經執行，只是未定案；自己的交易看得到，別的連線看不到。`Id` 要存檔後才有值。
- **回滾只還原資料庫**，C# 記憶體裡的物件仍是改過的值。
- **交易不等於防超賣**：「讀取→判斷→寫回」之間仍有空隙（2.4）。
- **Index**：另一份排好序的 B-tree（≈ `Map`，但也支援範圍與排序），路標決定走哪一路，最底層記著列的位置。讀變快、寫變慢、佔空間。
- **複合索引看欄位順序**：`(A, B)` 可用於查 `A`、查 `A`＋`B`；只查 `B` 很難利用。`LIKE '%x'` 開頭是 `%` 用不上。
- **唯一索引** `HasIndex(...).IsUnique()`：兼具限制重複的功能，是併發下的最後防線。`HasIndex` 設索引，`HasOne(...).WithMany()` 設關聯。
- **FK 索引**：PostgreSQL 不會自動建，EF Core Migration 會建（若已有以 FK 開頭的索引就不重複建）。
- **EXPLAIN**：`Seq Scan` 全表掃、`Index Scan` 走索引、`Index Cond` 在索引裡定位、`Filter` 讀出後再篩。`EXPLAIN ANALYZE` 會真的執行。
- `int?` ＋ `[Required]` 才分得出「沒送」和「送 0」，取值用 `.Value`。

### 💬 課堂 Q&A 精華
- **Q1：`CountAsync` 什麼時候用？** **A**：只要一個數字時（可加條件）；清單每筆都要帶數字用 `Select` 裡的 `Count()`；只問有沒有用 `AnyAsync`；算總張數用 `SumAsync`。
- **Q2：`BEGIN` 做了什麼？** **A**：讓這條連線後續的 SQL 算同一組，直到 `COMMIT`／`ROLLBACK`。
- **Q3：C# 的查詢有沒有走索引？** **A**：從終端機複製 EF 產生的 SQL，換掉參數後 `EXPLAIN ANALYZE`。資料太少時出現 `Seq Scan` 是正常的。
- **Q4：索引存在哪裡、怎麼查？** **A**：存在資料庫裡、和資料表分開；B-tree 每個節點很多路（不是二分），每層只走一路。`pg_indexes` 或 DBeaver「索引」分頁可看到。
- **Q5：只有 B-tree 嗎？** **A**：PostgreSQL 還有 Hash、GIN、GiST、BRIN；本課程只需要 B-tree。
- **Q6：為什麼能同時有唯一索引和複合索引？** **A**：唯一講「能不能重複」，複合講「幾個欄位」；一張表可以有很多索引。
- **Q7：多對一為什麼要 `WithMany`？** **A**：`HasOne` 只回答一半；另一邊「有很多筆」才是多對一，寫成 `WithOne` 會變一對一。一的那邊沒有清單屬性時括號留空。
