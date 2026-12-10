# ASP.NET Core 實戰學習進度紀錄 (`PROGRESS.md`)

> 每次開啟**全新對話**時，教練會先讀取本檔掌握目前進度與本機環境，無縫銜接下一節課！

## 1. 學員本機環境快照
- **作業系統與終端機**：Windows（原生 PowerShell）
- **開發工具**：VS Code + C# Dev Kit（自動補全已驗證正常）
- **專案根目錄**：`D:\AspNetCoreBootcamp`
- **本機 Docker 容器（0.3 建立）**：
  - `bootcamp-postgres`：`postgres:16-alpine`，`localhost:5432`，DB `bootcamp_db`，帳號 `bootcamp` / 密碼 `bootcamp123`，Volume `bootcamp-pg-data`
  - `bootcamp-redis`：`redis:7-alpine`，`localhost:6379`，Volume `bootcamp-redis-data`
- **其他工具**：DBeaver Community、VS Code REST Client 擴充套件
- **已安裝工具版本**：
  - `.NET SDK`：已安裝 `8.0.428` 與 `10.0.400`；`global.json` 改為 `10.0.400` + `latestFeature`（使用 .NET 10 SDK 建置），各專案 `TargetFramework` 仍為 `net8.0`（執行於 .NET 8 Runtime）
  - `Docker`：`29.7.2`
  - `Node.js`：`v24.19.0`

## 2. 學習地圖進度總覽
- **階段零：開發環境與多階段專案架構建置**
  - [x] `0.1` 安裝 .NET SDK、確認編輯器設定（已通過驗收 ✅）
  - [x] `0.2` 一次建好完整學習 Workspace（`.sln`）（已通過驗收 ✅）
  - [x] `0.3` Docker PostgreSQL / Redis、DBeaver 與 API 測試工具（已通過驗收 ✅）
  - [x] `0.4` Web API 專案檔案結構導覽（認識每個檔案與資料夾）（已通過驗收 ✅）
- **階段一：C# 語法、OOP 與 Web API 基本功**（`Stage1_Lesson` / `Stage1_Homework`）
  - [x] `1.1` 現代 C# 必備語法（async/await、LINQ、record DTO、Nullable）（已通過驗收 ✅）
  - [x] `1.2` C# OOP 與職場實務設計（interface vs abstract、SOLID SRP/DIP）（已通過驗收 ✅）
  - [x] `1.3` Program.cs 啟動流程、appsettings.json 與環境變數（搶票參數：限購數、付款期限）（已通過驗收 ✅）
  - [ ] `1.4` DI 三種生命週期（Scoped / Transient / Singleton）與陷阱（Singleton 共用狀態的併發問題）← **進行中**：2026-12-09 已上完講義＋第 4 步 Lesson 範例（`LifetimeDemoController`：ids／race/unsafe／race/safe，`CaptiveDemoController` 選做實驗），學員當天不做作業；下次先確認學員有沒有自己跑過範例，再出第 5 步作業與驗收
    - 待寫入 NOTES 的 Q&A（過關時整理）：「Request 內共用」＝同一請求流程中多個物件拿同一份（Controller→OrderService/OrderLogService 共用 DbContext）；thread／thread-safe（前端單執行緒 vs 後端 Thread Pool）；實務是否預設 Scoped（業務 Service 是，但跨 Request 的快取不能 Scoped、Singleton/BackgroundService 不能直接注入 Scoped）；多資料庫／分庫下如何防超賣（讀寫分離寫入只在主庫、依活動分庫讓每份庫存只有一個擁有者、庫存分桶、Redis 預扣＋資料庫為真相、避免跨庫分散式交易；Gateway 管路由不管資料庫）；分庫路由何時決定（每個 Request 依 Shard Key 決定，不是登入發 token 時；搶票庫存的 Key 是 EventId，token 裡只有 UserId；做法：取餘數／對照表＋多組連線字串，或交給資料庫代理層）；庫存分桶怎麼知道哪桶有票（不需 Gateway，選桶是 API 層的業務邏輯：隨機挑桶→扣失敗換下一桶、賣完標記只為省力不影響正確性、正確性靠每桶原子扣減；尾端問題與一筆訂單不跨桶）；為何不跨桶（教練修正先前「不行」的說法為「可以但代價高」：同一 DB 可用 Transaction 但兩個熱點列同時上鎖、有死結風險需固定順序；不同 DB 沒有共同 Transaction，部分失敗要補償，補償前當機會少賣、網路逾時不知是否扣成功；實務改用殘票集中一桶避開）；演唱會釋票是否因分桶（主要不是：多為逾時未付款回補（本專案 4.2／5.4 會做）、退票、保留票／公關票、舞台定案後開放視線區、取消黃牛訂單；分桶殘票系統會自動集中，不會等到「釋票」時才出現）
    - 自我檢查（非正式驗收）：第 2 題答對；第 1 題又是弱點 (c)：說「錯誤只發生在 Development」，沒講出「Production 只是不檢查，Captive 的 DbContext 仍被所有 Request 共用、會出錯」，正式驗收要再確認
  - [ ] `1.5` RESTful API、DTO 驗證（下單數量 1～4）、Swagger 與全局例外 Middleware
