# AIChatDesktop

使用 **C#、Avalonia UI、Ollama 與 Microsoft Agent Framework** 開發的跨平台桌面 AI 聊天應用程式。

本專案透過本機 Ollama 服務連接大型語言模型（LLM），並使用 Microsoft Agent Framework 建立 AI Agent，支援串流式回覆、Function Calling，以及 Markdown 格式的訊息呈現。

## 功能特色

- **本機 LLM 整合**：透過 Ollama API 連接本機部署的語言模型。
- **AI Agent**：使用 Microsoft Agent Framework 建立及管理 AI Agent。
- **Function Calling**：透過工具呼叫讓 AI 執行 C# 方法，目前提供取得系統目前時間的 `GetTime()`。
- **串流式回覆**：使用 `RunStreamingAsync` 逐步接收 AI 回覆並即時顯示。
- **Markdown 呈現**：使用 LiveMarkdown.Avalonia 顯示 AI 回覆。
- **數學公式**：整合 LiveMarkdown.Avalonia.Math，支援行內及區塊數學公式。
- **訊息動畫**：使用 Avalonia Animation 為使用者訊息加入淡入及位移效果。
- **MVVM 架構**：使用 CommunityToolkit.Mvvm 管理 ViewModel 與命令。
- **依賴注入與設定管理**：使用 Microsoft.Extensions.DependencyInjection、Options 與 JSON 設定檔管理服務及 Ollama 設定。

## 使用技術

| 技術 / 套件 | 用途 |
|---|---|
| C# / .NET 10 | 應用程式開發平台 |
| Avalonia UI 12 | 跨平台桌面 UI 框架 |
| CommunityToolkit.Mvvm | MVVM 與命令管理 |
| Microsoft Agent Framework | AI Agent 與對話管理 |
| Microsoft.Extensions.AI | AI Chat Client 與 Function Calling |
| OllamaSharp | 連接 Ollama API |
| LiveMarkdown.Avalonia | Markdown 訊息呈現 |
| LiveMarkdown.Avalonia.Math | 數學公式呈現 |
| Microsoft.Extensions.Hosting | .NET 擴充套件與服務支援 |

## 專案結構

```text
AIChatDesktop/
├── Assets/
│   └── avalonia-logo.ico
├── Extensions/
│   └── ServiceCollectionExtension.cs
├── Factory/
│   └── OllameAIAgentFactory.cs
├── Models/
├── ViewModels/
│   ├── MainViewModel.cs
│   └── ViewModelBase.cs
├── Views/
│   ├── MainWindow.axaml
│   └── MainWindow.axaml.cs
├── App.axaml
├── App.axaml.cs
├── Config.cs
├── config.json
├── Program.cs
├── ViewLocator.cs
└── AIChatDesktop.csproj
```

### 主要程式說明

- `MainViewModel.cs`：處理訊息傳送、使用者訊息顯示、AI 串流回覆及聊天 Session。
- `OllameAIAgentFactory.cs`：建立 Ollama Chat Client，設定 Function Invocation，並轉換成 AI Agent。
- `Config.cs`：定義 Ollama 服務網址及模型名稱，並提供設定儲存功能。
- `ServiceCollectionExtension.cs`：註冊 ViewModel 與應用程式設定。
- `MainWindow.axaml`：定義聊天視窗、訊息面板及使用者輸入區域。
- `MainWindow.axaml.cs`：處理視窗載入，以及 Enter / Shift + Enter 鍵盤操作。
- `Program.cs`：初始化 Avalonia，並註冊 Markdown 數學公式節點。

## 環境需求

執行本專案前，請先準備：

1. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
2. [Ollama](https://ollama.com/)
3. 已下載且可由 Ollama 使用的語言模型

本專案預設連接：

```text
http://localhost:11434
```

預設模型設定為：

```text
gemma4:e2b
```

請確認該模型標籤可在你的 Ollama 環境中使用；若使用其他模型，請修改 `config.json`。

## 安裝與執行

### 1. 取得專案

```bash
git clone <repository-url>
cd AIChatDesktop/AIChatDesktop
```

如果你是直接下載專案壓縮檔，請先解壓縮，再進入包含 `AIChatDesktop.csproj` 的資料夾。

### 2. 啟動 Ollama

確認 Ollama 已安裝並正在執行。接著下載你要使用的模型，例如：

```bash
ollama pull gemma4:e2b
```

也可以使用其他已支援的模型，並同步修改設定檔。

### 3. 設定 Ollama

開啟專案中的 `config.json`：

```json
{
  "OllamaUrl": "http://localhost:11434",
  "ModelName": "gemma4:e2b"
}
```

- `OllamaUrl`：Ollama API 的服務網址。
- `ModelName`：要使用的模型名稱。

### 4. 還原套件

```bash
dotnet restore
```

### 5. 執行程式

```bash
dotnet run
```

## AI Agent 與 Function Calling

本專案透過 `OllameAIAgentFactory` 建立 AI Agent，並使用 `UseFunctionInvocation()` 啟用工具呼叫功能。

目前註冊的工具：

```csharp
AIFunctionFactory.Create(GetTime)
```

`GetTime()` 會回傳目前系統時間：

```csharp
public static DateTime GetTime() => DateTime.Now;
```

當模型判斷需要使用這項工具時，可以透過 Function Calling 呼叫 C# 方法，取得執行結果。

## 串流式回覆

AI 回覆使用 `RunStreamingAsync` 接收：

```csharp
await foreach (var update in _aiAgent.RunStreamingAsync(msg, _session))
{
    if (update.Text is not null)
    {
        mdStringBuilder.Append(update.Text);
    }
}
```

收到文字片段後，會透過 `ObservableStringBuilder` 更新 Markdown 內容，讓使用者不必等待完整回覆產生後才看到結果。

## 注意事項

- 本專案需要 Ollama 服務正常運作，且設定的模型必須已下載並可使用。
- `config.json` 使用相對路徑讀取，請確保執行時工作目錄中有該設定檔。
- 目前聊天 Session 儲存在應用程式執行期間的記憶體中，程式重新啟動後不會保留先前對話。
- 目前範例只註冊 `GetTime()` 工具；可以依需求擴充其他 C# Function Calling 工具。
- AI 回覆透過串流方式顯示，實際回覆內容與速度取決於使用的模型及硬體環境。

## License

MIT
