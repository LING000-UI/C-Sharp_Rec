
namespace GIS_One
{
    partial class RasterStatistics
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
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.memoEdit_ResultShow = new DevExpress.XtraEditors.MemoEdit();
            this.comboBoxEdit_Layer = new DevExpress.XtraEditors.ComboBoxEdit();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_RastterStatistics = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_Close = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit_ResultShow.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(17, 64);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(351, 23);
            this.simpleButton1.TabIndex = 13;
            this.simpleButton1.Text = "栅格统计结果显示";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 14);
            this.label1.TabIndex = 8;
            this.label1.Text = "输入";
            // 
            // memoEdit_ResultShow
            // 
            this.memoEdit_ResultShow.Location = new System.Drawing.Point(17, 87);
            this.memoEdit_ResultShow.Name = "memoEdit_ResultShow";
            this.memoEdit_ResultShow.Size = new System.Drawing.Size(351, 296);
            this.memoEdit_ResultShow.TabIndex = 7;
            // 
            // comboBoxEdit_Layer
            // 
            this.comboBoxEdit_Layer.Location = new System.Drawing.Point(88, 32);
            this.comboBoxEdit_Layer.Name = "comboBoxEdit_Layer";
            this.comboBoxEdit_Layer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_Layer.Size = new System.Drawing.Size(184, 20);
            this.comboBoxEdit_Layer.TabIndex = 14;
            this.comboBoxEdit_Layer.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_Layer_SelectedIndexChanged);
            // 
            // simpleButton2
            // 
            this.simpleButton2.Location = new System.Drawing.Point(293, 31);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(75, 23);
            this.simpleButton2.TabIndex = 15;
            this.simpleButton2.Text = "确认";
            this.simpleButton2.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // simpleButton_RastterStatistics
            // 
            this.simpleButton_RastterStatistics.Location = new System.Drawing.Point(56, 402);
            this.simpleButton_RastterStatistics.Name = "simpleButton_RastterStatistics";
            this.simpleButton_RastterStatistics.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_RastterStatistics.TabIndex = 16;
            this.simpleButton_RastterStatistics.Text = "清除";
            this.simpleButton_RastterStatistics.Click += new System.EventHandler(this.simpleButton_Clear_Click);
            // 
            // simpleButton_Close
            // 
            this.simpleButton_Close.Location = new System.Drawing.Point(228, 402);
            this.simpleButton_Close.Name = "simpleButton_Close";
            this.simpleButton_Close.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Close.TabIndex = 17;
            this.simpleButton_Close.Text = "关闭";
            this.simpleButton_Close.Click += new System.EventHandler(this.simpleButton_Close_Click);
            // 
            // RasterStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 445);
            this.Controls.Add(this.simpleButton_Close);
            this.Controls.Add(this.simpleButton_RastterStatistics);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.comboBoxEdit_Layer);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.memoEdit_ResultShow);
            this.Name = "RasterStatistics";
            this.Text = "栅格统计";
            this.Load += new System.EventHandler(this.RasterStatistics_Load);
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit_ResultShow.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.MemoEdit memoEdit_ResultShow;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_Layer;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private DevExpress.XtraEditors.SimpleButton simpleButton_RastterStatistics;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Close;
    }
}