- **階段二：資料庫設計與 EF Core 操作**（`Stage2_Lesson` / `Stage2_Homework`）
  - [ ] `2.1` 關聯式資料表設計（一對多、多對多、PK/FK、Unique；活動／票區／訂單）
  - [ ] `2.2` EF Core CRUD、Migration、AsNoTracking() 與防 N+1
  - [ ] `2.3` Transaction 交易一致性、Index 索引與 EXPLAIN
  - [ ] `2.4` 併發控制與防超賣（Race Condition、條件式原子 UPDATE、樂觀鎖 `xmin`、`FOR UPDATE` 概念、`Task.WhenAll` 併發壓測）
- **階段三：登入授權與外部服務串接**（`Stage3_Lesson` / `Stage3_Homework`）
  - [ ] `3.1` 密碼雜湊、JWT（Access / Refresh Token）與角色權限
  - [ ] `3.2` CORS 白名單、基本 API 安全防護與 Rate Limiting 防刷
  - [ ] `3.3` IHttpClientFactory、Timeout 與基本重試（模擬金流 API）
- **階段四：快取、背景排程與容器啟動**（`Stage4_Lesson` / `Stage4_Homework`）
  - [ ] `4.1` Redis Cache-Aside、TTL、資料異動清除快取（＋ `INCR`/`DECR` 原子計數概念）
  - [ ] `4.2` BackgroundService 定時背景任務（逾時未付款自動釋票）
  - [ ] `4.3` Dockerfile 與 docker-compose.yml
- **階段五：實戰作品《演唱會搶票系統》**（1.2 後改選，原為《場地／設備預約審核系統》）（`Stage5_FinalProject`）
  - [ ] `5.1` 接收現成前端與 API 規格、建立核心表（Users／Events／TicketZones／Orders／OrderLogs）與複合索引
  - [ ] `5.2` 註冊登入與角色、活動／票區 CRUD（OOP 分層、分頁篩選、Redis 快取）
  - [ ] `5.3` 搶票下單：Transaction ＋ 原子扣庫存防超賣、每人限購、防重複下單、OrderLogs、併發壓測
  - [ ] `5.4` 模擬付款（HttpClient ＋ 重試）、BackgroundService 逾時釋票回補庫存、多型通知服務
  - [ ] `5.5` Rate Limiting、CORS、Docker Compose 全功能聯調與面試級 README.md

