# ghlearning-unitofwork-sample

[![.NET](https://github.com/gordon-hung/ghlearning-unitofwork-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-unitofwork-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-unitofwork-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-unitofwork-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-unitofwork-sample)

[English](README.md) | **繁體中文**

以 **Dapper** 與 **MySQL** 在 Repository 模式之上實作 **Unit of Work** 模式的 Web API。`Todos` 範例包含一個會被回滾的更新操作，示範同一個工作單元如何一起提交或一起回滾多個操作。

Unit of Work 與 Repository 模式的有效實作密切相關，因此先簡單介紹 Repository。

## Repository 模式

Repository 是為某個實體定義的類別，包含該實體所有可能的操作。例如 `Customer` 實體的 Repository 會有基本的 CRUD 操作，以及其他與客戶相關的操作。實作方式有兩種：

* **每個實體一個 Repository（非泛型）**：每個實體都有自己的 Repository 類別，`Order` 與 `Customer` 各有一個。
* **泛型 Repository**：一個可用於任何實體的 Repository，例如 `Order`、`Customer` 或其他實體。

## Repository 模式中的 Unit of Work

工作單元是指涵蓋多個新增、更新、刪除操作的單一交易。簡單來說：針對某個使用者動作（例如在網站上註冊），所有的新增、更新、刪除都在同一筆交易中完成，而不是分成多筆資料庫交易。

## 專案結構

| 專案 | 職責 |
|---|---|
| `GHLearning.UnitOfWorkSample` | `IUnitOfWork`／`UnitOfWork`、`IMySqlConnectionFactory`、連線設定 |
| `GHLearning.UnitOfWorkSample.Repositories` | `ITodoRepository`／`TodoRepository`（Dapper） |
| `GHLearning.UnitOfWorkSample.Services` | 每個用例一個服務：新增、依 id 取得、查詢、更新、更新後回滾 |
| `GHLearning.UnitOfWorkSample.WebApi` | `TodosController`、`Program.cs` |
| `tests/*` | Unit of Work、Repository、服務與 Web API 測試；使用記憶體 SQLite，不需要 MySQL |

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `POST` | `/api/Todos/Add` | 新增待辦事項 |
| `GET` | `/api/Todos/{id}` | 取得待辦事項；不存在時回傳 `404` |
| `PATCH` | `/api/Todos/{id}` | 在提交的工作單元中更新待辦事項；不存在時回傳 `404` |
| `PATCH` | `/api/Todos/{id}/Rollback` | 更新後回滾工作單元；不存在時回傳 `404` |

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 MySQL（連線設定見 `appsettings.json`）。

```bash
dotnet build
dotnet test
dotnet run --project src/GHLearning.UnitOfWorkSample.WebApi
```

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
