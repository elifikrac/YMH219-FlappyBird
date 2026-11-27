namespace FlappyBird
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlInfo = new System.Windows.Forms.Panel();
            lblScore = new System.Windows.Forms.Label();
            lblSpeed = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            btnRestart = new System.Windows.Forms.Button();
            lblMessage = new System.Windows.Forms.Label();
            picBird = new System.Windows.Forms.PictureBox();
            pnlGround = new System.Windows.Forms.Panel();
            picTop1 = new System.Windows.Forms.PictureBox();
            picTop2 = new System.Windows.Forms.PictureBox();
            picBottom1 = new System.Windows.Forms.PictureBox();
            picBottom2 = new System.Windows.Forms.PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            pnlInfo.SuspendLayout();
            SuspendLayout();
            //
            // pnlInfo
            //
            pnlInfo.BackColor = System.Drawing.Color.FromArgb(40, 40, 60);
            pnlInfo.Controls.Add(lblScore);
            pnlInfo.Controls.Add(lblSpeed);
            pnlInfo.Controls.Add(lblStatus);
            pnlInfo.Controls.Add(btnRestart);
            pnlInfo.Location = new System.Drawing.Point(0, 0);
            pnlInfo.Name = "pnlInfo";
            pnlInfo.Size = new System.Drawing.Size(400, 40);
            //
            // lblScore
            //
            lblScore.AutoSize = true;
            lblScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblScore.ForeColor = System.Drawing.Color.Gold;
            lblScore.Location = new System.Drawing.Point(10, 10);
            lblScore.Name = "lblScore";
            lblScore.Text = "Skor: 0";
            //
            // lblSpeed
            //
            lblSpeed.AutoSize = true;
            lblSpeed.ForeColor = System.Drawing.Color.White;
            lblSpeed.Location = new System.Drawing.Point(95, 12);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Text = "Hız: 4";
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = System.Drawing.Color.White;
            lblStatus.Location = new System.Drawing.Point(160, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Hazır";
            //
            // btnRestart
            //
            btnRestart.Location = new System.Drawing.Point(300, 7);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new System.Drawing.Size(92, 26);
            btnRestart.TabStop = false;
            btnRestart.Text = "Yeni Oyun";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += new System.EventHandler(btnRestart_Click);
            //
            // lblMessage
            //
            lblMessage.BackColor = System.Drawing.Color.White;
            lblMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblMessage.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblMessage.Location = new System.Drawing.Point(50, 190);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new System.Drawing.Size(300, 90);
            lblMessage.Text = "SPACE veya ↑ tuşu ile başla";
            lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picBird
            //
            picBird.BackColor = System.Drawing.Color.Gold;
            picBird.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picBird.Location = new System.Drawing.Point(80, 270);
            picBird.Name = "picBird";
            picBird.Size = new System.Drawing.Size(34, 26);
            picBird.TabStop = false;
            //
            // pnlGround
            //
            pnlGround.BackColor = System.Drawing.Color.SandyBrown;
            pnlGround.Location = new System.Drawing.Point(0, 540);
            pnlGround.Name = "pnlGround";
            pnlGround.Size = new System.Drawing.Size(400, 60);
            //
            // picTop1
            //
            picTop1.BackColor = System.Drawing.Color.ForestGreen;
            picTop1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picTop1.Location = new System.Drawing.Point(450, 40);
            picTop1.Name = "picTop1";
            picTop1.Size = new System.Drawing.Size(60, 100);
            picTop1.TabStop = false;
            //
            // picTop2
            //
            picTop2.BackColor = System.Drawing.Color.ForestGreen;
            picTop2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picTop2.Location = new System.Drawing.Point(450, 40);
            picTop2.Name = "picTop2";
            picTop2.Size = new System.Drawing.Size(60, 100);
            picTop2.TabStop = false;
            //
            // picBottom1
            //
            picBottom1.BackColor = System.Drawing.Color.ForestGreen;
            picBottom1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picBottom1.Location = new System.Drawing.Point(450, 40);
            picBottom1.Name = "picBottom1";
            picBottom1.Size = new System.Drawing.Size(60, 100);
            picBottom1.TabStop = false;
            //
            // picBottom2
            //
            picBottom2.BackColor = System.Drawing.Color.ForestGreen;
            picBottom2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picBottom2.Location = new System.Drawing.Point(450, 40);
            picBottom2.Name = "picBottom2";
            picBottom2.Size = new System.Drawing.Size(60, 100);
            picBottom2.TabStop = false;
            //
            // gameTimer
            //
            gameTimer.Interval = 20;
            gameTimer.Tick += new System.EventHandler(gameTimer_Tick);
            //
            // Form1
            //
            BackColor = System.Drawing.Color.SkyBlue;
            ClientSize = new System.Drawing.Size(400, 600);
            // Önce eklenen kontrol en önde görünür: mesaj, kuş ve zemin boruların önünde olsun.
            Controls.Add(lblMessage);
            Controls.Add(picBird);
            Controls.Add(pnlGround);
            Controls.Add(pnlInfo);
            Controls.Add(picTop1);
            Controls.Add(picTop2);
            Controls.Add(picBottom1);
            Controls.Add(picBottom2);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Flappy Bird";
            KeyDown += new System.Windows.Forms.KeyEventHandler(Form1_KeyDown);
            pnlInfo.ResumeLayout(false);
            pnlInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.PictureBox picBird;
        private System.Windows.Forms.Panel pnlGround;
        private System.Windows.Forms.PictureBox picTop1;
        private System.Windows.Forms.PictureBox picTop2;
        private System.Windows.Forms.PictureBox picBottom1;
        private System.Windows.Forms.PictureBox picBottom2;
        private System.Windows.Forms.Timer gameTimer;
    }
}