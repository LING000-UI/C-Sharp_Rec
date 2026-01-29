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
    public partial class RasterStatistics : DevExpress.XtraEditors.XtraForm
    {
        public RasterStatistics()
        {
            InitializeComponent();
        }


        //全局变量
        public AxMapControl axMapControl { get; set; }
        private IMap pMap;

        private IRasterBandCollection bandCol;      //栅格波段的集合
        private double Maximum;//最大值
        private double Mean;//平均值
        private double Median;//中值
        private double Minimum;//最小值
        private double Mode;//最多值
        private double StandardDeviation;//标准差

        private void RasterStatistics_Load(object sender, EventArgs e)
        {
            pMap = axMapControl.Map;
            if (pMap == null)
                return;

            for (int i = 0; i < pMap.LayerCount; i++)
            {
                comboBoxEdit_Layer.Properties.Items.Add(pMap.Layer[i].Name);
            }

        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxEdit_Layer.SelectedItem == null)
                    return;
                IEnumRasterBand enumBand = bandCol.Bands;   //获取波段集合
                IRasterBand rasterBand = enumBand.Next();   //获取单个波段
                while (rasterBand != null)
                {
                    if (rasterBand.Statistics == null) break;
                    IRasterStatistics rasterStatic = rasterBand.Statistics;     //获取栅格波段中的统计器
                    Maximum = rasterStatic.Maximum;
                    Mean = rasterStatic.Mean;
                    Median = rasterStatic.Median;
                    Mode = rasterStatic.Mode;
                    Minimum = rasterStatic.Minimum;
                    StandardDeviation = rasterStatic.StandardDeviation;
                    ShowStaticResult();
                    rasterBand = enumBand.Next();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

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

        private void comboBoxEdit_Layer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ILayer layer = GetLayerByName(pMap, comboBoxEdit_Layer.SelectedItem.ToString());
                IRasterLayer rasterLayer = layer as IRasterLayer;
                IRaster2 raster = rasterLayer.Raster as IRaster2;
                IRasterDataset rd = raster.RasterDataset;
                bandCol = rd as IRasterBandCollection;
            }
            catch
            {
                MessageBox.Show("栅格数据为空，请添加栅格数据！");
            }

        }


        //显示统计结果
        void ShowStaticResult()
        {
            memoEdit_ResultShow.Text += "栅格数据 " + comboBoxEdit_Layer.SelectedItem.ToString() + "统计结果如下：\r\n";
            memoEdit_ResultShow.Text += "所有像元的最小值： " + Minimum.ToString("0.00") + "\r\n";
            memoEdit_ResultShow.Text += "所有像元的最大值： " + Maximum.ToString("0.00") + "\r\n";
            memoEdit_ResultShow.Text += "所有像元的平均值： " + Mean.ToString("0.00") + "\r\n";
            memoEdit_ResultShow.Text += "像元最多的值 ： " + Mode.ToString("0.00") + "\r\n";
            memoEdit_ResultShow.Text += "所有像元的中值： " + Median.ToString("0.00") + "\r\n";
            memoEdit_ResultShow.Text += "所有像元的标准差： " + StandardDeviation.ToString("0.00") + "\r\n";
        }

        private void simpleButton_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void simpleButton_Clear_Click(object sender, EventArgs e)
        {
            memoEdit_ResultShow.Text = "";
        }

        
    }
}