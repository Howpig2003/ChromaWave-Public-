# ChromaWave

以 ASP.NET Core (.NET 9 / C# 13) 與 EF Core（SQLite）打造的關卡創作與評價網站。提供使用者註冊/登入、關卡上傳驗證、關卡管理、評價、與排行榜等功能。專案採 Controllers + Views（支援多語系）。

## 功能總覽
- 帳號：註冊、登入、JWT 與 Refresh Token、登出、個人資訊檢視與更新
- 關卡：上傳/更新/刪除、關卡內容驗證（顏色、BFS 解法）、重複關卡檢查、我的關卡清單、已啟用關卡清單、搜尋/排序/分頁
- 評價：Like / Dislike（Review 頁面）
- 排行榜：依多種統計欄位排序（BestSolvedMapsCount、SolvedMapCount、LikeCount）
- 多語系：en-US、zh-TW、zh-CN（Cookie 決定文化）

## 技術棧
- ASP.NET Core 9（Controllers + Views）
- EF Core（SQLite）
- JWT 驗證（Cookie 夾帶 Access Token、Refresh Token）
- 本地化（IViewLocalizer，Resources/）

## 系統需求
- Visual Studio 2022（最新 .NET 9 SDK）
- .NET SDK 9.0+
- SQLite