## 3. 學習筆記與教練備忘
- **已紮實掌握**：
  - `0.1`：`.NET SDK` vs `.NET Runtime`（含 Framework-dependent 部署觀念）、`global.json`、`.csproj` 結構、`bin/` & `obj/` 忽略原則、`using` 匯入機制與字串內插 `$"..."`。
  - `0.2`：`.sln` 總方案檔與 `.csproj` 專案檔關係、`dotnet new webapi --use-controllers`、`dotnet sln add / list / remove`、`dotnet build` vs `dotnet run --project`。
  - `0.3`：Docker Image / Container / Port 對應 / Volume 觀念、`docker run` 參數（`-d`、`--name`、`-e`、`-p 外:內`、`-v`、`--restart unless-stopped`）、`docker ps` / `logs` / `stop` / `start` / `rm` / `exec -it`、DBeaver 連線 PostgreSQL、`redis-cli` 的 `PING` / `SET` / `GET`、Swagger 與 REST Client `.http` 檔。
    - ⚠️ 盲點（已補考通過）：一開始把 `-p` 方向理解反了（以為是把本機 port 開放給 Docker），經 Vite proxy 類比與「外:內＝門牌:房間」釐清；後續遇到 port 設定時可順手再確認。
  - `0.4`：Web API 範本各檔案用途（`.csproj` / `Program.cs` / `launchSettings.json` / `appsettings*.json` / Controller / Model / `.http`）、`Program.cs` 以 `Build()` 分「註冊服務」與「組裝管線」、`ASPNETCORE_ENVIRONMENT` → `appsettings.{環境}.json` 疊加覆蓋、Log 等級門檻、Attribute ＝ Decorator、`[Route("[controller]")]`、建構式注入、JSON 自動 camelCase、`Random.Shared.Next` 上限不含。
    - ⚠️ 盲點（已補考通過）：(1) 作業出現兩個 Off-by-one 邊界 Bug（`> 30` 應為 `>= 30`、`Next(0, 100)` 應為 `Next(0, 101)`），已自行修正；(2) 驗收第一次未答到核心：誤以為 `--launch-profile` 名稱決定環境、以為上線要改 `launchSettings.json`。已釐清「真正決定環境的是 `ASPNETCORE_ENVIRONMENT`；`launchSettings.json` 只在本機 `dotnet run` 有效、不會被部署；沒設定時預設 Production」。`1.3` 講設定讀取時可再呼應一次。
  - `1.1`：Lambda `=>` 與 `List<T>`、位置式 `record`（唯讀、值相等、`with`、自動 `ToString()`）、Nullable（`?`、`?.`、`??`、不濫用 `!`、Guard Clause 先擋 null）、LINQ（`Where/Select/OrderBy/FirstOrDefault/Count/Sum/Any/ToList`，延遲執行 ＝ RxJS cold Observable）、`async Task<T>`、`Async` 命名、`Task.WhenAll` ＝ `Promise.all`、路由參數 `{id}` vs 查詢參數、參數預設值。
    - ⚠️ 盲點（已修正）：(1) 一開始把「可省略的篩選條件」寫成路由參數（`available/{category}`），且 `[HttpGet("/summary")]` 開頭多了 `/` 變成絕對路由；(2) `&&` 優先於 `||` 的 Bug 改了兩次才對（第一次括號加在本來就先算的 `&&` 段），已用「① 可選條件 `||` 包一組，② 必要條件用 `&&` 接在外面」釐清；(3) 測試資料一開始沒涵蓋庫存 0 的分支；(4) 區域變數曾用 PascalCase。驗收題對延遲執行的「為什麼」說明較簡略，2.2 EF Core 講 `ToList()` 觸發 SQL 時再呼應一次。
  - `1.2`：class 成員（欄位 `_camelCase` private、屬性 `{ get; private set; }`、`=>` 唯讀屬性＝getter 簡寫）、`public`/`protected`/`private`（`abstract` 管誰實作、存取修飾詞管誰能讀）、interface（`I` 開頭、`:` 實作、可多個）vs abstract class（共用邏輯、`abstract`/`override`、單一繼承）、多型、`decimal` 金額＋`m` 後綴、SRP（Controller 只收參數回結果）、DIP（依賴介面＋建構式注入＋`AddScoped<介面, 實作>()` 對照表）、一檔一類別與 OCP、namespace ＝ 專案名稱＋資料夾。延伸預告：注入 `IEnumerable<T>` 拿到多個實作，再用 `FirstOrDefault` 依 `Channel` 挑選（5.4 正式用）。
    - ⚠️ 盲點（已修正／補考通過）：(1) 作業日租金三筆對錯設備、`Category` 大小寫不符規格，只看「數字有出現」，沒有逐筆對照；(2) `int` 參數在方法內改值不影響呼叫端，造成「0 天卻收 1 天錢」的訊息不一致；(3) namespace 開頭用 `Stage1` 而非專案名稱，搬檔後 `Program.cs` 的 `using` 沒跟著改導致編譯失敗，交作業前也沒重啟舊程式；(4) 驗收第一次說不清「建構式要的是具體類別時，DI 對照表查不到這個 key 所以爆掉」，經 Angular `NullInjectorError` 類比後補考通過。1.4 講 DI 時可再呼應「容器只認註冊的 key」。
  - `1.3`（2026-12-08 通過）：已教 `Program.cs` 四段流程、設定來源覆蓋順序（逐 key 合併）、`IConfiguration[]` / `GetValue<T>` / Options Pattern（`const SectionName`、`{ get; set; }`、`Configure<T>(GetSection())`、`IOptions<T>.Value`）、環境變數 `__`、`--no-launch-profile` 預設 Production、User Secrets 概念、`DateTime.AddMinutes/AddHours` 與 `{時間:yyyy-MM-dd HH:mm}`。Lesson 範例：`Options/BookingOptions.cs`、`ConfigDemoController`、`BookingService` 讀上限。
    - 作業：`Stage1_Homework` 的 `TicketingOptions` ＋ `ITicketOrderService`／`TicketOrderService` ＋ `TicketingController`（驗收表 9 列）。學員 Q&A 已寫入 NOTES。另教了 VS Code Solution Explorer 新增檔案自動帶 namespace、`Ctrl + .` 修 namespace、`F2` 重新命名符號。
    - ✅ 進步：邊界判斷 `quantity < 1 || quantity > 上限` 一次寫對，上限從設定讀、沒寫死（弱點 (a) 本節有改善）。
    - ⚠️ 盲點（已修正／補問通過）：(1) 第 9 列測完沒把 `Configure` 改回來，第一次只回報第 9 列、沒附 1～8 列結果（弱點 (b)）；(2) 介面取名 `ITicketingOptions`（像設定類別）、namespace 寫成 `Options`，第一次修正只改了檔名和 namespace、型別名稱沒改；(3) 區域變數 PascalCase 又出現（1.1 盲點）；(4) 驗收第 1 題結論對，但原因只說「環境變數優先」，沒說明為何不是 3、Development 的 1 為何沒讀，補問後答出完整順序（弱點 (c)）；(5) 一度把「漏 Configure 拿到預設值」說成保護機制，已釐清是「不報錯的陷阱」。1.4 講 DI 時可對照「漏 AddScoped 會報錯／漏 Configure 不報錯」。
