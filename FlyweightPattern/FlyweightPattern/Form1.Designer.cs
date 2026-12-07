namespace FlyweightPattern
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pbxForest = new System.Windows.Forms.PictureBox();
            this.rbtnShiitake = new System.Windows.Forms.RadioButton();
            this.rbtnFlyAgaric = new System.Windows.Forms.RadioButton();
            this.rbtnChanterelles = new System.Windows.Forms.RadioButton();
            this.timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbxForest)).BeginInit();
            this.SuspendLayout();
            // 
            // pbxForest
            // 
            this.pbxForest.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.pbxForest.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxForest.Location = new System.Drawing.Point(315, 30);
            this.pbxForest.Name = "pbxForest";
            this.pbxForest.Size = new System.Drawing.Size(678, 507);
            this.pbxForest.TabIndex = 0;
            this.pbxForest.TabStop = false;
            this.pbxForest.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pbxField_MouseUp);
            // 
            // rbtnShiitake
            // 
            this.rbtnShiitake.AutoSize = true;
            this.rbtnShiitake.Font = new System.Drawing.Font("Lucida Calligraphy", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnShiitake.ForeColor = System.Drawing.Color.MintCream;
            this.rbtnShiitake.Location = new System.Drawing.Point(16, 30);
            this.rbtnShiitake.Name = "rbtnShiitake";
            this.rbtnShiitake.Size = new System.Drawing.Size(189, 47);
            this.rbtnShiitake.TabIndex = 1;
            this.rbtnShiitake.TabStop = true;
            this.rbtnShiitake.Text = "Shiitake";
            this.rbtnShiitake.UseVisualStyleBackColor = true;
            // 
            // rbtnFlyAgaric
            // 
            this.rbtnFlyAgaric.AutoSize = true;
            this.rbtnFlyAgaric.Font = new System.Drawing.Font("Lucida Calligraphy", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnFlyAgaric.ForeColor = System.Drawing.Color.MintCream;
            this.rbtnFlyAgaric.Location = new System.Drawing.Point(16, 84);
            this.rbtnFlyAgaric.Name = "rbtnFlyAgaric";
            this.rbtnFlyAgaric.Size = new System.Drawing.Size(233, 47);
            this.rbtnFlyAgaric.TabIndex = 2;
            this.rbtnFlyAgaric.TabStop = true;
            this.rbtnFlyAgaric.Text = "Fly agaric";
            this.rbtnFlyAgaric.UseVisualStyleBackColor = true;
            // 
            // rbtnChanterelles
            // 
            this.rbtnChanterelles.AutoSize = true;
            this.rbtnChanterelles.Font = new System.Drawing.Font("Lucida Calligraphy", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnChanterelles.ForeColor = System.Drawing.Color.MintCream;
            this.rbtnChanterelles.Location = new System.Drawing.Point(16, 138);
            this.rbtnChanterelles.Name = "rbtnChanterelles";
            this.rbtnChanterelles.Size = new System.Drawing.Size(267, 47);
            this.rbtnChanterelles.TabIndex = 3;
            this.rbtnChanterelles.TabStop = true;
            this.rbtnChanterelles.Text = "Chanterelles";
            this.rbtnChanterelles.UseVisualStyleBackColor = true;
            // 
            // timer
            // 
            this.timer.Enabled = true;
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGreen;
            this.ClientSize = new System.Drawing.Size(1032, 566);
            this.Controls.Add(this.rbtnChanterelles);
            this.Controls.Add(this.rbtnFlyAgaric);
            this.Controls.Add(this.rbtnShiitake);
            this.Controls.Add(this.pbxForest);
            this.Name = "Form1";
            this.Text = "Mushrooms";
            ((System.ComponentModel.ISupportInitialize)(this.pbxForest)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxForest;
        private System.Windows.Forms.RadioButton rbtnShiitake;
        private System.Windows.Forms.RadioButton rbtnFlyAgaric;
        private System.Windows.Forms.RadioButton rbtnChanterelles;
        private System.Windows.Forms.Timer timer;
    }
}

