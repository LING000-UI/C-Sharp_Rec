using DevExpress.XtraEditors;
using ESRI.ArcGIS.Analyst3D;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.DataSourcesFile;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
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
    public partial class CreateTIN : DevExpress.XtraEditors.XtraForm
    {
        public CreateTIN()
        {
            InitializeComponent();
        }


        public AxSceneControl axSceneControl { get; set; }

        private IFeatureLayer pFeatureLayer;
        private IFeatureClass pFeatureClass;

        private void button_InputPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "打开Shp点图层文件";
            openFileDialog.Filter = "Shape文件(*.shp)|*.shp";
            openFileDialog.ShowDialog();
            textBox_InputPath.Text = openFileDialog.FileName;

            string path;
            string filname;

            FileInfo fileinfo = new FileInfo(textBox_InputPath.Text);
            path = fileinfo.DirectoryName;
            filname = System.IO.Path.GetFileName(textBox_InputPath.Text);
            try
            {
                IWorkspaceFactory pWSF = new ShapefileWorkspaceFactory();
                IWorkspace pWS = pWSF.OpenFromFile(path, 0);
                IFeatureWorkspace pFWS = pWS as IFeatureWorkspace;
                pFeatureClass = pFWS.OpenFeatureClass(filname);
                pFeatureLayer = new FeatureLayerClass();
                pFeatureLayer.FeatureClass = pFeatureClass;
                pFeatureLayer.Name = pFeatureClass.AliasName;
                ILayer layer = pFeatureLayer as ILayer;
                axSceneControl.Scene.AddLayer(layer, false);
            }
            catch
            {
                MessageBox.Show("Error");
            }

        }

        private void simpleButton_OutputPath_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveTIN = new SaveFileDialog();
            saveTIN.Title = "选择TIN文件保存路径";
            saveTIN.Filter = "TIN(*.tin)|*.tin|All files (*.*)|*.*";
            saveTIN.RestoreDirectory = true;

            if (saveTIN.ShowDialog() == DialogResult.OK)
            {
                textBox_OutputPath.Text = saveTIN.FileName;
            }

        }

        private void simpleButton_FeatureTransferAndShow_Click(object sender, EventArgs e)
        {
            try
            {
                string path = textBox_OutputPath.Text.ToString();
                if (path == "" || path == null)
                {
                    MessageBox.Show("结果保存路径不能为空！！");
                    return;
                }
                CreateTinFromFeature(pFeatureClass, path);
                this.Close();
            }
            catch { }

        }


        //矢量数据创建TIN
        public void CreateTinFromFeature(IFeatureClass featureclass, string savepath)
        {
            IGeoDataset pGeodataset = featureclass as IGeoDataset;
            IEnvelope extent = pGeodataset.Extent;
            extent.SpatialReference = pGeodataset.SpatialReference;

            IFields fields = featureclass.Fields;
            IField heightfield = fields.get_Field(4);

            ITinEdit tinedit = new TinClass();
            tinedit.InitNew(extent);

            try
            {
                tinedit.AddFromFeatureClass(featureclass, null, heightfield, null, esriTinSurfaceType.esriTinMassPoint);
            }
            catch
            {
                MessageBox.Show("创建TIN失败");
            }

            tinedit.SaveAs(savepath);
            tinedit.StopEditing(false);

            AddTinData(savepath);
        }

        //添加并显示
        public void AddTinData(string path)
        {
            IWorkspaceFactory pWSF = new TinWorkspaceFactory();
            ITinWorkspace TinWS;
            ITin tin;
            FileInfo fileinfo = new FileInfo(path);
            if (pWSF.IsWorkspace(fileinfo.DirectoryName))
            {
                TinWS = pWSF.OpenFromFile(fileinfo.DirectoryName, 0) as ITinWorkspace;
                tin = TinWS.OpenTin(fileinfo.Name);
                ITinLayer tinlayer = new TinLayerClass();
                tinlayer.Dataset = tin;
                tinlayer.Name = fileinfo.Name;      //给图层添上名字
                ILayer layer = tinlayer as ILayer;
                axSceneControl.Scene.AddLayer(layer, true);
                axSceneControl.SceneGraph.RefreshViewers();
            }
        }



        /// <summary>
        /// 栅格数据转TIN
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>



        private void simpleButton_RasterOutputPath_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveTIN = new SaveFileDialog();
            saveTIN.Title = "选择TIN文件保存路径";
            saveTIN.Filter = "TIN(*.tin)|*.tin|All files (*.*)|*.*";
            saveTIN.RestoreDirectory = true;

            if (saveTIN.ShowDialog() == DialogResult.OK)
            {
                textBox_RasterOutputPath.Text = saveTIN.FileName;
            }

        }

        private void simpleButton_RasterInputPath_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "打开.tif文件";
            openFileDialog.Filter = ".tif文件(*.tif)|*.tif|PNG(*.png)|*.png";
            openFileDialog.ShowDialog();
            textBox_RasterDataInput.Text = openFileDialog.FileName;

            ILayer layer = GetDEMLayer(textBox_RasterDataInput.Text);
            ISceneGraph pSceneGraph = this.axSceneControl.SceneGraph;
            pSceneGraph.Scene.AddLayer(layer);
            pSceneGraph.RefreshViewers();

        }





        //获取DEM图层
        private ILayer GetDEMLayer(string path)
        {
            ILayer layer;
            IRasterLayer rasterLayer = null;
            IWorkspaceFactory rasterWorkspaceFactory = new RasterWorkspaceFactoryClass();
            IRasterWorkspace rasterWorkspace;
            FileInfo file = new FileInfo(path);
            if (rasterWorkspaceFactory.IsWorkspace(file.DirectoryName))
            {
                rasterWorkspace = rasterWorkspaceFactory.OpenFromFile(file.DirectoryName, 0) as IRasterWorkspace;
                IRasterDataset rasterDataset = rasterWorkspace.OpenRasterDataset(file.Name);
                rasterLayer = new RasterLayerClass();
                rasterLayer.CreateFromDataset(rasterDataset);

            }
            layer = rasterLayer as ILayer;
            return layer;
        }

        //由栅格数据创建TIN
        public void CreateTinFromRaster(IRaster raster, string savepath)
        {
            double m_zTolerance = 0.001;
            IGeoDataset pGeoData = raster as IGeoDataset;
            IEnvelope pExtent = pGeoData.Extent;
            IRasterBandCollection pRasBC = raster as IRasterBandCollection;
            IRasterBand pRasBand = pRasBC.Item(0);
            IRawPixels pRawPixels = pRasBand as IRawPixels;
            IRasterProps pProps = pRawPixels as IRasterProps;

            int iWid = pProps.Width;
            int iHei = pProps.Height;

            double w = iWid / 1000.0f;
            double h = iHei / 1000.0f;

            IPnt pBlockSize = new DblPntClass();
            bool IterationFlag;

            if (w < 1 && h < 1) //横纵都小于1000个像素
            {
                pBlockSize.X = iWid;
                pBlockSize.Y = iHei;
                IterationFlag = false;
            }
            else
            {
                pBlockSize.X = 1001.0f;
                pBlockSize.Y = 1001.0f;
                IterationFlag = true;
            }

            double cellsize = 0.0f;     //栅格大小
            IPnt pPnt1 = pProps.MeanCellSize(); //栅格平均大小
            cellsize = pPnt1.X;

            ITinEdit pTinEdit = new TinClass() as ITinEdit;
            pTinEdit.InitNew(pExtent);

            ISpatialReference pSpatial = pGeoData.SpatialReference;
            pExtent.SpatialReference = pSpatial;

            IPnt pOrigin = new DblPntClass();
            IPnt pPixelBlockOrigin = new DblPntClass();

            //栅格左上角像素中心坐标
            double bX = pBlockSize.X;
            double bY = pBlockSize.Y;

            pBlockSize.SetCoords(bX, bY);
            IPixelBlock pPixelBlock = pRawPixels.CreatePixelBlock(pBlockSize);

            object nodata = pProps.NoDataValue;     //无值标记
            ITinAdvanced2 pTinNodeCount = pTinEdit as ITinAdvanced2;
            int nodeCount = pTinNodeCount.NodeCount;

            object vtMissing = Type.Missing;

            object vPixels = null;      //格子
            if (IterationFlag)   //当为一个处理单元格子时
            {
                pPixelBlockOrigin.SetCoords(0.0f, 0.0f);
                pRawPixels.Read(pPixelBlockOrigin, pPixelBlock);

                vPixels = pPixelBlock.get_SafeArray(0);
                double xMin = pExtent.XMin;
                double yMax = pExtent.YMax;
                pOrigin.X = xMin + cellsize / 2;
                pOrigin.Y = yMax - cellsize / 2;
                bX = pOrigin.X;
                bY = pOrigin.Y;

                pTinEdit.AddFromPixelBlock(bX, bY, cellsize, cellsize, nodata, vPixels, m_zTolerance, ref vtMissing, out vtMissing);
            }
            else  //当有多个处理单元格时，依次循环处理每个单元格
            {
                int i = 0, j = 0, count = 0;
                int FirstGoNodeCount = 0;
                while (nodeCount != FirstGoNodeCount)
                {
                    count++;
                    nodeCount = pTinNodeCount.NodeCount;
                    //依次循环处理
                    for (i = 0; i < h + 1; i++)
                    {
                        for (j = 0; j < w + 1; j++)
                        {
                            double bX1, bY1, xMin1, yMax1;
                            bX1 = pBlockSize.X;
                            bY1 = pBlockSize.Y;

                            pPixelBlockOrigin.SetCoords(j * bX1, i * bY1);
                            pRawPixels.Read(pPixelBlockOrigin, pPixelBlock);
                            vPixels = pPixelBlock.get_SafeArray(0);

                            xMin1 = pExtent.XMin;
                            yMax1 = pExtent.YMax;

                            bX1 = pBlockSize.X;
                            bY1 = pBlockSize.Y;

                            pOrigin.X = xMin1 + j * bX1 * cellsize + cellsize / 2.0f;
                            pOrigin.Y = yMax1 + i * bY1 * cellsize - cellsize / 2.0f;

                            bX1 = pOrigin.X;
                            bY1 = pOrigin.Y;

                            pTinEdit.AddFromPixelBlock(bX1, bY1, cellsize, cellsize, nodata, vPixels, m_zTolerance, ref vtMissing, out vtMissing);

                            FirstGoNodeCount = pTinNodeCount.NodeCount;
                        }
                    }
                }
            }

            //保存TIN文件
            pTinEdit.SaveAs(savepath);
            pTinEdit.StopEditing(true);
            MessageBox.Show("转换完成", "消息");
            AddTinData(savepath);
        }

        private void simpleButton_RasterTransAndShow_Click(object sender, EventArgs e)
        {
            try
            {
                string path = textBox_RasterOutputPath.Text.ToString();
                if (path == "" || path == null)
                {
                    MessageBox.Show("结果保存路径不能为空！！");
                    return;
                }
                IScene scene = axSceneControl.Scene;
                IRaster raster = null;
                for (int i = 0; i < scene.LayerCount; i++)
                {
                    ILayer lyr = scene.get_Layer(i);
                    if (lyr is IRasterLayer)
                    {
                        IRasterLayer rLayer = lyr as IRasterLayer;
                        raster = rLayer.Raster;
                        break;
                    }
                }

                CreateTinFromRaster(raster, path);
                this.Close();
            }
            catch { }

        }
    }
}