- **教練教學備忘**：
  1. 學員偏好「先完整教透語法與範例，再出作業」，**嚴禁**在作業或提示中偷渡教材尚未講解的語法或 API。
  2. **先介紹在做什麼，再給指令**：給任何 CLI 指令或程式碼前，先拆解說明目的與每個參數的意義，不一口氣丟一大串指令叫學員直接複製貼上。
  3. **過關後先暫停不自動開下一節**：通過每節最後測驗後，只宣告過關、總結重點與同步進度，**不直接輸出下一節內容**，等學員說「進行下一節」或類似關鍵字才開始下一節。
  4. **每節完成自動寫入 `NOTES.md` 並推上 GitHub**：整理本節核心重點與學員該節所有提問 Q&A，統一記錄在根目錄 `NOTES.md` 方便日後複習。
  5. **API 測試一律用 Swagger，不要求寫 `.http`**（1.2 時學員明確表示之後都不想寫）：作業需求與驗收條件改成「用 Swagger 實際打過並逐筆對照結果」；範例也不再附 `.http` 請求，改列 Swagger 要填的參數與預期結果。
  6. **作業規格要寫完整、集中在同一處**（1.4 教訓：API 表只寫「回傳結果」，回傳 DTO 的要求散在別段，學員照表實作卻被說沒照規格）：每支 API 的參數、行為、**回傳型別與欄位內容**都寫在同一張需求表；Code Review 指出「不符規格」前，先確認規格本身是否寫清楚。
  7. **跨節學習盤點（每 3 小節一次，第 1 次：1.2 後，共 6 節）**：(a) 邊界條件（0.4 off-by-one、1.1 庫存 0 分支、1.2 天數 0），出作業時驗收條件要明列邊界案例，並提醒學員自己檢查 0／負數／null／剛好等於；(b) 交作業前沒有逐筆對照規格、沒有 build＋重啟驗證；(c) 驗收題常只給結論不說原因，要求用「結論＋原因」作答，為面試表達做準備。優勢：觀念理解快、會主動追問延伸問題（如 runtime 選擇實作）、架構第一版通常就對。
     - 待加強：同上 (a)(b)(c)。已改善：（第 1 次盤點，尚無）。1.3 中途觀察：(a) 有改善；(b)(c) 仍出現。
     - **下一次盤點：1.5 過關後（第 9 節）**，屆時檢查 (a)(b)(c) 是否改善。
