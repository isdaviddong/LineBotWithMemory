# LineBotWithMemory

## 專案簡介
本專案是一個結合 LINE Bot 與 OpenAI API 的 ASP.NET Core Web API 範例，具備記憶歷史訊息的能力。用戶可與 LINE Bot 對話，訊息會傳遞給 OpenAI API 進行回應，並將對話歷史暫存於記憶體中，提升多輪對話體驗。

## 主要功能
- LINE Bot Webhook 介接
- 與 OpenAI GPT-4o 進行多輪對話
- 使用記憶體快取暫存每位用戶的對話歷史
- 支援訊息歷史自動修剪與過期
- 例外錯誤自動推播給管理員

## 專案結構
- `Program.cs`：ASP.NET Core 應用程式進入點，註冊服務與啟動 Web API。
- `Controllers/LineBotChatGPTWebHookController.cs`：LINE Bot Webhook 控制器，處理來自 LINE 的訊息並串接 ChatGPT。
- `Controllers/ChatHistoryMemoryStore.cs`：用戶對話歷史的記憶體快取實作。
- `Controllers/ChatCompletion.cs`：呼叫 OpenAI GPT 並取得回應。
- `appsettings.json`、`appsettings.Development.json`：應用程式設定檔。
- `LineBotWithMemory.csproj`：專案檔，包含必要 NuGet 套件。

## 快速開始

1. **安裝相依套件**
	- `LineBotSDK`
		- `Microsoft.SemanticKernel` (Semantic Kernel)

2. **設定 LINE 與 OpenAI 參數**
	- 在 `LineBotChatGPTWebHookController.cs` 內填入你的 LINE Channel Access Token 與 UserId。
	- 在 `ChatCompletion.cs` 內填入你的 OpenAI API Key 與 Model 名稱。

3. **執行專案**
	```powershell
	dotnet run
	```

4. **設定 Webhook**
	- 將 LINE Developers 後台的 Webhook URL 指向 `/api/LineBotChatGPTWebHook`。

## 重要程式片段

- 記憶體快取用於暫存每位用戶的對話歷史，並自動修剪只保留最近 24 則訊息。
- 每次收到訊息時，會將用戶訊息與 AI 回應分別加入歷史，並傳遞給 OpenAI 進行多輪對話。

## Semantic Kernel（Microsoft.SemanticKernel）說明

本專案使用 Microsoft.SemanticKernel（下稱 Semantic Kernel）作為與 LLM（例如 OpenAI）互動的抽象層，提供記憶管理、指令（prompt）模板、技能（skills）與向量相似度搜尋等功能，以簡化多輪對話與記憶管理的實作。

主要用途：
- 管理對話上下文與記憶（例如長期或短期記憶的儲存與查詢）。
- 以技能（skill）封裝可重用的 prompt 與流程邏輯。
- 整合向量資料庫以支援相似度檢索與檢索強化生成（RAG）。

建議安裝（NuGet）：

```powershell
dotnet add package Microsoft.SemanticKernel
```

簡單使用範例（概念性）：

- 建立 Kernel 並註冊 OpenAI/ Azure OpenAI 連線
- 使用 Memory 存取與查詢對話歷史
- 定義 Skill（prompt template）並呼叫執行以取得 LLM 回應

如果專案不需複雜的記憶管理或向量搜尋，也可直接使用 OpenAI SDK，但 Semantic Kernel 在需要模組化 prompt 與管理複雜對話流程時會大幅降低開發成本。

## 注意事項
- 請勿將 API 金鑰與敏感資訊上傳至公開儲存庫。
- 本專案僅供學習與測試用途，請依實際需求調整安全性與效能。

---
 
