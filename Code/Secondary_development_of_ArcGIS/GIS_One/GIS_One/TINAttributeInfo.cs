using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GIS_One
{
    public partial class TINAttributeInfo : DevExpress.XtraEditors.XtraForm
    {
        public TINAttributeInfo()
        {
            InitializeComponent();
        }

        public List<string> layerPaths { get; set; }

        private void TINAttributeInfo_Load(object sender, EventArgs e)
        {
            comboBoxEdit_Layer.Properties.Items.Clear();
            if (layerPaths == null)
            {
                return;
            }

            for (int i = 0; i < layerPaths.Count; i++)
            {
                comboBoxEdit_Layer.Properties.Items.Add(layerPaths[i]);
            }
        }

        public string X { get; set; }
        public string Y { get; set; }
        public string Elevation { get; set; }
        public string Slope { get; set; }
        public string Aspect { get; set; }
        public int layerIndex { get; set; }

        public void ShowInfo()
        {
            textBox_elevation.Text = todouble(Elevation);
            textBox_slope.Text = todouble(Slope);
            textBox_aspect.Text = todouble(Aspect);
            textBox_y.Text = todouble(Y);
            textBox_x.Text = todouble(X);

        }

        public string todouble(string s)
        {
            double f = Convert.ToDouble(s);
            return f.ToString("0.01");
        }

        private void comboBoxEdit_Layer_SelectedIndexChanged(object sender, EventArgs e)
        {
            layerIndex = comboBoxEdit_Layer.SelectedIndex;
        }
    }
}