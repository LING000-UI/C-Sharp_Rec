
namespace GIS_One
{
    partial class RasterSurfaceAnalysis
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
            this.label2 = new System.Windows.Forms.Label();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage3 = new DevExpress.XtraTab.XtraTabPage();
            this.textEdit_Interval = new DevExpress.XtraEditors.TextEdit();
            this.label4 = new System.Windows.Forms.Label();
            this.simpleButton_Contour = new DevExpress.XtraEditors.SimpleButton();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_Slope = new System.Windows.Forms.Button();
            this.comboBoxEdit_SlopeUnit = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_Aspect = new DevExpress.XtraEditors.SimpleButton();
            this.xtraTabPage4 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_CutFill = new DevExpress.XtraEditors.SimpleButton();
            this.comboBoxEdit_InputAfterDataset = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label5 = new System.Windows.Forms.Label();
            this.xtraTabPage5 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_HillShade = new DevExpress.XtraEditors.SimpleButton();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textEdit_Altitude = new DevExpress.XtraEditors.TextEdit();
            this.textEdit_Azimuth = new DevExpress.XtraEditors.TextEdit();
            this.xtraTabPage6 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_Curvature = new DevExpress.XtraEditors.SimpleButton();
            this.xtraTabPage7 = new DevExpress.XtraTab.XtraTabPage();
            this.simpleButton_Visibility = new System.Windows.Forms.Button();
            this.comboBoxEdit_ObservePoint = new DevExpress.XtraEditors.ComboBoxEdit();
            this.comboBoxEdit_VisibilityType = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textEdit_Output = new System.Windows.Forms.TextBox();
            this.simpleButton_Output = new System.Windows.Forms.Button();
            this.comboBox_InputDataset = new DevExpress.XtraEditors.ComboBoxEdit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Interval.Properties)).BeginInit();
            this.xtraTabPage1.SuspendLayout();
            this.xtraTabPage2.SuspendLayout();
            this.xtraTabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_InputAfterDataset.Properties)).BeginInit();
            this.xtraTabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Altitude.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Azimuth.Properties)).BeginInit();
            this.xtraTabPage6.SuspendLayout();
            this.xtraTabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_ObservePoint.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_VisibilityType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBox_InputDataset.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "输入数据集";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "输出路径";
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 132);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage3;
            this.xtraTabControl1.Size = new System.Drawing.Size(556, 189);
            this.xtraTabControl1.TabIndex = 5;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2,
            this.xtraTabPage3,
            this.xtraTabPage4,
            this.xtraTabPage5,
            this.xtraTabPage6,
            this.xtraTabPage7});
            this.xtraTabControl1.Click += new System.EventHandler(this.xtraTabControl1_Click);
            // 
            // xtraTabPage3
            // 
            this.xtraTabPage3.Controls.Add(this.textEdit_Interval);
            this.xtraTabPage3.Controls.Add(this.label4);
            this.xtraTabPage3.Controls.Add(this.simpleButton_Contour);
            this.xtraTabPage3.Name = "xtraTabPage3";
            this.xtraTabPage3.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage3.Text = "等值线计算";
            // 
            // textEdit_Interval
            // 
            this.textEdit_Interval.Location = new System.Drawing.Point(229, 71);
            this.textEdit_Interval.Name = "textEdit_Interval";
            this.textEdit_Interval.Size = new System.Drawing.Size(147, 20);
            this.textEdit_Interval.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(103, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 14);
            this.label4.TabIndex = 1;
            this.label4.Text = "等值线间距";
            // 
            // simpleButton_Contour
            // 
            this.simpleButton_Contour.Location = new System.Drawing.Point(438, 70);
            this.simpleButton_Contour.Name = "simpleButton_Contour";
            this.simpleButton_Contour.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Contour.TabIndex = 0;
            this.simpleButton_Contour.Text = "确定";
            this.simpleButton_Contour.Click += new System.EventHandler(this.simpleButton_Contour_Click);
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.simpleButton_Slope);
            this.xtraTabPage1.Controls.Add(this.comboBoxEdit_SlopeUnit);
            this.xtraTabPage1.Controls.Add(this.label3);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage1.Text = "坡度";
            // 
            // simpleButton_Slope
            // 
            this.simpleButton_Slope.Location = new System.Drawing.Point(504, 76);
            this.simpleButton_Slope.Name = "simpleButton_Slope";
            this.simpleButton_Slope.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Slope.TabIndex = 3;
            this.simpleButton_Slope.Text = "确定";
            this.simpleButton_Slope.UseVisualStyleBackColor = true;
            this.simpleButton_Slope.Click += new System.EventHandler(this.simpleButton_Slope_Click);
            // 
            // comboBoxEdit_SlopeUnit
            // 
            this.comboBoxEdit_SlopeUnit.FormattingEnabled = true;
            this.comboBoxEdit_SlopeUnit.Items.AddRange(new object[] {
            "坡度"});
            this.comboBoxEdit_SlopeUnit.Location = new System.Drawing.Point(173, 74);
            this.comboBoxEdit_SlopeUnit.Name = "comboBoxEdit_SlopeUnit";
            this.comboBoxEdit_SlopeUnit.Size = new System.Drawing.Size(294, 22);
            this.comboBoxEdit_SlopeUnit.TabIndex = 2;
            this.comboBoxEdit_SlopeUnit.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_SlopeUnit_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(46, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "输出单位";
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.simpleButton_Aspect);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage2.Text = "坡向";
            // 
            // simpleButton_Aspect
            // 
            this.simpleButton_Aspect.Location = new System.Drawing.Point(241, 64);
            this.simpleButton_Aspect.Name = "simpleButton_Aspect";
            this.simpleButton_Aspect.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Aspect.TabIndex = 0;
            this.simpleButton_Aspect.Text = "确定";
            this.simpleButton_Aspect.Click += new System.EventHandler(this.simpleButton_Aspect_Click);
            // 
            // xtraTabPage4
            // 
            this.xtraTabPage4.Controls.Add(this.simpleButton_CutFill);
            this.xtraTabPage4.Controls.Add(this.comboBoxEdit_InputAfterDataset);
            this.xtraTabPage4.Controls.Add(this.label5);
            this.xtraTabPage4.Name = "xtraTabPage4";
            this.xtraTabPage4.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage4.Text = "填挖方";
            // 
            // simpleButton_CutFill
            // 
            this.simpleButton_CutFill.Location = new System.Drawing.Point(431, 70);
            this.simpleButton_CutFill.Name = "simpleButton_CutFill";
            this.simpleButton_CutFill.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_CutFill.TabIndex = 2;
            this.simpleButton_CutFill.Text = "确定";
            this.simpleButton_CutFill.Click += new System.EventHandler(this.simpleButton_CutFill_Click);
            // 
            // comboBoxEdit_InputAfterDataset
            // 
            this.comboBoxEdit_InputAfterDataset.Location = new System.Drawing.Point(212, 71);
            this.comboBoxEdit_InputAfterDataset.Name = "comboBoxEdit_InputAfterDataset";
            this.comboBoxEdit_InputAfterDataset.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_InputAfterDataset.Properties.Items.AddRange(new object[] {
            "填挖之后",
            "填完之前"});
            this.comboBoxEdit_InputAfterDataset.Size = new System.Drawing.Size(169, 20);
            this.comboBoxEdit_InputAfterDataset.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(63, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(115, 14);
            this.label5.TabIndex = 0;
            this.label5.Text = "输入数据集（之后）";
            // 
            // xtraTabPage5
            // 
            this.xtraTabPage5.Controls.Add(this.simpleButton_HillShade);
            this.xtraTabPage5.Controls.Add(this.label7);
            this.xtraTabPage5.Controls.Add(this.label6);
            this.xtraTabPage5.Controls.Add(this.textEdit_Altitude);
            this.xtraTabPage5.Controls.Add(this.textEdit_Azimuth);
            this.xtraTabPage5.Name = "xtraTabPage5";
            this.xtraTabPage5.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage5.Text = "山体阴影";
            // 
            // simpleButton_HillShade
            // 
            this.simpleButton_HillShade.Location = new System.Drawing.Point(354, 66);
            this.simpleButton_HillShade.Name = "simpleButton_HillShade";
            this.simpleButton_HillShade.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_HillShade.TabIndex = 4;
            this.simpleButton_HillShade.Text = "确定";
            this.simpleButton_HillShade.Click += new System.EventHandler(this.simpleButton_HillShade_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(64, 99);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 14);
            this.label7.TabIndex = 3;
            this.label7.Text = "高度角";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(61, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 14);
            this.label6.TabIndex = 2;
            this.label6.Text = "方位角";
            // 
            // textEdit_Altitude
            // 
            this.textEdit_Altitude.Location = new System.Drawing.Point(153, 96);
            this.textEdit_Altitude.Name = "textEdit_Altitude";
            this.textEdit_Altitude.Size = new System.Drawing.Size(150, 20);
            this.textEdit_Altitude.TabIndex = 1;
            // 
            // textEdit_Azimuth
            // 
            this.textEdit_Azimuth.Location = new System.Drawing.Point(153, 46);
            this.textEdit_Azimuth.Name = "textEdit_Azimuth";
            this.textEdit_Azimuth.Size = new System.Drawing.Size(150, 20);
            this.textEdit_Azimuth.TabIndex = 0;
            // 
            // xtraTabPage6
            // 
            this.xtraTabPage6.Controls.Add(this.simpleButton_Curvature);
            this.xtraTabPage6.Name = "xtraTabPage6";
            this.xtraTabPage6.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage6.Text = "曲率计算";
            // 
            // simpleButton_Curvature
            // 
            this.simpleButton_Curvature.Location = new System.Drawing.Point(264, 78);
            this.simpleButton_Curvature.Name = "simpleButton_Curvature";
            this.simpleButton_Curvature.Size = new System.Drawing.Size(100, 23);
            this.simpleButton_Curvature.TabIndex = 0;
            this.simpleButton_Curvature.Text = "确定";
            this.simpleButton_Curvature.Click += new System.EventHandler(this.simpleButton_Curvature_Click);
            // 
            // xtraTabPage7
            // 
            this.xtraTabPage7.Controls.Add(this.simpleButton_Visibility);
            this.xtraTabPage7.Controls.Add(this.comboBoxEdit_ObservePoint);
            this.xtraTabPage7.Controls.Add(this.comboBoxEdit_VisibilityType);
            this.xtraTabPage7.Controls.Add(this.label9);
            this.xtraTabPage7.Controls.Add(this.label8);
            this.xtraTabPage7.Name = "xtraTabPage7";
            this.xtraTabPage7.Size = new System.Drawing.Size(554, 163);
            this.xtraTabPage7.Text = "可视性";
            // 
            // simpleButton_Visibility
            // 
            this.simpleButton_Visibility.Location = new System.Drawing.Point(438, 72);
            this.simpleButton_Visibility.Name = "simpleButton_Visibility";
            this.simpleButton_Visibility.Size = new System.Drawing.Size(84, 23);
            this.simpleButton_Visibility.TabIndex = 4;
            this.simpleButton_Visibility.Text = "确定";
            this.simpleButton_Visibility.UseVisualStyleBackColor = true;
            this.simpleButton_Visibility.Click += new System.EventHandler(this.simpleButton_Visibility_Click);
            // 
            // comboBoxEdit_ObservePoint
            // 
            this.comboBoxEdit_ObservePoint.Location = new System.Drawing.Point(160, 100);
            this.comboBoxEdit_ObservePoint.Name = "comboBoxEdit_ObservePoint";
            this.comboBoxEdit_ObservePoint.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_ObservePoint.Size = new System.Drawing.Size(214, 20);
            this.comboBoxEdit_ObservePoint.TabIndex = 3;
            this.comboBoxEdit_ObservePoint.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_ObservePoint_SelectedIndexChanged);
            // 
            // comboBoxEdit_VisibilityType
            // 
            this.comboBoxEdit_VisibilityType.Location = new System.Drawing.Point(160, 43);
            this.comboBoxEdit_VisibilityType.Name = "comboBoxEdit_VisibilityType";
            this.comboBoxEdit_VisibilityType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_VisibilityType.Properties.Items.AddRange(new object[] {
            "视域分析"});
            this.comboBoxEdit_VisibilityType.Size = new System.Drawing.Size(214, 20);
            this.comboBoxEdit_VisibilityType.TabIndex = 2;
            this.comboBoxEdit_VisibilityType.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_VisibilityType_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(65, 100);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(43, 14);
            this.label9.TabIndex = 1;
            this.label9.Text = "观测点";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(65, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 14);
            this.label8.TabIndex = 0;
            this.label8.Text = "分析类型";
            // 
            // textEdit_Output
            // 
            this.textEdit_Output.Location = new System.Drawing.Point(147, 91);
            this.textEdit_Output.Name = "textEdit_Output";
            this.textEdit_Output.Size = new System.Drawing.Size(255, 22);
            this.textEdit_Output.TabIndex = 8;
            // 
            // simpleButton_Output
            // 
            this.simpleButton_Output.Location = new System.Drawing.Point(439, 94);
            this.simpleButton_Output.Name = "simpleButton_Output";
            this.simpleButton_Output.Size = new System.Drawing.Size(75, 23);
            this.simpleButton_Output.TabIndex = 9;
            this.simpleButton_Output.Text = "...";
            this.simpleButton_Output.UseVisualStyleBackColor = true;
            this.simpleButton_Output.Click += new System.EventHandler(this.simpleButton_Output_Click);
            // 
            // comboBox_InputDataset
            // 
            this.comboBox_InputDataset.Location = new System.Drawing.Point(147, 40);
            this.comboBox_InputDataset.Name = "comboBox_InputDataset";
            this.comboBox_InputDataset.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBox_InputDataset.Size = new System.Drawing.Size(367, 20);
            this.comboBox_InputDataset.TabIndex = 10;
            this.comboBox_InputDataset.SelectedIndexChanged += new System.EventHandler(this.comboBox_InputDataset_SelectedIndexChanged_1);
            // 
            // RasterSurfaceAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 321);
            this.Controls.Add(this.comboBox_InputDataset);
            this.Controls.Add(this.simpleButton_Output);
            this.Controls.Add(this.textEdit_Output);
            this.Controls.Add(this.xtraTabControl1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "RasterSurfaceAnalysis";
            this.Text = "表面分析";
            this.Load += new System.EventHandler(this.RasterSurfaceAnalysis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage3.ResumeLayout(false);
            this.xtraTabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Interval.Properties)).EndInit();
            this.xtraTabPage1.ResumeLayout(false);
            this.xtraTabPage1.PerformLayout();
            this.xtraTabPage2.ResumeLayout(false);
            this.xtraTabPage4.ResumeLayout(false);
            this.xtraTabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_InputAfterDataset.Properties)).EndInit();
            this.xtraTabPage5.ResumeLayout(false);
            this.xtraTabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Altitude.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit_Azimuth.Properties)).EndInit();
            this.xtraTabPage6.ResumeLayout(false);
            this.xtraTabPage7.ResumeLayout(false);
            this.xtraTabPage7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_ObservePoint.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_VisibilityType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBox_InputDataset.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button simpleButton_Slope;
        private System.Windows.Forms.ComboBox comboBoxEdit_SlopeUnit;
        private System.Windows.Forms.TextBox textEdit_Output;
        private System.Windows.Forms.Button simpleButton_Output;
        private DevExpress.XtraEditors.ComboBoxEdit comboBox_InputDataset;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Aspect;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage3;
        private DevExpress.XtraEditors.TextEdit textEdit_Interval;
        private System.Windows.Forms.Label label4;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Contour;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage4;
        private DevExpress.XtraEditors.SimpleButton simpleButton_CutFill;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_InputAfterDataset;
        private System.Windows.Forms.Label label5;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage5;
        private DevExpress.XtraEditors.SimpleButton simpleButton_HillShade;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.TextEdit textEdit_Altitude;
        private DevExpress.XtraEditors.TextEdit textEdit_Azimuth;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage6;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Curvature;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage7;
        private System.Windows.Forms.Button simpleButton_Visibility;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_ObservePoint;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_VisibilityType;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
    }
}