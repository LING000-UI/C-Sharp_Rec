using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geometry;
using ESRI.ArcGIS.SystemUI;
//以下三个都为库，手动添加

using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Analyst3D;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.Output;
using ESRI.ArcGIS.esriSystem;

namespace GIS_One
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private MainForm threeD;   //获取父窗体的控件
        public Form1(MainForm threed)  //子窗体的解析函数
        {

            InitializeComponent();
            this.threeD = threed;  //这行代码很重要        
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ISceneGraph scenegraph = threeD.axSceneControl1.SceneGraph;
            //IScene scene = scenegraph.Scene;
            //ILayer layer = scene.get_Layer(0);
            //IRasterLayer pLayer = layer as IRasterLayer;
            //IRasterSurface pSurface = new RasterSurface();
            //IRaster raster = (IRaster)pLayer.Raster;
            //IRasterBandCollection rasterbands = raster as IRasterBandCollection;
            //IRasterBand rasterband = rasterbands.Item(0);
            //pSurface.RasterBand = rasterband;
            //ISurface surface = pSurface as ISurface;
            //ILayerExtensions layerextensions = layer as ILayerExtensions;
            //I3DProperties properties = new Raster3DPropertiesClass();
            //object p3d;
            //for (int i = 0; i < layerextensions.ExtensionCount; i++)
            //{
            //    p3d = layerextensions.get_Extension(i);
            //    if (p3d != null)
            //    {
            //        properties = (I3DProperties)p3d;
            //        break;
            //    }
            //}
            //properties.ZFactor = Convert.ToDouble(comboBox1.Text);
            //properties.BaseOption = esriBaseOption.esriBaseSurface;
            //properties.BaseSurface = surface;
            //properties.Apply3DProperties(layer);
            //threeD.axSceneControl1.SceneGraph.RefreshViewers();
        }

        private void btn_lashen_Click(object sender, EventArgs e)
        {
            try
            {
                ISceneGraph scenegraph = threeD.axSceneControl1.SceneGraph;
                IScene scene = scenegraph.Scene;
                ILayer layer = scene.get_Layer(0);
                IRasterLayer pLayer = layer as IRasterLayer;
                IRasterSurface pSurface = new RasterSurface();
                IRaster raster = (IRaster)pLayer.Raster;
                IRasterBandCollection rasterbands = raster as IRasterBandCollection;
                IRasterBand rasterband = rasterbands.Item(0);
                pSurface.RasterBand = rasterband;
                ISurface surface = pSurface as ISurface;
                ILayerExtensions layerextensions = layer as ILayerExtensions;
                I3DProperties properties = new Raster3DPropertiesClass();
                object p3d;
                for (int i = 0; i < layerextensions.ExtensionCount; i++)
                {
                    p3d = layerextensions.get_Extension(i);
                    if (p3d != null)
                    {
                        properties = (I3DProperties)p3d;
                        break;
                    }
                }
                properties.ZFactor = Convert.ToDouble(comboBox1.Text);
                properties.BaseOption = esriBaseOption.esriBaseSurface;
                properties.BaseSurface = surface;
                properties.Apply3DProperties(layer);
                threeD.axSceneControl1.SceneGraph.RefreshViewers();

                this.Close();


            }
            catch
            {
                return;
            }

        }
    }
}
