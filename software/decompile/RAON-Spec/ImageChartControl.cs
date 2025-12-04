using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using Arction.WinForms.Charting;
using Arction.WinForms.Charting.Annotations;
using Arction.WinForms.Charting.Axes;
using Arction.WinForms.Charting.SeriesXY;
using RAON_Spec.Properties;

namespace RAON_Spec
{
	// Token: 0x02000009 RID: 9
	public class ImageChartControl : UserControl
	{
		// Token: 0x06000254 RID: 596 RVA: 0x00013D20 File Offset: 0x00011F20
		public ImageChartControl(string strPath)
		{
			this.InitializeComponent();
			this.CreateChartComponents();
			this.m_strPath = strPath;
			this.m_strFileName = string.Concat(new string[]
			{
				DateTime.Now.Hour.ToString(),
				"_",
				DateTime.Now.Minute.ToString(),
				"_",
				DateTime.Now.Second.ToString()
			});
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00013DB0 File Offset: 0x00011FB0
		private void CreateChartComponents()
		{
			RenderingSettings rendering = new RenderingSettings();
			rendering.AntiAliasLevel = 1U;
			rendering.DeviceType = RendererDeviceType.AutoPreferD9;
			rendering.WaitforVSync = false;
			Color backColor = Color.FromArgb(17, 17, 17);
			this.chart_spectrum = new LightningChartUltimate(rendering);
			this.chart_spectrum.BeginUpdate();
			this.chart_spectrum.Title.Visible = false;
			this.chart_spectrum.BackColor = backColor;
			this.chart_spectrum.Background.Color = backColor;
			this.chart_spectrum.Background.GradientColor = backColor;
			this.chart_spectrum.Parent = this.pn_spectrumChart;
			this.chart_spectrum.Dock = DockStyle.Fill;
			this.chart_spectrum.ViewXY.GraphBackground.Color = backColor;
			this.chart_spectrum.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_spectrum.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_spectrum.ViewXY.Margins = new Padding(70, 10, 30, 50);
			this.chart_spectrum.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_spectrum.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_spectrum.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_spectrum.ViewXY.XAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_spectrum.ViewXY.XAxes[0].Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_spectrum.ViewXY.XAxes[0].Title.MoveByMouse = false;
			this.chart_spectrum.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_spectrum.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_spectrum.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_spectrum.ViewXY.YAxes[0].Title.Text = "Counts";
			this.chart_spectrum.ViewXY.YAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_spectrum.ViewXY.YAxes[0].Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_spectrum.ViewXY.YAxes[0].Title.MoveByMouse = false;
			this.chart_spectrum.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_spectrum.ViewXY.LegendBoxes[0].Visible = false;
			this.chart_spectrum.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_spectrum.ViewXY.ZoomPanOptions.ViewFitYMarginPixels = 20;
			PointLineSeries series = new PointLineSeries(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
			series.Title.Text = "Spectrum";
			series.PointsVisible = false;
			series.MouseInteraction = false;
			series.LineStyle.Color = Color.RoyalBlue;
			series.LineStyle.Width = 1f;
			this.chart_spectrum.ViewXY.PointLineSeries.Add(series);
			this.chart_spectrum.EndUpdate();
			this.chart_opticalImage = new LightningChartUltimate(rendering);
			this.chart_opticalImage.BeginUpdate();
			this.chart_opticalImage.Title.Visible = false;
			this.chart_opticalImage.BackColor = backColor;
			this.chart_opticalImage.Background.Color = backColor;
			this.chart_opticalImage.Background.GradientColor = backColor;
			this.chart_opticalImage.Parent = this.pn_opticalImageChart;
			this.chart_opticalImage.Dock = DockStyle.Fill;
			this.chart_opticalImage.ViewXY.GraphBackground.Color = backColor;
			this.chart_opticalImage.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_opticalImage.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_opticalImage.ViewXY.Margins = new Padding(50, 10, 15, 30);
			this.chart_opticalImage.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_opticalImage.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_opticalImage.ViewXY.XAxes[0].Title.Visible = false;
			this.chart_opticalImage.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_opticalImage.ViewXY.XAxes.Add(new AxisX(this.chart_opticalImage.ViewXY));
			this.chart_opticalImage.ViewXY.XAxes[1].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.XAxes[1].MouseInteraction = true;
			this.chart_opticalImage.ViewXY.XAxes[1].ScrollMode = XAxisScrollMode.None;
			this.chart_opticalImage.ViewXY.XAxes[1].Title.Visible = false;
			this.chart_opticalImage.ViewXY.XAxes[1].ValueType = AxisValueType.Number;
			this.chart_opticalImage.ViewXY.XAxes[1].Visible = false;
			this.chart_opticalImage.ViewXY.XAxes[1].Units.Visible = false;
			this.chart_opticalImage.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_opticalImage.ViewXY.YAxes[0].Title.Visible = false;
			this.chart_opticalImage.ViewXY.YAxes[0].Units.Font = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.YAxes[0].Units.Text = "㎛";
			this.chart_opticalImage.ViewXY.YAxes[0].Units.Shadow.Style = TextShadowStyle.Off;
			this.chart_opticalImage.ViewXY.YAxes[0].Units.Visible = true;
			this.chart_opticalImage.ViewXY.YAxes[0].Units.HorizontalAlign = YAxisTitleAlignmentHorizontal.Left;
			this.chart_opticalImage.ViewXY.YAxes[0].Units.VerticalAlign = YAxisTitleAlignmentVertical.Center;
			this.chart_opticalImage.ViewXY.YAxes[0].Units.MouseInteraction = false;
			this.chart_opticalImage.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_opticalImage.ViewXY.YAxes.Add(new AxisY(this.chart_opticalImage.ViewXY));
			this.chart_opticalImage.ViewXY.YAxes[1].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.YAxes[1].MouseInteraction = true;
			this.chart_opticalImage.ViewXY.YAxes[1].Title.Visible = false;
			this.chart_opticalImage.ViewXY.YAxes[1].Units.Font = new Font("Segoe UI", 8.25f);
			this.chart_opticalImage.ViewXY.YAxes[1].Units.Text = "㎛";
			this.chart_opticalImage.ViewXY.YAxes[1].Units.Shadow.Style = TextShadowStyle.Off;
			this.chart_opticalImage.ViewXY.YAxes[1].Units.Visible = false;
			this.chart_opticalImage.ViewXY.YAxes[1].Units.HorizontalAlign = YAxisTitleAlignmentHorizontal.Left;
			this.chart_opticalImage.ViewXY.YAxes[1].Units.VerticalAlign = YAxisTitleAlignmentVertical.Center;
			this.chart_opticalImage.ViewXY.YAxes[1].Units.MouseInteraction = false;
			this.chart_opticalImage.ViewXY.YAxes[1].ValueType = AxisValueType.Number;
			this.chart_opticalImage.ViewXY.YAxes[1].Visible = false;
			this.chart_opticalImage.ViewXY.LegendBoxes[0].Visible = false;
			this.chart_opticalImage.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_opticalImage.ViewXY.ZoomPanOptions.LeftMouseButtonAction = MouseButtonAction.None;
			this.chart_opticalImage.ViewXY.ZoomPanOptions.RightMouseButtonAction = MouseButtonAction.None;
			this.chart_opticalImage.ViewXY.ZoomPanOptions.MiddleMouseButtonAction = MouseButtonAction.None;
			this.m_opticalImageAnnotation = new AnnotationXY(this.chart_opticalImage.ViewXY, this.chart_opticalImage.ViewXY.XAxes[0], this.chart_opticalImage.ViewXY.YAxes[0]);
			this.m_opticalImageAnnotation.Sizing = AnnotationXYSizing.AxisValuesBoundaries;
			this.m_opticalImageAnnotation.Fill.Style = RectFillStyle.Bitmap;
			this.m_opticalImageAnnotation.Fill.Bitmap.Layout = BitmapFillLayout.Stretch;
			this.m_opticalImageAnnotation.Fill.Color = Color.Transparent;
			this.m_opticalImageAnnotation.Fill.GradientFill = GradientFill.Solid;
			this.m_opticalImageAnnotation.Style = AnnotationStyle.Rectangle;
			this.m_opticalImageAnnotation.MouseInteraction = false;
			this.m_opticalImageAnnotation.Behind = true;
			this.m_opticalImageAnnotation.Shadow.Visible = false;
			this.m_opticalImageAnnotation.TextStyle.Visible = false;
			this.m_opticalImageAnnotation.BorderVisible = false;
			this.chart_opticalImage.ViewXY.Annotations.Add(this.m_opticalImageAnnotation);
			this.chart_opticalImage.EndUpdate();
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000148C8 File Offset: 0x00012AC8
		public new void Finalize()
		{
			this.m_spectrumData = null;
			this.m_bmp = null;
			this.m_sysParam = null;
			this.m_dYAxisData = null;
			this.chart_spectrum.Dispose();
			this.chart_opticalImage.Dispose();
			base.Dispose();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00014902 File Offset: 0x00012B02
		public void SetSavePath(string strPath)
		{
			this.m_strPath = strPath;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0001490B File Offset: 0x00012B0B
		public void SetImage(MainForm mainForm, SysParam sysParam, Bitmap bmp)
		{
			this.m_mainForm = mainForm;
			if (sysParam != null)
			{
				this.m_sysParam = (SysParam)sysParam.Clone();
			}
			if (bmp != null)
			{
				this.m_bmp = (Bitmap)bmp.Clone();
				this.UpdateImageChart();
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00014944 File Offset: 0x00012B44
		public void SetSpectrum(MainForm mainForm, SpectrumData spectrumData, double[] dYAxisData)
		{
			this.m_mainForm = mainForm;
			if (spectrumData != null)
			{
				this.m_spectrumData = (SpectrumData)spectrumData.Clone();
				this.m_spectrumData.m_analysisParam.m_bEnableBackSub = spectrumData.m_analysisParam.m_bEnableBackSub;
				this.m_dYAxisData = new double[dYAxisData.Length];
				Array.Copy(dYAxisData, this.m_dYAxisData, dYAxisData.Length);
				this.UpdateSpectrumChart();
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000149AC File Offset: 0x00012BAC
		private void UpdateImageChart()
		{
			if (this.chart_opticalImage.InvokeRequired)
			{
				ImageChartControl.delUpdateImageChart del = new ImageChartControl.delUpdateImageChart(this.UpdateImageChart);
				this.chart_opticalImage.Invoke(del);
				return;
			}
			this.chart_opticalImage.BeginUpdate();
			this.m_opticalImageAnnotation.AxisValuesBoundaries.SetValues((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2));
			this.chart_opticalImage.ViewXY.XAxes[0].SetRange((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2));
			this.chart_opticalImage.ViewXY.YAxes[0].SetRange((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2));
			this.chart_opticalImage.ViewXY.XAxes[1].SetRange(0.0, (double)this.m_bmp.Width);
			this.chart_opticalImage.ViewXY.YAxes[1].SetRange(0.0, (double)this.m_bmp.Height);
			this.m_opticalImageAnnotation.Fill.Bitmap.Image = this.m_bmp;
			this.chart_opticalImage.EndUpdate();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00014B7C File Offset: 0x00012D7C
		private void UpdateSpectrumChart()
		{
			if (this.chart_spectrum.InvokeRequired)
			{
				ImageChartControl.delUpdateSpectrumChart del = new ImageChartControl.delUpdateSpectrumChart(this.UpdateSpectrumChart);
				this.chart_spectrum.Invoke(del);
				return;
			}
			this.chart_spectrum.BeginUpdate();
			this.chart_spectrum.ViewXY.PointLineSeries[0].Clear();
			this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, this.m_dYAxisData, false);
			switch (this.m_spectrumData.m_xAxisUnit)
			{
			case Constants.XAXIS_UNIT.WAVELENGTH:
				this.chart_spectrum.ViewXY.XAxes[0].Title.Text = "Wavelength (nm)";
				break;
			case Constants.XAXIS_UNIT.RAMAN_SHIFT:
				this.chart_spectrum.ViewXY.XAxes[0].Title.Text = "Raman shift (cm-1)";
				break;
			case Constants.XAXIS_UNIT.ELECTRONVOLT:
				this.chart_spectrum.ViewXY.XAxes[0].Title.Text = "Electronvolt (eV)";
				break;
			case Constants.XAXIS_UNIT.INDEX:
				this.chart_spectrum.ViewXY.XAxes[0].Title.Text = "Index";
				break;
			}
			this.chart_spectrum.ViewXY.ZoomToFit();
			this.chart_spectrum.EndUpdate();
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00014CE1 File Offset: 0x00012EE1
		private void ckb_selection_CheckedChanged(object sender, EventArgs e)
		{
			this.m_bIsChecked = this.ckb_selection.Checked;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00014CF4 File Offset: 0x00012EF4
		private void btn_removeControl_Click(object sender, EventArgs e)
		{
			this.m_mainForm.RemoveImageChartControl(this);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00014D02 File Offset: 0x00012F02
		public void CheckSelection(bool bChecked)
		{
			this.ckb_selection.Checked = bChecked;
			this.m_bIsChecked = bChecked;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00014D18 File Offset: 0x00012F18
		public void SaveData(int iIdx, string strPrefix = null, string strUserComment = null)
		{
			DirectoryInfo info = new DirectoryInfo(this.m_strPath);
			if (!info.Exists)
			{
				info.Create();
			}
			string strFileName;
			if (iIdx == -1)
			{
				if (strPrefix != null)
				{
					strFileName = this.m_strPath + strPrefix + "_" + this.m_strFileName;
				}
				else
				{
					strFileName = this.m_strPath + this.m_strFileName;
				}
			}
			else if (strPrefix != null)
			{
				strFileName = this.m_strPath + strPrefix + "_" + iIdx.ToString();
			}
			else
			{
				strFileName = this.m_strPath + iIdx.ToString();
			}
			if (this.m_spectrumData != null)
			{
				this.m_spectrumData.SaveData(strFileName + ".rss", strUserComment);
			}
			if (this.m_bmp != null)
			{
				using (MemoryStream ms = new MemoryStream())
				{
					this.m_bmp.Save(ms, ImageFormat.Bmp);
					Image image = Image.FromStream(ms);
					image.Save(strFileName + ".bmp", ImageFormat.Bmp);
					image.Dispose();
				}
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00014E28 File Offset: 0x00013028
		public void SaveData(int iExportType, int iIndex, string strPrefix = null, bool bWithHeader = false, string strUserComment = null)
		{
			DirectoryInfo info = new DirectoryInfo(this.m_strPath);
			if (!info.Exists)
			{
				info.Create();
			}
			string strFileName;
			if (iIndex == -1)
			{
				if (strPrefix != null)
				{
					strFileName = this.m_strPath + strPrefix + "_" + this.m_strFileName;
				}
				else
				{
					strFileName = this.m_strPath + this.m_strFileName;
				}
			}
			else if (strPrefix != null)
			{
				strFileName = this.m_strPath + strPrefix + "_" + iIndex.ToString();
			}
			else
			{
				strFileName = this.m_strPath + iIndex.ToString();
			}
			if (this.m_spectrumData != null)
			{
				this.m_spectrumData.SaveData(strFileName + ".rss", strUserComment);
				if (iExportType == 0)
				{
					this.m_spectrumData.ExportData(strFileName + ".csv", bWithHeader);
				}
				else
				{
					this.m_spectrumData.ExportData(strFileName + ".txt", bWithHeader);
				}
			}
			if (this.m_bmp != null)
			{
				using (MemoryStream ms = new MemoryStream())
				{
					this.m_bmp.Save(ms, ImageFormat.Bmp);
					Image.FromStream(ms).Save(strFileName + ".bmp", ImageFormat.Bmp);
				}
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00014F68 File Offset: 0x00013168
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00014F88 File Offset: 0x00013188
		private void InitializeComponent()
		{
			this.tableLayoutPanel1 = new TableLayoutPanel();
			this.panel1 = new Panel();
			this.btn_removeControl = new Button();
			this.ckb_selection = new CheckBox();
			this.pn_opticalImageChart = new Panel();
			this.pn_spectrumChart = new Panel();
			this.tableLayoutPanel1.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.tableLayoutPanel1.BackColor = Color.FromArgb(17, 17, 17);
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30f));
			this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
			this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70f));
			this.tableLayoutPanel1.Controls.Add(this.pn_spectrumChart, 2, 0);
			this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.pn_opticalImageChart, 1, 0);
			this.tableLayoutPanel1.Dock = DockStyle.Fill;
			this.tableLayoutPanel1.ForeColor = Color.DarkGray;
			this.tableLayoutPanel1.Location = new Point(0, 0);
			this.tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new Size(940, 175);
			this.tableLayoutPanel1.TabIndex = 1;
			this.panel1.Controls.Add(this.btn_removeControl);
			this.panel1.Controls.Add(this.ckb_selection);
			this.panel1.Dock = DockStyle.Left;
			this.panel1.Location = new Point(3, 3);
			this.panel1.Name = "panel1";
			this.panel1.Size = new Size(24, 169);
			this.panel1.TabIndex = 109;
			this.btn_removeControl.BackgroundImageLayout = ImageLayout.Center;
			this.btn_removeControl.Dock = DockStyle.Top;
			this.btn_removeControl.FlatStyle = FlatStyle.Flat;
			this.btn_removeControl.ForeColor = Color.FromArgb(17, 17, 17);
			this.btn_removeControl.Image = Resources.close;
			this.btn_removeControl.Location = new Point(0, 57);
			this.btn_removeControl.Name = "btn_removeControl";
			this.btn_removeControl.Size = new Size(24, 19);
			this.btn_removeControl.TabIndex = 2;
			this.btn_removeControl.UseVisualStyleBackColor = true;
			this.btn_removeControl.Click += this.btn_removeControl_Click;
			this.ckb_selection.CheckAlign = ContentAlignment.MiddleCenter;
			this.ckb_selection.Dock = DockStyle.Top;
			this.ckb_selection.FlatStyle = FlatStyle.Popup;
			this.ckb_selection.ForeColor = Color.Black;
			this.ckb_selection.Location = new Point(0, 0);
			this.ckb_selection.Margin = new Padding(3, 4, 3, 4);
			this.ckb_selection.Name = "ckb_selection";
			this.ckb_selection.Size = new Size(24, 57);
			this.ckb_selection.TabIndex = 1;
			this.ckb_selection.UseVisualStyleBackColor = true;
			this.ckb_selection.CheckedChanged += this.ckb_selection_CheckedChanged;
			this.pn_opticalImageChart.Dock = DockStyle.Fill;
			this.pn_opticalImageChart.Location = new Point(33, 3);
			this.pn_opticalImageChart.Name = "pn_opticalImageChart";
			this.pn_opticalImageChart.Size = new Size(267, 169);
			this.pn_opticalImageChart.TabIndex = 110;
			this.pn_spectrumChart.Dock = DockStyle.Fill;
			this.pn_spectrumChart.Location = new Point(306, 3);
			this.pn_spectrumChart.Name = "pn_spectrumChart";
			this.pn_spectrumChart.Size = new Size(631, 169);
			this.pn_spectrumChart.TabIndex = 111;
			this.BackColor = Color.FromArgb(17, 17, 17);
			base.Controls.Add(this.tableLayoutPanel1);
			base.Name = "ImageChartControl";
			base.Size = new Size(940, 175);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400022A RID: 554
		private LightningChartUltimate chart_spectrum;

		// Token: 0x0400022B RID: 555
		private LightningChartUltimate chart_opticalImage;

		// Token: 0x0400022C RID: 556
		private MainForm m_mainForm;

		// Token: 0x0400022D RID: 557
		public SpectrumData m_spectrumData;

		// Token: 0x0400022E RID: 558
		public Bitmap m_bmp;

		// Token: 0x0400022F RID: 559
		private SysParam m_sysParam;

		// Token: 0x04000230 RID: 560
		private double[] m_dYAxisData;

		// Token: 0x04000231 RID: 561
		public bool m_bIsChecked;

		// Token: 0x04000232 RID: 562
		private string m_strPath;

		// Token: 0x04000233 RID: 563
		private string m_strFileName;

		// Token: 0x04000234 RID: 564
		private AnnotationXY m_opticalImageAnnotation;

		// Token: 0x04000235 RID: 565
		private IContainer components;

		// Token: 0x04000236 RID: 566
		private TableLayoutPanel tableLayoutPanel1;

		// Token: 0x04000237 RID: 567
		private Panel panel1;

		// Token: 0x04000238 RID: 568
		private Button btn_removeControl;

		// Token: 0x04000239 RID: 569
		private CheckBox ckb_selection;

		// Token: 0x0400023A RID: 570
		private Panel pn_spectrumChart;

		// Token: 0x0400023B RID: 571
		private Panel pn_opticalImageChart;

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x060005CB RID: 1483
		private delegate void delUpdateImageChart();

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x060005CF RID: 1487
		private delegate void delUpdateSpectrumChart();
	}
}
