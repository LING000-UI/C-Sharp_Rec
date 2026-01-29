using DevExpress.XtraEditors;
using ESRI.ArcGIS.Analyst3D;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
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
    public partial class TINSurfaceAnalysis : DevExpress.XtraEditors.XtraForm
    {
        public TINSurfaceAnalysis()
        {
            InitializeComponent();
        }

        public AxSceneControl axSceneControl { get; set; }
        private IScene scene;

        private void TINSurfaceAnalysis_Load(object sender, EventArgs e)
        {
            comboBoxEdit_Layer.Properties.Items.Clear();
            scene = axSceneControl.Scene;
            if (scene == null)
            {
                return;
            }

            for (int i = 0; i < scene.LayerCount; i++)
            {
                comboBoxEdit_Layer.Properties.Items.Add(scene.Layer[i].Name);
            }
        }

        //全局变量
        private ILayer layer;
        private ITinLayer tinlayer;
        private ITin tin;
        private ISurface surface;
        private IPoint point;
        private double volume;
        private double zfactor;
        private bool reftype = true;

        private void simpleButton_Volumn_Click(object sender, EventArgs e)
        {
            zfactor = Convert.ToDouble(textEdit_Height.Text);
            if (reftype)
            {
                volume = surface.GetVolume(zfactor, esriPlaneReferenceType.esriPlaneReferenceAbove);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之上的体积为:\r\n" + volume.ToString() + "\r\n";
            }
            else
            {
                volume = surface.GetVolume(zfactor, esriPlaneReferenceType.esriPlaneReferenceBelow);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之下的体积为:\r\n" + volume.ToString() + "\r\n";
            }
        }

        private void comboBoxEdit_Layer_SelectedIndexChanged(object sender, EventArgs e)
        {
            //获取TIN图层，并得到TIN表面
            layer = axSceneControl.Scene.get_Layer(comboBoxEdit_Layer.SelectedIndex);       //根据选择的索引来确定图层
            tinlayer = layer as ITinLayer;
            tin = tinlayer.Dataset;
            surface = tin as ISurface;
        }

        private void radioGroup_SelectBasicface_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (radioGroup_SelectBasicface.SelectedIndex == 0)
            {
                reftype = true;
            }
            else
            {
                reftype = false;
            }
        }

        private void simpleButton_ProjectArea_Click(object sender, EventArgs e)
        {
            zfactor = Convert.ToDouble(textEdit_Height.Text);
            if (reftype)
            {
                volume = surface.GetProjectedArea(zfactor, esriPlaneReferenceType.esriPlaneReferenceAbove);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之上的投影面积积为:\r\n" + volume.ToString() + "\r\n";
            }
            else
            {
                volume = surface.GetProjectedArea(zfactor, esriPlaneReferenceType.esriPlaneReferenceBelow);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之下的投影面积为:\r\n" + volume.ToString() + "\r\n";
            }

        }

        private void simpleButton_SurfaceArea_Click(object sender, EventArgs e)
        {
            if (reftype)
            {
                volume = surface.GetSurfaceArea(zfactor, esriPlaneReferenceType.esriPlaneReferenceAbove);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之上的表面积积为:\r\n" + volume.ToString() + "\r\n";
            }
            else
            {
                volume = surface.GetSurfaceArea(zfactor, esriPlaneReferenceType.esriPlaneReferenceBelow);
                memoEdit_ResultShow.Text += "在面高度" + zfactor.ToString() + "之下的表面积为:\r\n" + volume.ToString() + "\r\n";
            }
        }

        private void simpleButton_Clear_Click(object sender, EventArgs e)
        {
            memoEdit_ResultShow.Text = "";
        }

        private void simpleButton_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}