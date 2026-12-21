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
  - [x] `1.4` DI 三種生命週期（Scoped / Transient / Singleton）與陷阱（Singleton 共用狀態的併發問題）（已通過驗收 ✅）
  - [x] `1.5` RESTful API、DTO 驗證（下單數量 1～4）、Swagger 與全局例外 Middleware（已通過驗收 ✅）
- **階段二：資料庫設計與 EF Core 操作**（`Stage2_Lesson` / `Stage2_Homework`）
  - [x] `2.1` 關聯式資料表設計（一對多、多對多、PK/FK、Unique；活動／票區／訂單）（已通過驗收 ✅，2026-12-14；Lesson 範例 2026-12-15 完成；作業 2026-12-16 完成，驗收表 16 列全數通過）
  - [ ] `2.2` EF Core CRUD、Migration、AsNoTracking() 與防 N+1（🔄 目前進行中，2026-12-17 開始講解；進度見教練備忘 `2.2`）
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
  - `1.4`（2026-12-10 通過）：已教 Singleton／Scoped／Transient（≈ `providedIn: 'root'`／元件 `providers`／每次新建）、Request 內共用（Controller 與 Service 拿同一個 DbContext）、Race Condition（讀取→判斷→寫回非原子、結果取決於執行順序；前端對照搜尋框舊請求晚回蓋掉新結果、`switchMap`）、原子操作（不可插隊＋全有或全無）、`lock` 只在單一程式有效、Captive Dependency（Development 啟動時報錯，Production 不檢查但問題仍在）、DbContext 入門概念（讀取＋Change Tracking＋`SaveChanges`，為何 Scoped）。Lesson 範例：`LifetimeDemoController`、`CaptiveDemoController`、`InMemoryTicketStock`。
    - 作業：`Stage1_Homework` 的 `IZoneStockService`／`ZoneStockService`（unsafe／lock 版，每人買多張）＋ `TicketRaceResultDto`（`SoldTickets` 計算屬性）＋ `TicketRaceController`（unsafe／safe／stock）。驗收表 7 列通過；unsafe 實測出現 Lost Update（賣 60 張、庫存只少 58）。Q&A 已寫入 NOTES。
    - ✅ 進步：邊界 `quantity <= _remaining` 一次寫對（弱點 (a) 連續兩節改善）；自己用具名參數建 record、把 `SoldTickets` 做成計算屬性；驗收第 2 題（3 台 Server 各自 lock → 300 張）一次答出完整原因。
    - ⚠️ 盲點（已修正／補考通過）：(1) **DI key 對不上又出現**（註冊 `AddSingleton<ZoneStockService>()`、Controller 要 `IZoneStockService` → 500），與 1.2 驗收同一個觀念；(2) 第一版沒實際打 API 就交（build 會過但執行 500）、修改後沒存檔、程式沒停掉導致 build 失敗（弱點 (b)）；(3) 書面題與驗收題第 1 題第一次只給結論（「會有很多問題」），追問後才講出機制（弱點 (c)）；(4) `OnlineUserCounter` 選 Singleton 正確，但沒提到 +1／-1 要防 Race Condition。
    - 教練自省：C 的 API 表只寫「回傳結果」，回傳 DTO 的要求散在別段，卻在 review 說學員沒照規格，已道歉並寫入備忘 6；書面題用了尚未教的 DbContext（已補講入門概念）。學員對「需要自己回頭翻找」較反感，要回答的題目、要補的項目請直接重貼。
  - `1.5`（2026-12-12 通過，課程與驗收先完成、作業同日稍後完成）：已教 RESTful 命名與冪等性、狀態碼（401 vs 403、409）、Request／Response DTO 分開（Over-posting）、Data Annotations 與 `init`、`int` 沒送變 0 → `int?` ＋ `[Required]`、`[ApiController]` 自動 400／參數來源／ProblemDetails、`ActionResult<T>`／`CreatedAtAction`／`nameof`／`{id:int}`、`try/catch` 依型別、自訂 `BusinessException`（`: base`）、Middleware 洋蔥模型與慣例（`InvokeAsync`、建構式只固定 `RequestDelegate`、只能注入 Singleton）、`IMiddleware`、`ProblemDetails.Extensions` 與 `ErrorCode`、`InnerException`、結構化 Log。Lesson 範例：`ReservationsController`、`ReservationService`、`BusinessException`、`GlobalExceptionMiddleware`（學員已建立檔案，`IReservationService.cs` 放在 `Models/`，應移到 `Services/`）。
    - ✅ 進步：主動追問框架運作機制（`InvokeAsync` 為何固定、建構式哪些固定、`Exception` 有哪些屬性、實務怎麼包例外），能自己歸納出「Service 丟自訂例外 → Middleware 統一轉格式」的流程。
    - ⚠️ 盲點（已補考通過）：(1) 以為 500 是「Controller 丟 `InvalidOperationException`」，已釐清 500 多半是 .NET／套件自己丟的，分類看原因不看哪一層；(2) 驗收第 1 題補考狀態碼答對，但把「誰接住例外」說成 RequestCheck（它其實沒有 try/catch），補講洋蔥模型與「catch 只接得到 try 裡面呼叫的東西」後通過；(3) 第 2 題知道 `int` 沒送會變 0，但不記得要改 `int?`，補講後通過（弱點 (a)：觀念懂，落實到型別還不穩）。
    - 教練自省：(1) 講義與驗收第 1 題誤把 `MapControllers()` 當成管線中的 Middleware，宣稱例外 Middleware 放在它之後會接不到；實測（.NET 8 `WebApplication`）執行 Controller 的步驟會自動加在管線最後，所以仍接得到。已向學員更正並換題（微練習 1 也是錯的）；(2) 換題時只用文字描述 `RequestCheckMiddleware`，沒給程式碼，學員無從判斷它有沒有 try/catch，已道歉並補上程式碼重考。已寫入備忘 8。
    - 作業：`Stage1_Homework` 的演唱會訂單 API（`OrdersController`／`ZonesController`、`IOrderService`／`OrderService`（Singleton＋lock，A=10／B=3／C=0）、`CreateOrderRequest`（`int? Quantity`）、`OrderDto`／`ZoneDto`／`Zone`、`BusinessException`（StatusCode＋ErrorCode）、`GlobalExceptionMiddleware`（ProblemDetails＋`Extensions["errorCode"]`）），驗收表 19 列第 4 輪全數通過。教練預先建好檔案骨架（備忘 9 第一次執行）。
    - ✅ 作業進步：`int?`＋`[Required]` 一次寫對（第 7 列正確區分「必填」與「範圍」）；DI 註冊型別正確（弱點 (d) 改善）；能依 review 逐項修正（重複判斷改成 Email＋票區、errorCode 只在有值時加入、複本移到 lock 內）。
    - ⚠️ 作業盲點（已修正）：(1) **Controller `[Route]` 與方法路由疊加**，第 1 輪 `api/orders/orders`、第 3 輪 `api/zones/zones`，同一個錯出現兩次；(2) 下單沒扣庫存 → 超賣，修正時又誤刪 `_orders.Add`、扣減寫成 `Remaining -= (Remaining - Quantity)`（改 A 修出 B，沒有回歸測試）；(3) 以為 C# `string?` 參數就是選填，已釐清 `?` 只代表可為 null，選填要 `= 預設值`（≈ TS `?`）；(4) `First`／`FirstOrDefault` 差異（找不到丟例外 vs 回預設值）、以及何時讓它丟例外；(5) 整份作業 3 輪都沒附實測結果（弱點 (b)）。
  - `2.1`（2026-12-14 通過，僅課程與概念驗收；Lesson 範例與作業延後）：已教欄位型別（C# ↔ PostgreSQL，金額用 `numeric(10,2)`）、PK、FK（放在「多」的那邊、子表存父的 id）、一對多／一對一／多對多（關聯表，`orders` 是長成實體的關聯表）、ON DELETE（預設拒絕、`CASCADE`、軟刪除）、`NOT NULL`／`UNIQUE`／`CHECK`／`DEFAULT`、DB 是最後防線（註冊 Email 的 Race Condition → `UNIQUE`）、會變動的商業規則不寫死在 `CHECK`、正規化（更新／新增／刪除異常）與價格快照、FK 不會自動建索引（2.3 補）。尚未實作，Q&A 已寫入 NOTES。
    - ✅ 進步：能自己舉出新增異常與更新異常，並用 FK 拆表（三個 FK 第一次就放在「多」的那邊）；補考時分得清 `CHECK`（只看自己那列）與 `UNIQUE`（比對全表）；`400`／`409`／`500` 的區分講得清楚。
    - ⚠️ 盲點（已補考通過）：(1) 第 1 題 (c) 答「不用／即時從票區查」前後矛盾（結論對、選項選反），補考答 7600＋歷史事實＋存在 `orders`；(2) 第 2 題 (b) 答 `CHECK`（應為 `UNIQUE`），補通「`CHECK` 只看自己那列」後通過；(3) **弱點 (c) 再現**：驗收時沒講結果與原因，補考 2(a) 明問「為什麼不能互換」仍只給結論，追問一次才答出；(4) 設計題 `orders` 多放 `eventId`（可從票區推得，有不一致風險），已說明是取捨；(5) 一開始把「子的 id」與「存在子身上的父的 id」搞混，已釐清。
    - 教練自省：講義中 PostgreSQL 的錯誤訊息格式憑文件寫成，當天 Docker Desktop 沒開所以沒實測，已標為「示意」；Lesson 實作時以實際輸出為準（備忘 8）。
    - Lesson（2026-12-15，DBeaver 手動建 `rooms`／`members`／`bookings`／`equipments`／`room_equipments`，最後 `DROP` 清理）：親手觸發 `UNIQUE`／`CHECK`／`NOT NULL`／`GENERATED ALWAYS`／FK（孤兒與刪父）／複合 PK／`ON DELETE CASCADE`；學了 `INSERT`／`SELECT *`／`DELETE ... WHERE`／`JOIN`／`DROP TABLE`、序列不倒退（id 跳號）、DROP 要先子後父。表都已清掉。
    - ✅ Lesson 進步：預測題多數猜對（FK 擋 `room_id=2`、`DROP` 順序、CASCADE），4-3 與 5-3 原因說得完整；後段開始貼完整錯誤訊息（含約束名稱）。
    - ⚠️ Lesson 盲點：(1) 弱點 (b) 持續：2-2、4-1、4-2 都只說規則、沒貼錯誤訊息與約束名稱，是教練唯讀查資料庫才確認有跑；(2) 步驟 3 的 `status` 題學員讀成「`SELECT` 有沒有選該欄位」，實為題目沒寫明哪一句，教練已道歉重出；(3) 5-2 沒回答 `B201` 的 id 猜測。
    - 教練自省：(1) 一開始只說「按 `Ctrl + Enter`」，沒介紹 DBeaver 介面各區與結果面板，學員反映後才補「介面地圖」；之後介紹新工具要先導覽畫面再給操作。(2) 步驟 3 的題目沒寫明「哪一句、看哪個畫面」，已寫入備忘 11。
    - 作業（2026-12-15 出題、12-16 通過）：`Stage2/Stage2_Homework/sql/2.1_schema.sql`（教練建好骨架，學員自己寫 5 張表 `users`／`events`／`ticket_zones`／`orders`／`order_logs`）＋ `2.1_verify.sql`（教練提供的種子資料與驗收語句，驗收表 16 列）＋ 兩題書面題。教練已用參考解答在臨時表實測驗收腳本。
    - ✅ 作業進步：FK、`UNIQUE (event_id, name)`、`CHECK`、`DEFAULT` 寫法大多一次寫對；review 後 7 處不符規格都已修好；書面題第 1 題最後歸納出「預設拒絕刪除，`CASCADE` 用在多對多對照表」；第 2 題最後用自己的話講出「兩個 `event_id` 都存在但互相矛盾，FK 檢查不出來」。
    - ⚠️ 作業盲點（已修正）：(1) **邊界錯誤再現（弱點 a）**：`CHECK (total_qty > remaining_qty)` 少等號、`quantity >= 0` 該是 `> 0`；(2) **沒對照規格（弱點 b）**：`events.role` 複製 `users` 後沒改成 `is_active`、`venue` 寫成 100、`create_at` 少 `d`、`created_at` 用 `timestamp`／拼成 `timestampz`；驗收腳本抓不到欄位名與型別，只能靠逐行對照；(3) 弱點 (b) 持續：沒貼驗收結果（教練在臨時表代跑）、DBeaver 改好但檔案沒同步（以檔案為準）；(4) 書面題第 1 題第一次把 `CASCADE` 方向搞反（「影響 `orders` 其他關聯」），第 2 題把 FK 的好處（防孤兒）當成不放 `event_id` 的好處，教練補講後答對；(5) 依賴 DBeaver 補全選到 `timestamp`，補全不會對照規格。
  - `2.2`（🔄 進行中，2026-12-17 第一次上課，尚未過關）：
    - **已完成**：2.1 舊的 5 張作業表已 `DROP`（SQL 仍在 `Stage2_Homework/sql/2.1_schema.sql`）；ORM／Entity／`DbSet`／`DbContext`／Migration 觀念（`add` 只產檔、`database update` 才改資料庫）；Scoped 防的是「不同資料互相牽連」、防不了「同一列的 Lost Update」（留給 2.4）；裝 `dotnet-ef 8.0.34` 與 Npgsql／Design 套件（教練代裝）；`Stage2_Lesson` 已有 `Entities/Event.cs`、`TicketZone.cs`、`Data/AppDbContext.cs`（含 Fluent API：`HasPrecision(10,2)`、`OnDelete(Restrict)`）、連線字串（`appsettings.Development.json`）、`AddDbContext`、`Migrations/..._InitialCreate`，且已 `database update`。
    - **資料庫現況**：`bootcamp_db` 的 `public` 有 `Events`、`TicketZones`、`__EFMigrationsHistory`（EF 慣例大駝峰命名，無資料）。
    - **2026-12-21 第二次上課已完成**：CRUD（`Add`／`SaveChangesAsync`／`FindAsync`／`Remove`，Id 由 DB 產生並回填、序列不倒退）、Change Tracking（改屬性＋`SaveChanges` 才 `UPDATE`、漏寫 `SaveChanges` 是安靜的失敗）、`Where`／`OrderBy` 組 `IQueryable` 延遲執行、`AsNoTracking()`（只讀才加；`FindAsync` 不能接它）、`AnyAsync` vs `FindAsync` vs `FirstOrDefaultAsync`（差在回傳什麼、是否追蹤）、終端機看 EF SQL（`Microsoft.EntityFrameworkCore.Database.Command`）。Lesson 範例：`EventsController`（Create／GetAll 含篩選／GetById／Update／Delete／CreateZone）、`Dtos/`。DB 現況：`Events` 剩 Id 2、3，`TicketZones` 3 筆。
    - **進行中（3-14 N+1）**：已出 `with-zones-n1` 與 `with-zones-include` 兩個端點（學員需自己建 `ZoneDto`、`EventWithZonesDto` 與兩個方法）與預測題（2 個活動：壞版本幾條 SQL、好版本幾條、100 場時差異），**學員尚未回報實測與預測**。下次先請學員回報，再講 `Include` 的 JOIN、導覽屬性不自動載入（空 List 不報錯）、`Select` 投影替代方案。
    - **還沒教**：統一命名風格（蛇形）、`Include` 實測驗證、作業、驗收題。作業需求要寫明驗收條件。
    - **待確認**：`GetById` 學員說已改成 `AsNoTracking().FirstOrDefaultAsync`，但檔案仍是 `FindAsync`（可能沒存檔），下次開頭先確認。
    - ✅ 本次觀察：主動挑戰教材（指出「先改再驗證」的例子不合理、追問 `HasForeignKey` 與慣例重複、追問型別推論）；這次有貼 build／Migration／`database update` 的實測輸出，弱點 (b) 有改善。
    - ⚠️ 本次盲點：(1) 弱點 (b) 再現：`Program.cs` 改了沒存檔就說錯誤（編輯器沒重新載入套件資訊，教練用 Git 狀態查出）；(2) 弱點 (c)：回答 Scoped 題第一次只給結論，補問後才說出情境與原因；(3) 一度以為 Scoped 能讓「兩人改同一份資料」不出錯，已釐清是兩層不同問題。
    - ⚠️ 第二次上課盲點：(1) 預測題「漏寫 `SaveChanges` 時 `PUT` 回應是新是舊」答成舊的（實為新，因回應讀記憶體物件），補考「另一個 GET」答對（Scoped、各有 `DbContext`）；(2) 弱點 (c) 仍在，預測題原因簡略；(3) 學員表示**不想逐項貼實測結果**，改由教練唯讀查 DB 與程式碼核對（備忘 12）；(4) 對 `AnyAsync`／`FindAsync` 差異與「是否追蹤」連問數次才通，已改用「回傳什麼」重講。
    - 教練自省（第二次上課）：說 `Contains` 翻成 `LIKE` 沒有實測，已更正為「看終端機」；`AnyAsync` 第一輪講太繞，應直接講「差在回傳什麼」。
    - 教練自省：(1) 例子「A 先改屬性再驗證」不合理，已道歉改成「多步驟中途 `SaveChanges` 失敗」；(2) 講 Scoped 時沒先分清「記憶體層」與「資料庫層」兩種 Race Condition，造成學員連問三次；之後講 Scoped 先畫出這兩層。學員偏好：**安裝工具／套件請教練直接代裝**，但要先講清楚在裝什麼。
