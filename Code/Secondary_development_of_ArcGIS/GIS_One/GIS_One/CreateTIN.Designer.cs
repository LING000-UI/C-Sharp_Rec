
namespace GIS_One
{
    partial class CreateTIN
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
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_InputPath = new DevExpress.XtraEditors.TextEdit();
            this.textBox_OutputPath = new DevExpress.XtraEditors.TextEdit();
            this.button_InputPath = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_OutputPath = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_FeatureTransferAndShow = new DevExpress.XtraEditors.SimpleButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_RasterDataInput = new DevExpress.XtraEditors.TextEdit();
            this.textBox_RasterOutputPath = new DevExpress.XtraEditors.TextEdit();
            this.simpleButton_RasterInputPath = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_RasterOutputPath = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_RasterTransAndShow = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_InputPath.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_OutputPath.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_RasterDataInput.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_RasterOutputPath.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Location = new System.Drawing.Point(24, 14);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(512, 225);
            this.xtraTabControl1.TabIndex = 0;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.simpleButton_FeatureTransferAndShow);
            this.xtraTabPage1.Controls.Add(this.simpleButton_OutputPath);
            this.xtraTabPage1.Controls.Add(this.button_InputPath);
            this.xtraTabPage1.Controls.Add(this.textBox_OutputPath);
            this.xtraTabPage1.Controls.Add(this.textBox_InputPath);
            this.xtraTabPage1.Controls.Add(this.label2);
            this.xtraTabPage1.Controls.Add(this.label1);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(510, 199);
            this.xtraTabPage1.Text = "矢量数据创建TIN";
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.simpleButton_RasterTransAndShow);
            this.xtraTabPage2.Controls.Add(this.simpleButton_RasterOutputPath);
            this.xtraTabPage2.Controls.Add(this.simpleButton_RasterInputPath);
            this.xtraTabPage2.Controls.Add(this.textBox_RasterOutputPath);
            this.xtraTabPage2.Controls.Add(this.textBox_RasterDataInput);
            this.xtraTabPage2.Controls.Add(this.label4);
            this.xtraTabPage2.Controls.Add(this.label3);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(510, 199);
            this.xtraTabPage2.Text = "栅格数据创建矢量";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "输入文件";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 14);
            this.label2.TabIndex = 1;
            this.label2.Text = "输出路径";
            // 
            // textBox_InputPath
            // 
            this.textBox_InputPath.Location = new System.Drawing.Point(113, 44);
            this.textBox_InputPath.Name = "textBox_InputPath";
            this.textBox_InputPath.Size = new System.Drawing.Size(269, 20);
            this.textBox_InputPath.TabIndex = 2;
            // 
            // textBox_OutputPath
            // 
            this.textBox_OutputPath.Location = new System.Drawing.Point(113, 103);
            this.textBox_OutputPath.Name = "textBox_OutputPath";
            this.textBox_OutputPath.Size = new System.Drawing.Size(269, 20);
            this.textBox_OutputPath.TabIndex = 3;
            // 
            // button_InputPath
            // 
            this.button_InputPath.Location = new System.Drawing.Point(415, 47);
            this.button_InputPath.Name = "button_InputPath";
            this.button_InputPath.Size = new System.Drawing.Size(75, 23);
            this.button_InputPath.TabIndex = 4;
            this.button_InputPath.Text = "...";
            this.button_InputPath.Click += new System.EventHandler(this.button_InputPath_Click);
            // 
            // simpleButton_OutputPath
            // 
            this.simpleButton_OutputPath.Location = new System.Drawing.Point(415, 106);
            this.simpleButton_OutputPath.Name = "simpleButton_OutputPath";
            this.simpleButton_OutputPath.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_OutputPath.TabIndex = 5;
            this.simpleButton_OutputPath.Text = "...";
            this.simpleButton_OutputPath.Click += new System.EventHandler(this.simpleButton_OutputPath_Click);
            // 
            // simpleButton_FeatureTransferAndShow
            // 
            this.simpleButton_FeatureTransferAndShow.Location = new System.Drawing.Point(344, 158);
            this.simpleButton_FeatureTransferAndShow.Name = "simpleButton_FeatureTransferAndShow";
            this.simpleButton_FeatureTransferAndShow.Size = new System.Drawing.Size(81, 23);
            this.simpleButton_FeatureTransferAndShow.TabIndex = 6;
            this.simpleButton_FeatureTransferAndShow.Text = "转换并显示";
            this.simpleButton_FeatureTransferAndShow.Click += new System.EventHandler(this.simpleButton_FeatureTransferAndShow_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(42, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 14);
            this.label3.TabIndex = 0;
            this.label3.Text = "输入文件";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(45, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 14);
            this.label4.TabIndex = 1;
            this.label4.Text = "输出路径";
            // 
            // textBox_RasterDataInput
            // 
            this.textBox_RasterDataInput.Location = new System.Drawing.Point(104, 44);
            this.textBox_RasterDataInput.Name = "textBox_RasterDataInput";
            this.textBox_RasterDataInput.Size = new System.Drawing.Size(299, 20);
            this.textBox_RasterDataInput.TabIndex = 2;
            // 
            // textBox_RasterOutputPath
            // 
            this.textBox_RasterOutputPath.Location = new System.Drawing.Point(104, 121);
            this.textBox_RasterOutputPath.Name = "textBox_RasterOutputPath";
            this.textBox_RasterOutputPath.Size = new System.Drawing.Size(299, 20);
            this.textBox_RasterOutputPath.TabIndex = 3;
            // 
            // simpleButton_RasterInputPath
            // 
            this.simpleButton_RasterInputPath.Location = new System.Drawing.Point(424, 47);
            this.simpleButton_RasterInputPath.Name = "simpleButton_RasterInputPath";
            this.simpleButton_RasterInputPath.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_RasterInputPath.TabIndex = 4;
            this.simpleButton_RasterInputPath.Text = "...";
            this.simpleButton_RasterInputPath.Click += new System.EventHandler(this.simpleButton_RasterInputPath_Click);
            // 
            // simpleButton_RasterOutputPath
            // 
            this.simpleButton_RasterOutputPath.Location = new System.Drawing.Point(424, 118);
            this.simpleButton_RasterOutputPath.Name = "simpleButton_RasterOutputPath";
            this.simpleButton_RasterOutputPath.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_RasterOutputPath.TabIndex = 5;
            this.simpleButton_RasterOutputPath.Text = "...";
            this.simpleButton_RasterOutputPath.Click += new System.EventHandler(this.simpleButton_RasterOutputPath_Click);
            // 
            // simpleButton_RasterTransAndShow
            // 
            this.simpleButton_RasterTransAndShow.Location = new System.Drawing.Point(373, 162);
            this.simpleButton_RasterTransAndShow.Name = "simpleButton_RasterTransAndShow";
            this.simpleButton_RasterTransAndShow.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_RasterTransAndShow.TabIndex = 6;
            this.simpleButton_RasterTransAndShow.Text = "转换并显示";
            this.simpleButton_RasterTransAndShow.Click += new System.EventHandler(this.simpleButton_RasterTransAndShow_Click);
            // 
            // CreateTIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 262);
            this.Controls.Add(this.xtraTabControl1);
            this.Name = "CreateTIN";
            this.Text = "创建TIN";
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage1.PerformLayout();
            this.xtraTabPage2.ResumeLayout(false);
            this.xtraTabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_InputPath.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_OutputPath.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_RasterDataInput.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_RasterOutputPath.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton simpleButton_FeatureTransferAndShow;
        private DevExpress.XtraEditors.SimpleButton simpleButton_OutputPath;
        private DevExpress.XtraEditors.SimpleButton button_InputPath;
        private DevExpress.XtraEditors.TextEdit textBox_OutputPath;
        private DevExpress.XtraEditors.TextEdit textBox_InputPath;
        private DevExpress.XtraEditors.SimpleButton simpleButton_RasterTransAndShow;
        private DevExpress.XtraEditors.SimpleButton simpleButton_RasterOutputPath;
        private DevExpress.XtraEditors.SimpleButton simpleButton_RasterInputPath;
        private DevExpress.XtraEditors.TextEdit textBox_RasterOutputPath;
        private DevExpress.XtraEditors.TextEdit textBox_RasterDataInput;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}