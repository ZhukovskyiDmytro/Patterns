namespace Adapter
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
            this.btnGenerateArray = new System.Windows.Forms.Button();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.lbArray = new System.Windows.Forms.ListBox();
            this.lbSet = new System.Windows.Forms.ListBox();
            this.btnGenerateSet = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGenerateArray
            // 
            this.btnGenerateArray.Location = new System.Drawing.Point(12, 25);
            this.btnGenerateArray.Name = "btnGenerateArray";
            this.btnGenerateArray.Size = new System.Drawing.Size(204, 40);
            this.btnGenerateArray.TabIndex = 0;
            this.btnGenerateArray.Text = "Generate Array";
            this.btnGenerateArray.UseVisualStyleBackColor = true;
            this.btnGenerateArray.Click += new System.EventHandler(this.btnGenerateArray_Click);
            // 
            // rtbOutput
            // 
            this.rtbOutput.Location = new System.Drawing.Point(232, 12);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Size = new System.Drawing.Size(600, 108);
            this.rtbOutput.TabIndex = 1;
            this.rtbOutput.Text = "";
            // 
            // lbArray
            // 
            this.lbArray.FormattingEnabled = true;
            this.lbArray.ItemHeight = 16;
            this.lbArray.Location = new System.Drawing.Point(32, 200);
            this.lbArray.Name = "lbArray";
            this.lbArray.Size = new System.Drawing.Size(307, 276);
            this.lbArray.TabIndex = 2;
            // 
            // lbSet
            // 
            this.lbSet.FormattingEnabled = true;
            this.lbSet.ItemHeight = 16;
            this.lbSet.Location = new System.Drawing.Point(465, 200);
            this.lbSet.Name = "lbSet";
            this.lbSet.Size = new System.Drawing.Size(307, 276);
            this.lbSet.TabIndex = 3;
            // 
            // btnGenerateSet
            // 
            this.btnGenerateSet.Location = new System.Drawing.Point(12, 71);
            this.btnGenerateSet.Name = "btnGenerateSet";
            this.btnGenerateSet.Size = new System.Drawing.Size(204, 40);
            this.btnGenerateSet.TabIndex = 4;
            this.btnGenerateSet.Text = "Generate Set";
            this.btnGenerateSet.UseVisualStyleBackColor = true;
            this.btnGenerateSet.Click += new System.EventHandler(this.btnGenerateSet_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(155, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Array";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(600, 165);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Set";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 565);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGenerateSet);
            this.Controls.Add(this.lbSet);
            this.Controls.Add(this.lbArray);
            this.Controls.Add(this.rtbOutput);
            this.Controls.Add(this.btnGenerateArray);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerateArray;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.ListBox lbArray;
        private System.Windows.Forms.ListBox lbSet;
        private System.Windows.Forms.Button btnGenerateSet;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

