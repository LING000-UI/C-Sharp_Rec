using DevExpress.XtraEditors;
using ESRI.ArcGIS.Analyst3D;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geoprocessing;
using ESRI.ArcGIS.Geoprocessor;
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

namespace GIS_One
{
    public partial class SlopeAndAspect : DevExpress.XtraEditors.XtraForm
    {
        public SlopeAndAspect()
        {
            InitializeComponent();
        }

        public AxSceneControl axSceneControl { get; set; }
        private IScene scene;

        private void SlopeAndAspect_Load(object sender, EventArgs e)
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

        private void simpleButton_SlopeAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                ILayer layer = axSceneControl.Scene.Layer[comboBoxEdit_Layer.SelectedIndex];
                string filepath = getLayerPath(layer);
                if (filepath == null || textBox_Output.Text == null)
                {
                    return;
                }
                string outputPath = textBox_Output.Text;
                ExecuteSlope(filepath, outputPath);
                ShowResult(outputPath);
                MessageBox.Show("生成成功！");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //坡度分析
        private void ExecuteSlope(string input, string output)
        {
            Geoprocessor gp = new Geoprocessor();
            gp.OverwriteOutput = true;
            ESRI.ArcGIS.Analyst3DTools.SurfaceSlope Slope = new ESRI.ArcGIS.Analyst3DTools.SurfaceSlope(input, output);
            IGeoProcessorResult result = gp.Execute(Slope, null) as IGeoProcessorResult;
            if (result.Status != esriJobStatus.esriJobSucceeded)
            {
                MessageBox.Show("Failed to Aspect layer");
            }
        }

        private void simpleButton_SaveResult_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDlg = new SaveFileDialog();
            saveDlg.CheckPathExists = true;
            saveDlg.Filter = "Shapefile (*.shp)|*.shp";
            saveDlg.OverwritePrompt = true;
            saveDlg.Title = "Output Layer";
            saveDlg.RestoreDirectory = true;

            DialogResult dr = saveDlg.ShowDialog();
            if (dr == DialogResult.OK)
            {
                textBox_Output.Text = saveDlg.FileName;
            }

        }



        //坡向分析
        private void ExecuteAspect(string input, string output)
        {
            Geoprocessor gp = new Geoprocessor();
            gp.OverwriteOutput = true;
            ESRI.ArcGIS.Analyst3DTools.SurfaceAspect Aspect = new ESRI.ArcGIS.Analyst3DTools.SurfaceAspect(input, output);
            IGeoProcessorResult result = gp.Execute(Aspect, null) as IGeoProcessorResult;
            if (result.Status != esriJobStatus.esriJobSucceeded)
            {
                MessageBox.Show("Failed to Aspect layer");
            }
        }

        private void simpleButton_AspectAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                ILayer layer = axSceneControl.Scene.Layer[comboBoxEdit_Layer.SelectedIndex];
                string filepath = getLayerPath(layer);
                if (filepath == null || textBox_Output.Text == null)
                {
                    return;
                }
                string outputPath = textBox_Output.Text;
                ExecuteAspect(filepath, outputPath);
                ShowResult(outputPath);
                MessageBox.Show("生成成功！");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        //显示结果
        private void ShowResult(string filepath)
        {
            FileInfo fileinfo = new FileInfo(filepath);
            string path = fileinfo.DirectoryName;
            string filename = System.IO.Path.GetFileName(filepath);
            IWorkspaceFactory pWSF = new ESRI.ArcGIS.DataSourcesFile.ShapefileWorkspaceFactoryClass();
            IWorkspace pWS = pWSF.OpenFromFile(path, 0);
            IFeatureWorkspace pFWS = pWS as IFeatureWorkspace;
            IFeatureClass pFC = pFWS.OpenFeatureClass(filename);
            IFeatureLayer pFLayer = new FeatureLayerClass();
            pFLayer.FeatureClass = pFC;
            pFLayer.Name = pFC.AliasName;
            ILayer pLayer = pFLayer as ILayer;
            axSceneControl.Scene.AddLayer(pLayer, true);
            axSceneControl.SceneGraph.RefreshViewers();
        }

        private static string getLayerPath(ILayer pLayer)
        {
            IDatasetName pDatasetName = (pLayer as IDataLayer2).DataSourceName as IDatasetName;
            IWorkspaceName pWorkspaceName = pDatasetName.WorkspaceName;
            return pWorkspaceName.PathName + "\\" + pLayer.Name;
        }

        private void simpleButton_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}