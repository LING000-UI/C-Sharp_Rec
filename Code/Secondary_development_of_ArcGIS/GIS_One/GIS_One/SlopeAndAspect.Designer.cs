
namespace GIS_One
{
    partial class SlopeAndAspect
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
            this.simpleButton_AspectAnalysis = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_SlopeAnalysis = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton3 = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_SaveResult = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBoxEdit_Layer = new DevExpress.XtraEditors.ComboBoxEdit();
            this.textBox_Output = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_Output.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButton_AspectAnalysis
            // 
            this.simpleButton_AspectAnalysis.Location = new System.Drawing.Point(293, 197);
            this.simpleButton_AspectAnalysis.Name = "simpleButton_AspectAnalysis";
            this.simpleButton_AspectAnalysis.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_AspectAnalysis.TabIndex = 0;
            this.simpleButton_AspectAnalysis.Text = "坡向分析";
            this.simpleButton_AspectAnalysis.Click += new System.EventHandler(this.simpleButton_AspectAnalysis_Click);
            // 
            // simpleButton_SlopeAnalysis
            // 
            this.simpleButton_SlopeAnalysis.Location = new System.Drawing.Point(141, 197);
            this.simpleButton_SlopeAnalysis.Name = "simpleButton_SlopeAnalysis";
            this.simpleButton_SlopeAnalysis.Size = new System.Drawing.Size(76, 23);
            this.simpleButton_SlopeAnalysis.TabIndex = 1;
            this.simpleButton_SlopeAnalysis.Text = "坡度分析";
            this.simpleButton_SlopeAnalysis.Click += new System.EventHandler(this.simpleButton_SlopeAnalysis_Click);
            // 
            // simpleButton3
            // 
            this.simpleButton3.Location = new System.Drawing.Point(451, 197);
            this.simpleButton3.Name = "simpleButton3";
            this.simpleButton3.Size = new System.Drawing.Size(75, 23);
            this.simpleButton3.TabIndex = 2;
            this.simpleButton3.Text = "关闭";
            // 
            // simpleButton_SaveResult
            // 
            this.simpleButton_SaveResult.Location = new System.Drawing.Point(499, 119);
            this.simpleButton_SaveResult.Name = "simpleButton_SaveResult";
            this.simpleButton_SaveResult.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_SaveResult.TabIndex = 3;
            this.simpleButton_SaveResult.Text = "...";
            this.simpleButton_SaveResult.Click += new System.EventHandler(this.simpleButton_SaveResult_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 14);
            this.label1.TabIndex = 5;
            this.label1.Text = "保存路径";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 14);
            this.label2.TabIndex = 6;
            this.label2.Text = "选择图层";
            // 
            // comboBoxEdit_Layer
            // 
            this.comboBoxEdit_Layer.Location = new System.Drawing.Point(113, 49);
            this.comboBoxEdit_Layer.Name = "comboBoxEdit_Layer";
            this.comboBoxEdit_Layer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_Layer.Size = new System.Drawing.Size(461, 20);
            this.comboBoxEdit_Layer.TabIndex = 7;
            // 
            // textBox_Output
            // 
            this.textBox_Output.Location = new System.Drawing.Point(113, 120);
            this.textBox_Output.Name = "textBox_Output";
            this.textBox_Output.Size = new System.Drawing.Size(366, 20);
            this.textBox_Output.TabIndex = 8;
            // 
            // SlopeAndAspect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(606, 267);
            this.Controls.Add(this.textBox_Output);
            this.Controls.Add(this.comboBoxEdit_Layer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.simpleButton_SaveResult);
            this.Controls.Add(this.simpleButton3);
            this.Controls.Add(this.simpleButton_SlopeAnalysis);
            this.Controls.Add(this.simpleButton_AspectAnalysis);
            this.Name = "SlopeAndAspect";
            this.Text = "TIN坡度坡向分析";
            this.Load += new System.EventHandler(this.SlopeAndAspect_Load);
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_Output.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton simpleButton_AspectAnalysis;
        private DevExpress.XtraEditors.SimpleButton simpleButton_SlopeAnalysis;
        private DevExpress.XtraEditors.SimpleButton simpleButton3;
        private DevExpress.XtraEditors.SimpleButton simpleButton_SaveResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_Layer;
        private DevExpress.XtraEditors.TextEdit textBox_Output;
    }
}