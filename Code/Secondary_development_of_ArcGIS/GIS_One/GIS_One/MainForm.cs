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
using ESRI.ArcGIS.Display;
using ESRI.ArcGIS.SpatialAnalyst;
using ESRI.ArcGIS.GeoAnalyst;

namespace GIS_One
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// ***************************************************************************************************************
        /// </summary>

        private string mapName = "";
        private object folderBrowserDialog1;

        private void leftMapControl_OnViewRefreshed(object sender, IMapControlEvents2_OnViewRefreshedEvent e)
        {
            if (mapName == "axMapControl1")
            {
                axMapControl2.Extent = axMapControl1.Extent;
                axMapControl2.Refresh();
            }
        }

        private void rightMapControl_OnViewRefreshed(object sender, IMapControlEvents2_OnViewRefreshedEvent e)
        {
            if (mapName == "axMapControl2")
            {
                axMapControl1.Extent = axMapControl2.Extent;
                axMapControl2.Refresh();
            }
        }

        private void leftMapControl_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            mapName = (sender as AxMapControl).Name;
        }

        private void rightMapControl_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            mapName = (sender as AxMapControl).Name;
        }
        /// ***************************************************************************************************************






        private void MainForm_Load(object sender, EventArgs e)
        {
            axTOCControl1.SetBuddyControl(axMapControl1);
            axTOCControl2.SetBuddyControl(axMapControl2);
            axTOCControl3.SetBuddyControl(axSceneControl1);





            axMapControl2.Extent = axMapControl1.Extent;
            axMapControl2.Refresh();
        }



        // 打开mxd文件
        private void btn_OpenMxd_Click(object sender, EventArgs e)
        {
            // 构建打开文件控件
            OpenFileDialog ofd = new OpenFileDialog()
            {
                Title = "打开mxd文件",
                Filter = "类型mxd|*.mxd",
                CheckFileExists = true
            };

            //打开文件,同时检查文件是否存在
            ofd.ShowDialog();
            if (ofd.FileName == "") return;

            //利用Mapcontrol控件打开mxd功能实现
            axMapControl1.LoadMxFile(ofd.FileName);
            axMapControl1.Refresh();

            //同时打开第二个mapcontrol控件
            axMapControl2.LoadMxFile(ofd.FileName);
            axMapControl2.Refresh();
        }


        // 打开shp文件
        private void btn_Openshp_Click(object sender, EventArgs e)
        {
            OpenFileDialog OpFileDialog = new OpenFileDialog();//OpenFileDialog：打开文件对话框
            OpFileDialog.Title = "添加矢量数据";
            OpFileDialog.Filter = "(*.shp)|*.shp";//filter：过滤器;"(*.shp)|*.shp":筛掉其他数据，只留下shp数据
            if (OpFileDialog.ShowDialog() == DialogResult.OK)//判断打开的当前选择数据的窗口，有没有点击“确定”按钮
            {
                string fullpath = OpFileDialog.FileName;
                string path = fullpath.Substring(0, fullpath.LastIndexOf("\\"));//从路径fullpath中检索子字符串,从开始截取到最后一个“\”
                string name = fullpath.Substring(fullpath.LastIndexOf("\\") + 1);//从最后一个“\”的后一个开始，到最后（省略不写，默认到最后）


                axMapControl1.AddShapeFile(path, name);//AddShapeFile：加载shp文件的工具
                axMapControl2.AddShapeFile(path, name);//AddShapeFile：加载shp文件的工具
                /*axSceneControl1.AddShapeFile(path, name);*/
                axMapControl1.Refresh();//刷新一下界面
                axMapControl2.Refresh();//刷新一下界面
            }
        }

        // 保存mxd数据
        private void btn_SaveMxd_Click(object sender, EventArgs e)
        {

            string path = axMapControl1.DocumentFilename;
            IMxdContents pMxdContents = axMapControl1.Map as IMxdContents;
            IMapDocument pMapDocument = new MapDocumentClass();
            if (File.Exists(path))
            {
                pMapDocument.Open(path, "");
                pMapDocument.ReplaceContents(pMxdContents);
                pMapDocument.Save(true, true);
            }
        }

        // 退出Map
        private void btn_exitMap_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 拉框放大
        private void btn_LkBig_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomInTool();
            command.OnCreate(axMapControl1.Object);
            axMapControl1.CurrentTool = command as ITool;


        }

        // 拉框缩小
        private void btn_LxSmall_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapZoomOutTool();
            command.OnCreate(axMapControl1.Object);
            axMapControl1.CurrentTool = command as ITool;

        }


        // 固定放大
        private void btn_gdBig_Click(object sender, EventArgs e)
        {
            axMapControl1.CurrentTool = null;
            IEnvelope pEnvelope = axMapControl1.Extent;
            pEnvelope.Expand(0.5, 0.5, true);
            axMapControl1.Extent = pEnvelope;
            axMapControl1.Refresh();
        }


        // 固定缩小
        private void btn_gdSamll_Click(object sender, EventArgs e)
        {
            axMapControl1.CurrentTool = null;
            IEnvelope pEnvelope = axMapControl1.Extent;
            pEnvelope.Expand(2, 2, true);
            axMapControl1.Extent = pEnvelope;
            axMapControl1.Refresh();
        }

        // 全图
        private void btn_fullmap_Click(object sender, EventArgs e)
        {
            axMapControl1.CurrentTool = null;
            ICommand command = new ControlsMapFullExtentCommand();
            command.OnCreate(axMapControl1.Object);
            command.OnClick();
        }

        private void btn_manyou_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapPanTool();
            //ICommand command2 = new ControlsMapPanTool();

            command.OnCreate(axMapControl1.Object);
            //command2.OnCreate(axMapControl2.Object);
            axMapControl1.CurrentTool = command as ITool;
            //axMapControl2.CurrentTool = command2 as ITool;

        }

        private void btn_selectFea_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsSelectFeaturesTool();
            command.OnCreate(axMapControl1.Object);
            axMapControl1.CurrentTool = command as ITool;
        }

        private void btn_NoneFea_Click(object sender, EventArgs e)
        {
            axMapControl1.CurrentTool = null;
            ICommand command = new ControlsClearSelectionCommand();
            command.OnCreate(axMapControl1.Object);
            command.OnClick();
        }

        private void btn_seeFea_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapIdentifyTool();
            command.OnCreate(axMapControl1.Object);
            axMapControl1.CurrentTool = command as ITool;
        }

        private void btn_measure_Click(object sender, EventArgs e)
        {
            ICommand command = new ControlsMapMeasureTool();
            command.OnCreate(axMapControl1.Object);
            axMapControl1.CurrentTool = command as ITool;
        }




        // 加载DEM
        private void btn_OpenRas_Click(object sender, EventArgs e)
        {
            OpenFileDialog pOpenFileDialog = new OpenFileDialog();
            pOpenFileDialog.CheckFileExists = true;
            pOpenFileDialog.Title = "打开栅格数据";
            pOpenFileDialog.Filter = "栅格文件(*.*)|*.bmp;*.tif;*.jpg;*.img|(*.bmp)|(*.tif)|(*.jpg)|(*.img)";
            pOpenFileDialog.ShowDialog();

            string pFullPath = pOpenFileDialog.FileName;
            if (pFullPath == "") return;
            string pRasterPath = System.IO.Path.GetDirectoryName(pFullPath);
            string pRasterName = System.IO.Path.GetFileName(pFullPath);

            IWorkspaceFactory pWorkspaceFactory = new RasterWorkspaceFactory();
            //IWorkspace pWorkspace = pWorkspaceFactory.OpenFromFile(pRasterPath, 0);
            IRasterWorkspace pRasterWorkspace = (IRasterWorkspace)pWorkspaceFactory.OpenFromFile(pRasterPath, 0);
            //IRasterWorkspace pRasterWorkspace = pWorkspace as IRasterWorkspace;
            IRasterDataset pRasterDataset = pRasterWorkspace.OpenRasterDataset(pRasterName);

            //影像金字塔判断与创建
            IRasterPyramid3 pRasPyrmid = pRasterDataset as IRasterPyramid3;
            if (pRasPyrmid != null)
            {
                if (!(pRasPyrmid.Present))
                {
                    pRasPyrmid.Create();  //创建金字塔
                }
            }
            IRaster pRaster = pRasterDataset.CreateDefaultRaster();
            IRasterLayer pRasterLayer = new RasterLayerClass();
            pRasterLayer.CreateFromRaster(pRaster);
            axMapControl1.AddLayer(pRasterLayer, 0);
            axMapControl2.AddLayer(pRasterLayer, 0);




        }



        private void btn_OpenTIN_Click_1(object sender, EventArgs e)
        {
            ISceneGraph pSceneGraph = this.axSceneControl1.SceneGraph;
            IScene pScene = pSceneGraph.Scene;
            ITinLayer tinLayer = new TinLayerClass();

            FileInfo fileInfo;
            string tinPath;
            IWorkspaceFactory tinWorkspaceFactory = new TinWorkspaceFactoryClass();
            ITinWorkspace tinWorkspace;
            ITin tin;
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string path = fbd.SelectedPath;
                fileInfo = new FileInfo(path);
                if (tinWorkspaceFactory.IsWorkspace(fileInfo.DirectoryName))
                {
                    tinWorkspace = tinWorkspaceFactory.OpenFromFile(fileInfo.DirectoryName, 0) as ITinWorkspace;
                    //tinWorkspace.OpenTin(fileInfo.DirectoryName);
                    tin = tinWorkspace.OpenTin(fileInfo.Name);
                    tinLayer.Dataset = tin;
                    tinLayer.Visible = false;
                    pScene.AddLayer(tinLayer as ILayer, true);
                    pSceneGraph.RefreshViewers();
                }
            }
        }

        private void axMapControl1_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            //mapName = (sender as AxMapControl).Name;
        }

        private void axMapControl1_OnViewRefreshed(object sender, IMapControlEvents2_OnViewRefreshedEvent e)
        {
            /*if (mapName == "axMapControl1")
            {
                axMapControl2.Extent = axMapControl1.Extent;
                axMapControl2.Refresh();
            }*/
        }

        private void axMapControl2_OnMouseMove(object sender, IMapControlEvents2_OnMouseMoveEvent e)
        {
            /* mapName = (sender as AxMapControl).Name;*/
        }

        private void axMapControl2_OnViewRefreshed(object sender, IMapControlEvents2_OnViewRefreshedEvent e)
        {
            /*if (mapName == "axMapControl2")
            {
                axMapControl1.Extent = axMapControl2.Extent;
                axMapControl1.Refresh();
            }*/
        }

        private void axMapControl1_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {

        }

        private void btn_Saveimg_Click(object sender, EventArgs e)
        {
            //将mapcontrol的显示范围导出为图片

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "导出图片";
            //还有其他图片格式同理
            saveFileDialog.Filter = "JPEG(*.jpg)|*.jpg|PNG(*.png)|*.png|PDF(*.pdf)|*.pdf|BMP(*.bmp)|*.bmp|TIFF(*.tif)|*.tif";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                IExport export = null;
                string path = saveFileDialog.FileName;
                string extension = System.IO.Path.GetExtension(path).Replace(".", "").ToLower();
                switch (extension)
                {
                    case "jpg":
                        export = new ExportJPEGClass();
                        break;
                    case "png":
                        export = new ExportPNGClass();
                        break;
                    case "pdf":
                        export = new ExportPDFClass();
                        break;
                    case "bmp":
                        export = new ExportBMPClass();
                        break;
                    case "tif":
                        export = new ExportTIFFClass();
                        break;
                    default:
                        MessageBox.Show("Error");
                        return;
                }
                if (ExportImage(export, axMapControl1.ActiveView, path))
                {
                    MessageBox.Show("Succeed");
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }


        //这里是参考的帮助文档
        bool ExportImage(IExport export, IActiveView activeView, string fileName)
        {
            export.ExportFileName = fileName;

            // Microsoft Windows default DPI resolution
            export.Resolution = 96;
            // mapcontrol的显示范围
            tagRECT exportRECT = activeView.ExportFrame;
            IEnvelope envelope = new EnvelopeClass();
            envelope.PutCoords(exportRECT.left, exportRECT.top, exportRECT.right, exportRECT.bottom);
            export.PixelBounds = envelope;
            Int32 hDC = export.StartExporting();
            activeView.Output(hDC, (Int16)export.Resolution, ref exportRECT, null, null);

            // Finish writing the export file and cleanup any intermediate files
            export.FinishExporting();
            export.Cleanup();

            return true;
        }


        // 打开3D栅格
        private void btn_OpenTif_Click(object sender, EventArgs e)
        {
            ISceneGraph pSceneGraph = this.axSceneControl1.SceneGraph;
            IScene pScene = pSceneGraph.Scene;
            IRasterLayer pRasterLayer = new RasterLayerClass();
            ILayer pLayer;

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "加载DEM数据";
            openFileDialog.DefaultExt = ".TIF";
            openFileDialog.Filter = "(*.tif)|*.tif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                String pPathName = openFileDialog.FileName;
                string pPath = pPathName.Substring(0, pPathName.LastIndexOf('\\'));
                string fileName = pPathName.Substring(pPath.Length + 1, pPathName.Length - pPath.Length - 1);
                IWorkspaceFactory pwsf = new RasterWorkspaceFactoryClass();
                IRasterWorkspace pRasterWorkspace;
                if (pwsf.IsWorkspace(pPath))
                {
                    pRasterWorkspace = pwsf.OpenFromFile(pPath, 0) as IRasterWorkspace;
                    IRasterDataset pRasterDataset = pRasterWorkspace.OpenRasterDataset(fileName);
                    //pRasterDataset.OpenFromFile(pPath);
                    pRasterLayer.CreateFromDataset(pRasterDataset);
                    pLayer = pRasterLayer as ILayer;
                    pScene.AddLayer(pLayer);
                    //pScene.ExaggerationFactor = 6;
                    axTOCControl1.Update();
                    pSceneGraph.RefreshViewers();

                }
            }

        }



        // 显示3D数据
        private void btn_lashen_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1(this);
            frm.ShowDialog();

        }


        // 三维渲染
        private void btn_Xuanr_Click(object sender, EventArgs e)
        {
            //Render render = new Render(this);
            //
            //render.Show();
            try
            {
                IScene scene = axSceneControl1.Scene;
                ILayer layer = scene.get_Layer(0);
                IRasterLayer pRasterLayer = layer as IRasterLayer;
                IRaster raster = (IRaster)pRasterLayer.Raster;
                IRasterBandCollection rasterbands = raster as IRasterBandCollection;
                IRasterBand rasterband = rasterbands.Item(0);
                IRasterStretchColorRampRenderer pRStretchRender = new RasterStretchColorRampRendererClass();
                //创建两个起始颜色在
                IRgbColor pFromRgbColor = new RgbColorClass();
                pFromRgbColor.Red = 40;
                pFromRgbColor.Green = 30;
                pFromRgbColor.Blue = 250;
                IRgbColor pToRgbColor = new RgbColorClass();
                pToRgbColor.Red = 240;
                pToRgbColor.Green = 80;
                pToRgbColor.Blue = 40;
                //创建起始色带
                IAlgorithmicColorRamp pAlgorithmicColorRamp = new AlgorithmicColorRampClass();
                pAlgorithmicColorRamp.Size = 255;
                pAlgorithmicColorRamp.FromColor = pFromRgbColor as IColor;
                pAlgorithmicColorRamp.ToColor = pToRgbColor as IColor;
                bool btrue = true;
                pAlgorithmicColorRamp.CreateRamp(out btrue);
                //选择拉伸颜色带符号化的波段
                pRStretchRender.BandIndex = 1;
                //设置拉伸颜色带符号化所采用的颜色带
                pRStretchRender.ColorRamp = pAlgorithmicColorRamp as IColorRamp;
                IRasterRenderer pRasterRender = pRStretchRender as IRasterRenderer;
                pRasterLayer = scene.get_Layer(0) as IRasterLayer;
                pRasterRender.Raster = pRasterLayer as IRaster;
                pRasterRender.Update();
                //符号化RasterLayer
                pRasterLayer.Renderer = pRasterRender;
                //渲染的刷新
                axSceneControl1.Scene.SceneGraph.Invalidate(pRasterLayer, true, false);
                axSceneControl1.SceneViewer.Redraw(true);
                axSceneControl1.Scene.SceneGraph.RefreshViewers();
                axTOCControl3.ActiveView.PartialRefresh(esriViewDrawPhase.esriViewForeground, pRasterLayer, axSceneControl1.Scene.Extent);
                axTOCControl3.Update();
            }
            catch (Exception Err)
            {
                MessageBox.Show(Err.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }





        }

        // 计算坡度
        private void btn_slpoe_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2(this);
            frm.ShowDialog();
        }



        // 掩膜提取
        private void btn_anyanmo_Click(object sender, EventArgs e)
        {
            if (axMapControl1.get_Layer(0) is IFeatureLayer && axMapControl1.get_Layer(1) is IRasterLayer)
            {
                IFeatureLayer pFeatureLayer = axMapControl1.get_Layer(0) as IFeatureLayer;//输入裁剪矢量图层
                IRasterLayer pRasterLayer = axMapControl1.get_Layer(1) as IRasterLayer;//输入裁剪栅格图层
                IPolygon pPoly = pFeatureLayer.FeatureClass.GetFeature(0).Shape as IPolygon;//设置裁剪要素
                rasterClip(pRasterLayer, pPoly, "rasterClip10");//调用裁剪方法
                                                               //强提醒，完成裁剪
                MessageBox.Show("裁剪完成！");
            }


        }

        /// <summary>
        /// 掩膜处理
        /// </summary>
        /// <param name="pRasterLayer">输入裁剪栅格图层</param>
        /// <param name="clipGeo">输入裁剪矢量要素</param>
        /// <param name="FileName">输出文件名称</param>
        public void rasterClip(IRasterLayer pRasterLayer, IPolygon clipGeo, string FileName)
        {
            IRaster pRaster = pRasterLayer.Raster;//获取栅格文件
            IRasterProps pProps = pRaster as IRasterProps;
            object cellSizeProvider = pProps.MeanCellSize().X;
            IGeoDataset pInputDataset = pRaster as IGeoDataset;
            IExtractionOp pExtractionOp = new RasterExtractionOp() as IExtractionOp;
            IRasterAnalysisEnvironment pRasterAnaEnvir = pExtractionOp as IRasterAnalysisEnvironment;
            pRasterAnaEnvir.SetCellSize(esriRasterEnvSettingEnum.esriRasterEnvValue, ref cellSizeProvider);
            object extentProvider = clipGeo.Envelope;//获取矢量图形范围
            object snapRasterData = Type.Missing;
            pRasterAnaEnvir.SetExtent(esriRasterEnvSettingEnum.esriRasterEnvValue, ref extentProvider, ref snapRasterData);
            IGeoDataset pOutputDataset = pExtractionOp.Polygon(pInputDataset, clipGeo as IPolygon, true);
            IRaster clipRaster;  //裁切后得到的IRaster
            if (pOutputDataset is IRasterLayer)
            {
                IRasterLayer rasterLayer = pOutputDataset as IRasterLayer;
                clipRaster = rasterLayer.Raster;
            }
            else if (pOutputDataset is IRasterDataset)
            {
                IRasterDataset rasterDataset = pOutputDataset as IRasterDataset;
                clipRaster = rasterDataset.CreateDefaultRaster();
            }
            else if (pOutputDataset is IRaster)
            {
                clipRaster = pOutputDataset as IRaster;
            }
            else
            {
                return;
            }
            //保存裁切后得到的clipRaster,直接保存为tif影像文件
            IWorkspaceFactory pWKSF = new RasterWorkspaceFactory();
            //保存裁剪后的影像到本地路径下
            string filepath = @"c:\dat\";

            //判断文件夹是否存在，如果不存在新建文件夹
            if (false == System.IO.Directory.Exists(filepath))
            {
                //创建文件夹
                Directory.CreateDirectory(filepath);
            }
            //IWorkspaceFactory pWorkspacefactory = new RasterWorkspaceFactoryClass();

            IWorkspace pWorkspace = pWKSF.OpenFromFile(filepath, 1);
            ISaveAs pSaveAs = clipRaster as ISaveAs;
            //输出要素类的名称，文件后缀可以设置
            pSaveAs.SaveAs(FileName + ".tif", pWorkspace, "TIFF");

            IRasterLayer pRL = new RasterLayerClass();
            pRL.CreateFromRaster(clipRaster);
            axMapControl1.Map.AddLayer(pRL as ILayer);
            axMapControl1.Refresh();
        }

        private void btn_movetin_Click(object sender, EventArgs e)
        {
            /*// 获取当前的摄像机
            ESRI.ArcGIS.Controls.ISceneViewer sceneViewer = (ESRI.ArcGIS.Controls.ISceneViewer)axSceneControl.Scene;
            ESRI.ArcGIS.Display.ICamera camera = sceneViewer.Camera;

            // 修改摄像机的位置或视角
            // 例如，向前移动 1000 单位
            camera.Eye = new ESRI.ArcGIS.Geometry.Point3D(camera.Eye.X, camera.Eye.Y, camera.Eye.Z - 1000);

            // 更新 axSceneControl 视图
            sceneViewer.Camera = camera;
            axSceneControl.Refresh();*/
        }

        private void axMapControl2_OnMouseDown(object sender, IMapControlEvents2_OnMouseDownEvent e)
        {
            IEnvelope pEnv = axMapControl2.TrackRectangle();
            axMapControl1.Extent = pEnv;
            axMapControl1.Refresh();

        }

        private void axMapControl1_OnExtentUpdated(object sender, IMapControlEvents2_OnExtentUpdatedEvent e)
        {
            IEnvelope pEnv;
            pEnv = e.newEnvelope as IEnvelope;
            IGraphicsContainer pGraphicsContainer;
            IActiveView pActiveView;
            pGraphicsContainer = axMapControl2.Map as IGraphicsContainer;
            pActiveView = pGraphicsContainer as IActiveView;
            pGraphicsContainer.DeleteAllElements();//'获取矩形坐标
            IRectangleElement pRectangleEle;
            pRectangleEle = new RectangleElementClass();
            IElement pEle;
            pEle = pRectangleEle as IElement;
            pEle.Geometry = pEnv;

            IRgbColor pColor;
            pColor = new RgbColorClass();
            pColor.RGB = 255;
            pColor.Transparency = 255;
            ILineSymbol pOutline;
            pOutline = new SimpleLineSymbolClass();
            pOutline.Width = 1;
            pOutline.Color = pColor;
            pColor = new RgbColorClass();
            pColor.RGB = 255;
            pColor.Transparency = 0;

            IFillSymbol pFillSymbol;
            pFillSymbol = new SimpleFillSymbolClass();
            pFillSymbol.Color = pColor;
            pFillSymbol.Outline = pOutline;
            //构建矩形元素
            IFillShapeElement pFillshapeEle;
            pFillshapeEle = pEle as IFillShapeElement;
            pFillshapeEle.Symbol = pFillSymbol;
            pEle = pFillshapeEle as IElement;
            pGraphicsContainer.AddElement(pEle, 0);
            pActiveView.PartialRefresh(esriViewDrawPhase.esriViewGraphics, null, null);

        }

        private void axMapControl1_OnMapReplaced(object sender, IMapControlEvents2_OnMapReplacedEvent e)
        {
            IMap pMap = axMapControl1.Map;
            axMapControl2.Map.ClearLayers();
            for (int i = pMap.LayerCount - 1; i >= 0; i--)
            {
                axMapControl2.Map.AddLayer(pMap.get_Layer(i));
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*RasterSurfaceAnalysis surfaceAnalysis = new RasterSurfaceAnalysis();
            surfaceAnalysis.axMapControl = axMapControl1;
            surfaceAnalysis.ShowDialog();*/
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {

        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RasterSurfaceAnalysis surfaceAnalysis = new RasterSurfaceAnalysis();
            surfaceAnalysis.axMapControl = axMapControl1;
            /*surfaceAnalysis.axMapControl = axMapControl2;*/
            surfaceAnalysis.ShowDialog();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RasterStatistics RasterStat = new RasterStatistics();
            RasterStat.axMapControl = axMapControl1;
            RasterStat.ShowDialog();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            TINAttributeInfo TINAttr = new TINAttributeInfo();
            List<string> layerPaths = new List<string>();  //建立图层路径集合
            for (int i = 0; i < axMapControl1.Map.LayerCount; i++)
            {
                layerPaths.Add(axMapControl1.Map.Layer[i].Name);
            }

            TINAttr.layerPaths = layerPaths;
            TINAttr.Show();     //可以支持多线程操作
            axMapControl1.MousePointer = ESRI.ArcGIS.Controls.esriControlsMousePointer.esriPointerCrosshair;

        }

        private void barButtonItem3_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            CreateTIN tin = new CreateTIN();
            tin.axSceneControl = axSceneControl1;
            tin.Show();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            TINSurfaceAnalysis TINsurf = new TINSurfaceAnalysis();
            TINsurf.axSceneControl = axSceneControl1;
            TINsurf.Show();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SlopeAndAspect sa = new SlopeAndAspect();
            sa.axSceneControl = axSceneControl1;
            sa.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = folderBrowserDialog.SelectedPath;//选择tin文件夹

                string tinPath = System.IO.Path.GetDirectoryName(filePath);//tin文件夹所在路径
                string tinFilePath = System.IO.Path.GetFileName(filePath);//tin文件夹名称
                IWorkspaceFactory pWF = new TinWorkspaceFactoryClass();
                IWorkspace pW = pWF.OpenFromFile(tinPath, 0);
                ITinWorkspace pTW = pW as ITinWorkspace;

                ITin pTin = pTW.OpenTin(tinFilePath);
                ITinLayer pTL = new TinLayerClass();
                pTL.Dataset = pTin;
                axMapControl1.AddLayer(pTL);

            }
        }
    }
}


