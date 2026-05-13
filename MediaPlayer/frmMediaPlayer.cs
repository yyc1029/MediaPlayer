using System;
using System.Windows.Forms;

namespace MediaPlayer
{
    public partial class frmMediaPlayer : Form
    {
        private Timer uiTimer = new Timer();

        public frmMediaPlayer()
        {
            InitializeComponent();

            // 關鍵設定：隱藏 WMP 預設的控制欄，完全使用自訂 UI
            wmpVideo.uiMode = "none";

            // 初始化 Timer 設定
            uiTimer.Interval = 1000;
            uiTimer.Tick += UiTimer_Tick;

            // 初始音量設定
            wmpVideo.settings.volume = tkbVolume.Value;
        }

        private void frmMediaPlayer_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "影片檔案|*.mp4;*.avi;*.wmv;*.mkv|所有檔案|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // 播放選取的單一檔案
                    wmpVideo.URL = ofd.FileName;
                    wmpVideo.Ctlcontrols.play();
                    uiTimer.Start();

                    btnPlay.Enabled = true;
                    btnPause.Enabled = true;
                    btnStop.Enabled = true;
                    wmpVideo.Ctlcontrols.stop();
                }
            }
        }

        private void btnPlay_Click(object sender, EventArgs e) => wmpVideo.Ctlcontrols.play();
        private void btnPause_Click(object sender, EventArgs e) => wmpVideo.Ctlcontrols.pause();
        private void btnStop_Click(object sender, EventArgs e) => wmpVideo.Ctlcontrols.stop();

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            // 只有在播放中才更新 UI
            if (wmpVideo.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                // 更新進度條
                if (wmpVideo.currentMedia.duration > 0)
                {
                    tkbProgress.Maximum = (int)wmpVideo.currentMedia.duration;
                    tkbProgress.Value = (int)wmpVideo.Ctlcontrols.currentPosition;
                }

                // 更新時間標籤 (格式: 00:00 / 00:00)
                lblTime.Text = $"{wmpVideo.Ctlcontrols.currentPositionString} / {wmpVideo.currentMedia.durationString}";
            }
        }

        private void tkbProgress_Scroll(object sender, EventArgs e)
        {
            // 拖動進度條跳轉影片位置
            wmpVideo.Ctlcontrols.currentPosition = tkbProgress.Value;
        }

        private void tkbVolume_Scroll(object sender, EventArgs e)
        {
            // 調整音量 (0-100)
            wmpVideo.settings.volume = tkbVolume.Value;
        }
    }
}