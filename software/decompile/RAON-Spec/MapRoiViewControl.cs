using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Arction.WinForms.Charting;
using Arction.WinForms.Charting.Series3D;
using Arction.WinForms.Charting.SeriesXY;
using Arction.WinForms.Charting.Views;
using Arction.WinForms.Charting.Views.View3D;
using Arction.WinForms.Charting.Views.ViewXY;
using MetroFramework;
using MetroFramework.Controls;
using RAON_Spec.Properties;

namespace RAON_Spec
{
	// Token: 0x0200000E RID: 14
	public class MapRoiViewControl : UserControl
	{
		// Token: 0x06000364 RID: 868 RVA: 0x0006B0E9 File Offset: 0x000692E9
		public MapRoiViewControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0006B114 File Offset: 0x00069314
		public MapRoiViewControl(List<MappingData.MapROI> listMapRoi)
		{
			this.InitializeComponent();
			this.m_listMapRoi = listMapRoi;
			this.CreateChartComponents();
			this.chart_image.MouseWheel += this.chart_image_MouseWheel;
			this.m_toolTip = new ToolTip();
			this.m_toolTip.InitialDelay = 100;
			this.m_toolTip.ReshowDelay = 500;
			this.m_toolTip.ShowAlways = true;
			this.m_toolTip.ShowAlways = false;
			this.m_toolTip.SetToolTip(this.btn_saveImage, "Save image");
			this.m_toolTip.SetToolTip(this.btn_copyToclipboard, "Copy to clipboard");
			this.m_toolTip.SetToolTip(this.btn_saveImageWithTargetData, "Save image (with target data)");
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0006B1F0 File Offset: 0x000693F0
		private void CreateChartComponents()
		{
			RenderingSettings rendering = new RenderingSettings();
			rendering.AntiAliasLevel = 1U;
			rendering.DeviceType = RendererDeviceType.AutoPreferD11;
			rendering.WaitforVSync = false;
			Color backColor = Color.FromArgb(17, 17, 17);
			this.chart_image = new LightningChartUltimate(rendering);
			this.chart_image.Name = "chart_image";
			this.chart_image.BeginUpdate();
			this.chart_image.Title.Visible = false;
			this.chart_image.BackColor = backColor;
			this.chart_image.Background.Color = backColor;
			this.chart_image.Background.GradientColor = backColor;
			this.chart_image.Parent = this.pn_chartImage;
			this.chart_image.Dock = DockStyle.Fill;
			this.chart_image.ViewXY.GraphBackground.Color = backColor;
			this.chart_image.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_image.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_image.ViewXY.Margins = new Padding(50, 10, 70, 30);
			this.chart_image.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_image.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_image.ViewXY.XAxes[0].Title.Visible = false;
			this.chart_image.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_image.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_image.ViewXY.YAxes[0].Title.Visible = false;
			this.chart_image.ViewXY.YAxes[0].Units.Font = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.YAxes[0].Units.Text = "㎛";
			this.chart_image.ViewXY.YAxes[0].Units.Visible = true;
			this.chart_image.ViewXY.YAxes[0].Units.HorizontalAlign = YAxisTitleAlignmentHorizontal.Left;
			this.chart_image.ViewXY.YAxes[0].Units.VerticalAlign = YAxisTitleAlignmentVertical.Center;
			this.chart_image.ViewXY.YAxes[0].Units.MouseInteraction = false;
			this.chart_image.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_image.ViewXY.LegendBoxes[0].AllowMouseResize = true;
			this.chart_image.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim1 = 190;
			this.chart_image.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim2 = 20;
			this.chart_image.ViewXY.LegendBoxes[0].Layout = LegendBoxLayout.Vertical;
			this.chart_image.ViewXY.LegendBoxes[0].MouseHighlight = MouseOverHighlight.None;
			this.chart_image.ViewXY.LegendBoxes[0].MouseInteraction = true;
			this.chart_image.ViewXY.LegendBoxes[0].MoveByMouse = false;
			this.chart_image.ViewXY.LegendBoxes[0].Offset = new PointIntXY(0, -10);
			this.chart_image.ViewXY.LegendBoxes[0].Position = LegendBoxPositionXY.RightCenter;
			this.chart_image.ViewXY.LegendBoxes[0].ScrollBarVisibility = LegendBoxBase.LegendBoxScrollBarVisibility.None;
			this.chart_image.ViewXY.LegendBoxes[0].SeriesTitleFont = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.LegendBoxes[0].ShowCheckboxes = false;
			this.chart_image.ViewXY.LegendBoxes[0].UnitsFont = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.LegendBoxes[0].ValueLabelFont = new Font("Segoe UI", 8.25f);
			this.chart_image.ViewXY.LegendBoxes[0].BorderWidth = 2;
			this.chart_image.ViewXY.ZoomPanOptions.LeftMouseButtonAction = MouseButtonAction.None;
			this.chart_image.ViewXY.ZoomPanOptions.MiddleMouseButtonAction = MouseButtonAction.None;
			this.chart_image.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_image.ViewXY.ZoomPanOptions.RightMouseButtonAction = MouseButtonAction.None;
			IntensityGridSeries intensityGridSeries = new IntensityGridSeries(this.chart_image.ViewXY, this.chart_image.ViewXY.XAxes[0], this.chart_image.ViewXY.YAxes[0]);
			intensityGridSeries.ContourLineType = ContourLineTypeXY.None;
			intensityGridSeries.Optimization = IntensitySeriesOptimization.DynamicData;
			intensityGridSeries.Fill = IntensityFillStyle.Paletted;
			intensityGridSeries.Title.Visible = false;
			intensityGridSeries.LegendBoxUnits = "";
			intensityGridSeries.LegendBoxValuesFormat = "0";
			intensityGridSeries.Title.Text = "Peak";
			intensityGridSeries.Clear();
			this.chart_image.ViewXY.IntensityGridSeries.Add(intensityGridSeries);
			FreeformPointLineSeries _vertical = new FreeformPointLineSeries(this.chart_image.ViewXY, this.chart_image.ViewXY.XAxes[0], this.chart_image.ViewXY.YAxes[0]);
			_vertical.LineStyle.Width = 2f;
			_vertical.LineStyle.AntiAliasing = LineAntialias.None;
			_vertical.LineStyle.Color = this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor;
			_vertical.PointsVisible = false;
			_vertical.MouseInteraction = false;
			_vertical.ShowInLegendBox = false;
			_vertical.Visible = true;
			_vertical.Points = new SeriesPoint[2];
			_vertical.Points[0].X = 0.0;
			_vertical.Points[1].X = 0.0;
			_vertical.Points[0].Y = -99999999.0;
			_vertical.Points[1].Y = 99999999.0;
			this.chart_image.ViewXY.FreeformPointLineSeries.Add(_vertical);
			FreeformPointLineSeries _horizontal = new FreeformPointLineSeries(this.chart_image.ViewXY, this.chart_image.ViewXY.XAxes[0], this.chart_image.ViewXY.YAxes[0]);
			_horizontal.LineStyle.Width = 2f;
			_horizontal.LineStyle.AntiAliasing = LineAntialias.None;
			_horizontal.LineStyle.Color = this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor;
			_horizontal.PointsVisible = false;
			_horizontal.MouseInteraction = false;
			_horizontal.ShowInLegendBox = false;
			_horizontal.Visible = true;
			_horizontal.Points = new SeriesPoint[2];
			_horizontal.Points[0].X = -99999999.0;
			_horizontal.Points[1].X = 99999999.0;
			_horizontal.Points[0].Y = 0.0;
			_horizontal.Points[1].Y = 0.0;
			this.chart_image.ViewXY.FreeformPointLineSeries.Add(_horizontal);
			PolygonSeries _polygon = new PolygonSeries(this.chart_image.ViewXY, this.chart_image.ViewXY.XAxes[0], this.chart_image.ViewXY.YAxes[0]);
			_polygon.BorderVisible = false;
			_polygon.Fill.Color = Color.FromArgb(80, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
			_polygon.Border.Color = this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor;
			_polygon.BorderVisible = true;
			_polygon.Border.Width = 2f;
			_polygon.Fill.GradientFill = GradientFill.Solid;
			_polygon.ShowInLegendBox = false;
			_polygon.MouseInteraction = false;
			_polygon.Visible = false;
			this.chart_image.ViewXY.PolygonSeries.Add(_polygon);
			this.chart_image.View3D.Camera.OrthographicCamera = true;
			this.chart_image.View3D.Camera.MinimumViewDistance = 1.0;
			this.chart_image.View3D.Camera.RotationX = 30.0;
			this.chart_image.View3D.Camera.RotationY = -20.0;
			this.chart_image.View3D.Camera.Target = new PointFloatXYZ(0f, 0f, 0f);
			this.chart_image.View3D.Dimensions.X = 150f;
			this.chart_image.View3D.Dimensions.Y = 100f;
			this.chart_image.View3D.Dimensions.Z = 150f;
			foreach (WallBase wallBase in this.chart_image.View3D.GetWalls())
			{
				wallBase.Material.DiffuseColor = Color.Transparent;
				wallBase.SetGridStripColor1(Color.Transparent);
				wallBase.SetGridStripColor2(Color.Transparent);
			}
			this.chart_image.View3D.XAxisPrimary3D.Orientation = PlaneXAxis3D.XZ;
			this.chart_image.View3D.XAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.XAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.XAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_image.View3D.XAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_image.View3D.XAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_image.View3D.XAxisPrimary3D.Title.Text = "X";
			this.chart_image.View3D.XAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_image.View3D.XAxisPrimary3D.MouseInteraction = false;
			this.chart_image.View3D.YAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.YAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.YAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_image.View3D.YAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_image.View3D.YAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Counts";
			this.chart_image.View3D.YAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_image.View3D.YAxisPrimary3D.MouseInteraction = false;
			this.chart_image.View3D.ZAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.ZAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_image.View3D.ZAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_image.View3D.ZAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_image.View3D.ZAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_image.View3D.ZAxisPrimary3D.Title.Text = "Y";
			this.chart_image.View3D.ZAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_image.View3D.ZAxisPrimary3D.MouseInteraction = false;
			this.chart_image.View3D.LegendBox.Layout = LegendBoxLayout.VerticalColumnSpan;
			this.chart_image.View3D.LegendBox.MouseHighlight = MouseOverHighlight.None;
			this.chart_image.View3D.LegendBox.MouseInteraction = true;
			this.chart_image.View3D.LegendBox.MoveByMouse = false;
			this.chart_image.View3D.LegendBox.AllowMouseResize = true;
			this.chart_image.View3D.LegendBox.Offset = new PointIntXY(0, -10);
			this.chart_image.View3D.LegendBox.Position = LegendBoxPosition.RightCenter;
			this.chart_image.View3D.LegendBox.ScrollBarVisibility = LegendBoxBase.LegendBoxScrollBarVisibility.None;
			this.chart_image.View3D.LegendBox.SeriesTitleFont = new Font("Segoe UI", 8.25f);
			this.chart_image.View3D.LegendBox.ShowCheckboxes = false;
			this.chart_image.View3D.LegendBox.UnitsFont = new Font("Segoe UI", 8.25f);
			this.chart_image.View3D.LegendBox.ValueLabelFont = new Font("Segoe UI", 8.25f);
			this.chart_image.View3D.LegendBox.SurfaceScales.ScaleSizeDim1 = 190;
			this.chart_image.View3D.LegendBox.SurfaceScales.ScaleSizeDim2 = 20;
			this.chart_image.MouseDoubleClick += this.chart_image_MouseDoubleClick;
			this.chart_image.MouseDown += this.chart_image_MouseDown;
			this.chart_image.MouseLeave += this.chart_image_MouseLeave;
			this.chart_image.MouseMove += this.chart_image_MouseMove;
			this.chart_image.MouseUp += this.chart_image_MouseUp;
			this.chart_image.EndUpdate();
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00008A84 File Offset: 0x00006C84
		public void EnableEvent(bool bEnable)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0006C1DC File Offset: 0x0006A3DC
		public void SetRoi(MainForm mainForm, MappingData mappingData, ref List<MapRoiViewControl> listMapRoiViewControl, ref List<MappingData.MapROI> listMapRoi, int iRoiNumber)
		{
			this.m_mainForm = mainForm;
			this.m_mappingData = mappingData;
			this.m_listMapRoiViewControl = listMapRoiViewControl;
			this.m_listMapRoi = listMapRoi;
			this.m_iRoiNumber = iRoiNumber;
			FreeformPointLineSeries freeformPointLineSeries = this.chart_image.ViewXY.FreeformPointLineSeries[0];
			freeformPointLineSeries.Points[0].X = 0.0;
			freeformPointLineSeries.Points[1].X = 0.0;
			freeformPointLineSeries.Points[0].Y = -99999999.0;
			freeformPointLineSeries.Points[1].Y = 99999999.0;
			FreeformPointLineSeries freeformPointLineSeries2 = this.chart_image.ViewXY.FreeformPointLineSeries[1];
			freeformPointLineSeries2.Points[0].X = -99999999.0;
			freeformPointLineSeries2.Points[1].X = 99999999.0;
			freeformPointLineSeries2.Points[0].Y = 0.0;
			freeformPointLineSeries2.Points[1].Y = 0.0;
			this.m_selectedIntensityPoint = new IntensityPoint(0.0, 0.0, 0.0, default(Color));
			Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
			if (dataType != Constants.DATA_TYPE.MAPPING_2D)
			{
				if (dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.ckb_stackView.Enabled = true;
				}
			}
			else
			{
				if (this.ckb_stackView.Checked)
				{
					this.ckb_stackView.Checked = false;
				}
				this.ckb_stackView.Enabled = false;
			}
			this.lb_roiNumber.Text = "# " + this.m_iRoiNumber.ToString();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0006C3A4 File Offset: 0x0006A5A4
		public void UpdateMapData(Constants.MAPDATA_TARGET mapDataTarget, int iSelectedPosZ = 0)
		{
			this.m_mapDataTarget = mapDataTarget;
			this.m_iSelectedPosZ = iSelectedPosZ;
			this.m_imageUpdateType = MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE;
			this.UpdateROIImage();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0006C3C1 File Offset: 0x0006A5C1
		public void UpdateRoiNumber(int iRoiNumber)
		{
			this.m_iRoiNumber = iRoiNumber;
			this.lb_roiNumber.Text = "# " + this.m_iRoiNumber.ToString();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0006C3EC File Offset: 0x0006A5EC
		public void UpdateROI()
		{
			this.chart_image.BeginUpdate();
			switch (this.m_mapDataTarget)
			{
			case Constants.MAPDATA_TARGET.PEAK:
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[0] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak);
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[1] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak);
				if (this.ckb_stackView.Checked)
				{
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak);
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak);
				}
				else
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak);
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak);
				}
				break;
			case Constants.MAPDATA_TARGET.FWHM:
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[0] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm);
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[1] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm);
				if (this.ckb_stackView.Checked)
				{
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm);
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm);
				}
				else
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm);
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm);
				}
				break;
			case Constants.MAPDATA_TARGET.INTEGRAL:
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[0] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral);
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[1] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral);
				if (this.ckb_stackView.Checked)
				{
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral);
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral);
				}
				else
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral);
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral);
				}
				break;
			case Constants.MAPDATA_TARGET.WAVELENGTH:
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[0] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength);
				this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette.Steps[1] = new PaletteStep(this.chart_image.ViewXY.IntensityGridSeries[0].ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength);
				if (this.ckb_stackView.Checked)
				{
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength);
					this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceMeshSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength);
				}
				else
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[0] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength);
					this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette.Steps[1] = new PaletteStep(this.chart_image.View3D.SurfaceGridSeries3D[0].ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength);
				}
				break;
			}
			this.chart_image.ViewXY.FreeformPointLineSeries[0].LineStyle.Color = this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor;
			this.chart_image.ViewXY.FreeformPointLineSeries[1].LineStyle.Color = this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor;
			if (!this.ckb_stackView.Checked)
			{
				this.chart_image.View3D.Rectangles[0].Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
				this.chart_image.View3D.Rectangles[1].Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
			}
			this.m_imageUpdateType = MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE;
			this.chart_image.EndUpdate();
			this.UpdateROIImage();
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0006D051 File Offset: 0x0006B251
		public void UpdateCrosshairPos(IntensityPoint intensityPoint, int iSelectedPosX, int iSelectedPosY)
		{
			this.m_selectedIntensityPoint = intensityPoint;
			this.m_iSelectedPosX = iSelectedPosX;
			this.m_iSelectedPosY = iSelectedPosY;
			this.m_imageUpdateType = MapRoiViewControl.IMAGE_UPDATE_TYPE.CROSSHAIR;
			this.UpdateROIImage();
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00008A84 File Offset: 0x00006C84
		public void ColorSelectFormClosed()
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0006D075 File Offset: 0x0006B275
		public void ChangeView(ref LightningChartUltimate chart)
		{
			this.chart_image = chart;
			this.chart_image.Dock = DockStyle.Fill;
			this.pn_chartImage.Controls.Add(this.chart_image);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0006D0A1 File Offset: 0x0006B2A1
		public void SaveChart(string strFileName)
		{
			this.chart_image.SaveToFile(strFileName + "_roi#" + this.m_iRoiNumber.ToString() + ".png");
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0006D0CA File Offset: 0x0006B2CA
		public IntensityPoint GetIntensityPointData(int iX, int iY)
		{
			return this.m_intensityPoints[iY][iX];
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0006D0DA File Offset: 0x0006B2DA
		public SurfacePoint GetSurfacePointData(int iX, int iY, int iZ)
		{
			return this.m_listSurfacePoints[iZ][iY][iX];
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0006D0F0 File Offset: 0x0006B2F0
		public void CreateSurfacePoints()
		{
			int iHeight = (int)this.chart_image.View3D.Dimensions.Z;
			float num = (float)((int)this.chart_image.View3D.Dimensions.X);
			double dRangeX = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
			double dRangeY = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
			float num2 = num / (float)iHeight;
			float num3 = (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
			if (this.m_listSurfacePoints != null)
			{
				this.m_listSurfacePoints.Clear();
			}
			this.m_listSurfacePoints = new List<SurfacePoint[][]>();
			SurfaceMeshSeries3D surfaceMeshSeries3D = new SurfaceMeshSeries3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
			surfaceMeshSeries3D.Fill = SurfaceFillStyle.None;
			surfaceMeshSeries3D.WireframeType = SurfaceWireframeType3D.DotsPalettedByValue;
			surfaceMeshSeries3D.ContourLineType = ContourLineType3D.None;
			surfaceMeshSeries3D.WireframeLineStyle.Width = 1f;
			surfaceMeshSeries3D.DrawWireframeThrough = false;
			surfaceMeshSeries3D.SuppressLighting = true;
			List<SurfacePoint> listPoints = new List<SurfacePoint>();
			switch (this.m_mapDataTarget)
			{
			case Constants.MAPDATA_TARGET.PEAK:
				surfaceMeshSeries3D.ContourPalette.Steps.Clear();
				surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
				for (int z = 0; z < this.m_mappingData.m_iMapSizeZ; z++)
				{
					double[][] dData = new double[this.m_mappingData.m_iMapSizeY][];
					for (int row = 0; row < this.m_mappingData.m_iMapSizeY; row++)
					{
						dData[row] = new double[this.m_mappingData.m_iMapSizeX];
					}
					for (int y = 0; y < this.m_mappingData.m_iMapSizeY; y++)
					{
						for (int x = 0; x < this.m_mappingData.m_iMapSizeX; x++)
						{
							int iIdx = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z + y * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x;
							if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
							{
								dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
							}
							else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
							{
								dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
							}
							else
							{
								dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak;
							}
						}
					}
					int iFactor = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
					double[][] dInterpolatedData = ChartTools.InterpolateBilinear(dData, iFactor, iFactor);
					SurfacePoint[][] points = new SurfacePoint[dInterpolatedData.Length][];
					for (int y2 = 0; y2 < dInterpolatedData.Length; y2++)
					{
						points[y2] = new SurfacePoint[dInterpolatedData[y2].Length];
						for (int x2 = 0; x2 < dInterpolatedData[y2].Length; x2++)
						{
							SurfacePoint surfacePoint = default(SurfacePoint);
							int num4 = dInterpolatedData.Length;
							surfacePoint.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor * (double)x2;
							surfacePoint.Y = (double)(this.m_mappingData.m_iMapSizeZ - z) * this.m_mappingData.m_dMapStepZ * 1000.0;
							surfacePoint.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor * (double)y2;
							surfacePoint.Value = dInterpolatedData[y2][x2];
							surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint.Value, out surfacePoint.Color);
							points[y2][x2] = surfacePoint;
							if (dInterpolatedData[y2][x2] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
							{
								listPoints.Add(surfacePoint);
							}
						}
					}
					this.m_listSurfacePoints.Add(points);
				}
				return;
			case Constants.MAPDATA_TARGET.FWHM:
				surfaceMeshSeries3D.Title.Text = "FWHM";
				this.chart_image.View3D.YAxisPrimary3D.Title.Text = "FWHM";
				surfaceMeshSeries3D.ContourPalette.Steps.Clear();
				surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
				for (int z2 = 0; z2 < this.m_mappingData.m_iMapSizeZ; z2++)
				{
					double[][] dData2 = new double[this.m_mappingData.m_iMapSizeY][];
					for (int row2 = 0; row2 < this.m_mappingData.m_iMapSizeY; row2++)
					{
						dData2[row2] = new double[this.m_mappingData.m_iMapSizeX];
					}
					for (int y3 = 0; y3 < this.m_mappingData.m_iMapSizeY; y3++)
					{
						for (int x3 = 0; x3 < this.m_mappingData.m_iMapSizeX; x3++)
						{
							int iIdx2 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z2 + y3 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x3;
							if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
							{
								dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
							}
							else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
							{
								dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
							}
							else
							{
								dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm;
							}
						}
					}
					int iFactor2 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
					double[][] dInterpolatedData2 = ChartTools.InterpolateBilinear(dData2, iFactor2, iFactor2);
					SurfacePoint[][] points2 = new SurfacePoint[dInterpolatedData2.Length][];
					for (int y4 = 0; y4 < dInterpolatedData2.Length; y4++)
					{
						points2[y4] = new SurfacePoint[dInterpolatedData2[y4].Length];
						for (int x4 = 0; x4 < dInterpolatedData2[y4].Length; x4++)
						{
							SurfacePoint surfacePoint2 = default(SurfacePoint);
							int num5 = dInterpolatedData2.Length;
							surfacePoint2.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor2 * (double)x4;
							surfacePoint2.Y = (double)(this.m_mappingData.m_iMapSizeZ - z2) * this.m_mappingData.m_dMapStepZ * 1000.0;
							surfacePoint2.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor2 * (double)y4;
							surfacePoint2.Value = dInterpolatedData2[y4][x4];
							surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint2.Value, out surfacePoint2.Color);
							points2[y4][x4] = surfacePoint2;
							if (dInterpolatedData2[y4][x4] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
							{
								listPoints.Add(surfacePoint2);
							}
						}
					}
					this.m_listSurfacePoints.Add(points2);
				}
				return;
			case Constants.MAPDATA_TARGET.INTEGRAL:
				surfaceMeshSeries3D.Title.Text = "Integration";
				this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Integration";
				surfaceMeshSeries3D.ContourPalette.Steps.Clear();
				surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
				for (int z3 = 0; z3 < this.m_mappingData.m_iMapSizeZ; z3++)
				{
					double[][] dData3 = new double[this.m_mappingData.m_iMapSizeY][];
					for (int row3 = 0; row3 < this.m_mappingData.m_iMapSizeY; row3++)
					{
						dData3[row3] = new double[this.m_mappingData.m_iMapSizeX];
					}
					for (int y5 = 0; y5 < this.m_mappingData.m_iMapSizeY; y5++)
					{
						for (int x5 = 0; x5 < this.m_mappingData.m_iMapSizeX; x5++)
						{
							int iIdx3 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z3 + y5 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x5;
							if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
							{
								dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
							}
							else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
							{
								dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
							}
							else
							{
								dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral;
							}
						}
					}
					int iFactor3 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
					double[][] dInterpolatedData3 = ChartTools.InterpolateBilinear(dData3, iFactor3, iFactor3);
					SurfacePoint[][] points3 = new SurfacePoint[dInterpolatedData3.Length][];
					for (int y6 = 0; y6 < dInterpolatedData3.Length; y6++)
					{
						points3[y6] = new SurfacePoint[dInterpolatedData3[y6].Length];
						for (int x6 = 0; x6 < dInterpolatedData3[y6].Length; x6++)
						{
							SurfacePoint surfacePoint3 = default(SurfacePoint);
							int num6 = dInterpolatedData3.Length;
							surfacePoint3.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor3 * (double)x6;
							surfacePoint3.Y = (double)(this.m_mappingData.m_iMapSizeZ - z3) * this.m_mappingData.m_dMapStepZ * 1000.0;
							surfacePoint3.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor3 * (double)y6;
							surfacePoint3.Value = dInterpolatedData3[y6][x6];
							surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint3.Value, out surfacePoint3.Color);
							points3[y6][x6] = surfacePoint3;
							if (dInterpolatedData3[y6][x6] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
							{
								listPoints.Add(surfacePoint3);
							}
						}
					}
					this.m_listSurfacePoints.Add(points3);
				}
				return;
			case Constants.MAPDATA_TARGET.WAVELENGTH:
				surfaceMeshSeries3D.Title.Text = "Wavelength";
				this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Wavelength";
				surfaceMeshSeries3D.ContourPalette.Steps.Clear();
				surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
				surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
				for (int z4 = 0; z4 < this.m_mappingData.m_iMapSizeZ; z4++)
				{
					double[][] dData4 = new double[this.m_mappingData.m_iMapSizeY][];
					for (int row4 = 0; row4 < this.m_mappingData.m_iMapSizeY; row4++)
					{
						dData4[row4] = new double[this.m_mappingData.m_iMapSizeX];
					}
					for (int y7 = 0; y7 < this.m_mappingData.m_iMapSizeY; y7++)
					{
						for (int x7 = 0; x7 < this.m_mappingData.m_iMapSizeX; x7++)
						{
							int iIdx4 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z4 + y7 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x7;
							if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
							{
								dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
							}
							else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
							{
								dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
							}
							else
							{
								dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength;
							}
						}
					}
					int iFactor4 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
					double[][] dInterpolatedData4 = ChartTools.InterpolateBilinear(dData4, iFactor4, iFactor4);
					SurfacePoint[][] points4 = new SurfacePoint[dInterpolatedData4.Length][];
					for (int y8 = 0; y8 < dInterpolatedData4.Length; y8++)
					{
						points4[y8] = new SurfacePoint[dInterpolatedData4[y8].Length];
						for (int x8 = 0; x8 < dInterpolatedData4[y8].Length; x8++)
						{
							SurfacePoint surfacePoint4 = default(SurfacePoint);
							int num7 = dInterpolatedData4.Length;
							surfacePoint4.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor4 * (double)x8;
							surfacePoint4.Y = (double)(this.m_mappingData.m_iMapSizeZ - z4) * this.m_mappingData.m_dMapStepZ * 1000.0;
							surfacePoint4.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor4 * (double)y8;
							surfacePoint4.Value = dInterpolatedData4[y8][x8];
							surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint4.Value, out surfacePoint4.Color);
							points4[y8][x8] = surfacePoint4;
							if (dInterpolatedData4[y8][x8] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
							{
								listPoints.Add(surfacePoint4);
							}
						}
					}
					this.m_listSurfacePoints.Add(points4);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0006E354 File Offset: 0x0006C554
		private void intensityGridSeries_MouseTraceCellChanged(IntensitySeriesBase sender, int mouseX, int mouseY, int newCellColumn, int newCellRow, int nearestDataColumnIndex, int nearestDataRowIndex, IntensityPoint nearestCellCorner, float nearestCellCornerCoordX, float nearestCellCornerCoordY)
		{
			if (this.m_mappingData.m_listMapSpectrum.Count != this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_iMapSizeZ)
			{
				return;
			}
			this.m_selectedIntensityPoint = nearestCellCorner;
			this.m_iSelectedPosX = nearestDataColumnIndex;
			this.m_iSelectedPosY = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - nearestDataRowIndex - 1;
			for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
			{
				this.m_listMapRoiViewControl[i].UpdateCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
			}
			this.m_mainForm.UpdateMapCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0006E420 File Offset: 0x0006C620
		private void surfaceGridSeries3D_MouseTraceCellChanged(object sender, MouseTraceCellChangedEventArgs e)
		{
			if (this.m_mappingData.m_listMapSpectrum.Count != this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_iMapSizeZ)
			{
				return;
			}
			double dXValue = this.chart_image.View3D.SurfaceGridSeries3D[0].GetDataXValue(e.NewColumn, e.NewRow);
			double dYValue = this.chart_image.View3D.SurfaceGridSeries3D[0].GetDataZValue(e.NewColumn, e.NewRow);
			this.m_selectedIntensityPoint = new IntensityPoint(dXValue, dYValue, 0.0, default(Color));
			this.m_iSelectedPosX = e.NewColumn;
			this.m_iSelectedPosY = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - e.NewRow - 1;
			for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
			{
				this.m_listMapRoiViewControl[i].UpdateCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
			}
			this.m_mainForm.UpdateMapCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0006E559 File Offset: 0x0006C759
		private void rbtn_2dView_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_2dView.Checked)
			{
				this.chart_image.ActiveView = ActiveView.ViewXY;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0006E574 File Offset: 0x0006C774
		private void rbtn_3dView_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_3dView.Checked)
			{
				this.chart_image.ActiveView = ActiveView.View3D;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00008A84 File Offset: 0x00006C84
		private void btn_colorSetting_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0006E590 File Offset: 0x0006C790
		private void btn_saveImage_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_image.SaveToFile(dlg.FileName);
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0006E5D0 File Offset: 0x0006C7D0
		private void btn_copyToclipboard_Click(object sender, EventArgs e)
		{
			this.chart_image.CopyToClipboard();
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0006E5E0 File Offset: 0x0006C7E0
		private void btn_saveImageWithTargetData_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_image.SaveToFile(dlg.FileName);
				string strFileName = dlg.FileName.Substring(0, dlg.FileName.Length - 4);
				FileStream fileStreamTargetData = new FileStream(string.Concat(new string[]
				{
					strFileName,
					"_ROI_#",
					this.m_iRoiNumber.ToString(),
					"_",
					this.m_mapDataTarget.ToString(),
					".csv"
				}), FileMode.Create, FileAccess.Write);
				StreamWriter streamWriterTargetData = new StreamWriter(fileStreamTargetData);
				string strDelimiter = ",";
				switch (this.m_mapDataTarget)
				{
				case Constants.MAPDATA_TARGET.PEAK:
					for (int z = 0; z < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ; z++)
					{
						for (int y = 0; y < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y++)
						{
							for (int x = 0; x < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x++)
							{
								int iIdx = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z + this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * y + x;
								streamWriterTargetData.Write(this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak.ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.FWHM:
					for (int z2 = 0; z2 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ; z2++)
					{
						for (int y2 = 0; y2 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y2++)
						{
							for (int x2 = 0; x2 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x2++)
							{
								int iIdx2 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z2 + this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * y2 + x2;
								streamWriterTargetData.Write(this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm.ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.INTEGRAL:
					for (int z3 = 0; z3 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ; z3++)
					{
						for (int y3 = 0; y3 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y3++)
						{
							for (int x3 = 0; x3 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x3++)
							{
								int iIdx3 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z3 + this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * y3 + x3;
								streamWriterTargetData.Write(this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral.ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.WAVELENGTH:
					for (int z4 = 0; z4 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ; z4++)
					{
						for (int y4 = 0; y4 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y4++)
						{
							for (int x4 = 0; x4 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x4++)
							{
								int iIdx4 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z4 + this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * y4 + x4;
								streamWriterTargetData.Write(this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength.ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				}
				streamWriterTargetData.Close();
				fileStreamTargetData.Close();
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00008A84 File Offset: 0x00006C84
		private void btn_expandView_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0006EAF4 File Offset: 0x0006CCF4
		private void chart_image_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
				{
					return;
				}
				if (this.chart_image.ViewXY.IntensityGridSeries == null || this.chart_image.ViewXY.IntensityGridSeries.Count == 0)
				{
					return;
				}
				if (this.chart_image.View3D.SurfaceGridSeries3D == null || this.chart_image.View3D.SurfaceGridSeries3D.Count == 0)
				{
					return;
				}
				if (this.chart_image.ActiveView != ActiveView.ViewXY)
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].TraceMouseCell = true;
					return;
				}
				this.chart_image.View3D.SurfaceGridSeries3D[0].TraceMouseCell = false;
				ViewXY viewXY = this.chart_image.ViewXY;
				IntensityGridSeries series = viewXY.IntensityGridSeries[0];
				IntensityPoint point = default(IntensityPoint);
				viewXY.PolygonSeries[0].Visible = false;
				double dXValue = 0.0;
				double dYValue = 0.0;
				viewXY.XAxes[0].CoordToValue(e.X, out dXValue, true, true);
				viewXY.YAxes[0].CoordToValue((float)e.Y, out dYValue, true);
				int iX = (int)((dXValue + (series.RangeMaxX - series.RangeMinX) / 2.0) * ((double)series.SizeX / (series.RangeMaxX - series.RangeMinX)));
				int iY = (int)((double)series.SizeY - (dYValue + (series.RangeMaxY - series.RangeMinY) / 2.0) * ((double)series.SizeY / (series.RangeMaxY - series.RangeMinY)));
				if (iX == this.m_iSelectedPosX && iY == this.m_iSelectedPosY)
				{
					return;
				}
				if (iX < 0 || iX >= series.SizeX || iY < 0 || iY >= series.SizeY)
				{
					return;
				}
				this.m_iSelectedPosX = iX;
				this.m_iSelectedPosY = iY;
				point.X = dXValue;
				point.Y = dYValue;
				for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
				{
					this.m_listMapRoiViewControl[i].UpdateCrosshairPos(point, this.m_iSelectedPosX, this.m_iSelectedPosY);
				}
				this.m_mainForm.UpdateMapCrosshairPos(point, this.m_iSelectedPosX, this.m_iSelectedPosY);
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0006ED5C File Offset: 0x0006CF5C
		private void chart_image_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
				{
					return;
				}
				if (this.chart_image.ViewXY.IntensityGridSeries == null || this.chart_image.ViewXY.IntensityGridSeries.Count == 0)
				{
					return;
				}
				if (this.chart_image.View3D.SurfaceGridSeries3D == null || this.chart_image.View3D.SurfaceGridSeries3D.Count == 0)
				{
					return;
				}
				if (this.chart_image.ActiveView != ActiveView.ViewXY)
				{
					this.chart_image.View3D.SurfaceGridSeries3D[0].TraceMouseCell = true;
					return;
				}
				ViewXY viewXY = this.chart_image.ViewXY;
				IntensityGridSeries series = viewXY.IntensityGridSeries[0];
				IntensityPoint point = default(IntensityPoint);
				double dXValue = 0.0;
				double dYValue = 0.0;
				viewXY.XAxes[0].CoordToValue(e.X, out dXValue, true, true);
				viewXY.YAxes[0].CoordToValue((float)e.Y, out dYValue, true);
				int iX = (int)((dXValue + (series.RangeMaxX - series.RangeMinX) / 2.0) * ((double)series.SizeX / (series.RangeMaxX - series.RangeMinX)));
				int iY = (int)((double)series.SizeY - (dYValue + (series.RangeMaxY - series.RangeMinY) / 2.0) * ((double)series.SizeY / (series.RangeMaxY - series.RangeMinY)));
				if (iX == this.m_iSelectedPosX && iY == this.m_iSelectedPosY)
				{
					return;
				}
				if (iX < 0 || iX >= series.SizeX || iY < 0 || iY >= series.SizeY)
				{
					return;
				}
				this.m_iSelectedPosX = iX;
				this.m_iSelectedPosY = iY;
				point.X = dXValue;
				point.Y = dYValue;
				for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
				{
					this.m_listMapRoiViewControl[i].UpdateCrosshairPos(point, this.m_iSelectedPosX, this.m_iSelectedPosY);
				}
				this.m_mainForm.UpdateMapCrosshairPos(point, this.m_iSelectedPosX, this.m_iSelectedPosY);
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0006EF94 File Offset: 0x0006D194
		private void chart_image_MouseLeave(object sender, EventArgs e)
		{
			if (this.chart_image.ViewXY.IntensityGridSeries != null && this.chart_image.ViewXY.IntensityGridSeries.Count != 0)
			{
				this.chart_image.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
			}
			if (this.chart_image.View3D.SurfaceGridSeries3D != null && this.chart_image.View3D.SurfaceGridSeries3D.Count != 0)
			{
				this.chart_image.View3D.SurfaceGridSeries3D[0].TraceMouseCell = false;
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0006F02C File Offset: 0x0006D22C
		private void chart_image_MouseUp(object sender, MouseEventArgs e)
		{
			if (this.chart_image.ViewXY.IntensityGridSeries != null && this.chart_image.ViewXY.IntensityGridSeries.Count != 0)
			{
				this.chart_image.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
			}
			if (this.chart_image.View3D.SurfaceGridSeries3D != null && this.chart_image.View3D.SurfaceGridSeries3D.Count != 0)
			{
				this.chart_image.View3D.SurfaceGridSeries3D[0].TraceMouseCell = false;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0006F0C4 File Offset: 0x0006D2C4
		private void chart_image_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (this.chart_image.ActiveView == ActiveView.View3D && e.Button == MouseButtons.Left)
			{
				this.chart_image.View3D.Camera.RotationX = 30.0;
				this.chart_image.View3D.Camera.RotationY = -20.0;
				this.chart_image.View3D.Camera.RotationZ = 0.0;
				this.chart_image.View3D.Camera.Target = new PointFloatXYZ(0f, 0f, 0f);
				this.chart_image.View3D.Dimensions.X = 150f;
				this.chart_image.View3D.Dimensions.Z = 150f;
				this.chart_image.View3D.Camera.ViewDistance = 180.0;
				if (this.ckb_stackView.Checked)
				{
					if ((float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY < 1f)
					{
						double dRatio = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY / ((double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepZ);
						dRatio = 150.0 / dRatio;
					}
					else
					{
						double dRatio = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY / ((double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepZ);
						dRatio = 150.0 / dRatio;
					}
					this.chart_image.View3D.Dimensions.Y = 100f;
				}
				else
				{
					this.chart_image.View3D.Dimensions.Y = 100f;
				}
				this.m_imageUpdateType = MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateROIImage();
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0006F330 File Offset: 0x0006D530
		private void chart_image_MouseWheel(object sender, MouseEventArgs e)
		{
			((HandledMouseEventArgs)e).Handled = true;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0006F340 File Offset: 0x0006D540
		private void UpdateROIImage()
		{
			try
			{
				if (this.chart_image.InvokeRequired)
				{
					MapRoiViewControl.delUpdateROIImage del = new MapRoiViewControl.delUpdateROIImage(this.UpdateROIImage);
					this.chart_image.Invoke(del);
				}
				else
				{
					this.chart_image.BeginUpdate();
					Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
					if (dataType != Constants.DATA_TYPE.MAPPING_2D)
					{
						if (dataType == Constants.DATA_TYPE.MAPPING_3D)
						{
							if (this.ckb_stackView.Checked)
							{
								this.chart_image.View3D.SurfaceMeshSeries3D.Clear();
								this.chart_image.View3D.SurfaceGridSeries3D.Clear();
								int iHeight = (int)this.chart_image.View3D.Dimensions.Z;
								int iWidth = (int)this.chart_image.View3D.Dimensions.X;
								double dRangeX = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
								double dRangeY = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
								float num = (float)iWidth / (float)iHeight;
								float fImgAspect = (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
								if (num > fImgAspect)
								{
									double dDispWidth = (double)iHeight * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
									double dG = dRangeX * (double)iWidth / dDispWidth;
									this.chart_image.View3D.XAxisPrimary3D.SetRange(-dG / 2.0, dG / 2.0);
									this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dRangeY / 2.0, dRangeY / 2.0);
								}
								else
								{
									double dDispHeight = (double)iWidth * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX;
									double dG2 = dRangeY * (double)iHeight / dDispHeight;
									this.chart_image.View3D.XAxisPrimary3D.SetRange(-dRangeX / 2.0, dRangeX / 2.0);
									this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dG2 / 2.0, dG2 / 2.0);
								}
								this.chart_image.View3D.YAxisPrimary3D.SetRange(0.0, this.m_mappingData.m_dMapStepZ * (double)this.m_mappingData.m_iMapSizeZ * 1000.0);
								if (this.m_listSurfacePoints != null)
								{
									this.m_listSurfacePoints.Clear();
								}
								this.m_listSurfacePoints = new List<SurfacePoint[][]>();
								SurfaceMeshSeries3D surfaceMeshSeries3D = new SurfaceMeshSeries3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								surfaceMeshSeries3D.Fill = SurfaceFillStyle.None;
								surfaceMeshSeries3D.WireframeType = SurfaceWireframeType3D.DotsPalettedByValue;
								surfaceMeshSeries3D.ContourLineType = ContourLineType3D.None;
								surfaceMeshSeries3D.WireframeLineStyle.Width = 1f;
								surfaceMeshSeries3D.DrawWireframeThrough = false;
								surfaceMeshSeries3D.SuppressLighting = true;
								List<SurfacePoint> listPoints = new List<SurfacePoint>();
								switch (this.m_mapDataTarget)
								{
								case Constants.MAPDATA_TARGET.PEAK:
									surfaceMeshSeries3D.Title.Text = "Peak";
									this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Peak";
									surfaceMeshSeries3D.ContourPalette.Steps.Clear();
									surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
									for (int z = 0; z < this.m_mappingData.m_iMapSizeZ; z++)
									{
										double[][] dData = new double[this.m_mappingData.m_iMapSizeY][];
										for (int row = 0; row < this.m_mappingData.m_iMapSizeY; row++)
										{
											dData[row] = new double[this.m_mappingData.m_iMapSizeX];
										}
										for (int y = 0; y < this.m_mappingData.m_iMapSizeY; y++)
										{
											for (int x = 0; x < this.m_mappingData.m_iMapSizeX; x++)
											{
												int iIdx = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z + y * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
												{
													dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
												{
													dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
												}
												else
												{
													dData[y][x] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx].m_dPeak;
												}
											}
										}
										int iFactor = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
										double[][] dInterpolatedData = ChartTools.InterpolateBilinear(dData, iFactor, iFactor);
										SurfacePoint[][] points = new SurfacePoint[dInterpolatedData.Length][];
										for (int y2 = 0; y2 < dInterpolatedData.Length; y2++)
										{
											points[y2] = new SurfacePoint[dInterpolatedData[y2].Length];
											for (int x2 = 0; x2 < dInterpolatedData[y2].Length; x2++)
											{
												SurfacePoint surfacePoint = default(SurfacePoint);
												int num2 = dInterpolatedData.Length;
												surfacePoint.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor * (double)x2;
												surfacePoint.Y = (double)(this.m_mappingData.m_iMapSizeZ - z) * this.m_mappingData.m_dMapStepZ * 1000.0;
												surfacePoint.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor * (double)y2;
												surfacePoint.Value = dInterpolatedData[y2][x2];
												surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint.Value, out surfacePoint.Color);
												points[y2][x2] = surfacePoint;
												if (dInterpolatedData[y2][x2] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
												{
													listPoints.Add(surfacePoint);
												}
											}
										}
										this.m_listSurfacePoints.Add(points);
									}
									break;
								case Constants.MAPDATA_TARGET.FWHM:
									surfaceMeshSeries3D.Title.Text = "FWHM";
									this.chart_image.View3D.YAxisPrimary3D.Title.Text = "FWHM";
									surfaceMeshSeries3D.ContourPalette.Steps.Clear();
									surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
									for (int z2 = 0; z2 < this.m_mappingData.m_iMapSizeZ; z2++)
									{
										double[][] dData2 = new double[this.m_mappingData.m_iMapSizeY][];
										for (int row2 = 0; row2 < this.m_mappingData.m_iMapSizeY; row2++)
										{
											dData2[row2] = new double[this.m_mappingData.m_iMapSizeX];
										}
										for (int y3 = 0; y3 < this.m_mappingData.m_iMapSizeY; y3++)
										{
											for (int x3 = 0; x3 < this.m_mappingData.m_iMapSizeX; x3++)
											{
												int iIdx2 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z2 + y3 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x3;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
												{
													dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
												{
													dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
												}
												else
												{
													dData2[y3][x3] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx2].m_dFwhm;
												}
											}
										}
										int iFactor2 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
										double[][] dInterpolatedData2 = ChartTools.InterpolateBilinear(dData2, iFactor2, iFactor2);
										SurfacePoint[][] points2 = new SurfacePoint[dInterpolatedData2.Length][];
										for (int y4 = 0; y4 < dInterpolatedData2.Length; y4++)
										{
											points2[y4] = new SurfacePoint[dInterpolatedData2[y4].Length];
											for (int x4 = 0; x4 < dInterpolatedData2[y4].Length; x4++)
											{
												SurfacePoint surfacePoint2 = default(SurfacePoint);
												int num3 = dInterpolatedData2.Length;
												surfacePoint2.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor2 * (double)x4;
												surfacePoint2.Y = (double)(this.m_mappingData.m_iMapSizeZ - z2) * this.m_mappingData.m_dMapStepZ * 1000.0;
												surfacePoint2.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor2 * (double)y4;
												surfacePoint2.Value = dInterpolatedData2[y4][x4];
												surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint2.Value, out surfacePoint2.Color);
												points2[y4][x4] = surfacePoint2;
												if (dInterpolatedData2[y4][x4] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
												{
													listPoints.Add(surfacePoint2);
												}
											}
										}
										this.m_listSurfacePoints.Add(points2);
									}
									break;
								case Constants.MAPDATA_TARGET.INTEGRAL:
									surfaceMeshSeries3D.Title.Text = "Integration";
									this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Integration";
									surfaceMeshSeries3D.ContourPalette.Steps.Clear();
									surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
									for (int z3 = 0; z3 < this.m_mappingData.m_iMapSizeZ; z3++)
									{
										double[][] dData3 = new double[this.m_mappingData.m_iMapSizeY][];
										for (int row3 = 0; row3 < this.m_mappingData.m_iMapSizeY; row3++)
										{
											dData3[row3] = new double[this.m_mappingData.m_iMapSizeX];
										}
										for (int y5 = 0; y5 < this.m_mappingData.m_iMapSizeY; y5++)
										{
											for (int x5 = 0; x5 < this.m_mappingData.m_iMapSizeX; x5++)
											{
												int iIdx3 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z3 + y5 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x5;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
												{
													dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
												{
													dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
												}
												else
												{
													dData3[y5][x5] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx3].m_dIntegral;
												}
											}
										}
										int iFactor3 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
										double[][] dInterpolatedData3 = ChartTools.InterpolateBilinear(dData3, iFactor3, iFactor3);
										SurfacePoint[][] points3 = new SurfacePoint[dInterpolatedData3.Length][];
										for (int y6 = 0; y6 < dInterpolatedData3.Length; y6++)
										{
											points3[y6] = new SurfacePoint[dInterpolatedData3[y6].Length];
											for (int x6 = 0; x6 < dInterpolatedData3[y6].Length; x6++)
											{
												SurfacePoint surfacePoint3 = default(SurfacePoint);
												int num4 = dInterpolatedData3.Length;
												surfacePoint3.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor3 * (double)x6;
												surfacePoint3.Y = (double)(this.m_mappingData.m_iMapSizeZ - z3) * this.m_mappingData.m_dMapStepZ * 1000.0;
												surfacePoint3.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor3 * (double)y6;
												surfacePoint3.Value = dInterpolatedData3[y6][x6];
												surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint3.Value, out surfacePoint3.Color);
												points3[y6][x6] = surfacePoint3;
												if (dInterpolatedData3[y6][x6] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
												{
													listPoints.Add(surfacePoint3);
												}
											}
										}
										this.m_listSurfacePoints.Add(points3);
									}
									break;
								case Constants.MAPDATA_TARGET.WAVELENGTH:
									surfaceMeshSeries3D.Title.Text = "Wavelength";
									this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Wavelength";
									surfaceMeshSeries3D.ContourPalette.Steps.Clear();
									surfaceMeshSeries3D.ContourPalette.MinValue = 0.0;
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
									surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
									for (int z4 = 0; z4 < this.m_mappingData.m_iMapSizeZ; z4++)
									{
										double[][] dData4 = new double[this.m_mappingData.m_iMapSizeY][];
										for (int row4 = 0; row4 < this.m_mappingData.m_iMapSizeY; row4++)
										{
											dData4[row4] = new double[this.m_mappingData.m_iMapSizeX];
										}
										for (int y7 = 0; y7 < this.m_mappingData.m_iMapSizeY; y7++)
										{
											for (int x7 = 0; x7 < this.m_mappingData.m_iMapSizeX; x7++)
											{
												int iIdx4 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * z4 + y7 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x7;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
												{
													dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
												{
													dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
												}
												else
												{
													dData4[y7][x7] = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx4].m_dWavelength;
												}
											}
										}
										int iFactor4 = (this.m_mappingData.m_iMapSizeX > this.m_mappingData.m_iMapSizeY) ? (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX) : (this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY);
										double[][] dInterpolatedData4 = ChartTools.InterpolateBilinear(dData4, iFactor4, iFactor4);
										SurfacePoint[][] points4 = new SurfacePoint[dInterpolatedData4.Length][];
										for (int y8 = 0; y8 < dInterpolatedData4.Length; y8++)
										{
											points4[y8] = new SurfacePoint[dInterpolatedData4[y8].Length];
											for (int x8 = 0; x8 < dInterpolatedData4[y8].Length; x8++)
											{
												SurfacePoint surfacePoint4 = default(SurfacePoint);
												int num5 = dInterpolatedData4.Length;
												surfacePoint4.X = -dRangeX / 2.0 + this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor4 * (double)x8;
												surfacePoint4.Y = (double)(this.m_mappingData.m_iMapSizeZ - z4) * this.m_mappingData.m_dMapStepZ * 1000.0;
												surfacePoint4.Z = dRangeY / 2.0 - this.m_mappingData.m_dMapStepXY * 1000.0 / (double)iFactor4 * (double)y8;
												surfacePoint4.Value = dInterpolatedData4[y8][x8];
												surfaceMeshSeries3D.ContourPalette.GetColorByValue(surfacePoint4.Value, out surfacePoint4.Color);
												points4[y8][x8] = surfacePoint4;
												if (dInterpolatedData4[y8][x8] >= this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
												{
													listPoints.Add(surfacePoint4);
												}
											}
										}
										this.m_listSurfacePoints.Add(points4);
									}
									break;
								}
								int iPointCount = listPoints.Count;
								int iRowCount = (int)Math.Sqrt((double)iPointCount);
								int iColumnCount = iPointCount / iRowCount;
								int iExtraPoints = 0;
								if (iPointCount % iRowCount > 0)
								{
									iColumnCount++;
									iExtraPoints = iRowCount - iPointCount % iRowCount;
								}
								SurfacePoint[,] dataPoints = new SurfacePoint[iColumnCount, iRowCount];
								for (int i = 0; i < iPointCount; i++)
								{
									int iCol = i / iRowCount;
									int iRow = i % iRowCount;
									dataPoints[iCol, iRow] = listPoints[i];
								}
								SurfacePoint invalidPoint = new SurfacePoint(0.0, -100.0, 0.0, Color.FromArgb(0, Color.White));
								for (int j = 0; j < iExtraPoints; j++)
								{
									dataPoints[iColumnCount - 1, iRowCount - 1 - j] = invalidPoint;
								}
								surfaceMeshSeries3D.Data = dataPoints;
								this.chart_image.View3D.SurfaceMeshSeries3D.Add(surfaceMeshSeries3D);
								this.chart_image.View3D.LegendBox.AutoSize = false;
								this.chart_image.View3D.LegendBox.Height = 240;
								this.chart_image.View3D.LegendBox.Width = 65;
								this.chart_image.View3D.Rectangles.Clear();
							}
							else
							{
								MapRoiViewControl.IMAGE_UPDATE_TYPE imageUpdateType = this.m_imageUpdateType;
								if (imageUpdateType != MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE)
								{
									if (imageUpdateType == MapRoiViewControl.IMAGE_UPDATE_TYPE.CROSSHAIR)
									{
										FreeformPointLineSeries freeformPointLineSeries = this.chart_image.ViewXY.FreeformPointLineSeries[0];
										FreeformPointLineSeries horizontal = this.chart_image.ViewXY.FreeformPointLineSeries[1];
										freeformPointLineSeries.Points[0].X = this.m_selectedIntensityPoint.X;
										freeformPointLineSeries.Points[1].X = this.m_selectedIntensityPoint.X;
										freeformPointLineSeries.Points[0].Y = -99999999.0;
										freeformPointLineSeries.Points[1].Y = 99999999.0;
										freeformPointLineSeries.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
										horizontal.Points[0].X = -99999999.0;
										horizontal.Points[1].X = 99999999.0;
										horizontal.Points[0].Y = this.m_selectedIntensityPoint.Y;
										horizontal.Points[1].Y = this.m_selectedIntensityPoint.Y;
										horizontal.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
										Rectangle3D planeX = this.chart_image.View3D.Rectangles[0];
										Rectangle3D rectangle3D = this.chart_image.View3D.Rectangles[1];
										planeX.Center.X = this.m_selectedIntensityPoint.X;
										rectangle3D.Center.Z = this.m_selectedIntensityPoint.Y;
										planeX.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
										rectangle3D.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
									}
								}
								else
								{
									this.chart_image.View3D.SurfaceMeshSeries3D.Clear();
									this.chart_image.View3D.SurfaceGridSeries3D.Clear();
									IntensityGridSeries intensityGridSeries = this.chart_image.ViewXY.IntensityGridSeries[0];
									intensityGridSeries.Clear();
									double dRangeX2 = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
									double dRangeY2 = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
									intensityGridSeries.SetRangesXY(-dRangeX2 / 2.0, dRangeX2 / 2.0, -dRangeY2 / 2.0, dRangeY2 / 2.0);
									IntensityPoint[,] intensityPoints = new IntensityPoint[this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX, this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY];
									double dXRangeMin = -dRangeX2 / 2.0;
									double dYRangeMin = -dRangeY2 / 2.0;
									switch (this.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries.Title.Text = "Peak";
										intensityGridSeries.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries.ValueRangePalette.Steps.Clear();
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
										for (int y9 = 0; y9 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y9++)
										{
											for (int x9 = 0; x9 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x9++)
											{
												int iIdx5 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y9 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x9;
												int iYIdx = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y9 - 1;
												intensityPoints[x9, iYIdx].X = dXRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x9;
												intensityPoints[x9, iYIdx].Y = dYRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y9;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx5].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
												{
													intensityPoints[x9, iYIdx].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx5].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
												{
													intensityPoints[x9, iYIdx].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
												}
												else
												{
													intensityPoints[x9, iYIdx].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx5].m_dPeak;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries.Title.Text = "FWHM";
										intensityGridSeries.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries.ValueRangePalette.Steps.Clear();
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
										for (int y10 = 0; y10 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y10++)
										{
											for (int x10 = 0; x10 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x10++)
											{
												int iIdx6 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y10 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x10;
												int iYIdx2 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y10 - 1;
												intensityPoints[x10, iYIdx2].X = dXRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x10;
												intensityPoints[x10, iYIdx2].Y = dYRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y10;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx6].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
												{
													intensityPoints[x10, iYIdx2].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx6].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
												{
													intensityPoints[x10, iYIdx2].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
												}
												else
												{
													intensityPoints[x10, iYIdx2].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx6].m_dFwhm;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries.Title.Text = "Integration";
										intensityGridSeries.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries.ValueRangePalette.Steps.Clear();
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
										for (int y11 = 0; y11 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y11++)
										{
											for (int x11 = 0; x11 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x11++)
											{
												int iIdx7 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y11 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x11;
												int iYIdx3 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y11 - 1;
												intensityPoints[x11, iYIdx3].X = dXRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x11;
												intensityPoints[x11, iYIdx3].Y = dYRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y11;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx7].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
												{
													intensityPoints[x11, iYIdx3].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx7].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
												{
													intensityPoints[x11, iYIdx3].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
												}
												else
												{
													intensityPoints[x11, iYIdx3].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx7].m_dIntegral;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries.Title.Text = "Wavelength";
										intensityGridSeries.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries.ValueRangePalette.Steps.Clear();
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
										intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
										for (int y12 = 0; y12 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y12++)
										{
											for (int x12 = 0; x12 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x12++)
											{
												int iIdx8 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y12 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x12;
												int iYIdx4 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y12 - 1;
												intensityPoints[x12, iYIdx4].X = dXRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x12;
												intensityPoints[x12, iYIdx4].Y = dYRangeMin + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y12;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx8].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
												{
													intensityPoints[x12, iYIdx4].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx8].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
												{
													intensityPoints[x12, iYIdx4].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
												}
												else
												{
													intensityPoints[x12, iYIdx4].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx8].m_dWavelength;
												}
											}
										}
										break;
									}
									intensityGridSeries.Data = intensityPoints;
									intensityGridSeries.TraceMouseCell = false;
									this.chart_image.ViewXY.ZoomToFit();
									int iWidth2 = this.chart_image.Width - this.chart_image.ViewXY.Margins.Left - this.chart_image.ViewXY.Margins.Right;
									int iHeight2 = this.chart_image.Height - this.chart_image.ViewXY.Margins.Top - this.chart_image.ViewXY.Margins.Bottom;
									float num6 = (float)iWidth2 / (float)iHeight2;
									float fImgAspect2 = (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
									if (num6 > fImgAspect2)
									{
										double dDispWidth2 = (double)iHeight2 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
										double dG3 = dRangeX2 * (double)iWidth2 / dDispWidth2;
										this.chart_image.ViewXY.XAxes[0].SetRange(-dG3 / 2.0, dG3 / 2.0);
										this.chart_image.ViewXY.YAxes[0].SetRange(-dRangeY2 / 2.0, dRangeY2 / 2.0);
									}
									else
									{
										double dDispHeight2 = (double)iWidth2 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX;
										double dG4 = dRangeY2 * (double)iHeight2 / dDispHeight2;
										this.chart_image.ViewXY.XAxes[0].SetRange(-dRangeX2 / 2.0, dRangeX2 / 2.0);
										this.chart_image.ViewXY.YAxes[0].SetRange(-dG4 / 2.0, dG4 / 2.0);
									}
									this.chart_image.ViewXY.LegendBoxes[0].AutoSize = false;
									this.chart_image.ViewXY.LegendBoxes[0].Height = 240;
									this.chart_image.ViewXY.LegendBoxes[0].Width = 60;
									iHeight2 = (int)this.chart_image.View3D.Dimensions.Z;
									iWidth2 = (int)this.chart_image.View3D.Dimensions.X;
									if (num6 > fImgAspect2)
									{
										double dDispWidth3 = (double)iHeight2 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
										double dG5 = dRangeX2 * (double)iWidth2 / dDispWidth3;
										this.chart_image.View3D.XAxisPrimary3D.SetRange(-dG5 / 2.0, dG5 / 2.0);
										this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dRangeY2 / 2.0, dRangeY2 / 2.0);
									}
									else
									{
										double dDispHeight3 = (double)iWidth2 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX;
										double dG6 = dRangeY2 * (double)iHeight2 / dDispHeight3;
										this.chart_image.View3D.XAxisPrimary3D.SetRange(-dRangeX2 / 2.0, dRangeX2 / 2.0);
										this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dG6 / 2.0, dG6 / 2.0);
									}
									SurfaceGridSeries3D surfaceGridSeries3D = new SurfaceGridSeries3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									surfaceGridSeries3D.Fill = SurfaceFillStyle.PalettedByY;
									surfaceGridSeries3D.WireframeType = SurfaceWireframeType3D.None;
									surfaceGridSeries3D.SuppressLighting = true;
									surfaceGridSeries3D.SetSize(this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX, this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY);
									surfaceGridSeries3D.SetRangesXZ(-dRangeX2 / 2.0, dRangeX2 / 2.0, -dRangeY2 / 2.0, dRangeY2 / 2.0);
									surfaceGridSeries3D.ContourLineType = ContourLineType3D.None;
									surfaceGridSeries3D.ColorSaturation = 100.0;
									switch (this.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										surfaceGridSeries3D.Title.Text = "Peak";
										this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Peak";
										this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak);
										surfaceGridSeries3D.ContourPalette.Steps.Clear();
										surfaceGridSeries3D.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
										for (int y13 = 0; y13 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y13++)
										{
											for (int x13 = 0; x13 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x13++)
											{
												int iIdx9 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y13 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x13;
												int iYIdx5 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y13 - 1;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx9].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
												{
													surfaceGridSeries3D.Data[x13, iYIdx5].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx9].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
												{
													surfaceGridSeries3D.Data[x13, iYIdx5].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
												}
												else
												{
													surfaceGridSeries3D.Data[x13, iYIdx5].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx9].m_dPeak;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										surfaceGridSeries3D.Title.Text = "FWHM";
										this.chart_image.View3D.YAxisPrimary3D.Title.Text = "FWHM";
										this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm);
										surfaceGridSeries3D.ContourPalette.Steps.Clear();
										surfaceGridSeries3D.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
										for (int y14 = 0; y14 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y14++)
										{
											for (int x14 = 0; x14 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x14++)
											{
												int iIdx10 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y14 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x14;
												int iYIdx6 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y14 - 1;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx10].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
												{
													surfaceGridSeries3D.Data[x14, iYIdx6].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx10].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
												{
													surfaceGridSeries3D.Data[x14, iYIdx6].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
												}
												else
												{
													surfaceGridSeries3D.Data[x14, iYIdx6].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx10].m_dFwhm;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										surfaceGridSeries3D.Title.Text = "Integration";
										this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Integration";
										this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral);
										surfaceGridSeries3D.ContourPalette.Steps.Clear();
										surfaceGridSeries3D.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
										for (int y15 = 0; y15 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y15++)
										{
											for (int x15 = 0; x15 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x15++)
											{
												int iIdx11 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y15 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x15;
												int iYIdx7 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y15 - 1;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx11].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
												{
													surfaceGridSeries3D.Data[x15, iYIdx7].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx11].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
												{
													surfaceGridSeries3D.Data[x15, iYIdx7].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
												}
												else
												{
													surfaceGridSeries3D.Data[x15, iYIdx7].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx11].m_dIntegral;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										surfaceGridSeries3D.Title.Text = "Wavelength";
										this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Wavelength";
										this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength);
										surfaceGridSeries3D.ContourPalette.Steps.Clear();
										surfaceGridSeries3D.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
										for (int y16 = 0; y16 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y16++)
										{
											for (int x16 = 0; x16 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x16++)
											{
												int iIdx12 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_iSelectedPosZ + y16 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x16;
												int iYIdx8 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y16 - 1;
												if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx12].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
												{
													surfaceGridSeries3D.Data[x16, iYIdx8].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
												}
												else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx12].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
												{
													surfaceGridSeries3D.Data[x16, iYIdx8].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
												}
												else
												{
													surfaceGridSeries3D.Data[x16, iYIdx8].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx12].m_dWavelength;
												}
											}
										}
										break;
									}
									surfaceGridSeries3D.InvalidateData();
									this.chart_image.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D);
									surfaceGridSeries3D.MouseTraceCellChanged += this.surfaceGridSeries3D_MouseTraceCellChanged;
									surfaceGridSeries3D.TraceMouseCell = false;
									surfaceGridSeries3D.MouseInteraction = true;
									this.chart_image.View3D.LegendBox.AutoSize = false;
									this.chart_image.View3D.LegendBox.Height = 240;
									this.chart_image.View3D.LegendBox.Width = 65;
									this.chart_image.View3D.Rectangles.Clear();
									Rectangle3D _planeX = new Rectangle3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									_planeX.Center.SetValues(0.0, (this.chart_image.View3D.YAxisPrimary3D.Minimum + this.chart_image.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
									_planeX.Size.Height = (double)this.chart_image.View3D.Dimensions.Z;
									_planeX.Size.Width = (double)this.chart_image.View3D.Dimensions.Y;
									_planeX.Fill.UseImage = false;
									_planeX.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
									_planeX.Rotation.SetValues(0.0, 0.0, -90.0);
									_planeX.MouseInteraction = false;
									_planeX.Center.X = this.m_selectedIntensityPoint.X;
									this.chart_image.View3D.Rectangles.Add(_planeX);
									Rectangle3D _planeZ = new Rectangle3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									_planeZ.Center.SetValues(0.0, (this.chart_image.View3D.YAxisPrimary3D.Minimum + this.chart_image.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
									_planeZ.Size.Height = (double)this.chart_image.View3D.Dimensions.Y;
									_planeZ.Size.Width = (double)this.chart_image.View3D.Dimensions.Z;
									_planeZ.Fill.UseImage = false;
									_planeZ.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
									_planeZ.Rotation.SetValues(-90.0, 0.0, 0.0);
									_planeZ.MouseInteraction = false;
									_planeZ.Center.Z = this.m_selectedIntensityPoint.Y;
									this.chart_image.View3D.Rectangles.Add(_planeZ);
								}
							}
						}
					}
					else
					{
						MapRoiViewControl.IMAGE_UPDATE_TYPE imageUpdateType = this.m_imageUpdateType;
						if (imageUpdateType != MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE)
						{
							if (imageUpdateType == MapRoiViewControl.IMAGE_UPDATE_TYPE.CROSSHAIR)
							{
								FreeformPointLineSeries freeformPointLineSeries2 = this.chart_image.ViewXY.FreeformPointLineSeries[0];
								FreeformPointLineSeries horizontal2 = this.chart_image.ViewXY.FreeformPointLineSeries[1];
								freeformPointLineSeries2.Points[0].X = this.m_selectedIntensityPoint.X;
								freeformPointLineSeries2.Points[1].X = this.m_selectedIntensityPoint.X;
								freeformPointLineSeries2.Points[0].Y = -99999999.0;
								freeformPointLineSeries2.Points[1].Y = 99999999.0;
								freeformPointLineSeries2.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
								horizontal2.Points[0].X = -99999999.0;
								horizontal2.Points[1].X = 99999999.0;
								horizontal2.Points[0].Y = this.m_selectedIntensityPoint.Y;
								horizontal2.Points[1].Y = this.m_selectedIntensityPoint.Y;
								horizontal2.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
								Rectangle3D planeX2 = this.chart_image.View3D.Rectangles[0];
								Rectangle3D rectangle3D2 = this.chart_image.View3D.Rectangles[1];
								planeX2.Center.X = this.m_selectedIntensityPoint.X;
								rectangle3D2.Center.Z = this.m_selectedIntensityPoint.Y;
								planeX2.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
								rectangle3D2.Visible = this.m_listMapRoi[this.m_iRoiNumber].m_bIsCrosshairVisible;
							}
						}
						else
						{
							IntensityGridSeries intensityGridSeries2 = this.chart_image.ViewXY.IntensityGridSeries[0];
							intensityGridSeries2.Clear();
							double dRangeX3 = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
							double dRangeY3 = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * 1000.0;
							intensityGridSeries2.SetRangesXY(-dRangeX3 / 2.0, dRangeX3 / 2.0, -dRangeY3 / 2.0, dRangeY3 / 2.0);
							IntensityPoint[,] intensityPoints2 = new IntensityPoint[this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX, this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY];
							double dXRangeMin2 = -dRangeX3 / 2.0;
							double dYRangeMin2 = -dRangeY3 / 2.0;
							switch (this.m_mapDataTarget)
							{
							case Constants.MAPDATA_TARGET.PEAK:
								intensityGridSeries2.Title.Text = "Peak";
								intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
								intensityGridSeries2.ValueRangePalette.Steps.Clear();
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
								for (int y17 = 0; y17 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y17++)
								{
									for (int x17 = 0; x17 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x17++)
									{
										int iIdx13 = y17 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x17;
										int iYIdx9 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y17 - 1;
										intensityPoints2[x17, iYIdx9].X = dXRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x17;
										intensityPoints2[x17, iYIdx9].Y = dYRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y17;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx13].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
										{
											intensityPoints2[x17, iYIdx9].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx13].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
										{
											intensityPoints2[x17, iYIdx9].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
										}
										else
										{
											intensityPoints2[x17, iYIdx9].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx13].m_dPeak;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.FWHM:
								intensityGridSeries2.Title.Text = "FWHM";
								intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
								intensityGridSeries2.ValueRangePalette.Steps.Clear();
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
								for (int y18 = 0; y18 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y18++)
								{
									for (int x18 = 0; x18 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x18++)
									{
										int iIdx14 = y18 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x18;
										int iYIdx10 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y18 - 1;
										intensityPoints2[x18, iYIdx10].X = dXRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x18;
										intensityPoints2[x18, iYIdx10].Y = dYRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y18;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx14].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
										{
											intensityPoints2[x18, iYIdx10].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx14].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
										{
											intensityPoints2[x18, iYIdx10].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
										}
										else
										{
											intensityPoints2[x18, iYIdx10].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx14].m_dFwhm;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.INTEGRAL:
								intensityGridSeries2.Title.Text = "Integration";
								intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
								intensityGridSeries2.ValueRangePalette.Steps.Clear();
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
								for (int y19 = 0; y19 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y19++)
								{
									for (int x19 = 0; x19 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x19++)
									{
										int iIdx15 = y19 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x19;
										int iYIdx11 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y19 - 1;
										intensityPoints2[x19, iYIdx11].X = dXRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x19;
										intensityPoints2[x19, iYIdx11].Y = dYRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y19;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx15].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
										{
											intensityPoints2[x19, iYIdx11].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx15].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
										{
											intensityPoints2[x19, iYIdx11].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
										}
										else
										{
											intensityPoints2[x19, iYIdx11].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx15].m_dIntegral;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.WAVELENGTH:
								intensityGridSeries2.Title.Text = "Wavelength";
								intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
								intensityGridSeries2.ValueRangePalette.Steps.Clear();
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
								intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
								for (int y20 = 0; y20 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y20++)
								{
									for (int x20 = 0; x20 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x20++)
									{
										int iIdx16 = y20 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x20;
										int iYIdx12 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y20 - 1;
										intensityPoints2[x20, iYIdx12].X = dXRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)x20;
										intensityPoints2[x20, iYIdx12].Y = dYRangeMin2 + this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY * (double)y20;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx16].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
										{
											intensityPoints2[x20, iYIdx12].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx16].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
										{
											intensityPoints2[x20, iYIdx12].Value = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
										}
										else
										{
											intensityPoints2[x20, iYIdx12].Value = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx16].m_dWavelength;
										}
									}
								}
								break;
							}
							intensityGridSeries2.Data = intensityPoints2;
							intensityGridSeries2.TraceMouseCell = false;
							this.chart_image.ViewXY.ZoomToFit();
							int iWidth3 = this.chart_image.Width - this.chart_image.ViewXY.Margins.Left - this.chart_image.ViewXY.Margins.Right;
							int iHeight3 = this.chart_image.Height - this.chart_image.ViewXY.Margins.Top - this.chart_image.ViewXY.Margins.Bottom;
							float num7 = (float)iWidth3 / (float)iHeight3;
							float fImgAspect3 = (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
							if (num7 > fImgAspect3)
							{
								double dDispWidth4 = (double)iHeight3 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
								double dG7 = dRangeX3 * (double)iWidth3 / dDispWidth4;
								this.chart_image.ViewXY.XAxes[0].SetRange(-dG7 / 2.0, dG7 / 2.0);
								this.chart_image.ViewXY.YAxes[0].SetRange(-dRangeY3 / 2.0, dRangeY3 / 2.0);
							}
							else
							{
								double dDispHeight4 = (double)iWidth3 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX;
								double dG8 = dRangeY3 * (double)iHeight3 / dDispHeight4;
								this.chart_image.ViewXY.XAxes[0].SetRange(-dRangeX3 / 2.0, dRangeX3 / 2.0);
								this.chart_image.ViewXY.YAxes[0].SetRange(-dG8 / 2.0, dG8 / 2.0);
							}
							this.chart_image.ViewXY.LegendBoxes[0].AutoSize = false;
							this.chart_image.ViewXY.LegendBoxes[0].Height = 240;
							this.chart_image.ViewXY.LegendBoxes[0].Width = 60;
							this.chart_image.View3D.SurfaceGridSeries3D.Clear();
							iHeight3 = (int)this.chart_image.View3D.Dimensions.Z;
							iWidth3 = (int)this.chart_image.View3D.Dimensions.X;
							if (num7 > fImgAspect3)
							{
								double dDispWidth5 = (double)iHeight3 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY;
								double dG9 = dRangeX3 * (double)iWidth3 / dDispWidth5;
								this.chart_image.View3D.XAxisPrimary3D.SetRange(-dG9 / 2.0, dG9 / 2.0);
								this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dRangeY3 / 2.0, dRangeY3 / 2.0);
							}
							else
							{
								double dDispHeight5 = (double)iWidth3 * (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY / (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX;
								double dG10 = dRangeY3 * (double)iHeight3 / dDispHeight5;
								this.chart_image.View3D.XAxisPrimary3D.SetRange(-dRangeX3 / 2.0, dRangeX3 / 2.0);
								this.chart_image.View3D.ZAxisPrimary3D.SetRange(-dG10 / 2.0, dG10 / 2.0);
							}
							SurfaceGridSeries3D surfaceGridSeries3D2 = new SurfaceGridSeries3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
							surfaceGridSeries3D2.Fill = SurfaceFillStyle.PalettedByY;
							surfaceGridSeries3D2.WireframeType = SurfaceWireframeType3D.None;
							surfaceGridSeries3D2.SuppressLighting = true;
							surfaceGridSeries3D2.SetSize(this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX, this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY);
							surfaceGridSeries3D2.SetRangesXZ(-dRangeX3 / 2.0, dRangeX3 / 2.0, -dRangeY3 / 2.0, dRangeY3 / 2.0);
							surfaceGridSeries3D2.ContourLineType = ContourLineType3D.None;
							surfaceGridSeries3D2.ColorSaturation = 100.0;
							switch (this.m_mapDataTarget)
							{
							case Constants.MAPDATA_TARGET.PEAK:
								surfaceGridSeries3D2.Title.Text = "Peak";
								this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Peak";
								this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak);
								surfaceGridSeries3D2.ContourPalette.Steps.Clear();
								surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak));
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak));
								for (int y21 = 0; y21 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y21++)
								{
									for (int x21 = 0; x21 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x21++)
									{
										int iIdx17 = y21 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x21;
										int iYIdx13 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y21 - 1;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx17].m_dPeak < this.m_listMapRoi[this.m_iRoiNumber].m_dMinPeak)
										{
											surfaceGridSeries3D2.Data[x21, iYIdx13].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinPeak;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx17].m_dPeak > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxPeak)
										{
											surfaceGridSeries3D2.Data[x21, iYIdx13].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxPeak;
										}
										else
										{
											surfaceGridSeries3D2.Data[x21, iYIdx13].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx17].m_dPeak;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.FWHM:
								surfaceGridSeries3D2.Title.Text = "FWHM";
								this.chart_image.View3D.YAxisPrimary3D.Title.Text = "FWHM";
								this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm);
								surfaceGridSeries3D2.ContourPalette.Steps.Clear();
								surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm));
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm));
								for (int y22 = 0; y22 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y22++)
								{
									for (int x22 = 0; x22 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x22++)
									{
										int iIdx18 = y22 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x22;
										int iYIdx14 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y22 - 1;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx18].m_dFwhm < this.m_listMapRoi[this.m_iRoiNumber].m_dMinFwhm)
										{
											surfaceGridSeries3D2.Data[x22, iYIdx14].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinFwhm;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx18].m_dFwhm > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxFwhm)
										{
											surfaceGridSeries3D2.Data[x22, iYIdx14].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxFwhm;
										}
										else
										{
											surfaceGridSeries3D2.Data[x22, iYIdx14].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx18].m_dFwhm;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.INTEGRAL:
								surfaceGridSeries3D2.Title.Text = "Integration";
								this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Integration";
								this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral);
								surfaceGridSeries3D2.ContourPalette.Steps.Clear();
								surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral));
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral));
								for (int y23 = 0; y23 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y23++)
								{
									for (int x23 = 0; x23 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x23++)
									{
										int iIdx19 = y23 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x23;
										int iYIdx15 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y23 - 1;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx19].m_dIntegral < this.m_listMapRoi[this.m_iRoiNumber].m_dMinIntegral)
										{
											surfaceGridSeries3D2.Data[x23, iYIdx15].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinIntegral;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx19].m_dIntegral > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxIntegral)
										{
											surfaceGridSeries3D2.Data[x23, iYIdx15].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxIntegral;
										}
										else
										{
											surfaceGridSeries3D2.Data[x23, iYIdx15].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx19].m_dIntegral;
										}
									}
								}
								break;
							case Constants.MAPDATA_TARGET.WAVELENGTH:
								surfaceGridSeries3D2.Title.Text = "Wavelength";
								this.chart_image.View3D.YAxisPrimary3D.Title.Text = "Wavelength";
								this.chart_image.View3D.YAxisPrimary3D.SetRange(this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength, this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength);
								surfaceGridSeries3D2.ContourPalette.Steps.Clear();
								surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_minColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength));
								surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_listMapRoi[this.m_iRoiNumber].m_maxColor, this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength));
								for (int y24 = 0; y24 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY; y24++)
								{
									for (int x24 = 0; x24 < this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX; x24++)
									{
										int iIdx20 = y24 * this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX + x24;
										int iYIdx16 = this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY - y24 - 1;
										if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx20].m_dWavelength < this.m_listMapRoi[this.m_iRoiNumber].m_dMinWavelength)
										{
											surfaceGridSeries3D2.Data[x24, iYIdx16].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMinWavelength;
										}
										else if (this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx20].m_dWavelength > this.m_listMapRoi[this.m_iRoiNumber].m_dMaxWavelength)
										{
											surfaceGridSeries3D2.Data[x24, iYIdx16].Y = this.m_listMapRoi[this.m_iRoiNumber].m_dOrgMaxWavelength;
										}
										else
										{
											surfaceGridSeries3D2.Data[x24, iYIdx16].Y = this.m_listMapRoi[this.m_iRoiNumber].m_data[iIdx20].m_dWavelength;
										}
									}
								}
								break;
							}
							surfaceGridSeries3D2.InvalidateData();
							this.chart_image.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D2);
							surfaceGridSeries3D2.MouseTraceCellChanged += this.surfaceGridSeries3D_MouseTraceCellChanged;
							surfaceGridSeries3D2.TraceMouseCell = false;
							surfaceGridSeries3D2.MouseInteraction = true;
							this.chart_image.View3D.LegendBox.AutoSize = false;
							this.chart_image.View3D.LegendBox.Height = 240;
							this.chart_image.View3D.LegendBox.Width = 65;
							this.chart_image.View3D.Rectangles.Clear();
							Rectangle3D _planeX2 = new Rectangle3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
							_planeX2.Center.SetValues(0.0, (this.chart_image.View3D.YAxisPrimary3D.Minimum + this.chart_image.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
							_planeX2.Size.Height = (double)this.chart_image.View3D.Dimensions.Z;
							_planeX2.Size.Width = (double)this.chart_image.View3D.Dimensions.Y;
							_planeX2.Fill.UseImage = false;
							_planeX2.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
							_planeX2.Rotation.SetValues(0.0, 0.0, -90.0);
							_planeX2.MouseInteraction = false;
							_planeX2.Center.X = this.m_selectedIntensityPoint.X;
							this.chart_image.View3D.Rectangles.Add(_planeX2);
							Rectangle3D _planeZ2 = new Rectangle3D(this.chart_image.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
							_planeZ2.Center.SetValues(0.0, (this.chart_image.View3D.YAxisPrimary3D.Minimum + this.chart_image.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
							_planeZ2.Size.Height = (double)this.chart_image.View3D.Dimensions.Y;
							_planeZ2.Size.Width = (double)this.chart_image.View3D.Dimensions.Z;
							_planeZ2.Fill.UseImage = false;
							_planeZ2.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_listMapRoi[this.m_iRoiNumber].m_crosshairColor);
							_planeZ2.Rotation.SetValues(-90.0, 0.0, 0.0);
							_planeZ2.MouseInteraction = false;
							_planeZ2.Center.Z = this.m_selectedIntensityPoint.Y;
							this.chart_image.View3D.Rectangles.Add(_planeZ2);
						}
					}
					if (this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX == 1 || this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY == 1)
					{
						this.chart_image.ViewXY.IntensityGridSeries[0].PixelRendering = true;
					}
					else
					{
						this.chart_image.ViewXY.IntensityGridSeries[0].PixelRendering = false;
					}
					if (this.chart_image.GetBeginUpdateCount() > 0)
					{
						this.chart_image.EndUpdate();
					}
				}
			}
			catch (Exception)
			{
				if (this.chart_image.GetBeginUpdateCount() > 0)
				{
					this.chart_image.EndUpdate();
				}
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00074D4C File Offset: 0x00072F4C
		private void ckb_stackView_CheckedChanged(object sender, EventArgs e)
		{
			if (this.ckb_stackView.Checked)
			{
				this.chart_image.ActiveView = ActiveView.View3D;
				this.rbtn_2dView.Enabled = false;
				this.rbtn_3dView.Enabled = false;
				if ((float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX / (float)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY < 1f)
				{
					double dRatio = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeY * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY / ((double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepZ);
					dRatio = 150.0 / dRatio;
				}
				else
				{
					double dRatio = (double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeX * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepXY / ((double)this.m_listMapRoi[this.m_iRoiNumber].m_iMapSizeZ * this.m_listMapRoi[this.m_iRoiNumber].m_dMapStepZ);
					dRatio = 150.0 / dRatio;
				}
				this.chart_image.View3D.Dimensions.Y = 100f;
				this.chart_image.View3D.WallOnBack.Visible = false;
				this.chart_image.View3D.WallOnBottom.Visible = false;
				this.chart_image.View3D.WallOnFront.Visible = false;
				this.chart_image.View3D.WallOnLeft.Visible = false;
				this.chart_image.View3D.WallOnRight.Visible = false;
				this.chart_image.View3D.WallOnTop.Visible = false;
			}
			else
			{
				this.rbtn_2dView.Enabled = true;
				this.rbtn_3dView.Enabled = true;
				if (this.rbtn_2dView.Checked)
				{
					this.chart_image.ActiveView = ActiveView.ViewXY;
				}
				else if (this.rbtn_3dView.Checked)
				{
					this.chart_image.ActiveView = ActiveView.View3D;
				}
				this.chart_image.View3D.Dimensions.Y = 100f;
				this.chart_image.View3D.WallOnBack.Visible = true;
				this.chart_image.View3D.WallOnBottom.Visible = true;
				this.chart_image.View3D.WallOnFront.Visible = true;
				this.chart_image.View3D.WallOnLeft.Visible = true;
				this.chart_image.View3D.WallOnRight.Visible = true;
				this.chart_image.View3D.WallOnTop.Visible = true;
			}
			this.m_imageUpdateType = MapRoiViewControl.IMAGE_UPDATE_TYPE.IMAGE;
			this.UpdateROIImage();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0007503D File Offset: 0x0007323D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0007505C File Offset: 0x0007325C
		private void InitializeComponent()
		{
			this.panel8 = new Panel();
			this.btn_expandView = new Button();
			this.btn_saveImageWithTargetData = new Button();
			this.btn_copyToclipboard = new Button();
			this.btn_saveImage = new Button();
			this.panel13 = new Panel();
			this.panel14 = new Panel();
			this.panel4 = new Panel();
			this.ckb_stackView = new MetroCheckBox();
			this.rbtn_3dView = new MetroRadioButton();
			this.rbtn_2dView = new MetroRadioButton();
			this.panel3 = new Panel();
			this.panel1 = new Panel();
			this.panel2 = new Panel();
			this.lb_roiNumber = new MetroLabel();
			this.pn_chartImage = new Panel();
			this.panel8.SuspendLayout();
			this.panel13.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel8.BackColor = Color.Transparent;
			this.panel8.Controls.Add(this.btn_expandView);
			this.panel8.Controls.Add(this.btn_saveImageWithTargetData);
			this.panel8.Controls.Add(this.btn_copyToclipboard);
			this.panel8.Controls.Add(this.btn_saveImage);
			this.panel8.Controls.Add(this.panel13);
			this.panel8.Controls.Add(this.panel4);
			this.panel8.Controls.Add(this.ckb_stackView);
			this.panel8.Controls.Add(this.rbtn_3dView);
			this.panel8.Controls.Add(this.rbtn_2dView);
			this.panel8.Controls.Add(this.panel3);
			this.panel8.Controls.Add(this.panel1);
			this.panel8.Controls.Add(this.lb_roiNumber);
			this.panel8.Dock = DockStyle.Bottom;
			this.panel8.Location = new Point(0, 280);
			this.panel8.Margin = new Padding(3, 4, 3, 4);
			this.panel8.Name = "panel8";
			this.panel8.Size = new Size(440, 25);
			this.panel8.TabIndex = 7;
			this.btn_expandView.BackColor = Color.FromArgb(17, 17, 17);
			this.btn_expandView.Dock = DockStyle.Left;
			this.btn_expandView.FlatAppearance.BorderColor = Color.FromArgb(17, 17, 17);
			this.btn_expandView.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
			this.btn_expandView.FlatStyle = FlatStyle.Flat;
			this.btn_expandView.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			this.btn_expandView.ForeColor = Color.White;
			this.btn_expandView.Image = Resources.magnifier_zoom_in;
			this.btn_expandView.ImageAlign = ContentAlignment.TopCenter;
			this.btn_expandView.Location = new Point(296, 0);
			this.btn_expandView.Margin = new Padding(3, 4, 3, 4);
			this.btn_expandView.Name = "btn_expandView";
			this.btn_expandView.Size = new Size(30, 25);
			this.btn_expandView.TabIndex = 165;
			this.btn_expandView.UseVisualStyleBackColor = false;
			this.btn_expandView.Visible = false;
			this.btn_expandView.Click += this.btn_expandView_Click;
			this.btn_saveImageWithTargetData.BackColor = Color.FromArgb(17, 17, 17);
			this.btn_saveImageWithTargetData.Dock = DockStyle.Left;
			this.btn_saveImageWithTargetData.FlatAppearance.BorderColor = Color.FromArgb(17, 17, 17);
			this.btn_saveImageWithTargetData.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
			this.btn_saveImageWithTargetData.FlatStyle = FlatStyle.Flat;
			this.btn_saveImageWithTargetData.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			this.btn_saveImageWithTargetData.ForeColor = Color.White;
			this.btn_saveImageWithTargetData.Image = Resources.page_white_picture;
			this.btn_saveImageWithTargetData.Location = new Point(266, 0);
			this.btn_saveImageWithTargetData.Margin = new Padding(3, 4, 3, 4);
			this.btn_saveImageWithTargetData.Name = "btn_saveImageWithTargetData";
			this.btn_saveImageWithTargetData.Size = new Size(30, 25);
			this.btn_saveImageWithTargetData.TabIndex = 164;
			this.btn_saveImageWithTargetData.UseVisualStyleBackColor = false;
			this.btn_saveImageWithTargetData.Click += this.btn_saveImageWithTargetData_Click;
			this.btn_copyToclipboard.BackColor = Color.FromArgb(17, 17, 17);
			this.btn_copyToclipboard.Dock = DockStyle.Left;
			this.btn_copyToclipboard.FlatAppearance.BorderColor = Color.FromArgb(17, 17, 17);
			this.btn_copyToclipboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
			this.btn_copyToclipboard.FlatStyle = FlatStyle.Flat;
			this.btn_copyToclipboard.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			this.btn_copyToclipboard.ForeColor = Color.White;
			this.btn_copyToclipboard.Image = Resources.picture_go;
			this.btn_copyToclipboard.Location = new Point(236, 0);
			this.btn_copyToclipboard.Margin = new Padding(3, 4, 3, 4);
			this.btn_copyToclipboard.Name = "btn_copyToclipboard";
			this.btn_copyToclipboard.Size = new Size(30, 25);
			this.btn_copyToclipboard.TabIndex = 163;
			this.btn_copyToclipboard.UseVisualStyleBackColor = false;
			this.btn_copyToclipboard.Click += this.btn_copyToclipboard_Click;
			this.btn_saveImage.BackColor = Color.FromArgb(17, 17, 17);
			this.btn_saveImage.Dock = DockStyle.Left;
			this.btn_saveImage.FlatAppearance.BorderColor = Color.FromArgb(17, 17, 17);
			this.btn_saveImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
			this.btn_saveImage.FlatStyle = FlatStyle.Flat;
			this.btn_saveImage.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			this.btn_saveImage.ForeColor = Color.White;
			this.btn_saveImage.Image = Resources.picture_save;
			this.btn_saveImage.Location = new Point(206, 0);
			this.btn_saveImage.Margin = new Padding(3, 4, 3, 4);
			this.btn_saveImage.Name = "btn_saveImage";
			this.btn_saveImage.Size = new Size(30, 25);
			this.btn_saveImage.TabIndex = 162;
			this.btn_saveImage.UseVisualStyleBackColor = false;
			this.btn_saveImage.Click += this.btn_saveImage_Click;
			this.panel13.BackColor = Color.Transparent;
			this.panel13.Controls.Add(this.panel14);
			this.panel13.Dock = DockStyle.Left;
			this.panel13.Location = new Point(205, 0);
			this.panel13.Margin = new Padding(3, 4, 3, 4);
			this.panel13.Name = "panel13";
			this.panel13.Padding = new Padding(0, 7, 0, 7);
			this.panel13.Size = new Size(1, 25);
			this.panel13.TabIndex = 161;
			this.panel14.BackColor = Color.DimGray;
			this.panel14.Dock = DockStyle.Fill;
			this.panel14.Location = new Point(0, 7);
			this.panel14.Margin = new Padding(3, 4, 3, 4);
			this.panel14.Name = "panel14";
			this.panel14.Size = new Size(1, 11);
			this.panel14.TabIndex = 0;
			this.panel4.Dock = DockStyle.Left;
			this.panel4.Location = new Point(200, 0);
			this.panel4.Name = "panel4";
			this.panel4.Size = new Size(5, 25);
			this.panel4.TabIndex = 160;
			this.ckb_stackView.AutoSize = true;
			this.ckb_stackView.Dock = DockStyle.Left;
			this.ckb_stackView.ForeColor = Color.White;
			this.ckb_stackView.Location = new Point(121, 0);
			this.ckb_stackView.Name = "ckb_stackView";
			this.ckb_stackView.Size = new Size(79, 25);
			this.ckb_stackView.TabIndex = 159;
			this.ckb_stackView.Text = "Stack View";
			this.ckb_stackView.Theme = MetroThemeStyle.Dark;
			this.ckb_stackView.UseCustomForeColor = true;
			this.ckb_stackView.UseSelectable = true;
			this.ckb_stackView.CheckedChanged += this.ckb_stackView_CheckedChanged;
			this.rbtn_3dView.BackColor = Color.Transparent;
			this.rbtn_3dView.Dock = DockStyle.Left;
			this.rbtn_3dView.ForeColor = Color.White;
			this.rbtn_3dView.Location = new Point(81, 0);
			this.rbtn_3dView.Margin = new Padding(3, 4, 3, 4);
			this.rbtn_3dView.Name = "rbtn_3dView";
			this.rbtn_3dView.Size = new Size(40, 25);
			this.rbtn_3dView.TabIndex = 147;
			this.rbtn_3dView.Text = "3D";
			this.rbtn_3dView.Theme = MetroThemeStyle.Dark;
			this.rbtn_3dView.UseSelectable = true;
			this.rbtn_3dView.CheckedChanged += this.rbtn_3dView_CheckedChanged;
			this.rbtn_2dView.BackColor = Color.Transparent;
			this.rbtn_2dView.Checked = true;
			this.rbtn_2dView.Dock = DockStyle.Left;
			this.rbtn_2dView.ForeColor = Color.White;
			this.rbtn_2dView.Location = new Point(41, 0);
			this.rbtn_2dView.Margin = new Padding(3, 4, 3, 4);
			this.rbtn_2dView.Name = "rbtn_2dView";
			this.rbtn_2dView.Size = new Size(40, 25);
			this.rbtn_2dView.TabIndex = 146;
			this.rbtn_2dView.TabStop = true;
			this.rbtn_2dView.Text = "2D";
			this.rbtn_2dView.Theme = MetroThemeStyle.Dark;
			this.rbtn_2dView.UseSelectable = true;
			this.rbtn_2dView.CheckedChanged += this.rbtn_2dView_CheckedChanged;
			this.panel3.Dock = DockStyle.Left;
			this.panel3.Location = new Point(31, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new Size(10, 25);
			this.panel3.TabIndex = 143;
			this.panel1.BackColor = Color.Transparent;
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = DockStyle.Left;
			this.panel1.Location = new Point(30, 0);
			this.panel1.Margin = new Padding(3, 4, 3, 4);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new Padding(0, 7, 0, 7);
			this.panel1.Size = new Size(1, 25);
			this.panel1.TabIndex = 142;
			this.panel2.BackColor = Color.DimGray;
			this.panel2.Dock = DockStyle.Fill;
			this.panel2.Location = new Point(0, 7);
			this.panel2.Margin = new Padding(3, 4, 3, 4);
			this.panel2.Name = "panel2";
			this.panel2.Size = new Size(1, 11);
			this.panel2.TabIndex = 0;
			this.lb_roiNumber.BackColor = Color.Transparent;
			this.lb_roiNumber.Dock = DockStyle.Left;
			this.lb_roiNumber.FontSize = MetroLabelSize.Small;
			this.lb_roiNumber.FontWeight = MetroLabelWeight.Regular;
			this.lb_roiNumber.Location = new Point(0, 0);
			this.lb_roiNumber.Name = "lb_roiNumber";
			this.lb_roiNumber.Size = new Size(30, 25);
			this.lb_roiNumber.TabIndex = 138;
			this.lb_roiNumber.Text = "# 0";
			this.lb_roiNumber.TextAlign = ContentAlignment.MiddleLeft;
			this.lb_roiNumber.Theme = MetroThemeStyle.Dark;
			this.pn_chartImage.Dock = DockStyle.Fill;
			this.pn_chartImage.Location = new Point(0, 0);
			this.pn_chartImage.Name = "pn_chartImage";
			this.pn_chartImage.Size = new Size(440, 280);
			this.pn_chartImage.TabIndex = 9;
			base.AutoScaleDimensions = new SizeF(7f, 17f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Controls.Add(this.pn_chartImage);
			base.Controls.Add(this.panel8);
			this.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			base.Margin = new Padding(3, 4, 3, 4);
			base.Name = "MapRoiViewControl";
			base.Size = new Size(440, 305);
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel13.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040004C4 RID: 1220
		private MainForm m_mainForm;

		// Token: 0x040004C5 RID: 1221
		private MappingData m_mappingData;

		// Token: 0x040004C6 RID: 1222
		private List<MapRoiViewControl> m_listMapRoiViewControl;

		// Token: 0x040004C7 RID: 1223
		private List<MappingData.MapROI> m_listMapRoi;

		// Token: 0x040004C8 RID: 1224
		private LightningChartUltimate chart_image;

		// Token: 0x040004C9 RID: 1225
		private int m_iRoiNumber;

		// Token: 0x040004CA RID: 1226
		private IntensityPoint m_selectedIntensityPoint;

		// Token: 0x040004CB RID: 1227
		private int m_iSelectedPosX;

		// Token: 0x040004CC RID: 1228
		private int m_iSelectedPosY;

		// Token: 0x040004CD RID: 1229
		private int m_iSelectedPosZ;

		// Token: 0x040004CE RID: 1230
		private int m_iStackInterpFactor = 200;

		// Token: 0x040004CF RID: 1231
		private double m_dZScaleFactor = 0.15;

		// Token: 0x040004D0 RID: 1232
		private Point m_ptStart;

		// Token: 0x040004D1 RID: 1233
		private Point m_ptEnd;

		// Token: 0x040004D2 RID: 1234
		private Constants.MAPDATA_TARGET m_mapDataTarget;

		// Token: 0x040004D3 RID: 1235
		private MapRoiViewControl.IMAGE_UPDATE_TYPE m_imageUpdateType;

		// Token: 0x040004D4 RID: 1236
		private ToolTip m_toolTip;

		// Token: 0x040004D5 RID: 1237
		public IntensityPoint[][] m_intensityPoints;

		// Token: 0x040004D6 RID: 1238
		public List<SurfacePoint[][]> m_listSurfacePoints;

		// Token: 0x040004D7 RID: 1239
		private IContainer components;

		// Token: 0x040004D8 RID: 1240
		private Panel panel8;

		// Token: 0x040004D9 RID: 1241
		private MetroLabel lb_roiNumber;

		// Token: 0x040004DA RID: 1242
		private Panel panel1;

		// Token: 0x040004DB RID: 1243
		private Panel panel2;

		// Token: 0x040004DC RID: 1244
		private MetroRadioButton rbtn_3dView;

		// Token: 0x040004DD RID: 1245
		private MetroRadioButton rbtn_2dView;

		// Token: 0x040004DE RID: 1246
		private Panel panel3;

		// Token: 0x040004DF RID: 1247
		private Panel pn_chartImage;

		// Token: 0x040004E0 RID: 1248
		private Button btn_expandView;

		// Token: 0x040004E1 RID: 1249
		private Button btn_saveImageWithTargetData;

		// Token: 0x040004E2 RID: 1250
		private Button btn_copyToclipboard;

		// Token: 0x040004E3 RID: 1251
		private Button btn_saveImage;

		// Token: 0x040004E4 RID: 1252
		private Panel panel13;

		// Token: 0x040004E5 RID: 1253
		private Panel panel14;

		// Token: 0x040004E6 RID: 1254
		private Panel panel4;

		// Token: 0x040004E7 RID: 1255
		private MetroCheckBox ckb_stackView;

		// Token: 0x02000072 RID: 114
		private enum IMAGE_UPDATE_TYPE
		{
			// Token: 0x040007DE RID: 2014
			IMAGE,
			// Token: 0x040007DF RID: 2015
			CROSSHAIR
		}

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x06000626 RID: 1574
		private delegate void delUpdateROIImage();
	}
}