- **教練教學備忘**：
  1. 學員偏好「先完整教透語法與範例，再出作業」，**嚴禁**在作業或提示中偷渡教材尚未講解的語法或 API。
  2. **先介紹在做什麼，再給指令**：給任何 CLI 指令或程式碼前，先拆解說明目的與每個參數的意義，不一口氣丟一大串指令叫學員直接複製貼上。
  3. **過關後先暫停不自動開下一節**：通過每節最後測驗後，只宣告過關、總結重點與同步進度，**不直接輸出下一節內容**，等學員說「進行下一節」或類似關鍵字才開始下一節。
  4. **每節完成自動寫入 `NOTES.md` 並推上 GitHub**：整理本節核心重點與學員該節所有提問 Q&A，統一記錄在根目錄 `NOTES.md` 方便日後複習。
  5. **API 測試一律用 Swagger，不要求寫 `.http`**（1.2 時學員明確表示之後都不想寫）：作業需求與驗收條件改成「用 Swagger 實際打過並逐筆對照結果」；範例也不再附 `.http` 請求，改列 Swagger 要填的參數與預期結果。
  6. **作業規格要寫完整、集中在同一處**（1.4 教訓：API 表只寫「回傳結果」，回傳 DTO 的要求散在別段，學員照表實作卻被說沒照規格）：每支 API 的參數、行為、**回傳型別與欄位內容**都寫在同一張需求表；Code Review 指出「不符規格」前，先確認規格本身是否寫清楚。
  7. **跨節學習盤點（每 3 小節一次，第 1 次：1.2 後，共 6 節）**：(a) 邊界條件（0.4 off-by-one、1.1 庫存 0 分支、1.2 天數 0），出作業時驗收條件要明列邊界案例，並提醒學員自己檢查 0／負數／null／剛好等於；(b) 交作業前沒有逐筆對照規格、沒有 build＋重啟驗證；(c) 驗收題常只給結論不說原因，要求用「結論＋原因」作答，為面試表達做準備。優勢：觀念理解快、會主動追問延伸問題（如 runtime 選擇實作）、架構第一版通常就對。
     - 待加強：同上 (a)(b)(c)。已改善：（第 1 次盤點，尚無）。1.3 中途觀察：(a) 有改善；(b)(c) 仍出現。1.4 中途觀察：(a) 再次改善；(b)(c) 仍出現；另新增 (d) DI 註冊的 key 與注入型別不一致（1.2、1.4 都出現），1.5 作業驗收條件要求「先實際打過每支 API 再交」。
     - **第 2 次盤點（1.5 過關後，第 9 節，2026-12-12）**：
       - 做得好：會主動追問「框架怎麼知道／實務怎麼做」（1.5 連續追問 Middleware 慣例、例外設計），能把零散觀念串成流程；作業的邊界判斷在 1.3、1.4 連續寫對。
       - (a) 邊界條件：**部分改善**。程式中的範圍判斷已穩定寫對；但「沒送 vs 送 0」這類型別層級的邊界（1.5 `int?`）還要提示才想得到。
       - (b) 交作業前逐筆對照＋build＋重啟驗證：**仍待加強**。1.5 作業 review 了 3 輪，每次都沒附實測結果，都是教練自己跑驗收表才發現問題（路由疊加 `api/zones/zones`、沒扣庫存導致超賣、修改時誤刪 `Add`、扣減公式寫錯）；其中多數打第 1～4 列就會看到。加強方式：每次修改後要**整張驗收表重跑**（回歸測試），交作業時必附每列結果，沒附就先請學員補再 review。
       - (c) 只給結論不說原因：**仍待加強**。1.5 驗收結論多半對，但原因常是錯的或缺漏（例如說錯誰接住例外），要追問才補齊。
       - (d) DI key 與注入型別不一致：**已改善**。1.5 作業 `AddSingleton<IOrderService, OrderService>()` 一次寫對，Middleware 位置也正確。
       - 加強方式：2.1 起作業驗收條件明列 0／null／沒送 的案例，並要求附 Swagger 實測結果（a、b）；驗收題作答格式固定為「結論／原因／流程（誰做了什麼）」，原因缺漏直接追問（c）；有 DI 註冊的作業，Code Review 第一項先核對 `Add*<介面, 實作>`（d）。若學員之後真的要跳過作業，至少在驗收題放一題實作細節題，避免 (b)(d) 長期無法觀察。
     - **2.1 中途觀察（2026-12-14）**：(a) 設計題的邊界／關係判斷良好，FK 方向一次寫對；(c) **仍出現**（驗收漏講結果與原因、補考 2(a) 明問原因仍只給結論，追問才答出），之後驗收題要把「請說明原因」寫成獨立一小題；(b)(d) 待 Lesson／作業時觀察。**作業後補記**：(a) 邊界錯誤在 `CHECK` 的 `>`／`>=` 再現，修正後驗收的邊界列全過；(b) **仍待加強**（欄位名與型別沒對照規格、沒貼驗收結果、改 DBeaver 沒同步檔案）；(d) 本節沒有 DI 註冊，不適用。
     - **下一次盤點：2.3 過關後（第 12 節）**，屆時檢查 (a)(b)(c)(d) 是否改善。
  8. **驗收題需要的程式碼要完整附在題目內、題目前提要先驗證**（1.5 教訓）：題目用到的自訂類別（例如 Middleware）要附完整程式碼，不能只用文字描述行為；涉及框架執行順序等不確定的行為，出題前先用 scratchpad 小專案實測。
  9. **作業檔案骨架由教練先建好**（1.5 學員要求：做作業時花太多時間建檔）：出作業時，教練先在 `StageX_Homework` 建好資料夾與檔案（namespace、類別／介面／record 宣告、using、Controller 的 `[ApiController]`／`[Route]`，內容只留 TODO 註解指向規格），並先 build 確認通過；**邏輯、屬性、方法簽章與 `Program.cs` 的 DI 註冊仍由學員自己寫**（用來觀察弱點 (d)）。另外，學員說「今天不想做作業」是**延後**，不是跳過；要確認意思再寫進進度。
  10. **2.1 全部完成**（2026-12-14 先上課與概念驗收，12-15 補 Lesson，12-16 作業通過）。下一節 2.2 需要 Docker Desktop 啟動、`bootcamp-postgres` 在跑；`bootcamp_db` 的 `public` 目前有作業建的 5 張表（`users`／`events`／`ticket_zones`／`orders`／`order_logs`，無資料），2.2 用 EF Core Migration 前要先決定怎麼處理（刪掉或改用新 schema）。學員在 2.1 作業時多次沒貼實測結果，2.2 起請在作業需求明寫「沒貼結果不 review」。
  12. **實測結果由教練優先自己核對**（2026-12-21，學員明說不想逐項貼）：能從 DB（`docker exec bootcamp-postgres psql ...` 唯讀 SELECT）與程式碼推得的，教練直接查；查不出的（狀態碼、終端機 SQL）只請學員貼最關鍵的一條。結果與預期不符時才請學員貼。預測題照常要學員先答。
  11. **題目要寫明「哪一句 SQL／程式、看哪個畫面」，並介紹新工具的介面**（2.1 Lesson 教訓）：問「沒填 `status` 結果是什麼」沒說是 `INSERT` 還是 `SELECT`，學員合理地讀成另一個意思；介紹 DBeaver 時沒先導覽畫面各區就叫學員按快捷鍵。出題時指明語句與要看的結果；第一次使用某個工具時先給畫面導覽。
