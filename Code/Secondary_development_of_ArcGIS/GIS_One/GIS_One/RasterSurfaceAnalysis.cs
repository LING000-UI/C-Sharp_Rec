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
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.GeoAnalyst;
using ESRI.ArcGIS.Geodatabase;
using System;
using System.Windows.Forms;
using ESRI.ArcGIS.DataSourcesFile;

namespace GIS_One
{
    public partial class RasterSurfaceAnalysis : DevExpress.XtraEditors.XtraForm
    {
        public RasterSurfaceAnalysis()
        {
            InitializeComponent();
        }


        public AxMapControl axMapControl { get; set; }
        IMap pMap;

        private ISurfaceOp2 surfaceOp;       //表面分析操作对象
        private IGeoDataset inputDataset;   //输入数据集
        private IGeoDataset outputDataset;   //输出数据集
        private object Missing = Type.Missing;

        private esriGeoAnalysisSlopeEnum slopeEnum;     //输出单位的形式



        //窗体生成事件
        private void RasterSurfaceAnalysis_Load(object sender, EventArgs e)
        {
            surfaceOp = new RasterSurfaceOpClass();
            pMap = axMapControl.Map;
            if (pMap == null)
                return;
            for (int i = 0; i < pMap.LayerCount; i++)
            {
                comboBox_InputDataset.Properties.Items.Add(pMap.Layer[i].Name);
            }
            for (int i = 0; i < pMap.LayerCount; i++)
            {
                comboBoxEdit_ObservePoint.Properties.Items.Add(pMap.Layer[i].Name);
            }
        }


        private void comboBox_InputDataset_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ILayer pLayer = GetLayerByName(pMap, comboBox_InputDataset.Text);
            IRasterLayer rasLayer = pLayer as IRasterLayer;
            IRaster raster = rasLayer.Raster;
            inputDataset = raster as IGeoDataset;
        }



        ///----------------------------------------------
        private void comboBox_InputDataset_SelectedIndexChanged(object sender, EventArgs e)
        {
            ILayer pLayer = GetLayerByName(pMap, comboBox_InputDataset.Text);
            IRasterLayer rasLayer = pLayer as IRasterLayer;
            IRaster raster = rasLayer.Raster;
            inputDataset = raster as IGeoDataset;
        }
        ///------------------------------------------------














        private void simpleButton_Slope_Click(object sender, EventArgs e)
        {
            outputDataset = surfaceOp.Slope(inputDataset, slopeEnum, ref Missing);
            SaveAndShowRasterDataset(textEdit_Output.Text);
            this.Close();
        }

