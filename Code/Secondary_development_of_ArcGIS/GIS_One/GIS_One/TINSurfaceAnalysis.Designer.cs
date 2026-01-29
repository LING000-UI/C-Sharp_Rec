
namespace GIS_One
{
    partial class TINSurfaceAnalysis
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
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxEdit_Layer = new DevExpress.XtraEditors.ComboBoxEdit();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.memoEdit_ResultShow = new DevExpress.XtraEditors.MemoEdit();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.label2 = new System.Windows.Forms.Label();
            this.textEdit_Height = new DevExpress.XtraEditors.TextEdit();
            this.simpleButton_Volumn = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_ProjectArea = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_SurfaceArea = new DevExpress.XtraEditors.SimpleButton();
            this.radioGroup_SelectBasicface = new DevExpress.XtraEditors.RadioGroup();
            this.simpleButton_Clear = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_Close = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit_ResultShow.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Height.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup_SelectBasicface.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "输入文件";
            // 
            // comboBoxEdit_Layer
            // 
            this.comboBoxEdit_Layer.Location = new System.Drawing.Point(107, 51);
            this.comboBoxEdit_Layer.Name = "comboBoxEdit_Layer";
            this.comboBoxEdit_Layer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_Layer.Size = new System.Drawing.Size(281, 20);
            this.comboBoxEdit_Layer.TabIndex = 1;
            this.comboBoxEdit_Layer.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_Layer_SelectedIndexChanged);
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(22, 118);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(366, 23);
            this.simpleButton1.TabIndex = 2;
            this.simpleButton1.Text = "集合属性计算";
            // 
            // memoEdit_ResultShow
            // 
            this.memoEdit_ResultShow.Location = new System.Drawing.Point(22, 300);
            this.memoEdit_ResultShow.Name = "memoEdit_ResultShow";
            this.memoEdit_ResultShow.Size = new System.Drawing.Size(366, 175);
            this.memoEdit_ResultShow.TabIndex = 4;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Location = new System.Drawing.Point(22, 278);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(366, 23);
            this.simpleButton2.TabIndex = 5;
            this.simpleButton2.Text = "结果显示";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 179);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 14);
            this.label2.TabIndex = 6;
            this.label2.Text = "基础面高度";
            // 
            // textEdit_Height
            // 
            this.textEdit_Height.Location = new System.Drawing.Point(107, 176);
            this.textEdit_Height.Name = "textEdit_Height";
            this.textEdit_Height.Size = new System.Drawing.Size(154, 20);
            this.textEdit_Height.TabIndex = 7;
            // 
            // simpleButton_Volumn
            // 
            this.simpleButton_Volumn.Location = new System.Drawing.Point(313, 161);
            this.simpleButton_Volumn.Name = "simpleButton_Volumn";
            this.simpleButton_Volumn.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Volumn.TabIndex = 8;
            this.simpleButton_Volumn.Text = "体积";
            this.simpleButton_Volumn.Click += new System.EventHandler(this.simpleButton_Volumn_Click);
            // 
            // simpleButton_ProjectArea
            // 
            this.simpleButton_ProjectArea.Location = new System.Drawing.Point(313, 210);
            this.simpleButton_ProjectArea.Name = "simpleButton_ProjectArea";
            this.simpleButton_ProjectArea.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_ProjectArea.TabIndex = 9;
            this.simpleButton_ProjectArea.Text = "投影面积";
            this.simpleButton_ProjectArea.Click += new System.EventHandler(this.simpleButton_ProjectArea_Click);
            // 
            // simpleButton_SurfaceArea
            // 
            this.simpleButton_SurfaceArea.Location = new System.Drawing.Point(313, 249);
            this.simpleButton_SurfaceArea.Name = "simpleButton_SurfaceArea";
            this.simpleButton_SurfaceArea.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_SurfaceArea.TabIndex = 10;
            this.simpleButton_SurfaceArea.Text = "表面积";
            this.simpleButton_SurfaceArea.Click += new System.EventHandler(this.simpleButton_SurfaceArea_Click);
            // 
            // radioGroup_SelectBasicface
            // 
            this.radioGroup_SelectBasicface.Location = new System.Drawing.Point(22, 210);
            this.radioGroup_SelectBasicface.Name = "radioGroup_SelectBasicface";
            this.radioGroup_SelectBasicface.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "基础面之上"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(null, "基础面之下")});
            this.radioGroup_SelectBasicface.Size = new System.Drawing.Size(239, 62);
            this.radioGroup_SelectBasicface.TabIndex = 11;
            this.radioGroup_SelectBasicface.SelectedIndexChanged += new System.EventHandler(this.radioGroup_SelectBasicface_SelectedIndexChanged);
            // 
            // simpleButton_Clear
            // 
            this.simpleButton_Clear.Location = new System.Drawing.Point(40, 488);
            this.simpleButton_Clear.Name = "simpleButton_Clear";
            this.simpleButton_Clear.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Clear.TabIndex = 12;
            this.simpleButton_Clear.Text = "清除";
            this.simpleButton_Clear.Click += new System.EventHandler(this.simpleButton_Clear_Click);
            // 
            // simpleButton_Close
            // 
            this.simpleButton_Close.Location = new System.Drawing.Point(283, 487);
            this.simpleButton_Close.Name = "simpleButton_Close";
            this.simpleButton_Close.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Close.TabIndex = 13;
            this.simpleButton_Close.Text = "关闭";
            this.simpleButton_Close.Click += new System.EventHandler(this.simpleButton_Close_Click);
            // 
            // TINSurfaceAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 523);
            this.Controls.Add(this.simpleButton_Close);
            this.Controls.Add(this.simpleButton_Clear);
            this.Controls.Add(this.radioGroup_SelectBasicface);
            this.Controls.Add(this.simpleButton_SurfaceArea);
            this.Controls.Add(this.simpleButton_ProjectArea);
            this.Controls.Add(this.simpleButton_Volumn);
            this.Controls.Add(this.textEdit_Height);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.memoEdit_ResultShow);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.comboBoxEdit_Layer);
            this.Controls.Add(this.label1);
            this.Name = "TINSurfaceAnalysis";
            this.Text = "TIN表面分析";
            this.Load += new System.EventHandler(this.TINSurfaceAnalysis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoEdit_ResultShow.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Height.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroup_SelectBasicface.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_Layer;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.MemoEdit memoEdit_ResultShow;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.TextEdit textEdit_Height;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Volumn;
        private DevExpress.XtraEditors.SimpleButton simpleButton_ProjectArea;
        private DevExpress.XtraEditors.SimpleButton simpleButton_SurfaceArea;
        private DevExpress.XtraEditors.RadioGroup radioGroup_SelectBasicface;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Clear;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Close;
    }
}