namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblResult = new Label();
            btnDraw = new Button();
            btnStart = new Button();
            btnStop = new Button();
            tmrRoll = new System.Windows.Forms.Timer(components);
            lstShops = new ListBox();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("微軟正黑體", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblResult.Location = new Point(75, 88);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(81, 20);
            lblResult.TabIndex = 0;
            lblResult.Text = "今天吃???";
            lblResult.Click += lblResult_Click;
            // 
            // btnDraw
            // 
            btnDraw.Location = new Point(81, 111);
            btnDraw.Name = "btnDraw";
            btnDraw.Size = new Size(75, 23);
            btnDraw.TabIndex = 1;
            btnDraw.Text = "抽籤";
            btnDraw.UseVisualStyleBackColor = true;
            btnDraw.Click += btnDraw_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(81, 140);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 2;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(81, 169);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 3;
            btnStop.Text = "停";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // tmrRoll
            // 
            tmrRoll.Tick += tmrRoll_Tick;
            // 
            // lstShops
            // 
            lstShops.FormattingEnabled = true;
            lstShops.Location = new Point(162, 88);
            lstShops.Name = "lstShops";
            lstShops.Size = new Size(319, 124);
            lstShops.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(587, 328);
            Controls.Add(lstShops);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnDraw);
            Controls.Add(lblResult);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private Button btnDraw;
        private Button btnStart;
        private Button btnStop;
        private System.Windows.Forms.Timer tmrRoll;
        private ListBox lstShops;
    }
}