        private void comboBoxEdit_SlopeUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxEdit_SlopeUnit.SelectedIndex;
            switch (index)
            {
                case 0:
                    slopeEnum = esriGeoAnalysisSlopeEnum.esriGeoAnalysisSlopeDegrees;
                    break;
                case 1:
                    slopeEnum = esriGeoAnalysisSlopeEnum.esriGeoAnalysisSlopePercentrise;
                    break;
            }
        }


        //保存并显示栅格数据集
        private void SaveAndShowRasterDataset(string filePath)
        {
            string directoryPath = System.IO.Path.GetDirectoryName(filePath);
            string fileName = System.IO.Path.GetFileName(filePath);

            IWorkspaceFactory wf = new RasterWorkspaceFactoryClass();
            IWorkspace ws = wf.OpenFromFile(directoryPath, 0) as IWorkspace;
            IConversionOp converop = new RasterConversionOpClass();
            converop.ToRasterDataset(outputDataset, "TIFF", ws, fileName);

            IRasterLayer rlayer = new RasterLayerClass();
            IRaster raster = new Raster();
            raster = outputDataset as IRaster;
            rlayer.CreateFromRaster(raster);       //使用raster对象创建一个rasterLayer对象
            rlayer.Name = fileName;    //设置图层名字
            axMapControl.AddLayer(rlayer);
            axMapControl.Refresh();
        }


        //通过图层名获取图层
        private ILayer GetLayerByName(IMap pMap, string layerName)
        {
            ILayer pLayer = null;
            ILayer tempLayer = null;
            for (int i = 0; i < pMap.LayerCount; i++)
            {
                tempLayer = pMap.Layer[i];
                if (tempLayer.Name.ToUpper() == layerName.ToUpper())
                {
                    pLayer = tempLayer;
                    break;
                }
            }
            return pLayer;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void simpleButton_Output_Click(object sender, EventArgs e)
        {
            SaveFileDialog flg = new SaveFileDialog();
            flg.Title = "保存路径";
            flg.Filter = "TIFF(.tif)|*.tif|ShpFile(.shp)|*.shp";
            flg.ShowDialog();

            textEdit_Output.Text = flg.FileName;
        }

        private void simpleButton_Aspect_Click(object sender, EventArgs e)
        {
            outputDataset = surfaceOp.Aspect(inputDataset);
            SaveAndShowRasterDataset(textEdit_Output.Text);
        }




        // 等值线计算
        //等值线计算
        private void simpleButton_Contour_Click(object sender, EventArgs e)
        {
            double interval = Convert.ToDouble(textEdit_Interval.Text.Trim());
            outputDataset = surfaceOp.Contour(inputDataset, interval, ref Missing);
            SaveAndShowFeatureDataset(textEdit_Output.Text);
        }

        //保存并显示矢量数据集
        private void SaveAndShowFeatureDataset(string filePath)
        {
            string directoryPath = System.IO.Path.GetDirectoryName(filePath);
            string[] fileName = System.IO.Path.GetFileName(filePath).Split('.');

            IWorkspaceFactory wf = new ShapefileWorkspaceFactoryClass();		//要注意一下这里，因为是要保存矢量文件，所以应该创建矢量工作空间工厂对象
            IWorkspace ws = wf.OpenFromFile(directoryPath, 0) as IWorkspace;
            IConversionOp converop = new RasterConversionOpClass();
            converop.ToFeatureData(outputDataset, ESRI.ArcGIS.Geometry.esriGeometryType.esriGeometryPolyline,
                ws, fileName[0]);

            IFeatureClass featureClass = outputDataset as IFeatureClass;
            IFeatureLayer featLayer = new FeatureLayerClass();
            featLayer.FeatureClass = featureClass;
            featLayer.Name = fileName[0];          //设置图层名字
            axMapControl.AddLayer(featLayer);
            axMapControl.Refresh();
        }

        private void xtraTabControl1_Click(object sender, EventArgs e)
        {

        }








        ///填挖方
        /////填挖计算变量
        private IGeoDataset inputAfterDataset = null;
        private void simpleButton_CutFill_Click(object sender, EventArgs e)
        {
            ILayer pLayer = GetLayerByName(pMap, comboBoxEdit_InputAfterDataset.Text);
            if (pLayer == null)
            {
                MessageBox.Show("填完之后的图层不存在！");
                return;
            }
            IRasterLayer rasLayer = pLayer as IRasterLayer;
            IRaster raster = rasLayer.Raster;
            inputAfterDataset = raster as IGeoDataset;

            outputDataset = surfaceOp.CutFill(inputDataset, inputAfterDataset, ref Missing);
            SaveAndShowRasterDataset(textEdit_Output.Text);
        }





        // 山体阴影

        private void simpleButton_HillShade_Click(object sender, EventArgs e)
        {
            double azimuth = Convert.ToDouble(textEdit_Azimuth.Text.Trim());
            double altitude = Convert.ToDouble(textEdit_Altitude.Text.Trim());
            outputDataset = surfaceOp.HillShade(inputDataset, azimuth, altitude, true, ref Missing);
            SaveAndShowRasterDataset(textEdit_Output.Text);
        }

        // 曲率计算

        private void simpleButton_Curvature_Click(object sender, EventArgs e)
        {
            outputDataset = surfaceOp.Curvature(inputDataset, true, true, ref Missing);
            SaveAndShowRasterDataset(textEdit_Output.Text);
        }


        // 视域分析
        //可视性分析
        private IGeoDataset observeDataset;
        private esriGeoAnalysisVisibilityEnum visibilityEnum;



        /// <summary>
        /// 可视性分析
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void simpleButton_Visibility_Click(object sender, EventArgs e)
        {
            outputDataset = surfaceOp.Visibility(inputDataset, observeDataset, visibilityEnum);
            SaveAndShowRasterDataset(textEdit_Output.Text);
        }

        private void comboBoxEdit_ObservePoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            ILayer layer = GetLayerByName(pMap, comboBoxEdit_ObservePoint.Text);
            IFeatureLayer featLayer = layer as IFeatureLayer;
            observeDataset = featLayer.FeatureClass as IGeoDataset;
        }

        private void comboBoxEdit_VisibilityType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxEdit_SlopeUnit.SelectedIndex;
            switch (index)
            {
                case 0:
                    visibilityEnum = esriGeoAnalysisVisibilityEnum.esriGeoAnalysisVisibilityFrequency;
                    break;
                case 1:
                    visibilityEnum = esriGeoAnalysisVisibilityEnum.esriGeoAnalysisVisibilityObservers;
                    break;
            }
        }
    }
}