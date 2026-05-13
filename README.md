# 🎬 MediaPlayer — 自訂介面影音播放器

一款以 C# Windows Forms 製作的輕量級多媒體播放器。核心採用 Windows 內建的 `AxWindowsMediaPlayer` 元件，但完全隱藏了原生的灰色控制面板，改用自訂的現代化深色 UI (Dark Mode)，提供更乾淨、沈浸的觀影體驗。

![主畫面](Images/sample.png)

---

## ✨ 功能特色

| 功能 | 說明 |
|------|------|
| 🎞️ **純淨無邊框** | 隱藏預設 WMP 播放列 (`uiMode = "none"`)，打造純淨的視覺體驗 |
| ⏯️ **基礎播放控制** | 支援流暢的 播放 / 暫停 / 停止 功能 |
| ⏱️ **進度與跳轉** | 透過 TrackBar 即時更新影片進度，並支援滑鼠拖曳跳轉 (Seek) |
| 🎚️ **音量調整** | 獨立的音量滑桿，支援 0-100 的平滑音量調節 |
| 🕒 **時間顯示** | 即時顯示當前播放時間與總時長 (例如：`01:30 / 05:00`) |
| 📂 **檔案瀏覽** | 內建開啟檔案對話框，快速載入支援的本地端影音檔案 |
| 🎨 **深色主題** | 採用質感深灰色調 (RGB 45, 45, 48)，長時間觀影不傷眼 |
| 🖥️ **自動縮放佈局** | 視窗縮放時，影片畫面 (`Dock = Fill`) 會自動適應並填滿可用空間 |

---

## 📸 畫面截圖

**待機狀態**

![待機狀態](Images/sample.png)

**影片播放中**

![播放狀態](Images/sample1.png)

---

## 🚀 系統需求

- **作業系統**：Windows 10 / 11
- **執行環境**：.NET Framework 4.7.2 或以上
- **必要元件**：系統需內建 Windows Media Player
- 無需安裝額外第三方影音解碼套件（支援格式視系統環境而定，常見如 `.mp4`, `.avi`, `.wmv` 等）

---

## 🔧 建置與執行

1. 以 Visual Studio 2019 或更新版本開啟 `MediaPlayer.sln`
2. **注意事項**：若因環境問題出現 `AxWMPLib` 參考遺失，請在「工具箱」點擊右鍵 ->「選擇項目」->「COM 元件」中勾選 `Windows Media Player` 加入專案。
3. 選擇 **Debug** 或 **Release** 設定
4. 按下 **F5** 直接執行，或 **Ctrl+Shift+B** 先建置再執行

> 亦可直接執行 `bin\Debug\MediaPlayer.exe`，無需重新編譯。

---

## 🎮 操作說明

### 載入影片
1. 點擊左下角「📂 瀏覽」按鈕。
2. 選擇你要播放的影片檔案（如 `.mp4` 檔）。
3. 載入後會自動開始播放，進度條與時間標籤將同步啟動。

### 播放控制
* **播放 / 暫停 / 停止**：點擊對應的按鈕即可控制影片狀態。
* **調整進度**：直接點擊或拖曳下方的長條 `TrackBar` 即可跳轉至指定時間點。
* **調整音量**：拖曳右下角的短滑桿可調整音量大小（預設為 50%）。

---

## 📁 專案結構

```text
MediaPlayer/
├── MediaPlayer.sln
├── MediaPlayer/
│   ├── frmMediaPlayer.cs         # 主播放器邏輯與 UI 更新 Timer
│   ├── frmMediaPlayer.Designer.cs# 自訂深色 UI 與元件配置定義
│   ├── frmMediaPlayer.resx       # 資源檔
│   ├── Program.cs                # 程式進入點
│   └── Properties/
├── Images/
│   ├── sample_idle.png           # 待機畫面截圖
│   └── sample_playing.png        # 播放畫面截圖
├── LICENSE.txt
└── README.md
```

---

## 📄 授權

本專案採用 [MIT License](LICENSE.txt) 授權。

Copyright (c) 2026 YENCHUN-YIN