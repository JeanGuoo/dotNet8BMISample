# dotNet8BMISample

## ASP.NET Core 8 Razor Page BMI Sample with Unit Tests

本專案為 ASP.NET Core 8 BMI 計算範例，包含：
1. 可重用的 BMI 計算類別庫
2. Razor Pages Web 前端
3. MSTest 單元測試

此 Repo 可用於教學、DevOps 練習、測試設計與 CI 驗證示範。

## 專案價值（專案概述）

### 專案目標
1. 讓使用者輸入身高（cm）與體重（kg），快速得到 BMI 值。
2. 將商業邏輯與 UI 分離，提升可測試性與可維護性。
3. 透過單元測試確保計算正確與防呆機制有效。

### 技術重點
1. .NET 8 / C#
2. ASP.NET Core Razor Pages
3. MSTest

## 資料夾與檔案說明

| 路徑 | 類型 | 說明 |
|---|---|---|
| dotNet8BMISample.sln | Solution | 專案解決方案入口，包含所有子專案。 |
| HealthMgr/ | Class Library | 商業邏輯層，集中 BMI 計算規則。 |
| HealthMgr/BmiCalculator.cs | 核心程式 | BMI 計算與輸入防呆（例外拋出）實作。 |
| HealthMgrTests/ | Test Project | `HealthMgr` 的單元測試專案。 |
| HealthMgrTests/BmiCalculatorTests.cs | 測試程式 | 驗證計算正確、參數防呆與例外行為。 |
| WebBMI/ | Web App | Razor Pages 網站，提供使用者操作介面。 |
| WebBMI/Pages/Index.cshtml | UI 頁面 | BMI 輸入與結果顯示頁。 |
| WebBMI/Pages/Index.cshtml.cs | PageModel | 接收輸入並呼叫 `BmiCalculator`。 |
| TestCase/ | 文件 | 測試情境與提示文件。 |
| TestCase/TestCases.md | 文件 | 手動/設計測試案例說明。 |
| TestCase/prompt.md | 文件 | 測試相關提示內容。 |

## 使用手冊

### 環境需求
1. .NET SDK 8.x
2. Visual Studio 2022 或 VS Code（建議安裝 C# 擴充）

### 還原與建置

```bash
dotnet restore
dotnet build
```

### 執行網站（WebBMI）

```bash
cd WebBMI
dotnet run
```

啟動後依終端機輸出開啟網址（例如 `https://localhost:xxxx`）。

### 執行單元測試

```bash
dotnet test
```

## Coding Style

### C# 程式風格
1. 類別與方法使用 PascalCase，例如 `BmiCalculator`、`Calculate`。
2. 區域變數使用 camelCase，例如 `heightInMeter`。
3. 公開 API 要有明確防呆規則，錯誤輸入使用例外表達。
4. 方法保持單一責任，計算邏輯集中在 `HealthMgr`，UI 只負責輸入輸出。

### 測試風格
1. 測試命名採 `Method_Condition_ExpectedResult`。
2. 單一測試只驗證一個主要行為。
3. 正常流程與異常流程（Exception path）都要覆蓋。

## 主要商業邏輯說明

### BMI 定義
BMI 公式：

$$
BMI = \frac{體重(kg)}{(身高(m))^2}
$$

### 程式邏輯
1. `Weight` 單位為公斤（kg），`Height` 單位為公分（cm）。
2. 計算時將公分轉為公尺：`height / 100f`。
3. 若 `weight <= 0`，拋出 `ArgumentOutOfRangeException`（參數 `weight`）。
4. 若 `height <= 0`，拋出 `ArgumentOutOfRangeException`（參數 `height`）。

## 單元測試說明

`HealthMgrTests/BmiCalculatorTests.cs` 目前重點驗證：
1. 正常輸入計算結果正確（例如 70kg / 170cm 約為 24.22）。
2. 參數版方法 `Calculate(weight, height)` 計算正確。
3. 不合法體重會拋 `ArgumentOutOfRangeException`，且 `ParamName` 為 `weight`。
4. 不合法身高會拋 `ArgumentOutOfRangeException`，且 `ParamName` 為 `height`。

建議後續可補測：
1. 極端值（非常高/低身高體重）
2. 小數精度與四捨五入顯示規則
3. Web 層輸入驗證（Model validation）

## 專案流程圖（Mermaid）

```mermaid
flowchart TD
	A[使用者開啟 WebBMI 首頁] --> B[輸入身高與體重]
	B --> C[提交表單 OnPostCalculate]
	C --> D[建立 BmiCalculator]
	D --> E["呼叫 Calculate(weight, height)"]
	E --> F{參數是否合法?}
	F -->|否| G[拋出 ArgumentOutOfRangeException]
	F -->|是| H[轉換身高 cm -> m]
	H --> I[套用 BMI 公式]
	I --> J[回傳 BMI 結果]
	J --> K[頁面顯示 BMI]
```

## 更新紀錄

1. 2025-10-06：新增 `.vscode/mcp.json`（Chrome DevTools）。
2. 2025-10-06：新增 `TestCase/` 測試文件資料夾。
3. 2025-10-06：新增 `TestCase/prompt.md`。
4. 2025-10-06：新增 `TestCase/TestCases.md`。

<img src="https://i.imgur.com/stw1vPF.png" />
