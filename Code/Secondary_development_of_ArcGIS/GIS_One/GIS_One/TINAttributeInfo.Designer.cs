
namespace GIS_One
{
    partial class TINAttributeInfo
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
            this.btn1 = new System.Windows.Forms.Label();
            this.btn2 = new System.Windows.Forms.Label();
            this.btn3 = new System.Windows.Forms.Label();
            this.btyn4 = new System.Windows.Forms.Label();
            this.btn74 = new System.Windows.Forms.Label();
            this.comboBoxEdit_Layer = new DevExpress.XtraEditors.ComboBoxEdit();
            this.textBox_x = new DevExpress.XtraEditors.TextEdit();
            this.textBox_y = new DevExpress.XtraEditors.TextEdit();
            this.textBox_aspect = new DevExpress.XtraEditors.TextEdit();
            this.textBox_slope = new DevExpress.XtraEditors.TextEdit();
            this.textBox_elevation = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_x.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_y.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_aspect.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_slope.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_elevation.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 14);
            this.label1.TabIndex = 0;
            this.label1.Text = "选择图层：";
            // 
            // btn1
            // 
            this.btn1.AutoSize = true;
            this.btn1.Location = new System.Drawing.Point(33, 116);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(14, 14);
            this.btn1.TabIndex = 1;
            this.btn1.Text = "X";
            // 
            // btn2
            // 
            this.btn2.AutoSize = true;
            this.btn2.Location = new System.Drawing.Point(33, 181);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(15, 14);
            this.btn2.TabIndex = 2;
            this.btn2.Text = "Y";
            // 
            // btn3
            // 
            this.btn3.AutoSize = true;
            this.btn3.Location = new System.Drawing.Point(33, 238);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(31, 14);
            this.btn3.TabIndex = 3;
            this.btn3.Text = "坡向";
            // 
            // btyn4
            // 
            this.btyn4.AutoSize = true;
            this.btyn4.Location = new System.Drawing.Point(33, 295);
            this.btyn4.Name = "btyn4";
            this.btyn4.Size = new System.Drawing.Size(31, 14);
            this.btyn4.TabIndex = 4;
            this.btyn4.Text = "坡度";
            // 
            // btn74
            // 
            this.btn74.AutoSize = true;
            this.btn74.Location = new System.Drawing.Point(33, 350);
            this.btn74.Name = "btn74";
            this.btn74.Size = new System.Drawing.Size(31, 14);
            this.btn74.TabIndex = 5;
            this.btn74.Text = "高程";
            // 
            // comboBoxEdit_Layer
            // 
            this.comboBoxEdit_Layer.Location = new System.Drawing.Point(117, 57);
            this.comboBoxEdit_Layer.Name = "comboBoxEdit_Layer";
            this.comboBoxEdit_Layer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEdit_Layer.Size = new System.Drawing.Size(100, 20);
            this.comboBoxEdit_Layer.TabIndex = 6;
            this.comboBoxEdit_Layer.SelectedIndexChanged += new System.EventHandler(this.comboBoxEdit_Layer_SelectedIndexChanged);
            // 
            // textBox_x
            // 
            this.textBox_x.Location = new System.Drawing.Point(117, 116);
            this.textBox_x.Name = "textBox_x";
            this.textBox_x.Size = new System.Drawing.Size(100, 20);
            this.textBox_x.TabIndex = 7;
            // 
            // textBox_y
            // 
            this.textBox_y.Location = new System.Drawing.Point(117, 178);
            this.textBox_y.Name = "textBox_y";
            this.textBox_y.Size = new System.Drawing.Size(100, 20);
            this.textBox_y.TabIndex = 8;
            // 
            // textBox_aspect
            // 
            this.textBox_aspect.Location = new System.Drawing.Point(117, 238);
            this.textBox_aspect.Name = "textBox_aspect";
            this.textBox_aspect.Size = new System.Drawing.Size(100, 20);
            this.textBox_aspect.TabIndex = 9;
            // 
            // textBox_slope
            // 
            this.textBox_slope.Location = new System.Drawing.Point(117, 295);
            this.textBox_slope.Name = "textBox_slope";
            this.textBox_slope.Size = new System.Drawing.Size(100, 20);
            this.textBox_slope.TabIndex = 10;
            // 
            // textBox_elevation
            // 
            this.textBox_elevation.Location = new System.Drawing.Point(117, 343);
            this.textBox_elevation.Name = "textBox_elevation";
            this.textBox_elevation.Size = new System.Drawing.Size(100, 20);
            this.textBox_elevation.TabIndex = 11;
            // 
            // TINAttributeInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 411);
            this.Controls.Add(this.textBox_elevation);
            this.Controls.Add(this.textBox_slope);
            this.Controls.Add(this.textBox_aspect);
            this.Controls.Add(this.textBox_y);
            this.Controls.Add(this.textBox_x);
            this.Controls.Add(this.comboBoxEdit_Layer);
            this.Controls.Add(this.btn74);
            this.Controls.Add(this.btyn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.label1);
            this.Name = "TINAttributeInfo";
            this.Text = "TIN属性查看";
            this.Load += new System.EventHandler(this.TINAttributeInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEdit_Layer.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_x.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_y.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_aspect.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_slope.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textBox_elevation.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label btn1;
        private System.Windows.Forms.Label btn2;
        private System.Windows.Forms.Label btn3;
        private System.Windows.Forms.Label btyn4;
        private System.Windows.Forms.Label btn74;
        private DevExpress.XtraEditors.ComboBoxEdit comboBoxEdit_Layer;
        private DevExpress.XtraEditors.TextEdit textBox_x;
        private DevExpress.XtraEditors.TextEdit textBox_y;
        private DevExpress.XtraEditors.TextEdit textBox_aspect;
        private DevExpress.XtraEditors.TextEdit textBox_slope;
        private DevExpress.XtraEditors.TextEdit textBox_elevation;
    }
}