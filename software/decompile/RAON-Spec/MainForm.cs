using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Arction.WinForms.Charting;
using Arction.WinForms.Charting.Annotations;
using Arction.WinForms.Charting.Axes;
using Arction.WinForms.Charting.EventMarkers;
using Arction.WinForms.Charting.Series3D;
using Arction.WinForms.Charting.SeriesXY;
using Arction.WinForms.Charting.Titles;
using Arction.WinForms.Charting.Views;
using Arction.WinForms.Charting.Views.View3D;
using Arction.WinForms.Charting.Views.ViewXY;
using Emgu.CV;
using Emgu.CV.Structure;
using MathNet.Numerics;
using MathNet.Numerics.LinearRegression;
using MetroFramework;
using MetroFramework.Controls;
using RAON_Spec.Properties;

namespace RAON_Spec
{
	// Token: 0x0200000C RID: 12
	public partial class MainForm : Form, IMessageFilter
	{
		// Token: 0x06000273 RID: 627
		[DllImport("user32.dll")]
		private static extern IntPtr WindowFromPoint(Point p);

		// Token: 0x06000274 RID: 628
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x06000275 RID: 629
		[DllImport("user32.dll")]
		private static extern bool GetCursorInfo(out MainForm.CURSORINFO pci);

		// Token: 0x06000276 RID: 630
		[DllImport("user32.dll")]
		private static extern bool DrawIcon(IntPtr hDC, int X, int Y, IntPtr hIcon);

		// Token: 0x06000277 RID: 631 RVA: 0x00015AA0 File Offset: 0x00013CA0
		public bool PreFilterMessage(ref Message m)
		{
			if (this.m_statusForm != null && !this.m_statusForm.IsDisposed)
			{
				switch (m.Msg)
				{
				case 513:
				case 514:
				case 515:
				case 516:
				case 517:
				case 518:
				case 522:
				case 526:
				{
					uint u = Convert.ToUInt32(m.Msg);
					MainForm.SendMessage(this.m_statusForm.Handle, u, m.WParam, m.LParam);
					return true;
				}
				}
				return false;
			}
			int msg = m.Msg;
			if (msg != 522 && msg != 526)
			{
				return false;
			}
			IntPtr hControlUnderMouse = MainForm.WindowFromPoint(new Point((int)m.LParam));
			if (hControlUnderMouse == m.HWnd)
			{
				return false;
			}
			uint u2 = Convert.ToUInt32(m.Msg);
			MainForm.SendMessage(hControlUnderMouse, u2, m.WParam, m.LParam);
			return true;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00015BA4 File Offset: 0x00013DA4
		public MainForm(LoadingForm loadingForm)
		{
			this.InitializeComponent();
			System.Windows.Forms.Control.CheckForIllegalCrossThreadCalls = false;
			Application.ThreadException += this.Application_ThreadException;
			Thread.GetDomain().UnhandledException += this.MainForm_UnhandledException;
			Application.AddMessageFilter(this);
			this.UpdateLog("Begin");
			try
			{
				this.m_loadingForm = loadingForm;
				this.ckb_saveAsRawData.Checked = Settings.Default.bIsSaveAsRawData;
				base.Location = new Point(Screen.PrimaryScreen.Bounds.X, Screen.PrimaryScreen.Bounds.Y);
				base.Size = Screen.PrimaryScreen.WorkingArea.Size;
				this.panel118.Height = (int)((double)this.tabControl_mainArea.Height * 0.458);
				this.panel91.Width = (int)((double)this.panel91.Height / 0.78251);
				if (Screen.AllScreens.Length == 1)
				{
					this.btn_changeScreen.Enabled = false;
				}
				this.m_loadingForm.SetStatus("Load system configuration...", 0, 14);
				this.m_sysParam = new SysParam(false);
				this.m_loadingForm.SetStatus("Done.", 1, 14);
				this.lb_snapshotPath.Text = this.m_sysParam.m_strSnapshotPath;
				this.m_spectrumData = new SpectrumData(this.m_sysParam);
				this.m_spectrumData.m_analysisParam = new SpectrumData.AnalysisParam();
				this.m_spectrumData.m_arithmeticParam = new SpectrumData.ArithmeticParam();
				this.m_spectrumData.m_analysisParam.m_backSubMethod = Constants.BACKSUB_METHOD.POLYFIT;
				this.m_spectrumData.m_analysisParam.m_smoothMethod = Constants.SMOOTH_METHOD.MOV_AVG;
				this.m_mappingData = new MappingData(this.m_sysParam);
				for (int i = 0; i < 3; i++)
				{
					this.m_mappingData.AddROI(0, 0, 0, true);
				}
				this.m_listMapRoiViewControl = new List<MapRoiViewControl>();
				this.mapRoiViewControl1 = new MapRoiViewControl(this.m_mappingData.m_listRois);
				this.mapRoiViewControl1.Dock = DockStyle.Left;
				this.mapRoiViewControl1.Width = this.pn_mapOpticalImageChart.Width + 65;
				this.mapRoiViewControl2 = new MapRoiViewControl(this.m_mappingData.m_listRois);
				this.mapRoiViewControl2.Dock = DockStyle.Left;
				this.mapRoiViewControl2.Width = this.pn_mapOpticalImageChart.Width + 65;
				this.mapRoiViewControl3 = new MapRoiViewControl(this.m_mappingData.m_listRois);
				this.mapRoiViewControl3.Dock = DockStyle.Left;
				this.mapRoiViewControl3.Width = this.pn_mapOpticalImageChart.Width + 65;
				this.m_listMapRoiViewControl.Add(this.mapRoiViewControl1);
				this.m_listMapRoiViewControl.Add(this.mapRoiViewControl2);
				this.m_listMapRoiViewControl.Add(this.mapRoiViewControl3);
				for (int j = 0; j < 3; j++)
				{
					this.m_listMapRoiViewControl[j].SetRoi(this, this.m_mappingData, ref this.m_listMapRoiViewControl, ref this.m_mappingData.m_listRois, j);
				}
				this.pn_roiList.Controls.RemoveAt(0);
				Panel pn3 = new Panel();
				pn3.BackColor = Color.FromArgb(17, 17, 17);
				pn3.Dock = DockStyle.Left;
				pn3.Width = 45;
				this.pn_roiList.Controls.Add(pn3);
				this.pn_roiList.Controls.Add(this.mapRoiViewControl3);
				Panel pn4 = new Panel();
				pn4.BackColor = Color.FromArgb(17, 17, 17);
				pn4.Dock = DockStyle.Left;
				pn4.Width = 45;
				this.pn_roiList.Controls.Add(pn4);
				this.pn_roiList.Controls.Add(this.mapRoiViewControl2);
				Panel pn5 = new Panel();
				pn5.BackColor = Color.FromArgb(17, 17, 17);
				pn5.Dock = DockStyle.Left;
				pn5.Width = 45;
				this.pn_roiList.Controls.Add(pn5);
				this.pn_roiList.Controls.Add(this.mapRoiViewControl1);
				this.pn_roiList.Controls.Add(this.pn_stackViewScale);
				this.metroTabControl2.Width = this.pn_mapOpticalImageChart.Width;
				this.CreateChartComponents();
				this.UpdateLog("Initialize device");
				this.m_loadingForm.SetStatus("Initialize spectroscopy ccd...", 2, 14);
				if (this.m_sysParam._systemType == SysParam.SYSTEM_TYPE.ORG)
				{
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl = new AndorEMCCDControl(this, this.m_sysParam._ccdType, this.m_sysParam);
							this.m_andorEMControl.Dock = DockStyle.Fill;
							this.tabPage_spectroCcdControl.Controls.Add(this.m_andorEMControl);
							if (this.m_andorEMControl.Initialize())
							{
								this.m_andorEMControl.UpdateParameter(false);
								this.m_andorEMControl.EnableControl(true);
								this.m_bIsInitializeSpectroCcd = true;
								this.m_spectrumData.m_dXAxisData = new double[this.m_sysParam.m_andorEM.m_iXPixels];
								this.m_spectrumData.m_dYAxisData = new double[this.m_sysParam.m_andorEM.m_iXPixels];
								for (int k = 0; k < this.m_sysParam.m_andorEM.m_iXPixels; k++)
								{
									this.m_spectrumData.m_dXAxisData[k] = (double)k;
								}
								this.m_spectrumData.m_iXPixels = this.m_sysParam.m_andorEM.m_iXPixels;
								this.m_spectrumData.m_iYPixels = this.m_sysParam.m_andorEM.m_iYPixels;
								this.chart_spectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorEM.m_iXPixels / 2);
								this.chart_spectrum.ViewXY.Bands[0].MinLimit = 0.0;
								this.chart_spectrum.ViewXY.Bands[0].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
								this.chart_spectrum.ViewXY.Bands[0].ValueBegin = 0.0;
								this.chart_spectrum.ViewXY.Bands[0].ValueEnd = 49.0;
								this.m_mappingData.m_spectrumData = (SpectrumData)this.m_spectrumData.Clone();
								this.chart_mapSingleSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_mapAccumSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorEM.m_iXPixels / 2);
								for (int l = 0; l < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; l++)
								{
									this.chart_mapAccumSpectrum.ViewXY.Bands[l].MinLimit = 0.0;
									this.chart_mapAccumSpectrum.ViewXY.Bands[l].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
									this.chart_mapAccumSpectrum.ViewXY.Bands[l].ValueBegin = 0.0;
									this.chart_mapAccumSpectrum.ViewXY.Bands[l].ValueEnd = 49.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[l].MinLimit = 0.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[l].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
									this.chart_mapSingleSpectrum.ViewXY.Bands[l].ValueBegin = 0.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[l].ValueEnd = 49.0;
								}
								this.timer_ccdTempCheck.Enabled = true;
								this.m_loadingForm.SetStatus("Spectroscopy ccd initialized.", 3, 14);
								this.UpdateLog("Spectroscopy ccd initialized.");
							}
							else
							{
								this.m_andorEMControl.EnableControl(false);
								this.m_bIsInitializeSpectroCcd = false;
								this.timer_ccdTempCheck.Enabled = false;
								this.pn_spectrumAcquisition.Enabled = false;
								this.m_loadingForm.SetStatus("Spectroscopy ccd initialization failed.", 3, 14);
								this.UpdateLog("Spectroscopy ccd initialization failed.");
							}
						}
					}
					else
					{
						this.m_andorIdusControl = new AndorCCDControl(this, this.m_sysParam._ccdType, this.m_sysParam);
						this.m_andorIdusControl.Dock = DockStyle.Fill;
						this.tabPage_spectroCcdControl.Controls.Add(this.m_andorIdusControl);
						if (this.m_andorIdusControl.Initialize())
						{
							this.m_andorIdusControl.UpdateParameter(false);
							this.m_andorIdusControl.EnableControl(true);
							this.m_bIsInitializeSpectroCcd = true;
							this.m_spectrumData.m_dXAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
							this.m_spectrumData.m_dYAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
							for (int m = 0; m < this.m_sysParam.m_andorIdus.m_iXPixels; m++)
							{
								this.m_spectrumData.m_dXAxisData[m] = (double)m;
							}
							this.m_spectrumData.m_iXPixels = this.m_sysParam.m_andorIdus.m_iXPixels;
							this.m_spectrumData.m_iYPixels = this.m_sysParam.m_andorIdus.m_iYPixels;
							this.chart_spectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
							this.chart_spectrum.ViewXY.Bands[0].MinLimit = 0.0;
							this.chart_spectrum.ViewXY.Bands[0].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
							this.chart_spectrum.ViewXY.Bands[0].ValueBegin = 0.0;
							this.chart_spectrum.ViewXY.Bands[0].ValueEnd = 49.0;
							this.m_mappingData.m_spectrumData = (SpectrumData)this.m_spectrumData.Clone();
							this.chart_mapSingleSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_mapAccumSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
							for (int n = 0; n < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; n++)
							{
								this.chart_mapAccumSpectrum.ViewXY.Bands[n].MinLimit = 0.0;
								this.chart_mapAccumSpectrum.ViewXY.Bands[n].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
								this.chart_mapAccumSpectrum.ViewXY.Bands[n].ValueBegin = 0.0;
								this.chart_mapAccumSpectrum.ViewXY.Bands[n].ValueEnd = 49.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[n].MinLimit = 0.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[n].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
								this.chart_mapSingleSpectrum.ViewXY.Bands[n].ValueBegin = 0.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[n].ValueEnd = 49.0;
							}
							this.timer_ccdTempCheck.Enabled = true;
							this.m_loadingForm.SetStatus("Spectroscopy ccd initialized.", 3, 14);
							this.UpdateLog("Spectroscopy ccd initialized.");
						}
						else
						{
							this.m_andorIdusControl.EnableControl(false);
							this.m_bIsInitializeSpectroCcd = false;
							this.timer_ccdTempCheck.Enabled = false;
							this.pn_spectrumAcquisition.Enabled = false;
							this.m_loadingForm.SetStatus("Spectroscopy ccd initialization failed.", 3, 14);
							this.UpdateLog("Spectroscopy ccd initialization failed.");
						}
					}
				}
				this.m_loadingForm.SetStatus("Initialize imaging ccd...", 4, 14);
				switch (this.m_sysParam._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					this.m_mightexCcdControl = new MightexCCDControl(this, this.m_sysParam);
					this.m_mightexCcdControl.Dock = DockStyle.Fill;
					this.tabPage_imageCcdControl.Controls.Add(this.m_mightexCcdControl);
					if (this.m_mightexCcdControl.InitDevice() != 0)
					{
						this.m_mightexCcdControl.SetCameraWorkMode(SysParam.Mightex.CAM_WORKMODE.VIDEO);
						this.m_mightexCcdControl.AddCameraToWorkingSet(1);
						this.m_mightexCcdControl.StartCameraEngine(base.Handle);
						this.m_mightexCcdControl.SetParameter();
						Thread.Sleep(200);
						this.m_mightexCcdControl.EnableControl(true);
						this.m_bIsInitializeImageCcd = true;
						this.m_loadingForm.SetStatus("Imaging ccd initialized.", 5, 14);
						this.UpdateLog("Imaging ccd initialized.");
					}
					else
					{
						this.m_mightexCcdControl.EnableControl(false);
						this.m_bIsInitializeImageCcd = false;
						this.pn_opticalImageAcquisition.Enabled = false;
						this.m_loadingForm.SetStatus("Imaging ccd initialization failed.", 5, 14);
						this.UpdateLog("Imaging ccd initialization failed.");
					}
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					this.m_pointGreyCcdControl = new PointGreyCCDControl(this, this.m_sysParam);
					this.m_pointGreyCcdControl.Dock = DockStyle.Fill;
					this.tabPage_imageCcdControl.Controls.Add(this.m_pointGreyCcdControl);
					if (this.m_pointGreyCcdControl.Initialize())
					{
						this.m_bIsInitializeImageCcd = true;
						this.m_loadingForm.SetStatus("Imaging ccd initialized.", 5, 14);
						this.UpdateLog("Imaging ccd initialized.");
					}
					else
					{
						this.m_pointGreyCcdControl.EnableControl(false);
						this.m_bIsInitializeImageCcd = false;
						this.pn_opticalImageAcquisition.Enabled = false;
						this.m_loadingForm.SetStatus("Imaging ccd initialization failed.", 5, 14);
						this.UpdateLog("Imaging ccd initialization failed.");
					}
					this.m_sysParam.m_pointGrey = this.m_pointGreyCcdControl.GetSysParam();
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					this.m_touptekCcdControl = new ToupTekCCDControl(this, this.m_sysParam);
					this.m_touptekCcdControl.Dock = DockStyle.Fill;
					this.tabPage_imageCcdControl.Controls.Add(this.m_touptekCcdControl);
					if (this.m_touptekCcdControl.InitDevice())
					{
						this.m_touptekCcdControl.SetParameter();
						Thread.Sleep(200);
						this.m_bIsInitializeImageCcd = true;
						this.m_loadingForm.SetStatus("Imaging ccd initialized.", 5, 14);
						this.UpdateLog("Imaging ccd initialized.");
					}
					else
					{
						this.m_bIsInitializeImageCcd = false;
						this.pn_opticalImageAcquisition.Enabled = false;
						this.m_loadingForm.SetStatus("Imaging ccd initialization failed.", 5, 14);
						this.UpdateLog("Imaging ccd initialization failed.");
					}
					break;
				}
				this.m_loadingForm.SetStatus("Initizlize motor...", 6, 14);
				this.m_motorControl = new MotorControl(this, this.m_sysParam);
				this.m_threadInitializeMotor = new Thread(new ThreadStart(this.InitializeMotor));
				if (this.m_sysParam._systemType == SysParam.SYSTEM_TYPE.ORG)
				{
					this.m_threadInitializeMotor.Start();
				}
				this.m_loadingForm.SetStatus("Initialize stage...", 7, 14);
				this.m_stageControl = new StageControl(this, this.m_sysParam);
				this.m_threadInitializeStage = new Thread(new ThreadStart(this.InitializeStage));
				this.m_threadInitializeStage.Start();
				while (this.m_threadInitializeMotor.IsAlive)
				{
					Constants.Delay(1);
				}
				int iNDFilterMode;
				if (this.m_bIsInitializeMotor)
				{
					this.cbx_pinHole.Items.Clear();
					for (int i2 = 0; i2 < this.m_sysParam.m_motor.m_motorInfos[2].m_iPosTable.Length; i2++)
					{
						this.cbx_pinHole.Items.Add(this.m_sysParam.m_motor.m_motorInfos[2].m_iPosTable[i2]);
					}
					this.cbx_pinHole.SelectedIndexChanged -= this.cbx_pinHole_SelectedIndexChanged;
					this.cbx_pinHole.SelectedIndex = 7;
					this.cbx_pinHole.SelectedIndexChanged += this.cbx_pinHole_SelectedIndexChanged;
					iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
					if (iNDFilterMode != 0)
					{
						if (iNDFilterMode == 1)
						{
							this.cbx_ndFilter.Visible = false;
							this.cbx_ndFilter.Location = new Point(1405, 2);
							this.numUpDown_ndFilter.Visible = true;
							this.numUpDown_ndFilter.Location = new Point(850, 2);
							this.m_dNDFilterValues = new double[this.m_sysParam.m_motor.m_strNDFilterKeys.Length - 1];
							for (int i3 = 1; i3 < this.m_sysParam.m_motor.m_strNDFilterKeys.Length; i3++)
							{
								this.m_dNDFilterValues[i3 - 1] = double.Parse(this.m_sysParam.m_motor.m_strNDFilterKeys[i3]);
							}
							this.numUpDown_ndFilter.ValueChanged -= this.numUpDown_ndFilter_ValueChanged;
							this.numUpDown_ndFilter.Minimum = (decimal)this.m_dNDFilterValues[0];
							this.numUpDown_ndFilter.Maximum = (decimal)this.m_dNDFilterValues[this.m_dNDFilterValues.Length - 1];
							this.numUpDown_ndFilter.Value = (decimal)this.m_dNDFilterValues[0];
							this.numUpDown_ndFilter.ValueChanged += this.numUpDown_ndFilter_ValueChanged;
						}
					}
					else
					{
						this.numUpDown_ndFilter.Visible = false;
						this.numUpDown_ndFilter.Location = new Point(1405, 2);
						this.cbx_ndFilter.Visible = true;
						this.cbx_ndFilter.Location = new Point(850, 2);
						this.cbx_ndFilter.Items.Clear();
						for (int i4 = 1; i4 < this.m_sysParam.m_motor.m_strNDFilterKeys.Length; i4++)
						{
							this.cbx_ndFilter.Items.Add(this.m_sysParam.m_motor.m_strNDFilterKeys[i4]);
						}
						this.cbx_ndFilter.SelectedIndexChanged -= this.cbx_ndFilter_SelectedIndexChanged;
						this.cbx_ndFilter.SelectedIndex = 0;
						this.cbx_ndFilter.SelectedIndexChanged += this.cbx_ndFilter_SelectedIndexChanged;
					}
					this.cbx_laserFilter.Items.Clear();
					for (int i5 = 0; i5 < this.m_sysParam.m_motor.m_strLaserFilterKeys.Length - 1; i5++)
					{
						this.cbx_laserFilter.Items.Add(this.m_sysParam.m_motor.m_strLaserFilterKeys[i5]);
					}
					if (this.m_sysParam.m_calibration.m_iDefaultRayleigh == -1)
					{
						this.cbx_laserFilter.SelectedIndex = this.m_sysParam.m_calibration.m_iSelectedRayleigh;
					}
					else
					{
						this.m_sysParam.m_calibration.m_iSelectedRayleigh = this.m_sysParam.m_calibration.m_iDefaultRayleigh - 1;
						this.cbx_laserFilter.SelectedIndex = this.m_sysParam.m_calibration.m_iSelectedRayleigh;
						this.m_sysParam.m_calibration.m_dCurrentRayleigh = this.m_sysParam.m_calibration.m_dRayleighWavelength[this.m_sysParam.m_calibration.m_iSelectedRayleigh];
					}
					this.tbx_laserRayleigh.Text = this.m_sysParam.m_calibration.m_dRayleighWavelength[this.m_sysParam.m_calibration.m_iSelectedRayleigh].ToString();
					this.cbx_beamSplitter.SelectedIndex = 0;
					this.cbx_pinHole.Enabled = true;
					this.cbx_ndFilter.Enabled = true;
					this.numUpDown_ndFilter.Enabled = true;
					this.cbx_laserFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					this.m_loadingForm.SetStatus("Motor initialized.", 8, 14);
					this.UpdateLog("Motor initialized.");
				}
				else
				{
					this.cbx_pinHole.Enabled = false;
					this.numUpDown_ndFilter.Enabled = false;
					this.cbx_beamSplitter.Enabled = false;
					this.m_loadingForm.SetStatus("Motor initialization failed.", 8, 14);
					this.UpdateLog("Motor initialization failed.");
				}
				iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
				if (iNDFilterMode != 0)
				{
					if (iNDFilterMode == 1)
					{
						this.cbx_ndFilter.Visible = false;
						this.cbx_ndFilter.Location = new Point(1405, 2);
						this.numUpDown_ndFilter.Visible = true;
						this.numUpDown_ndFilter.Location = new Point(850, 2);
					}
				}
				else
				{
					this.numUpDown_ndFilter.Visible = false;
					this.numUpDown_ndFilter.Location = new Point(1405, 2);
					this.cbx_ndFilter.Visible = true;
					this.cbx_ndFilter.Location = new Point(850, 2);
				}
				while (this.m_threadInitializeStage.IsAlive)
				{
					Constants.Delay(1);
				}
				if (this.m_bIsInitializeStage)
				{
					this.tabPage_lensCalibration.Enabled = true;
					this.timer_stagePosCheck.Enabled = true;
					this.m_loadingForm.SetStatus("Stage initialized.", 9, 14);
					this.UpdateLog("Stage initialized.");
				}
				else
				{
					this.tabPage_lensCalibration.Enabled = true;
					this.tabPage_stageControl.Enabled = false;
					this.m_loadingForm.SetStatus("Stage initialization failed.", 9, 14);
					this.UpdateLog("Stage initialization failed.");
				}
				this.ckb_stageInitAtProgramStartup.CheckedChanged -= this.ckb_stageInitAtProgramStartup_CheckedChanged;
				this.ckb_stageInitAtProgramStartup.Checked = this.m_sysParam.m_stage.m_bIsInitializeStartup;
				this.ckb_stageInitAtProgramStartup.CheckedChanged += this.ckb_stageInitAtProgramStartup_CheckedChanged;
				this.cbx_stageAbsPosList.Items.Clear();
				for (int i6 = 0; i6 < this.m_sysParam.m_stage.m_listStageAbsPos.Count; i6++)
				{
					this.cbx_stageAbsPosList.Items.Add("Pos " + (i6 + 1).ToString());
				}
				this.cbx_stageAbsPosList.SelectedIndex = 0;
				this.tbx_stageXUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[0][0].ToString();
				this.tbx_stageYUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[0][1].ToString();
				this.tbx_stageZUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[0][2].ToString();
				if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeStage)
				{
					this.tabPage_mapping.Enabled = false;
				}
				this.m_loadingForm.SetStatus("Initialize interface...", 10, 14);
				this.tabControl_menuList.TabPages[0] = this.tabPage_fileMenu;
				this.tabControl_menuList.TabPages[1] = this.tabPage_spectroCcdControl;
				this.tabControl_menuList.TabPages[2] = this.tabPage_imageCcdControl;
				this.tabControl_menuList.TabPages[3] = this.tabPage_spectrographSetup;
				this.tabControl_menuList.TabPages[4] = this.tabPage_mapping;
				this.tabControl_menuList.SelectedIndex = 0;
				this.tabControl_mainArea.SelectedIndex = 0;
				this.tabControl_stageLensControl.TabPages[0] = this.tabPage_stageControl;
				this.tabControl_stageLensControl.TabPages[1] = this.tabPage_lensCalibration;
				this.tabControl_stageLensControl.SelectedIndex = 0;
				this.chart_spectrum.ViewXY.Annotations[0].Visible = false;
				this.tabControl_chartArea.SelectedIndex = 0;
				if (this.m_sysParam.m_bEnableEngineerSetup)
				{
					this.lb_lamp.Visible = true;
					this.toggle_ledOn.Visible = true;
					this.btn_reAlignment.Visible = true;
				}
				else
				{
					this.lb_lamp.Visible = false;
					this.toggle_ledOn.Visible = false;
					this.btn_reAlignment.Visible = false;
				}
				this.m_toolTip = new ToolTip();
				this.m_toolTip.InitialDelay = 100;
				this.m_toolTip.ReshowDelay = 500;
				this.m_toolTip.ShowAlways = true;
				this.m_toolTip.ShowAlways = false;
				this.m_toolTip.SetToolTip(this.btn_chartSaveImage, "Save chart to image");
				this.m_toolTip.SetToolTip(this.btn_imageChartSaveImage, "Save chart to image");
				this.m_toolTip.SetToolTip(this.btn_3dChartSaveImage, "Save chart to image");
				this.m_toolTip.SetToolTip(this.btn_mergedImageSave, "Save image");
				this.m_toolTip.SetToolTip(this.btn_mergedImageCopyToClipboard, "Copy to clipboard");
				this.m_toolTip.SetToolTip(this.btn_mergedImageSaveTargetData, "Save image (with arithmetic data)");
				this.m_toolTip.SetToolTip(this.btn_mapAccumChartSaveImage, "Save chart to image");
				this.m_toolTip.SetToolTip(this.btn_mapSingleChartSaveImage, "Save chart to image");
				this.m_toolTip.SetToolTip(this.btn_mapSaveSingleSpectrum, "Save single spectrum");
				this.m_toolTip.SetToolTip(this.btn_opticalImageSaveImage, "Save image");
				this.m_toolTip.SetToolTip(this.btn_opticalImageCopyToClipboard, "Copy to clipboard");
				this.chart_mapSingleSpectrum.Title.Visible = false;
				this.chart_mapAccumSpectrum.Title.Visible = false;
				this.m_selectedIntensityPoint = new IntensityPoint(0.0, 0.0, 0.0, default(Color));
				this.cbx_mapDataTarget.SelectedIndexChanged -= this.cbx_mapDataTarget_SelectedIndexChanged;
				this.cbx_mapDataTarget.SelectedIndex = 0;
				this.cbx_mapDataTarget.SelectedIndexChanged += this.cbx_mapDataTarget_SelectedIndexChanged;
				this.m_iSelectedPosX = 0;
				this.m_iSelectedPosY = 0;
				this.cbx_arithmeticRoi1.SelectedIndexChanged -= this.cbx_arithmeticRoi1_SelectedIndexChanged;
				this.cbx_arithmeticRoi1.SelectedIndex = 0;
				this.cbx_arithmeticRoi1.SelectedIndexChanged += this.cbx_arithmeticRoi1_SelectedIndexChanged;
				this.cbx_arithmeticRoi2.SelectedIndexChanged -= this.cbx_arithmeticRoi2_SelectedIndexChanged;
				this.cbx_arithmeticRoi2.SelectedIndex = 0;
				this.cbx_arithmeticRoi2.SelectedIndexChanged += this.cbx_arithmeticRoi2_SelectedIndexChanged;
				this.cbx_arithmeticOperator.SelectedIndexChanged -= this.cbx_arithmeticOperator_SelectedIndexChanged;
				this.cbx_arithmeticOperator.SelectedIndex = 0;
				this.cbx_arithmeticOperator.SelectedIndexChanged += this.cbx_arithmeticOperator_SelectedIndexChanged;
				this.cbx_roiList.SelectedIndexChanged -= this.cbx_roiList_SelectedIndexChanged;
				this.cbx_roiList.SelectedIndex = 0;
				this.cbx_roiList.SelectedIndexChanged += this.cbx_roiList_SelectedIndexChanged;
				for (int i7 = 0; i7 < this.m_sysParam.m_lens.m_lensInfos.Length; i7++)
				{
					this.cbx_lensList.Items.Add(this.m_sysParam.m_lens.m_lensInfos[i7].m_strLensName);
					this.cbx_currentLens.Items.Add(this.m_sysParam.m_lens.m_lensInfos[i7].m_strLensName);
				}
				this.cbx_lensList.SelectedIndexChanged -= this.cbx_lensList_SelectedIndexChanged;
				this.cbx_lensList.SelectedIndex = this.m_sysParam.m_lens.m_iSelectedLens;
				this.cbx_lensList.SelectedIndexChanged += this.cbx_lensList_SelectedIndexChanged;
				this.cbx_currentLens.SelectedIndexChanged -= this.cbx_currentLens_SelectedIndexChanged;
				this.cbx_currentLens.SelectedIndex = this.m_sysParam.m_lens.m_iSelectedLens;
				this.cbx_currentLens.SelectedIndexChanged += this.cbx_currentLens_SelectedIndexChanged;
				this.tbx_selectedLensWidth.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth.ToString();
				this.tbx_selectedLensHeight.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight.ToString();
				this.tbx_selectedLensStartX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX.ToString();
				this.tbx_selectedLensStartY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY.ToString();
				this.tbx_selectedLensOffsetX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetX.ToString();
				this.tbx_selectedLensOffsetY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetY.ToString();
				this.tbx_newLensWidth.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth.ToString();
				this.tbx_newLensHeight.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight.ToString();
				this.tbx_newLensStartX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX.ToString();
				this.tbx_newLensStartY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY.ToString();
				this.tbx_newLensOffsetX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetX.ToString();
				this.tbx_newLensOffsetY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetY.ToString();
				for (int i8 = 0; i8 < this.m_sysParam.m_calibration.m_grating.Length; i8++)
				{
					this.cbx_currentGrating.Items.Add(this.m_sysParam.m_calibration.m_grating[i8].m_strName);
				}
				this.cbx_currentGrating.SelectedIndex = this.m_sysParam.m_calibration.m_iSelectedGrating;
				this.cbx_xCalibrationUnit.SelectedIndexChanged -= this.cbx_xCalibrationUnit_SelectedIndexChanged;
				this.cbx_xCalibrationUnit.SelectedIndex = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iUnit;
				this.cbx_xCalibrationUnit.SelectedIndexChanged += this.cbx_xCalibrationUnit_SelectedIndexChanged;
				this.m_iPrevCalUnitIdx = this.cbx_xCalibrationUnit.SelectedIndex;
				this.tbx_xCalibrationCenter.Text = Math.Round(this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iUnit], 2).ToString();
				this.tbx_xCalibrationOffset.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dOffset.ToString();
				if (this.m_bIsInitializeSpectroCcd && this.m_bIsInitializeImageCcd && this.m_bIsInitializeStage)
				{
					this.tile_mapStart.Enabled = true;
					this.pn_mappingAreaSetting.Enabled = true;
					this.pn_mappingDataSetting.Enabled = true;
					this.pn_mappingRoiColorSetting.Enabled = true;
				}
				else
				{
					this.tile_mapStart.Enabled = false;
					this.pn_mappingAreaSetting.Enabled = false;
					this.pn_mappingDataSetting.Enabled = false;
					this.pn_mappingRoiColorSetting.Enabled = false;
				}
				this.tbx_scanningStart.Enabled = true;
				this.tbx_scanningEnd.Enabled = true;
				this.tbx_scanningStep.Enabled = false;
				this.tbx_scanningZStep.Enabled = false;
				this.tbx_scanningCount.Enabled = false;
				SysParam.SYSTEM_TYPE systemType = this.m_sysParam._systemType;
				if (systemType != SysParam.SYSTEM_TYPE.ORG)
				{
					if (systemType == SysParam.SYSTEM_TYPE.CFG)
					{
						if (this.m_sysParam._systemType == SysParam.SYSTEM_TYPE.CFG && !new Authorize().Identify())
						{
							MessageBox.Show("Invalid system.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.UpdateLog("End");
							this.btn_exit_Click(null, null);
							Process.GetCurrentProcess().Kill();
						}
						this.tile_loadConfig.Visible = true;
						this.tile_disconnectCCD.Visible = true;
						this.pn_xCalibration.Enabled = false;
					}
				}
				else
				{
					if (this.m_sysParam.m_stage.m_type == SysParam.Stage.STAGE_TYPE.NONE)
					{
						if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeImageCcd || !this.m_bIsInitializeMotor)
						{
							MessageBox.Show("System initialization failed. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.btn_exit_Click(null, null);
							Process.GetCurrentProcess().Kill();
						}
					}
					else if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeImageCcd || !this.m_bIsInitializeMotor || !this.m_bIsInitializeStage)
					{
						MessageBox.Show("System initialization failed. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						this.UpdateLog("End");
						this.btn_exit_Click(null, null);
						Process.GetCurrentProcess().Kill();
					}
					this.tile_loadConfig.Visible = false;
					this.tile_disconnectCCD.Visible = false;
				}
				this.m_loadingForm.SetStatus("Initialize interface...", 11, 14);
				SysParam.Calibration.CALIBRATION_TYPE type = this.m_sysParam.m_calibration.m_type;
				if (type > SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
				{
					if (type == SysParam.Calibration.CALIBRATION_TYPE.MANUAL)
					{
						this.m_loadingForm.SetStatus("Manual calibration...", 12, 14);
						this.UpdateLog("Manual calibration");
						for (int i9 = 0; i9 < 100; i9++)
						{
							this.grid_calibrationValues.Rows.Add();
							this.grid_calibrationValues[0, i9].Value = i9 + 1;
						}
						for (int i10 = 0; i10 < this.m_sysParam.m_calibration.m_dPixel.Length; i10++)
						{
							this.grid_calibrationValues[1, i10].Value = this.m_sysParam.m_calibration.m_dPixel[i10];
							this.grid_calibrationValues[2, i10].Value = this.m_sysParam.m_calibration.m_dWavelength[i10];
						}
						this.pn_xCalibration.Enabled = false;
						this.pn_scanning.Enabled = false;
						this.pn_manualCalibration.Enabled = true;
						int[] iXPixels = new int[this.m_spectrumData.m_iXPixels];
						double[] dXAxisData = new double[this.m_spectrumData.m_iXPixels];
						for (int i11 = 0; i11 < iXPixels.Length; i11++)
						{
							iXPixels[i11] = i11;
						}
						double[] dCoeff = Fit.Polynomial(this.m_sysParam.m_calibration.m_dPixel, this.m_sysParam.m_calibration.m_dWavelength, this.m_sysParam.m_calibration.m_iPolynomialOrder, DirectRegressionMethod.QR);
						for (int i12 = 0; i12 < this.m_spectrumData.m_iXPixels; i12++)
						{
							double dY = 0.0;
							int iSqr = this.m_sysParam.m_calibration.m_iPolynomialOrder;
							for (int j2 = 0; j2 <= this.m_sysParam.m_calibration.m_iPolynomialOrder; j2++)
							{
								dY += dCoeff[this.m_sysParam.m_calibration.m_iPolynomialOrder - j2] * Math.Pow((double)iXPixels[i12], (double)iSqr);
								iSqr--;
							}
							dXAxisData[i12] = Math.Round(dY, 2);
						}
						this.m_spectrumData.m_sysParam.m_calibration.m_unit = this.m_sysParam.m_calibration.m_unit;
						this.m_mappingData.m_sysParam.m_calibration.m_unit = this.m_sysParam.m_calibration.m_unit;
						this.cbx_manualCalibrationUnit.SelectedIndex = (int)this.m_sysParam.m_calibration.m_unit;
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						this.toolStripComboBox_xAxisUnit.SelectedIndex = (int)this.m_spectrumData.m_sysParam.m_calibration.m_unit;
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						this.m_spectrumData.SetSysParam(this.m_sysParam);
						this.m_spectrumData.SetXAxisData(dXAxisData);
						this.m_dMapXAxisData = new double[dXAxisData.Length];
						Array.Copy(dXAxisData, this.m_dMapXAxisData, this.m_dMapXAxisData.Length);
						this.m_loadingForm.SetStatus("Manual calibration...", 13, 14);
						this.UpdateLog("Done manual calibration.");
					}
				}
				else
				{
					this.m_loadingForm.SetStatus("Auto calibration...", 12, 14);
					this.UpdateLog("Auto calibration");
					if (this.m_bIsInitializeSpectroCcd && this.m_bIsInitializeMotor)
					{
						SysParam.Calibration.CALIBRATION_TYPE type2 = this.m_sysParam.m_calibration.m_type;
						if (type2 != SysParam.Calibration.CALIBRATION_TYPE.AUTO_RESET)
						{
							if (type2 == SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
							{
								SysParam.AndorIdus _idusParam = null;
								SysParam.AndorEM _emParam = null;
								SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
								if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
								{
									if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
									{
										_emParam = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
									}
								}
								else
								{
									_idusParam = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
								}
								this.m_motorControl.LedOnOff(true);
								if (this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove < 1100.0)
								{
									if (!this.ResetXCalibration())
									{
										MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
										this.UpdateLog("End");
										Process.GetCurrentProcess().Kill();
									}
								}
								else if (!this.AutoXCalibration())
								{
									MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
									this.UpdateLog("End");
									Process.GetCurrentProcess().Kill();
								}
								this.m_motorControl.LedOnOff(false);
								this.m_motorControl.MoveLaserFilter(this.cbx_laserFilter.SelectedIndex);
								ccdType = this.m_sysParam._ccdType;
								if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
								{
									if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
									{
										this.m_sysParam.m_andorEM = (SysParam.AndorEM)_emParam.Clone();
										this.m_andorEMControl.SetSysParam(this.m_sysParam);
										this.m_andorEMControl.UpdateParameter(false);
										this.m_andorEMControl.SetupSpectorscopyCCD(false);
									}
								}
								else
								{
									this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_idusParam.Clone();
									this.m_andorIdusControl.SetSysParam(this.m_sysParam);
									this.m_andorIdusControl.UpdateParameter(false);
									this.m_andorIdusControl.SetupSpectorscopyCCD(false);
								}
							}
						}
						else
						{
							this.m_motorControl.LedOnOff(true);
							if (!this.ResetXCalibration())
							{
								MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								this.UpdateLog("End");
								Process.GetCurrentProcess().Kill();
							}
							this.m_motorControl.LedOnOff(false);
						}
						this.XCalibration();
						this.cbx_xCalibrationUnit_SelectedIndexChanged(null, null);
						this.m_loadingForm.SetStatus("Auto calibration...", 13, 14);
						this.UpdateLog("Done auto calibration.");
					}
					else
					{
						this.m_loadingForm.SetStatus("Calibration failed.", 13, 14);
						this.UpdateLog("Auto calibration failed.");
						this.pn_xCalibration.Enabled = false;
						this.pn_scanning.Enabled = false;
					}
					this.pn_manualCalibration.Enabled = false;
				}
				if (this.m_sysParam.m_calibration.m_type == SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
				{
					this.btn_reCalibration.Visible = false;
					this.btn_reCalibration.Enabled = false;
				}
				this.m_loadingForm.SetStatus("System initialized.", 14, 14);
				this.m_loadingForm.Close();
				this.m_loadingForm.Dispose();
				this.UpdateLog("System initialized.");
				this.UpdateStatus("System initialized.", false);
				if (this.m_bIsInitializeImageCcd)
				{
					this.btn_playImageCcd_Click(null, null);
				}
				this.m_bIsInitialized = true;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateLog("End");
				this.btn_exit_Click(null, null);
				Process.GetCurrentProcess().Kill();
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x000185E4 File Offset: 0x000167E4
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
			this.chart_spectrum.ViewXY.Margins = new Padding(70, 40, 30, 50);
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
			this.chart_spectrum.ViewXY.LegendBoxes[0].Position = LegendBoxPositionXY.TopLeft;
			this.chart_spectrum.ViewXY.LegendBoxes[0].Offset = new PointIntXY(0, 10);
			this.chart_spectrum.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim1 = 190;
			this.chart_spectrum.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim2 = 20;
			this.chart_spectrum.ViewXY.LegendBoxes[0].SeriesTitleFont = new Font("Segeo UI", 8.25f);
			this.chart_spectrum.ViewXY.LegendBoxes[0].UnitsFont = new Font("Segeo UI", 8.25f);
			this.chart_spectrum.ViewXY.LegendBoxes[0].ValueLabelFont = new Font("Segeo UI", 8.25f);
			this.chart_spectrum.ViewXY.LegendBoxes[0].ScrollBarVisibility = LegendBoxBase.LegendBoxScrollBarVisibility.None;
			this.chart_spectrum.ViewXY.LegendBoxes[0].ShowCheckboxes = true;
			this.chart_spectrum.ViewXY.LegendBoxes[0].ShowIcons = true;
			this.chart_spectrum.ViewXY.LegendBoxes[0].MoveByMouse = false;
			this.chart_spectrum.ViewXY.LegendBoxes[0].MoveFromSeriesTitle = false;
			this.chart_spectrum.ViewXY.LegendBoxes[0].AllowMouseResize = false;
			this.chart_spectrum.ViewXY.LegendBoxes[0].MouseHighlight = MouseOverHighlight.None;
			this.chart_spectrum.ViewXY.LegendBoxes[0].HighlightSeriesOnTitle = false;
			this.chart_spectrum.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_spectrum.ViewXY.ZoomPanOptions.ViewFitYMarginPixels = 20;
			this.chart_spectrum.MouseWheel += this.chart_spectrum_MouseWheel;
			this.chart_spectrum.MouseDoubleClick += this.chart_spectrum_MouseDoubleClick;
			this.chart_spectrum.ViewXY.XAxes[0].Title.MouseClick += this.xAxisTitle_MouseClick;
			PointLineSeries series = new PointLineSeries(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
			series.Title.Text = "Spectrum";
			series.PointsVisible = false;
			series.MouseInteraction = false;
			series.LineStyle.Color = Color.RoyalBlue;
			series.LineStyle.Width = 1f;
			this.chart_spectrum.ViewXY.PointLineSeries.Add(series);
			Band band = new Band(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
			band.Fill.Color = Color.FromArgb(50, 128, 128, 128);
			band.Fill.GradientColor = Color.FromArgb(50, 128, 128, 128);
			band.Fill.GradientFill = GradientFill.Solid;
			band.Title.Text = "Window";
			band.Title.Color = Color.White;
			band.BorderColor = Color.White;
			band.BorderWidth = 2f;
			band.ResizeBorderWidth = 3;
			band.UseLimits = true;
			band.ValuesChanged += this.band_ValuesChanged;
			band.MouseClick += this.band_MouseClick;
			this.chart_spectrum.ViewXY.Bands.Add(band);
			LineSeriesCursor cursor = new LineSeriesCursor(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0]);
			cursor.LineStyle.Color = Color.FromArgb(120, 255, 0, 0);
			cursor.LineStyle.Width = 3f;
			cursor.SnapToPoints = true;
			cursor.Style = CursorStyle.HairCrossTracking;
			cursor.ValueAtXAxis = 0.0;
			cursor.PositionChanged += this.cursor_PositionChanged;
			cursor.Visible = true;
			this.chart_spectrum.ViewXY.LineSeriesCursors.Add(cursor);
			AnnotationXY annotation = new AnnotationXY(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
			annotation.Anchor.SetValues(0.5f, 0.5f);
			annotation.AnchorAdjustByMouse = false;
			annotation.AxisValuesBoundaries.SetValues(0.0, 10.0, 0.0, 10.0);
			annotation.BorderVisible = false;
			annotation.LocationAxisValues.SetValues(5.0, 5.0);
			annotation.LocationRelativeOffset.SetValues(50f, -60f);
			annotation.LocationScreenCoords.SetValues(150f, 50f);
			annotation.MouseHighlight = MouseOverHighlight.None;
			annotation.ResizeByMouse = false;
			annotation.RotateByMouse = false;
			annotation.SizeScreenCoords.SetValues(50f, 100f);
			annotation.TargetMoveByMouse = false;
			annotation.TextStyle.Font = new Font("Segeo UI", 9f);
			annotation.LocationCoordinateSystem = CoordinateSystem.RelativeCoordinatesToTarget;
			this.chart_spectrum.ViewXY.Annotations.Add(annotation);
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
			this.chart_opticalImage.MouseDown += this.chart_opticalImage_MouseDown;
			this.chart_opticalImage.MouseMove += this.chart_opticalImage_MouseMove;
			this.chart_opticalImage.MouseWheel += this.chart_opticalImage_MouseWheel;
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
			PointLineSeries _pointLineSeries = new PointLineSeries(this.chart_opticalImage.ViewXY, this.chart_opticalImage.ViewXY.XAxes[0], this.chart_opticalImage.ViewXY.YAxes[0]);
			_pointLineSeries.PointStyle.BorderColor = Color.Cyan;
			_pointLineSeries.PointStyle.BorderWidth = 10f;
			_pointLineSeries.PointStyle.BodyThickness = 1f;
			_pointLineSeries.PointStyle.Color1 = Color.Cyan;
			_pointLineSeries.PointStyle.Color2 = Color.Cyan;
			_pointLineSeries.PointStyle.Color3 = Color.Cyan;
			_pointLineSeries.PointStyle.Width = 10f;
			_pointLineSeries.PointStyle.Height = 10f;
			_pointLineSeries.PointsVisible = true;
			_pointLineSeries.MouseInteraction = false;
			this.chart_opticalImage.ViewXY.PointLineSeries.Add(_pointLineSeries);
			this.chart_opticalImage.EndUpdate();
			this.chart_spectrumImage = new LightningChartUltimate(rendering);
			this.chart_spectrumImage.BeginUpdate();
			this.chart_spectrumImage.Title.Visible = false;
			this.chart_spectrumImage.BackColor = backColor;
			this.chart_spectrumImage.Background.Color = backColor;
			this.chart_spectrumImage.Background.GradientColor = backColor;
			this.chart_spectrumImage.Parent = this.pn_spectrumImage;
			this.chart_spectrumImage.Dock = DockStyle.Fill;
			this.chart_spectrumImage.ViewXY.GraphBackground.Color = backColor;
			this.chart_spectrumImage.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_spectrumImage.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_spectrumImage.ViewXY.Margins = new Padding(70, 10, 30, 90);
			this.chart_spectrumImage.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_spectrumImage.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_spectrumImage.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_spectrumImage.ViewXY.XAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_spectrumImage.ViewXY.XAxes[0].Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_spectrumImage.ViewXY.XAxes[0].Title.MoveByMouse = false;
			this.chart_spectrumImage.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_spectrumImage.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_spectrumImage.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_spectrumImage.ViewXY.YAxes[0].Title.Text = "Pixel Number";
			this.chart_spectrumImage.ViewXY.YAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_spectrumImage.ViewXY.YAxes[0].Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_spectrumImage.ViewXY.YAxes[0].Title.MoveByMouse = false;
			this.chart_spectrumImage.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].Layout = LegendBoxLayout.Vertical;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].ShowCheckboxes = false;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].Position = LegendBoxPositionXY.RightCenter;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].SeriesTitleFont = new Font("Segoe UI", 8.25f);
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].UnitsFont = new Font("Segoe UI", 8.25f);
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].ValueLabelFont = new Font("Segoe UI", 8.25f);
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].MoveByMouse = false;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].MoveFromSeriesTitle = false;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].AllowMouseResize = false;
			this.chart_spectrumImage.ViewXY.LegendBoxes[0].MouseHighlight = MouseOverHighlight.None;
			this.chart_spectrumImage.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_spectrumImage.ViewXY.ZoomPanOptions.LeftMouseButtonAction = MouseButtonAction.None;
			this.chart_spectrumImage.ViewXY.ZoomPanOptions.RightMouseButtonAction = MouseButtonAction.None;
			this.chart_spectrumImage.ViewXY.ZoomPanOptions.MiddleMouseButtonAction = MouseButtonAction.None;
			IntensityGridSeries _spectrumImageSeries = new IntensityGridSeries(this.chart_spectrumImage.ViewXY, this.chart_spectrumImage.ViewXY.XAxes[0], this.chart_spectrumImage.ViewXY.YAxes[0]);
			_spectrumImageSeries.ContourLineType = ContourLineTypeXY.None;
			_spectrumImageSeries.Optimization = IntensitySeriesOptimization.StaticData;
			_spectrumImageSeries.Fill = IntensityFillStyle.Paletted;
			_spectrumImageSeries.Title.Text = "Counts";
			_spectrumImageSeries.LegendBoxUnits = "";
			_spectrumImageSeries.LegendBoxValuesFormat = "0";
			_spectrumImageSeries.MouseInteraction = true;
			this.chart_spectrumImage.ViewXY.IntensityGridSeries.Add(_spectrumImageSeries);
			this.chart_spectrumImage.EndUpdate();
			this.chart_3dSpectrum = new LightningChartUltimate(rendering);
			this.chart_3dSpectrum.BeginUpdate();
			this.chart_3dSpectrum.Title.Visible = false;
			this.chart_3dSpectrum.BackColor = backColor;
			this.chart_3dSpectrum.Background.Color = backColor;
			this.chart_3dSpectrum.Background.GradientColor = backColor;
			this.chart_3dSpectrum.Parent = this.pn_3dSpectrum;
			this.chart_3dSpectrum.Dock = DockStyle.Fill;
			this.chart_3dSpectrum.ActiveView = ActiveView.View3D;
			this.chart_3dSpectrum.View3D.Camera.OrthographicCamera = true;
			this.chart_3dSpectrum.View3D.Camera.MinimumViewDistance = 1.0;
			this.chart_3dSpectrum.View3D.Camera.RotationX = 20.0;
			this.chart_3dSpectrum.View3D.Camera.RotationY = -25.0;
			this.chart_3dSpectrum.View3D.Camera.Target = new PointFloatXYZ(0f, -5f, 0f);
			this.chart_3dSpectrum.View3D.Dimensions.X = 200f;
			this.chart_3dSpectrum.View3D.Dimensions.Y = 100f;
			this.chart_3dSpectrum.View3D.Dimensions.Z = 200f;
			this.chart_3dSpectrum.View3D.LegendBox.Visible = false;
			foreach (WallBase wallBase in this.chart_3dSpectrum.View3D.GetWalls())
			{
				wallBase.Material.DiffuseColor = Color.Transparent;
				wallBase.SetGridStripColor1(Color.Transparent);
				wallBase.SetGridStripColor2(Color.Transparent);
			}
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.Orientation = PlaneXAxis3D.XZ;
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_3dSpectrum.View3D.XAxisPrimary3D.MouseInteraction = false;
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.Title.Text = "Counts";
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_3dSpectrum.View3D.YAxisPrimary3D.MouseInteraction = false;
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.Text = "Series";
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_3dSpectrum.View3D.ZAxisPrimary3D.MouseInteraction = false;
			this.chart_3dSpectrum.EndUpdate();
			this.chart_mapAccumSpectrum = new LightningChartUltimate(rendering);
			this.chart_mapAccumSpectrum.Name = "chart_mapAccumSpectrum";
			this.chart_mapAccumSpectrum.BeginUpdate();
			this.chart_mapAccumSpectrum.Title.Visible = false;
			this.chart_mapAccumSpectrum.BackColor = backColor;
			this.chart_mapAccumSpectrum.Background.Color = backColor;
			this.chart_mapAccumSpectrum.Background.GradientColor = backColor;
			this.chart_mapAccumSpectrum.Parent = this.pn_mapAccumSpectrum;
			this.chart_mapAccumSpectrum.Dock = DockStyle.Fill;
			this.chart_mapAccumSpectrum.ViewXY.GraphBackground.Color = backColor;
			this.chart_mapAccumSpectrum.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_mapAccumSpectrum.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_mapAccumSpectrum.ViewXY.Margins = new Padding(70, 40, 30, 50);
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.MoveByMouse = false;
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].Title.Text = "Counts";
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].Title.MoveByMouse = false;
			this.chart_mapAccumSpectrum.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].Position = LegendBoxPositionXY.TopLeft;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].Offset = new PointIntXY(0, 0);
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim1 = 190;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].IntensityScales.ScaleSizeDim2 = 20;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].SeriesTitleFont = new Font("Segeo UI", 8.25f);
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].UnitsFont = new Font("Segeo UI", 8.25f);
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].ValueLabelFont = new Font("Segeo UI", 8.25f);
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].ScrollBarVisibility = LegendBoxBase.LegendBoxScrollBarVisibility.None;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].ShowCheckboxes = true;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].ShowIcons = true;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].MoveByMouse = false;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].MoveFromSeriesTitle = false;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].AllowMouseResize = false;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].MouseHighlight = MouseOverHighlight.None;
			this.chart_mapAccumSpectrum.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_mapAccumSpectrum.ViewXY.ZoomPanOptions.ViewFitYMarginPixels = 20;
			ConstantLine line = new ConstantLine(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
			line.LineStyle.Color = Color.FromArgb(120, 255, 255, 0);
			line.LineStyle.Width = 3f;
			line.ShowInLegendBox = false;
			this.chart_mapAccumSpectrum.ViewXY.ConstantLines.Add(line);
			this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = double.MaxValue;
			Band bandAccum = new Band(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
			bandAccum.Fill.Color = Color.FromArgb(50, 128, 128, 128);
			bandAccum.Fill.GradientColor = Color.FromArgb(50, 128, 128, 128);
			bandAccum.Fill.GradientFill = GradientFill.Solid;
			bandAccum.Title.Text = "Window";
			bandAccum.Title.Color = Color.White;
			bandAccum.BorderColor = Color.White;
			bandAccum.BorderWidth = 2f;
			bandAccum.ResizeBorderWidth = 3;
			bandAccum.UseLimits = true;
			bandAccum.MinLimit = 0.0;
			bandAccum.MaxLimit = 100.0;
			bandAccum.ValueBegin = 0.0;
			bandAccum.ValueEnd = (double)this.m_iWindowSize;
			bandAccum.ValuesChanged += this.map_band_ValuesChanged;
			bandAccum.MouseClick += this.map_band_MouseClick;
			bandAccum.MouseOverOn += this.map_band_MouseOverOn;
			bandAccum.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapAccumSpectrum.ViewXY.Bands.Add(bandAccum);
			Band bandMapAccumR = new Band(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
			bandMapAccumR.Fill.Color = Color.FromArgb(30, 255, 0, 0);
			bandMapAccumR.Fill.GradientColor = Color.FromArgb(30, 255, 0, 0);
			bandMapAccumR.Fill.GradientFill = GradientFill.Solid;
			bandMapAccumR.Title.Text = "ROI #0";
			bandMapAccumR.Title.Color = Color.White;
			bandMapAccumR.Title.Visible = true;
			bandMapAccumR.Title.MouseInteraction = false;
			bandMapAccumR.BorderColor = Color.White;
			bandMapAccumR.BorderWidth = 2f;
			bandMapAccumR.ResizeBorderWidth = 3;
			bandMapAccumR.UseLimits = true;
			bandMapAccumR.Behind = true;
			bandMapAccumR.ValuesChanged += this.map_band_ValuesChanged;
			bandMapAccumR.MouseClick += this.map_band_MouseClick;
			bandMapAccumR.MouseOverOn += this.map_band_MouseOverOn;
			bandMapAccumR.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapAccumSpectrum.ViewXY.Bands.Add(bandMapAccumR);
			Band bandMapAccumG = new Band(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
			bandMapAccumG.Fill.Color = Color.FromArgb(30, 0, 255, 0);
			bandMapAccumG.Fill.GradientColor = Color.FromArgb(30, 0, 255, 0);
			bandMapAccumG.Fill.GradientFill = GradientFill.Solid;
			bandMapAccumG.Title.Text = "ROI #1";
			bandMapAccumG.Title.Color = Color.White;
			bandMapAccumG.Title.Visible = true;
			bandMapAccumG.Title.MouseInteraction = false;
			bandMapAccumG.BorderColor = Color.White;
			bandMapAccumG.BorderWidth = 2f;
			bandMapAccumG.ResizeBorderWidth = 3;
			bandMapAccumG.UseLimits = true;
			bandMapAccumG.Behind = true;
			bandMapAccumG.ValuesChanged += this.map_band_ValuesChanged;
			bandMapAccumG.MouseClick += this.map_band_MouseClick;
			bandMapAccumG.MouseOverOn += this.map_band_MouseOverOn;
			bandMapAccumG.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapAccumSpectrum.ViewXY.Bands.Add(bandMapAccumG);
			Band bandMapAccumB = new Band(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
			bandMapAccumB.Fill.Color = Color.FromArgb(30, 0, 0, 255);
			bandMapAccumB.Fill.GradientColor = Color.FromArgb(30, 0, 0, 255);
			bandMapAccumB.Fill.GradientFill = GradientFill.Solid;
			bandMapAccumB.Title.Text = "ROI #2";
			bandMapAccumB.Title.Color = Color.White;
			bandMapAccumB.Title.Visible = true;
			bandMapAccumB.Title.MouseInteraction = false;
			bandMapAccumB.BorderColor = Color.White;
			bandMapAccumB.BorderWidth = 2f;
			bandMapAccumB.ResizeBorderWidth = 3;
			bandMapAccumB.UseLimits = true;
			bandMapAccumB.Behind = true;
			bandMapAccumB.ValuesChanged += this.map_band_ValuesChanged;
			bandMapAccumB.MouseClick += this.map_band_MouseClick;
			bandMapAccumB.MouseOverOn += this.map_band_MouseOverOn;
			bandMapAccumB.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapAccumSpectrum.ViewXY.Bands.Add(bandMapAccumB);
			this.chart_mapAccumSpectrum.MouseWheel += this.chart_mapAccumSpectrum_MouseWheel;
			this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.MouseClick += this.xAxisTitle_MouseClick;
			this.chart_mapAccumSpectrum.ViewXY.LegendBoxes[0].CheckBoxStateChanged += this.LegendBox_CheckBoxStateChanged;
			this.chart_mapAccumSpectrum.MouseDoubleClick += this.chart_mapAccumSpectrum_MouseDoubleClick;
			this.chart_mapAccumSpectrum.EndUpdate();
			this.chart_mapSingleSpectrum = new LightningChartUltimate(rendering);
			this.chart_mapSingleSpectrum.Name = "chart_mapSingleSpectrum";
			this.chart_mapSingleSpectrum.BeginUpdate();
			this.chart_mapSingleSpectrum.Title.Visible = false;
			this.chart_mapSingleSpectrum.BackColor = backColor;
			this.chart_mapSingleSpectrum.Background.Color = backColor;
			this.chart_mapSingleSpectrum.Background.GradientColor = backColor;
			this.chart_mapSingleSpectrum.Parent = this.pn_mapSingleSpectrum;
			this.chart_mapSingleSpectrum.Dock = DockStyle.Fill;
			this.chart_mapSingleSpectrum.ViewXY.GraphBackground.Color = backColor;
			this.chart_mapSingleSpectrum.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_mapSingleSpectrum.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_mapSingleSpectrum.ViewXY.Margins = new Padding(70, 40, 30, 50);
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.MoveByMouse = false;
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].Title.Text = "Counts";
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].Title.Font = new Font("Segoe UI", 9.75f);
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].Title.MoveByMouse = false;
			this.chart_mapSingleSpectrum.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapSingleSpectrum.ViewXY.LegendBoxes[0].Visible = false;
			this.chart_mapSingleSpectrum.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_mapSingleSpectrum.ViewXY.ZoomPanOptions.ViewFitYMarginPixels = 20;
			PointLineSeries seriesMapSingle = new PointLineSeries(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
			seriesMapSingle.Title.Text = "Spectrum";
			seriesMapSingle.Title.Visible = false;
			seriesMapSingle.PointsVisible = false;
			seriesMapSingle.MouseInteraction = false;
			seriesMapSingle.LineStyle.Color = Color.RoyalBlue;
			seriesMapSingle.LineStyle.Width = 1f;
			this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.Add(seriesMapSingle);
			LineSeriesCursor cursorMapSingle = new LineSeriesCursor(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0]);
			cursorMapSingle.LineStyle.Color = Color.FromArgb(120, 255, 0, 0);
			cursorMapSingle.LineStyle.Width = 3f;
			cursorMapSingle.SnapToPoints = true;
			cursorMapSingle.Style = CursorStyle.HairCrossTracking;
			cursorMapSingle.ValueAtXAxis = 0.0;
			cursorMapSingle.PositionChanged += this.map_cursor_PositionChanged;
			this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors.Add(cursorMapSingle);
			Band bandSingle = new Band(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
			bandSingle.Fill.Color = Color.FromArgb(50, 128, 128, 128);
			bandSingle.Fill.GradientColor = Color.FromArgb(50, 128, 128, 128);
			bandSingle.Fill.GradientFill = GradientFill.Solid;
			bandSingle.Title.Text = "Window";
			bandSingle.Title.Color = Color.White;
			bandSingle.BorderColor = Color.White;
			bandSingle.BorderWidth = 2f;
			bandSingle.ResizeBorderWidth = 3;
			bandSingle.UseLimits = true;
			bandSingle.MinLimit = 0.0;
			bandSingle.MaxLimit = 100.0;
			bandSingle.ValueBegin = 0.0;
			bandSingle.ValueEnd = (double)this.m_iWindowSize;
			bandSingle.ValuesChanged += this.map_band_ValuesChanged;
			bandSingle.MouseClick += this.map_band_MouseClick;
			bandSingle.MouseOverOn += this.map_band_MouseOverOn;
			bandSingle.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapSingleSpectrum.ViewXY.Bands.Add(bandSingle);
			Band bandMapSingleR = new Band(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
			bandMapSingleR.Fill.Color = Color.FromArgb(30, 255, 0, 0);
			bandMapSingleR.Fill.GradientColor = Color.FromArgb(30, 255, 0, 0);
			bandMapSingleR.Fill.GradientFill = GradientFill.Solid;
			bandMapSingleR.Title.Text = "ROI #0";
			bandMapSingleR.Title.Color = Color.White;
			bandMapSingleR.Title.Visible = true;
			bandMapSingleR.Title.MouseInteraction = false;
			bandMapSingleR.BorderColor = Color.White;
			bandMapSingleR.BorderWidth = 2f;
			bandMapSingleR.ResizeBorderWidth = 3;
			bandMapSingleR.UseLimits = true;
			bandMapSingleR.Behind = true;
			bandMapSingleR.ValuesChanged += this.map_band_ValuesChanged;
			bandMapSingleR.MouseClick += this.map_band_MouseClick;
			bandMapSingleR.MouseOverOn += this.map_band_MouseOverOn;
			bandMapSingleR.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapSingleSpectrum.ViewXY.Bands.Add(bandMapSingleR);
			Band bandMapSingleG = new Band(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
			bandMapSingleG.Fill.Color = Color.FromArgb(30, 0, 255, 0);
			bandMapSingleG.Fill.GradientColor = Color.FromArgb(30, 0, 255, 0);
			bandMapSingleG.Fill.GradientFill = GradientFill.Solid;
			bandMapSingleG.Title.Text = "ROI #1";
			bandMapSingleG.Title.Color = Color.White;
			bandMapSingleG.Title.Visible = true;
			bandMapSingleG.Title.MouseInteraction = false;
			bandMapSingleG.BorderColor = Color.White;
			bandMapSingleG.BorderWidth = 2f;
			bandMapSingleG.ResizeBorderWidth = 3;
			bandMapSingleG.UseLimits = true;
			bandMapSingleG.Behind = true;
			bandMapSingleG.ValuesChanged += this.map_band_ValuesChanged;
			bandMapSingleG.MouseClick += this.map_band_MouseClick;
			bandMapSingleG.MouseOverOn += this.map_band_MouseOverOn;
			bandMapSingleG.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapSingleSpectrum.ViewXY.Bands.Add(bandMapSingleG);
			Band bandMapSingleB = new Band(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
			bandMapSingleB.Fill.Color = Color.FromArgb(30, 0, 0, 255);
			bandMapSingleB.Fill.GradientColor = Color.FromArgb(30, 0, 0, 255);
			bandMapSingleB.Fill.GradientFill = GradientFill.Solid;
			bandMapSingleB.Title.Text = "ROI #2";
			bandMapSingleB.Title.Color = Color.White;
			bandMapSingleB.Title.Visible = true;
			bandMapSingleB.Title.MouseInteraction = false;
			bandMapSingleB.BorderColor = Color.White;
			bandMapSingleB.BorderWidth = 2f;
			bandMapSingleB.ResizeBorderWidth = 3;
			bandMapSingleB.UseLimits = true;
			bandMapSingleB.Behind = true;
			bandMapSingleB.ValuesChanged += this.map_band_ValuesChanged;
			bandMapSingleB.MouseClick += this.map_band_MouseClick;
			bandMapSingleB.MouseOverOn += this.map_band_MouseOverOn;
			bandMapSingleB.MouseOverOff += this.map_band_MouseOverOff;
			this.chart_mapSingleSpectrum.ViewXY.Bands.Add(bandMapSingleB);
			this.chart_mapSingleSpectrum.MouseWheel += this.chart_mapSingleSpectrum_MouseWheel;
			this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.MouseClick += this.xAxisTitle_MouseClick;
			this.chart_mapSingleSpectrum.ViewXY.LegendBoxes[0].CheckBoxStateChanged += this.LegendBox_CheckBoxStateChanged;
			this.chart_mapSingleSpectrum.MouseDoubleClick += this.chart_mapSingleSpectrum_MouseDoubleClick;
			this.chart_mapSingleSpectrum.View3D.Camera.OrthographicCamera = true;
			this.chart_mapSingleSpectrum.View3D.Camera.MinimumViewDistance = 1.0;
			this.chart_mapSingleSpectrum.View3D.Camera.RotationX = 20.0;
			this.chart_mapSingleSpectrum.View3D.Camera.RotationY = -25.0;
			this.chart_mapSingleSpectrum.View3D.Camera.Target = new PointFloatXYZ(0f, -5f, 0f);
			this.chart_mapSingleSpectrum.View3D.Dimensions.X = 160f;
			this.chart_mapSingleSpectrum.View3D.Dimensions.Y = 80f;
			this.chart_mapSingleSpectrum.View3D.Dimensions.Z = 160f;
			foreach (WallBase wallBase2 in this.chart_mapSingleSpectrum.View3D.GetWalls())
			{
				wallBase2.Material.DiffuseColor = Color.Transparent;
				wallBase2.SetGridStripColor1(Color.Transparent);
				wallBase2.SetGridStripColor2(Color.Transparent);
			}
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.Orientation = PlaneXAxis3D.XZ;
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapSingleSpectrum.View3D.XAxisPrimary3D.MouseInteraction = false;
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.Title.Text = "Counts";
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapSingleSpectrum.View3D.YAxisPrimary3D.MouseInteraction = false;
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.Title.Text = "Depth";
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapSingleSpectrum.View3D.ZAxisPrimary3D.MouseInteraction = false;
			this.chart_mapSingleSpectrum.EndUpdate();
			this.chart_mapOpticalImage = new LightningChartUltimate(rendering);
			this.chart_mapOpticalImage.Name = "chart_mapOpticalImage";
			this.chart_mapOpticalImage.BeginUpdate();
			this.chart_mapOpticalImage.Title.Visible = false;
			this.chart_mapOpticalImage.BackColor = backColor;
			this.chart_mapOpticalImage.Background.Color = backColor;
			this.chart_mapOpticalImage.Background.GradientColor = backColor;
			this.chart_mapOpticalImage.Parent = this.pn_mapOpticalImageChart;
			this.chart_mapOpticalImage.Dock = DockStyle.Fill;
			this.chart_mapOpticalImage.ViewXY.GraphBackground.Color = backColor;
			this.chart_mapOpticalImage.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_mapOpticalImage.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_mapOpticalImage.ViewXY.Margins = new Padding(50, 10, 15, 30);
			this.chart_mapOpticalImage.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_mapOpticalImage.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_mapOpticalImage.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_mapOpticalImage.ViewXY.XAxes[0].Title.Visible = false;
			this.chart_mapOpticalImage.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_mapOpticalImage.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Title.Visible = false;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.Font = new Font("Segoe UI", 8.25f);
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.Text = "㎛";
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.Visible = true;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.HorizontalAlign = YAxisTitleAlignmentHorizontal.Left;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.VerticalAlign = YAxisTitleAlignmentVertical.Center;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].Units.MouseInteraction = false;
			this.chart_mapOpticalImage.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapOpticalImage.ViewXY.LegendBoxes[0].Visible = false;
			this.chart_mapOpticalImage.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_mapOpticalImage.ViewXY.ZoomPanOptions.LeftMouseButtonAction = MouseButtonAction.None;
			this.chart_mapOpticalImage.ViewXY.ZoomPanOptions.RightMouseButtonAction = MouseButtonAction.None;
			this.chart_mapOpticalImage.ViewXY.ZoomPanOptions.MiddleMouseButtonAction = MouseButtonAction.None;
			this.m_mapOpticalImageAnnotation = new AnnotationXY(this.chart_mapOpticalImage.ViewXY, this.chart_mapOpticalImage.ViewXY.XAxes[0], this.chart_mapOpticalImage.ViewXY.YAxes[0]);
			this.m_mapOpticalImageAnnotation.Sizing = AnnotationXYSizing.AxisValuesBoundaries;
			this.m_mapOpticalImageAnnotation.Fill.Style = RectFillStyle.Bitmap;
			this.m_mapOpticalImageAnnotation.Fill.Bitmap.Layout = BitmapFillLayout.Stretch;
			this.m_mapOpticalImageAnnotation.Fill.Color = Color.Transparent;
			this.m_mapOpticalImageAnnotation.Fill.GradientFill = GradientFill.Solid;
			this.m_mapOpticalImageAnnotation.Style = AnnotationStyle.Rectangle;
			this.m_mapOpticalImageAnnotation.MouseInteraction = false;
			this.m_mapOpticalImageAnnotation.Behind = true;
			this.m_mapOpticalImageAnnotation.Shadow.Visible = false;
			this.m_mapOpticalImageAnnotation.TextStyle.Visible = false;
			this.m_mapOpticalImageAnnotation.BorderVisible = false;
			this.chart_mapOpticalImage.ViewXY.Annotations.Add(this.m_mapOpticalImageAnnotation);
			FreeformPointLineSeries _opticalImageVertical = new FreeformPointLineSeries(this.chart_mapOpticalImage.ViewXY, this.chart_mapOpticalImage.ViewXY.XAxes[0], this.chart_mapOpticalImage.ViewXY.YAxes[0]);
			_opticalImageVertical.LineStyle.Width = 2f;
			_opticalImageVertical.LineStyle.AntiAliasing = LineAntialias.None;
			_opticalImageVertical.LineStyle.Color = this.m_mapMergedCrosshairColor;
			_opticalImageVertical.PointsVisible = false;
			_opticalImageVertical.MouseInteraction = false;
			_opticalImageVertical.ShowInLegendBox = false;
			_opticalImageVertical.Visible = true;
			_opticalImageVertical.Points = new SeriesPoint[2];
			_opticalImageVertical.Points[0].X = 0.0;
			_opticalImageVertical.Points[1].X = 0.0;
			_opticalImageVertical.Points[0].Y = -99999999.0;
			_opticalImageVertical.Points[1].Y = 99999999.0;
			this.chart_mapOpticalImage.ViewXY.FreeformPointLineSeries.Add(_opticalImageVertical);
			FreeformPointLineSeries _opticalImageHorizontal = new FreeformPointLineSeries(this.chart_mapOpticalImage.ViewXY, this.chart_mapOpticalImage.ViewXY.XAxes[0], this.chart_mapOpticalImage.ViewXY.YAxes[0]);
			_opticalImageHorizontal.LineStyle.Width = 2f;
			_opticalImageHorizontal.LineStyle.AntiAliasing = LineAntialias.None;
			_opticalImageHorizontal.LineStyle.Color = this.m_mapMergedCrosshairColor;
			_opticalImageHorizontal.PointsVisible = false;
			_opticalImageHorizontal.MouseInteraction = false;
			_opticalImageHorizontal.ShowInLegendBox = false;
			_opticalImageHorizontal.Visible = true;
			_opticalImageHorizontal.Points = new SeriesPoint[2];
			_opticalImageHorizontal.Points[0].X = -99999999.0;
			_opticalImageHorizontal.Points[1].X = 99999999.0;
			_opticalImageHorizontal.Points[0].Y = 0.0;
			_opticalImageHorizontal.Points[1].Y = 0.0;
			this.chart_mapOpticalImage.ViewXY.FreeformPointLineSeries.Add(_opticalImageHorizontal);
			PolygonSeries _opticalImagePolygon = new PolygonSeries(this.chart_mapOpticalImage.ViewXY, this.chart_mapOpticalImage.ViewXY.XAxes[0], this.chart_mapOpticalImage.ViewXY.YAxes[0]);
			_opticalImagePolygon.BorderVisible = false;
			_opticalImagePolygon.Fill.Color = Color.FromArgb(80, this.m_mapMergedCrosshairColor);
			_opticalImagePolygon.Border.Color = this.m_mapMergedCrosshairColor;
			_opticalImagePolygon.BorderVisible = true;
			_opticalImagePolygon.Border.Width = 2f;
			_opticalImagePolygon.Fill.GradientFill = GradientFill.Solid;
			_opticalImagePolygon.ShowInLegendBox = false;
			_opticalImagePolygon.MouseInteraction = false;
			_opticalImagePolygon.Visible = false;
			this.chart_mapOpticalImage.ViewXY.PolygonSeries.Add(_opticalImagePolygon);
			this.chart_mapOpticalImage.EndUpdate();
			this.chart_mapMergedImage = new LightningChartUltimate(rendering);
			this.chart_mapMergedImage.Name = "chart_mapMergedImage";
			this.CheckEngineResult(this.chart_mapMergedImage);
			this.chart_mapMergedImage.ChartError += this.ChartError;
			this.chart_mapMergedImage.BeginUpdate();
			this.chart_mapMergedImage.Title.Visible = false;
			this.chart_mapMergedImage.BackColor = backColor;
			this.chart_mapMergedImage.Background.Color = backColor;
			this.chart_mapMergedImage.Background.GradientColor = backColor;
			this.chart_mapMergedImage.Parent = this.pn_mapMergedImageChart;
			this.chart_mapMergedImage.Dock = DockStyle.Fill;
			this.chart_mapMergedImage.ViewXY.GraphBackground.Color = backColor;
			this.chart_mapMergedImage.ViewXY.GraphBackground.GradientColor = backColor;
			this.chart_mapMergedImage.ViewXY.AxisLayout.AutoAdjustMargins = false;
			this.chart_mapMergedImage.ViewXY.Margins = new Padding(50, 10, 15, 30);
			this.chart_mapMergedImage.ViewXY.XAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.ViewXY.XAxes[0].MouseInteraction = false;
			this.chart_mapMergedImage.ViewXY.XAxes[0].ScrollMode = XAxisScrollMode.None;
			this.chart_mapMergedImage.ViewXY.XAxes[0].Title.Visible = false;
			this.chart_mapMergedImage.ViewXY.XAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapMergedImage.ViewXY.YAxes[0].LabelsFont = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.ViewXY.YAxes[0].MouseInteraction = false;
			this.chart_mapMergedImage.ViewXY.YAxes[0].Title.Visible = false;
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.Font = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.Text = "㎛";
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.Visible = true;
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.HorizontalAlign = YAxisTitleAlignmentHorizontal.Left;
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.VerticalAlign = YAxisTitleAlignmentVertical.Center;
			this.chart_mapMergedImage.ViewXY.YAxes[0].Units.MouseInteraction = false;
			this.chart_mapMergedImage.ViewXY.YAxes[0].ValueType = AxisValueType.Number;
			this.chart_mapMergedImage.ViewXY.LegendBoxes[0].Visible = false;
			this.chart_mapMergedImage.ViewXY.ZoomPanOptions.LeftMouseButtonAction = MouseButtonAction.None;
			this.chart_mapMergedImage.ViewXY.ZoomPanOptions.MiddleMouseButtonAction = MouseButtonAction.None;
			this.chart_mapMergedImage.ViewXY.ZoomPanOptions.MouseWheelZooming = MouseWheelZooming.Off;
			this.chart_mapMergedImage.ViewXY.ZoomPanOptions.RightMouseButtonAction = MouseButtonAction.None;
			this.chart_mapMergedImage.Title.Visible = false;
			if (this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_2D)
			{
				this.vScrollBar_mapDepth.Visible = false;
			}
			IntensityGridSeries intensityGridSeries = new IntensityGridSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
			intensityGridSeries.ContourLineType = ContourLineTypeXY.None;
			intensityGridSeries.Optimization = IntensitySeriesOptimization.DynamicData;
			intensityGridSeries.Fill = IntensityFillStyle.Paletted;
			intensityGridSeries.Title.Visible = false;
			intensityGridSeries.LegendBoxUnits = "";
			intensityGridSeries.LegendBoxValuesFormat = "0";
			intensityGridSeries.Title.Text = "Peak";
			intensityGridSeries.MouseTraceCellChanged += this.map_intensityGridSeries_MouseTraceCellChanged;
			intensityGridSeries.Clear();
			this.chart_mapMergedImage.ViewXY.IntensityGridSeries.Add(intensityGridSeries);
			FreeformPointLineSeries _vertical = new FreeformPointLineSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
			_vertical.LineStyle.Width = 2f;
			_vertical.LineStyle.AntiAliasing = LineAntialias.None;
			_vertical.LineStyle.Color = this.m_mapMergedCrosshairColor;
			_vertical.PointsVisible = false;
			_vertical.MouseInteraction = false;
			_vertical.ShowInLegendBox = false;
			_vertical.Visible = true;
			_vertical.Points = new SeriesPoint[2];
			_vertical.Points[0].X = 0.0;
			_vertical.Points[1].X = 0.0;
			_vertical.Points[0].Y = -99999999.0;
			_vertical.Points[1].Y = 99999999.0;
			this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries.Add(_vertical);
			FreeformPointLineSeries _horizontal = new FreeformPointLineSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
			_horizontal.LineStyle.Width = 2f;
			_horizontal.LineStyle.AntiAliasing = LineAntialias.None;
			_horizontal.LineStyle.Color = this.m_mapMergedCrosshairColor;
			_horizontal.PointsVisible = false;
			_horizontal.MouseInteraction = false;
			_horizontal.ShowInLegendBox = false;
			_horizontal.Visible = true;
			_horizontal.Points = new SeriesPoint[2];
			_horizontal.Points[0].X = -99999999.0;
			_horizontal.Points[1].X = 99999999.0;
			_horizontal.Points[0].Y = 0.0;
			_horizontal.Points[1].Y = 0.0;
			this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries.Add(_horizontal);
			PolygonSeries _polygon = new PolygonSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
			_polygon.BorderVisible = false;
			_polygon.Fill.Color = Color.FromArgb(80, this.m_mapMergedCrosshairColor);
			_polygon.Border.Color = this.m_mapMergedCrosshairColor;
			_polygon.BorderVisible = true;
			_polygon.Border.Width = 2f;
			_polygon.Fill.GradientFill = GradientFill.Solid;
			_polygon.ShowInLegendBox = false;
			_polygon.MouseInteraction = false;
			_polygon.Visible = false;
			this.chart_mapMergedImage.ViewXY.PolygonSeries.Add(_polygon);
			this.chart_mapMergedImage.View3D.Camera.OrthographicCamera = true;
			this.chart_mapMergedImage.View3D.Camera.MinimumViewDistance = 1.0;
			this.chart_mapMergedImage.View3D.Camera.RotationX = 30.0;
			this.chart_mapMergedImage.View3D.Camera.RotationY = -20.0;
			this.chart_mapMergedImage.View3D.Camera.Target = new PointFloatXYZ(0f, 0f, 0f);
			this.chart_mapMergedImage.View3D.Dimensions.X = 150f;
			this.chart_mapMergedImage.View3D.Dimensions.Y = 100f;
			this.chart_mapMergedImage.View3D.Dimensions.Z = 150f;
			foreach (WallBase wallBase3 in this.chart_mapMergedImage.View3D.GetWalls())
			{
				wallBase3.Material.DiffuseColor = Color.Transparent;
				wallBase3.SetGridStripColor1(Color.Transparent);
				wallBase3.SetGridStripColor2(Color.Transparent);
			}
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.Orientation = PlaneXAxis3D.XZ;
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.Title.Text = "X";
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapMergedImage.View3D.XAxisPrimary3D.MouseInteraction = false;
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Counts";
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapMergedImage.View3D.YAxisPrimary3D.MouseInteraction = false;
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.MajorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.MinorGrid.Color = Color.FromArgb(50, 128, 128, 128);
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.LabelsFont = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.Title.DistanceToAxis = 15.0;
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.Title.Font = new Font("Segoe UI", 10f);
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.Title.Text = "Y";
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.Title.Shadow.Style = TextShadowStyle.Off;
			this.chart_mapMergedImage.View3D.ZAxisPrimary3D.MouseInteraction = false;
			this.chart_mapMergedImage.View3D.LegendBox.Layout = LegendBoxLayout.VerticalColumnSpan;
			this.chart_mapMergedImage.View3D.LegendBox.MouseHighlight = MouseOverHighlight.None;
			this.chart_mapMergedImage.View3D.LegendBox.MouseInteraction = true;
			this.chart_mapMergedImage.View3D.LegendBox.MoveByMouse = false;
			this.chart_mapMergedImage.View3D.LegendBox.AllowMouseResize = true;
			this.chart_mapMergedImage.View3D.LegendBox.Offset = new PointIntXY(0, -10);
			this.chart_mapMergedImage.View3D.LegendBox.Position = LegendBoxPosition.RightCenter;
			this.chart_mapMergedImage.View3D.LegendBox.ScrollBarVisibility = LegendBoxBase.LegendBoxScrollBarVisibility.None;
			this.chart_mapMergedImage.View3D.LegendBox.SeriesTitleFont = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.View3D.LegendBox.ShowCheckboxes = false;
			this.chart_mapMergedImage.View3D.LegendBox.UnitsFont = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.View3D.LegendBox.ValueLabelFont = new Font("Segoe UI", 8.25f);
			this.chart_mapMergedImage.View3D.LegendBox.SurfaceScales.ScaleSizeDim1 = 190;
			this.chart_mapMergedImage.View3D.LegendBox.SurfaceScales.ScaleSizeDim2 = 20;
			this.chart_mapMergedImage.MouseDoubleClick += this.chart_mapMergedImage_MouseDoubleClick;
			this.chart_mapMergedImage.MouseDown += this.chart_mapMergedImage_MouseDown;
			this.chart_mapMergedImage.MouseLeave += this.chart_mapMergedImage_MouseLeave;
			this.chart_mapMergedImage.MouseUp += this.chart_mapMergedImage_MouseUp;
			this.chart_mapMergedImage.EndUpdate();
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001D0F8 File Offset: 0x0001B2F8
		private void CheckEngineResult(LightningChartUltimate _chart)
		{
			foreach (EngineInitResult engineInitResult in _chart.GetLastEngineInitResults())
			{
				string sLog = string.Format("Engine {0}. Success:{1}", engineInitResult.DeviceType, engineInitResult.Success);
				foreach (Exception exception in engineInitResult.Exceptions)
				{
					sLog = string.Format("{0}\n Exception: {1}", sLog, exception.Message);
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		private void ChartError(ErrorType errorType, string errorDescription, string details, LightningChartUltimate chart, object source, DateTime timeStamp)
		{
			if (errorType == ErrorType.RenderDeviceCreateFailed || errorType == ErrorType.MemoryAllocationError)
			{
				this.CheckEngineResult(chart);
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0001D1C7 File Offset: 0x0001B3C7
		private void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
		{
			string str = "Thread Exception : ";
			Exception exception = e.Exception;
			this.UpdateLog(str + ((exception != null) ? exception.ToString() : null));
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0001D1EC File Offset: 0x0001B3EC
		private void MainForm_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			Exception ex = e.ExceptionObject as Exception;
			if (ex != null)
			{
				string str = "Unhandled Exception : ";
				Exception ex2 = ex;
				this.UpdateLog(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001D225 File Offset: 0x0001B425
		private void btn_minimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001D230 File Offset: 0x0001B430
		private void btn_exit_Click(object sender, EventArgs e)
		{
			if (sender != null && MessageBox.Show("Quit the program?", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
			{
				return;
			}
			bool bIsWaitWarmUp = false;
			this.timer_ccdTempCheck.Stop();
			this.timer_ccdTempCheck.Enabled = false;
			this.timer_stagePosCheck.Stop();
			this.timer_stagePosCheck.Enabled = false;
			try
			{
				if (this.m_bIsInitializeImageCcd)
				{
					switch (this.m_sysParam._imgCcdType)
					{
					case SysParam.IMG_CCD_TYPE.MIGHTEX:
						this.m_mightexCcdControl.StopFrameGrab();
						this.m_mightexCcdControl.FreeImageMem();
						this.m_mightexCcdControl.StopCameraEngine();
						this.m_mightexCcdControl.UnInitDevice();
						break;
					case SysParam.IMG_CCD_TYPE.POINT_GREY:
						this.m_sysParam.m_pointGrey = this.m_pointGreyCcdControl.GetSysParam();
						this.m_pointGreyCcdControl.Finalize();
						break;
					case SysParam.IMG_CCD_TYPE.TOUPTEK:
						this.m_touptekCcdControl.StopFrameGrab();
						this.m_touptekCcdControl.CameraDispose();
						break;
					}
				}
				if (this.m_bIsInitializeStage && this.m_stageControl != null)
				{
					this.m_stageControl.Dispose();
				}
				if (this.m_bIsInitializeMotor && this.m_motorControl != null)
				{
					this.m_motorControl.Dispose();
				}
				if (this.m_bIsInitializeSpectroCcd)
				{
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							if (sender != null && e != null && MessageBox.Show("Wait for the CCD to warm up? (above -20℃)", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
							{
								bIsWaitWarmUp = true;
								this.UpdateStatus("Warm up...", true);
							}
							this.m_andorEMControl.Finalize(bIsWaitWarmUp);
							this.UpdateStatus("Warm up...", true);
						}
					}
					else
					{
						if (sender != null && e != null && MessageBox.Show("Wait for the CCD to warm up? (above -20℃)", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
						{
							bIsWaitWarmUp = true;
							this.UpdateStatus("Warm up...", true);
						}
						this.m_andorIdusControl.Finalize(bIsWaitWarmUp);
						this.UpdateStatus("Warm up...", false);
					}
				}
				this.m_sysParam.SaveParam();
				Settings.Default.bIsSaveAsRawData = this.ckb_saveAsRawData.Checked;
				Settings.Default.Save();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
			this.UpdateLog("End");
			base.Close();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001D478 File Offset: 0x0001B678
		private void MainForm_Activated(object sender, EventArgs e)
		{
			this.m_bIsFormActivated = true;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001D481 File Offset: 0x0001B681
		private void MainForm_Deactivate(object sender, EventArgs e)
		{
			this.m_bIsFormActivated = false;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001D478 File Offset: 0x0001B678
		private void MainForm_Load(object sender, EventArgs e)
		{
			this.m_bIsFormActivated = true;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001D48A File Offset: 0x0001B68A
		private void MainForm_SizeChanged(object sender, EventArgs e)
		{
			this.m_bIsFormActivated = true;
			this.panel118.Height = (int)((double)this.tabControl_mainArea.Height * 0.458);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0001D4B8 File Offset: 0x0001B6B8
		private void Record()
		{
			while (this.m_bIsRecording)
			{
				Bitmap bitmap = new Bitmap(base.Width, base.Height);
				Graphics.FromImage(bitmap).CopyFromScreen(new Point(0, 0), Point.Empty, base.Size);
				Image<Bgr, byte> img = new Image<Bgr, byte>(bitmap);
				this.m_videoWriter.Write(img.Mat);
				Constants.Delay(33);
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0001D51C File Offset: 0x0001B71C
		private void tile_fileOpen_Click(object sender, EventArgs e)
		{
			this.UpdateLog("File open");
			try
			{
				OpenFileDialog dlg = new OpenFileDialog();
				dlg.Filter = "All Available Files |*.ezs;*.ezm;*.rss;*.rsm;";
				OpenFileDialog openFileDialog = dlg;
				openFileDialog.Filter += "|EzScan Spectrum File (*.ezs) | *.ezs|EzScan Mapping File (*.ezm)| *.ezm";
				OpenFileDialog openFileDialog2 = dlg;
				openFileDialog2.Filter += "|RAON_Spec Spectrum File (*.rss) | *.rss|RAON_Spec Mapping File (*.rsm)|*.rsm";
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					if (dlg.SafeFileName.Contains(".ezs") || dlg.SafeFileName.Contains(".rss"))
					{
						this.UpdateStatus("Load spectrum data.", false);
						this.m_spectrumData = new SpectrumData();
						this.m_spectrumData.LoadData(dlg.FileName);
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
						this.UpdateChart();
						this.UpdateSpectrumImageChart();
						this.Update3DChart();
						this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length / 2];
						this.chart_spectrum.ViewXY.Bands[0].MinLimit = this.m_spectrumData.m_dXAxisData[0];
						this.chart_spectrum.ViewXY.Bands[0].MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
						this.chart_spectrum.ViewXY.Bands[0].ValueBegin = this.m_spectrumData.m_dXAxisData[0];
						this.chart_spectrum.ViewXY.Bands[0].ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowSize - 1];
						this.chart_spectrum.ViewXY.Bands[0].Visible = true;
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						this.hScrollBar_2DKineticIndex.ValueChanged -= this.hScrollBar_2DKineticIndex_ValueChanged;
						this.hScrollBar_imageKineticIndex.ValueChanged -= this.hScrollBar_imageKineticIndex_ValueChanged;
						this.hScrollBar_3DKineticIndex.ValueChanged -= this.hScrollBar_3DKineticIndex_ValueChanged;
						this.vScrollBar_2DPixelIndex.ValueChanged -= this.vScrollBar_2DPixelIndex_ValueChanged;
						this.vScrollBar_3DPixelIndex.ValueChanged -= this.vScrollBar_3DPixelIndex_ValueChanged;
						this.hScrollBar_2DKineticIndex.Value = 0;
						this.hScrollBar_imageKineticIndex.Value = 0;
						this.hScrollBar_3DKineticIndex.Value = 0;
						this.vScrollBar_2DPixelIndex.Value = 0;
						this.vScrollBar_3DPixelIndex.Value = 0;
						this.hScrollBar_2DKineticIndex.ValueChanged += this.hScrollBar_2DKineticIndex_ValueChanged;
						this.hScrollBar_imageKineticIndex.ValueChanged += this.hScrollBar_imageKineticIndex_ValueChanged;
						this.hScrollBar_3DKineticIndex.ValueChanged += this.hScrollBar_3DKineticIndex_ValueChanged;
						this.vScrollBar_2DPixelIndex.ValueChanged += this.vScrollBar_2DPixelIndex_ValueChanged;
						this.vScrollBar_3DPixelIndex.ValueChanged += this.vScrollBar_3DPixelIndex_ValueChanged;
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
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = false;
							break;
						case Constants.DATA_TYPE.IMAGE:
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Maximum = this.m_spectrumData.m_iYPixels - 1;
							this.vScrollBar_3DPixelIndex.Maximum = this.m_spectrumData.m_iYPixels - 1;
							break;
						case Constants.DATA_TYPE.MULTI_TRACK:
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Maximum = this.m_spectrumData.m_iTrackCount - 1;
							this.vScrollBar_3DPixelIndex.Maximum = this.m_spectrumData.m_iTrackCount - 1;
							break;
						case Constants.DATA_TYPE.KINETIC_SINGLE:
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							break;
						case Constants.DATA_TYPE.KINETIC_IMAGE:
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Maximum = this.m_spectrumData.m_iYPixels - 1;
							this.vScrollBar_3DPixelIndex.Maximum = this.m_spectrumData.m_iYPixels - 1;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							break;
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Maximum = this.m_spectrumData.m_iTrackCount - 1;
							this.vScrollBar_3DPixelIndex.Maximum = this.m_spectrumData.m_iTrackCount - 1;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_spectrumData.m_iKineticCount - 1;
							break;
						case Constants.DATA_TYPE.Z_SCANNING:
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							break;
						}
						this.tabControl_mainArea.SelectedIndex = 0;
						this.pn_spectrumTool.Enabled = true;
						this.UpdateStatus("Sepctrum data loaded.", false);
					}
					else
					{
						this.UpdateStatus("Load mapping data.", false);
						this.m_mappingData = new MappingData();
						this.m_mappingData.LoadData(dlg.FileName);
						for (int i = 0; i < 3; i++)
						{
							this.m_mappingData.AddROI(0, 0, 0, true);
							this.m_listMapRoiViewControl[i].SetRoi(this, this.m_mappingData, ref this.m_listMapRoiViewControl, ref this.m_mappingData.m_listRois, i);
						}
						this.m_mappingData.UpdateData();
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						switch (this.m_mappingData.m_sysParam.m_calibration.m_unit)
						{
						case SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH:
							this.toolStripComboBox_xAxisUnit.SelectedIndex = 0;
							break;
						case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
							this.toolStripComboBox_xAxisUnit.SelectedIndex = 1;
							break;
						case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
							this.toolStripComboBox_xAxisUnit.SelectedIndex = 2;
							break;
						case SysParam.Calibration.CALIBRATION_UNIT.INDEX:
							this.toolStripComboBox_xAxisUnit.Enabled = false;
							break;
						}
						this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
						LineSeriesCursor lineSeriesCursor = this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0];
						lineSeriesCursor.PositionChanged -= this.map_cursor_PositionChanged;
						lineSeriesCursor.ValueAtXAxis = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapCrosshairPos];
						lineSeriesCursor.PositionChanged += this.map_cursor_PositionChanged;
						Band band = this.chart_mapSingleSpectrum.ViewXY.Bands[0];
						band.ValuesChanged -= this.map_band_ValuesChanged;
						band.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						band.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						band.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
						band.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
						band.ValuesChanged += this.map_band_ValuesChanged;
						Band band2 = this.chart_mapAccumSpectrum.ViewXY.Bands[0];
						band2.ValuesChanged -= this.map_band_ValuesChanged;
						band2.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						band2.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						band2.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
						band2.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
						band2.ValuesChanged += this.map_band_ValuesChanged;
						for (int j = 0; j < this.m_mappingData.m_listRois.Count; j++)
						{
							Band bandSingle = this.chart_mapSingleSpectrum.ViewXY.Bands[j + 1];
							bandSingle.ValuesChanged -= this.map_band_ValuesChanged;
							bandSingle.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
							bandSingle.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
							if (bandSingle.ValueBegin == (double)this.m_iMapWindowStart && bandSingle.ValueEnd == (double)this.m_iMapWindowEnd)
							{
								bandSingle.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
								bandSingle.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
							}
							else
							{
								bandSingle.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iStartIdx];
								bandSingle.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iEndIdx];
							}
							bandSingle.ValuesChanged += this.map_band_ValuesChanged;
							Band bandAccum = this.chart_mapAccumSpectrum.ViewXY.Bands[j + 1];
							bandAccum.ValuesChanged -= this.map_band_ValuesChanged;
							bandAccum.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
							bandAccum.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
							if (bandSingle.ValueBegin == (double)this.m_iMapWindowStart && bandSingle.ValueEnd == (double)this.m_iMapWindowEnd)
							{
								bandAccum.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
								bandAccum.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
							}
							else
							{
								bandAccum.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iStartIdx];
								bandAccum.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iEndIdx];
							}
							bandAccum.ValuesChanged += this.map_band_ValuesChanged;
						}
						this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].ValueChanged -= this.map_constantLine_ValueChanged;
						this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = double.MaxValue;
						this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].ValueChanged += this.map_constantLine_ValueChanged;
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
						this.UpdateMapSingleChart();
						this.UpdateMapAccumChart();
						this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
						this.m_mappingData.m_listRois[0].m_minColor = Color.Black;
						this.m_mappingData.m_listRois[0].m_maxColor = Color.Red;
						this.m_mappingData.m_listRois[1].m_minColor = Color.Black;
						this.m_mappingData.m_listRois[1].m_maxColor = Color.Green;
						this.m_mappingData.m_listRois[2].m_minColor = Color.Black;
						this.m_mappingData.m_listRois[2].m_maxColor = Color.Blue;
						for (int k = 0; k < this.m_mappingData.m_listRois.Count; k++)
						{
							this.m_mappingData.UpdateROI(k, this.m_mappingData.m_listRois[k].m_iStartIdx, this.m_mappingData.m_listRois[k].m_iEndIdx, this.m_iSelectedPosZ, 0);
						}
						this.UpdateMapROIImage(0);
						this.UpdateMapMergedImage();
						this.tabControl_mainArea.SelectedIndex = 1;
						this.UpdateStatus("Mapping data loaded.", false);
						this.tabPage_mapping.Enabled = true;
						if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeStage)
						{
							this.pn_mappingAreaSetting.Enabled = false;
						}
						this.pn_mappingDataSetting.Enabled = true;
						this.pn_mappingRoiColorSetting.Enabled = true;
						this.vScrollBar_mapDepth.Minimum = 0;
						this.vScrollBar_mapDepth.Maximum = this.m_mappingData.m_iMapSizeZ - 1;
						this.vScrollBar_mapDepth.Value = 0;
						if (this.m_mappingData.m_bmpOrg != null)
						{
							this.m_bmpMapOpticalImage = (Bitmap)this.m_mappingData.m_bmpOrg.Clone();
							this.UpdateMapOpticalImage();
						}
						if (this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_2D)
						{
							this.ckb_stackView.Enabled = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001E4BC File Offset: 0x0001C6BC
		private void tile_fileSave_Click(object sender, EventArgs e)
		{
			this.UpdateLog("File save");
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning || this.m_bIsProcessMapping)
			{
				MessageBox.Show("During acquisition can not save data.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			try
			{
				SaveFileDialog dlg = new SaveFileDialog();
				string strUserComment = this.tbx_userComment.Text;
				if (strUserComment == "")
				{
					strUserComment = null;
				}
				if (this.tabControl_mainArea.SelectedIndex == 0)
				{
					dlg.Filter = "RAON-Spec Spectrum File | *.rss";
					dlg.DefaultExt = "rss";
					dlg.AddExtension = true;
					if (dlg.ShowDialog() == DialogResult.OK)
					{
						if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points == null || this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount == 0)
						{
							MessageBox.Show("There is no data to save.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							this.m_spectrumData.SaveData(dlg.FileName, strUserComment);
						}
					}
				}
				else
				{
					dlg.Filter = "RAON-Spec Mapping File | *.rsm";
					dlg.DefaultExt = "rsm";
					dlg.AddExtension = true;
					if (dlg.ShowDialog() == DialogResult.OK)
					{
						if (this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
						{
							MessageBox.Show("There is no data to save.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							this.m_mappingData.SaveData(dlg.FileName, strUserComment);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0001E67C File Offset: 0x0001C87C
		private void tile_exportData_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Export data");
			try
			{
				if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning || this.m_bIsProcessMapping)
				{
					MessageBox.Show("During acquisition can not save data.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					SaveFileDialog dlg = new SaveFileDialog();
					if (this.tabControl_mainArea.SelectedIndex == 0)
					{
						dlg.Filter = "Text File (*.txt) | *.txt|CSV File (*.csv)|*.csv";
						dlg.AddExtension = true;
						if (dlg.ShowDialog() == DialogResult.OK)
						{
							if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points == null || this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount == 0)
							{
								MessageBox.Show("There is no data to save.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							else
							{
								this.m_spectrumData.ExportData(dlg.FileName, this.ckb_exportWithHeaderData.Checked);
							}
						}
					}
					else
					{
						dlg.Filter = "Text File (*.txt) | *.txt|CSV File (*.csv)|*.csv";
						dlg.AddExtension = true;
						if (dlg.ShowDialog() == DialogResult.OK)
						{
							if (this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
							{
								MessageBox.Show("There is no data to save.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
							else
							{
								this.m_mappingData.ExportData(dlg.FileName, this.ckb_exportWithHeaderData.Checked);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0001E820 File Offset: 0x0001CA20
		private void tile_record_Click(object sender, EventArgs e)
		{
			if (!this.m_bIsRecording)
			{
				string strFileName = Environment.CurrentDirectory + "\\";
				if (new DirectoryInfo(this.m_sysParam.m_strSnapshotPath).Exists)
				{
					strFileName = this.m_sysParam.m_strSnapshotPath;
				}
				strFileName = string.Concat(new string[]
				{
					strFileName,
					DateTime.Now.Hour.ToString(),
					"_",
					DateTime.Now.Minute.ToString(),
					"_",
					DateTime.Now.Second.ToString(),
					".avi"
				});
				int iCodec = VideoWriter.Fourcc('X', 'V', 'I', 'D');
				this.m_videoWriter = new VideoWriter(strFileName, iCodec, 15, base.Size, true);
				this.m_bIsRecording = true;
				this.timer_record.Interval = 66;
				this.timer_record.Enabled = true;
				this.timer_record.Start();
				this.tile_record.Text = "Stop";
				return;
			}
			this.m_bIsRecording = false;
			this.timer_record.Stop();
			this.timer_record.Enabled = false;
			Constants.Delay(33);
			this.tile_record.Text = "Record";
			this.m_videoWriter.Dispose();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0001E97C File Offset: 0x0001CB7C
		private void timer_record_Tick(object sender, EventArgs e)
		{
			using (Bitmap bmp = new Bitmap(base.Width, base.Height))
			{
				using (Graphics g = Graphics.FromImage(bmp))
				{
					g.CopyFromScreen(base.Location, Point.Empty, base.Size);
					MainForm.CURSORINFO pci;
					pci.cbSize = Marshal.SizeOf(typeof(MainForm.CURSORINFO));
					if (MainForm.GetCursorInfo(out pci) && pci.flags == 1)
					{
						MainForm.DrawIcon(g.GetHdc(), pci.ptScreenPos.x, pci.ptScreenPos.y, pci.hCursor);
						g.ReleaseHdc();
					}
					using (Image<Bgr, byte> img = new Image<Bgr, byte>(bmp))
					{
						this.m_videoWriter.Write(img.Mat);
					}
				}
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0001EA70 File Offset: 0x0001CC70
		private void timer_ccdTempCheck_Tick(object sender, EventArgs e)
		{
			try
			{
				if (!this.m_bIsAcquiringSingle && !this.m_bIsAcquiringRealTime && !this.m_bIsScanning && !this.m_bIsProcessMapping && !this.m_bIsAutoCalibration)
				{
					int iTemperature = 0;
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.GetCurrentTemperature(ref iTemperature);
							if (this.m_sysParam.m_andorEM.m_iTargetTemperature - 1 <= iTemperature && iTemperature <= this.m_sysParam.m_andorEM.m_iTargetTemperature + 1)
							{
								this.lb_temperature.ForeColor = Color.Green;
							}
							else
							{
								this.lb_temperature.ForeColor = Color.Red;
							}
						}
					}
					else
					{
						this.m_andorIdusControl.GetCurrentTemperature(ref iTemperature);
						if (this.m_sysParam.m_andorIdus.m_iTargetTemperature - 1 <= iTemperature && iTemperature <= this.m_sysParam.m_andorIdus.m_iTargetTemperature + 1)
						{
							this.lb_temperature.ForeColor = Color.Green;
						}
						else
						{
							this.lb_temperature.ForeColor = Color.Red;
						}
					}
					this.lb_temperature.Text = iTemperature.ToString();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0001EBDC File Offset: 0x0001CDDC
		public void UpdateStatus(string strMsg = null, bool bIsShow = false)
		{
			if (this.m_bIsInitialized)
			{
				if (bIsShow)
				{
					if (this.m_statusForm != null && !this.m_statusForm.IsDisposed)
					{
						this.m_statusForm.SetStatus(strMsg);
					}
					else
					{
						this.m_statusForm = new StatusForm(strMsg);
						this.m_statusForm.Owner = this;
						this.m_statusForm.Show();
					}
				}
				else if (this.m_statusForm != null)
				{
					this.m_statusForm.Close();
					this.m_statusForm.Dispose();
					this.m_statusForm = null;
				}
				base.Invoke(new Action(delegate()
				{
					this.lb_status.Text = strMsg;
				}));
			}
			Application.DoEvents();
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001EC9C File Offset: 0x0001CE9C
		public void UpdateLog(string strMsg)
		{
			try
			{
				File.AppendAllText(string.Concat(new string[]
				{
					Environment.CurrentDirectory,
					"\\Log_",
					DateTime.Now.Year.ToString(),
					DateTime.Now.Month.ToString(),
					DateTime.Now.Day.ToString(),
					".txt"
				}), DateTime.Now.ToString() + strMsg + Environment.NewLine);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001ED48 File Offset: 0x0001CF48
		private void tile_saveConfig_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Save config");
			try
			{
				SaveFileDialog dlg = new SaveFileDialog();
				dlg.Filter = "RAON-Spec Configuration File | *.ini";
				dlg.DefaultExt = "ini";
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					this.m_sysParam.SaveParam(dlg.FileName);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		private void tile_changeConfig_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog dlg = new OpenFileDialog();
				dlg.Filter = "RAON-Spec Configuration File | *.ini";
				dlg.DefaultExt = "ini";
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					SysParam _sysParam = (SysParam)this.m_sysParam.Clone();
					this.m_sysParam.LoadParam(dlg.FileName);
					_sysParam._ccdType = this.m_sysParam._ccdType;
					this.tabPage_spectroCcdControl.Controls.RemoveAt(0);
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl = new AndorEMCCDControl(this, this.m_sysParam._ccdType, this.m_sysParam);
							this.m_andorEMControl.Dock = DockStyle.Fill;
							this.tabPage_spectroCcdControl.Controls.Add(this.m_andorEMControl);
							if (this.m_andorEMControl.Initialize())
							{
								this.m_andorEMControl.UpdateParameter(false);
								this.m_andorEMControl.EnableControl(true);
								this.m_bIsInitializeSpectroCcd = true;
								this.m_spectrumData.m_dXAxisData = new double[this.m_sysParam.m_andorEM.m_iXPixels];
								this.m_spectrumData.m_dYAxisData = new double[this.m_sysParam.m_andorEM.m_iXPixels];
								for (int i = 0; i < this.m_sysParam.m_andorEM.m_iXPixels; i++)
								{
									this.m_spectrumData.m_dXAxisData[i] = (double)i;
								}
								this.m_spectrumData.m_iXPixels = this.m_sysParam.m_andorEM.m_iXPixels;
								this.m_spectrumData.m_iYPixels = this.m_sysParam.m_andorEM.m_iYPixels;
								this.chart_spectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorEM.m_iXPixels / 2);
								this.chart_spectrum.ViewXY.Bands[0].MinLimit = 0.0;
								this.chart_spectrum.ViewXY.Bands[0].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
								this.chart_spectrum.ViewXY.Bands[0].ValueBegin = 0.0;
								this.chart_spectrum.ViewXY.Bands[0].ValueEnd = 49.0;
								this.m_mappingData.m_spectrumData = (SpectrumData)this.m_spectrumData.Clone();
								this.chart_mapSingleSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_mapAccumSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorEM.m_iXPixels);
								this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorEM.m_iXPixels / 2);
								for (int j = 0; j < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; j++)
								{
									this.chart_mapAccumSpectrum.ViewXY.Bands[j].MinLimit = 0.0;
									this.chart_mapAccumSpectrum.ViewXY.Bands[j].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
									this.chart_mapAccumSpectrum.ViewXY.Bands[j].ValueBegin = 0.0;
									this.chart_mapAccumSpectrum.ViewXY.Bands[j].ValueEnd = 49.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[j].MinLimit = 0.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[j].MaxLimit = (double)(this.m_sysParam.m_andorEM.m_iXPixels - 1);
									this.chart_mapSingleSpectrum.ViewXY.Bands[j].ValueBegin = 0.0;
									this.chart_mapSingleSpectrum.ViewXY.Bands[j].ValueEnd = 49.0;
								}
								this.timer_ccdTempCheck.Enabled = true;
								this.UpdateLog("Spectroscopy ccd initialized.");
							}
							else
							{
								this.m_andorEMControl.EnableControl(false);
								this.m_bIsInitializeSpectroCcd = false;
								this.timer_ccdTempCheck.Enabled = false;
								this.pn_spectrumAcquisition.Enabled = false;
								this.UpdateLog("Spectroscopy ccd initialization failed.");
							}
						}
					}
					else
					{
						this.m_andorIdusControl = new AndorCCDControl(this, this.m_sysParam._ccdType, this.m_sysParam);
						this.m_andorIdusControl.Dock = DockStyle.Fill;
						this.tabPage_spectroCcdControl.Controls.Add(this.m_andorIdusControl);
						if (this.m_andorIdusControl.Initialize())
						{
							this.m_andorIdusControl.UpdateParameter(false);
							this.m_andorIdusControl.EnableControl(true);
							this.m_bIsInitializeSpectroCcd = true;
							this.m_spectrumData.m_dXAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
							this.m_spectrumData.m_dYAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
							for (int k = 0; k < this.m_sysParam.m_andorIdus.m_iXPixels; k++)
							{
								this.m_spectrumData.m_dXAxisData[k] = (double)k;
							}
							this.m_spectrumData.m_iXPixels = this.m_sysParam.m_andorIdus.m_iXPixels;
							this.m_spectrumData.m_iYPixels = this.m_sysParam.m_andorIdus.m_iYPixels;
							this.chart_spectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
							this.chart_spectrum.ViewXY.Bands[0].MinLimit = 0.0;
							this.chart_spectrum.ViewXY.Bands[0].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
							this.chart_spectrum.ViewXY.Bands[0].ValueBegin = 0.0;
							this.chart_spectrum.ViewXY.Bands[0].ValueEnd = 49.0;
							this.m_mappingData.m_spectrumData = (SpectrumData)this.m_spectrumData.Clone();
							this.chart_mapSingleSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_mapAccumSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
							this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
							for (int l = 0; l < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; l++)
							{
								this.chart_mapAccumSpectrum.ViewXY.Bands[l].MinLimit = 0.0;
								this.chart_mapAccumSpectrum.ViewXY.Bands[l].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
								this.chart_mapAccumSpectrum.ViewXY.Bands[l].ValueBegin = 0.0;
								this.chart_mapAccumSpectrum.ViewXY.Bands[l].ValueEnd = 49.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[l].MinLimit = 0.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[l].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
								this.chart_mapSingleSpectrum.ViewXY.Bands[l].ValueBegin = 0.0;
								this.chart_mapSingleSpectrum.ViewXY.Bands[l].ValueEnd = 49.0;
							}
							this.timer_ccdTempCheck.Enabled = true;
							this.UpdateLog("Spectroscopy ccd initialized.");
						}
						else
						{
							this.m_andorIdusControl.EnableControl(false);
							this.m_bIsInitializeSpectroCcd = false;
							this.timer_ccdTempCheck.Enabled = false;
							this.pn_spectrumAcquisition.Enabled = false;
							this.UpdateLog("Spectroscopy ccd initialization failed.");
						}
					}
					this.tabPage_imageCcdControl.Controls.RemoveAt(0);
					if (this.m_sysParam._imgCcdType == SysParam.IMG_CCD_TYPE.MIGHTEX)
					{
						this.m_mightexCcdControl = new MightexCCDControl(this, this.m_sysParam);
						this.m_mightexCcdControl.Dock = DockStyle.Fill;
						this.tabPage_imageCcdControl.Controls.Add(this.m_mightexCcdControl);
						if (this.m_mightexCcdControl.InitDevice() != 0)
						{
							this.m_mightexCcdControl.SetCameraWorkMode(SysParam.Mightex.CAM_WORKMODE.VIDEO);
							this.m_mightexCcdControl.AddCameraToWorkingSet(1);
							this.m_mightexCcdControl.StartCameraEngine(base.Handle);
							this.m_mightexCcdControl.SetParameter();
							Thread.Sleep(200);
							this.m_mightexCcdControl.EnableControl(true);
							this.m_bIsInitializeImageCcd = true;
							this.m_loadingForm.SetStatus("Imaging ccd initialized.", 5, 14);
							this.UpdateLog("Imaging ccd initialized.");
						}
						else
						{
							this.m_mightexCcdControl.EnableControl(false);
							this.m_bIsInitializeImageCcd = false;
							this.pn_opticalImageAcquisition.Enabled = false;
							this.m_loadingForm.SetStatus("Imaging ccd initialization failed.", 5, 14);
							this.UpdateLog("Imaging ccd initialization failed.");
						}
					}
					bool flag = false;
					int iSelectedGrating = _sysParam.m_calibration.m_iSelectedGrating;
					int iSelectedGrating2 = this.m_sysParam.m_calibration.m_iSelectedGrating;
					this.cbx_pinHole.SelectedIndexChanged -= this.cbx_pinHole_SelectedIndexChanged;
					this.cbx_pinHole.SelectedIndex = this.m_sysParam.m_motor.m_iCurrentPinHole;
					this.cbx_pinHole.SelectedIndexChanged += this.cbx_pinHole_SelectedIndexChanged;
					if (flag)
					{
						this.m_motorControl.LedOnOff(true);
						this.ResetXCalibration();
						this.m_motorControl.LedOnOff(false);
						this.XCalibration();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0001F944 File Offset: 0x0001DB44
		private void tile_loadConfig_Click(object sender, EventArgs e)
		{
			bool bIsInitializeSpectroCcd = this.m_bIsInitializeSpectroCcd;
			this.UpdateLog("Load config");
			this.UpdateStatus("Load config file", false);
			OpenFileDialog dlg = new OpenFileDialog();
			dlg.Filter = "Solis Config File | *.cfg";
			dlg.DefaultExt = "cfg";
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.UpdateStatus("Initialize spectroscopy ccd", true);
				this.tabPage_spectroCcdControl.Controls.Clear();
				this.m_andorIdusControl = new AndorCCDControl(this, SysParam.CCD_TYPE.ANDOR_IDUS, this.m_sysParam);
				this.m_andorIdusControl.Dock = DockStyle.Fill;
				this.tabPage_spectroCcdControl.Controls.Add(this.m_andorIdusControl);
				if (this.m_andorIdusControl.Initialize())
				{
					this.m_andorIdusControl.UpdateParameter(false);
					this.m_andorIdusControl.EnableControl(true);
					this.m_bIsInitializeSpectroCcd = true;
					this.m_spectrumData.m_dXAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
					this.m_spectrumData.m_dYAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
					for (int i = 0; i < this.m_sysParam.m_andorIdus.m_iXPixels; i++)
					{
						this.m_spectrumData.m_dXAxisData[i] = (double)i;
					}
					this.m_spectrumData.m_iXPixels = this.m_sysParam.m_andorIdus.m_iXPixels;
					this.m_spectrumData.m_iYPixels = this.m_sysParam.m_andorIdus.m_iYPixels;
					this.chart_spectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
					this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
					this.chart_spectrum.ViewXY.Bands[0].MinLimit = 0.0;
					this.chart_spectrum.ViewXY.Bands[0].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
					this.chart_spectrum.ViewXY.Bands[0].ValueBegin = 0.0;
					this.chart_spectrum.ViewXY.Bands[0].ValueEnd = 49.0;
					this.m_mappingData.m_spectrumData = (SpectrumData)this.m_spectrumData.Clone();
					this.chart_mapSingleSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
					this.chart_mapAccumSpectrum.ViewXY.XAxes[0].SetRange(0.0, (double)this.m_sysParam.m_andorIdus.m_iXPixels);
					this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = (double)(this.m_sysParam.m_andorIdus.m_iXPixels / 2);
					for (int j = 0; j < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; j++)
					{
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].MinLimit = 0.0;
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].ValueBegin = 0.0;
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].ValueEnd = 49.0;
						this.chart_mapSingleSpectrum.ViewXY.Bands[j].MinLimit = 0.0;
						this.chart_mapSingleSpectrum.ViewXY.Bands[j].MaxLimit = (double)(this.m_sysParam.m_andorIdus.m_iXPixels - 1);
						this.chart_mapSingleSpectrum.ViewXY.Bands[j].ValueBegin = 0.0;
						this.chart_mapSingleSpectrum.ViewXY.Bands[j].ValueEnd = 49.0;
					}
					this.timer_ccdTempCheck.Enabled = true;
					this.pn_spectrumAcquisition.Enabled = true;
					this.UpdateLog("Spectroscopy ccd initialized.");
					this.UpdateStatus("Spectroscopy ccd initialized.", false);
					IniFile ini = new IniFile(dlg.FileName);
					string section = "Spectrograph";
					string key = "Wavelength";
					string value = ini.ReadValue(section, key);
					double.Parse(value);
					key = "RayleighWavelength";
					value = ini.ReadValue(section, key);
					double dRayleigh = double.Parse(value);
					this.m_spectrumData.m_sysParam.m_calibration.m_dCurrentRayleigh = dRayleigh;
					this.m_mappingData.m_sysParam.m_calibration.m_dCurrentRayleigh = dRayleigh;
					section = "Calibration";
					key = "Coefficients";
					value = ini.ReadValue(section, key);
					string[] strTokens = value.Split(new char[]
					{
						','
					});
					double[] dCoefficients = new double[strTokens.Length];
					for (int k = 0; k < strTokens.Length; k++)
					{
						dCoefficients[k] = double.Parse(strTokens[k]);
					}
					double[] dXAxisData = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
					for (int l = 0; l < this.m_sysParam.m_andorIdus.m_iXPixels; l++)
					{
						dXAxisData[l] = (double)l;
					}
					for (int m = 0; m < this.m_sysParam.m_andorIdus.m_iXPixels; m++)
					{
						double dX = 0.0;
						int iSqr = 0;
						for (int n = 0; n < dCoefficients.Length - 1; n++)
						{
							dX += dCoefficients[n] * Math.Pow(dXAxisData[m], (double)iSqr);
							iSqr++;
						}
						dXAxisData[m] = dX;
					}
					key = "XDataType";
					value = ini.ReadValue(section, key);
					if (!(value == "2"))
					{
						if (value == "3")
						{
							this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT;
							this.m_spectrumData.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT;
						}
					}
					else
					{
						this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH;
						this.m_spectrumData.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH;
					}
					SysParam.Calibration.CALIBRATION_UNIT unit = this.m_sysParam.m_calibration.m_unit;
					if (unit != SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH && unit == SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT)
					{
						for (int i2 = 0; i2 < dXAxisData.Length; i2++)
						{
							dXAxisData[i2] = Math.Pow(10.0, 7.0) * (1.0 / dRayleigh - 1.0 / dXAxisData[i2]);
						}
					}
					for (int i3 = 0; i3 < dXAxisData.Length; i3++)
					{
						dXAxisData[i3] = Math.Round(dXAxisData[i3], 2);
					}
					this.m_dMapXAxisData = new double[dXAxisData.Length];
					Array.Copy(dXAxisData, this.m_dMapXAxisData, dXAxisData.Length);
					this.m_spectrumData.SetXAxisData(dXAxisData);
					this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
					this.toolStripComboBox_xAxisUnit.SelectedIndex = (int)this.m_sysParam.m_calibration.m_unit;
					this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
					this.UpdateLog("Spectroscopy ccd initialized.");
					this.UpdateStatus("Spectroscopy ccd initialized.", false);
				}
				else
				{
					this.m_andorIdusControl.EnableControl(false);
					this.m_bIsInitializeSpectroCcd = false;
					this.timer_ccdTempCheck.Enabled = false;
					this.pn_spectrumAcquisition.Enabled = false;
					this.UpdateLog("Spectroscopy ccd initialization failed.");
					this.UpdateStatus("Spectroscopy ccd initialization failed.", false);
				}
				if (this.m_bIsInitializeSpectroCcd && this.m_bIsInitializeStage)
				{
					this.tabPage_mapping.Enabled = true;
					this.tile_mapStart.Enabled = true;
					this.pn_mappingAreaSetting.Enabled = true;
					this.pn_mappingDataSetting.Enabled = true;
					this.pn_mappingRoiColorSetting.Enabled = true;
					this.pn_scanning.Enabled = true;
					this.rbtn_hrsScanning.Enabled = false;
					this.rbtn_spectrumScanning.Enabled = false;
					this.rbtn_zScanning.Checked = true;
					this.rbtn_multiPointsScanning.Enabled = true;
				}
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000201D4 File Offset: 0x0001E3D4
		private void tile_disconnectCCD_Click(object sender, EventArgs e)
		{
			if (this.m_bIsInitializeSpectroCcd)
			{
				this.UpdateLog("Disconnect spectroscopy ccd");
				this.UpdateStatus("Disconnect spectroscopy ccd", false);
				if (this.m_andorIdusControl.Finalize(false))
				{
					this.timer_ccdTempCheck.Stop();
					this.timer_ccdTempCheck.Enabled = false;
					this.m_andorIdusControl.EnableControl(false);
					this.tile_mapStart.Enabled = false;
					this.pn_mappingAreaSetting.Enabled = false;
					this.pn_mappingDataSetting.Enabled = false;
					this.pn_mappingRoiColorSetting.Enabled = false;
					this.pn_spectrumAcquisition.Enabled = false;
					this.UpdateLog("Spectroscopy ccd disconnected.");
					this.UpdateStatus("Spectroscopy ccd disconnected.", false);
				}
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00020288 File Offset: 0x0001E488
		public void UpdateProgress(int iMax, int iValue)
		{
			if (this.pbar_progress.InvokeRequired)
			{
				MainForm.delUpdateProgress del = new MainForm.delUpdateProgress(this.UpdateProgress);
				this.pbar_progress.Invoke(del, new object[]
				{
					iMax,
					iValue
				});
			}
			else
			{
				this.pbar_progress.Maximum = iMax;
				this.pbar_progress.Value = iValue;
			}
			if (this.btn_startScanning.InvokeRequired)
			{
				MainForm.delUpdateProgress del2 = new MainForm.delUpdateProgress(this.UpdateProgress);
				this.pbar_progress.Invoke(del2, new object[]
				{
					iMax,
					iValue
				});
			}
			else if (!this.m_bIsScanning)
			{
				this.btn_startScanning.Text = "Start";
			}
			if (this.btn_playImageCcd.InvokeRequired)
			{
				MainForm.delUpdateProgress del3 = new MainForm.delUpdateProgress(this.UpdateProgress);
				this.btn_playImageCcd.Invoke(del3, new object[]
				{
					iMax,
					iValue
				});
				return;
			}
			if (this.m_bIsScanning)
			{
				this.btn_playImageCcd.Text = "Play";
				this.btn_AutoShutterNDFilter.Enabled = false;
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000203AC File Offset: 0x0001E5AC
		public void UpdateMostRecentData(int[] iDataBuffer)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime)
			{
				this.m_spectrumData.m_iKineticCount = 1;
				this.m_spectrumData.SetSysParam(this.m_sysParam);
				if (this.toolStripComboBox_xAxisUnit.SelectedIndex != -1)
				{
					this.m_spectrumData.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.toolStripComboBox_xAxisUnit.SelectedIndex;
				}
				this.m_spectrumData.SetYAxisData(iDataBuffer);
				for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
				{
					this.m_spectrumData.UpdateROI(i, this.m_spectrumData.m_listRois[i].m_iStartIdx, this.m_spectrumData.m_listRois[i].m_iEndIdx, 0, 0);
				}
				if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub && this.ckb_backSub.Checked)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
				}
				else if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
				}
				else if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.UpdateROI();
				return;
			}
			if (!this.m_bIsScanning)
			{
				bool bIsProcessMapping = this.m_bIsProcessMapping;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00020508 File Offset: 0x0001E708
		private void UpdateChart()
		{
			try
			{
				if (this.chart_spectrum.InvokeRequired)
				{
					MainForm.delUpdateChart del = new MainForm.delUpdateChart(this.UpdateChart);
					this.chart_spectrum.Invoke(del);
				}
				else
				{
					this.chart_spectrum.BeginUpdate();
					int iPixelIdx = 0;
					if (this.chart_spectrum.ViewXY.PointLineSeries.Count > 1)
					{
						for (int i = 1; i < this.chart_spectrum.ViewXY.PointLineSeries.Count; i++)
						{
							this.chart_spectrum.ViewXY.PointLineSeries.RemoveAt(i);
							i--;
						}
					}
					this.chart_spectrum.ViewXY.PointLineSeries[0].Clear();
					PointLineSeries series = this.chart_spectrum.ViewXY.PointLineSeries[0];
					new SampleDataSeries();
					switch (this.m_spectrumData.m_dataType)
					{
					case Constants.DATA_TYPE.SINGLE:
					case Constants.DATA_TYPE.SPECTRUM_SCANNING:
					case Constants.DATA_TYPE.HRS_SCANNING:
					case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						series.AddPoints(this.m_spectrumData.m_dXAxisData, this.m_spectrumData.m_dYAxisData, false);
						break;
					case Constants.DATA_TYPE.IMAGE:
					case Constants.DATA_TYPE.MULTI_TRACK:
					{
						iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
						Array.Copy(this.m_spectrumData.m_dYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
						series.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
						break;
					}
					case Constants.DATA_TYPE.KINETIC_SINGLE:
					case Constants.DATA_TYPE.Z_SCANNING:
					{
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
						Array.Copy(this.m_spectrumData.m_dYAxisData, iKineticIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
						series.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
						break;
					}
					case Constants.DATA_TYPE.KINETIC_IMAGE:
					{
						iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
						Array.Copy(this.m_spectrumData.m_dYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
						series.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
						break;
					}
					case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
					{
						iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
						Array.Copy(this.m_spectrumData.m_dYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iTrackCount * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
						series.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
						break;
					}
					}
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
					switch (this.m_chartUpdateType)
					{
					case Constants.CHART_UPDATE_TYPE.FIND_PEAK:
						this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
						{
							double[] dYAxisData = new double[this.chart_spectrum.ViewXY.PointLineSeries[0].Points.Length];
							for (int j = 0; j < dYAxisData.Length; j++)
							{
								dYAxisData[j] = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[j].Y;
							}
							List<double> listX = null;
							List<double> listY = null;
							this.m_spectrumData.FindPeak(this.m_spectrumData.m_dXAxisData, dYAxisData, this.m_spectrumData.m_analysisParam.m_iMaxPeakCount, this.m_spectrumData.m_analysisParam.m_iPeakInterval, ref listX, ref listY);
							for (int k = 0; k < listX.Count; k++)
							{
								EventMarkerTitle title = new EventMarkerTitle(this.chart_spectrum.ViewXY.PointLineSeries[0]);
								title.Color = Color.White;
								title.Text = listX[k].ToString();
								title.HorizontalAlign = AlignmentHorizontal.Center;
								title.VerticalAlign = AlignmentVertical.Top;
								SeriesEventMarker marker = new SeriesEventMarker(this.chart_spectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.AtYValue, listX[k], listY[k], title);
								marker.HorizontalPosition = SeriesEventMarkerHorizontalPosition.AtXValue;
								marker.MouseInteraction = false;
								this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker);
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.BACKGROUND:
						if (this.m_spectrumData.m_analysisParam.m_listPeakPos != null && this.m_spectrumData.m_analysisParam.m_listPeakPos.Count != 0)
						{
							bool bExist = true;
							for (int l = 0; l < this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; l++)
							{
								if (this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[l].XValue != this.chart_spectrum.ViewXY.PointLineSeries[0].Points[this.m_spectrumData.m_analysisParam.m_listPeakPos[l]].X)
								{
									bExist = false;
									break;
								}
							}
							if (!bExist)
							{
								this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
							}
						}
						if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
						{
							switch (this.m_spectrumData.m_analysisParam.m_backSubMethod)
							{
							default:
								if (this.m_spectrumData.BackgroundSubtraction(this.m_spectrumData.m_analysisParam))
								{
									PointLineSeries background = new PointLineSeries(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
									background.Title.Text = "Background";
									background.PointsVisible = false;
									background.MouseInteraction = false;
									background.LineStyle.Color = Color.Orange;
									background.LineStyle.Width = 1f;
									background.CursorTrackEnabled = false;
									switch (this.m_spectrumData.m_dataType)
									{
									case Constants.DATA_TYPE.SINGLE:
									case Constants.DATA_TYPE.SPECTRUM_SCANNING:
									case Constants.DATA_TYPE.HRS_SCANNING:
									case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
										background.AddPoints(this.m_spectrumData.m_dXAxisData, this.m_spectrumData.m_dBackground, false);
										this.chart_spectrum.ViewXY.PointLineSeries.Add(background);
										break;
									case Constants.DATA_TYPE.IMAGE:
									case Constants.DATA_TYPE.MULTI_TRACK:
									{
										double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
										Array.Copy(this.m_spectrumData.m_dBackground, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
										background.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
										this.chart_spectrum.ViewXY.PointLineSeries.Add(background);
										break;
									}
									case Constants.DATA_TYPE.KINETIC_SINGLE:
									case Constants.DATA_TYPE.Z_SCANNING:
									{
										int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
										double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
										Array.Copy(this.m_spectrumData.m_dBackground, iKineticIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
										background.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
										this.chart_spectrum.ViewXY.PointLineSeries.Add(background);
										break;
									}
									case Constants.DATA_TYPE.KINETIC_IMAGE:
									{
										iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
										int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
										double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
										Array.Copy(this.m_spectrumData.m_dBackground, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
										background.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
										this.chart_spectrum.ViewXY.PointLineSeries.Add(background);
										break;
									}
									case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
									{
										iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
										int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
										double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
										Array.Copy(this.m_spectrumData.m_dBackground, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iTrackCount * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
										background.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
										this.chart_spectrum.ViewXY.PointLineSeries.Add(background);
										break;
									}
									}
								}
								break;
							}
						}
						else
						{
							for (int m = 0; m < this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; m++)
							{
								this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[m].Visible = false;
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.BACK_SUB:
						this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
						{
							this.m_spectrumData.BackgroundSubtraction(this.m_spectrumData.m_analysisParam);
							this.chart_spectrum.ViewXY.PointLineSeries[0].Clear();
							switch (this.m_spectrumData.m_dataType)
							{
							case Constants.DATA_TYPE.SINGLE:
							case Constants.DATA_TYPE.SPECTRUM_SCANNING:
							case Constants.DATA_TYPE.HRS_SCANNING:
							case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, this.m_spectrumData.m_dCorrectedYAxisData, false);
								break;
							case Constants.DATA_TYPE.IMAGE:
							case Constants.DATA_TYPE.MULTI_TRACK:
							{
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dCorrectedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_SINGLE:
							case Constants.DATA_TYPE.Z_SCANNING:
							{
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dCorrectedYAxisData, iKineticIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_IMAGE:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dCorrectedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dCorrectedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iTrackCount * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.SMOOTH_VIEW:
						this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_spectrumData.m_analysisParam.m_bEnableSmooth)
						{
							this.m_spectrumData.Smoothing(this.m_spectrumData.m_analysisParam);
							PointLineSeries smoothed = new PointLineSeries(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
							smoothed.Title.Text = "Smoothed";
							smoothed.PointsVisible = false;
							smoothed.MouseInteraction = false;
							smoothed.LineStyle.Color = Color.Orange;
							smoothed.LineStyle.Width = 1f;
							smoothed.CursorTrackEnabled = false;
							switch (this.m_spectrumData.m_dataType)
							{
							case Constants.DATA_TYPE.SINGLE:
							case Constants.DATA_TYPE.SPECTRUM_SCANNING:
							case Constants.DATA_TYPE.HRS_SCANNING:
							case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
								smoothed.AddPoints(this.m_spectrumData.m_dXAxisData, this.m_spectrumData.m_dSmoothedYAxisData, false);
								this.chart_spectrum.ViewXY.PointLineSeries.Add(smoothed);
								break;
							case Constants.DATA_TYPE.IMAGE:
							case Constants.DATA_TYPE.MULTI_TRACK:
							{
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								smoothed.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								this.chart_spectrum.ViewXY.PointLineSeries.Add(smoothed);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_SINGLE:
							case Constants.DATA_TYPE.Z_SCANNING:
							{
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iKineticIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								smoothed.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								this.chart_spectrum.ViewXY.PointLineSeries.Add(smoothed);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_IMAGE:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								smoothed.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								this.chart_spectrum.ViewXY.PointLineSeries.Add(smoothed);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iTrackCount * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								smoothed.AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								this.chart_spectrum.ViewXY.PointLineSeries.Add(smoothed);
								break;
							}
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.SMOOTH:
						this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_spectrumData.m_analysisParam.m_bEnableSmooth)
						{
							this.m_spectrumData.Smoothing(this.m_spectrumData.m_analysisParam);
							this.chart_spectrum.ViewXY.PointLineSeries[0].Clear();
							switch (this.m_spectrumData.m_dataType)
							{
							case Constants.DATA_TYPE.SINGLE:
							case Constants.DATA_TYPE.SPECTRUM_SCANNING:
							case Constants.DATA_TYPE.HRS_SCANNING:
							case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, this.m_spectrumData.m_dSmoothedYAxisData, false);
								break;
							case Constants.DATA_TYPE.IMAGE:
							case Constants.DATA_TYPE.MULTI_TRACK:
							{
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_SINGLE:
							case Constants.DATA_TYPE.Z_SCANNING:
							{
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iKineticIdx * this.m_spectrumData.m_dXAxisData.Length, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_IMAGE:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
							{
								iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								double[] dYAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
								Array.Copy(this.m_spectrumData.m_dSmoothedYAxisData, iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iTrackCount * iKineticIdx, dYAxisData, 0, this.m_spectrumData.m_dXAxisData.Length);
								this.chart_spectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_spectrumData.m_dXAxisData, dYAxisData, false);
								break;
							}
							}
						}
						break;
					}
					if (this.ckb_chartAutoFit.Checked)
					{
						this.chart_spectrum.ViewXY.ZoomToFit();
					}
					this.chart_spectrum.EndUpdate();
					this.cursor_PositionChanged(this.chart_spectrum.ViewXY.LineSeriesCursors[0], new PositionChangedEventArgs());
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_spectrum.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00021A04 File Offset: 0x0001FC04
		private void UpdateSpectrumImageChart()
		{
			try
			{
				if (this.chart_spectrumImage.InvokeRequired)
				{
					MainForm.delUpdateSpectrumImageChart del = new MainForm.delUpdateSpectrumImageChart(this.UpdateSpectrumImageChart);
					this.chart_opticalImage.Invoke(del);
				}
				else
				{
					this.chart_spectrumImage.BeginUpdate();
					IntensityGridSeries series = this.chart_spectrumImage.ViewXY.IntensityGridSeries[0];
					series.ContourLineType = ContourLineTypeXY.None;
					series.Optimization = IntensitySeriesOptimization.StaticData;
					series.Fill = IntensityFillStyle.Paletted;
					series.Title.Text = "Counts";
					series.LegendBoxUnits = "";
					series.LegendBoxValuesFormat = "0";
					series.MouseInteraction = true;
					series.Clear();
					series.ValueRangePalette.Steps.Clear();
					series.SetRangesXY(this.m_spectrumData.m_dXAxisData[0], this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1], 0.0, (double)this.m_spectrumData.m_iYPixels);
					IntensityPoint[,] intensityPoints = new IntensityPoint[this.m_spectrumData.m_dXAxisData.Length, this.m_spectrumData.m_iYPixels];
					if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
					{
						series.ValueRangePalette.MinValue = this.m_spectrumData.m_dYAxisData.Min();
						series.ValueRangePalette.Steps = new List<PaletteStep>();
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.Black, this.m_spectrumData.m_dCorrectedYAxisData.Min()));
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.White, this.m_spectrumData.m_dCorrectedYAxisData.Max()));
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
							for (int y = 0; y < this.m_spectrumData.m_iYPixels; y++)
							{
								for (int x = 0; x < this.m_spectrumData.m_dXAxisData.Length; x++)
								{
									intensityPoints[x, y].X = this.m_spectrumData.m_dXAxisData[x];
									intensityPoints[x, y].Y = (double)y;
									intensityPoints[x, y].Value = this.m_spectrumData.m_dCorrectedYAxisData[x];
								}
							}
							break;
						case Constants.DATA_TYPE.IMAGE:
							for (int y2 = 0; y2 < this.m_spectrumData.m_iYPixels; y2++)
							{
								for (int x2 = 0; x2 < this.m_spectrumData.m_dXAxisData.Length; x2++)
								{
									int iIdx = y2 * this.m_spectrumData.m_dXAxisData.Length + x2;
									intensityPoints[x2, y2].X = this.m_spectrumData.m_dXAxisData[x2];
									intensityPoints[x2, y2].Y = (double)y2;
									intensityPoints[x2, y2].Value = this.m_spectrumData.m_dCorrectedYAxisData[iIdx];
								}
							}
							break;
						case Constants.DATA_TYPE.MULTI_TRACK:
							for (int i = 0; i < this.m_spectrumData.m_iTrackCount; i++)
							{
								for (int y3 = this.m_spectrumData.m_iTracks[i * 2]; y3 < this.m_spectrumData.m_iTracks[i * 2 + 1]; y3++)
								{
									for (int x3 = 0; x3 < this.m_spectrumData.m_dXAxisData.Length; x3++)
									{
										int iIdx2 = i * this.m_spectrumData.m_dXAxisData.Length + x3;
										intensityPoints[x3, y3].X = this.m_spectrumData.m_dXAxisData[x3];
										intensityPoints[x3, y3].Y = (double)y3;
										intensityPoints[x3, y3].Value = this.m_spectrumData.m_dCorrectedYAxisData[iIdx2];
									}
								}
							}
							break;
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y4 = 0; y4 < this.m_spectrumData.m_iYPixels; y4++)
							{
								for (int x4 = 0; x4 < this.m_spectrumData.m_dXAxisData.Length; x4++)
								{
									int iIdx3 = iKineticIdx * this.m_spectrumData.m_dXAxisData.Length + x4;
									intensityPoints[x4, y4].X = this.m_spectrumData.m_dXAxisData[x4];
									intensityPoints[x4, y4].Y = (double)y4;
									intensityPoints[x4, y4].Value = this.m_spectrumData.m_dCorrectedYAxisData[iIdx3];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y5 = 0; y5 < this.m_spectrumData.m_iYPixels; y5++)
							{
								for (int x5 = 0; x5 < this.m_spectrumData.m_dXAxisData.Length; x5++)
								{
									int iIdx4 = y5 * this.m_spectrumData.m_dXAxisData.Length + x5 + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx;
									intensityPoints[x5, y5].X = this.m_spectrumData.m_dXAxisData[x5];
									intensityPoints[x5, y5].Y = (double)y5;
									intensityPoints[x5, y5].Value = this.m_spectrumData.m_dCorrectedYAxisData[iIdx4];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int j = 0; j < this.m_spectrumData.m_iTrackCount; j++)
							{
								for (int y6 = this.m_spectrumData.m_iTracks[j * 2]; y6 < this.m_spectrumData.m_iTracks[j * 2 + 1]; y6++)
								{
									for (int x6 = 0; x6 < this.m_spectrumData.m_dXAxisData.Length; x6++)
									{
										int iIdx5 = j * this.m_spectrumData.m_dXAxisData.Length + x6 + this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dXAxisData.Length * iKineticIdx;
										intensityPoints[x6, y6].X = this.m_spectrumData.m_dXAxisData[x6];
										intensityPoints[x6, y6].Y = (double)y6;
										intensityPoints[x6, y6].Value = this.m_spectrumData.m_dCorrectedYAxisData[iIdx5];
									}
								}
							}
							break;
						}
						}
					}
					else if (this.m_spectrumData.m_analysisParam.m_bEnableSmooth)
					{
						series.ValueRangePalette.MinValue = this.m_spectrumData.m_dYAxisData.Min();
						series.ValueRangePalette.Steps = new List<PaletteStep>();
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.Black, this.m_spectrumData.m_dSmoothedYAxisData.Min()));
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.White, this.m_spectrumData.m_dSmoothedYAxisData.Max()));
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
							for (int y7 = 0; y7 < this.m_spectrumData.m_iYPixels; y7++)
							{
								for (int x7 = 0; x7 < this.m_spectrumData.m_dXAxisData.Length; x7++)
								{
									intensityPoints[x7, y7].X = this.m_spectrumData.m_dXAxisData[x7];
									intensityPoints[x7, y7].Y = (double)y7;
									intensityPoints[x7, y7].Value = this.m_spectrumData.m_dSmoothedYAxisData[x7];
								}
							}
							break;
						case Constants.DATA_TYPE.IMAGE:
							for (int y8 = 0; y8 < this.m_spectrumData.m_iYPixels; y8++)
							{
								for (int x8 = 0; x8 < this.m_spectrumData.m_dXAxisData.Length; x8++)
								{
									int iIdx6 = y8 * this.m_spectrumData.m_dXAxisData.Length + x8;
									intensityPoints[x8, y8].X = this.m_spectrumData.m_dXAxisData[x8];
									intensityPoints[x8, y8].Y = (double)y8;
									intensityPoints[x8, y8].Value = this.m_spectrumData.m_dSmoothedYAxisData[iIdx6];
								}
							}
							break;
						case Constants.DATA_TYPE.MULTI_TRACK:
							for (int k = 0; k < this.m_spectrumData.m_iTrackCount; k++)
							{
								for (int y9 = this.m_spectrumData.m_iTracks[k * 2]; y9 < this.m_spectrumData.m_iTracks[k * 2 + 1]; y9++)
								{
									for (int x9 = 0; x9 < this.m_spectrumData.m_dXAxisData.Length; x9++)
									{
										int iIdx7 = k * this.m_spectrumData.m_dXAxisData.Length + x9;
										intensityPoints[x9, y9].X = this.m_spectrumData.m_dXAxisData[x9];
										intensityPoints[x9, y9].Y = (double)y9;
										intensityPoints[x9, y9].Value = this.m_spectrumData.m_dSmoothedYAxisData[iIdx7];
									}
								}
							}
							break;
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y10 = 0; y10 < this.m_spectrumData.m_iYPixels; y10++)
							{
								for (int x10 = 0; x10 < this.m_spectrumData.m_dXAxisData.Length; x10++)
								{
									int iIdx8 = iKineticIdx * this.m_spectrumData.m_dXAxisData.Length + x10;
									intensityPoints[x10, y10].X = this.m_spectrumData.m_dXAxisData[x10];
									intensityPoints[x10, y10].Y = (double)y10;
									intensityPoints[x10, y10].Value = this.m_spectrumData.m_dSmoothedYAxisData[iIdx8];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y11 = 0; y11 < this.m_spectrumData.m_iYPixels; y11++)
							{
								for (int x11 = 0; x11 < this.m_spectrumData.m_dXAxisData.Length; x11++)
								{
									int iIdx9 = y11 * this.m_spectrumData.m_dXAxisData.Length + x11 + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx;
									intensityPoints[x11, y11].X = this.m_spectrumData.m_dXAxisData[x11];
									intensityPoints[x11, y11].Y = (double)y11;
									intensityPoints[x11, y11].Value = this.m_spectrumData.m_dSmoothedYAxisData[iIdx9];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int l = 0; l < this.m_spectrumData.m_iTrackCount; l++)
							{
								for (int y12 = this.m_spectrumData.m_iTracks[l * 2]; y12 < this.m_spectrumData.m_iTracks[l * 2 + 1]; y12++)
								{
									for (int x12 = 0; x12 < this.m_spectrumData.m_dXAxisData.Length; x12++)
									{
										int iIdx10 = l * this.m_spectrumData.m_dXAxisData.Length + x12 + this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dXAxisData.Length * iKineticIdx;
										intensityPoints[x12, y12].X = this.m_spectrumData.m_dXAxisData[x12];
										intensityPoints[x12, y12].Y = (double)y12;
										intensityPoints[x12, y12].Value = this.m_spectrumData.m_dSmoothedYAxisData[iIdx10];
									}
								}
							}
							break;
						}
						}
					}
					else
					{
						series.ValueRangePalette.MinValue = this.m_spectrumData.m_dYAxisData.Min();
						series.ValueRangePalette.Steps = new List<PaletteStep>();
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.Black, this.m_spectrumData.m_dYAxisData.Min()));
						series.ValueRangePalette.Steps.Add(new PaletteStep(series.ValueRangePalette, Color.White, this.m_spectrumData.m_dYAxisData.Max()));
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
							for (int y13 = 0; y13 < this.m_spectrumData.m_iYPixels; y13++)
							{
								for (int x13 = 0; x13 < this.m_spectrumData.m_dXAxisData.Length; x13++)
								{
									intensityPoints[x13, y13].X = this.m_spectrumData.m_dXAxisData[x13];
									intensityPoints[x13, y13].Y = (double)y13;
									intensityPoints[x13, y13].Value = this.m_spectrumData.m_dYAxisData[x13];
								}
							}
							break;
						case Constants.DATA_TYPE.IMAGE:
							for (int y14 = 0; y14 < this.m_spectrumData.m_iYPixels; y14++)
							{
								for (int x14 = 0; x14 < this.m_spectrumData.m_dXAxisData.Length; x14++)
								{
									int iIdx11 = y14 * this.m_spectrumData.m_dXAxisData.Length + x14;
									intensityPoints[x14, y14].X = this.m_spectrumData.m_dXAxisData[x14];
									intensityPoints[x14, y14].Y = (double)y14;
									intensityPoints[x14, y14].Value = this.m_spectrumData.m_dYAxisData[iIdx11];
								}
							}
							break;
						case Constants.DATA_TYPE.MULTI_TRACK:
							for (int m = 0; m < this.m_spectrumData.m_iTrackCount; m++)
							{
								for (int y15 = this.m_spectrumData.m_iTracks[m * 2]; y15 < this.m_spectrumData.m_iTracks[m * 2 + 1]; y15++)
								{
									for (int x15 = 0; x15 < this.m_spectrumData.m_dXAxisData.Length; x15++)
									{
										int iIdx12 = m * this.m_spectrumData.m_dXAxisData.Length + x15;
										intensityPoints[x15, y15].X = this.m_spectrumData.m_dXAxisData[x15];
										intensityPoints[x15, y15].Y = (double)y15;
										intensityPoints[x15, y15].Value = this.m_spectrumData.m_dYAxisData[iIdx12];
									}
								}
							}
							break;
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y16 = 0; y16 < this.m_spectrumData.m_iYPixels; y16++)
							{
								for (int x16 = 0; x16 < this.m_spectrumData.m_dXAxisData.Length; x16++)
								{
									int iIdx13 = iKineticIdx * this.m_spectrumData.m_dXAxisData.Length + x16;
									intensityPoints[x16, y16].X = this.m_spectrumData.m_dXAxisData[x16];
									intensityPoints[x16, y16].Y = (double)y16;
									intensityPoints[x16, y16].Value = this.m_spectrumData.m_dYAxisData[iIdx13];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int y17 = 0; y17 < this.m_spectrumData.m_iYPixels; y17++)
							{
								for (int x17 = 0; x17 < this.m_spectrumData.m_dXAxisData.Length; x17++)
								{
									int iIdx14 = y17 * this.m_spectrumData.m_dXAxisData.Length + x17 + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx;
									intensityPoints[x17, y17].X = this.m_spectrumData.m_dXAxisData[x17];
									intensityPoints[x17, y17].Y = (double)y17;
									intensityPoints[x17, y17].Value = this.m_spectrumData.m_dYAxisData[iIdx14];
								}
							}
							break;
						}
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							for (int n = 0; n < this.m_spectrumData.m_iTrackCount; n++)
							{
								for (int y18 = this.m_spectrumData.m_iTracks[n * 2]; y18 < this.m_spectrumData.m_iTracks[n * 2 + 1]; y18++)
								{
									for (int x18 = 0; x18 < this.m_spectrumData.m_dXAxisData.Length; x18++)
									{
										int iIdx15 = n * this.m_spectrumData.m_dXAxisData.Length + x18 + this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dXAxisData.Length * iKineticIdx;
										intensityPoints[x18, y18].X = this.m_spectrumData.m_dXAxisData[x18];
										intensityPoints[x18, y18].Y = (double)y18;
										intensityPoints[x18, y18].Value = this.m_spectrumData.m_dYAxisData[iIdx15];
									}
								}
							}
							break;
						}
						}
					}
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
					series.Data = intensityPoints;
					this.chart_spectrumImage.ViewXY.ZoomToFit();
					int iWidth = this.chart_spectrumImage.Width - this.chart_spectrumImage.ViewXY.Margins.Left - this.chart_spectrumImage.ViewXY.Margins.Right;
					int iHeight = this.chart_spectrumImage.Height - this.chart_spectrumImage.ViewXY.Margins.Top - this.chart_spectrumImage.ViewXY.Margins.Bottom;
					float num = (float)iWidth / (float)iHeight;
					float fImgAspect = (float)this.m_spectrumData.m_dXAxisData.Length / (float)this.m_spectrumData.m_iYPixels;
					if (num > fImgAspect)
					{
						double dDispWidth = (double)iHeight * (double)this.m_spectrumData.m_dXAxisData.Length / (double)this.m_spectrumData.m_iYPixels;
						double dG = (double)this.m_spectrumData.m_dXAxisData.Length * (double)iWidth / dDispWidth;
						this.chart_spectrumImage.ViewXY.XAxes[0].SetRange(-dG / 2.0, dG / 2.0);
						this.chart_spectrumImage.ViewXY.YAxes[0].SetRange(0.0, (double)this.m_spectrumData.m_iYPixels);
					}
					else
					{
						double dDispHeight = (double)iWidth * (double)this.m_spectrumData.m_iYPixels / (double)this.m_spectrumData.m_dXAxisData.Length;
						double dG2 = (double)this.m_spectrumData.m_iYPixels * (double)iHeight / dDispHeight;
						this.chart_spectrumImage.ViewXY.XAxes[0].SetRange(this.m_spectrumData.m_dXAxisData[0], this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1]);
						this.chart_spectrumImage.ViewXY.YAxes[0].SetRange(-dG2 / 2.0, dG2 / 2.0);
					}
					this.chart_spectrumImage.EndUpdate();
					this.chart_spectrumImage.ViewXY.LegendBoxes[0].AutoSize = false;
					this.chart_spectrumImage.ViewXY.LegendBoxes[0].Height = this.chart_spectrumImage.Height - this.chart_spectrumImage.ViewXY.Margins.Bottom;
					this.chart_spectrumImage.ViewXY.LegendBoxes[0].Width = 80;
					this.chart_spectrumImage.ViewXY.LegendBoxes[0].Offset.Y = -20;
					this.chart_spectrumImage.ViewXY.Margins = new Padding(this.chart_spectrumImage.ViewXY.Margins.Left, this.chart_spectrumImage.ViewXY.Margins.Top, this.chart_spectrumImage.ViewXY.LegendBoxes[0].Width + 5, this.chart_spectrumImage.ViewXY.Margins.Bottom);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_spectrumImage.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00022F7C File Offset: 0x0002117C
		private void Update3DChart()
		{
			try
			{
				if (this.chart_3dSpectrum.InvokeRequired)
				{
					MainForm.delUpdate3DChart del = new MainForm.delUpdate3DChart(this.Update3DChart);
					this.chart_3dSpectrum.Invoke(del);
				}
				else
				{
					this.chart_3dSpectrum.BeginUpdate();
					this.chart_3dSpectrum.View3D.PointLineSeries3D.Clear();
					this.chart_3dSpectrum.View3D.XAxisPrimary3D.SetRange(this.m_spectrumData.m_dXAxisData[0], this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1]);
					PointLineSeries3D[] pointLineSerieses = null;
					if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
					{
						this.chart_3dSpectrum.View3D.YAxisPrimary3D.SetRange(this.m_spectrumData.m_dCorrectedYAxisData.Min(), this.m_spectrumData.m_dCorrectedYAxisData.Max());
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						{
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x = 0; x < this.m_spectrumData.m_dXAxisData.Length; x++)
							{
								points[x].X = this.m_spectrumData.m_dXAxisData[x];
								points[x].Y = this.m_spectrumData.m_dCorrectedYAxisData[x];
								points[x].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.IMAGE:
						case Constants.DATA_TYPE.MULTI_TRACK:
						{
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x2 = 0; x2 < this.m_spectrumData.m_dXAxisData.Length; x2++)
							{
								int iIdx = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + x2;
								points[x2].X = this.m_spectrumData.m_dXAxisData[x2];
								points[x2].Y = this.m_spectrumData.m_dCorrectedYAxisData[iIdx];
								points[x2].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int i = 0; i < this.m_spectrumData.m_iKineticCount; i++)
							{
								pointLineSerieses[i] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[i].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[i].LineStyle.Width = 1f;
								pointLineSerieses[i].PointsVisible = false;
								pointLineSerieses[i].LineVisible = true;
								pointLineSerieses[i].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[i].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x3 = 0; x3 < this.m_spectrumData.m_dXAxisData.Length; x3++)
								{
									int iIdx2 = i * this.m_spectrumData.m_dXAxisData.Length + x3;
									points[x3].X = this.m_spectrumData.m_dXAxisData[x3];
									points[x3].Y = this.m_spectrumData.m_dCorrectedYAxisData[iIdx2];
									points[x3].Z = (double)i * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[i].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int j = 0; j < this.m_spectrumData.m_iKineticCount; j++)
							{
								pointLineSerieses[j] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[j].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[j].LineStyle.Width = 1f;
								pointLineSerieses[j].PointsVisible = false;
								pointLineSerieses[j].LineVisible = true;
								pointLineSerieses[j].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[j].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								int iOffset = 0;
								if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_IMAGE)
								{
									iOffset = this.m_spectrumData.m_iYPixels;
								}
								else if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_MULTI_TRACK)
								{
									iOffset = this.m_spectrumData.m_iTrackCount;
								}
								for (int x4 = 0; x4 < this.m_spectrumData.m_dXAxisData.Length; x4++)
								{
									int iIdx3 = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * iOffset * j + x4;
									points[x4].X = this.m_spectrumData.m_dXAxisData[x4];
									points[x4].Y = this.m_spectrumData.m_dCorrectedYAxisData[iIdx3];
									points[x4].Z = (double)j * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[j].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dScanningZStep, (double)this.m_spectrumData.m_iScanningCount * this.m_spectrumData.m_dScanningZStep);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iScanningCount];
							for (int k = 0; k < this.m_spectrumData.m_iScanningCount; k++)
							{
								pointLineSerieses[k] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[k].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[k].LineStyle.Width = 1f;
								pointLineSerieses[k].PointsVisible = false;
								pointLineSerieses[k].LineVisible = true;
								pointLineSerieses[k].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[k].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x5 = 0; x5 < this.m_spectrumData.m_dXAxisData.Length; x5++)
								{
									int iIdx4 = k * this.m_spectrumData.m_dXAxisData.Length + x5;
									points[x5].X = this.m_spectrumData.m_dXAxisData[x5];
									points[x5].Y = this.m_spectrumData.m_dCorrectedYAxisData[iIdx4];
									points[x5].Z = (double)k * this.m_spectrumData.m_dScanningZStep;
								}
								pointLineSerieses[k].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						}
						for (int l = 0; l < pointLineSerieses.Length; l++)
						{
							this.chart_3dSpectrum.View3D.PointLineSeries3D.Add(pointLineSerieses[l]);
						}
					}
					else if (this.m_spectrumData.m_analysisParam.m_bEnableSmooth)
					{
						this.chart_3dSpectrum.View3D.YAxisPrimary3D.SetRange(this.m_spectrumData.m_dSmoothedYAxisData.Min(), this.m_spectrumData.m_dSmoothedYAxisData.Max());
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						{
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x6 = 0; x6 < this.m_spectrumData.m_dXAxisData.Length; x6++)
							{
								points[x6].X = this.m_spectrumData.m_dXAxisData[x6];
								points[x6].Y = this.m_spectrumData.m_dSmoothedYAxisData[x6];
								points[x6].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.IMAGE:
						case Constants.DATA_TYPE.MULTI_TRACK:
						{
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x7 = 0; x7 < this.m_spectrumData.m_dXAxisData.Length; x7++)
							{
								int iIdx5 = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + x7;
								points[x7].X = this.m_spectrumData.m_dXAxisData[x7];
								points[x7].Y = this.m_spectrumData.m_dSmoothedYAxisData[iIdx5];
								points[x7].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int m = 0; m < this.m_spectrumData.m_iKineticCount; m++)
							{
								pointLineSerieses[m] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[m].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[m].LineStyle.Width = 1f;
								pointLineSerieses[m].PointsVisible = false;
								pointLineSerieses[m].LineVisible = true;
								pointLineSerieses[m].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[m].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x8 = 0; x8 < this.m_spectrumData.m_dXAxisData.Length; x8++)
								{
									int iIdx6 = m * this.m_spectrumData.m_dXAxisData.Length + x8;
									points[x8].X = this.m_spectrumData.m_dXAxisData[x8];
									points[x8].Y = this.m_spectrumData.m_dSmoothedYAxisData[iIdx6];
									points[x8].Z = (double)(m * 10);
									points[x8].Z = (double)m * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[m].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int n = 0; n < this.m_spectrumData.m_iKineticCount; n++)
							{
								pointLineSerieses[n] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[n].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[n].LineStyle.Width = 1f;
								pointLineSerieses[n].PointsVisible = false;
								pointLineSerieses[n].LineVisible = true;
								pointLineSerieses[n].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[n].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								int iOffset2 = 0;
								if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_IMAGE)
								{
									iOffset2 = this.m_spectrumData.m_iYPixels;
								}
								else if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_MULTI_TRACK)
								{
									iOffset2 = this.m_spectrumData.m_iTrackCount;
								}
								for (int x9 = 0; x9 < this.m_spectrumData.m_dXAxisData.Length; x9++)
								{
									int iIdx7 = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * iOffset2 * n + x9;
									points[x9].X = this.m_spectrumData.m_dXAxisData[x9];
									points[x9].Y = this.m_spectrumData.m_dSmoothedYAxisData[iIdx7];
									points[x9].Z = (double)n * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[n].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dScanningZStep, (double)this.m_spectrumData.m_iScanningCount * this.m_spectrumData.m_dScanningZStep);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iScanningCount];
							for (int i2 = 0; i2 < this.m_spectrumData.m_iScanningCount; i2++)
							{
								pointLineSerieses[i2] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[i2].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[i2].LineStyle.Width = 1f;
								pointLineSerieses[i2].PointsVisible = false;
								pointLineSerieses[i2].LineVisible = true;
								pointLineSerieses[i2].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[i2].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x10 = 0; x10 < this.m_spectrumData.m_dXAxisData.Length; x10++)
								{
									int iIdx8 = i2 * this.m_spectrumData.m_dXAxisData.Length + x10;
									points[x10].X = this.m_spectrumData.m_dXAxisData[x10];
									points[x10].Y = this.m_spectrumData.m_dSmoothedYAxisData[iIdx8];
									points[x10].Z = (double)i2 * this.m_spectrumData.m_dScanningZStep;
								}
								pointLineSerieses[i2].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						}
						for (int i3 = 0; i3 < pointLineSerieses.Length; i3++)
						{
							this.chart_3dSpectrum.View3D.PointLineSeries3D.Add(pointLineSerieses[i3]);
						}
					}
					else
					{
						this.chart_3dSpectrum.View3D.YAxisPrimary3D.SetRange(this.m_spectrumData.m_dYAxisData.Min(), this.m_spectrumData.m_dYAxisData.Max());
						switch (this.m_spectrumData.m_dataType)
						{
						case Constants.DATA_TYPE.SINGLE:
						case Constants.DATA_TYPE.SPECTRUM_SCANNING:
						case Constants.DATA_TYPE.HRS_SCANNING:
						case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						{
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x11 = 0; x11 < this.m_spectrumData.m_dXAxisData.Length; x11++)
							{
								points[x11].X = this.m_spectrumData.m_dXAxisData[x11];
								points[x11].Y = this.m_spectrumData.m_dYAxisData[x11];
								points[x11].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.IMAGE:
						case Constants.DATA_TYPE.MULTI_TRACK:
						{
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0, 1.0);
							pointLineSerieses = new PointLineSeries3D[]
							{
								new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary)
							};
							pointLineSerieses[0].LineStyle.Color = Color.RoyalBlue;
							pointLineSerieses[0].LineStyle.Width = 1f;
							pointLineSerieses[0].PointsVisible = false;
							pointLineSerieses[0].LineVisible = true;
							pointLineSerieses[0].LineStyle.AntiAliasing = LineAntialias.None;
							pointLineSerieses[0].LineStyle.LineOptimization = LineOptimization.Hairline;
							SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
							for (int x12 = 0; x12 < this.m_spectrumData.m_dXAxisData.Length; x12++)
							{
								int iIdx9 = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + x12;
								points[x12].X = this.m_spectrumData.m_dXAxisData[x12];
								points[x12].Y = this.m_spectrumData.m_dYAxisData[iIdx9];
								points[x12].Z = 0.0;
							}
							pointLineSerieses[0].Points = points;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_SINGLE:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int i4 = 0; i4 < this.m_spectrumData.m_iKineticCount; i4++)
							{
								pointLineSerieses[i4] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[i4].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[i4].LineStyle.Width = 1f;
								pointLineSerieses[i4].PointsVisible = false;
								pointLineSerieses[i4].LineVisible = true;
								pointLineSerieses[i4].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[i4].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x13 = 0; x13 < this.m_spectrumData.m_dXAxisData.Length; x13++)
								{
									int iIdx10 = i4 * this.m_spectrumData.m_dXAxisData.Length + x13;
									points[x13].X = this.m_spectrumData.m_dXAxisData[x13];
									points[x13].Y = this.m_spectrumData.m_dYAxisData[iIdx10];
									points[x13].Z = (double)i4 * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[i4].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.KINETIC_IMAGE:
						case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dKineticCycleTime, (double)this.m_spectrumData.m_iKineticCount * this.m_spectrumData.m_dKineticCycleTime);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iKineticCount];
							for (int i5 = 0; i5 < this.m_spectrumData.m_iKineticCount; i5++)
							{
								pointLineSerieses[i5] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[i5].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[i5].LineStyle.Width = 1f;
								pointLineSerieses[i5].PointsVisible = false;
								pointLineSerieses[i5].LineVisible = true;
								pointLineSerieses[i5].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[i5].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								int iOffset3 = 0;
								if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_IMAGE)
								{
									iOffset3 = this.m_spectrumData.m_iYPixels;
								}
								else if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.KINETIC_MULTI_TRACK)
								{
									iOffset3 = this.m_spectrumData.m_iTrackCount;
								}
								for (int x14 = 0; x14 < this.m_spectrumData.m_dXAxisData.Length; x14++)
								{
									int iIdx11 = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * iOffset3 * i5 + x14;
									points[x14].X = this.m_spectrumData.m_dXAxisData[x14];
									points[x14].Y = this.m_spectrumData.m_dYAxisData[iIdx11];
									points[x14].Z = (double)i5 * this.m_spectrumData.m_dKineticCycleTime;
								}
								pointLineSerieses[i5].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						case Constants.DATA_TYPE.Z_SCANNING:
						{
							int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.SetRange(-1.0 * this.m_spectrumData.m_dScanningZStep, (double)this.m_spectrumData.m_iScanningCount * this.m_spectrumData.m_dScanningZStep);
							pointLineSerieses = new PointLineSeries3D[this.m_spectrumData.m_iScanningCount];
							for (int i6 = 0; i6 < this.m_spectrumData.m_iScanningCount; i6++)
							{
								pointLineSerieses[i6] = new PointLineSeries3D(this.chart_3dSpectrum.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								pointLineSerieses[i6].LineStyle.Color = Color.RoyalBlue;
								pointLineSerieses[i6].LineStyle.Width = 1f;
								pointLineSerieses[i6].PointsVisible = false;
								pointLineSerieses[i6].LineVisible = true;
								pointLineSerieses[i6].LineStyle.AntiAliasing = LineAntialias.None;
								pointLineSerieses[i6].LineStyle.LineOptimization = LineOptimization.Hairline;
								SeriesPoint3D[] points = new SeriesPoint3D[this.m_spectrumData.m_dXAxisData.Length];
								for (int x15 = 0; x15 < this.m_spectrumData.m_dXAxisData.Length; x15++)
								{
									int iIdx12 = i6 * this.m_spectrumData.m_dXAxisData.Length + x15;
									points[x15].X = this.m_spectrumData.m_dXAxisData[x15];
									points[x15].Y = this.m_spectrumData.m_dYAxisData[iIdx12];
									points[x15].Z = (double)i6 * this.m_spectrumData.m_dScanningZStep;
								}
								pointLineSerieses[i6].Points = points;
							}
							pointLineSerieses[iKineticIdx].LineStyle.Color = Color.OrangeRed;
							break;
						}
						}
						for (int i7 = 0; i7 < pointLineSerieses.Length; i7++)
						{
							this.chart_3dSpectrum.View3D.PointLineSeries3D.Add(pointLineSerieses[i7]);
						}
					}
					switch (this.m_spectrumData.m_xAxisUnit)
					{
					case Constants.XAXIS_UNIT.WAVELENGTH:
						this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Text = "Wavelength (nm)";
						break;
					case Constants.XAXIS_UNIT.RAMAN_SHIFT:
						this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Text = "Raman shift (cm-1)";
						break;
					case Constants.XAXIS_UNIT.ELECTRONVOLT:
						this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Text = "Electronvolt (eV)";
						break;
					case Constants.XAXIS_UNIT.INDEX:
						this.chart_3dSpectrum.View3D.XAxisPrimary3D.Title.Text = "Index";
						break;
					}
					Constants.DATA_TYPE dataType = this.m_spectrumData.m_dataType;
					if (dataType - Constants.DATA_TYPE.KINETIC_SINGLE > 2)
					{
						if (dataType == Constants.DATA_TYPE.Z_SCANNING)
						{
							this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.Text = "Depth (㎛)";
						}
					}
					else
					{
						this.chart_3dSpectrum.View3D.ZAxisPrimary3D.Title.Text = "Time (s)";
					}
					this.chart_3dSpectrum.EndUpdate();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_3dSpectrum.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00024AB8 File Offset: 0x00022CB8
		private void UpdateROI()
		{
			try
			{
				if (this.listView_roiList.InvokeRequired)
				{
					MainForm.delUpdateROI del = new MainForm.delUpdateROI(this.UpdateROI);
					this.listView_roiList.Invoke(del);
				}
				else if (this.listView_arithmetic.InvokeRequired)
				{
					MainForm.delUpdateROI del2 = new MainForm.delUpdateROI(this.UpdateROI);
					this.listView_arithmetic.Invoke(del2);
				}
				else
				{
					this.listView_roiList.Groups.Clear();
					this.listView_roiList.Items.Clear();
					this.listView_arithmetic.Groups.Clear();
					this.listView_arithmetic.Items.Clear();
					if (this.m_spectrumData.m_listRois != null && this.m_spectrumData.m_listRois.Count != 0)
					{
						int iIdx = 0;
						ListViewGroup[] listViewGroups = new ListViewGroup[this.m_spectrumData.m_listRois.Count];
						ListViewItem[] listViewItems = new ListViewItem[this.m_spectrumData.m_listRois.Count * 4];
						for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
						{
							listViewGroups[iIdx] = new ListViewGroup(this.m_spectrumData.m_listRois[i].m_strRoiName, this.m_spectrumData.m_listRois[i].m_strRoiName);
							listViewItems[iIdx * 4] = new ListViewItem("");
							listViewItems[iIdx * 4].ForeColor = Color.White;
							listViewItems[iIdx * 4 + 1] = new ListViewItem("");
							listViewItems[iIdx * 4 + 1].ForeColor = Color.White;
							listViewItems[iIdx * 4 + 2] = new ListViewItem("");
							listViewItems[iIdx * 4 + 2].ForeColor = Color.White;
							listViewItems[iIdx * 4 + 3] = new ListViewItem("");
							listViewItems[iIdx * 4 + 3].ForeColor = Color.White;
							listViewItems[iIdx * 4].SubItems.Add("Maximum");
							listViewItems[iIdx * 4].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dMaxValue.ToString());
							listViewItems[iIdx * 4 + 1].SubItems.Add("FWHM");
							listViewItems[iIdx * 4 + 1].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dFwhm.ToString());
							listViewItems[iIdx * 4 + 2].SubItems.Add("Integration");
							listViewItems[iIdx * 4 + 2].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dIntegral.ToString());
							switch (this.m_spectrumData.m_xAxisUnit)
							{
							case Constants.XAXIS_UNIT.WAVELENGTH:
								listViewItems[iIdx * 4 + 3].SubItems.Add("Wavelength");
								listViewItems[iIdx * 4 + 3].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dWavelength.ToString() + " ㎚");
								break;
							case Constants.XAXIS_UNIT.RAMAN_SHIFT:
								listViewItems[iIdx * 4 + 3].SubItems.Add("Raman Shift");
								listViewItems[iIdx * 4 + 3].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dWavelength.ToString() + " ㎝-1");
								break;
							case Constants.XAXIS_UNIT.ELECTRONVOLT:
								listViewItems[iIdx * 4 + 3].SubItems.Add("Electron Volt");
								listViewItems[iIdx * 4 + 3].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dWavelength.ToString() + " eV");
								break;
							case Constants.XAXIS_UNIT.INDEX:
								listViewItems[iIdx * 4 + 3].SubItems.Add("Index");
								listViewItems[iIdx * 4 + 3].SubItems.Add(this.m_spectrumData.m_listRois[i].m_dWavelength.ToString() + " px");
								break;
							}
							listViewItems[iIdx * 4].Group = listViewGroups[iIdx];
							listViewItems[iIdx * 4 + 1].Group = listViewGroups[iIdx];
							listViewItems[iIdx * 4 + 2].Group = listViewGroups[iIdx];
							listViewItems[iIdx * 4 + 3].Group = listViewGroups[iIdx];
							iIdx++;
						}
						this.listView_roiList.Groups.AddRange(listViewGroups);
						this.listView_roiList.Items.AddRange(listViewItems);
						ListViewItem[] listViewItemsArithmetic = new ListViewItem[5];
						ListViewGroup listViewGroups2 = new ListViewGroup("Arithmetic", "Arithmetic : " + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_strRoiName + " | " + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_strRoiName);
						listViewItemsArithmetic[0] = new ListViewItem("");
						listViewItemsArithmetic[0].ForeColor = Color.White;
						listViewItemsArithmetic[1] = new ListViewItem("Peak");
						listViewItemsArithmetic[1].ForeColor = Color.White;
						listViewItemsArithmetic[2] = new ListViewItem("FWHM");
						listViewItemsArithmetic[2].ForeColor = Color.White;
						listViewItemsArithmetic[3] = new ListViewItem("Integration");
						listViewItemsArithmetic[3].ForeColor = Color.White;
						switch (this.m_spectrumData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.WAVELENGTH:
							listViewItemsArithmetic[4] = new ListViewItem("Wavelength");
							break;
						case Constants.XAXIS_UNIT.RAMAN_SHIFT:
							listViewItemsArithmetic[4] = new ListViewItem("Raman Shift");
							break;
						case Constants.XAXIS_UNIT.ELECTRONVOLT:
							listViewItemsArithmetic[4] = new ListViewItem("Electron Volt");
							break;
						case Constants.XAXIS_UNIT.INDEX:
							listViewItemsArithmetic[4] = new ListViewItem("Index");
							break;
						}
						listViewItemsArithmetic[4].ForeColor = Color.White;
						listViewItemsArithmetic[0].SubItems.Add("Addition");
						listViewItemsArithmetic[0].SubItems.Add("Subtraction");
						listViewItemsArithmetic[0].SubItems.Add("Multiplication");
						listViewItemsArithmetic[0].SubItems.Add("Division");
						listViewItemsArithmetic[1].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dMaxValue + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dMaxValue).ToString());
						listViewItemsArithmetic[1].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dMaxValue - this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dMaxValue).ToString());
						listViewItemsArithmetic[1].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dMaxValue * this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dMaxValue).ToString());
						listViewItemsArithmetic[1].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dMaxValue / this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dMaxValue).ToString());
						listViewItemsArithmetic[2].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dFwhm + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dFwhm).ToString());
						listViewItemsArithmetic[2].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dFwhm - this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dFwhm).ToString());
						listViewItemsArithmetic[2].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dFwhm * this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dFwhm).ToString());
						listViewItemsArithmetic[2].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dFwhm / this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dFwhm).ToString());
						listViewItemsArithmetic[3].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dIntegral + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dIntegral).ToString());
						listViewItemsArithmetic[3].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dIntegral - this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dIntegral).ToString());
						listViewItemsArithmetic[3].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dIntegral * this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dIntegral).ToString());
						listViewItemsArithmetic[3].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dIntegral / this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dIntegral).ToString());
						listViewItemsArithmetic[4].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_iMaxIdx] + this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_iMaxIdx]).ToString());
						listViewItemsArithmetic[4].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_iMaxIdx] - this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_iMaxIdx]).ToString());
						listViewItemsArithmetic[4].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_iMaxIdx] * this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_iMaxIdx]).ToString());
						listViewItemsArithmetic[4].SubItems.Add((this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI1].m_iMaxIdx] / this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_dXAxisData[this.m_spectrumData.m_listRois[this.m_spectrumData.m_arithmeticParam.m_iROI2].m_iMaxIdx]).ToString());
						listViewItemsArithmetic[0].Group = listViewGroups2;
						listViewItemsArithmetic[1].Group = listViewGroups2;
						listViewItemsArithmetic[2].Group = listViewGroups2;
						listViewItemsArithmetic[3].Group = listViewGroups2;
						listViewItemsArithmetic[4].Group = listViewGroups2;
						this.listView_arithmetic.Groups.Add(listViewGroups2);
						this.listView_arithmetic.Items.AddRange(listViewItemsArithmetic);
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x000258EC File Offset: 0x00023AEC
		private void UpdateSnapshot(int iScrollPos, int iType)
		{
			if (this.pn_snapshotList.InvokeRequired)
			{
				MainForm.delUpdateSnapshot del = new MainForm.delUpdateSnapshot(this.UpdateSnapshot);
				this.pn_snapshotList.Invoke(del, new object[]
				{
					iScrollPos,
					iType
				});
				return;
			}
			this.pn_snapshotList.Controls.Clear();
			this.pn_snapshotList.SuspendLayout();
			for (int i = 0; i < this.m_listSnapshot.Count; i++)
			{
				this.pn_snapshotList.Controls.Add(this.m_listSnapshot[i]);
				this.m_listSnapshot[i].Top = 4 + i * this.m_listSnapshot[i].Height;
			}
			this.pn_snapshotList.ResumeLayout();
			this.pn_snapshotList.AutoScrollPosition = new Point(Math.Abs(this.pn_snapshotList.AutoScrollPosition.X), this.m_listSnapshot.Count * (this.m_listSnapshot[0].Height - 10));
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00025A00 File Offset: 0x00023C00
		private void AcquireSingle()
		{
			this.m_bIsAcqDone = false;
			for (;;)
			{
				try
				{
					if (this.m_bIsAcquiringSingle)
					{
						int[] iDataBuffer = null;
						SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
							}
						}
						else if (!this.m_andorIdusControl.AcquireSingle(ref iDataBuffer))
						{
						}
						if (this.m_bIsAcquiringSingle)
						{
							this.m_spectrumData.m_iKineticCount = this.m_iOrgKineticCount;
							this.m_spectrumData.SetSysParam(this.m_sysParam);
							if (this.toolStripComboBox_xAxisUnit.SelectedIndex != -1)
							{
								this.m_spectrumData.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.toolStripComboBox_xAxisUnit.SelectedIndex;
							}
							this.m_spectrumData.m_acqTime = DateTime.Now;
							this.m_spectrumData.SetYAxisData(iDataBuffer);
							for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
							{
								this.m_spectrumData.UpdateROI(i, this.m_spectrumData.m_listRois[i].m_iStartIdx, this.m_spectrumData.m_listRois[i].m_iEndIdx, 0, 0);
							}
							if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub && this.ckb_backSub.Checked)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
							}
							else if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
							}
							else if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
							}
							else
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
							}
							this.UpdateChart();
							this.UpdateSpectrumImageChart();
							this.Update3DChart();
							this.UpdateROI();
							this.m_bIsAcquiringSingle = false;
							continue;
						}
					}
				}
				catch (Exception ex)
				{
					this.m_bIsAcqDone = true;
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.EnableControl(true);
						switch (this.m_sysParam.m_andorEM.m_readoutMode)
						{
						case SysParam.AndorEM.READOUT_MODE.FVB:
						case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
							if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
							{
								this.hScrollBar_2DKineticIndex.Enabled = true;
								this.vScrollBar_2DPixelIndex.Enabled = false;
								this.hScrollBar_imageKineticIndex.Enabled = true;
								this.hScrollBar_3DKineticIndex.Enabled = true;
								this.vScrollBar_3DPixelIndex.Enabled = false;
							}
							else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = false;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = false;
							}
							else
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = false;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = false;
							}
							break;
						case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
							if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
							{
								this.hScrollBar_2DKineticIndex.Enabled = true;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = true;
								this.hScrollBar_3DKineticIndex.Enabled = true;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							else
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							break;
						case SysParam.AndorEM.READOUT_MODE.IMAGE:
							if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
							{
								this.hScrollBar_2DKineticIndex.Enabled = true;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = true;
								this.hScrollBar_3DKineticIndex.Enabled = true;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							else
							{
								this.hScrollBar_2DKineticIndex.Enabled = false;
								this.vScrollBar_2DPixelIndex.Enabled = true;
								this.hScrollBar_imageKineticIndex.Enabled = false;
								this.hScrollBar_3DKineticIndex.Enabled = false;
								this.vScrollBar_3DPixelIndex.Enabled = true;
							}
							break;
						}
					}
				}
				else
				{
					this.m_andorIdusControl.EnableControl(true);
					switch (this.m_sysParam.m_andorIdus.m_readoutMode)
					{
					case SysParam.AndorIdus.READOUT_MODE.FVB:
					case SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = false;
						}
						else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = false;
						}
						else
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = false;
						}
						break;
					case SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						else
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						break;
					case SysParam.AndorIdus.READOUT_MODE.IMAGE:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						else
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
						}
						break;
					}
				}
				this.btn_acquireSingle.Text = "Acquire Single";
			}));
			this.m_bIsAcqDone = true;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00025C18 File Offset: 0x00023E18
		private void AcquireRealTime()
		{
			this.m_bIsAcqDone = false;
			for (;;)
			{
				try
				{
					if (this.m_bIsAcquiringRealTime)
					{
						int[] iDataBuffer = null;
						SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
							}
						}
						else if (!this.m_andorIdusControl.AcquireSingle(ref iDataBuffer))
						{
						}
						if (this.m_bIsAcquiringRealTime)
						{
							this.m_spectrumData.m_iKineticCount = this.m_iOrgKineticCount;
							this.m_spectrumData.SetSysParam(this.m_sysParam);
							if (this.toolStripComboBox_xAxisUnit.SelectedIndex != -1)
							{
								this.m_spectrumData.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.toolStripComboBox_xAxisUnit.SelectedIndex;
							}
							this.m_spectrumData.m_acqTime = DateTime.Now;
							this.m_spectrumData.SetYAxisData(iDataBuffer);
							for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
							{
								this.m_spectrumData.UpdateROI(i, this.m_spectrumData.m_listRois[i].m_iStartIdx, this.m_spectrumData.m_listRois[i].m_iEndIdx, 0, 0);
							}
							if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub && this.ckb_backSub.Checked)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
							}
							else if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
							}
							else if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
							}
							else
							{
								this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
							}
							this.UpdateChart();
							this.UpdateSpectrumImageChart();
							this.Update3DChart();
							this.UpdateROI();
							continue;
						}
					}
				}
				catch (Exception ex)
				{
					this.m_bIsAcqDone = true;
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 != SysParam.CCD_TYPE.ANDOR_EM)
					{
						return;
					}
					switch (this.m_sysParam.m_andorEM.m_readoutMode)
					{
					case SysParam.AndorEM.READOUT_MODE.FVB:
					case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = false;
							return;
						}
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = false;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						return;
					case (SysParam.AndorEM.READOUT_MODE)1:
						break;
					case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = true;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = true;
						break;
					case SysParam.AndorEM.READOUT_MODE.IMAGE:
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = true;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = true;
						return;
					default:
						return;
					}
				}
				else
				{
					switch (this.m_sysParam.m_andorIdus.m_readoutMode)
					{
					case SysParam.AndorIdus.READOUT_MODE.FVB:
					case SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = false;
							return;
						}
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = false;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = false;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						return;
					case (SysParam.AndorIdus.READOUT_MODE)1:
						break;
					case SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = true;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = true;
						return;
					case SysParam.AndorIdus.READOUT_MODE.IMAGE:
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
						{
							this.hScrollBar_2DKineticIndex.Enabled = true;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = true;
							this.hScrollBar_3DKineticIndex.Enabled = true;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
						{
							this.hScrollBar_2DKineticIndex.Enabled = false;
							this.vScrollBar_2DPixelIndex.Enabled = true;
							this.hScrollBar_imageKineticIndex.Enabled = false;
							this.hScrollBar_3DKineticIndex.Enabled = false;
							this.vScrollBar_3DPixelIndex.Enabled = true;
							return;
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = true;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = true;
						return;
					default:
						return;
					}
				}
			}));
			this.m_bIsAcqDone = true;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00025E28 File Offset: 0x00024028
		private void btn_acquireSingle_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Acquire single");
			try
			{
				if (!this.m_bIsInitializeSpectroCcd)
				{
					MessageBox.Show("Spectroscopy ccd does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (this.m_bIsProcessMapping || this.m_bIsScanning || this.m_bIsAcquiringRealTime)
				{
					MessageBox.Show("Another acquisition process is already running.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (!this.m_bIsAcquiringSingle)
				{
					if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_spectrumData.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
					{
						MessageBox.Show("After Spectrum Scanning or HRS Scanning the system need to do 'X-Calibration' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						this.m_bIsAcquiringSingle = true;
						if (this.m_bIsImageCcdAcquiring)
						{
							if (this.m_bIsOpticalImageRecording)
							{
								this.m_bIsOpticalImageRecording = false;
								this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
								this.m_opticalImageVideoWriter.Dispose();
							}
							switch (this.m_sysParam._imgCcdType)
							{
							case SysParam.IMG_CCD_TYPE.MIGHTEX:
								this.m_mightexCcdControl.StopFrameGrab();
								this.m_mightexCcdControl.FreeImageMem();
								break;
							case SysParam.IMG_CCD_TYPE.POINT_GREY:
								this.m_pointGreyCcdControl.StopGrab();
								break;
							case SysParam.IMG_CCD_TYPE.TOUPTEK:
								this.m_touptekCcdControl.StopFrameGrab();
								break;
							}
							this.m_bIsImageCcdAcquiring = false;
							this.btn_playImageCcd.Text = "Play";
							this.btn_AutoShutterNDFilter.Enabled = false;
						}
						if (this.m_motorControl != null && this.m_bIsInitializeMotor)
						{
							this.cbx_pinHole.Enabled = false;
							this.cbx_ndFilter.Enabled = false;
							this.numUpDown_ndFilter.Enabled = false;
							this.cbx_laserFilter.Enabled = false;
							this.cbx_beamSplitter.Enabled = false;
							Application.DoEvents();
							int iPulse = 0;
							this.m_motorControl.GetCurrentPos(4, ref iPulse);
							if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
							{
								this.m_motorControl.MoveHome(4);
							}
							this.m_motorControl.MoveBeamSplitter(1);
							this.cbx_pinHole.Enabled = true;
							this.cbx_ndFilter.Enabled = true;
							this.numUpDown_ndFilter.Enabled = true;
							this.cbx_laserFilter.Enabled = true;
							this.cbx_beamSplitter.Enabled = true;
							Application.DoEvents();
						}
						string strStatus = "Acquire ";
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_spectrumData.m_iKineticCount = this.m_sysParam.m_andorEM.m_iNumOfKinetic;
								this.m_spectrumData.m_iTrackCount = this.m_sysParam.m_andorEM.m_iNumOfTrack;
								this.m_spectrumData.m_iTracks = this.m_sysParam.m_andorEM.m_iTracks;
								this.m_spectrumData.m_dKineticCycleTime = (double)this.m_sysParam.m_andorEM.m_fKineticCycle;
								this.hScrollBar_2DKineticIndex.Minimum = 0;
								this.hScrollBar_2DKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_2DKineticIndex.Value = 0;
								this.hScrollBar_imageKineticIndex.Minimum = 0;
								this.hScrollBar_imageKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_imageKineticIndex.Value = 0;
								this.hScrollBar_3DKineticIndex.Minimum = 0;
								this.hScrollBar_3DKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_3DKineticIndex.Value = 0;
								switch (this.m_sysParam.m_andorEM.m_readoutMode)
								{
								case SysParam.AndorEM.READOUT_MODE.FVB:
								case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_SINGLE;
										strStatus += "Kinetic FVB data.";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
										strStatus += "Accumulated FVB data.";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
										strStatus += "FVB data.";
									}
									break;
								case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
									this.vScrollBar_2DPixelIndex.Minimum = 0;
									this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfTrack - 1;
									this.vScrollBar_2DPixelIndex.Value = 0;
									this.vScrollBar_3DPixelIndex.Minimum = 0;
									this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfTrack - 1;
									this.vScrollBar_3DPixelIndex.Value = 0;
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_MULTI_TRACK;
										strStatus += "Kinetic Multi-Track data";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
										strStatus += "Accumulated Multi-Track data";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
										strStatus += "Multi-Track data";
									}
									break;
								case SysParam.AndorEM.READOUT_MODE.IMAGE:
									this.vScrollBar_2DPixelIndex.Minimum = 0;
									this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iYPixels - 1;
									this.vScrollBar_2DPixelIndex.Value = 0;
									this.vScrollBar_3DPixelIndex.Minimum = 0;
									this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iYPixels - 1;
									this.vScrollBar_3DPixelIndex.Value = 0;
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_IMAGE;
										strStatus += "Kinetic Image data";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
										strStatus += "Accumulated Image data";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
										strStatus += "Image data";
									}
									break;
								}
								this.m_andorEMControl.EnableControl(false);
							}
						}
						else
						{
							this.m_spectrumData.m_iKineticCount = this.m_sysParam.m_andorIdus.m_iNumOfKinetic;
							this.m_spectrumData.m_iTrackCount = this.m_sysParam.m_andorIdus.m_iNumOfTrack;
							this.m_spectrumData.m_iTracks = this.m_sysParam.m_andorIdus.m_iTracks;
							this.m_spectrumData.m_dKineticCycleTime = (double)this.m_sysParam.m_andorIdus.m_fKineticCycle;
							this.hScrollBar_2DKineticIndex.Minimum = 0;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_2DKineticIndex.Value = 0;
							this.hScrollBar_imageKineticIndex.Minimum = 0;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_imageKineticIndex.Value = 0;
							this.hScrollBar_3DKineticIndex.Minimum = 0;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_3DKineticIndex.Value = 0;
							switch (this.m_sysParam.m_andorIdus.m_readoutMode)
							{
							case SysParam.AndorIdus.READOUT_MODE.FVB:
							case SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK:
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_SINGLE;
									strStatus += "Kinetic FVB data.";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
									strStatus += "Accumulated FVB data.";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
									strStatus += "FVB data.";
								}
								break;
							case SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK:
								this.vScrollBar_2DPixelIndex.Minimum = 0;
								this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfTrack - 1;
								this.vScrollBar_2DPixelIndex.Value = 0;
								this.vScrollBar_3DPixelIndex.Minimum = 0;
								this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfTrack - 1;
								this.vScrollBar_3DPixelIndex.Value = 0;
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_MULTI_TRACK;
									strStatus += "Kinetic Multi-Track data";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
									strStatus += "Accumulated Multi-Track data";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
									strStatus += "Multi-Track data";
								}
								break;
							case SysParam.AndorIdus.READOUT_MODE.IMAGE:
								this.vScrollBar_2DPixelIndex.Minimum = 0;
								this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iYPixels - 1;
								this.vScrollBar_2DPixelIndex.Value = 0;
								this.vScrollBar_3DPixelIndex.Minimum = 0;
								this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iYPixels - 1;
								this.vScrollBar_3DPixelIndex.Value = 0;
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_IMAGE;
									strStatus += "Kinetic Image data";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
									strStatus += "Accumulated Image data";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
									strStatus += "Image data";
								}
								break;
							}
							this.m_andorIdusControl.EnableControl(false);
						}
						this.m_iOrgKineticCount = this.m_spectrumData.m_iKineticCount;
						LineSeriesCursor lineSeriesCursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
						lineSeriesCursor.PositionChanged -= this.cursor_PositionChanged;
						lineSeriesCursor.ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
						lineSeriesCursor.PositionChanged += this.cursor_PositionChanged;
						Band band = this.chart_spectrum.ViewXY.Bands[0];
						band.ValuesChanged -= this.band_ValuesChanged;
						band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
						band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
						band.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
						band.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
						band.ValuesChanged += this.band_ValuesChanged;
						for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
						{
							this.m_spectrumData.UpdateROI(i, this.m_spectrumData.m_listRois[i].m_iStartIdx, this.m_spectrumData.m_listRois[i].m_iEndIdx, 0, 0);
							Band band2 = this.chart_spectrum.ViewXY.Bands[i + 1];
							band2.ValuesChanged -= this.band_ValuesChanged;
							band2.MinLimit = this.m_spectrumData.m_dXAxisData[0];
							band2.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
							band2.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i].m_iStartIdx];
							band2.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i].m_iEndIdx];
							band2.ValuesChanged += this.band_ValuesChanged;
						}
						this.m_bIsAcquiringSingle = true;
						this.m_bIsAcqDone = false;
						this.m_threadAcquireSingle = new Thread(new ThreadStart(this.AcquireSingle));
						this.m_threadAcquireSingle.Start();
						this.btn_acquireSingle.Text = "Stop";
					}
				}
				else
				{
					this.m_bIsAcquiringSingle = false;
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AbortAcquisition();
							this.m_andorEMControl.EnableControl(true);
						}
					}
					else
					{
						this.m_andorIdusControl.AbortAcquisition();
						this.m_andorIdusControl.EnableControl(true);
					}
					while (!this.m_bIsAcqDone)
					{
						Constants.Delay(1);
					}
					this.hScrollBar_2DKineticIndex.Enabled = false;
					this.vScrollBar_2DPixelIndex.Enabled = false;
					this.hScrollBar_imageKineticIndex.Enabled = false;
					this.hScrollBar_3DKineticIndex.Enabled = false;
					this.vScrollBar_3DPixelIndex.Enabled = false;
					this.btn_acquireSingle.Text = "Acquire Single";
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00026B34 File Offset: 0x00024D34
		private void btn_acquireRealTime_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Acquire realtime");
			try
			{
				if (!this.m_bIsInitializeSpectroCcd)
				{
					MessageBox.Show("Spectroscopy ccd does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (this.m_bIsProcessMapping || this.m_bIsScanning || this.m_bIsAcquiringSingle)
				{
					MessageBox.Show("Another acquisition process is already running.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (!this.m_bIsAcquiringRealTime)
				{
					if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_spectrumData.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
					{
						MessageBox.Show("After Spectrum Scanning or HRS Scanning the system need to do 'X-Calibration' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						if (this.m_bIsImageCcdAcquiring)
						{
							if (this.m_bIsOpticalImageRecording)
							{
								this.m_bIsOpticalImageRecording = false;
								this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
								this.m_opticalImageVideoWriter.Dispose();
							}
							switch (this.m_sysParam._imgCcdType)
							{
							case SysParam.IMG_CCD_TYPE.MIGHTEX:
								this.m_mightexCcdControl.StopFrameGrab();
								this.m_mightexCcdControl.FreeImageMem();
								break;
							case SysParam.IMG_CCD_TYPE.POINT_GREY:
								this.m_pointGreyCcdControl.StopGrab();
								break;
							case SysParam.IMG_CCD_TYPE.TOUPTEK:
								this.m_touptekCcdControl.StopFrameGrab();
								break;
							}
							this.m_bIsImageCcdAcquiring = false;
							this.btn_playImageCcd.Text = "Play";
							this.btn_AutoShutterNDFilter.Enabled = false;
						}
						if (this.m_motorControl != null && this.m_bIsInitializeMotor)
						{
							this.cbx_pinHole.Enabled = false;
							this.cbx_ndFilter.Enabled = false;
							this.numUpDown_ndFilter.Enabled = false;
							this.cbx_laserFilter.Enabled = false;
							this.cbx_beamSplitter.Enabled = false;
							Application.DoEvents();
							int iPulse = 0;
							this.m_motorControl.GetCurrentPos(4, ref iPulse);
							if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
							{
								this.m_motorControl.MoveHome(4);
							}
							this.m_motorControl.MoveBeamSplitter(1);
							this.cbx_pinHole.Enabled = true;
							this.cbx_ndFilter.Enabled = true;
							this.numUpDown_ndFilter.Enabled = true;
							this.cbx_laserFilter.Enabled = true;
							this.cbx_beamSplitter.Enabled = true;
							Application.DoEvents();
						}
						string strStatus = "Acquire ";
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_spectrumData.m_iKineticCount = this.m_sysParam.m_andorEM.m_iNumOfKinetic;
								this.m_spectrumData.m_iTrackCount = this.m_sysParam.m_andorEM.m_iNumOfTrack;
								this.m_spectrumData.m_iTracks = this.m_sysParam.m_andorEM.m_iTracks;
								this.m_spectrumData.m_dKineticCycleTime = (double)this.m_sysParam.m_andorEM.m_fKineticCycle;
								this.hScrollBar_2DKineticIndex.Minimum = 0;
								this.hScrollBar_2DKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_2DKineticIndex.Value = 0;
								this.hScrollBar_imageKineticIndex.Minimum = 0;
								this.hScrollBar_imageKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_imageKineticIndex.Value = 0;
								this.hScrollBar_3DKineticIndex.Minimum = 0;
								this.hScrollBar_3DKineticIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfKinetic - 1;
								this.hScrollBar_3DKineticIndex.Value = 0;
								switch (this.m_sysParam.m_andorEM.m_readoutMode)
								{
								case SysParam.AndorEM.READOUT_MODE.FVB:
								case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_SINGLE;
										strStatus += "Kinetic FVB data.";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
										strStatus += "Accumulated FVB data.";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
										strStatus += "FVB data.";
									}
									break;
								case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
									this.vScrollBar_2DPixelIndex.Minimum = 0;
									this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfTrack - 1;
									this.vScrollBar_2DPixelIndex.Value = 0;
									this.vScrollBar_3DPixelIndex.Minimum = 0;
									this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iNumOfTrack - 1;
									this.vScrollBar_3DPixelIndex.Value = 0;
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_MULTI_TRACK;
										strStatus += "Kinetic Multi-Track data";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
										strStatus += "Accumulated Multi-Track data";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
										strStatus += "Multi-Track data";
									}
									break;
								case SysParam.AndorEM.READOUT_MODE.IMAGE:
									this.vScrollBar_2DPixelIndex.Minimum = 0;
									this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iYPixels - 1;
									this.vScrollBar_2DPixelIndex.Value = 0;
									this.vScrollBar_3DPixelIndex.Minimum = 0;
									this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorEM.m_iYPixels - 1;
									this.vScrollBar_3DPixelIndex.Value = 0;
									if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_IMAGE;
										strStatus += "Kinetic Image data";
									}
									else if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
										strStatus += "Accumulated Image data";
									}
									else
									{
										this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
										strStatus += "Image data";
									}
									break;
								}
								this.m_andorEMControl.EnableControl(false);
							}
						}
						else
						{
							this.m_spectrumData.m_iKineticCount = this.m_sysParam.m_andorIdus.m_iNumOfKinetic;
							this.m_spectrumData.m_iTrackCount = this.m_sysParam.m_andorIdus.m_iNumOfTrack;
							this.m_spectrumData.m_iTracks = this.m_sysParam.m_andorIdus.m_iTracks;
							this.m_spectrumData.m_dKineticCycleTime = (double)this.m_sysParam.m_andorIdus.m_fKineticCycle;
							this.hScrollBar_2DKineticIndex.Minimum = 0;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_2DKineticIndex.Value = 0;
							this.hScrollBar_imageKineticIndex.Minimum = 0;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_imageKineticIndex.Value = 0;
							this.hScrollBar_3DKineticIndex.Minimum = 0;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfKinetic - 1;
							this.hScrollBar_3DKineticIndex.Value = 0;
							switch (this.m_sysParam.m_andorIdus.m_readoutMode)
							{
							case SysParam.AndorIdus.READOUT_MODE.FVB:
							case SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK:
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_SINGLE;
									strStatus += "Kinetic FVB data.";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
									strStatus += "Accumulated FVB data.";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
									strStatus += "FVB data.";
								}
								break;
							case SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK:
								this.vScrollBar_2DPixelIndex.Minimum = 0;
								this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfTrack - 1;
								this.vScrollBar_2DPixelIndex.Value = 0;
								this.vScrollBar_3DPixelIndex.Minimum = 0;
								this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iNumOfTrack - 1;
								this.vScrollBar_3DPixelIndex.Value = 0;
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_MULTI_TRACK;
									strStatus += "Kinetic Multi-Track data";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
									strStatus += "Accumulated Multi-Track data";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
									strStatus += "Multi-Track data";
								}
								break;
							case SysParam.AndorIdus.READOUT_MODE.IMAGE:
								this.vScrollBar_2DPixelIndex.Minimum = 0;
								this.vScrollBar_2DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iYPixels - 1;
								this.vScrollBar_2DPixelIndex.Value = 0;
								this.vScrollBar_3DPixelIndex.Minimum = 0;
								this.vScrollBar_3DPixelIndex.Maximum = this.m_sysParam.m_andorIdus.m_iYPixels - 1;
								this.vScrollBar_3DPixelIndex.Value = 0;
								if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.KINETIC_IMAGE;
									strStatus += "Kinetic Image data";
								}
								else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
									strStatus += "Accumulated Image data";
								}
								else
								{
									this.m_spectrumData.m_dataType = Constants.DATA_TYPE.IMAGE;
									strStatus += "Image data";
								}
								break;
							}
							this.m_andorIdusControl.EnableControl(false);
							if (this.m_sysParam.m_andorIdus.m_shutterMode == SysParam.AndorIdus.SHUTTER_MODE.FULLY_AUTO)
							{
								this.m_sysParam.m_andorIdus.m_shutterMode = SysParam.AndorIdus.SHUTTER_MODE.PERMANENTLY_OPEN;
							}
							this.m_andorIdusControl.SetupAcquisition();
						}
						this.m_iOrgKineticCount = this.m_spectrumData.m_iKineticCount;
						LineSeriesCursor lineSeriesCursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
						lineSeriesCursor.PositionChanged -= this.cursor_PositionChanged;
						lineSeriesCursor.ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
						lineSeriesCursor.PositionChanged += this.cursor_PositionChanged;
						Band band = this.chart_spectrum.ViewXY.Bands[0];
						band.ValuesChanged -= this.band_ValuesChanged;
						band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
						band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
						band.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
						band.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
						band.ValuesChanged += this.band_ValuesChanged;
						for (int i = 0; i < this.m_spectrumData.m_listRois.Count; i++)
						{
							Band band2 = this.chart_spectrum.ViewXY.Bands[i + 1];
							band2.ValuesChanged -= this.band_ValuesChanged;
							band2.MinLimit = this.m_spectrumData.m_dXAxisData[0];
							band2.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
							band2.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i].m_iStartIdx];
							band2.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i].m_iEndIdx];
							band2.ValuesChanged += this.band_ValuesChanged;
						}
						this.m_bIsAcquiringRealTime = true;
						this.m_bIsAcqDone = false;
						this.m_threadAcquireRealTime = new Thread(new ThreadStart(this.AcquireRealTime));
						this.m_threadAcquireRealTime.Start();
						this.btn_acquireRealTime.Text = "Stop";
					}
				}
				else
				{
					this.m_bIsAcquiringRealTime = false;
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AbortAcquisition();
							this.m_andorEMControl.EnableControl(true);
						}
					}
					else
					{
						this.m_andorIdusControl.AbortAcquisition();
						this.m_andorIdusControl.EnableControl(true);
					}
					while (!this.m_bIsAcqDone)
					{
						Constants.Delay(1);
					}
					this.hScrollBar_2DKineticIndex.Enabled = false;
					this.vScrollBar_2DPixelIndex.Enabled = false;
					this.hScrollBar_imageKineticIndex.Enabled = false;
					this.hScrollBar_3DKineticIndex.Enabled = false;
					this.vScrollBar_3DPixelIndex.Enabled = false;
					this.btn_acquireRealTime.Text = "Real Time";
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0002782C File Offset: 0x00025A2C
		private void chart_spectrum_MouseWheel(object sender, MouseEventArgs e)
		{
			if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points == null || this.chart_spectrum.ViewXY.PointLineSeries[0].Points.Length == 0)
			{
				return;
			}
			try
			{
				if (e.Delta / 120 > 0)
				{
					this.m_iCrosshairPos++;
					if (this.m_iCrosshairPos >= this.m_spectrumData.m_dXAxisData.Length)
					{
						this.m_iCrosshairPos--;
						return;
					}
				}
				else
				{
					this.m_iCrosshairPos--;
					if (this.m_iCrosshairPos < 0)
					{
						this.m_iCrosshairPos++;
						return;
					}
				}
				this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00027944 File Offset: 0x00025B44
		private void cursor_PositionChanged(object sender, PositionChangedEventArgs e)
		{
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].Points.Length != 0)
				{
					e.CancelRendering = true;
					LineSeriesCursor cursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
					int iXIdx = 0;
					double dMinDiff = double.MaxValue;
					for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (Math.Abs(this.chart_spectrum.ViewXY.PointLineSeries[0].Points[i].X - cursor.ValueAtXAxis) < dMinDiff)
						{
							iXIdx = i;
							dMinDiff = Math.Abs(this.chart_spectrum.ViewXY.PointLineSeries[0].Points[i].X - cursor.ValueAtXAxis);
						}
					}
					double dY = this.m_spectrumData.m_dYAxisData[iXIdx];
					this.m_iCrosshairPos = iXIdx;
					this.lb_valueX.Text = cursor.ValueAtXAxis.ToString();
					this.lb_valueCounts.Text = dY.ToString();
					this.lb_valuePixel.Text = iXIdx.ToString();
					for (int j = 0; j < this.chart_spectrum.ViewXY.Bands.Count; j++)
					{
						if (this.m_iSelectedRoi == -1 || j != this.m_iSelectedRoi + 1)
						{
							this.chart_spectrum.ViewXY.Bands[j].RemoveHighlight();
						}
					}
					AnnotationXY annotation = this.chart_spectrum.ViewXY.Annotations[0];
					this.chart_spectrum.ViewXY.YAxes[0].CoordToValue((float)this.chart_spectrum.ViewXY.GetMarginsRect().Bottom, out dY, true);
					annotation.TargetAxisValues.X = cursor.ValueAtXAxis;
					annotation.TargetAxisValues.Y = dY;
					if (this.ckb_showPeakData.Checked)
					{
						string strPeakData = "";
						foreach (PointLineSeries series in this.chart_spectrum.ViewXY.PointLineSeries)
						{
							iXIdx = 0;
							dMinDiff = double.MaxValue;
							for (int k = 0; k < this.m_spectrumData.m_dXAxisData.Length; k++)
							{
								if (Math.Abs(series.Points[k].X - cursor.ValueAtXAxis) < dMinDiff)
								{
									iXIdx = k;
									dMinDiff = Math.Abs(series.Points[k].X - cursor.ValueAtXAxis);
								}
							}
							strPeakData = string.Concat(new string[]
							{
								strPeakData,
								"X : ",
								series.Points[iXIdx].X.ToString(),
								" / Counts : ",
								series.Points[iXIdx].Y.ToString(),
								"\n"
							});
						}
						strPeakData = strPeakData.Trim();
						annotation.Text = strPeakData;
						annotation.Visible = true;
					}
					else
					{
						annotation.Visible = false;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00027D08 File Offset: 0x00025F08
		private void band_ValuesChanged(object sender, ValuesChangedEventArgs e)
		{
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].Points.Length != 0)
				{
					e.CancelRendering = true;
					double dRangeMin = e.NewBeginValue;
					double dRangeMax = e.NewEndValue;
					int iStartIndex = 0;
					int iEndIndex = 0;
					if (e.NewBeginValue >= e.NewEndValue)
					{
						dRangeMin = e.NewEndValue;
						dRangeMax = e.NewBeginValue;
					}
					for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (this.m_spectrumData.m_dXAxisData[i] >= dRangeMin)
						{
							iStartIndex = i;
							break;
						}
					}
					for (int j = this.m_spectrumData.m_dXAxisData.Length - 1; j >= 0; j--)
					{
						if (this.m_spectrumData.m_dXAxisData[j] <= dRangeMax)
						{
							iEndIndex = j;
							break;
						}
					}
					if (iStartIndex != iEndIndex)
					{
						if (iStartIndex >= iEndIndex)
						{
							int num = iEndIndex;
							iEndIndex = iStartIndex;
							iStartIndex = num;
						}
						if (e.Band.Title.Text.Contains("ROI"))
						{
							int iRoiIndex = int.Parse(e.Band.Title.Text.Substring(5));
							switch (this.m_spectrumData.m_dataType)
							{
							case Constants.DATA_TYPE.SINGLE:
							case Constants.DATA_TYPE.SPECTRUM_SCANNING:
							case Constants.DATA_TYPE.HRS_SCANNING:
							case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
								this.m_spectrumData.UpdateROI(iRoiIndex, iStartIndex, iEndIndex, 0, 0);
								break;
							case Constants.DATA_TYPE.IMAGE:
							case Constants.DATA_TYPE.MULTI_TRACK:
							{
								int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								this.m_spectrumData.UpdateROI(iRoiIndex, iStartIndex, iEndIndex, iPixelIdx, 0);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_SINGLE:
							case Constants.DATA_TYPE.Z_SCANNING:
							{
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								this.m_spectrumData.UpdateROI(iRoiIndex, iStartIndex, iEndIndex, 0, iKineticIdx);
								break;
							}
							case Constants.DATA_TYPE.KINETIC_IMAGE:
							case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
							{
								int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
								int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
								this.m_spectrumData.UpdateROI(iRoiIndex, iStartIndex, iEndIndex, iPixelIdx, iKineticIdx);
								break;
							}
							}
							this.UpdateROI();
						}
						else
						{
							this.m_iWindowStart = iStartIndex;
							this.m_iWindowEnd = iEndIndex;
						}
						for (int k = 0; k < this.chart_spectrum.ViewXY.Bands.Count; k++)
						{
							this.chart_spectrum.ViewXY.Bands[k].RemoveHighlight();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00027FA8 File Offset: 0x000261A8
		private void band_MouseClick(object sender, MouseEventArgs e)
		{
			try
			{
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					this.chart_spectrum.ViewXY.Bands[i].RemoveHighlight();
					this.chart_spectrum.ViewXY.Bands[i].Fill.Color = Color.FromArgb(50, this.chart_spectrum.ViewXY.Bands[i].Fill.Color);
				}
				Band band = sender as Band;
				if (e.Button == MouseButtons.Left)
				{
					if (band.Title.Text.Contains("ROI"))
					{
						int iRoiIndex = int.Parse(band.Title.Text.Substring(5));
						this.m_iSelectedRoi = iRoiIndex;
						band.Fill.Color = Color.FromArgb(150, band.Fill.Color);
						band.SetHighlight();
					}
				}
				else if (e.Button == MouseButtons.Right)
				{
					if (band.Title.Text.Contains("Window"))
					{
						this.m_iSelectedBand = 0;
					}
					else if (band.Title.Text.Contains("ROI"))
					{
						this.m_iSelectedBand = int.Parse(band.Title.Text.Substring(5)) + 1;
					}
					this.contextMenuStrip_chart.Show(Cursor.Position.X, Cursor.Position.Y);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00028180 File Offset: 0x00026380
		private void marker_PositionChanged(object sender, PositionChangedSeriesEventMarkerEventArgs e)
		{
			try
			{
				SeriesEventMarker marker = sender as SeriesEventMarker;
				int iXIdx = 0;
				double dMinDiff = double.MaxValue;
				for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
				{
					if (Math.Abs(this.chart_spectrum.ViewXY.PointLineSeries[0].Points[i].X - marker.XValue) < dMinDiff)
					{
						iXIdx = i;
						dMinDiff = Math.Abs(this.chart_spectrum.ViewXY.PointLineSeries[0].Points[i].X - marker.XValue);
					}
				}
				marker.PositionChanged -= this.marker_PositionChanged;
				marker.XValue = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[iXIdx].X;
				marker.PositionChanged += this.marker_PositionChanged;
				int iMarkerIndex = 0;
				for (int j = 0; j < this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; j++)
				{
					if (marker == this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[j])
					{
						iMarkerIndex = j;
						break;
					}
				}
				if (iMarkerIndex == 0)
				{
					if (marker.XValue >= this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex + 1].XValue)
					{
						marker.XValue = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[iXIdx - 1].X;
						return;
					}
				}
				else if (iMarkerIndex == this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count - 1)
				{
					if (marker.XValue <= this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex - 1].XValue)
					{
						marker.XValue = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[iXIdx + 1].X;
						return;
					}
				}
				else
				{
					if (marker.XValue >= this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex + 1].XValue)
					{
						marker.XValue = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[iXIdx - 1].X;
						return;
					}
					if (marker.XValue <= this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex - 1].XValue)
					{
						marker.XValue = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[iXIdx + 1].X;
						return;
					}
				}
				this.m_spectrumData.m_analysisParam.m_listPeakPos[iMarkerIndex] = iXIdx;
				marker.Label.Text = marker.XValue.ToString();
				this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
				this.UpdateChart();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00028518 File Offset: 0x00026718
		private void chart_spectrum_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.chart_spectrum.ViewXY.IsMouseOverGraphArea(e.X, e.Y))
				{
					if (e.Button == MouseButtons.Left)
					{
						double dXValue = 0.0;
						this.chart_spectrum.ViewXY.XAxes[0].CoordToValue(e.X, out dXValue, true, true);
						this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = dXValue;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000285DC File Offset: 0x000267DC
		private void xAxisTitle_MouseClick(object sender, MouseEventArgs e)
		{
			if (this.tabControl_mainArea.SelectedIndex == 0 && this.m_spectrumData.m_sysParam.m_calibration.m_unit == SysParam.Calibration.CALIBRATION_UNIT.INDEX)
			{
				return;
			}
			if (this.tabControl_mainArea.SelectedIndex == 1 && this.m_mappingData.m_sysParam.m_calibration.m_unit == SysParam.Calibration.CALIBRATION_UNIT.INDEX)
			{
				return;
			}
			if (e.Button == MouseButtons.Right)
			{
				this.contextMenuStrip_xAxis.Show(Cursor.Position.X, Cursor.Position.Y);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00028668 File Offset: 0x00026868
		private void removeCosmicrayToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Remove cosmic ray");
			try
			{
				if (this.tabControl_mainArea.SelectedIndex == 0)
				{
					double dMin = double.MaxValue;
					double dMax = double.MinValue;
					double dRangeMin = this.chart_spectrum.ViewXY.Bands[this.m_iSelectedBand].ValueBegin;
					double dRangeMax = this.chart_spectrum.ViewXY.Bands[this.m_iSelectedBand].ValueEnd;
					int iStartIndex = 0;
					int iEndIndex = 0;
					for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (this.m_spectrumData.m_dXAxisData[i] >= dRangeMin)
						{
							iStartIndex = i;
							break;
						}
					}
					for (int j = this.m_spectrumData.m_dXAxisData.Length - 1; j >= 0; j--)
					{
						if (this.m_spectrumData.m_dXAxisData[j] <= dRangeMax)
						{
							iEndIndex = j;
							break;
						}
					}
					if (iStartIndex >= iEndIndex)
					{
						int num = iEndIndex;
						iEndIndex = iStartIndex;
						iStartIndex = num;
					}
					switch (this.m_spectrumData.m_dataType)
					{
					case Constants.DATA_TYPE.SINGLE:
					case Constants.DATA_TYPE.SPECTRUM_SCANNING:
					case Constants.DATA_TYPE.HRS_SCANNING:
					case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						for (int k = iStartIndex; k < iEndIndex; k++)
						{
							if (dMin > this.m_spectrumData.m_dYAxisData[k])
							{
								dMin = this.m_spectrumData.m_dYAxisData[k];
							}
							if (dMax < this.m_spectrumData.m_dYAxisData[k])
							{
								dMax = this.m_spectrumData.m_dYAxisData[k];
							}
						}
						for (int l = iStartIndex; l < iEndIndex; l++)
						{
							if (this.m_spectrumData.m_dYAxisData[l] / dMin > 1.03)
							{
								this.m_spectrumData.m_dYAxisData[l] = dMin;
							}
						}
						break;
					case Constants.DATA_TYPE.IMAGE:
					case Constants.DATA_TYPE.MULTI_TRACK:
					{
						int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						for (int m = iStartIndex; m < iEndIndex; m++)
						{
							int iIdx = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + m;
							if (dMin > this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMin = this.m_spectrumData.m_dYAxisData[iIdx];
							}
							if (dMax < this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMax = this.m_spectrumData.m_dYAxisData[iIdx];
							}
						}
						for (int n = iStartIndex; n < iEndIndex; n++)
						{
							int iIdx = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + n;
							if (this.m_spectrumData.m_dYAxisData[iIdx] / dMin > 1.03)
							{
								this.m_spectrumData.m_dYAxisData[iIdx] = dMin;
							}
						}
						break;
					}
					case Constants.DATA_TYPE.KINETIC_SINGLE:
					case Constants.DATA_TYPE.Z_SCANNING:
					{
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						for (int i2 = iStartIndex; i2 < iEndIndex; i2++)
						{
							int iIdx = iKineticIdx * this.m_spectrumData.m_dXAxisData.Length + i2;
							if (dMin > this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMin = this.m_spectrumData.m_dYAxisData[iIdx];
							}
							if (dMax < this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMax = this.m_spectrumData.m_dYAxisData[iIdx];
							}
						}
						for (int i3 = iStartIndex; i3 < iEndIndex; i3++)
						{
							int iIdx = iKineticIdx * this.m_spectrumData.m_dXAxisData.Length + i3;
							if (this.m_spectrumData.m_dYAxisData[iIdx] / dMin > 1.03)
							{
								this.m_spectrumData.m_dYAxisData[iIdx] = dMin;
							}
						}
						break;
					}
					case Constants.DATA_TYPE.KINETIC_IMAGE:
					case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
					{
						int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						for (int i4 = iStartIndex; i4 < iEndIndex; i4++)
						{
							int iIdx = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx + i4;
							if (dMin > this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMin = this.m_spectrumData.m_dYAxisData[iIdx];
							}
							if (dMax < this.m_spectrumData.m_dYAxisData[iIdx])
							{
								dMax = this.m_spectrumData.m_dYAxisData[iIdx];
							}
						}
						for (int i5 = iStartIndex; i5 < iEndIndex; i5++)
						{
							int iIdx = iPixelIdx * this.m_spectrumData.m_dXAxisData.Length + this.m_spectrumData.m_dXAxisData.Length * this.m_spectrumData.m_iYPixels * iKineticIdx + i5;
							if (this.m_spectrumData.m_dYAxisData[iIdx] / dMin > 1.03)
							{
								this.m_spectrumData.m_dYAxisData[iIdx] = dMin;
							}
						}
						break;
					}
					}
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					this.UpdateChart();
					this.UpdateSpectrumImageChart();
					this.Update3DChart();
				}
				else
				{
					double dRangeMin2 = this.chart_mapSingleSpectrum.ViewXY.Bands[this.m_iMapSelectedBand].ValueBegin;
					double dRangeMax2 = this.chart_mapSingleSpectrum.ViewXY.Bands[this.m_iMapSelectedBand].ValueEnd;
					int iStartIndex2 = 0;
					int iEndIndex2 = 0;
					for (int i6 = 0; i6 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i6++)
					{
						if (this.m_mappingData.m_spectrumData.m_dXAxisData[i6] >= dRangeMin2)
						{
							iStartIndex2 = i6;
							break;
						}
					}
					for (int i7 = this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1; i7 >= 0; i7--)
					{
						if (this.m_mappingData.m_spectrumData.m_dXAxisData[i7] <= dRangeMax2)
						{
							iEndIndex2 = i7;
							break;
						}
					}
					if (iStartIndex2 >= iEndIndex2)
					{
						int num2 = iEndIndex2;
						iEndIndex2 = iStartIndex2;
						iStartIndex2 = num2;
					}
					double dMin2 = double.MaxValue;
					for (int i8 = iStartIndex2; i8 < iEndIndex2; i8++)
					{
						if (dMin2 > this.m_mappingData.m_spectrumData.m_dYAxisData[i8])
						{
							dMin2 = this.m_mappingData.m_spectrumData.m_dYAxisData[i8];
						}
					}
					int iIdx2 = 0;
					if (this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_2D)
					{
						iIdx2 = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
					}
					else if (this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_3D)
					{
						iIdx2 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
					}
					for (int i9 = iStartIndex2; i9 < iEndIndex2; i9++)
					{
						if (Math.Abs(this.m_mappingData.m_listMapSpectrum[iIdx2][i9] / dMin2) > 1.03)
						{
							this.m_mappingData.m_listMapSpectrum[iIdx2][i9] = dMin2;
						}
					}
					this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iIdx2]);
					this.UpdateMapSingleChart();
					this.UpdateMapAccumChart();
					for (int i10 = 0; i10 < this.m_mappingData.m_listRois.Count; i10++)
					{
						this.m_mappingData.UpdateROI(i10, this.m_mappingData.m_listRois[i10].m_iStartIdx, this.m_mappingData.m_listRois[i10].m_iEndIdx, 0, 0);
						this.m_listMapRoiViewControl[i10].UpdateMapData(this.m_mappingData.m_mapDataTarget, 0);
					}
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
					if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
					{
						this.UpdateMapArithmeticResult();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00028DF4 File Offset: 0x00026FF4
		private void toolStripComboBox_xAxisUnit_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("X axis unit change");
			try
			{
				if (this.tabControl_mainArea.SelectedIndex == 0)
				{
					int iSelectedIndex = this.toolStripComboBox_xAxisUnit.SelectedIndex;
					this.m_spectrumData.m_dRayleighWavelength = this.m_spectrumData.m_sysParam.m_calibration.m_dCurrentRayleigh;
					switch (iSelectedIndex)
					{
					case 0:
						switch (this.m_spectrumData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.RAMAN_SHIFT:
							for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
							{
								this.m_spectrumData.m_dXAxisData[i] = this.m_spectrumData.m_dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - this.m_spectrumData.m_dXAxisData[i] * this.m_spectrumData.m_dRayleighWavelength);
								this.m_spectrumData.m_dXAxisData[i] = Math.Round(this.m_spectrumData.m_dXAxisData[i], 2);
							}
							break;
						case Constants.XAXIS_UNIT.ELECTRONVOLT:
							for (int j = 0; j < this.m_spectrumData.m_dXAxisData.Length; j++)
							{
								this.m_spectrumData.m_dXAxisData[j] = 1240.0 / this.m_spectrumData.m_dXAxisData[j];
								this.m_spectrumData.m_dXAxisData[j] = Math.Round(this.m_spectrumData.m_dXAxisData[j], 2);
							}
							break;
						}
						this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
						break;
					case 1:
						switch (this.m_spectrumData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.WAVELENGTH:
							for (int k = 0; k < this.m_spectrumData.m_dXAxisData.Length; k++)
							{
								this.m_spectrumData.m_dXAxisData[k] = Math.Pow(10.0, 7.0) * (1.0 / this.m_spectrumData.m_dRayleighWavelength - 1.0 / this.m_spectrumData.m_dXAxisData[k]);
								this.m_spectrumData.m_dXAxisData[k] = Math.Round(this.m_spectrumData.m_dXAxisData[k], 2);
							}
							break;
						case Constants.XAXIS_UNIT.ELECTRONVOLT:
							for (int l = 0; l < this.m_spectrumData.m_dXAxisData.Length; l++)
							{
								this.m_spectrumData.m_dXAxisData[l] = 1240.0 / this.m_spectrumData.m_dXAxisData[l];
								this.m_spectrumData.m_dXAxisData[l] = Math.Pow(10.0, 7.0) * (1.0 / this.m_spectrumData.m_dRayleighWavelength - 1.0 / this.m_spectrumData.m_dXAxisData[l]);
								this.m_spectrumData.m_dXAxisData[l] = Math.Round(this.m_spectrumData.m_dXAxisData[l], 2);
							}
							break;
						}
						this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.RAMAN_SHIFT;
						break;
					case 2:
						switch (this.m_spectrumData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.WAVELENGTH:
							for (int m = 0; m < this.m_spectrumData.m_dXAxisData.Length; m++)
							{
								this.m_spectrumData.m_dXAxisData[m] = 1240.0 / this.m_spectrumData.m_dXAxisData[m];
								this.m_spectrumData.m_dXAxisData[m] = Math.Round(this.m_spectrumData.m_dXAxisData[m], 2);
							}
							break;
						case Constants.XAXIS_UNIT.RAMAN_SHIFT:
							for (int n = 0; n < this.m_spectrumData.m_dXAxisData.Length; n++)
							{
								this.m_spectrumData.m_dXAxisData[n] = this.m_spectrumData.m_dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - this.m_spectrumData.m_dXAxisData[n] * this.m_spectrumData.m_dRayleighWavelength);
								this.m_spectrumData.m_dXAxisData[n] = 1240.0 / this.m_spectrumData.m_dXAxisData[n];
								this.m_spectrumData.m_dXAxisData[n] = Math.Round(this.m_spectrumData.m_dXAxisData[n], 2);
							}
							break;
						}
						this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.ELECTRONVOLT;
						break;
					}
					LineSeriesCursor lineSeriesCursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
					lineSeriesCursor.PositionChanged -= this.cursor_PositionChanged;
					lineSeriesCursor.ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
					lineSeriesCursor.PositionChanged += this.cursor_PositionChanged;
					Band band = this.chart_spectrum.ViewXY.Bands[0];
					band.ValuesChanged -= this.band_ValuesChanged;
					band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
					band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
					band.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
					band.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
					band.ValuesChanged += this.band_ValuesChanged;
					int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
					int iKineticIdx = this.hScrollBar_3DKineticIndex.Value;
					for (int i2 = 0; i2 < this.m_spectrumData.m_listRois.Count; i2++)
					{
						Band band2 = this.chart_spectrum.ViewXY.Bands[i2 + 1];
						band2.ValuesChanged -= this.band_ValuesChanged;
						band2.MinLimit = this.m_spectrumData.m_dXAxisData[0];
						band2.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
						band2.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i2].m_iStartIdx];
						band2.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[i2].m_iEndIdx];
						band2.ValuesChanged += this.band_ValuesChanged;
						this.m_spectrumData.UpdateROI(i2, this.m_spectrumData.m_listRois[i2].m_iStartIdx, this.m_spectrumData.m_listRois[i2].m_iEndIdx, iPixelIdx, iKineticIdx);
					}
					this.UpdateChart();
					this.UpdateSpectrumImageChart();
					this.Update3DChart();
					this.UpdateROI();
				}
				else
				{
					int iSelectedIndex2 = this.toolStripComboBox_xAxisUnit.SelectedIndex;
					this.m_mappingData.m_spectrumData.m_dRayleighWavelength = this.m_mappingData.m_sysParam.m_calibration.m_dCurrentRayleigh;
					switch (iSelectedIndex2)
					{
					case 0:
						switch (this.m_mappingData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.RAMAN_SHIFT:
							for (int i3 = 0; i3 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i3++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i3] = this.m_mappingData.m_spectrumData.m_dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - this.m_mappingData.m_spectrumData.m_dXAxisData[i3] * this.m_mappingData.m_spectrumData.m_dRayleighWavelength);
								this.m_mappingData.m_spectrumData.m_dXAxisData[i3] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i3], 2);
							}
							break;
						case Constants.XAXIS_UNIT.ELECTRONVOLT:
							for (int i4 = 0; i4 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i4++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i4] = 1240.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i4];
								this.m_mappingData.m_spectrumData.m_dXAxisData[i4] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i4], 2);
							}
							break;
						}
						this.m_mappingData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
						break;
					case 1:
						switch (this.m_mappingData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.WAVELENGTH:
							for (int i5 = 0; i5 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i5++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i5] = Math.Pow(10.0, 7.0) * (1.0 / this.m_mappingData.m_spectrumData.m_dRayleighWavelength - 1.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i5]);
								this.m_mappingData.m_spectrumData.m_dXAxisData[i5] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i5], 2);
							}
							break;
						case Constants.XAXIS_UNIT.ELECTRONVOLT:
							for (int i6 = 0; i6 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i6++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i6] = 1240.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i6];
								this.m_mappingData.m_spectrumData.m_dXAxisData[i6] = Math.Pow(10.0, 7.0) * (1.0 / this.m_mappingData.m_spectrumData.m_dRayleighWavelength - 1.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i6]);
								this.m_mappingData.m_spectrumData.m_dXAxisData[i6] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i6], 2);
							}
							break;
						}
						this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.RAMAN_SHIFT;
						break;
					case 2:
						switch (this.m_mappingData.m_xAxisUnit)
						{
						case Constants.XAXIS_UNIT.WAVELENGTH:
							for (int i7 = 0; i7 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i7++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i7] = 1240.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i7];
								this.m_mappingData.m_spectrumData.m_dXAxisData[i7] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i7], 2);
							}
							break;
						case Constants.XAXIS_UNIT.RAMAN_SHIFT:
							for (int i8 = 0; i8 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i8++)
							{
								this.m_mappingData.m_spectrumData.m_dXAxisData[i8] = this.m_mappingData.m_spectrumData.m_dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - this.m_mappingData.m_spectrumData.m_dXAxisData[i8] * this.m_mappingData.m_spectrumData.m_dRayleighWavelength);
								this.m_mappingData.m_spectrumData.m_dXAxisData[i8] = 1240.0 / this.m_mappingData.m_spectrumData.m_dXAxisData[i8];
								this.m_mappingData.m_spectrumData.m_dXAxisData[i8] = Math.Round(this.m_mappingData.m_spectrumData.m_dXAxisData[i8], 2);
							}
							break;
						}
						this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.ELECTRONVOLT;
						break;
					}
					LineSeriesCursor lineSeriesCursor2 = this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0];
					lineSeriesCursor2.PositionChanged -= this.map_cursor_PositionChanged;
					lineSeriesCursor2.ValueAtXAxis = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
					lineSeriesCursor2.PositionChanged += this.map_cursor_PositionChanged;
					Band band3 = this.chart_mapSingleSpectrum.ViewXY.Bands[0];
					band3.ValuesChanged -= this.map_band_ValuesChanged;
					band3.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
					band3.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
					band3.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
					band3.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
					band3.ValuesChanged += this.map_band_ValuesChanged;
					Band band4 = this.chart_mapAccumSpectrum.ViewXY.Bands[0];
					band4.ValuesChanged -= this.map_band_ValuesChanged;
					band4.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
					band4.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
					band4.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
					band4.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
					band4.ValuesChanged += this.map_band_ValuesChanged;
					for (int i9 = 0; i9 < this.m_mappingData.m_listRois.Count; i9++)
					{
						Band band5 = this.chart_mapSingleSpectrum.ViewXY.Bands[i9 + 1];
						band5.ValuesChanged -= this.map_band_ValuesChanged;
						band5.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						band5.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						band5.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[i9].m_iStartIdx];
						band5.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[i9].m_iEndIdx];
						band5.ValuesChanged += this.map_band_ValuesChanged;
						Band band6 = this.chart_mapAccumSpectrum.ViewXY.Bands[i9 + 1];
						band6.ValuesChanged -= this.map_band_ValuesChanged;
						band6.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						band6.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						band6.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[i9].m_iStartIdx];
						band6.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[i9].m_iEndIdx];
						band6.ValuesChanged += this.map_band_ValuesChanged;
					}
					this.UpdateMapSingleChart();
					this.UpdateMapAccumChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00029E18 File Offset: 0x00028018
		private void ckb_findPeak_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Find peak");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					this.m_spectrumData.m_analysisParam.m_bEnableFindPeak = this.ckb_findPeak.Checked;
					this.m_spectrumData.m_analysisParam.m_iMaxPeakCount = Convert.ToInt32(this.numUpDown_peakCount.Value);
					if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
					}
					else
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
						this.chart_spectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
					}
					this.UpdateChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00029F2C File Offset: 0x0002812C
		private void numUpDown_peakCount_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change peak count");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
						this.m_spectrumData.m_analysisParam.m_iMaxPeakCount = Convert.ToInt32(this.numUpDown_peakCount.Value);
						this.UpdateChart();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00029FF8 File Offset: 0x000281F8
		private void btn_backSub_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Preview background subtraction");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					if (!this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
					{
						this.m_spectrumData.m_analysisParam.m_bEnableBackSub = true;
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
						this.m_spectrumData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_backSubPolyOrder.Value);
					}
					else
					{
						this.m_spectrumData.m_analysisParam.m_bEnableBackSub = false;
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					}
					this.UpdateChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0002A0F4 File Offset: 0x000282F4
		private void ckb_backSub_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Set background subtraction");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					this.m_spectrumData.m_analysisParam.m_bEnableBackSub = this.ckb_backSub.Checked;
					if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
					}
					else
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					}
					this.UpdateChart();
					this.UpdateSpectrumImageChart();
					this.Update3DChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0002A1D0 File Offset: 0x000283D0
		private void numUpDown_backSubPolyOrder_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change background subtraction polynomial order");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub && this.ckb_backSub.Checked)
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
						this.m_spectrumData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_backSubPolyOrder.Value);
						this.UpdateChart();
					}
					else if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
					{
						this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
						this.m_spectrumData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_backSubPolyOrder.Value);
						this.UpdateChart();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0002A2F0 File Offset: 0x000284F0
		private void btn_addRoi_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Add ROI");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					double dRangeMin = this.chart_spectrum.ViewXY.Bands[0].ValueBegin;
					double dRangeMax = this.chart_spectrum.ViewXY.Bands[0].ValueEnd;
					int iStartIndex = 0;
					int iEndIndex = 0;
					for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (this.m_spectrumData.m_dXAxisData[i] >= dRangeMin)
						{
							iStartIndex = i;
							break;
						}
					}
					for (int j = this.m_spectrumData.m_dXAxisData.Length - 1; j >= 0; j--)
					{
						if (this.m_spectrumData.m_dXAxisData[j] <= dRangeMax)
						{
							iEndIndex = j;
							break;
						}
					}
					if (iStartIndex >= iEndIndex)
					{
						int num = iEndIndex;
						iEndIndex = iStartIndex;
						iStartIndex = num;
					}
					switch (this.m_spectrumData.m_dataType)
					{
					case Constants.DATA_TYPE.SINGLE:
					case Constants.DATA_TYPE.SPECTRUM_SCANNING:
					case Constants.DATA_TYPE.HRS_SCANNING:
					case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
						this.m_spectrumData.AddROI(iStartIndex, iEndIndex, 0, 0);
						break;
					case Constants.DATA_TYPE.IMAGE:
					case Constants.DATA_TYPE.MULTI_TRACK:
					{
						int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						this.m_spectrumData.AddROI(iStartIndex, iEndIndex, iPixelIdx, 0);
						break;
					}
					case Constants.DATA_TYPE.KINETIC_SINGLE:
					case Constants.DATA_TYPE.Z_SCANNING:
					{
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						this.m_spectrumData.AddROI(iStartIndex, iEndIndex, 0, iKineticIdx);
						break;
					}
					case Constants.DATA_TYPE.KINETIC_IMAGE:
					case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
					{
						int iKineticIdx = this.hScrollBar_2DKineticIndex.Value;
						int iPixelIdx = this.vScrollBar_2DPixelIndex.Value;
						this.m_spectrumData.AddROI(iStartIndex, iEndIndex, iPixelIdx, iKineticIdx);
						break;
					}
					}
					Band band = new Band(this.chart_spectrum.ViewXY, this.chart_spectrum.ViewXY.XAxes[0], this.chart_spectrum.ViewXY.YAxes[0]);
					band.ValueBegin = dRangeMin;
					band.ValueEnd = dRangeMax;
					band.Fill.Color = Constants.colorsPastel[this.m_spectrumData.m_listRois.Count % Constants.colorsPastel.Length];
					band.Fill.GradientColor = Constants.colorsPastel[this.m_spectrumData.m_listRois.Count % Constants.colorsPastel.Length];
					band.Behind = true;
					band.Title.Text = this.m_spectrumData.m_listRois[this.m_spectrumData.m_listRois.Count - 1].m_strRoiName;
					band.Title.MouseInteraction = false;
					band.Title.Color = Color.White;
					band.BorderColor = Color.White;
					band.BorderWidth = 2f;
					band.ResizeBorderWidth = 3;
					band.Title.Visible = true;
					band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
					band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
					band.UseLimits = true;
					this.chart_spectrum.ViewXY.Bands.Add(band);
					band.ValuesChanged += this.band_ValuesChanged;
					band.MouseClick += this.band_MouseClick;
					this.m_spectrumData.m_arithmeticParam.m_iROICount = this.m_spectrumData.m_listRois.Count;
					this.cbx_Roi1.Items.Clear();
					this.cbx_Roi2.Items.Clear();
					for (int k = 0; k < this.m_spectrumData.m_listRois.Count; k++)
					{
						this.cbx_Roi1.Items.Add("ROI #" + k.ToString());
						this.cbx_Roi2.Items.Add("ROI #" + k.ToString());
					}
					this.cbx_Roi1.SelectedIndexChanged -= this.cbx_Roi1_SelectedIndexChanged;
					this.cbx_Roi1.SelectedIndex = this.m_spectrumData.m_arithmeticParam.m_iROI1;
					this.cbx_Roi1.SelectedIndexChanged += this.cbx_Roi1_SelectedIndexChanged;
					this.cbx_Roi2.SelectedIndexChanged -= this.cbx_Roi2_SelectedIndexChanged;
					this.cbx_Roi2.SelectedIndex = this.m_spectrumData.m_arithmeticParam.m_iROI2;
					this.cbx_Roi2.SelectedIndexChanged += this.cbx_Roi2_SelectedIndexChanged;
					this.cbx_Roi1.Enabled = true;
					this.cbx_Roi2.Enabled = true;
					this.UpdateROI();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0002A7F8 File Offset: 0x000289F8
		private void btn_removeRoi_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Remove ROI");
			try
			{
				if (this.chart_spectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_spectrum.ViewXY.PointLineSeries[0].PointCount != 0)
				{
					if (this.m_iSelectedRoi != -1)
					{
						this.chart_spectrum.BeginUpdate();
						this.chart_spectrum.ViewXY.Bands.RemoveAt(this.m_iSelectedRoi + 1);
						if (this.m_iSelectedRoi == this.m_spectrumData.m_arithmeticParam.m_iROI1)
						{
							if (this.m_iSelectedRoi == 0)
							{
								this.m_spectrumData.m_arithmeticParam.m_iROI1 = 0;
							}
							else
							{
								this.m_spectrumData.m_arithmeticParam.m_iROI1--;
							}
						}
						else if (this.m_iSelectedRoi == this.m_spectrumData.m_arithmeticParam.m_iROI2)
						{
							if (this.m_iSelectedRoi == 0)
							{
								this.m_spectrumData.m_arithmeticParam.m_iROI2 = 0;
							}
							else
							{
								this.m_spectrumData.m_arithmeticParam.m_iROI2--;
							}
						}
						this.m_spectrumData.RemoveROI(this.m_iSelectedRoi);
						if (this.m_spectrumData.m_arithmeticParam.m_iROI1 >= this.m_spectrumData.m_listRois.Count)
						{
							this.m_spectrumData.m_arithmeticParam.m_iROI1 = ((this.m_spectrumData.m_arithmeticParam.m_iROI1 - 1 == -1) ? 0 : (this.m_spectrumData.m_arithmeticParam.m_iROI1 - 1));
						}
						if (this.m_spectrumData.m_arithmeticParam.m_iROI2 >= this.m_spectrumData.m_listRois.Count)
						{
							this.m_spectrumData.m_arithmeticParam.m_iROI2 = ((this.m_spectrumData.m_arithmeticParam.m_iROI2 - 1 == -1) ? 0 : (this.m_spectrumData.m_arithmeticParam.m_iROI2 - 1));
						}
						for (int i = 1; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
						{
							this.chart_spectrum.ViewXY.Bands[i].Title.Text = this.m_spectrumData.m_listRois[i - 1].m_strRoiName;
							this.chart_spectrum.ViewXY.Bands[i].Fill.Color = Constants.colorsPastel[i % Constants.colorsPastel.Length];
							this.chart_spectrum.ViewXY.Bands[i].Fill.GradientColor = Constants.colorsPastel[i % Constants.colorsPastel.Length];
						}
						this.chart_spectrum.EndUpdate();
						this.m_iSelectedRoi = -1;
						this.m_spectrumData.m_arithmeticParam.m_iROICount = this.m_spectrumData.m_listRois.Count;
						this.cbx_Roi1.Items.Clear();
						this.cbx_Roi2.Items.Clear();
						for (int j = 0; j < this.m_spectrumData.m_listRois.Count; j++)
						{
							this.cbx_Roi1.Items.Add("ROI #" + j.ToString());
							this.cbx_Roi2.Items.Add("ROI #" + j.ToString());
						}
						if (this.m_spectrumData.m_listRois.Count > 0)
						{
							this.cbx_Roi1.SelectedIndexChanged -= this.cbx_Roi1_SelectedIndexChanged;
							this.cbx_Roi1.SelectedIndex = this.m_spectrumData.m_arithmeticParam.m_iROI1;
							this.cbx_Roi1.SelectedIndexChanged += this.cbx_Roi1_SelectedIndexChanged;
							this.cbx_Roi2.SelectedIndexChanged -= this.cbx_Roi2_SelectedIndexChanged;
							this.cbx_Roi2.SelectedIndex = this.m_spectrumData.m_arithmeticParam.m_iROI2;
							this.cbx_Roi2.SelectedIndexChanged += this.cbx_Roi2_SelectedIndexChanged;
							this.cbx_Roi1.Enabled = true;
							this.cbx_Roi2.Enabled = true;
						}
						else
						{
							this.cbx_Roi1.Enabled = false;
							this.cbx_Roi2.Enabled = false;
						}
						this.UpdateROI();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0002AC80 File Offset: 0x00028E80
		private void btn_chartSaveImage_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Save chart to image file");
			try
			{
				SaveFileDialog dlg = new SaveFileDialog();
				dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
				dlg.AddExtension = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					this.chart_spectrum.SaveToFile(dlg.FileName);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0002AD04 File Offset: 0x00028F04
		private void ckb_showPeakData_CheckedChanged(object sender, EventArgs e)
		{
			this.cursor_PositionChanged(this.chart_spectrum.ViewXY.LineSeriesCursors[0], new PositionChangedEventArgs());
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0002AD28 File Offset: 0x00028F28
		private void vScrollBar_2DPixelIndex_ValueChanged(object sender, EventArgs e)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning)
			{
				return;
			}
			try
			{
				this.vScrollBar_3DPixelIndex.ValueChanged -= this.vScrollBar_3DPixelIndex_ValueChanged;
				int iScrollValue = this.vScrollBar_2DPixelIndex.Value;
				this.vScrollBar_3DPixelIndex.Value = iScrollValue;
				if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					if (i != 0)
					{
						ValuesChangedEventArgs eventArgs = new ValuesChangedEventArgs();
						eventArgs.Band = this.chart_spectrum.ViewXY.Bands[i];
						eventArgs.NewBeginValue = this.chart_spectrum.ViewXY.Bands[i].ValueBegin;
						eventArgs.NewEndValue = this.chart_spectrum.ViewXY.Bands[i].ValueEnd;
						this.band_ValuesChanged(this.chart_spectrum.ViewXY.Bands[i], eventArgs);
					}
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.vScrollBar_3DPixelIndex.ValueChanged += this.vScrollBar_3DPixelIndex_ValueChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0002AEBC File Offset: 0x000290BC
		private void hScrollBar_2DKineticIndex_ValueChanged(object sender, EventArgs e)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning)
			{
				return;
			}
			try
			{
				this.hScrollBar_imageKineticIndex.ValueChanged -= this.hScrollBar_imageKineticIndex_ValueChanged;
				this.hScrollBar_3DKineticIndex.ValueChanged -= this.hScrollBar_3DKineticIndex_ValueChanged;
				int iScrollValue = this.hScrollBar_2DKineticIndex.Value;
				this.hScrollBar_imageKineticIndex.Value = iScrollValue;
				this.hScrollBar_3DKineticIndex.Value = iScrollValue;
				if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					if (i != 0)
					{
						ValuesChangedEventArgs eventArgs = new ValuesChangedEventArgs();
						eventArgs.Band = this.chart_spectrum.ViewXY.Bands[i];
						eventArgs.NewBeginValue = this.chart_spectrum.ViewXY.Bands[i].ValueBegin;
						eventArgs.NewEndValue = this.chart_spectrum.ViewXY.Bands[i].ValueEnd;
						this.band_ValuesChanged(this.chart_spectrum.ViewXY.Bands[i], eventArgs);
					}
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.hScrollBar_imageKineticIndex.ValueChanged += this.hScrollBar_imageKineticIndex_ValueChanged;
				this.hScrollBar_3DKineticIndex.ValueChanged += this.hScrollBar_3DKineticIndex_ValueChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0002B08C File Offset: 0x0002928C
		private void cbx_Roi1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.m_spectrumData.m_arithmeticParam.m_iROI1 = this.cbx_Roi1.SelectedIndex;
			this.UpdateROI();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0002B0AF File Offset: 0x000292AF
		private void cbx_Roi2_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.m_spectrumData.m_arithmeticParam.m_iROI2 = this.cbx_Roi2.SelectedIndex;
			this.UpdateROI();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0002B0D4 File Offset: 0x000292D4
		private void btn_imageChartSaveImage_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Save spectrum image to image file");
			try
			{
				SaveFileDialog dlg = new SaveFileDialog();
				dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
				dlg.AddExtension = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					this.chart_spectrumImage.SaveToFile(dlg.FileName);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0002B158 File Offset: 0x00029358
		private void hScrollBar_imageKineticIndex_ValueChanged(object sender, EventArgs e)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime)
			{
				return;
			}
			try
			{
				this.hScrollBar_2DKineticIndex.ValueChanged -= this.hScrollBar_2DKineticIndex_ValueChanged;
				this.hScrollBar_3DKineticIndex.ValueChanged -= this.hScrollBar_3DKineticIndex_ValueChanged;
				int iScrollValue = this.hScrollBar_imageKineticIndex.Value;
				this.hScrollBar_2DKineticIndex.Value = iScrollValue;
				this.hScrollBar_3DKineticIndex.Value = iScrollValue;
				if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					if (i != 0)
					{
						ValuesChangedEventArgs eventArgs = new ValuesChangedEventArgs();
						eventArgs.Band = this.chart_spectrum.ViewXY.Bands[i];
						eventArgs.NewBeginValue = this.chart_spectrum.ViewXY.Bands[i].ValueBegin;
						eventArgs.NewEndValue = this.chart_spectrum.ViewXY.Bands[i].ValueEnd;
						this.band_ValuesChanged(this.chart_spectrum.ViewXY.Bands[i], eventArgs);
					}
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.hScrollBar_2DKineticIndex.ValueChanged += this.hScrollBar_2DKineticIndex_ValueChanged;
				this.hScrollBar_3DKineticIndex.ValueChanged += this.hScrollBar_3DKineticIndex_ValueChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00008A84 File Offset: 0x00006C84
		private void chart_3d_MouseDoubleClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0002B320 File Offset: 0x00029520
		private void btn_3dChartSaveImage_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Save spectrum 3d image to image file");
			try
			{
				SaveFileDialog dlg = new SaveFileDialog();
				dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
				dlg.AddExtension = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					this.chart_3dSpectrum.SaveToFile(dlg.FileName);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0002B3A4 File Offset: 0x000295A4
		private void vScrollBar_3DPixelIndex_ValueChanged(object sender, EventArgs e)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime)
			{
				return;
			}
			try
			{
				this.vScrollBar_2DPixelIndex.ValueChanged -= this.vScrollBar_2DPixelIndex_ValueChanged;
				int iScrollValue = this.vScrollBar_3DPixelIndex.Value;
				this.vScrollBar_2DPixelIndex.Value = iScrollValue;
				if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					if (i != 0)
					{
						ValuesChangedEventArgs eventArgs = new ValuesChangedEventArgs();
						eventArgs.Band = this.chart_spectrum.ViewXY.Bands[i];
						eventArgs.NewBeginValue = this.chart_spectrum.ViewXY.Bands[i].ValueBegin;
						eventArgs.NewEndValue = this.chart_spectrum.ViewXY.Bands[i].ValueEnd;
						this.band_ValuesChanged(this.chart_spectrum.ViewXY.Bands[i], eventArgs);
					}
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.vScrollBar_2DPixelIndex.ValueChanged += this.vScrollBar_2DPixelIndex_ValueChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0002B530 File Offset: 0x00029730
		private void hScrollBar_3DKineticIndex_ValueChanged(object sender, EventArgs e)
		{
			if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime)
			{
				return;
			}
			try
			{
				this.hScrollBar_2DKineticIndex.ValueChanged -= this.hScrollBar_2DKineticIndex_ValueChanged;
				this.hScrollBar_imageKineticIndex.ValueChanged -= this.hScrollBar_imageKineticIndex_ValueChanged;
				int iScrollValue = this.hScrollBar_3DKineticIndex.Value;
				this.hScrollBar_2DKineticIndex.Value = iScrollValue;
				this.hScrollBar_imageKineticIndex.Value = iScrollValue;
				if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				for (int i = 0; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
				{
					if (i != 0)
					{
						ValuesChangedEventArgs eventArgs = new ValuesChangedEventArgs();
						eventArgs.Band = this.chart_spectrum.ViewXY.Bands[i];
						eventArgs.NewBeginValue = this.chart_spectrum.ViewXY.Bands[i].ValueBegin;
						eventArgs.NewEndValue = this.chart_spectrum.ViewXY.Bands[i].ValueEnd;
						this.band_ValuesChanged(this.chart_spectrum.ViewXY.Bands[i], eventArgs);
					}
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.hScrollBar_2DKineticIndex.ValueChanged += this.hScrollBar_2DKineticIndex_ValueChanged;
				this.hScrollBar_imageKineticIndex.ValueChanged += this.hScrollBar_imageKineticIndex_ValueChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0002B6F8 File Offset: 0x000298F8
		private void ckb_showCrosshair_CheckedChanged(object sender, EventArgs e)
		{
			this.chart_spectrum.ViewXY.LineSeriesCursors[0].Visible = this.ckb_showCrosshair.Checked;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0002B720 File Offset: 0x00029920
		private void InitializeStage()
		{
			if (this.m_stageControl.Initialize(this.m_sysParam.m_stage.m_bIsInitializeStartup))
			{
				this.m_bIsInitializeStage = true;
				return;
			}
			this.m_bIsInitializeStage = false;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0002B750 File Offset: 0x00029950
		private void cbx_stageAbsPosList_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_stageAbsPosList.SelectedIndex;
				this.tbx_stageXUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][0].ToString();
				this.tbx_stageYUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][1].ToString();
				this.tbx_stageZUnit.Text = this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][2].ToString();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0002B828 File Offset: 0x00029A28
		private void btn_setCurrentStagePos_Click(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_stageAbsPosList.SelectedIndex;
				this.tbx_stageXUnit.Text = this.m_sysParam.m_stage.m_dCurrentPosX.ToString();
				this.tbx_stageYUnit.Text = this.m_sysParam.m_stage.m_dCurrentPosY.ToString();
				this.tbx_stageZUnit.Text = this.m_sysParam.m_stage.m_dCurrentPosZ.ToString();
				this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][0] = this.m_sysParam.m_stage.m_dCurrentPosX;
				this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][1] = this.m_sysParam.m_stage.m_dCurrentPosY;
				this.m_sysParam.m_stage.m_listStageAbsPos[iSelectedIndex][2] = this.m_sysParam.m_stage.m_dCurrentPosZ;
				this.m_sysParam.SaveParam();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0002B960 File Offset: 0x00029B60
		private void btn_stageAbsMove_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Move stage to absolute position");
			try
			{
				int selectedIndex = this.cbx_stageAbsPosList.SelectedIndex;
				double dPosX = 0.0;
				double dPosY = 0.0;
				if (double.TryParse(this.tbx_stageXUnit.Text, out dPosX) && double.TryParse(this.tbx_stageYUnit.Text, out dPosY))
				{
					this.m_stageControl.MoveAbsoluteSingle(1, dPosX, false);
					this.m_stageControl.MoveAbsoluteSingle(2, dPosY, false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0002BA1C File Offset: 0x00029C1C
		private void ckb_stageInitAtProgramStartup_CheckedChanged(object sender, EventArgs e)
		{
			this.m_sysParam.m_stage.m_bIsInitializeStartup = this.ckb_stageInitAtProgramStartup.Checked;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0002BA3C File Offset: 0x00029C3C
		private void timer_stagePosCheck_Tick(object sender, EventArgs e)
		{
			try
			{
				if (!this.m_bIsProcessMapping && !this.m_bIsScanning && this.m_stageControl.GetCurrentPosition(out this.m_sysParam.m_stage.m_dCurrentPosX, out this.m_sysParam.m_stage.m_dCurrentPosY, out this.m_sysParam.m_stage.m_dCurrentPosZ))
				{
					this.tbx_stageXPos.Text = this.m_sysParam.m_stage.m_dCurrentPosX.ToString("F4");
					this.tbx_stageYPos.Text = this.m_sysParam.m_stage.m_dCurrentPosY.ToString("F4");
					this.tbx_stageZPos.Text = this.m_sysParam.m_stage.m_dCurrentPosZ.ToString("F4");
					this.m_stageControl.m_dCurrentPosX = this.m_sysParam.m_stage.m_dCurrentPosX;
					this.m_stageControl.m_dCurrentPosY = this.m_sysParam.m_stage.m_dCurrentPosY;
					this.m_stageControl.m_dCurrentPosZ = this.m_sysParam.m_stage.m_dCurrentPosZ;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0002BBA4 File Offset: 0x00029DA4
		private void tabControl_stageLensControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.m_ptLineStart = default(Point);
			this.m_ptLineEnd = default(Point);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0002BBC0 File Offset: 0x00029DC0
		private void cbx_currentLens_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change current lens");
			try
			{
				double dPrevOffsetX = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetX;
				double dPrevOffsetY = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetY;
				this.m_sysParam.m_lens.m_iSelectedLens = this.cbx_currentLens.SelectedIndex;
				this.m_sysParam.m_lens.m_selectedLensInfo = this.m_sysParam.m_lens.m_lensInfos[this.cbx_currentLens.SelectedIndex];
				double dOffsetX = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetX;
				double dOffsetY = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetY;
				if (dOffsetX == 0.0 && dOffsetY == 0.0)
				{
					dOffsetX = -dPrevOffsetX;
					dOffsetY = -dPrevOffsetY;
				}
				switch (this.m_sysParam._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					this.m_mightexCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					this.m_pointGreyCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					this.m_touptekCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				}
				if (this.m_bIsInitializeStage)
				{
					double dX = this.m_sysParam.m_stage.m_dCurrentPosX + dOffsetX;
					double dY = this.m_sysParam.m_stage.m_dCurrentPosY + dOffsetY;
					this.m_stageControl.MoveAbsoluteSingle(1, dX, true);
					this.m_stageControl.MoveAbsoluteSingle(2, dY, true);
				}
				this.chart_opticalImage.Focus();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0002BDB4 File Offset: 0x00029FB4
		private void tbx_targetLength_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && !int.TryParse(this.tbx_targetLength.Text, out this.m_iTargetLength))
			{
				MessageBox.Show("Target length value should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0002BDEC File Offset: 0x00029FEC
		private void cbx_lensList_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Lens select");
			try
			{
				int iSelectedIndex = this.cbx_lensList.SelectedIndex;
				this.tbx_newLensName.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_strLensName;
				this.tbx_selectedLensWidth.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iWidth.ToString();
				this.tbx_selectedLensHeight.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iHeight.ToString();
				this.tbx_selectedLensStartX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartX.ToString();
				this.tbx_selectedLensStartY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartY.ToString();
				this.tbx_selectedLensOffsetX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetX.ToString();
				this.tbx_selectedLensOffsetY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetY.ToString();
				this.tbx_newLensWidth.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iWidth.ToString();
				this.tbx_newLensHeight.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iHeight.ToString();
				this.tbx_newLensStartX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartX.ToString();
				this.tbx_newLensStartY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartY.ToString();
				this.tbx_newLensOffsetX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetX.ToString();
				this.tbx_newLensOffsetY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetY.ToString();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0002C04C File Offset: 0x0002A24C
		private void btn_lensInfoSave_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Save lens information");
			try
			{
				int iSelectedIndex = this.cbx_lensList.SelectedIndex;
				if (int.TryParse(this.tbx_newLensWidth.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iWidth) && int.TryParse(this.tbx_newLensHeight.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iHeight) && int.TryParse(this.tbx_newLensStartX.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartX) && int.TryParse(this.tbx_newLensStartY.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartY) && double.TryParse(this.tbx_newLensOffsetX.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetX) && double.TryParse(this.tbx_newLensOffsetY.Text, out this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetY))
				{
					if (MessageBox.Show("Should all lenses be saved?(only StartX, StartY) ", "YesOrNo", MessageBoxButtons.YesNo) == DialogResult.Yes)
					{
						for (int i = 0; i < this.m_sysParam.m_lens.m_lensInfos.Length; i++)
						{
							this.m_sysParam.m_lens.m_lensInfos[i].m_iStartX = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartX;
							this.m_sysParam.m_lens.m_lensInfos[i].m_iStartY = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartY;
						}
					}
					this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_strLensName = this.tbx_newLensName.Text;
					this.m_sysParam.SaveParam();
					this.cbx_lensList.Items.Clear();
					this.cbx_currentLens.Items.Clear();
					for (int j = 0; j < this.m_sysParam.m_lens.m_lensInfos.Length; j++)
					{
						this.cbx_lensList.Items.Add(this.m_sysParam.m_lens.m_lensInfos[j].m_strLensName);
						this.cbx_currentLens.Items.Add(this.m_sysParam.m_lens.m_lensInfos[j].m_strLensName);
					}
					this.cbx_lensList.SelectedIndexChanged -= this.cbx_lensList_SelectedIndexChanged;
					this.cbx_lensList.SelectedIndex = iSelectedIndex;
					this.cbx_lensList.SelectedIndexChanged += this.cbx_lensList_SelectedIndexChanged;
					this.cbx_currentLens.SelectedIndexChanged -= this.cbx_currentLens_SelectedIndexChanged;
					this.cbx_currentLens.SelectedIndex = this.m_sysParam.m_lens.m_iSelectedLens;
					this.cbx_currentLens.SelectedIndexChanged += this.cbx_currentLens_SelectedIndexChanged;
					this.tbx_selectedLensWidth.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iWidth.ToString();
					this.tbx_selectedLensHeight.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iHeight.ToString();
					this.tbx_selectedLensStartX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartX.ToString();
					this.tbx_selectedLensStartY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_iStartY.ToString();
					this.tbx_selectedLensOffsetX.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetX.ToString();
					this.tbx_selectedLensOffsetY.Text = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex].m_dOffsetY.ToString();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0002C46C File Offset: 0x0002A66C
		private void btn_lensInfoApply_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Apply lens information");
			try
			{
				int iSelectedIndex = this.cbx_lensList.SelectedIndex;
				this.m_sysParam.m_lens.m_iSelectedLens = this.cbx_lensList.SelectedIndex;
				this.m_sysParam.m_lens.m_selectedLensInfo = this.m_sysParam.m_lens.m_lensInfos[this.cbx_lensList.SelectedIndex];
				switch (this.m_sysParam._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					this.m_mightexCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					this.m_pointGreyCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					this.m_touptekCcdControl.SetLensInfo(this.m_sysParam.m_lens.m_selectedLensInfo);
					break;
				}
				this.m_sysParam.m_lens.m_iSelectedLens = iSelectedIndex;
				this.m_sysParam.m_lens.m_selectedLensInfo = this.m_sysParam.m_lens.m_lensInfos[iSelectedIndex];
				this.cbx_lensList.Items.Clear();
				this.cbx_currentLens.Items.Clear();
				for (int i = 0; i < this.m_sysParam.m_lens.m_lensInfos.Length; i++)
				{
					this.cbx_lensList.Items.Add(this.m_sysParam.m_lens.m_lensInfos[i].m_strLensName);
					this.cbx_currentLens.Items.Add(this.m_sysParam.m_lens.m_lensInfos[i].m_strLensName);
				}
				this.cbx_lensList.SelectedIndexChanged -= this.cbx_lensList_SelectedIndexChanged;
				this.cbx_lensList.SelectedIndex = this.m_sysParam.m_lens.m_iSelectedLens;
				this.cbx_lensList.SelectedIndexChanged += this.cbx_lensList_SelectedIndexChanged;
				this.cbx_currentLens.SelectedIndexChanged -= this.cbx_currentLens_SelectedIndexChanged;
				this.cbx_currentLens.SelectedIndex = this.m_sysParam.m_lens.m_iSelectedLens;
				this.cbx_currentLens.SelectedIndexChanged += this.cbx_currentLens_SelectedIndexChanged;
				this.tbx_selectedLensWidth.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth.ToString();
				this.tbx_selectedLensHeight.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight.ToString();
				this.tbx_selectedLensStartX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX.ToString();
				this.tbx_selectedLensStartY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY.ToString();
				this.tbx_selectedLensOffsetX.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetX.ToString();
				this.tbx_selectedLensOffsetY.Text = this.m_sysParam.m_lens.m_selectedLensInfo.m_dOffsetY.ToString();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0002C7C4 File Offset: 0x0002A9C4
		private void btn_spectrumSnapshot_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Spectrum snapshot");
			try
			{
				if (this.m_spectrumData == null || this.m_spectrumData.m_dYAxisData == null || this.m_spectrumData.m_dYAxisData.Length == 0)
				{
					MessageBox.Show("There is no data.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else if (this.m_bIsProcessMapping || this.m_bIsScanning || this.m_bIsAcquiringSingle || this.m_bIsAcquiringSingle)
				{
					MessageBox.Show("During acquisition process can not get snapshot.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					if (this.m_listSnapshot == null || this.m_listSnapshot.Count == 0)
					{
						this.m_listSnapshot = new List<ImageChartControl>();
					}
					if (this.m_listSnapshot.Count >= 20)
					{
						MessageBox.Show("Snapshots can not be captured over 20.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						double[] dYAxisData = new double[this.chart_spectrum.ViewXY.PointLineSeries[0].Points.Length];
						for (int i = 0; i < dYAxisData.Length; i++)
						{
							dYAxisData[i] = this.chart_spectrum.ViewXY.PointLineSeries[0].Points[i].Y;
						}
						string strPath = this.m_sysParam.m_strSnapshotPath;
						if (this.m_listSnapshot.Count == 0)
						{
							ImageChartControl imageChartControl = new ImageChartControl(strPath);
							imageChartControl.SetSpectrum(this, this.m_spectrumData, dYAxisData);
							imageChartControl.SetImage(this, null, null);
							this.m_listSnapshot.Add(imageChartControl);
						}
						else if (this.m_listSnapshot[this.m_listSnapshot.Count - 1].m_spectrumData == null)
						{
							this.m_listSnapshot[this.m_listSnapshot.Count - 1].SetSpectrum(this, this.m_spectrumData, dYAxisData);
						}
						else
						{
							ImageChartControl imageChartControl2 = new ImageChartControl(strPath);
							imageChartControl2.SetSpectrum(this, this.m_spectrumData, dYAxisData);
							imageChartControl2.SetImage(this, null, null);
							this.m_listSnapshot.Add(imageChartControl2);
						}
						this.pn_snapshotList.Controls.Clear();
						this.pn_snapshotList.SuspendLayout();
						for (int j = 0; j < this.m_listSnapshot.Count; j++)
						{
							this.pn_snapshotList.Controls.Add(this.m_listSnapshot[j]);
							this.m_listSnapshot[j].Top = 4 + j * this.m_listSnapshot[j].Height;
						}
						this.pn_snapshotList.ResumeLayout();
						this.pn_snapshotList.AutoScrollPosition = new Point(Math.Abs(this.pn_snapshotList.AutoScrollPosition.X), this.m_listSnapshot.Count * (this.m_listSnapshot[0].Height - 10));
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0002CAC4 File Offset: 0x0002ACC4
		private void InitializeMotor()
		{
			if (this.m_motorControl.Initialize())
			{
				this.m_bIsInitializeMotor = true;
				return;
			}
			this.m_bIsInitializeMotor = false;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0002CAE4 File Offset: 0x0002ACE4
		private void cbx_pinHole_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.m_sysParam.m_motor.m_motorInfos[2].m_bEnable)
			{
				return;
			}
			this.UpdateLog("Move pinhole motor");
			try
			{
				if (this.m_bIsInitializeMotor)
				{
					this.UpdateStatus("Moving Pinhole Motor", true);
					if (this.m_motorControl != null)
					{
						this.cbx_pinHole.Enabled = false;
						this.cbx_ndFilter.Enabled = false;
						this.numUpDown_ndFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						if (this.m_sysParam.m_motor.m_iCurrentPinHole != this.m_sysParam.m_motor.m_motorInfos[2].m_iPosTable[this.cbx_pinHole.SelectedIndex])
						{
							this.m_motorControl.MoveHome(2);
							this.m_motorControl.MotorMove(2, this.m_sysParam.m_motor.m_motorInfos[2].m_iOffset);
							this.m_motorControl.SetCmdPos(2, 0);
						}
						if (!this.m_motorControl.MovePinHole(this.cbx_pinHole.SelectedIndex))
						{
							this.UpdateStatus("Set Pinhole position error", false);
						}
						this.m_sysParam.m_motor.m_iCurrentPinHole = this.m_sysParam.m_motor.m_motorInfos[2].m_iPosTable[this.cbx_pinHole.SelectedIndex];
					}
					this.cbx_pinHole.Enabled = true;
					this.cbx_ndFilter.Enabled = true;
					this.numUpDown_ndFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					Application.DoEvents();
					this.UpdateStatus("Set Pinhole position", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Set Pinhole position", false);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0002CCCC File Offset: 0x0002AECC
		private void cbx_ndFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Move nd filter motor");
			try
			{
				if (this.m_bIsInitializeMotor)
				{
					this.UpdateStatus("Moving ND Filter Motor", true);
					if (this.m_motorControl != null)
					{
						this.cbx_pinHole.Enabled = false;
						this.cbx_ndFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						int iOrgPulse = 0;
						this.m_motorControl.GetCurrentPos(0, ref iOrgPulse);
						if (iOrgPulse != this.m_sysParam.m_motor.m_motorInfos[0].m_iCurrentPosition)
						{
							this.m_motorControl.MoveHome(0);
						}
						if (!this.m_motorControl.MoveNDFilter(0, this.cbx_ndFilter.SelectedIndex))
						{
							this.UpdateStatus("Set ND Filter position error", false);
						}
						this.m_sysParam.m_motor.m_dCurrentNDFilter = double.Parse(this.m_sysParam.m_motor.m_strNDFilterKeys[this.cbx_ndFilter.SelectedIndex + 1]);
					}
					this.cbx_pinHole.Enabled = true;
					this.cbx_ndFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					Application.DoEvents();
					this.UpdateStatus("Set ND Filter position", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Set ND Filter position", false);
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0002CE48 File Offset: 0x0002B048
		private void numUpDown_ndFilter_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Move nd filter motor");
			try
			{
				if (this.m_bIsInitializeMotor)
				{
					this.UpdateStatus("Moving ND Filter Motor", true);
					if (this.m_motorControl != null)
					{
						double dValue = Convert.ToDouble(this.numUpDown_ndFilter.Value);
						this.cbx_pinHole.Enabled = false;
						this.numUpDown_ndFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						double dY = 0.0;
						double dY2 = 0.0;
						double dX = 0.0;
						double dX2 = 0.0;
						for (int i = 0; i < this.m_dNDFilterValues.Length - 1; i++)
						{
							if (dValue >= this.m_dNDFilterValues[i] && dValue <= this.m_dNDFilterValues[i + 1])
							{
								dY = this.m_dNDFilterValues[i];
								dY2 = this.m_dNDFilterValues[i + 1];
								dX = (double)this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[i];
								dX2 = (double)this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[i + 1];
							}
						}
						if (dY == 0.0 || dY2 == 0.0 || dX != 0.0)
						{
						}
						int iPulse = (int)((dValue - dY) * ((dX2 - dX) / (dY2 - dY)) + dX);
						int iOrgPulse = 0;
						this.m_motorControl.GetCurrentPos(0, ref iOrgPulse);
						if (iPulse != iOrgPulse)
						{
							this.m_motorControl.MoveHome(0);
						}
						if (!this.m_motorControl.MoveNDFilter(1, iPulse))
						{
							this.UpdateStatus("Set ND Filter position error", false);
						}
						this.m_sysParam.m_motor.m_dCurrentNDFilter = dValue;
						this.m_sysParam.m_motor.m_motorInfos[0].m_iCurrentPosition = iPulse;
					}
					this.cbx_pinHole.Enabled = true;
					this.numUpDown_ndFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					Application.DoEvents();
					this.UpdateStatus("Set ND Filter position", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Set ND Filter position", false);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0002D0A8 File Offset: 0x0002B2A8
		private void cbx_laserFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Move laser filter motor");
			try
			{
				if (this.m_bIsInitializeMotor)
				{
					this.UpdateStatus("Moving Laser Filter Motor", true);
					if (this.m_motorControl != null)
					{
						this.cbx_pinHole.Enabled = false;
						this.cbx_ndFilter.Enabled = false;
						this.numUpDown_ndFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						int iPulse = 0;
						this.m_motorControl.GetCurrentPos(1, ref iPulse);
						if (iPulse != this.m_sysParam.m_motor.m_motorInfos[1].m_iCurrentPosition)
						{
							this.m_motorControl.MoveHome(1);
						}
						if (!this.m_motorControl.MoveLaserFilter(this.cbx_laserFilter.SelectedIndex))
						{
							this.UpdateStatus("Set Laser Filter position error", false);
						}
						if (!double.TryParse(this.m_sysParam.m_motor.m_strLaserFilterKeys[this.cbx_laserFilter.SelectedIndex], out this.m_sysParam.m_motor.m_dCurrentLaserFilter))
						{
							this.m_sysParam.m_motor.m_dCurrentLaserFilter = 0.0;
						}
					}
					this.m_sysParam.m_calibration.m_dCurrentRayleigh = this.m_sysParam.m_calibration.m_dRayleighWavelength[this.cbx_laserFilter.SelectedIndex];
					this.cbx_pinHole.Enabled = true;
					this.cbx_ndFilter.Enabled = true;
					this.numUpDown_ndFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					this.tbx_laserRayleigh.Text = this.m_sysParam.m_calibration.m_dCurrentRayleigh.ToString();
					Application.DoEvents();
					this.UpdateStatus("Set Laser Filter position", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Set Laser Filter position", false);
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0002D2A0 File Offset: 0x0002B4A0
		private void cbx_beamSplitter_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Move beam splitter motor");
			try
			{
				if (this.m_bIsInitializeMotor)
				{
					this.UpdateStatus("Moving Beam Splitter Motor", true);
					if (this.m_motorControl != null)
					{
						this.cbx_pinHole.Enabled = false;
						this.cbx_ndFilter.Enabled = false;
						this.numUpDown_ndFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						int iPulse = 0;
						this.m_motorControl.GetCurrentPos(4, ref iPulse);
						if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
						{
							this.m_motorControl.MoveHome(4);
						}
						if (!this.m_motorControl.MoveBeamSplitter(this.cbx_beamSplitter.SelectedIndex))
						{
							this.UpdateStatus("Set Beam Splitter position error", false);
						}
					}
					this.cbx_pinHole.Enabled = true;
					this.cbx_ndFilter.Enabled = true;
					this.numUpDown_ndFilter.Enabled = true;
					this.cbx_beamSplitter.Enabled = true;
					Application.DoEvents();
					this.UpdateStatus("Set Beam Splitter position", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Set Beam Splitter position", false);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0002D3F4 File Offset: 0x0002B5F4
		private void toggle_ledOn_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_bIsInitializeMotor)
			{
				this.m_motorControl.LedOnOff(this.toggle_ledOn.Checked);
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0002D418 File Offset: 0x0002B618
		private void XCalibration()
		{
			this.UpdateLog("X calibration");
			try
			{
				double dRayleighWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
				double dCenterWavelength = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit];
				double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
				double dStep = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
				double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
				double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
				double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
				switch (this.m_sysParam.m_calibration.m_unit)
				{
				case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
					dCenterWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenterWavelength * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
					dCenterWavelength = 1240.0 / dCenterWavelength;
					break;
				}
				double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
				double dScanAngleB = dScanAngleA + dDv;
				double dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
				double dResStep = dScanAngleRes * dStep / 360.0;
				dResStep = -dResStep;
				int iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
				SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
				if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
				{
					if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
					{
						double dDiff = 0.0;
						dResStep += (double)iOffset;
						this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
						this.m_motorControl.SetSysParam(this.m_sysParam);
						this.m_motorControl.MoveGrating((int)dResStep, 0);
						for (;;)
						{
							double dDegree = this.m_motorControl.GetGratingActualPos();
							if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
							{
								dDiff = dScanAngleRes - dDegree;
							}
							else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
							{
								dDiff = dScanAngleRes + dDegree;
							}
							if (Math.Abs(dDiff) < 0.0002)
							{
								break;
							}
							int iPulse = (int)(dDiff / 0.00018);
							iPulse = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse;
							this.m_motorControl.MoveGrating(iPulse, 0);
						}
						this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
						this.m_motorControl.SetSysParam(this.m_sysParam);
					}
				}
				else
				{
					this.m_motorControl.MoveGrating((int)dResStep, 0);
				}
				double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				for (int i = 0; i < this.m_sysParam.m_calibration.m_iPixelCount; i++)
				{
					dBeta[i] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(i + 1)) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					dXAxisData[i] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i])) / (Math.Pow(10.0, -6.0) * dGroove);
				}
				switch (this.m_sysParam.m_calibration.m_unit)
				{
				case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
					for (int j = 0; j < this.m_sysParam.m_calibration.m_iPixelCount; j++)
					{
						dXAxisData[j] = Math.Pow(10.0, 7.0) * (1.0 / dRayleighWavelength - 1.0 / dXAxisData[j]);
					}
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
					for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
					{
						dXAxisData[k] = 1240.0 / dXAxisData[k];
					}
					break;
				}
				for (int l = 0; l < dXAxisData.Length; l++)
				{
					dXAxisData[l] = Math.Round(dXAxisData[l], 2);
				}
				this.m_dMapXAxisData = new double[dXAxisData.Length];
				Array.Copy(dXAxisData, this.m_dMapXAxisData, dXAxisData.Length);
				this.m_spectrumData.SetXAxisData(dXAxisData);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0002DA58 File Offset: 0x0002BC58
		private bool ResetXCalibration()
		{
			this.UpdateLog("Reset calibration");
			this.m_bIsAutoCalibration = true;
			int loopONOFF = 0;
			int loop = 0;
			try
			{
				this.UpdateLog("MoveHomeAllAxis");
				this.m_motorControl.MoveHomeAllAxis();
				this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition = 0;
				this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
				this.UpdateLog("SetSysParam");
				this.m_motorControl.SetSysParam(this.m_sysParam);
				int iNDFilterPos = 0;
				this.UpdateLog("MoveNDFilter");
				int iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
				if (iNDFilterMode != 0)
				{
					if (iNDFilterMode == 1)
					{
						iNDFilterPos = Math.Abs(this.m_sysParam.m_motor.m_motorInfos[0].m_iCurrentPosition);
						this.m_motorControl.MoveNDFilter(this.m_sysParam.m_motor.m_iNDFilterMode, this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[0]);
					}
				}
				else
				{
					iNDFilterPos = this.cbx_ndFilter.SelectedIndex;
					this.m_motorControl.MoveNDFilter(this.m_sysParam.m_motor.m_iNDFilterMode, 0);
				}
				this.UpdateLog("MotorMove");
				this.m_motorControl.MotorMove(2, this.m_sysParam.m_motor.m_motorInfos[2].m_iOffset);
				this.UpdateLog("SetCmdPos");
				this.m_motorControl.SetCmdPos(2, 0);
				this.UpdateLog("MovePinHole");
				this.m_motorControl.MovePinHole(0);
				this.UpdateLog("MoveLaserFilter");
				this.m_motorControl.MoveLaserFilter(this.m_sysParam.m_motor.m_motorInfos[1].m_iPosTable.Length - 1);
				this.UpdateLog("MoveBeamSplitter");
				this.m_motorControl.MoveBeamSplitter(1);
				SysParam _sysParam = new SysParam(true);
				this.UpdateLog("UpdateParameter and SetupSpectorscopyCCD");
				SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						_sysParam.m_andorEM = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
						this.m_sysParam.m_andorEM.m_iSingleTrackCentre = 0;
						this.m_sysParam.m_andorEM.m_iSingleTrackHeight = 0;
						this.m_andorEMControl.UpdateParameter(true);
						this.m_andorEMControl.SetupSpectorscopyCCD(false);
					}
				}
				else
				{
					_sysParam.m_andorIdus = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
					this.m_sysParam.m_andorIdus.m_iSingleTrackCentre = 0;
					this.m_sysParam.m_andorIdus.m_iSingleTrackHeight = 0;
					this.m_andorIdusControl.UpdateParameter(true);
					this.m_andorIdusControl.SetupSpectorscopyCCD(false);
				}
				this.UpdateStatus("Auto Calibration...", true);
				if (this.m_loadingForm != null && !this.m_loadingForm.IsDisposed)
				{
					this.m_loadingForm.SetStatus("Cooling CCD...", 12, 14);
				}
				this.UpdateStatus("Cooling CCD..", true);
				this.UpdateLog("Cooling CCD");
				bool bIsCooled;
				do
				{
					Constants.Delay(100);
					int iTemperature = 0;
					bIsCooled = false;
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.GetCurrentTemperature(ref iTemperature);
							if (iTemperature - this.m_sysParam.m_andorEM.m_iDefaultTemperature <= 2 || iTemperature <= this.m_sysParam.m_andorEM.m_iDefaultTemperature)
							{
								bIsCooled = true;
							}
						}
					}
					else
					{
						this.m_andorIdusControl.GetCurrentTemperature(ref iTemperature);
						if (iTemperature - this.m_sysParam.m_andorIdus.m_iDefaultTemperature <= 2 || iTemperature <= this.m_sysParam.m_andorIdus.m_iDefaultTemperature)
						{
							bIsCooled = true;
						}
					}
				}
				while (!bIsCooled);
				this.UpdateLog("blsCooled = true");
				if (this.m_loadingForm != null && !this.m_loadingForm.IsDisposed)
				{
					this.m_loadingForm.SetStatus("Auto calibration...", 12, 14);
				}
				this.UpdateStatus("Auto Calibration...", true);
				this.UpdateLog("Auto Calibration");
				for (;;)
				{
					loop++;
					int[] iDataBuffer = null;
					int[] iAvgDataBuffer = null;
					this.UpdateLog("AcquireSingle");
					for (int i = 0; i < 2; i++)
					{
						ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
							}
						}
						else
						{
							this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
						}
						if (i == 0)
						{
							iAvgDataBuffer = new int[iDataBuffer.Length];
						}
						for (int x = 0; x < iDataBuffer.Length; x++)
						{
							iAvgDataBuffer[x] += iDataBuffer[x];
						}
					}
					for (int x2 = 0; x2 < iAvgDataBuffer.Length; x2++)
					{
						iAvgDataBuffer[x2] /= 2;
					}
					this.UpdateLog("Check Peak Position");
					int iPeakIndex = 0;
					int iMax = int.MinValue;
					for (int j = 0; j < iAvgDataBuffer.Length; j++)
					{
						if (iAvgDataBuffer[j] > iMax)
						{
							iPeakIndex = j;
							iMax = iAvgDataBuffer[j];
						}
					}
					iDataBuffer = null;
					this.UpdateLog("Max = " + iMax.ToString());
					this.UpdateLog("PeakIndex = " + iPeakIndex.ToString());
					if (iMax > this.m_sysParam.m_calibration.m_iPeakThreshold && iPeakIndex == this.m_sysParam.m_calibration.m_iPixelCount / 2 - 1)
					{
						goto IL_881;
					}
					if (iMax < this.m_sysParam.m_calibration.m_iPeakThreshold)
					{
						SysParam.Calibration.CALIBRATION_TYPE type = this.m_sysParam.m_calibration.m_type;
						if (type != SysParam.Calibration.CALIBRATION_TYPE.AUTO_RESET)
						{
							if (type == SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
							{
								if (loop > 1)
								{
									this.UpdateLog("ExposureTime ++");
									ccdType = this.m_sysParam._ccdType;
									if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
									{
										if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
										{
											this.m_sysParam.m_andorEM.m_fExposureTime += 0.1f;
											if (this.m_sysParam.m_andorEM.m_fExposureTime > 5f)
											{
												goto Block_36;
											}
											this.m_andorEMControl.SetSysParam(this.m_sysParam);
											this.m_andorEMControl.SetupAcquisition();
										}
									}
									else
									{
										this.m_sysParam.m_andorIdus.m_fExposureTime += 0.1f;
										if (this.m_sysParam.m_andorIdus.m_fExposureTime > 5f)
										{
											goto Block_35;
										}
										this.m_andorIdusControl.SetSysParam(this.m_sysParam);
										this.m_andorIdusControl.SetupAcquisition();
									}
								}
								this.UpdateLog("LED ON OFF");
								this.m_motorControl.LedOnOff(false);
								Constants.Delay(1000);
								this.m_motorControl.LedOnOff(true);
								Constants.Delay(1000);
								loopONOFF++;
							}
						}
						else
						{
							this.UpdateLog("ExposureTime ++");
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_sysParam.m_andorEM.m_fExposureTime += 0.1f;
									if (this.m_sysParam.m_andorEM.m_fExposureTime > 5f)
									{
										goto Block_31;
									}
									this.m_andorEMControl.SetSysParam(this.m_sysParam);
									this.m_andorEMControl.SetupAcquisition();
								}
							}
							else
							{
								this.m_sysParam.m_andorIdus.m_fExposureTime += 0.1f;
								if (this.m_sysParam.m_andorIdus.m_fExposureTime > 5f)
								{
									break;
								}
								this.m_andorIdusControl.SetSysParam(this.m_sysParam);
								this.m_andorIdusControl.SetupAcquisition();
							}
						}
					}
					else if (iMax == 65535)
					{
						if (this.m_sysParam.m_calibration.m_type == SysParam.Calibration.CALIBRATION_TYPE.AUTO_RESET)
						{
							this.UpdateLog("ExposureTime --");
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_sysParam.m_andorEM.m_fExposureTime -= 0.1f;
									this.m_andorEMControl.SetSysParam(this.m_sysParam);
									this.m_andorEMControl.SetupAcquisition();
								}
							}
							else
							{
								this.m_sysParam.m_andorIdus.m_fExposureTime -= 0.1f;
								this.m_andorIdusControl.SetSysParam(this.m_sysParam);
								this.m_andorIdusControl.SetupAcquisition();
							}
						}
					}
					else
					{
						int iMovement = (this.m_sysParam.m_calibration.m_iPixelCount / 2 - 1 - iPeakIndex) * this.m_sysParam.m_calibration.m_iPulsePerPixel;
						this.UpdateLog(string.Format("MoveGrating {0,1}", iMovement));
						this.m_motorControl.MoveGrating(iMovement, 1);
					}
				}
				return false;
				Block_31:
				return false;
				Block_35:
				return false;
				Block_36:
				return false;
				IL_881:
				this.UpdateLog("GetCurrentPos");
				this.m_motorControl.GetCurrentPos((int)this.m_sysParam.m_motor.m_motorInfos[3].m_byMotorNum, ref this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition);
				this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition;
				this.UpdateLog("Set Grating Offset");
				SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
				if (gratingType != SysParam.GRATING_TYPE.HARMONIC && gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
				{
					this.m_motorControl.SetGratingActualPos(0.0);
				}
				this.UpdateLog("ccd 설정 값 복구");
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_sysParam.m_andorEM = (SysParam.AndorEM)_sysParam.m_andorEM.Clone();
						this.m_andorEMControl.SetSysParam(this.m_sysParam);
						this.m_andorEMControl.UpdateParameter(false);
						this.m_andorEMControl.SetupSpectorscopyCCD(false);
					}
				}
				else
				{
					this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_sysParam.m_andorIdus.Clone();
					this.m_andorIdusControl.SetSysParam(this.m_sysParam);
					this.m_andorIdusControl.UpdateParameter(false);
					this.m_andorIdusControl.SetupSpectorscopyCCD(false);
				}
				this.m_motorControl.SetSysParam(this.m_sysParam);
				this.UpdateStatus("Auto Calibration...", true);
				this.UpdateLog("각 filter motor 원래 위치로 복귀");
				iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
				if (iNDFilterMode != 0)
				{
					if (iNDFilterMode == 1)
					{
						this.m_motorControl.MoveNDFilter(this.m_sysParam.m_motor.m_iNDFilterMode, iNDFilterPos);
					}
				}
				else
				{
					this.m_motorControl.MoveNDFilter(this.m_sysParam.m_motor.m_iNDFilterMode, iNDFilterPos);
				}
				this.m_motorControl.MoveLaserFilter(this.cbx_laserFilter.SelectedIndex);
				this.m_motorControl.MovePinHole(this.cbx_pinHole.SelectedIndex);
				this.UpdateLog("X Axis Data Reset");
				double dCenterWavelength = 0.0;
				double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
				int iStep = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
				double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
				double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
				double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
				double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
				double dScanAngleB = dScanAngleA + dDv;
				double num = (dScanAngleA + dScanAngleB) / 2.0;
				double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
				{
					dBeta[k] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - 1.0 - (double)k) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					dXAxisData[k] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[k])) / (Math.Pow(10.0, -6.0) * dGroove);
					dXAxisData[k] = Math.Round(dXAxisData[k], 2);
				}
				this.m_spectrumData.SetXAxisData(dXAxisData);
				this.UpdateStatus("Auto Calibration...", false);
				this.m_bIsAutoCalibration = false;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Auto Calibration...", false);
				this.m_bIsAutoCalibration = false;
				return false;
			}
			return true;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0002E824 File Offset: 0x0002CA24
		private bool AutoXCalibration()
		{
			this.UpdateLog("Auto calibration");
			this.ResetXCalibration();
			this.m_bIsAutoCalibration = true;
			double dCenterWavelength = 0.0;
			int iGroove = 0;
			this.UpdateStatus("Auto Calibration...", true);
			double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
			double dStep = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
			double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
			double dPixelWidth = this.m_sysParam.m_calibration.m_dDefaultPixelWidth;
			int iCalibrationThreshold = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iCalibrationThreshold;
			if (dGroove > 500.0 && dGroove < 700.0)
			{
				iGroove = 600;
				dCenterWavelength = 659.895;
			}
			else if (dGroove > 1100.0 && dGroove < 1300.0)
			{
				iGroove = 1200;
				dCenterWavelength = 692.947;
			}
			else if (dGroove > 1700.0 && dGroove < 1900.0)
			{
				iGroove = 1800;
				dCenterWavelength = 621.728;
			}
			else if (dGroove > 2300.0 && dGroove < 2500.0)
			{
				iGroove = 2400;
				dCenterWavelength = 659.895;
			}
			double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			double dScanAngleB = dScanAngleA + dDv;
			double dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
			double dResStep = dScanAngleRes * dStep / 360.0;
			dResStep = -dResStep;
			int iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
			SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
			{
				if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
				{
					double dDiff = 0.0;
					dResStep += (double)iOffset;
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
					this.m_motorControl.SetSysParam(this.m_sysParam);
					this.m_motorControl.MoveGrating((int)dResStep, 0);
					for (;;)
					{
						double dDegree = this.m_motorControl.GetGratingActualPos();
						if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
						{
							dDiff = dScanAngleRes - dDegree;
						}
						else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
						{
							dDiff = dScanAngleRes + dDegree;
						}
						if (Math.Abs(dDiff) < 0.0002)
						{
							break;
						}
						int iPulse = (int)(dDiff / 0.00018);
						iPulse = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse;
						this.m_motorControl.MoveGrating(iPulse, 0);
					}
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
					this.m_motorControl.SetSysParam(this.m_sysParam);
				}
			}
			else
			{
				this.m_motorControl.MoveGrating((int)dResStep, 0);
			}
			this.m_motorControl.MoveLaserFilter(this.m_sysParam.m_motor.m_motorInfos[1].m_iPosTable.Length - 1);
			SysParam _sysParam = new SysParam(true);
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					_sysParam.m_andorEM = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
					this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
					this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
					this.m_sysParam.m_andorEM.m_iSingleTrackCentre = 0;
					this.m_sysParam.m_andorEM.m_iSingleTrackHeight = 0;
					this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx = 0;
					this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx = 0;
					this.m_sysParam.m_andorEM.m_iVSSpeedIdx = 0;
					this.m_sysParam.m_andorEM.m_fExposureTime = 0.2f;
					this.m_sysParam.m_andorEM.m_bEnableEMGain = false;
					this.m_andorEMControl.UpdateParameter(false);
					this.m_andorEMControl.SetupSpectorscopyCCD(false);
				}
			}
			else
			{
				_sysParam.m_andorIdus = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
				this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
				this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.FVB;
				this.m_sysParam.m_andorIdus.m_iSingleTrackCentre = 0;
				this.m_sysParam.m_andorIdus.m_iSingleTrackHeight = 0;
				this.m_sysParam.m_andorIdus.m_iHSPreAmpGainIdx = 0;
				this.m_sysParam.m_andorIdus.m_iHSReadoutRateIdx = 0;
				this.m_sysParam.m_andorIdus.m_iVSSpeedIdx = 0;
				this.m_sysParam.m_andorIdus.m_fExposureTime = 0.2f;
				this.m_andorIdusControl.UpdateParameter(false);
				this.m_andorIdusControl.SetupSpectorscopyCCD(false);
			}
			this.UpdateStatus("Auto Calibration...", true);
			bool bIsCooled;
			do
			{
				Constants.Delay(100);
				int iTemperature = 0;
				bIsCooled = false;
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.GetCurrentTemperature(ref iTemperature);
						if (iTemperature - this.m_sysParam.m_andorEM.m_iDefaultTemperature <= 2 || iTemperature <= this.m_sysParam.m_andorEM.m_iDefaultTemperature)
						{
							bIsCooled = true;
						}
					}
				}
				else
				{
					this.m_andorIdusControl.GetCurrentTemperature(ref iTemperature);
					if (iTemperature - this.m_sysParam.m_andorIdus.m_iDefaultTemperature <= 2 || iTemperature <= this.m_sysParam.m_andorIdus.m_iDefaultTemperature)
					{
						bIsCooled = true;
					}
				}
			}
			while (!bIsCooled);
			double[] dXValues = null;
			int iCenterPixel = 0;
			int iPixelCount = 0;
			int iCenterIdx = 0;
			List<double> listX = null;
			List<double> listY = null;
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					dXValues = new double[this.m_sysParam.m_andorEM.m_iXPixels];
					new double[this.m_sysParam.m_andorEM.m_iXPixels];
					iCenterPixel = this.m_sysParam.m_andorEM.m_iXPixels / 2;
					iPixelCount = this.m_sysParam.m_andorEM.m_iXPixels;
				}
			}
			else
			{
				dXValues = new double[this.m_sysParam.m_andorIdus.m_iXPixels];
				new double[this.m_sysParam.m_andorIdus.m_iXPixels];
				iCenterPixel = this.m_sysParam.m_andorIdus.m_iXPixels / 2;
				iPixelCount = this.m_sysParam.m_andorIdus.m_iXPixels;
			}
			for (int x = 0; x < dXValues.Length; x++)
			{
				dXValues[x] = (double)(x + 1);
			}
			double[] dAvgDataBuffer;
			double dMinDiff;
			for (;;)
			{
				int[] iDataBuffer = null;
				dAvgDataBuffer = null;
				for (int i = 0; i < 2; i++)
				{
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						}
					}
					else
					{
						this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
					}
					if (i == 0)
					{
						dAvgDataBuffer = new double[iDataBuffer.Length];
					}
					for (int x2 = 0; x2 < iDataBuffer.Length; x2++)
					{
						dAvgDataBuffer[x2] += (double)iDataBuffer[x2];
					}
				}
				for (int x3 = 0; x3 < dAvgDataBuffer.Length; x3++)
				{
					dAvgDataBuffer[x3] /= 2.0;
				}
				listX = null;
				listY = null;
				this.m_spectrumData.FindPeak(dXValues, dAvgDataBuffer, 30, 5, ref listX, ref listY);
				for (int j = 0; j < listX.Count; j++)
				{
					if (listY[j] < (double)iCalibrationThreshold)
					{
						listX.RemoveAt(j);
						listY.RemoveAt(j);
						j--;
					}
				}
				for (int k = 0; k < listX.Count; k++)
				{
					for (int l = 0; l < listX.Count - 1; l++)
					{
						if (listX[l] > listX[l + 1])
						{
							double dTemp = listX[l];
							listX[l] = listX[l + 1];
							listX[l + 1] = dTemp;
						}
					}
				}
				string strPeaks = "";
				for (int m = 0; m < listX.Count; m++)
				{
					strPeaks = strPeaks + listX[m].ToString() + ",";
				}
				this.UpdateLog("Peak information : " + strPeaks);
				if (listX == null || listX.Count == 0)
				{
					break;
				}
				bool bIsUnMatched = false;
				if (iGroove <= 1200)
				{
					if (iGroove != 600)
					{
						if (iGroove == 1200)
						{
							if (listX.Count < 4 || listX.Count > 8)
							{
								bIsUnMatched = true;
							}
						}
					}
					else if (listX.Count < 12 || listX.Count > 30)
					{
						bIsUnMatched = true;
					}
				}
				else if (iGroove != 1800)
				{
					if (iGroove == 2400)
					{
						if (listX.Count < 2 || listX.Count > 5)
						{
							bIsUnMatched = true;
						}
					}
				}
				else if (listX.Count < 5 || listX.Count > 12)
				{
					bIsUnMatched = true;
				}
				if (bIsUnMatched)
				{
					goto Block_46;
				}
				double dCenterPeakPos = 0.0;
				dMinDiff = double.MaxValue;
				for (int n = 0; n < listX.Count; n++)
				{
					if (Math.Abs(listX[n] - (double)iCenterPixel) < dMinDiff)
					{
						dMinDiff = Math.Abs(listX[n] - (double)iCenterPixel);
						dCenterPeakPos = listX[n];
						iCenterIdx = n;
					}
				}
				double dPixDiff = (double)iCenterPixel - dCenterPeakPos;
				if (Math.Abs(dPixDiff) < 0.3)
				{
					goto Block_50;
				}
				double dMovement = (double)this.m_sysParam.m_calibration.m_iPulsePerPixel * dPixDiff;
				int iPulse2 = (int)((double)this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition + dMovement);
				this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
				this.m_motorControl.SetSysParam(this.m_sysParam);
				this.m_motorControl.MoveGrating(iPulse2, 0);
				this.UpdateLog("Move grating. Pixel diff : " + dPixDiff.ToString());
			}
			FileStream fs = new FileStream(Application.StartupPath + "\\cal_data.csv", FileMode.Create, FileAccess.Write);
			StreamWriter sw = new StreamWriter(fs);
			for (int x4 = 0; x4 < dAvgDataBuffer.Length; x4++)
			{
				sw.WriteLine(dAvgDataBuffer[x4]);
			}
			sw.Close();
			fs.Close();
			this.UpdateLog("Calibration lamp error.");
			MessageBox.Show("Can not execute Auto Calibration. (Calibration lamp does not work or installed grating is not matched setted grating.\nSetted grating : " + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName, "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return false;
			Block_46:
			FileStream fs2 = new FileStream(Application.StartupPath + "\\cal_data.csv", FileMode.Create, FileAccess.Write);
			StreamWriter sw2 = new StreamWriter(fs2);
			for (int x5 = 0; x5 < dAvgDataBuffer.Length; x5++)
			{
				sw2.WriteLine(dAvgDataBuffer[x5]);
			}
			sw2.Close();
			fs2.Close();
			this.UpdateLog("Peak information missmatched.");
			MessageBox.Show("Can not execute Auto Calibration. (Installed grating is not matched setted grating.)\nSetted grating : " + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName, "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			return false;
			Block_50:
			this.UpdateLog("Target peak is centered.");
			this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
			this.m_motorControl.SetSysParam(this.m_sysParam);
			double dLeftPeak = 0.0;
			double dCenterPeak = 0.0;
			double dRightPeak = 0.0;
			double dLeftIndex = 0.0;
			double dRightIndex = 0.0;
			double dTolerance = 0.0;
			if (iGroove <= 1200)
			{
				if (iGroove != 600)
				{
					if (iGroove == 1200)
					{
						dLeftPeak = 659.895;
						dLeftIndex = listX[iCenterIdx - 3];
						dCenterPeak = 692.947;
						double num = listX[iCenterIdx];
						dRightPeak = 724.517;
						dRightIndex = listX[listX.Count - 1];
						dTolerance = 0.02;
					}
				}
				else
				{
					dLeftPeak = 585.249;
					dLeftIndex = listX[0];
					dCenterPeak = 659.895;
					double num2 = listX[iCenterIdx];
					dRightPeak = 724.517;
					dRightIndex = listX[iCenterIdx + 6];
					dTolerance = 0.04;
				}
			}
			else if (iGroove != 1800)
			{
				if (iGroove == 2400)
				{
					dLeftPeak = 650.653;
					dLeftIndex = listX[0];
					dCenterPeak = 659.895;
					double num3 = listX[iCenterIdx];
					dRightPeak = 667.828;
					dRightIndex = listX[listX.Count - 1];
					dTolerance = 0.01;
				}
			}
			else
			{
				dLeftPeak = 603.0;
				dLeftIndex = listX[0];
				dCenterPeak = 621.728;
				double num4 = listX[iCenterIdx];
				dRightPeak = 638.299;
				dRightIndex = listX[listX.Count - 2];
				dTolerance = 0.01;
			}
			gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.HARMONIC && gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
			{
				dScanAngleRes = this.m_motorControl.GetGratingActualPos();
				if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection != 1 && this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
				{
					dScanAngleRes = -dScanAngleRes;
				}
			}
			dDv = 2.0 * (Math.Acos(dCenterPeak / (2.0 * Math.Sin(dScanAngleRes * 3.141592653589793 / 180.0)) * Math.Pow(10.0, -6.0) * dGroove) * 57.29577951308232);
			dDv = Math.Round(dDv, 3);
			int iMaxIteration = 5;
			double dRMin = -10.0;
			double dRMax = 10.0;
			double dMaxAccR = 0.0;
			double dMaxAccF = 0.0;
			for (int iter = 0; iter < iMaxIteration; iter++)
			{
				double dIncrement = Math.Pow(10.0, (double)(-(double)(iter + 1)));
				dMinDiff = double.MaxValue;
				for (double dR = dRMin; dR < dRMax; dR += dIncrement)
				{
					double dAlphaC = dScanAngleRes - dDv / 2.0;
					double dBetaC = dScanAngleRes + dDv / 2.0;
					double dBetaL = Math.Asin(dLeftPeak * Math.Pow(10.0, -6.0) * dGroove - Math.Sin(0.017453292519943295 * dAlphaC)) * 180.0 / 3.141592653589793;
					double dBetaR = Math.Asin(dRightPeak * Math.Pow(10.0, -6.0) * dGroove - Math.Sin(0.017453292519943295 * dAlphaC)) * 180.0 / 3.141592653589793;
					double num5 = dPixelWidth * Math.Pow(10.0, -3.0) * ((double)(iPixelCount / 2) - dLeftIndex) / ((Math.Tan(0.017453292519943295 * (-dBetaL + dBetaC + dR)) - Math.Tan(0.017453292519943295 * dR)) * Math.Cos(0.017453292519943295 * dR));
					double dRightF = dPixelWidth * Math.Pow(10.0, -3.0) * ((double)(iPixelCount / 2) - dRightIndex) / ((Math.Tan(0.017453292519943295 * (-dBetaR + dBetaC + dR)) - Math.Tan(0.017453292519943295 * dR)) * Math.Cos(0.017453292519943295 * dR));
					double dAvgF = (num5 + dRightF) / 2.0;
					dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterPeak / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
					dScanAngleB = dScanAngleA + dDv;
					dBetaL = dScanAngleB + dR - Math.Atan((dPixelWidth * Math.Pow(10.0, -3.0) * ((double)iPixelCount / 2.0 - dLeftIndex) + dAvgF * Math.Sin(0.017453292519943295 * dR)) / (dAvgF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					double num6 = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBetaL)) / (Math.Pow(10.0, -6.0) * dGroove);
					dBetaR = dScanAngleB + dR - Math.Atan((dPixelWidth * Math.Pow(10.0, -3.0) * ((double)iPixelCount / 2.0 - dRightIndex) + dAvgF * Math.Sin(0.017453292519943295 * dR)) / (dAvgF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					double dResR = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBetaR)) / (Math.Pow(10.0, -6.0) * dGroove);
					double dAvgDiff = (Math.Abs(num6 - dLeftPeak) + Math.Abs(dResR - dRightPeak)) / 2.0;
					if (dAvgDiff < dMinDiff)
					{
						dMinDiff = dAvgDiff;
						dMaxAccR = dR;
						dMaxAccF = dAvgF;
					}
				}
				dRMin = dMaxAccR - dIncrement;
				dRMax = dMaxAccR + dIncrement;
			}
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double dLPW = this.m_sysParam.m_calibration.m_dDefaultPixelWidth;
			double dEstLPW = 0.0;
			double dRPW = this.m_sysParam.m_calibration.m_dDefaultPixelWidth;
			double dEstRPW = 0.0;
			dMinDiff = double.MaxValue;
			for (;;)
			{
				double dAlphaC2 = dScanAngleRes - dDv / 2.0;
				double dBetaL2 = Math.Asin(dLeftPeak * Math.Pow(10.0, -6.0) * dGroove - Math.Sin(0.017453292519943295 * dAlphaC2)) * 180.0 / 3.141592653589793;
				dBetaL2 = dScanAngleB + dMaxAccR - Math.Atan((dLPW * Math.Pow(10.0, -3.0) * ((double)iPixelCount / 2.0 - dLeftIndex) + dMaxAccF * Math.Sin(0.017453292519943295 * dMaxAccR)) / (dMaxAccF * Math.Cos(0.017453292519943295 * dMaxAccR))) * 180.0 / 3.141592653589793;
				double dResL = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBetaL2)) / (Math.Pow(10.0, -6.0) * dGroove);
				double dDiff2 = Math.Abs(dResL - dLeftPeak);
				if (dDiff2 < dMinDiff)
				{
					dMinDiff = dDiff2;
					dEstLPW = dLPW;
				}
				if (Math.Abs(this.m_sysParam.m_calibration.m_dDefaultPixelWidth - dEstLPW) > this.m_sysParam.m_calibration.m_dPixelWidthMargin)
				{
					break;
				}
				if (dDiff2 <= dTolerance)
				{
					goto IL_1545;
				}
				if (dResL > dLeftPeak)
				{
					dLPW += 0.01;
				}
				else if (dResL < dLeftPeak)
				{
					dLPW -= 0.01;
				}
			}
			dLPW = dEstLPW;
			IL_1545:
			dMinDiff = double.MaxValue;
			for (;;)
			{
				double dAlphaC3 = dScanAngleRes - dDv / 2.0;
				double dBetaR2 = Math.Asin(dRightPeak * Math.Pow(10.0, -6.0) * dGroove - Math.Sin(0.017453292519943295 * dAlphaC3)) * 180.0 / 3.141592653589793;
				dBetaR2 = dScanAngleB + dMaxAccR - Math.Atan((dRPW * Math.Pow(10.0, -3.0) * ((double)iPixelCount / 2.0 - dRightIndex) + dMaxAccF * Math.Sin(0.017453292519943295 * dMaxAccR)) / (dMaxAccF * Math.Cos(0.017453292519943295 * dMaxAccR))) * 180.0 / 3.141592653589793;
				double dResR2 = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBetaR2)) / (Math.Pow(10.0, -6.0) * dGroove);
				double dDiff3 = Math.Abs(dResR2 - dRightPeak);
				if (dDiff3 < dMinDiff)
				{
					dMinDiff = dDiff3;
					dEstRPW = dRPW;
				}
				if (Math.Abs(this.m_sysParam.m_calibration.m_dDefaultPixelWidth - dEstRPW) > this.m_sysParam.m_calibration.m_dPixelWidthMargin)
				{
					break;
				}
				if (dDiff3 <= dTolerance)
				{
					goto IL_16E2;
				}
				if (dResR2 > dRightPeak)
				{
					dRPW -= 0.01;
				}
				else if (dResR2 < dRightPeak)
				{
					dRPW += 0.01;
				}
			}
			dRPW = dEstRPW;
			IL_16E2:
			this.m_sysParam.m_calibration.m_dPixelWidth = (dLPW + dRPW) / 2.0;
			for (int i2 = 0; i2 < this.m_sysParam.m_calibration.m_grating.Length; i2++)
			{
				this.m_sysParam.m_calibration.m_grating[i2].m_dDv = dDv;
				this.m_sysParam.m_calibration.m_grating[i2].m_dTitleAngle = dMaxAccR;
				this.m_sysParam.m_calibration.m_grating[i2].m_dFocalLength = dMaxAccF;
			}
			this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[0] = dCenterWavelength;
			this.m_sysParam.SaveParam();
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			for (int i3 = 0; i3 < this.m_sysParam.m_calibration.m_iPixelCount; i3++)
			{
				dBeta[i3] = dScanAngleB + dMaxAccR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(i3 + 1)) + dMaxAccF * Math.Sin(0.017453292519943295 * dMaxAccR)) / (dMaxAccF * Math.Cos(0.017453292519943295 * dMaxAccR))) * 180.0 / 3.141592653589793;
				dXAxisData[i3] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i3])) / (Math.Pow(10.0, -6.0) * dGroove);
			}
			for (int i4 = 0; i4 < dXAxisData.Length; i4++)
			{
				dXAxisData[i4] = Math.Round(dXAxisData[i4], 2);
			}
			this.m_spectrumData.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
			this.m_mappingData.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
			this.m_dMapXAxisData = new double[dXAxisData.Length];
			Array.Copy(dXAxisData, this.m_dMapXAxisData, dXAxisData.Length);
			this.m_spectrumData.SetXAxisData(dXAxisData);
			this.UpdateStatus("Auto Calibration...", false);
			this.m_bIsAutoCalibration = false;
			return true;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00030214 File Offset: 0x0002E414
		private void btn_manualCalibrate_Click(object sender, EventArgs e)
		{
			if (this.m_spectrumData.m_dXAxisData == null || this.m_spectrumData.m_dXAxisData.Length == 0)
			{
				MessageBox.Show("There is no data to calibrate.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.m_listManualCalibrationPixels = new List<double>();
			this.m_listManualCalibrationWavelengths = new List<double>();
			int iDataCount = 0;
			for (int i = 0; i < this.grid_calibrationValues.Rows.Count; i++)
			{
				if (this.grid_calibrationValues[1, i].Value != null && this.grid_calibrationValues[2, i].Value != null)
				{
					iDataCount++;
				}
			}
			if (this.cbx_calibrationOrder.SelectedIndex == 0 && iDataCount < 3)
			{
				return;
			}
			if (this.cbx_calibrationOrder.SelectedIndex == 1 && iDataCount < 4)
			{
				return;
			}
			for (int j = 0; j < this.grid_calibrationValues.Rows.Count; j++)
			{
				if (this.grid_calibrationValues[1, j].Value != null && this.grid_calibrationValues[2, j].Value != null)
				{
					this.m_listManualCalibrationPixels.Add(double.Parse(this.grid_calibrationValues[1, j].Value.ToString()));
					this.m_listManualCalibrationWavelengths.Add(double.Parse(this.grid_calibrationValues[2, j].Value.ToString()));
				}
			}
			this.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.cbx_manualCalibrationUnit.SelectedIndex;
			int[] iXPixels = new int[this.m_spectrumData.m_dXAxisData.Length];
			double[] dXAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
			for (int k = 0; k < iXPixels.Length; k++)
			{
				iXPixels[k] = k;
			}
			if (this.cbx_calibrationOrder.SelectedIndex == 0)
			{
				this.m_sysParam.m_calibration.m_iPolynomialOrder = 2;
			}
			else if (this.cbx_calibrationOrder.SelectedIndex == 1)
			{
				this.m_sysParam.m_calibration.m_iPolynomialOrder = 3;
			}
			this.m_sysParam.m_calibration.m_dPixel = this.m_listManualCalibrationPixels.ToArray();
			this.m_sysParam.m_calibration.m_dWavelength = this.m_listManualCalibrationWavelengths.ToArray();
			double[] dCoeff = Fit.Polynomial(this.m_sysParam.m_calibration.m_dPixel, this.m_sysParam.m_calibration.m_dWavelength, this.m_sysParam.m_calibration.m_iPolynomialOrder, DirectRegressionMethod.QR);
			for (int l = 0; l < iXPixels.Length; l++)
			{
				double dY = 0.0;
				int iSqr = this.m_sysParam.m_calibration.m_iPolynomialOrder;
				for (int m = 0; m <= this.m_sysParam.m_calibration.m_iPolynomialOrder; m++)
				{
					dY += dCoeff[this.m_sysParam.m_calibration.m_iPolynomialOrder - m] * Math.Pow((double)iXPixels[l], (double)iSqr);
					iSqr--;
				}
				dXAxisData[l] = Math.Round(dY, 2);
			}
			this.m_sysParam.m_calibration.m_type = SysParam.Calibration.CALIBRATION_TYPE.MANUAL;
			this.m_spectrumData.m_sysParam.m_calibration.m_unit = this.m_sysParam.m_calibration.m_unit;
			this.m_mappingData.m_sysParam.m_calibration.m_unit = this.m_sysParam.m_calibration.m_unit;
			this.m_spectrumData.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
			this.m_mappingData.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
			this.m_spectrumData.SetSysParam(this.m_sysParam);
			this.m_spectrumData.SetXAxisData(dXAxisData);
			this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
			LineSeriesCursor lineSeriesCursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
			lineSeriesCursor.PositionChanged -= this.cursor_PositionChanged;
			lineSeriesCursor.ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
			lineSeriesCursor.PositionChanged += this.cursor_PositionChanged;
			Band band = this.chart_spectrum.ViewXY.Bands[0];
			band.ValuesChanged -= this.band_ValuesChanged;
			band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
			band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
			band.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
			band.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
			band.ValuesChanged += this.band_ValuesChanged;
			for (int n = 0; n < this.m_spectrumData.m_listRois.Count; n++)
			{
				Band band2 = this.chart_spectrum.ViewXY.Bands[n + 1];
				band2.ValuesChanged -= this.band_ValuesChanged;
				band2.MinLimit = this.m_spectrumData.m_dXAxisData[0];
				band2.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
				band2.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[n].m_iStartIdx];
				band2.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[n].m_iEndIdx];
				band2.ValuesChanged += this.band_ValuesChanged;
			}
			this.UpdateChart();
			this.UpdateSpectrumImageChart();
			this.Update3DChart();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000307A8 File Offset: 0x0002E9A8
		private void btn_manualCalibrationReset_Click(object sender, EventArgs e)
		{
			if (this.m_spectrumData.m_dXAxisData == null || this.m_spectrumData.m_dXAxisData.Length == 0)
			{
				MessageBox.Show("There is no data to calibrate.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			double[] dXAxisData = new double[this.m_spectrumData.m_dXAxisData.Length];
			for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
			{
				dXAxisData[i] = (double)i;
			}
			this.m_sysParam.m_calibration.m_type = SysParam.Calibration.CALIBRATION_TYPE.MANUAL;
			this.m_spectrumData.SetSysParam(this.m_sysParam);
			this.m_spectrumData.SetXAxisData(dXAxisData);
			this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
			this.m_spectrumData.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.INDEX;
			this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.INDEX;
			LineSeriesCursor lineSeriesCursor = this.chart_spectrum.ViewXY.LineSeriesCursors[0];
			lineSeriesCursor.PositionChanged -= this.cursor_PositionChanged;
			lineSeriesCursor.ValueAtXAxis = this.m_spectrumData.m_dXAxisData[this.m_iCrosshairPos];
			lineSeriesCursor.PositionChanged += this.cursor_PositionChanged;
			Band band = this.chart_spectrum.ViewXY.Bands[0];
			band.ValuesChanged -= this.band_ValuesChanged;
			band.MinLimit = this.m_spectrumData.m_dXAxisData[0];
			band.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
			band.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
			band.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
			band.ValuesChanged += this.band_ValuesChanged;
			for (int j = 0; j < this.m_spectrumData.m_listRois.Count; j++)
			{
				Band band2 = this.chart_spectrum.ViewXY.Bands[j + 1];
				band2.ValuesChanged -= this.band_ValuesChanged;
				band2.MinLimit = this.m_spectrumData.m_dXAxisData[0];
				band2.MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
				band2.ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[j].m_iStartIdx];
				band2.ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_listRois[j].m_iEndIdx];
				band2.ValuesChanged += this.band_ValuesChanged;
			}
			this.UpdateChart();
			this.UpdateSpectrumImageChart();
			this.Update3DChart();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00030A4C File Offset: 0x0002EC4C
		private void cbx_xCalibrationUnit_SelectedIndexChanged(object sender, EventArgs e)
		{
			int iSelectedIndex = this.cbx_xCalibrationUnit.SelectedIndex;
			double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
			double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
			double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
			double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
			int iStep = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
			double dRayleighWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
			double dCenter = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[iSelectedIndex];
			double dMin = 0.0;
			double dMax = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax;
			if (iSelectedIndex != 0 && iSelectedIndex == 1)
			{
				dCenter = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenter * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
				dMin = -5000.0;
				dMax = 5000.0;
			}
			double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			double dScanAngleB = dScanAngleA + dDv;
			double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			for (int i = 0; i < this.m_sysParam.m_calibration.m_iPixelCount; i++)
			{
				dBeta[i] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - 1.0 - (double)i) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
				dXAxisData[i] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i])) / (Math.Pow(10.0, -6.0) * dGroove);
			}
			this.tbx_xCalibrationCenter.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[iSelectedIndex].ToString();
			this.lb_xCalRangeMin.Text = dMin.ToString();
			this.lb_xCalRangeMax.Text = dMax.ToString();
			if (iSelectedIndex != 0 && iSelectedIndex == 1)
			{
				for (int j = 0; j < this.m_sysParam.m_calibration.m_iPixelCount; j++)
				{
					dXAxisData[j] = Math.Pow(10.0, 7.0) * (1.0 / dRayleighWavelength - 1.0 / dXAxisData[j]);
				}
			}
			for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
			{
				dXAxisData[k] = Math.Round(dXAxisData[k], 2);
			}
			this.hScrollBar_xCalRange.ValueChanged -= this.hScrollBar_xCalRange_ValueChanged;
			this.hScrollBar_xCalRange.Minimum = (int)(dMin * 100.0);
			this.hScrollBar_xCalRange.Maximum = (int)(dMax * 100.0);
			this.hScrollBar_xCalRange.Value = (int)(this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[iSelectedIndex] * 100.0);
			this.hScrollBar_xCalRange.ValueChanged += this.hScrollBar_xCalRange_ValueChanged;
			this.tbx_xCalLeftSide.Text = dXAxisData[0].ToString();
			this.tbx_xCalCenter.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[iSelectedIndex].ToString();
			this.tbx_xCalRightSide.Text = dXAxisData[dXAxisData.Length - 1].ToString();
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00030FB4 File Offset: 0x0002F1B4
		private void tbx_xCalibrationOffset_KeyDown(object sender, KeyEventArgs e)
		{
			this.UpdateLog("Change x calibration offset");
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					double dOffset = 0.0;
					if (!double.TryParse(this.tbx_xCalibrationOffset.Text, out dOffset))
					{
						MessageBox.Show("Offset should be a floating point value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dOffset = dOffset;
						for (int i = 0; i < this.m_spectrumData.m_dXAxisData.Length; i++)
						{
							this.m_spectrumData.m_dXAxisData[i] = this.m_spectrumData.m_dXAxisData[i] + dOffset;
							this.m_spectrumData.m_dXAxisData[i] = Math.Round(this.m_spectrumData.m_dXAxisData[i], 2);
						}
						this.UpdateChart();
						this.UpdateSpectrumImageChart();
						this.Update3DChart();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000310D8 File Offset: 0x0002F2D8
		private void btn_xCalibrate_Click(object sender, EventArgs e)
		{
			this.UpdateLog("X calibration - event");
			try
			{
				if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeMotor)
				{
					MessageBox.Show("Spectroscopy ccd or Motor does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning || this.m_bIsProcessMapping)
				{
					MessageBox.Show("During acquisition process can not calibrate.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					double dCenterWavelength = 0.0;
					if (!double.TryParse(this.tbx_xCalibrationCenter.Text, out dCenterWavelength))
					{
						MessageBox.Show("Center wavelength should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (this.m_sysParam.m_calibration.m_dCurrentRayleigh == 0.0 && this.cbx_xCalibrationUnit.SelectedIndex != 0)
					{
						MessageBox.Show("If the laser was not selected specific rayleigh wavelength, calibration unit should be selected 'nm'.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (this.m_sysParam.m_calibration.m_iSelectedGrating != this.cbx_currentGrating.SelectedIndex)
					{
						MessageBox.Show("If change grating type should do 'Reset' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						this.m_sysParam.m_calibration.m_iSelectedRayleigh = this.cbx_laserFilter.SelectedIndex;
						double dMin = 0.0;
						double dMax = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax;
						double dOrgCenter = dCenterWavelength;
						switch (this.cbx_xCalibrationUnit.SelectedIndex)
						{
						case 0:
							this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH;
							this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
							this.m_mappingData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
							break;
						case 1:
							dCenterWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenterWavelength * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
							dMin = 0.0;
							dMax = Math.Pow(10.0, 7.0) * (1.0 / this.m_sysParam.m_calibration.m_dCurrentRayleigh - 1.0 / dMax);
							this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT;
							this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.RAMAN_SHIFT;
							this.m_mappingData.m_xAxisUnit = Constants.XAXIS_UNIT.RAMAN_SHIFT;
							break;
						case 2:
							dCenterWavelength = 1240.0 / dCenterWavelength;
							dMin = 0.0;
							dMax = 1240.0 / dMax;
							this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT;
							this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.ELECTRONVOLT;
							this.m_mappingData.m_xAxisUnit = Constants.XAXIS_UNIT.ELECTRONVOLT;
							break;
						}
						if (dOrgCenter < dMin || dOrgCenter > dMax)
						{
							MessageBox.Show(string.Concat(new string[]
							{
								"The selected grating can be moved only ",
								Math.Round(dMin, 2).ToString(),
								" ~ ",
								Math.Round(dMax, 2).ToString(),
								"."
							}), "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else
						{
							this.UpdateStatus("X Calibration...", true);
							this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[this.cbx_xCalibrationUnit.SelectedIndex] = dOrgCenter;
							this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dOffset = 0.0;
							this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iUnit = this.cbx_xCalibrationUnit.SelectedIndex;
							this.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.cbx_xCalibrationUnit.SelectedIndex;
							if (this.m_bIsImageCcdAcquiring)
							{
								if (this.m_bIsOpticalImageRecording)
								{
									this.m_bIsOpticalImageRecording = false;
									this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
									this.m_opticalImageVideoWriter.Dispose();
								}
								switch (this.m_sysParam._imgCcdType)
								{
								case SysParam.IMG_CCD_TYPE.MIGHTEX:
									this.m_mightexCcdControl.StopFrameGrab();
									this.m_mightexCcdControl.FreeImageMem();
									break;
								case SysParam.IMG_CCD_TYPE.POINT_GREY:
									this.m_pointGreyCcdControl.StopGrab();
									break;
								case SysParam.IMG_CCD_TYPE.TOUPTEK:
									this.m_touptekCcdControl.StopFrameGrab();
									break;
								}
								this.m_bIsImageCcdAcquiring = false;
								this.btn_playImageCcd.Text = "Play";
								this.btn_AutoShutterNDFilter.Enabled = false;
							}
							if (this.m_motorControl != null && this.m_bIsInitializeMotor)
							{
								this.cbx_pinHole.Enabled = false;
								this.cbx_ndFilter.Enabled = false;
								this.numUpDown_ndFilter.Enabled = false;
								this.cbx_laserFilter.Enabled = false;
								this.cbx_beamSplitter.Enabled = false;
								Application.DoEvents();
								int iPulse = 0;
								this.m_motorControl.GetCurrentPos(4, ref iPulse);
								if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
								{
									this.m_motorControl.MoveHome(4);
								}
								this.m_motorControl.MoveBeamSplitter(1);
								this.cbx_pinHole.Enabled = true;
								this.cbx_ndFilter.Enabled = true;
								this.numUpDown_ndFilter.Enabled = true;
								this.cbx_laserFilter.Enabled = true;
								this.cbx_beamSplitter.Enabled = true;
								Application.DoEvents();
							}
							this.XCalibration();
							for (int i = 1; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
							{
								this.chart_spectrum.ViewXY.Bands.RemoveAt(i);
								i--;
							}
							this.m_spectrumData.m_listRois.Clear();
							this.UpdateROI();
							this.m_iCrosshairPos = 0;
							this.m_iWindowStart = 0;
							this.m_iWindowEnd = 49;
							this.m_spectrumData.SetSysParam(this.m_sysParam);
							this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
							this.toolStripComboBox_xAxisUnit.SelectedIndex = (int)this.m_sysParam.m_calibration.m_unit;
							this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
							SysParam _sysParam = new SysParam(true);
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									_sysParam.m_andorEM = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
									this.m_andorEMControl.UpdateParameter(true);
									this.m_andorEMControl.SetupSpectorscopyCCD(false);
								}
							}
							else
							{
								_sysParam.m_andorIdus = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
								this.m_andorIdusControl.UpdateParameter(true);
								this.m_andorIdusControl.SetupSpectorscopyCCD(false);
							}
							this.UpdateStatus("X Calibration...", true);
							this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
							this.btn_acquireSingle_Click(null, null);
							while (!this.m_bIsAcqDone)
							{
								Constants.Delay(1);
							}
							this.UpdateStatus("X Calibration...", true);
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_sysParam.m_andorEM = (SysParam.AndorEM)_sysParam.m_andorEM.Clone();
								}
							}
							else
							{
								this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_sysParam.m_andorIdus.Clone();
							}
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.SetSysParam(this.m_sysParam);
									this.m_andorEMControl.UpdateParameter(false);
									this.m_andorEMControl.SetupSpectorscopyCCD(false);
								}
							}
							else
							{
								this.m_andorIdusControl.SetSysParam(this.m_sysParam);
								this.m_andorIdusControl.UpdateParameter(false);
								this.m_andorIdusControl.SetupSpectorscopyCCD(false);
							}
							this.UpdateStatus("X Calibration...", true);
							this.UpdateStatus("Done X Calibration", false);
							this.m_sysParam.SaveParam();
							this.hScrollBar_xCalRange.ValueChanged -= this.hScrollBar_xCalRange_ValueChanged;
							this.hScrollBar_xCalRange.Minimum = (int)(dMin * 100.0);
							this.hScrollBar_xCalRange.Maximum = (int)(dMax * 100.0);
							this.hScrollBar_xCalRange.Value = (int)(this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[this.cbx_xCalibrationUnit.SelectedIndex] * 100.0);
							this.hScrollBar_xCalRange.ValueChanged += this.hScrollBar_xCalRange_ValueChanged;
							this.tbx_xCalLeftSide.Text = this.m_spectrumData.m_dXAxisData[0].ToString();
							this.tbx_xCalCenter.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[this.cbx_xCalibrationUnit.SelectedIndex].ToString();
							this.tbx_xCalRightSide.Text = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1].ToString();
							this.tbx_xCalibrationOffset.Text = "0";
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Done X Calibration", false);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00031A74 File Offset: 0x0002FC74
		private void btn_xCalibrationReset_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Reset calibration - event");
			try
			{
				if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeMotor)
				{
					MessageBox.Show("Spectroscopy ccd or Motor does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning || this.m_bIsProcessMapping)
				{
					MessageBox.Show("During acquisition process can not calibrate.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					this.UpdateStatus("Auto Calibration...", true);
					SysParam.AndorIdus _idusParam = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
					SysParam.AndorEM _emParam = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
					this.m_sysParam.m_calibration.m_iSelectedGrating = this.cbx_currentGrating.SelectedIndex;
					SysParam.Calibration.CALIBRATION_TYPE type = this.m_sysParam.m_calibration.m_type;
					if (type != SysParam.Calibration.CALIBRATION_TYPE.AUTO_RESET)
					{
						if (type == SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
						{
							this.m_motorControl.LedOnOff(true);
							if (this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove < 1100.0)
							{
								if (!this.ResetXCalibration())
								{
									MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
									this.UpdateStatus("Auto Calibration...", false);
									return;
								}
							}
							else if (!this.AutoXCalibration())
							{
								MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								this.UpdateStatus("Auto Calibration...", false);
								return;
							}
							this.m_motorControl.LedOnOff(false);
						}
					}
					else
					{
						this.m_motorControl.LedOnOff(true);
						if (!this.ResetXCalibration())
						{
							MessageBox.Show("Could not initialize system. Please check the device.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							this.UpdateStatus("Auto Calibration...", false);
							return;
						}
						this.m_motorControl.LedOnOff(false);
					}
					this.m_sysParam.m_calibration.m_unit = SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH;
					this.m_spectrumData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
					this.m_mappingData.m_xAxisUnit = Constants.XAXIS_UNIT.WAVELENGTH;
					for (int i = 1; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
					{
						this.chart_spectrum.ViewXY.Bands.RemoveAt(i);
						i--;
					}
					this.m_spectrumData.m_listRois.Clear();
					this.UpdateROI();
					this.m_iCrosshairPos = 0;
					this.m_iWindowStart = 0;
					this.m_iWindowEnd = 49;
					this.m_spectrumData.SetSysParam(this.m_sysParam);
					this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
					this.toolStripComboBox_xAxisUnit.SelectedIndex = -1;
					this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.UpdateParameter(true);
							this.m_andorEMControl.SetupSpectorscopyCCD(false);
						}
					}
					else
					{
						this.m_andorIdusControl.UpdateParameter(true);
						this.m_andorIdusControl.SetupSpectorscopyCCD(false);
					}
					this.UpdateStatus("Test Measuring...", true);
					this.btn_acquireSingle_Click(null, null);
					while (!this.m_bIsAcqDone)
					{
						Constants.Delay(1);
					}
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_sysParam.m_andorEM = (SysParam.AndorEM)_emParam.Clone();
							this.m_andorEMControl.SetSysParam(this.m_sysParam);
							this.m_andorEMControl.UpdateParameter(false);
							this.m_andorEMControl.SetupSpectorscopyCCD(false);
						}
					}
					else
					{
						this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_idusParam.Clone();
						this.m_andorIdusControl.SetSysParam(this.m_sysParam);
						this.m_andorIdusControl.UpdateParameter(false);
						this.m_andorIdusControl.SetupSpectorscopyCCD(false);
					}
					type = this.m_sysParam.m_calibration.m_type;
					if (type != SysParam.Calibration.CALIBRATION_TYPE.AUTO_RESET)
					{
						if (type == SysParam.Calibration.CALIBRATION_TYPE.FULL_AUTO)
						{
							this.m_motorControl.LedOnOff(false);
							this.m_motorControl.MoveLaserFilter(this.cbx_laserFilter.SelectedIndex);
							this.tbx_xCalibrationCenter.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[0].ToString();
							this.lb_xCalRangeMin.Text = "0";
							this.lb_xCalRangeMax.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax.ToString();
							this.tbx_xCalLeftSide.Text = this.m_spectrumData.m_dXAxisData[0].ToString();
							this.tbx_xCalCenter.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[0].ToString();
							this.tbx_xCalRightSide.Text = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1].ToString();
							this.hScrollBar_xCalRange.ValueChanged -= this.hScrollBar_xCalRange_ValueChanged;
							this.hScrollBar_xCalRange.Minimum = 0;
							this.hScrollBar_xCalRange.Maximum = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax * 100;
							this.hScrollBar_xCalRange.Value = (int)(this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[0] * 100.0);
							this.hScrollBar_xCalRange.ValueChanged += this.hScrollBar_xCalRange_ValueChanged;
						}
					}
					else
					{
						this.tbx_xCalibrationCenter.Text = "0";
						this.lb_xCalRangeMin.Text = "0";
						this.lb_xCalRangeMax.Text = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax.ToString();
						this.tbx_xCalLeftSide.Text = this.m_spectrumData.m_dXAxisData[0].ToString();
						this.tbx_xCalCenter.Text = "0";
						this.tbx_xCalRightSide.Text = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1].ToString();
						this.hScrollBar_xCalRange.ValueChanged -= this.hScrollBar_xCalRange_ValueChanged;
						this.hScrollBar_xCalRange.Minimum = 0;
						this.hScrollBar_xCalRange.Maximum = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax * 100;
						this.hScrollBar_xCalRange.Value = 0;
						this.hScrollBar_xCalRange.ValueChanged += this.hScrollBar_xCalRange_ValueChanged;
					}
					this.cbx_xCalibrationUnit.SelectedIndexChanged -= this.cbx_xCalibrationUnit_SelectedIndexChanged;
					this.cbx_xCalibrationUnit.SelectedIndex = 0;
					this.cbx_xCalibrationUnit.SelectedIndexChanged += this.cbx_xCalibrationUnit_SelectedIndexChanged;
					this.tbx_xCalibrationOffset.Text = "0";
					this.UpdateStatus("Done Auto Calibration", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Done Auto Calibration", false);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0003220C File Offset: 0x0003040C
		private void tbx_siFirstOrder_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				double dSiFirstOrder = 0.0;
				if (!double.TryParse(this.tbx_siFirstOrder.Text, out dSiFirstOrder))
				{
					MessageBox.Show("Si value should be a floating point value greater than 0.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.m_sysParam.m_calibration.m_dCurrentRayleigh == 0.0)
				{
					MessageBox.Show("Laser filter should be selected specific rayleigh wavelength.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				double dSi = 520.07;
				double dRayleigh = dSiFirstOrder / (dSiFirstOrder * dSi * Math.Pow(10.0, -7.0) + 1.0);
				dRayleigh = Math.Round(dRayleigh, 3);
				this.tbx_laserRayleigh.Text = dRayleigh.ToString();
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000322E0 File Offset: 0x000304E0
		private void ckb_xCalManualRange_CheckedChanged(object sender, EventArgs e)
		{
			this.tbx_xCalLeftSide.Enabled = this.ckb_xCalManualRange.Checked;
			this.tbx_xCalRightSide.Enabled = this.ckb_xCalManualRange.Checked;
			this.btn_setXCalManualRange.Enabled = this.ckb_xCalManualRange.Checked;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00032330 File Offset: 0x00030530
		private void btn_setXCalManualRange_Click(object sender, EventArgs e)
		{
			double dOrgLeftSide = this.m_spectrumData.m_dXAxisData[0];
			double dOrgRightSide = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
			double dLeftSide = 0.0;
			double dRightSide = 0.0;
			if (!double.TryParse(this.tbx_xCalLeftSide.Text, out dLeftSide) || dLeftSide < dOrgLeftSide)
			{
				MessageBox.Show("Left side value should be a floating point value greater than " + dOrgLeftSide.ToString() + ".", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (!double.TryParse(this.tbx_xCalRightSide.Text, out dRightSide) || dRightSide < dOrgRightSide)
			{
				MessageBox.Show("Right side value should be a floating point value smaller than " + dOrgRightSide.ToString() + ".", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.UpdateStatus("X Calibration...", true);
			double dMinDiff = double.MaxValue;
			int iIdx = 0;
			for (int x = 0; x < this.m_spectrumData.m_dXAxisData.Length; x++)
			{
				double dDiff = Math.Abs(dLeftSide - this.m_spectrumData.m_dXAxisData[x]);
				if (dDiff < dMinDiff)
				{
					dMinDiff = dDiff;
					iIdx = x;
				}
			}
			this.m_sysParam.m_calibration.m_dMinValue = dLeftSide;
			this.m_sysParam.m_calibration.m_iMinIdx = iIdx;
			dMinDiff = double.MaxValue;
			iIdx = 0;
			for (int x2 = this.m_spectrumData.m_dXAxisData.Length - 1; x2 >= 0; x2--)
			{
				double dDiff = Math.Abs(dRightSide - this.m_spectrumData.m_dXAxisData[x2]);
				if (dDiff < dMinDiff)
				{
					dMinDiff = dDiff;
					iIdx = x2;
				}
			}
			this.m_sysParam.m_calibration.m_dMaxValue = dRightSide;
			this.m_sysParam.m_calibration.m_iMaxIdx = iIdx;
			int iLength = this.m_sysParam.m_calibration.m_iMaxIdx - this.m_sysParam.m_calibration.m_iMinIdx + 1;
			double[] dXAxisData = new double[iLength];
			Array.Copy(this.m_spectrumData.m_dXAxisData, this.m_sysParam.m_calibration.m_iMinIdx, dXAxisData, 0, iLength);
			this.m_spectrumData.m_dXAxisData = new double[iLength];
			Array.Copy(dXAxisData, this.m_spectrumData.m_dXAxisData, iLength);
			for (int i = 1; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
			{
				this.chart_spectrum.ViewXY.Bands.RemoveAt(i);
				i--;
			}
			this.m_spectrumData.m_listRois.Clear();
			this.UpdateROI();
			this.m_iCrosshairPos = 0;
			this.m_iWindowStart = 0;
			this.m_iWindowEnd = 49;
			SysParam _sysParam = new SysParam(true);
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					_sysParam.m_andorEM = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
					this.m_andorEMControl.UpdateParameter(true);
					this.m_andorEMControl.SetupSpectorscopyCCD(false);
				}
			}
			else
			{
				_sysParam.m_andorIdus = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
				this.m_andorIdusControl.UpdateParameter(true);
				this.m_andorIdusControl.SetupSpectorscopyCCD(false);
			}
			this.m_spectrumData.m_dataType = Constants.DATA_TYPE.SINGLE;
			this.btn_acquireSingle_Click(null, null);
			while (!this.m_bIsAcqDone)
			{
				Constants.Delay(1);
			}
			this.UpdateStatus("X Calibration...", true);
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_sysParam.m_andorEM = (SysParam.AndorEM)_sysParam.m_andorEM.Clone();
				}
			}
			else
			{
				this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_sysParam.m_andorIdus.Clone();
			}
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_andorEMControl.SetSysParam(this.m_sysParam);
					this.m_andorEMControl.UpdateParameter(false);
					this.m_andorEMControl.SetupSpectorscopyCCD(false);
				}
			}
			else
			{
				this.m_andorIdusControl.SetSysParam(this.m_sysParam);
				this.m_andorIdusControl.UpdateParameter(false);
				this.m_andorIdusControl.SetupSpectorscopyCCD(false);
			}
			this.UpdateStatus("X Calibration...", false);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00032768 File Offset: 0x00030968
		private void cbx_manualCalibrationUnit_SelectedIndexChanged(object sender, EventArgs e)
		{
			int selectedIndex = this.cbx_manualCalibrationUnit.SelectedIndex;
			if (selectedIndex == 0)
			{
				this.grid_calibrationValues.Columns[2].HeaderText = "nm";
				return;
			}
			if (selectedIndex != 1)
			{
				return;
			}
			this.grid_calibrationValues.Columns[2].HeaderText = "cm-1";
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000327C0 File Offset: 0x000309C0
		private void btn_reAlignment_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("This function is only allowed to engineer. If this function is used without permission of the engineer, it may cause serious damage to device. Do you want to proceed?", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
			{
				return;
			}
			int iLaserFilterIdx = 1;
			int iGratingIdx = 3;
			int[] iDataBuffer = null;
			double[] dAvgDataBuffer = null;
			double dTargetX = 0.0;
			double dTargetY = 0.0;
			SysParam.CCD_TYPE ccdType;
			for (int i = 0; i < 2; i++)
			{
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
					}
				}
				else
				{
					this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
				}
				if (i == 0)
				{
					dAvgDataBuffer = new double[iDataBuffer.Length];
				}
				for (int x = 0; x < iDataBuffer.Length; x++)
				{
					dAvgDataBuffer[x] += (double)iDataBuffer[x];
				}
			}
			for (int x2 = 0; x2 < dAvgDataBuffer.Length; x2++)
			{
				dAvgDataBuffer[x2] /= 2.0;
			}
			double[] dXAxisData = new double[iDataBuffer.Length];
			for (int j = 0; j < iDataBuffer.Length; j++)
			{
				dXAxisData[j] = (double)j;
				if (dTargetY < dAvgDataBuffer[j])
				{
					dTargetY = dAvgDataBuffer[j];
				}
			}
			if (dTargetY < 5000.0)
			{
				MessageBox.Show("Could not found reference peak. Please set the silicon wafer on to sample stage and then acquire signal until maximum counts is greater than 5,000.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.UpdateStatus("Process Re-Alignment...", true);
			this.m_motorControl.MoveHome(iGratingIdx);
			SysParam _sysParam = new SysParam(true);
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					_sysParam.m_andorEM = (SysParam.AndorEM)this.m_sysParam.m_andorEM.Clone();
					this.m_andorEMControl.UpdateParameter(true);
					this.m_andorEMControl.SetupSpectorscopyCCD(false);
				}
			}
			else
			{
				_sysParam.m_andorIdus = (SysParam.AndorIdus)this.m_sysParam.m_andorIdus.Clone();
				this.m_andorIdusControl.UpdateParameter(true);
				this.m_andorIdusControl.SetupSpectorscopyCCD(false);
			}
			this.UpdateStatus("Process Re-Alignment...", true);
			for (int k = 0; k < 2; k++)
			{
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
					}
				}
				else
				{
					this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
				}
				if (k == 0)
				{
					dAvgDataBuffer = new double[iDataBuffer.Length];
				}
				for (int x3 = 0; x3 < iDataBuffer.Length; x3++)
				{
					dAvgDataBuffer[x3] += (double)iDataBuffer[x3];
				}
			}
			for (int x4 = 0; x4 < dAvgDataBuffer.Length; x4++)
			{
				dAvgDataBuffer[x4] /= 2.0;
			}
			SpectrumData.Analysis.CalculateRealPeakPos(dXAxisData, dAvgDataBuffer, out dTargetX);
			this.m_motorControl.MoveHome(iLaserFilterIdx);
			this.m_motorControl.MoveLaserFilter(this.m_sysParam.m_motor.m_motorInfos[iLaserFilterIdx].m_iPosTable.Length - 1);
			this.m_motorControl.LedOnOff(true);
			double dPPP = 1150.0;
			int iCurrentPulse = 0;
			for (;;)
			{
				double dCurrentX = 0.0;
				double dCurrentY = 0.0;
				for (int l = 0; l < 2; l++)
				{
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						}
					}
					else
					{
						this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
					}
					if (l == 0)
					{
						dAvgDataBuffer = new double[iDataBuffer.Length];
					}
					for (int x5 = 0; x5 < iDataBuffer.Length; x5++)
					{
						dAvgDataBuffer[x5] += (double)iDataBuffer[x5];
					}
				}
				for (int x6 = 0; x6 < dAvgDataBuffer.Length; x6++)
				{
					dAvgDataBuffer[x6] /= 2.0;
				}
				for (int m = 0; m < iDataBuffer.Length; m++)
				{
					if (dCurrentY < dAvgDataBuffer[m])
					{
						dCurrentY = dAvgDataBuffer[m];
					}
				}
				SpectrumData.Analysis.CalculateRealPeakPos(dXAxisData, dAvgDataBuffer, out dCurrentX);
				double num = (double)this.m_sysParam.m_calibration.m_iPeakThreshold;
				if (Math.Abs(dTargetX - dCurrentX) <= 0.1)
				{
					break;
				}
				this.m_motorControl.GetCurrentPos(iLaserFilterIdx, ref iCurrentPulse);
				int iMovement = (int)((dTargetX - dCurrentX) * dPPP);
				iMovement += iCurrentPulse;
				this.m_motorControl.MotorMove(iLaserFilterIdx, iMovement);
			}
			this.m_motorControl.GetCurrentPos(iLaserFilterIdx, ref this.m_sysParam.m_motor.m_motorInfos[iLaserFilterIdx].m_iCurrentPosition);
			this.m_sysParam.m_motor.m_motorInfos[iLaserFilterIdx].m_iPosTable[this.m_sysParam.m_motor.m_motorInfos[iLaserFilterIdx].m_iPosTable.Length - 1] = this.m_sysParam.m_motor.m_motorInfos[iLaserFilterIdx].m_iCurrentPosition * -1;
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_sysParam.m_andorEM = (SysParam.AndorEM)_sysParam.m_andorEM.Clone();
					this.m_andorEMControl.SetSysParam(this.m_sysParam);
					this.m_andorEMControl.UpdateParameter(false);
					this.m_andorEMControl.SetupSpectorscopyCCD(false);
				}
			}
			else
			{
				this.m_sysParam.m_andorIdus = (SysParam.AndorIdus)_sysParam.m_andorIdus.Clone();
				this.m_andorIdusControl.SetSysParam(this.m_sysParam);
				this.m_andorIdusControl.UpdateParameter(false);
				this.m_andorIdusControl.SetupSpectorscopyCCD(false);
			}
			this.m_sysParam.SaveParam();
			this.UpdateStatus("Process Re-Alignment...", true);
			this.m_motorControl.SetSysParam(this.m_sysParam);
			this.m_motorControl.MoveLaserFilter(this.cbx_laserFilter.SelectedIndex);
			this.m_motorControl.LedOnOff(false);
			this.m_motorControl.MovePinHole(this.cbx_pinHole.SelectedIndex);
			this.UpdateStatus("Process Re-Alignment...", false);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00032D58 File Offset: 0x00030F58
		private void btn_reCalibration_Click(object sender, EventArgs e)
		{
			this.UpdateStatus("Process Re-Calibration...", true);
			int iLen = 0;
			int[] iCenterDataBuffer = null;
			int[] iDataBuffer = null;
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					iLen = this.m_sysParam.m_andorEM.m_iXPixels;
				}
			}
			else
			{
				iLen = this.m_sysParam.m_andorIdus.m_iXPixels;
			}
			for (int i = 0; i < 2; i++)
			{
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
					}
				}
				else
				{
					this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
				}
				if (i == 0)
				{
					iCenterDataBuffer = new int[iLen];
				}
				for (int x = 0; x < iLen; x++)
				{
					iCenterDataBuffer[x] += iDataBuffer[x];
				}
			}
			for (int x2 = 0; x2 < iLen; x2++)
			{
				iCenterDataBuffer[x2] /= 2;
			}
			int iMax = int.MinValue;
			for (int j = 0; j < iLen; j++)
			{
				if (iCenterDataBuffer[j] > iMax)
				{
					iMax = iCenterDataBuffer[j];
				}
			}
			if (iMax < 5000)
			{
				MessageBox.Show("Could not find any valid peak. Please check the measurement condition.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.UpdateStatus("Process Re-Calibration...", false);
				return;
			}
			double dCenter = 520.0;
			double dCurrentRayleigh = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
			dCenter = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenter * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
			double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
			double dStep = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
			double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
			double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
			double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
			double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			double dScanAngleB = dScanAngleA + dDv;
			double dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
			double dResStep = dScanAngleRes * dStep / 360.0;
			dResStep = -dResStep;
			int iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
			SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
			{
				if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
				{
					double dDiff = 0.0;
					dResStep += (double)iOffset;
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
					this.m_motorControl.SetSysParam(this.m_sysParam);
					this.m_motorControl.MoveGrating((int)dResStep, 0);
					for (;;)
					{
						double dDegree = this.m_motorControl.GetGratingActualPos();
						if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
						{
							dDiff = dScanAngleRes - dDegree;
						}
						else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
						{
							dDiff = dScanAngleRes + dDegree;
						}
						if (Math.Abs(dDiff) < 0.0002)
						{
							break;
						}
						int iPulse = (int)(dDiff / 0.00018);
						iPulse = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse;
						this.m_motorControl.MoveGrating(iPulse, 0);
					}
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
					this.m_motorControl.SetSysParam(this.m_sysParam);
				}
			}
			else
			{
				this.m_motorControl.MoveGrating((int)dResStep, 0);
			}
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					iLen = this.m_sysParam.m_andorEM.m_iXPixels;
				}
			}
			else
			{
				iLen = this.m_sysParam.m_andorIdus.m_iXPixels;
			}
			for (int k = 0; k < 2; k++)
			{
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
					}
				}
				else
				{
					this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
				}
				if (k == 0)
				{
					iCenterDataBuffer = new int[iLen];
				}
				for (int x3 = 0; x3 < iLen; x3++)
				{
					iCenterDataBuffer[x3] += iDataBuffer[x3];
				}
			}
			for (int x4 = 0; x4 < iLen; x4++)
			{
				iCenterDataBuffer[x4] /= 2;
			}
			double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			for (int l = 0; l < this.m_sysParam.m_calibration.m_iPixelCount; l++)
			{
				dBeta[l] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(l + 1)) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
				dXAxisData[l] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[l])) / (Math.Pow(10.0, -6.0) * dGroove);
			}
			for (int m = 0; m < dXAxisData.Length; m++)
			{
				dXAxisData[m] = Math.Round(dXAxisData[m], 2);
			}
			double[] dYAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			Array.Copy(iCenterDataBuffer, dYAxisData, this.m_sysParam.m_calibration.m_iPixelCount);
			List<double> listX = null;
			List<double> listY = null;
			this.m_spectrumData.FindPeak(dXAxisData, dYAxisData, 1, 1, ref listX, ref listY);
			double dCenterPeak = listX[0];
			int iLSidePixel = (int)((double)this.m_sysParam.m_calibration.m_iPixelCount * 0.8);
			int iRSidePixel = (int)((double)this.m_sysParam.m_calibration.m_iPixelCount * 0.2);
			double dLCenter = dXAxisData[iLSidePixel];
			double dRCenter = dXAxisData[iRSidePixel];
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dLCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
			dResStep = dScanAngleRes * dStep / 360.0;
			dResStep = -dResStep;
			iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
			gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
			{
				if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
				{
					double dDiff2 = 0.0;
					dResStep += (double)iOffset;
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
					this.m_motorControl.SetSysParam(this.m_sysParam);
					this.m_motorControl.MoveGrating((int)dResStep, 0);
					for (;;)
					{
						double dDegree2 = this.m_motorControl.GetGratingActualPos();
						if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
						{
							dDiff2 = dScanAngleRes - dDegree2;
						}
						else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
						{
							dDiff2 = dScanAngleRes + dDegree2;
						}
						if (Math.Abs(dDiff2) < 0.0002)
						{
							break;
						}
						int iPulse2 = (int)(dDiff2 / 0.00018);
						iPulse2 = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse2;
						this.m_motorControl.MoveGrating(iPulse2, 0);
					}
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
					this.m_motorControl.SetSysParam(this.m_sysParam);
				}
			}
			else
			{
				this.m_motorControl.MoveGrating((int)dResStep, 0);
			}
			int[] iLSideDataBuffer = null;
			int iPeakIndex;
			do
			{
				for (int n = 0; n < 2; n++)
				{
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						}
					}
					else
					{
						this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
					}
					if (n == 0)
					{
						iLSideDataBuffer = new int[iLen];
					}
					for (int x5 = 0; x5 < iLen; x5++)
					{
						iLSideDataBuffer[x5] += iDataBuffer[x5];
					}
				}
				for (int x6 = 0; x6 < iLen; x6++)
				{
					iLSideDataBuffer[x6] /= 2;
				}
				iPeakIndex = 0;
				iMax = int.MinValue;
				for (int i2 = 0; i2 < iLen; i2++)
				{
					if (iLSideDataBuffer[i2] > iMax)
					{
						iPeakIndex = i2;
						iMax = iLSideDataBuffer[i2];
					}
				}
			}
			while (iMax <= 5000 || iPeakIndex >= iLen / 2);
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dRCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
			dResStep = dScanAngleRes * dStep / 360.0;
			dResStep = -dResStep;
			iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
			gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
			{
				if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
				{
					double dDiff3 = 0.0;
					dResStep += (double)iOffset;
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
					this.m_motorControl.SetSysParam(this.m_sysParam);
					this.m_motorControl.MoveGrating((int)dResStep, 0);
					for (;;)
					{
						double dDegree3 = this.m_motorControl.GetGratingActualPos();
						if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
						{
							dDiff3 = dScanAngleRes - dDegree3;
						}
						else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
						{
							dDiff3 = dScanAngleRes + dDegree3;
						}
						if (Math.Abs(dDiff3) < 0.0002)
						{
							break;
						}
						int iPulse3 = (int)(dDiff3 / 0.00018);
						iPulse3 = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse3;
						this.m_motorControl.MoveGrating(iPulse3, 0);
					}
					this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
					this.m_motorControl.SetSysParam(this.m_sysParam);
				}
			}
			else
			{
				this.m_motorControl.MoveGrating((int)dResStep, 0);
			}
			int[] iRSideDataBuffer = null;
			do
			{
				for (int i3 = 0; i3 < 2; i3++)
				{
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						}
					}
					else
					{
						this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
					}
					if (i3 == 0)
					{
						iRSideDataBuffer = new int[iLen];
					}
					for (int x7 = 0; x7 < iLen; x7++)
					{
						iRSideDataBuffer[x7] += iDataBuffer[x7];
					}
				}
				for (int x8 = 0; x8 < iLen; x8++)
				{
					iRSideDataBuffer[x8] /= 2;
				}
				iPeakIndex = 0;
				iMax = int.MinValue;
				for (int i4 = 0; i4 < iLen; i4++)
				{
					if (iRSideDataBuffer[i4] > iMax)
					{
						iPeakIndex = i4;
						iMax = iRSideDataBuffer[i4];
					}
				}
			}
			while (iMax <= 5000 || iPeakIndex <= iLen / 2);
			double dTolerance = 0.01;
			if (dGroove > 200.0 && dGroove < 500.0)
			{
				dTolerance = 0.08;
			}
			else if (dGroove > 500.0 && dGroove < 700.0)
			{
				dTolerance = 0.04;
			}
			else if (dGroove > 1100.0 && dGroove < 1300.0)
			{
				dTolerance = 0.02;
			}
			else if (dGroove > 1700.0)
			{
				dTolerance = 0.01;
			}
			double dMinDiff = double.MaxValue;
			double dEstimatedPixelWidth = 0.0;
			dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double dLPixelWidth = this.m_sysParam.m_calibration.m_dDefaultPixelWidth;
			dYAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			Array.Copy(iLSideDataBuffer, dYAxisData, this.m_sysParam.m_calibration.m_iPixelCount);
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dLCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			for (;;)
			{
				for (int i5 = 0; i5 < this.m_sysParam.m_calibration.m_iPixelCount; i5++)
				{
					dBeta[i5] = dScanAngleB + dR - Math.Atan((dLPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(i5 + 1)) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					dXAxisData[i5] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i5])) / (Math.Pow(10.0, -6.0) * dGroove);
				}
				for (int i6 = 0; i6 < dXAxisData.Length; i6++)
				{
					dXAxisData[i6] = Math.Round(dXAxisData[i6], 2);
				}
				listX = null;
				listY = null;
				this.m_spectrumData.FindPeak(dXAxisData, dYAxisData, 1, 1, ref listX, ref listY);
				double dLSidePeak = listX[0];
				double dDiff4 = Math.Abs(dLSidePeak - dCenterPeak);
				if (dDiff4 < dMinDiff)
				{
					dMinDiff = dDiff4;
					dEstimatedPixelWidth = dLPixelWidth;
				}
				if (Math.Abs(this.m_sysParam.m_calibration.m_dDefaultPixelWidth - dEstimatedPixelWidth) > this.m_sysParam.m_calibration.m_dPixelWidthMargin)
				{
					break;
				}
				if (dDiff4 <= dTolerance)
				{
					goto IL_1069;
				}
				if (dLSidePeak > dCenterPeak)
				{
					dLPixelWidth += 0.01;
				}
				else if (dLSidePeak < dCenterPeak)
				{
					dLPixelWidth -= 0.01;
				}
			}
			dLPixelWidth = dEstimatedPixelWidth;
			IL_1069:
			dMinDiff = double.MaxValue;
			dEstimatedPixelWidth = 0.0;
			dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double dRPixelWidth = this.m_sysParam.m_calibration.m_dDefaultPixelWidth;
			dYAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			Array.Copy(iRSideDataBuffer, dYAxisData, this.m_sysParam.m_calibration.m_iPixelCount);
			dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dRCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			dScanAngleB = dScanAngleA + dDv;
			for (;;)
			{
				for (int i7 = 0; i7 < this.m_sysParam.m_calibration.m_iPixelCount; i7++)
				{
					dBeta[i7] = dScanAngleB + dR - Math.Atan((dRPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(i7 + 1)) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					dXAxisData[i7] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i7])) / (Math.Pow(10.0, -6.0) * dGroove);
				}
				for (int i8 = 0; i8 < dXAxisData.Length; i8++)
				{
					dXAxisData[i8] = Math.Round(dXAxisData[i8], 2);
				}
				listX = null;
				listY = null;
				this.m_spectrumData.FindPeak(dXAxisData, dYAxisData, 1, 1, ref listX, ref listY);
				double dRSidePeak = listX[0];
				double dDiff5 = Math.Abs(dRSidePeak - dCenterPeak);
				if (dDiff5 < dMinDiff)
				{
					dMinDiff = dDiff5;
					dEstimatedPixelWidth = dRPixelWidth;
				}
				if (Math.Abs(this.m_sysParam.m_calibration.m_dDefaultPixelWidth - dEstimatedPixelWidth) > this.m_sysParam.m_calibration.m_dPixelWidthMargin)
				{
					break;
				}
				if (Math.Abs(dRSidePeak - dCenterPeak) <= dTolerance)
				{
					goto IL_1340;
				}
				if (dRSidePeak > dCenterPeak)
				{
					dRPixelWidth -= 0.01;
				}
				else if (dRSidePeak < dCenterPeak)
				{
					dRPixelWidth += 0.01;
				}
			}
			dRPixelWidth = dEstimatedPixelWidth;
			IL_1340:
			this.m_sysParam.m_calibration.m_dPixelWidth = (dLPixelWidth + dRPixelWidth) / 2.0;
			this.m_sysParam.SaveParam();
			iDataBuffer = null;
			listX = null;
			listY = null;
			this.UpdateStatus("Process Re-Calibration...", false);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000340F4 File Offset: 0x000322F4
		private void tbx_xCalibrationCenter_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				double dCenter = 0.0;
				if (!double.TryParse(this.tbx_xCalibrationCenter.Text, out dCenter))
				{
					MessageBox.Show("Center wavelength should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				double dMin = 0.0;
				double dMax = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax;
				double dOrgCenter = dCenter;
				switch (this.cbx_xCalibrationUnit.SelectedIndex)
				{
				case 1:
					dCenter = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenter * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
					dMin = -5000.0;
					dMax = 5000.0;
					break;
				case 2:
					dCenter = 1240.0 / dCenter;
					dMin = 0.0;
					dMax = 1240.0 / dMax;
					break;
				}
				if (dOrgCenter < dMin || dOrgCenter > dMax)
				{
					MessageBox.Show(string.Concat(new string[]
					{
						"The selected grating can be moved only ",
						Math.Round(dMin, 2).ToString(),
						" ~ ",
						Math.Round(dMax, 2).ToString(),
						"."
					}), "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				double dRayleighWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
				double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
				int iStep = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
				double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
				double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
				double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
				double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
				double dScanAngleB = dScanAngleA + dDv;
				double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
				for (int i = 0; i < this.m_sysParam.m_calibration.m_iPixelCount; i++)
				{
					dBeta[i] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - 1.0 - (double)i) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
					dXAxisData[i] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i])) / (Math.Pow(10.0, -6.0) * dGroove);
				}
				switch (this.cbx_xCalibrationUnit.SelectedIndex)
				{
				case 1:
					for (int j = 0; j < this.m_sysParam.m_calibration.m_iPixelCount; j++)
					{
						dXAxisData[j] = Math.Pow(10.0, 7.0) * (1.0 / dRayleighWavelength - 1.0 / dXAxisData[j]);
					}
					break;
				case 2:
					for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
					{
						dXAxisData[k] = 1240.0 / dXAxisData[k];
					}
					break;
				}
				for (int l = 0; l < dXAxisData.Length; l++)
				{
					dXAxisData[l] = Math.Round(dXAxisData[l], 2);
				}
				double dLeftSide = dXAxisData[0];
				double dRightSide = dXAxisData[dXAxisData.Length - 1];
				this.hScrollBar_xCalRange.ValueChanged -= this.hScrollBar_xCalRange_ValueChanged;
				this.hScrollBar_xCalRange.Minimum = (int)(dMin * 100.0);
				this.hScrollBar_xCalRange.Maximum = (int)(dMax * 100.0);
				this.hScrollBar_xCalRange.Value = (int)(dOrgCenter * 100.0);
				this.hScrollBar_xCalRange.ValueChanged += this.hScrollBar_xCalRange_ValueChanged;
				this.tbx_xCalLeftSide.Text = dLeftSide.ToString();
				this.tbx_xCalCenter.Text = dOrgCenter.ToString();
				this.tbx_xCalRightSide.Text = dRightSide.ToString();
				this.tbx_xCalibrationCenter.Text = dOrgCenter.ToString();
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000346B4 File Offset: 0x000328B4
		private void hScrollBar_xCalRange_ValueChanged(object sender, EventArgs e)
		{
			double dCenter = (double)this.hScrollBar_xCalRange.Value / 100.0;
			double dMax = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax;
			double dOrgCenter = dCenter;
			switch (this.cbx_xCalibrationUnit.SelectedIndex)
			{
			case 1:
				dCenter = this.m_sysParam.m_calibration.m_dCurrentRayleigh * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenter * this.m_sysParam.m_calibration.m_dCurrentRayleigh);
				dMax = Math.Pow(10.0, 7.0) * (1.0 / this.m_sysParam.m_calibration.m_dCurrentRayleigh - 1.0 / dMax);
				break;
			case 2:
				dCenter = 1240.0 / dCenter;
				dMax = 1240.0 / dMax;
				break;
			}
			double dRayleighWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
			double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
			int iStep = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
			double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
			double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
			double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
			double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenter / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
			double dScanAngleB = dScanAngleA + dDv;
			double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
			for (int i = 0; i < this.m_sysParam.m_calibration.m_iPixelCount; i++)
			{
				dBeta[i] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - 1.0 - (double)i) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
				dXAxisData[i] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i])) / (Math.Pow(10.0, -6.0) * dGroove);
			}
			switch (this.cbx_xCalibrationUnit.SelectedIndex)
			{
			case 1:
				for (int j = 0; j < this.m_sysParam.m_calibration.m_iPixelCount; j++)
				{
					dXAxisData[j] = Math.Pow(10.0, 7.0) * (1.0 / dRayleighWavelength - 1.0 / dXAxisData[j]);
				}
				break;
			case 2:
				for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
				{
					dXAxisData[k] = 1240.0 / dXAxisData[k];
				}
				break;
			}
			for (int l = 0; l < dXAxisData.Length; l++)
			{
				dXAxisData[l] = Math.Round(dXAxisData[l], 2);
			}
			double dLeftSide = dXAxisData[0];
			double dRightSide = dXAxisData[dXAxisData.Length - 1];
			this.tbx_xCalLeftSide.Text = dLeftSide.ToString();
			this.tbx_xCalCenter.Text = dOrgCenter.ToString();
			this.tbx_xCalRightSide.Text = dRightSide.ToString();
			this.tbx_xCalibrationCenter.Text = dOrgCenter.ToString();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00034B8C File Offset: 0x00032D8C
		private void xAxisUnitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.toolStripComboBox_xAxisUnit.SelectedIndexChanged -= this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
			if (this.tabControl_mainArea.SelectedIndex == 0)
			{
				this.toolStripComboBox_xAxisUnit.SelectedIndex = (int)this.m_spectrumData.m_sysParam.m_calibration.m_unit;
			}
			else
			{
				this.toolStripComboBox_xAxisUnit.SelectedIndex = (int)this.m_mappingData.m_sysParam.m_calibration.m_unit;
			}
			this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += this.toolStripComboBox_xAxisUnit_SelectedIndexChanged;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00034C18 File Offset: 0x00032E18
		private void cbx_laserList_SelectedIndexChanged(object sender, EventArgs e)
		{
			int iSelectedIndex = this.cbx_laserList.SelectedIndex;
			if (iSelectedIndex != -1)
			{
				this.tbx_laserRayleigh.Text = this.m_sysParam.m_calibration.m_dRayleighWavelength[iSelectedIndex].ToString();
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00034C5C File Offset: 0x00032E5C
		private void btn_saveLaserRayleigh_Click(object sender, EventArgs e)
		{
			int iSelectedIndex = this.cbx_laserFilter.SelectedIndex;
			double dRayliegh = 0.0;
			if (!double.TryParse(this.tbx_laserRayleigh.Text, out dRayliegh))
			{
				MessageBox.Show("Rayleigh value is should be an floating point value greater than 0.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.m_sysParam.m_calibration.m_dRayleighWavelength[iSelectedIndex] = dRayliegh;
			this.m_sysParam.m_calibration.m_dCurrentRayleigh = dRayliegh;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00034CCC File Offset: 0x00032ECC
		public void UpdateMapCrosshairPos(IntensityPoint intensityPoint, int iSelectedPosX, int iSelectedPosY)
		{
			if (this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
			{
				return;
			}
			try
			{
				this.m_selectedIntensityPoint = intensityPoint;
				this.m_iSelectedPosX = iSelectedPosX;
				this.m_iSelectedPosY = iSelectedPosY;
				int iSelectedSpectrumIndex = 0;
				Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
				if (dataType != Constants.DATA_TYPE.MAPPING_2D)
				{
					if (dataType == Constants.DATA_TYPE.MAPPING_3D)
					{
						iSelectedSpectrumIndex = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
					}
				}
				else
				{
					iSelectedSpectrumIndex = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
				}
				if (iSelectedSpectrumIndex < this.m_mappingData.m_listMapSpectrum.Count)
				{
					this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iSelectedSpectrumIndex]);
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.CROSSHAIR;
					this.UpdateMapMergedImage();
					this.UpdateMapSingleChart();
					this.UpdateMapAccumChart();
					this.UpdateMapOpticalImage();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00034E0C File Offset: 0x0003300C
		private void ProcessMapping2Axis()
		{
			this.m_bIsMappingDone = false;
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						switch (this.m_mappingStatus)
						{
						case Constants.MAPPING_STATUS.POSITION_INITIALIZING:
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							break;
						case Constants.MAPPING_STATUS.DATA_PROCESSING:
						{
							int[] iDataBuffer = null;
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							int iValidFirst;
							int iValidLast;
							int iLength;
							double[] dBuffer;
							List<double[]> listMapSpectrum;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType != SysParam.CCD_TYPE.ANDOR_EM)
								{
									goto IL_536;
								}
							}
							else
							{
								this.m_andorIdusControl.GetAcquiredData(ref iDataBuffer);
								iValidFirst = this.m_sysParam.m_andorIdus.m_iValidFirst;
								iValidLast = this.m_sysParam.m_andorIdus.m_iValidLast;
								iLength = this.m_sysParam.m_andorIdus.m_iXPixels;
								if (iValidLast > this.m_iMapSizeX)
								{
									int[] iTemp = new int[iLength * this.m_iMapSizeX];
									Array.Copy(iDataBuffer, (iValidLast - this.m_iMapSizeX) * iLength, iTemp, 0, iLength * this.m_iMapSizeX);
									Array.Copy(iTemp, iDataBuffer, iTemp.Length);
									iValidLast = this.m_iMapSizeX;
								}
								dBuffer = new double[iLength];
								listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
								lock (listMapSpectrum)
								{
									for (int i = iValidFirst - 1; i <= iValidLast - 1; i++)
									{
										int iStartIdx = i * iLength;
										Array.Copy(iDataBuffer, iStartIdx, dBuffer, 0, iLength);
										this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
									}
									iDataBuffer = null;
									goto IL_536;
								}
							}
							this.m_andorEMControl.GetAcquiredData(ref iDataBuffer);
							iValidFirst = this.m_sysParam.m_andorEM.m_iValidFirst;
							iValidLast = this.m_sysParam.m_andorEM.m_iValidLast;
							iLength = this.m_sysParam.m_andorEM.m_iXPixels;
							if (iValidLast > this.m_iMapSizeX)
							{
								int[] iTemp2 = new int[iLength * this.m_iMapSizeX];
								Array.Copy(iDataBuffer, (iValidLast - this.m_iMapSizeX) * iLength, iTemp2, 0, iLength * this.m_iMapSizeX);
								Array.Copy(iTemp2, iDataBuffer, iTemp2.Length);
								iValidLast = this.m_iMapSizeX;
							}
							dBuffer = new double[iLength];
							listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								for (int j = iValidFirst - 1; j <= iValidLast - 1; j++)
								{
									int iStartIdx2 = j * iLength;
									Array.Copy(iDataBuffer, iStartIdx2, dBuffer, 0, iLength);
									this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
								}
								iDataBuffer = null;
							}
							IL_536:
							this.m_iLineCount++;
							this.m_bEnableDisplayMapping = true;
							this.UpdateMapProgress();
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Y_AXIS;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_X_AXIS:
						{
							this.m_stageControl.SetVelocity(this.m_dMovingVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AcquireRealTime();
								}
							}
							else
							{
								this.m_andorIdusControl.AcquireRealTime();
							}
							this.m_stageControl.MoveRelativeSingle(1, -this.m_dMovingDistanceX - this.m_dMapPosOffset, true);
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									int iFirst;
									int iLast;
									do
									{
										Thread.Sleep(1);
										iFirst = 0;
										iLast = 0;
									}
									while (this.m_andorEMControl.GetCurrentDataIndex(out iFirst, out iLast) && iLast < this.m_iMapSizeX && this.m_bIsProcessMapping);
									this.m_andorEMControl.AbortAcquisition();
								}
							}
							else
							{
								int iFirst2;
								int iLast2;
								do
								{
									Thread.Sleep(1);
									iFirst2 = 0;
									iLast2 = 0;
								}
								while (this.m_andorIdusControl.GetCurrentDataIndex(out iFirst2, out iLast2) && iLast2 < this.m_iMapSizeX && this.m_bIsProcessMapping);
								this.m_andorIdusControl.AbortAcquisition();
							}
							this.m_mappingStatus = Constants.MAPPING_STATUS.DATA_PROCESSING;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_Y_AXIS:
							if (this.m_iLineCount == this.m_iMapSizeY)
							{
								this.m_mappingStatus = Constants.MAPPING_STATUS.DONE;
							}
							else
							{
								this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							}
							break;
						case Constants.MAPPING_STATUS.DONE:
							this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
							this.m_stageControl.MoveAbsoluteSingle(1, this.m_dOriginPosX, true);
							this.m_stageControl.MoveAbsoluteSingle(2, this.m_dOriginPosY, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_bIsProcessMapping = false;
							while (this.m_bEnableDisplayMapping)
							{
								Thread.Sleep(1);
							}
							for (int k = 0; k < this.m_mappingData.m_listRois.Count; k++)
							{
								this.m_mappingData.UpdateROI(k, this.m_mappingData.m_listRois[k].m_iStartIdx, this.m_mappingData.m_listRois[k].m_iEndIdx, 0, 0);
							}
							this.UpdateMapROIImage(0);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
							this.UpdateMapMergedImage();
							this.UpdateMapProgress();
							break;
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				this.pn_mappingAreaSetting.Enabled = true;
				if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE && this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.vScrollBar_mapDepth.Enabled = true;
				}
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.SetupSpectorscopyCCD(true);
					}
				}
				else
				{
					this.m_andorIdusControl.SetupSpectorscopyCCD(true);
				}
				for (int l = 0; l < 3; l++)
				{
					this.m_listMapRoiViewControl[l].EnableEvent(true);
				}
			}));
			this.m_bIsMappingDone = true;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00035558 File Offset: 0x00033758
		private void DisplayMapping2Axis()
		{
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						if (this.m_bEnableDisplayMapping)
						{
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								int x = this.m_iMapSizeX * (this.m_iLineCount - 1);
								double[] dBuffer = this.m_mappingData.m_listMapSpectrum[x];
								new byte[dBuffer.Length * 8];
								this.m_mappingData.m_spectrumData.SetYAxisData(dBuffer);
								this.UpdateMapSingleChart();
								this.UpdateMapAccumChart();
								if (!this.m_bIsRoiRegionChanging)
								{
									for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
									{
										this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, 0, x);
									}
									this.UpdateMapROIImage(0);
									this.UpdateMapMergedImage();
								}
								this.m_bEnableDisplayMapping = false;
							}
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			this.m_bEnableDisplayMapping = false;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000356D8 File Offset: 0x000338D8
		private void ProcessPointMapping2Axis()
		{
			this.m_bIsMappingDone = false;
			int[] iDataBuffer = null;
			int iLength = 0;
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					iLength = this.m_sysParam.m_andorEM.m_iXPixels;
				}
			}
			else
			{
				iLength = this.m_sysParam.m_andorIdus.m_iXPixels;
			}
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						switch (this.m_mappingStatus)
						{
						case Constants.MAPPING_STATUS.POSITION_INITIALIZING:
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY / 2.0, true);
							this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							break;
						case Constants.MAPPING_STATUS.ACQUIRE:
							iDataBuffer = null;
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
								}
							}
							else
							{
								this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
							}
							this.m_mappingStatus = Constants.MAPPING_STATUS.DATA_PROCESSING;
							break;
						case Constants.MAPPING_STATUS.DATA_PROCESSING:
						{
							double[] dBuffer = new double[iLength];
							Array.Copy(iDataBuffer, 0, dBuffer, 0, iLength);
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
							}
							this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[this.m_iPointCount]);
							this.UpdateMapSingleChart();
							this.m_iPointCount++;
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_X_AXIS:
							if (this.m_iPointCount == this.m_iMapSizeX)
							{
								this.m_iPointCount = 0;
								this.m_iLineCount++;
								this.m_bEnableDisplayMapping = true;
								this.UpdateMapProgress();
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Y_AXIS;
							}
							else
							{
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							}
							break;
						case Constants.MAPPING_STATUS.MOVE_Y_AXIS:
							if (this.m_iLineCount == this.m_iMapSizeY)
							{
								this.m_mappingStatus = Constants.MAPPING_STATUS.DONE;
							}
							else
							{
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							}
							break;
						case Constants.MAPPING_STATUS.DONE:
							this.m_stageControl.MoveAbsoluteSingle(1, this.m_dOriginPosX, true);
							this.m_stageControl.MoveAbsoluteSingle(2, this.m_dOriginPosY, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_bIsProcessMapping = false;
							while (this.m_bEnableDisplayMapping)
							{
								Thread.Sleep(1);
							}
							for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
							{
								this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, 0, 0);
							}
							this.UpdateMapROIImage(0);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
							this.UpdateMapMergedImage();
							this.UpdateMapProgress();
							break;
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				this.pn_mappingAreaSetting.Enabled = true;
				if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE && this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.vScrollBar_mapDepth.Enabled = true;
				}
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.SetupSpectorscopyCCD(true);
					}
				}
				else
				{
					this.m_andorIdusControl.SetupSpectorscopyCCD(true);
				}
				for (int j = 0; j < 3; j++)
				{
					this.m_listMapRoiViewControl[j].EnableEvent(true);
				}
			}));
			this.m_bIsMappingDone = true;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00035C48 File Offset: 0x00033E48
		private void DisplayPointMapping2Axis()
		{
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						if (this.m_bEnableDisplayMapping)
						{
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								int x = this.m_iMapSizeX * (this.m_iLineCount - 1);
								double[] dBuffer = this.m_mappingData.m_listMapSpectrum[x];
								new byte[dBuffer.Length * 8];
								this.m_mappingData.m_spectrumData.SetYAxisData(dBuffer);
								this.UpdateMapSingleChart();
								if (this.m_iLineCount > 0)
								{
									this.UpdateMapAccumChart();
								}
								if (!this.m_bIsRoiRegionChanging)
								{
									for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
									{
										this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, 0, x);
									}
									this.UpdateMapROIImage(0);
									this.UpdateMapMergedImage();
								}
								this.m_bEnableDisplayMapping = false;
							}
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			this.m_bEnableDisplayMapping = false;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00035DD0 File Offset: 0x00033FD0
		private void ProcessMapping3Axis()
		{
			this.m_bIsMappingDone = false;
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						switch (this.m_mappingStatus)
						{
						case Constants.MAPPING_STATUS.POSITION_INITIALIZING:
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							break;
						case Constants.MAPPING_STATUS.DATA_PROCESSING:
						{
							int[] iDataBuffer = null;
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							int iValidFirst;
							int iValidLast;
							int iLength;
							double[] dBuffer;
							List<double[]> listMapSpectrum;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType != SysParam.CCD_TYPE.ANDOR_EM)
								{
									goto IL_6C2;
								}
							}
							else
							{
								this.m_andorIdusControl.GetAcquiredData(ref iDataBuffer);
								iValidFirst = this.m_sysParam.m_andorIdus.m_iValidFirst;
								iValidLast = this.m_sysParam.m_andorIdus.m_iValidLast;
								iLength = this.m_sysParam.m_andorIdus.m_iXPixels;
								if (iValidLast > this.m_iMapSizeX)
								{
									int[] iTemp = new int[iLength * this.m_iMapSizeX];
									Array.Copy(iDataBuffer, (iValidLast - this.m_iMapSizeX) * iLength, iTemp, 0, iLength * this.m_iMapSizeX);
									Array.Copy(iTemp, iDataBuffer, iTemp.Length);
									iValidLast = this.m_iMapSizeX;
								}
								dBuffer = new double[iLength];
								listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
								lock (listMapSpectrum)
								{
									for (int i = iValidFirst - 1; i <= iValidLast - 1; i++)
									{
										int iStartIdx = i * iLength;
										Array.Copy(iDataBuffer, iStartIdx, dBuffer, 0, iLength);
										this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
									}
									iDataBuffer = null;
									goto IL_6C2;
								}
							}
							this.m_andorEMControl.GetAcquiredData(ref iDataBuffer);
							iValidFirst = this.m_sysParam.m_andorEM.m_iValidFirst;
							iValidLast = this.m_sysParam.m_andorEM.m_iValidLast;
							iLength = this.m_sysParam.m_andorEM.m_iXPixels;
							if (iValidLast > this.m_iMapSizeX)
							{
								int[] iTemp2 = new int[iLength * this.m_iMapSizeX];
								Array.Copy(iDataBuffer, (iValidLast - this.m_iMapSizeX) * iLength, iTemp2, 0, iLength * this.m_iMapSizeX);
								Array.Copy(iTemp2, iDataBuffer, iTemp2.Length);
								iValidLast = this.m_iMapSizeX;
							}
							dBuffer = new double[iLength];
							listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								for (int j = iValidFirst - 1; j <= iValidLast - 1; j++)
								{
									int iStartIdx2 = j * iLength;
									Array.Copy(iDataBuffer, iStartIdx2, dBuffer, 0, iLength);
									this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
								}
								iDataBuffer = null;
							}
							IL_6C2:
							this.m_iLineCount++;
							this.m_bEnableDisplayMapping = true;
							this.UpdateMapProgress();
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Y_AXIS;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_X_AXIS:
						{
							this.m_stageControl.SetVelocity(this.m_dMovingVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AcquireRealTime();
								}
							}
							else
							{
								this.m_andorIdusControl.AcquireRealTime();
							}
							this.m_stageControl.MoveRelativeSingle(1, -this.m_dMovingDistanceX - this.m_dMapPosOffset, true);
							int iFirst = 0;
							int iLast = 0;
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									do
									{
										Thread.Sleep(1);
									}
									while (this.m_andorEMControl.GetCurrentDataIndex(out iFirst, out iLast) && iLast < this.m_iMapSizeX && this.m_bIsProcessMapping);
									this.m_andorEMControl.AbortAcquisition();
								}
							}
							else
							{
								do
								{
									Thread.Sleep(1);
								}
								while (this.m_andorIdusControl.GetCurrentDataIndex(out iFirst, out iLast) && iLast < this.m_iMapSizeX && this.m_bIsProcessMapping);
								this.m_andorIdusControl.AbortAcquisition();
							}
							this.m_mappingStatus = Constants.MAPPING_STATUS.DATA_PROCESSING;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_Y_AXIS:
							if (this.m_iLineCount == this.m_iMapSizeY)
							{
								this.m_iLineCount = 0;
								this.m_iDepthCount++;
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Z_AXIS;
							}
							else
							{
								this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							}
							break;
						case Constants.MAPPING_STATUS.MOVE_Z_AXIS:
							if (this.m_iDepthCount == this.m_iMapSizeZ + 1)
							{
								this.m_mappingStatus = Constants.MAPPING_STATUS.DONE;
							}
							else
							{
								this.m_iLineCount = 0;
								this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
								this.m_stageControl.MoveRelativeSingle(3, -this.m_dMapStepZ, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY - this.m_dMapStepXY + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							}
							break;
						case Constants.MAPPING_STATUS.DONE:
							this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
							this.m_stageControl.MoveAbsoluteSingle(1, this.m_dOriginPosX, true);
							this.m_stageControl.MoveAbsoluteSingle(2, this.m_dOriginPosY, true);
							this.m_stageControl.MoveAbsoluteSingle(3, this.m_dOriginPosZ, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_bIsProcessMapping = false;
							while (this.m_bEnableDisplayMapping)
							{
								Thread.Sleep(1);
							}
							this.m_iSelectedPosZ = 0;
							for (int k = 0; k < this.m_mappingData.m_listRois.Count; k++)
							{
								this.m_mappingData.UpdateROI(k, this.m_mappingData.m_listRois[k].m_iStartIdx, this.m_mappingData.m_listRois[k].m_iEndIdx, this.m_iSelectedPosZ, 0);
							}
							this.UpdateMapROIImage(0);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
							this.UpdateMapMergedImage();
							this.UpdateMapProgress();
							break;
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				this.pn_mappingAreaSetting.Enabled = true;
				if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE && this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.vScrollBar_mapDepth.Enabled = true;
				}
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.SetupSpectorscopyCCD(true);
					}
				}
				else
				{
					this.m_andorIdusControl.SetupSpectorscopyCCD(true);
				}
				for (int l = 0; l < 3; l++)
				{
					this.m_listMapRoiViewControl[l].EnableEvent(true);
				}
			}));
			this.m_bIsMappingDone = true;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000366C8 File Offset: 0x000348C8
		private void DisplayMapping3Axis()
		{
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						if (this.m_bEnableDisplayMapping)
						{
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								if (this.m_mappingData.m_listMapSpectrum.Count > 1)
								{
									this.m_iSelectedPosZ = this.m_iDepthCount - 1;
									int x = this.m_iMapSizeX * this.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iMapSizeX * (this.m_iLineCount - 1);
									if (x < this.m_mappingData.m_listMapSpectrum.Count)
									{
										if (this.m_iSelectedPosZ < this.m_mappingData.m_iMapSizeZ)
										{
											double[] dBuffer = this.m_mappingData.m_listMapSpectrum[x];
											new byte[dBuffer.Length * 8];
											this.m_mappingData.m_spectrumData.SetYAxisData(dBuffer);
											this.UpdateMapSingleChart();
											this.UpdateMapAccumChart();
											if (!this.m_bIsRoiRegionChanging)
											{
												for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
												{
													this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, this.m_iSelectedPosZ, x);
												}
												this.UpdateMapROIImage(this.m_iSelectedPosZ);
												this.UpdateMapMergedImage();
											}
											this.m_bEnableDisplayMapping = false;
										}
									}
								}
							}
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			this.m_bEnableDisplayMapping = false;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000368BC File Offset: 0x00034ABC
		private void ProcessPointMapping3Axis()
		{
			this.m_bIsMappingDone = false;
			int[] iDataBuffer = null;
			int iLength = 0;
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					iLength = this.m_sysParam.m_andorEM.m_iXPixels;
				}
			}
			else
			{
				iLength = this.m_sysParam.m_andorIdus.m_iXPixels;
			}
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						switch (this.m_mappingStatus)
						{
						case Constants.MAPPING_STATUS.POSITION_INITIALIZING:
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY / 2.0 + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY / 2.0, true);
							this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							break;
						case Constants.MAPPING_STATUS.ACQUIRE:
							iDataBuffer = null;
							ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
								}
							}
							else
							{
								this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
							}
							this.m_mappingStatus = Constants.MAPPING_STATUS.DATA_PROCESSING;
							break;
						case Constants.MAPPING_STATUS.DATA_PROCESSING:
						{
							double[] dBuffer = new double[iLength];
							Array.Copy(iDataBuffer, 0, dBuffer, 0, iLength);
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								this.m_mappingData.m_listMapSpectrum.Add(dBuffer.ToArray<double>());
							}
							this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[this.m_iPointCount]);
							this.UpdateMapSingleChart();
							this.m_iPointCount++;
							this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							break;
						}
						case Constants.MAPPING_STATUS.MOVE_X_AXIS:
							if (this.m_iPointCount == this.m_iMapSizeX)
							{
								this.m_iPointCount = 0;
								this.m_iLineCount++;
								this.m_bEnableDisplayMapping = true;
								this.UpdateMapProgress();
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Y_AXIS;
							}
							else
							{
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							}
							break;
						case Constants.MAPPING_STATUS.MOVE_Y_AXIS:
							if (this.m_iLineCount == this.m_iMapSizeY)
							{
								this.m_iLineCount = 0;
								this.m_iDepthCount++;
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_Z_AXIS;
							}
							else
							{
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_dMapStepXY, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_dMapStepXY / 2.0, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.ACQUIRE;
							}
							break;
						case Constants.MAPPING_STATUS.MOVE_Z_AXIS:
							if (this.m_iDepthCount == this.m_iMapSizeZ + 1)
							{
								this.m_mappingStatus = Constants.MAPPING_STATUS.DONE;
							}
							else
							{
								this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
								this.m_stageControl.MoveRelativeSingle(3, -this.m_dMapStepZ, true);
								this.m_stageControl.MoveRelativeSingle(1, this.m_dMovingDistanceX + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
								this.m_stageControl.MoveRelativeSingle(2, this.m_dMovingDistanceY - this.m_dMapStepXY + this.m_stageControl.m_dBacklash + this.m_dMapPosOffset, true);
								this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash - this.m_dMapPosOffset, true);
								this.m_mappingStatus = Constants.MAPPING_STATUS.MOVE_X_AXIS;
							}
							break;
						case Constants.MAPPING_STATUS.DONE:
							this.m_stageControl.MoveAbsoluteSingle(1, this.m_dOriginPosX, true);
							this.m_stageControl.MoveAbsoluteSingle(2, this.m_dOriginPosY, true);
							this.m_stageControl.MoveAbsoluteSingle(3, this.m_dOriginPosZ, true);
							this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
							this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
							this.m_bIsProcessMapping = false;
							while (this.m_bEnableDisplayMapping)
							{
								Thread.Sleep(1);
							}
							for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
							{
								this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, 0, 0);
							}
							this.UpdateMapROIImage(0);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
							this.UpdateMapMergedImage();
							this.UpdateMapProgress();
							break;
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			base.Invoke(new Action(delegate()
			{
				this.pn_mappingAreaSetting.Enabled = true;
				if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE && this.m_mappingData.m_dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.vScrollBar_mapDepth.Enabled = true;
				}
				SysParam.CCD_TYPE ccdType2 = this.m_sysParam._ccdType;
				if (ccdType2 != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType2 == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.SetupSpectorscopyCCD(true);
					}
				}
				else
				{
					this.m_andorIdusControl.SetupSpectorscopyCCD(true);
				}
				for (int j = 0; j < 3; j++)
				{
					this.m_listMapRoiViewControl[j].EnableEvent(true);
				}
			}));
			this.m_bIsMappingDone = true;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00036F4C File Offset: 0x0003514C
		private void DisplayPointMapping3Axis()
		{
			for (;;)
			{
				Thread.Sleep(1);
				try
				{
					if (this.m_bIsProcessMapping)
					{
						if (this.m_bEnableDisplayMapping)
						{
							List<double[]> listMapSpectrum = this.m_mappingData.m_listMapSpectrum;
							lock (listMapSpectrum)
							{
								this.m_iSelectedPosZ = this.m_iDepthCount - 1;
								int x = this.m_iMapSizeX * this.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iMapSizeX * (this.m_iLineCount - 1);
								if (x < this.m_mappingData.m_listMapSpectrum.Count)
								{
									if (this.m_iSelectedPosZ < this.m_mappingData.m_iMapSizeZ)
									{
										double[] dBuffer = this.m_mappingData.m_listMapSpectrum[x];
										new byte[dBuffer.Length * 8];
										this.m_mappingData.m_spectrumData.SetYAxisData(dBuffer);
										this.UpdateMapSingleChart();
										this.UpdateMapAccumChart();
										if (!this.m_bIsRoiRegionChanging)
										{
											for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
											{
												this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, this.m_iSelectedPosZ, x);
											}
											this.UpdateMapROIImage(this.m_iSelectedPosZ);
											this.UpdateMapMergedImage();
										}
										this.m_bEnableDisplayMapping = false;
									}
								}
							}
						}
						continue;
					}
				}
				catch (Exception ex)
				{
					this.UpdateLog(ex.Message);
					this.UpdateLog(ex.StackTrace);
					MessageBox.Show(ex.Message);
					continue;
				}
				break;
			}
			this.m_bEnableDisplayMapping = false;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00037124 File Offset: 0x00035324
		private void UpdateMapProgress()
		{
			try
			{
				if (this.pbar_progress.InvokeRequired)
				{
					MainForm.delUpdateMapProgress del = new MainForm.delUpdateMapProgress(this.UpdateMapProgress);
					this.pbar_progress.Invoke(del);
				}
				else if (this.rbtn_map2Axis.Checked)
				{
					this.pbar_progress.Value = this.m_iLineCount;
				}
				else if (this.rbtn_map3Axis.Checked)
				{
					this.pbar_progress.Value = this.m_iDepthCount - 1;
				}
				if (this.tile_mapStart.InvokeRequired)
				{
					MainForm.delUpdateMapProgress del2 = new MainForm.delUpdateMapProgress(this.UpdateMapProgress);
					this.tile_mapStart.Invoke(del2);
				}
				else if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE)
				{
					this.tile_mapStart.Text = "Start Mapping";
					this.m_iMapSizeX = int.Parse(this.tbx_mapSizeX.Text);
					this.m_iMapSizeY = int.Parse(this.tbx_mapSizeY.Text);
					this.m_dMapStepXY = double.Parse(this.tbx_mapStepXY.Text);
				}
				if (this.lb_status.InvokeRequired)
				{
					MainForm.delUpdateMapProgress del3 = new MainForm.delUpdateMapProgress(this.UpdateMapProgress);
					this.lb_status.Invoke(del3);
				}
				else if (this.m_mappingStatus == Constants.MAPPING_STATUS.DONE)
				{
					this.lb_status.Text = "Complete mapping.";
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000372A8 File Offset: 0x000354A8
		private void UpdateMapSingleChart()
		{
			try
			{
				if (this.chart_mapSingleSpectrum.InvokeRequired)
				{
					MainForm.delUpdateMapSingleChart del = new MainForm.delUpdateMapSingleChart(this.UpdateMapSingleChart);
					this.chart_mapSingleSpectrum.Invoke(del);
				}
				else
				{
					this.chart_mapSingleSpectrum.BeginUpdate();
					if (this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.Count > 1)
					{
						for (int i = 1; i < this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.Count; i++)
						{
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.RemoveAt(i);
							i--;
						}
					}
					this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Clear();
					this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_spectrumData.m_dYAxisData, false);
					switch (this.m_mapChartUpdateType)
					{
					case Constants.CHART_UPDATE_TYPE.SPECTRUM:
						this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						break;
					case Constants.CHART_UPDATE_TYPE.FIND_PEAK:
						this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_mappingData.m_analysisParam.m_bEnableFindPeak)
						{
							double[] dYAxisData = new double[this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points.Length];
							for (int j = 0; j < dYAxisData.Length; j++)
							{
								dYAxisData[j] = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[j].Y;
							}
							List<int> listIndex = new List<int>();
							List<double> listData = new List<double>();
							for (int k = 1; k < dYAxisData.Length - 1; k++)
							{
								if (dYAxisData[k - 1] < dYAxisData[k] && dYAxisData[k] > dYAxisData[k + 1])
								{
									listIndex.Add(k);
									listData.Add(dYAxisData[k]);
								}
							}
							for (int l = 0; l < listData.Count; l++)
							{
								for (int m = 0; m < listData.Count - 1; m++)
								{
									if (listData[m] < listData[m + 1])
									{
										double dTemp = listData[m];
										listData[m] = listData[m + 1];
										listData[m + 1] = dTemp;
										int iIndex = listIndex[m];
										listIndex[m] = listIndex[m + 1];
										listIndex[m + 1] = iIndex;
									}
								}
							}
							for (int n = 0; n < listIndex.Count; n++)
							{
								if (this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count >= this.m_mappingData.m_analysisParam.m_iMaxPeakCount)
								{
									break;
								}
								bool bIsNear = false;
								if (n > 0)
								{
									for (int idx = 0; idx < n; idx++)
									{
										if (Math.Abs(listIndex[idx] - listIndex[n]) < this.m_mappingData.m_analysisParam.m_iPeakInterval)
										{
											bIsNear = true;
											break;
										}
									}
								}
								if (!bIsNear)
								{
									EventMarkerTitle title = new EventMarkerTitle(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0]);
									title.Color = Color.White;
									title.Text = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[listIndex[n]].X.ToString();
									title.HorizontalAlign = AlignmentHorizontal.Center;
									title.VerticalAlign = AlignmentVertical.Top;
									SeriesEventMarker marker = new SeriesEventMarker(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.AtYValue, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[listIndex[n]].X, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[listIndex[n]].Y, title);
									marker.MouseInteraction = false;
									this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker);
								}
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.BACKGROUND:
						if (this.m_mappingData.m_analysisParam.m_listPeakPos != null && this.m_mappingData.m_analysisParam.m_listPeakPos.Count != 0)
						{
							bool bExist = true;
							for (int i2 = 0; i2 < this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; i2++)
							{
								if (this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[i2].XValue != this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i2]].X)
								{
									bExist = false;
									break;
								}
							}
							if (!bExist)
							{
								this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
							}
						}
						if (this.m_mappingData.m_analysisParam.m_bEnableBackSub)
						{
							switch (this.m_mappingData.m_analysisParam.m_backSubMethod)
							{
							case Constants.BACKSUB_METHOD.POLYFIT:
							case Constants.BACKSUB_METHOD.MDE:
							case Constants.BACKSUB_METHOD.FILE:
								this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
								break;
							case Constants.BACKSUB_METHOD.MANUAL:
								if (this.m_mappingData.m_analysisParam.m_listPeakPos == null || this.m_mappingData.m_analysisParam.m_listPeakPos.Count == 0)
								{
									this.m_mappingData.m_analysisParam.m_listPeakPos = new List<int>();
									int iIncrement = this.m_mappingData.m_spectrumData.m_dXAxisData.Length / this.m_mappingData.m_analysisParam.m_iBackSubPeakCount;
									for (int i3 = 0; i3 < this.m_mappingData.m_analysisParam.m_iBackSubPeakCount; i3++)
									{
										this.m_mappingData.m_analysisParam.m_listPeakPos.Add(i3 * iIncrement + iIncrement / 2);
										EventMarkerTitle title2 = new EventMarkerTitle(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0]);
										title2.Color = Color.White;
										title2.Text = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i3]].X.ToString();
										title2.HorizontalAlign = AlignmentHorizontal.Center;
										title2.VerticalAlign = AlignmentVertical.Top;
										SeriesEventMarker marker2 = new SeriesEventMarker(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.TrackSeries, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i3]].X, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i3]].Y, title2);
										marker2.PositionChanged += this.map_marker_PositionChanged;
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker2);
									}
								}
								else if (this.m_mappingData.m_analysisParam.m_listPeakPos.Count != this.m_mappingData.m_analysisParam.m_iBackSubPeakCount)
								{
									for (int i4 = 0; i4 < this.m_mappingData.m_analysisParam.m_listPeakPos.Count; i4++)
									{
										EventMarkerTitle title3 = new EventMarkerTitle(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0]);
										title3.Color = Color.White;
										title3.Text = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i4]].X.ToString();
										title3.HorizontalAlign = AlignmentHorizontal.Center;
										title3.VerticalAlign = AlignmentVertical.Top;
										SeriesEventMarker marker3 = new SeriesEventMarker(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.TrackSeries, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i4]].X, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i4]].Y, title3);
										marker3.PositionChanged += this.map_marker_PositionChanged;
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker3);
									}
									if (this.m_mappingData.m_analysisParam.m_listPeakPos.Count > this.m_mappingData.m_analysisParam.m_iBackSubPeakCount)
									{
										this.m_mappingData.m_analysisParam.m_listPeakPos.RemoveAt(this.m_mappingData.m_analysisParam.m_listPeakPos.Count - 1);
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.RemoveAt(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count - 1);
									}
									else
									{
										for (int i5 = 0; i5 < this.m_mappingData.m_analysisParam.m_listPeakPos.Count; i5++)
										{
											if (this.m_mappingData.m_analysisParam.m_listPeakPos[i5] <= this.m_mappingData.m_spectrumData.m_dXAxisData.Length / 2 && this.m_mappingData.m_analysisParam.m_listPeakPos[i5 + 1] >= this.m_mappingData.m_spectrumData.m_dXAxisData.Length / 2)
											{
												this.m_mappingData.m_analysisParam.m_listPeakPos.Insert(i5 + 1, this.m_mappingData.m_spectrumData.m_dXAxisData.Length / 2);
												break;
											}
										}
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
										for (int i6 = 0; i6 < this.m_mappingData.m_analysisParam.m_listPeakPos.Count; i6++)
										{
											EventMarkerTitle title4 = new EventMarkerTitle(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0]);
											title4.Color = Color.White;
											title4.Text = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i6]].X.ToString();
											title4.HorizontalAlign = AlignmentHorizontal.Center;
											title4.VerticalAlign = AlignmentVertical.Top;
											SeriesEventMarker marker4 = new SeriesEventMarker(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.TrackSeries, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i6]].X, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i6]].Y, title4);
											marker4.PositionChanged += this.map_marker_PositionChanged;
											this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker4);
										}
									}
								}
								else if (this.m_mappingData.m_analysisParam.m_listPeakPos.Count != 0 && this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count == 0)
								{
									for (int i7 = 0; i7 < this.m_mappingData.m_analysisParam.m_listPeakPos.Count; i7++)
									{
										EventMarkerTitle title5 = new EventMarkerTitle(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0]);
										title5.Color = Color.White;
										title5.Text = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i7]].X.ToString();
										title5.HorizontalAlign = AlignmentHorizontal.Center;
										title5.VerticalAlign = AlignmentVertical.Top;
										SeriesEventMarker marker5 = new SeriesEventMarker(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0], Constants.GetMarkerShape(), SeriesEventMarkerVerticalPosition.TrackSeries, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i7]].X, this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[this.m_mappingData.m_analysisParam.m_listPeakPos[i7]].Y, title5);
										marker5.PositionChanged += this.map_marker_PositionChanged;
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Add(marker5);
									}
								}
								else
								{
									for (int i8 = 0; i8 < this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; i8++)
									{
										this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[i8].Visible = true;
									}
								}
								break;
							case Constants.BACKSUB_METHOD.CURRENT:
								this.m_mappingData.m_spectrumData.SetBackgroundData(this.m_mappingData.m_spectrumData.m_dYAxisData);
								break;
							}
							if (this.m_mappingData.m_spectrumData.BackgroundSubtraction(this.m_mappingData.m_analysisParam))
							{
								PointLineSeries background = new PointLineSeries(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
								background.Title.Text = "Background";
								background.PointsVisible = false;
								background.MouseInteraction = false;
								background.LineStyle.Color = Color.Orange;
								background.LineStyle.Width = 1f;
								background.CursorTrackEnabled = false;
								background.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_spectrumData.m_dBackground, false);
								this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.Add(background);
							}
						}
						else
						{
							for (int i9 = 0; i9 < this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; i9++)
							{
								this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[i9].Visible = false;
							}
						}
						break;
					case Constants.CHART_UPDATE_TYPE.BACK_SUB:
						this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_mappingData.m_analysisParam.m_bEnableBackSub)
						{
							this.m_mappingData.m_spectrumData.BackgroundSubtraction(this.m_mappingData.m_analysisParam);
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Clear();
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_spectrumData.m_dCorrectedYAxisData, false);
						}
						break;
					case Constants.CHART_UPDATE_TYPE.SMOOTH_VIEW:
						this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_mappingData.m_analysisParam.m_bEnableSmooth)
						{
							this.m_mappingData.m_spectrumData.Smoothing(this.m_mappingData.m_analysisParam);
							PointLineSeries smoothed = new PointLineSeries(this.chart_mapSingleSpectrum.ViewXY, this.chart_mapSingleSpectrum.ViewXY.XAxes[0], this.chart_mapSingleSpectrum.ViewXY.YAxes[0]);
							smoothed.Title.Text = "Smoothed";
							smoothed.PointsVisible = false;
							smoothed.MouseInteraction = false;
							smoothed.LineStyle.Color = Color.Orange;
							smoothed.LineStyle.Width = 1f;
							smoothed.CursorTrackEnabled = false;
							smoothed.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_spectrumData.m_dSmoothedYAxisData, false);
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries.Add(smoothed);
						}
						break;
					case Constants.CHART_UPDATE_TYPE.SMOOTH:
						this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Clear();
						if (this.m_mappingData.m_analysisParam.m_bEnableSmooth)
						{
							this.m_mappingData.m_spectrumData.Smoothing(this.m_mappingData.m_analysisParam);
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Clear();
							this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_spectrumData.m_dSmoothedYAxisData, false);
						}
						break;
					}
					switch (this.m_mappingData.m_xAxisUnit)
					{
					case Constants.XAXIS_UNIT.WAVELENGTH:
						this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.Text = "Wavelength (nm)";
						break;
					case Constants.XAXIS_UNIT.RAMAN_SHIFT:
						this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.Text = "Raman shift (cm-1)";
						break;
					case Constants.XAXIS_UNIT.ELECTRONVOLT:
						this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.Text = "Electronvolt (eV)";
						break;
					case Constants.XAXIS_UNIT.INDEX:
						this.chart_mapSingleSpectrum.ViewXY.XAxes[0].Title.Text = "Index";
						break;
					}
					if (this.ckb_mapChartAutoFit.Checked)
					{
						this.chart_mapSingleSpectrum.ViewXY.ZoomToFit();
					}
					this.map_cursor_PositionChanged(this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0], new PositionChangedEventArgs());
					this.chart_mapSingleSpectrum.EndUpdate();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_mapSingleSpectrum.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00038680 File Offset: 0x00036880
		private void UpdateMapAccumChart()
		{
			try
			{
				if (this.chart_mapAccumSpectrum.InvokeRequired)
				{
					MainForm.delUpdateMapAccumChart del = new MainForm.delUpdateMapAccumChart(this.UpdateMapAccumChart);
					this.chart_mapAccumSpectrum.Invoke(del);
				}
				else if (this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					this.chart_mapAccumSpectrum.BeginUpdate();
					this.chart_mapAccumSpectrum.ViewXY.PointLineSeries.Clear();
					this.chart_mapAccumSpectrum.ViewXY.HighLowSeries.Clear();
					List<PointLineSeries> listSeries = new List<PointLineSeries>();
					Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
					if (dataType != Constants.DATA_TYPE.MAPPING_2D)
					{
						if (dataType == Constants.DATA_TYPE.MAPPING_3D)
						{
							for (int y = 0; y < this.m_mappingData.m_iMapSizeY; y++)
							{
								int iIdx = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
								if (iIdx >= this.m_mappingData.m_listMapSpectrum.Count)
								{
									break;
								}
								PointLineSeries series = new PointLineSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
								series.Title.Visible = false;
								series.PointsVisible = false;
								series.MouseInteraction = false;
								series.LineStyle.AntiAliasing = LineAntialias.None;
								series.LineStyle.Color = Color.FromArgb(80, Color.RoyalBlue);
								series.LineStyle.Width = 1f;
								series.ShowInLegendBox = false;
								series.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_listMapSpectrum[iIdx], false);
								listSeries.Add(series);
							}
							for (int x = 0; x < this.m_mappingData.m_iMapSizeX; x++)
							{
								int iIdx2 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + x;
								if (iIdx2 >= this.m_mappingData.m_listMapSpectrum.Count)
								{
									break;
								}
								PointLineSeries series2 = new PointLineSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
								series2.Title.Visible = false;
								series2.PointsVisible = false;
								series2.MouseInteraction = false;
								series2.LineStyle.AntiAliasing = LineAntialias.None;
								series2.LineStyle.Color = Color.FromArgb(80, Color.RoyalBlue);
								series2.LineStyle.Width = 1f;
								series2.ShowInLegendBox = false;
								series2.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_listMapSpectrum[iIdx2], false);
								listSeries.Add(series2);
							}
							HighLowSeriesPoint[] points = new HighLowSeriesPoint[this.m_mappingData.m_spectrumData.m_dXAxisData.Length];
							double dMinValue = double.MaxValue;
							for (int x2 = 0; x2 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; x2++)
							{
								points[x2].X = this.m_mappingData.m_spectrumData.m_dXAxisData[x2];
								points[x2].YHigh = this.m_mappingData.m_listMapSpectrum[0][x2];
								points[x2].YLow = this.m_mappingData.m_listMapSpectrum[0][x2];
							}
							for (int i = 0; i < this.m_mappingData.m_listMapSpectrum.Count; i++)
							{
								for (int x3 = 0; x3 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; x3++)
								{
									if (points[x3].YHigh < this.m_mappingData.m_listMapSpectrum[i][x3])
									{
										points[x3].YHigh = this.m_mappingData.m_listMapSpectrum[i][x3];
									}
									if (points[x3].YLow > this.m_mappingData.m_listMapSpectrum[i][x3])
									{
										points[x3].YLow = this.m_mappingData.m_listMapSpectrum[i][x3];
									}
									if (dMinValue > points[x3].YLow)
									{
										dMinValue = points[x3].YLow;
									}
								}
							}
							HighLowSeries highLowSeries = new HighLowSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
							highLowSeries.PointsVisible = false;
							highLowSeries.MouseInteraction = false;
							highLowSeries.LineVisibleHigh = false;
							highLowSeries.LineVisibleLow = false;
							highLowSeries.Fill.Color = Color.FromArgb(80, Color.RoyalBlue);
							highLowSeries.Fill.GradientColor = Color.FromArgb(80, Color.RoyalBlue);
							highLowSeries.ShowInLegendBox = false;
							highLowSeries.CursorTrackEnabled = false;
							highLowSeries.LineStyle.AntiAliasing = LineAntialias.None;
							highLowSeries.LineVisible = false;
							highLowSeries.AddValues(points);
							this.chart_mapAccumSpectrum.ViewXY.HighLowSeries.Add(highLowSeries);
							if (this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value == 1.7976931348623157E+308)
							{
								this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = dMinValue;
							}
						}
					}
					else
					{
						for (int y2 = 0; y2 < this.m_mappingData.m_iMapSizeY; y2++)
						{
							int iIdx3 = y2 * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
							if (iIdx3 >= this.m_mappingData.m_listMapSpectrum.Count)
							{
								break;
							}
							PointLineSeries series3 = new PointLineSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
							series3.Title.Visible = false;
							series3.PointsVisible = false;
							series3.MouseInteraction = false;
							series3.LineStyle.AntiAliasing = LineAntialias.None;
							series3.LineStyle.Color = Color.FromArgb(80, Color.RoyalBlue);
							series3.LineStyle.Width = 1f;
							series3.ShowInLegendBox = false;
							series3.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_listMapSpectrum[iIdx3], false);
							listSeries.Add(series3);
						}
						for (int x4 = 0; x4 < this.m_mappingData.m_iMapSizeX; x4++)
						{
							int iIdx4 = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + x4;
							if (iIdx4 >= this.m_mappingData.m_listMapSpectrum.Count)
							{
								break;
							}
							PointLineSeries series4 = new PointLineSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
							series4.Title.Visible = false;
							series4.PointsVisible = false;
							series4.MouseInteraction = false;
							series4.LineStyle.AntiAliasing = LineAntialias.None;
							series4.LineStyle.Color = Color.FromArgb(80, Color.RoyalBlue);
							series4.LineStyle.Width = 1f;
							series4.ShowInLegendBox = false;
							series4.AddPoints(this.m_mappingData.m_spectrumData.m_dXAxisData, this.m_mappingData.m_listMapSpectrum[iIdx4], false);
							listSeries.Add(series4);
						}
						HighLowSeriesPoint[] points = new HighLowSeriesPoint[this.m_mappingData.m_spectrumData.m_dXAxisData.Length];
						double dMinValue = double.MaxValue;
						for (int x5 = 0; x5 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; x5++)
						{
							points[x5].X = this.m_mappingData.m_spectrumData.m_dXAxisData[x5];
							points[x5].YHigh = this.m_mappingData.m_listMapSpectrum[0][x5];
							points[x5].YLow = this.m_mappingData.m_listMapSpectrum[0][x5];
						}
						for (int j = 0; j < this.m_mappingData.m_listMapSpectrum.Count; j++)
						{
							for (int x6 = 0; x6 < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; x6++)
							{
								if (points[x6].YHigh < this.m_mappingData.m_listMapSpectrum[j][x6])
								{
									points[x6].YHigh = this.m_mappingData.m_listMapSpectrum[j][x6];
								}
								if (points[x6].YLow > this.m_mappingData.m_listMapSpectrum[j][x6])
								{
									points[x6].YLow = this.m_mappingData.m_listMapSpectrum[j][x6];
								}
								if (dMinValue > points[x6].YLow)
								{
									dMinValue = points[x6].YLow;
								}
							}
						}
						HighLowSeries highLowSeries = new HighLowSeries(this.chart_mapAccumSpectrum.ViewXY, this.chart_mapAccumSpectrum.ViewXY.XAxes[0], this.chart_mapAccumSpectrum.ViewXY.YAxes[0]);
						highLowSeries.PointsVisible = false;
						highLowSeries.MouseInteraction = false;
						highLowSeries.LineVisibleHigh = false;
						highLowSeries.LineVisibleLow = false;
						highLowSeries.Fill.Color = Color.FromArgb(80, Color.RoyalBlue);
						highLowSeries.Fill.GradientColor = Color.FromArgb(80, Color.RoyalBlue);
						highLowSeries.ShowInLegendBox = false;
						highLowSeries.CursorTrackEnabled = false;
						highLowSeries.LineStyle.AntiAliasing = LineAntialias.None;
						highLowSeries.LineVisible = false;
						highLowSeries.AddValues(points);
						this.chart_mapAccumSpectrum.ViewXY.HighLowSeries.Add(highLowSeries);
						if (this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value == 1.7976931348623157E+308)
						{
							this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = dMinValue;
						}
					}
					switch (this.m_mappingData.m_xAxisUnit)
					{
					case Constants.XAXIS_UNIT.WAVELENGTH:
						this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.Text = "Wavelength (nm)";
						break;
					case Constants.XAXIS_UNIT.RAMAN_SHIFT:
						this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.Text = "Raman shift (cm-1)";
						break;
					case Constants.XAXIS_UNIT.ELECTRONVOLT:
						this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.Text = "Electronvolt (eV)";
						break;
					case Constants.XAXIS_UNIT.INDEX:
						this.chart_mapAccumSpectrum.ViewXY.XAxes[0].Title.Text = "Index";
						break;
					}
					this.chart_mapAccumSpectrum.ViewXY.PointLineSeries.AddRange(listSeries);
					if (this.ckb_mapChartAutoFit.Checked)
					{
						this.chart_mapAccumSpectrum.ViewXY.ZoomToFit();
					}
					this.chart_mapAccumSpectrum.EndUpdate();
					listSeries.Clear();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_mapAccumSpectrum.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00039284 File Offset: 0x00037484
		private void UpdateMapOpticalImage()
		{
			try
			{
				if (this.chart_mapOpticalImage.InvokeRequired)
				{
					MainForm.delUpdateMapOpticalImage del = new MainForm.delUpdateMapOpticalImage(this.UpdateMapOpticalImage);
					this.chart_mapOpticalImage.Invoke(del);
				}
				else if (this.m_bmpMapOpticalImage != null && this.m_mappingData.m_bmpOrg != null)
				{
					this.chart_mapOpticalImage.BeginUpdate();
					if (this.m_bmpMapOpticalImage.Size == this.m_mappingData.m_bmpOrg.Size)
					{
						double dRangeX = (double)this.m_mappingData.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth;
						double dRangeY = (double)this.m_mappingData.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight;
						this.m_mapOpticalImageAnnotation.AxisValuesBoundaries.SetValues(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
						this.chart_mapOpticalImage.ViewXY.XAxes[0].SetRange(-dRangeX / 2.0, dRangeX / 2.0);
						this.chart_mapOpticalImage.ViewXY.YAxes[0].SetRange(-dRangeY / 2.0, dRangeY / 2.0);
					}
					else
					{
						double dRangeX2 = (double)this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_dMapStepXY * 1000.0;
						double dRangeY2 = (double)this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_dMapStepXY * 1000.0;
						this.m_mapOpticalImageAnnotation.AxisValuesBoundaries.SetValues(-dRangeX2 / 2.0, dRangeX2 / 2.0, -dRangeY2 / 2.0, dRangeY2 / 2.0);
						int iWidth = this.chart_mapOpticalImage.Width - this.chart_mapOpticalImage.ViewXY.Margins.Left - this.chart_mapOpticalImage.ViewXY.Margins.Right;
						int iHeight = this.chart_mapOpticalImage.Height - this.chart_mapOpticalImage.ViewXY.Margins.Top - this.chart_mapOpticalImage.ViewXY.Margins.Bottom;
						float num = (float)iWidth / (float)iHeight;
						float fImgAspect = (float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY;
						if (num > fImgAspect)
						{
							double dDispWidth = (double)iHeight * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
							double dG = dRangeX2 * (double)iWidth / dDispWidth;
							this.chart_mapOpticalImage.ViewXY.XAxes[0].SetRange(-dG / 2.0, dG / 2.0);
							this.chart_mapOpticalImage.ViewXY.YAxes[0].SetRange(-dRangeY2 / 2.0, dRangeY2 / 2.0);
						}
						else
						{
							double dDispHeight = (double)iWidth * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
							double dG2 = dRangeY2 * (double)iHeight / dDispHeight;
							this.chart_mapOpticalImage.ViewXY.XAxes[0].SetRange(-dRangeX2 / 2.0, dRangeX2 / 2.0);
							this.chart_mapOpticalImage.ViewXY.YAxes[0].SetRange(-dG2 / 2.0, dG2 / 2.0);
						}
					}
					this.m_mapOpticalImageAnnotation.Fill.Bitmap.Image = this.m_bmpMapOpticalImage;
					FreeformPointLineSeries freeformPointLineSeries = this.chart_mapOpticalImage.ViewXY.FreeformPointLineSeries[0];
					FreeformPointLineSeries horizontal = this.chart_mapOpticalImage.ViewXY.FreeformPointLineSeries[1];
					freeformPointLineSeries.Points[0].X = this.m_selectedIntensityPoint.X;
					freeformPointLineSeries.Points[1].X = this.m_selectedIntensityPoint.X;
					freeformPointLineSeries.Points[0].Y = -99999999.0;
					freeformPointLineSeries.Points[1].Y = 99999999.0;
					freeformPointLineSeries.Visible = this.m_bIsMapCrosshairVisible;
					horizontal.Points[0].X = -99999999.0;
					horizontal.Points[1].X = 99999999.0;
					horizontal.Points[0].Y = this.m_selectedIntensityPoint.Y;
					horizontal.Points[1].Y = this.m_selectedIntensityPoint.Y;
					horizontal.Visible = this.m_bIsMapCrosshairVisible;
					this.chart_mapOpticalImage.EndUpdate();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				this.chart_mapOpticalImage.EndUpdate();
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000397DC File Offset: 0x000379DC
		private void UpdateMapMergedImage()
		{
			try
			{
				if (this.chart_mapMergedImage.InvokeRequired)
				{
					MainForm.delUpdateMapMergedImage del = new MainForm.delUpdateMapMergedImage(this.UpdateMapMergedImage);
					this.chart_mapMergedImage.Invoke(del);
				}
				else if (this.m_mappingData.m_listRois.Count == 0)
				{
					this.chart_mapMergedImage.BeginUpdate();
					this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Clear();
					this.chart_mapMergedImage.EndUpdate();
				}
				else
				{
					this.chart_mapMergedImage.BeginUpdate();
					double dRangeX = (double)this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_dMapStepXY * 1000.0;
					double dRangeY = (double)this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_dMapStepXY * 1000.0;
					double dXRangeMin = -dRangeX / 2.0;
					double dYRangeMin = -dRangeY / 2.0;
					Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
					if (dataType != Constants.DATA_TYPE.MAPPING_2D)
					{
						if (dataType == Constants.DATA_TYPE.MAPPING_3D)
						{
							if (this.ckb_stackView.Checked)
							{
								this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Clear();
								this.chart_mapMergedImage.View3D.SurfaceMeshSeries3D.Clear();
								int iHeight = (int)this.chart_mapMergedImage.View3D.Dimensions.Z;
								int iWidth = (int)this.chart_mapMergedImage.View3D.Dimensions.X;
								float num = (float)iWidth / (float)iHeight;
								float fImgAspect = (float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY;
								if (num > fImgAspect)
								{
									double dDispWidth = (double)iHeight * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
									double dG = dRangeX * (double)iWidth / dDispWidth;
									this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dG / 2.0, dG / 2.0);
									this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dRangeY / 2.0, dRangeY / 2.0);
								}
								else
								{
									double dDispHeight = (double)iWidth * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
									double dG2 = dRangeY * (double)iHeight / dDispHeight;
									this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dRangeX / 2.0, dRangeX / 2.0);
									this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dG2 / 2.0, dG2 / 2.0);
								}
								this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(0.0, this.m_mappingData.m_dMapStepZ * (double)this.m_mappingData.m_iMapSizeZ * 1000.0);
								SurfaceMeshSeries3D surfaceMeshSeries3D = new SurfaceMeshSeries3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								surfaceMeshSeries3D.Fill = SurfaceFillStyle.None;
								surfaceMeshSeries3D.ContourLineType = ContourLineType3D.None;
								surfaceMeshSeries3D.WireframeLineStyle.Width = 1f;
								surfaceMeshSeries3D.DrawWireframeThrough = false;
								surfaceMeshSeries3D.SuppressLighting = true;
								List<SurfacePoint> listPoints = new List<SurfacePoint>();
								if ((double)this.m_mappingData.m_iMapSizeX <= this.m_mappingData.m_dMapStepXY)
								{
									int num2 = this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeY;
								}
								else
								{
									int num3 = this.m_iStackInterpFactor / this.m_mappingData.m_iMapSizeX;
								}
								if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
								{
									surfaceMeshSeries3D.WireframeType = SurfaceWireframeType3D.DotsPalettedByValue;
									double dArithmeticMinValue = double.MaxValue;
									double dArithmeticMaxValue = double.MinValue;
									switch (this.m_mappingData.m_arithmeticParam.m_operator)
									{
									case Constants.OPERATOR.ADD:
										for (int z = 0; z < this.m_mappingData.m_iMapSizeZ; z++)
										{
											for (int y = 0; y < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y++)
											{
												for (int x = 0; x < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x++)
												{
													int iMapSizeX = this.m_mappingData.m_iMapSizeX;
													int iMapSizeY = this.m_mappingData.m_iMapSizeY;
													int iMapSizeX2 = this.m_iMapSizeX;
													SurfacePoint surfacePoint = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x, y, z);
													SurfacePoint surfacePoint2 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x, y, z);
													SurfacePoint surfacePointRes = surfacePoint;
													surfacePointRes.Value = surfacePoint.Value + surfacePoint2.Value;
													if (surfacePointRes.Value < dArithmeticMinValue)
													{
														dArithmeticMinValue = surfacePointRes.Value;
													}
													if (surfacePointRes.Value > dArithmeticMaxValue)
													{
														dArithmeticMaxValue = surfacePointRes.Value;
													}
												}
											}
										}
										surfaceMeshSeries3D.ContourPalette.MinValue = dArithmeticMinValue;
										surfaceMeshSeries3D.ContourPalette.Steps.Clear();
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue));
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue));
										break;
									case Constants.OPERATOR.SUB:
										for (int z2 = 0; z2 < this.m_mappingData.m_iMapSizeZ; z2++)
										{
											for (int y2 = 0; y2 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y2++)
											{
												for (int x2 = 0; x2 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x2++)
												{
													int iMapSizeX3 = this.m_mappingData.m_iMapSizeX;
													int iMapSizeY2 = this.m_mappingData.m_iMapSizeY;
													int iMapSizeX4 = this.m_iMapSizeX;
													SurfacePoint surfacePoint3 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x2, y2, z2);
													SurfacePoint surfacePoint4 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x2, y2, z2);
													SurfacePoint surfacePointRes2 = surfacePoint3;
													surfacePointRes2.Value = surfacePoint3.Value - surfacePoint4.Value;
													if (surfacePointRes2.Value < dArithmeticMinValue)
													{
														dArithmeticMinValue = surfacePointRes2.Value;
													}
													if (surfacePointRes2.Value > dArithmeticMaxValue)
													{
														dArithmeticMaxValue = surfacePointRes2.Value;
													}
												}
											}
										}
										surfaceMeshSeries3D.ContourPalette.MinValue = dArithmeticMinValue;
										surfaceMeshSeries3D.ContourPalette.Steps.Clear();
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue));
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue));
										break;
									case Constants.OPERATOR.MULTIPLY:
										for (int z3 = 0; z3 < this.m_mappingData.m_iMapSizeZ; z3++)
										{
											for (int y3 = 0; y3 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y3++)
											{
												for (int x3 = 0; x3 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x3++)
												{
													int iMapSizeX5 = this.m_mappingData.m_iMapSizeX;
													int iMapSizeY3 = this.m_mappingData.m_iMapSizeY;
													int iMapSizeX6 = this.m_iMapSizeX;
													SurfacePoint surfacePoint5 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x3, y3, z3);
													SurfacePoint surfacePoint6 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x3, y3, z3);
													SurfacePoint surfacePointRes3 = surfacePoint5;
													surfacePointRes3.Value = surfacePoint5.Value * surfacePoint6.Value;
													if (surfacePointRes3.Value < dArithmeticMinValue)
													{
														dArithmeticMinValue = surfacePointRes3.Value;
													}
													if (surfacePointRes3.Value > dArithmeticMaxValue)
													{
														dArithmeticMaxValue = surfacePointRes3.Value;
													}
												}
											}
										}
										surfaceMeshSeries3D.ContourPalette.MinValue = dArithmeticMinValue;
										surfaceMeshSeries3D.ContourPalette.Steps.Clear();
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue));
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue));
										break;
									case Constants.OPERATOR.DIVIDE:
										for (int z4 = 0; z4 < this.m_mappingData.m_iMapSizeZ; z4++)
										{
											for (int y4 = 0; y4 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y4++)
											{
												for (int x4 = 0; x4 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x4++)
												{
													int iMapSizeX7 = this.m_mappingData.m_iMapSizeX;
													int iMapSizeY4 = this.m_mappingData.m_iMapSizeY;
													int iMapSizeX8 = this.m_iMapSizeX;
													SurfacePoint surfacePoint7 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x4, y4, z4);
													SurfacePoint surfacePoint8 = this.m_listMapRoiViewControl[this.m_mappingData.m_arithmeticParam.m_iROI1].GetSurfacePointData(x4, y4, z4);
													SurfacePoint surfacePointRes4 = surfacePoint7;
													surfacePointRes4.Value = surfacePoint7.Value / surfacePoint8.Value;
													if (surfacePointRes4.Value < dArithmeticMinValue)
													{
														dArithmeticMinValue = surfacePointRes4.Value;
													}
													if (surfacePointRes4.Value > dArithmeticMaxValue)
													{
														dArithmeticMaxValue = surfacePointRes4.Value;
													}
												}
											}
										}
										surfaceMeshSeries3D.ContourPalette.MinValue = dArithmeticMinValue;
										surfaceMeshSeries3D.ContourPalette.Steps.Clear();
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue));
										surfaceMeshSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceMeshSeries3D.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue));
										break;
									}
								}
								else
								{
									surfaceMeshSeries3D.WireframeType = SurfaceWireframeType3D.DotsSourcePointColored;
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										surfaceMeshSeries3D.Title.Text = "Peak";
										this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Peak";
										for (int z5 = 0; z5 < this.m_mappingData.m_iMapSizeZ; z5++)
										{
											for (int y5 = 0; y5 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y5++)
											{
												for (int x5 = 0; x5 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x5++)
												{
													double dMax = double.MinValue;
													int iRoiIdx = 0;
													SurfacePoint maxPoint = default(SurfacePoint);
													for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
													{
														SurfacePoint _point = this.m_listMapRoiViewControl[i].GetSurfacePointData(x5, y5, z5);
														if (dMax <= _point.Value)
														{
															dMax = _point.Value;
															iRoiIdx = i;
															maxPoint = _point;
														}
													}
													if (dMax >= this.m_mappingData.m_listRois[iRoiIdx].m_dMinPeak)
													{
														listPoints.Add(maxPoint);
													}
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										surfaceMeshSeries3D.Title.Text = "FWHM";
										this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "FWHM";
										for (int z6 = 0; z6 < this.m_mappingData.m_iMapSizeZ; z6++)
										{
											for (int y6 = 0; y6 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y6++)
											{
												for (int x6 = 0; x6 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x6++)
												{
													double dMax2 = double.MinValue;
													int iRoiIdx2 = 0;
													SurfacePoint maxPoint2 = default(SurfacePoint);
													for (int j = 0; j < this.m_mappingData.m_listRois.Count; j++)
													{
														SurfacePoint _point2 = this.m_listMapRoiViewControl[j].GetSurfacePointData(x6, y6, z6);
														if (dMax2 <= _point2.Value)
														{
															dMax2 = _point2.Value;
															iRoiIdx2 = j;
															maxPoint2 = _point2;
														}
													}
													if (dMax2 >= this.m_mappingData.m_listRois[iRoiIdx2].m_dMinFwhm)
													{
														listPoints.Add(maxPoint2);
													}
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										surfaceMeshSeries3D.Title.Text = "Integration";
										this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Integration";
										for (int z7 = 0; z7 < this.m_mappingData.m_iMapSizeZ; z7++)
										{
											for (int y7 = 0; y7 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y7++)
											{
												for (int x7 = 0; x7 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x7++)
												{
													double dMax3 = double.MinValue;
													int iRoiIdx3 = 0;
													SurfacePoint maxPoint3 = default(SurfacePoint);
													for (int k = 0; k < this.m_mappingData.m_listRois.Count; k++)
													{
														SurfacePoint _point3 = this.m_listMapRoiViewControl[k].GetSurfacePointData(x7, y7, z7);
														if (dMax3 <= _point3.Value)
														{
															dMax3 = _point3.Value;
															iRoiIdx3 = k;
															maxPoint3 = _point3;
														}
													}
													if (dMax3 >= this.m_mappingData.m_listRois[iRoiIdx3].m_dMinIntegral)
													{
														listPoints.Add(maxPoint3);
													}
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										surfaceMeshSeries3D.Title.Text = "Wavelength";
										this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Wavelength";
										for (int z8 = 0; z8 < this.m_mappingData.m_iMapSizeZ; z8++)
										{
											for (int y8 = 0; y8 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0].Length; y8++)
											{
												for (int x8 = 0; x8 < this.m_listMapRoiViewControl[0].m_listSurfacePoints[0][0].Length; x8++)
												{
													double dMax4 = double.MinValue;
													int iRoiIdx4 = 0;
													SurfacePoint maxPoint4 = default(SurfacePoint);
													for (int l = 0; l < this.m_mappingData.m_listRois.Count; l++)
													{
														SurfacePoint _point4 = this.m_listMapRoiViewControl[l].GetSurfacePointData(x8, y8, z8);
														if (dMax4 <= _point4.Value)
														{
															dMax4 = _point4.Value;
															iRoiIdx4 = l;
															maxPoint4 = _point4;
														}
													}
													if (dMax4 >= this.m_mappingData.m_listRois[iRoiIdx4].m_dMinWavelength)
													{
														listPoints.Add(maxPoint4);
													}
												}
											}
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
									for (int m = 0; m < iPointCount; m++)
									{
										int iCol = m / iRowCount;
										int iRow = m % iRowCount;
										dataPoints[iCol, iRow] = listPoints[m];
									}
									SurfacePoint invalidPoint = new SurfacePoint(0.0, -100.0, 0.0, Color.FromArgb(0, Color.White));
									for (int n = 0; n < iExtraPoints; n++)
									{
										dataPoints[iColumnCount - 1, iRowCount - 1 - n] = invalidPoint;
									}
									surfaceMeshSeries3D.Data = dataPoints;
									this.chart_mapMergedImage.View3D.SurfaceMeshSeries3D.Add(surfaceMeshSeries3D);
								}
								this.chart_mapMergedImage.View3D.Rectangles.Clear();
							}
							else
							{
								MainForm.MAP_IMAGE_UPDATE_TYPE mapImageUpdateType = this.m_mapImageUpdateType;
								if (mapImageUpdateType != MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE)
								{
									if (mapImageUpdateType == MainForm.MAP_IMAGE_UPDATE_TYPE.CROSSHAIR)
									{
										FreeformPointLineSeries freeformPointLineSeries = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[0];
										FreeformPointLineSeries horizontal = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[1];
										freeformPointLineSeries.Points[0].X = this.m_selectedIntensityPoint.X;
										freeformPointLineSeries.Points[1].X = this.m_selectedIntensityPoint.X;
										freeformPointLineSeries.Points[0].Y = -99999999.0;
										freeformPointLineSeries.Points[1].Y = 99999999.0;
										freeformPointLineSeries.Visible = this.m_bIsMapCrosshairVisible;
										horizontal.Points[0].X = -99999999.0;
										horizontal.Points[1].X = 99999999.0;
										horizontal.Points[0].Y = this.m_selectedIntensityPoint.Y;
										horizontal.Points[1].Y = this.m_selectedIntensityPoint.Y;
										horizontal.Visible = this.m_bIsMapCrosshairVisible;
										Rectangle3D planeX = this.chart_mapMergedImage.View3D.Rectangles[0];
										Rectangle3D rectangle3D = this.chart_mapMergedImage.View3D.Rectangles[1];
										planeX.Center.X = this.m_selectedIntensityPoint.X;
										rectangle3D.Center.Z = this.m_selectedIntensityPoint.Y;
										planeX.Visible = this.m_bIsMapCrosshairVisible;
										rectangle3D.Visible = this.m_bIsMapCrosshairVisible;
										this.lb_selectedPixel.Text = string.Concat(new string[]
										{
											"X(",
											this.m_iSelectedPosX.ToString(),
											"), Y(",
											this.m_iSelectedPosY.ToString(),
											")"
										});
									}
								}
								else
								{
									List<IntensityGridSeries> listIntensityGridSeries = new List<IntensityGridSeries>();
									double dArithmeticMinValue2 = double.MaxValue;
									double dArithmeticMaxValue2 = double.MinValue;
									IntensityGridSeries intensityGridSeries;
									IntensityPoint[,] intensityPoints;
									if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
									{
										intensityGridSeries = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0];
										intensityGridSeries.ContourLineType = ContourLineTypeXY.None;
										intensityGridSeries.Optimization = IntensitySeriesOptimization.DynamicData;
										intensityGridSeries.Fill = IntensityFillStyle.Paletted;
										intensityGridSeries.Title.Visible = false;
										intensityGridSeries.LegendBoxUnits = "";
										intensityGridSeries.LegendBoxValuesFormat = "0";
										intensityGridSeries.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
										intensityGridSeries.Clear();
										intensityGridSeries.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
										intensityPoints = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
										switch (this.m_mappingData.m_arithmeticParam.m_operator)
										{
										case Constants.OPERATOR.ADD:
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												intensityGridSeries.Title.Text = "Peak";
												for (int y9 = 0; y9 < this.m_mappingData.m_iMapSizeY; y9++)
												{
													for (int x9 = 0; x9 < this.m_mappingData.m_iMapSizeX; x9++)
													{
														int iIdx = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y9 * this.m_mappingData.m_iMapSizeX + x9;
														int iYIdx = this.m_mappingData.m_iMapSizeY - y9 - 1;
														intensityPoints[x9, iYIdx].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x9;
														intensityPoints[x9, iYIdx].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y9;
														intensityPoints[x9, iYIdx].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak;
														if (intensityPoints[x9, iYIdx].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x9, iYIdx].Value;
														}
														if (intensityPoints[x9, iYIdx].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x9, iYIdx].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												intensityGridSeries.Title.Text = "FWHM";
												for (int y10 = 0; y10 < this.m_mappingData.m_iMapSizeY; y10++)
												{
													for (int x10 = 0; x10 < this.m_mappingData.m_iMapSizeX; x10++)
													{
														int iIdx2 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y10 * this.m_mappingData.m_iMapSizeX + x10;
														int iYIdx2 = this.m_mappingData.m_iMapSizeY - y10 - 1;
														intensityPoints[x10, iYIdx2].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x10;
														intensityPoints[x10, iYIdx2].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y10;
														intensityPoints[x10, iYIdx2].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx2].m_dFwhm + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx2].m_dFwhm;
														if (intensityPoints[x10, iYIdx2].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x10, iYIdx2].Value;
														}
														if (intensityPoints[x10, iYIdx2].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x10, iYIdx2].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												intensityGridSeries.Title.Text = "Integration";
												for (int y11 = 0; y11 < this.m_mappingData.m_iMapSizeY; y11++)
												{
													for (int x11 = 0; x11 < this.m_mappingData.m_iMapSizeX; x11++)
													{
														int iIdx3 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y11 * this.m_mappingData.m_iMapSizeX + x11;
														int iYIdx3 = this.m_mappingData.m_iMapSizeY - y11 - 1;
														intensityPoints[x11, iYIdx3].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x11;
														intensityPoints[x11, iYIdx3].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y11;
														intensityPoints[x11, iYIdx3].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx3].m_dIntegral + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx3].m_dIntegral;
														if (intensityPoints[x11, iYIdx3].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x11, iYIdx3].Value;
														}
														if (intensityPoints[x11, iYIdx3].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x11, iYIdx3].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												intensityGridSeries.Title.Text = "Wavelength";
												for (int y12 = 0; y12 < this.m_mappingData.m_iMapSizeY; y12++)
												{
													for (int x12 = 0; x12 < this.m_mappingData.m_iMapSizeX; x12++)
													{
														int iIdx4 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y12 * this.m_mappingData.m_iMapSizeX + x12;
														int iYIdx4 = this.m_mappingData.m_iMapSizeY - y12 - 1;
														intensityPoints[x12, iYIdx4].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x12;
														intensityPoints[x12, iYIdx4].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y12;
														intensityPoints[x12, iYIdx4].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx4].m_dWavelength + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx4].m_dWavelength;
														if (intensityPoints[x12, iYIdx4].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x12, iYIdx4].Value;
														}
														if (intensityPoints[x12, iYIdx4].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x12, iYIdx4].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											}
											break;
										case Constants.OPERATOR.SUB:
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												intensityGridSeries.Title.Text = "Peak";
												for (int y13 = 0; y13 < this.m_mappingData.m_iMapSizeY; y13++)
												{
													for (int x13 = 0; x13 < this.m_mappingData.m_iMapSizeX; x13++)
													{
														int iIdx5 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y13 * this.m_mappingData.m_iMapSizeX + x13;
														int iYIdx5 = this.m_mappingData.m_iMapSizeY - y13 - 1;
														intensityPoints[x13, iYIdx5].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x13;
														intensityPoints[x13, iYIdx5].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y13;
														intensityPoints[x13, iYIdx5].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx5].m_dPeak - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx5].m_dPeak;
														if (intensityPoints[x13, iYIdx5].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x13, iYIdx5].Value;
														}
														if (intensityPoints[x13, iYIdx5].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x13, iYIdx5].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												intensityGridSeries.Title.Text = "FWHM";
												for (int y14 = 0; y14 < this.m_mappingData.m_iMapSizeY; y14++)
												{
													for (int x14 = 0; x14 < this.m_mappingData.m_iMapSizeX; x14++)
													{
														int iIdx6 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y14 * this.m_mappingData.m_iMapSizeX + x14;
														int iYIdx6 = this.m_mappingData.m_iMapSizeY - y14 - 1;
														intensityPoints[x14, iYIdx6].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x14;
														intensityPoints[x14, iYIdx6].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y14;
														intensityPoints[x14, iYIdx6].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx6].m_dFwhm - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx6].m_dFwhm;
														if (intensityPoints[x14, iYIdx6].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x14, iYIdx6].Value;
														}
														if (intensityPoints[x14, iYIdx6].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x14, iYIdx6].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												intensityGridSeries.Title.Text = "Integration";
												for (int y15 = 0; y15 < this.m_mappingData.m_iMapSizeY; y15++)
												{
													for (int x15 = 0; x15 < this.m_mappingData.m_iMapSizeX; x15++)
													{
														int iIdx7 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y15 * this.m_mappingData.m_iMapSizeX + x15;
														int iYIdx7 = this.m_mappingData.m_iMapSizeY - y15 - 1;
														intensityPoints[x15, iYIdx7].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x15;
														intensityPoints[x15, iYIdx7].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y15;
														intensityPoints[x15, iYIdx7].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx7].m_dIntegral - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx7].m_dIntegral;
														if (intensityPoints[x15, iYIdx7].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x15, iYIdx7].Value;
														}
														if (intensityPoints[x15, iYIdx7].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x15, iYIdx7].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												intensityGridSeries.Title.Text = "Wavelength";
												for (int y16 = 0; y16 < this.m_mappingData.m_iMapSizeY; y16++)
												{
													for (int x16 = 0; x16 < this.m_mappingData.m_iMapSizeX; x16++)
													{
														int iIdx8 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y16 * this.m_mappingData.m_iMapSizeX + x16;
														int iYIdx8 = this.m_mappingData.m_iMapSizeY - y16 - 1;
														intensityPoints[x16, iYIdx8].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x16;
														intensityPoints[x16, iYIdx8].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y16;
														intensityPoints[x16, iYIdx8].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx8].m_dWavelength - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx8].m_dWavelength;
														if (intensityPoints[x16, iYIdx8].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x16, iYIdx8].Value;
														}
														if (intensityPoints[x16, iYIdx8].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x16, iYIdx8].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											}
											break;
										case Constants.OPERATOR.MULTIPLY:
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												intensityGridSeries.Title.Text = "Peak";
												for (int y17 = 0; y17 < this.m_mappingData.m_iMapSizeY; y17++)
												{
													for (int x17 = 0; x17 < this.m_mappingData.m_iMapSizeX; x17++)
													{
														int iIdx9 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y17 * this.m_mappingData.m_iMapSizeX + x17;
														int iYIdx9 = this.m_mappingData.m_iMapSizeY - y17 - 1;
														intensityPoints[x17, iYIdx9].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x17;
														intensityPoints[x17, iYIdx9].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y17;
														intensityPoints[x17, iYIdx9].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx9].m_dPeak * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx9].m_dPeak;
														if (intensityPoints[x17, iYIdx9].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x17, iYIdx9].Value;
														}
														if (intensityPoints[x17, iYIdx9].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x17, iYIdx9].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												intensityGridSeries.Title.Text = "FWHM";
												for (int y18 = 0; y18 < this.m_mappingData.m_iMapSizeY; y18++)
												{
													for (int x18 = 0; x18 < this.m_mappingData.m_iMapSizeX; x18++)
													{
														int iIdx10 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y18 * this.m_mappingData.m_iMapSizeX + x18;
														int iYIdx10 = this.m_mappingData.m_iMapSizeY - y18 - 1;
														intensityPoints[x18, iYIdx10].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x18;
														intensityPoints[x18, iYIdx10].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y18;
														intensityPoints[x18, iYIdx10].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx10].m_dFwhm * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx10].m_dFwhm;
														if (intensityPoints[x18, iYIdx10].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x18, iYIdx10].Value;
														}
														if (intensityPoints[x18, iYIdx10].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x18, iYIdx10].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												intensityGridSeries.Title.Text = "Integration";
												for (int y19 = 0; y19 < this.m_mappingData.m_iMapSizeY; y19++)
												{
													for (int x19 = 0; x19 < this.m_mappingData.m_iMapSizeX; x19++)
													{
														int iIdx11 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y19 * this.m_mappingData.m_iMapSizeX + x19;
														int iYIdx11 = this.m_mappingData.m_iMapSizeY - y19 - 1;
														intensityPoints[x19, iYIdx11].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x19;
														intensityPoints[x19, iYIdx11].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y19;
														intensityPoints[x19, iYIdx11].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx11].m_dIntegral * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx11].m_dIntegral;
														if (intensityPoints[x19, iYIdx11].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x19, iYIdx11].Value;
														}
														if (intensityPoints[x19, iYIdx11].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x19, iYIdx11].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												intensityGridSeries.Title.Text = "Wavelength";
												for (int y20 = 0; y20 < this.m_mappingData.m_iMapSizeY; y20++)
												{
													for (int x20 = 0; x20 < this.m_mappingData.m_iMapSizeX; x20++)
													{
														int iIdx12 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y20 * this.m_mappingData.m_iMapSizeX + x20;
														int iYIdx12 = this.m_mappingData.m_iMapSizeY - y20 - 1;
														intensityPoints[x20, iYIdx12].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x20;
														intensityPoints[x20, iYIdx12].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y20;
														intensityPoints[x20, iYIdx12].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx12].m_dWavelength * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx12].m_dWavelength;
														if (intensityPoints[x20, iYIdx12].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x20, iYIdx12].Value;
														}
														if (intensityPoints[x20, iYIdx12].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x20, iYIdx12].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											}
											break;
										case Constants.OPERATOR.DIVIDE:
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												intensityGridSeries.Title.Text = "Peak";
												for (int y21 = 0; y21 < this.m_mappingData.m_iMapSizeY; y21++)
												{
													for (int x21 = 0; x21 < this.m_mappingData.m_iMapSizeX; x21++)
													{
														int iIdx13 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y21 * this.m_mappingData.m_iMapSizeX + x21;
														int iYIdx13 = this.m_mappingData.m_iMapSizeY - y21 - 1;
														intensityPoints[x21, iYIdx13].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x21;
														intensityPoints[x21, iYIdx13].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y21;
														intensityPoints[x21, iYIdx13].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx13].m_dPeak / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx13].m_dPeak;
														if (intensityPoints[x21, iYIdx13].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x21, iYIdx13].Value;
														}
														if (intensityPoints[x21, iYIdx13].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x21, iYIdx13].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												intensityGridSeries.Title.Text = "FWHM";
												for (int y22 = 0; y22 < this.m_mappingData.m_iMapSizeY; y22++)
												{
													for (int x22 = 0; x22 < this.m_mappingData.m_iMapSizeX; x22++)
													{
														int iIdx14 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y22 * this.m_mappingData.m_iMapSizeX + x22;
														int iYIdx14 = this.m_mappingData.m_iMapSizeY - y22 - 1;
														intensityPoints[x22, iYIdx14].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x22;
														intensityPoints[x22, iYIdx14].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y22;
														intensityPoints[x22, iYIdx14].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx14].m_dFwhm / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx14].m_dFwhm;
														if (intensityPoints[x22, iYIdx14].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x22, iYIdx14].Value;
														}
														if (intensityPoints[x22, iYIdx14].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x22, iYIdx14].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												intensityGridSeries.Title.Text = "Integration";
												for (int y23 = 0; y23 < this.m_mappingData.m_iMapSizeY; y23++)
												{
													for (int x23 = 0; x23 < this.m_mappingData.m_iMapSizeX; x23++)
													{
														int iIdx15 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y23 * this.m_mappingData.m_iMapSizeX + x23;
														int iYIdx15 = this.m_mappingData.m_iMapSizeY - y23 - 1;
														intensityPoints[x23, iYIdx15].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x23;
														intensityPoints[x23, iYIdx15].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y23;
														intensityPoints[x23, iYIdx15].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx15].m_dIntegral / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx15].m_dIntegral;
														if (intensityPoints[x23, iYIdx15].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x23, iYIdx15].Value;
														}
														if (intensityPoints[x23, iYIdx15].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x23, iYIdx15].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												intensityGridSeries.Title.Text = "Wavelength";
												for (int y24 = 0; y24 < this.m_mappingData.m_iMapSizeY; y24++)
												{
													for (int x24 = 0; x24 < this.m_mappingData.m_iMapSizeX; x24++)
													{
														int iIdx16 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y24 * this.m_mappingData.m_iMapSizeX + x24;
														int iYIdx16 = this.m_mappingData.m_iMapSizeY - y24 - 1;
														intensityPoints[x24, iYIdx16].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x24;
														intensityPoints[x24, iYIdx16].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y24;
														intensityPoints[x24, iYIdx16].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx16].m_dWavelength / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx16].m_dWavelength;
														if (intensityPoints[x24, iYIdx16].Value < dArithmeticMinValue2)
														{
															dArithmeticMinValue2 = intensityPoints[x24, iYIdx16].Value;
														}
														if (intensityPoints[x24, iYIdx16].Value > dArithmeticMaxValue2)
														{
															dArithmeticMaxValue2 = intensityPoints[x24, iYIdx16].Value;
														}
													}
												}
												intensityGridSeries.ValueRangePalette.MinValue = dArithmeticMinValue2;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
												break;
											}
											break;
										}
									}
									else
									{
										for (int i2 = 0; i2 < this.m_mappingData.m_listRois.Count; i2++)
										{
											intensityGridSeries = new IntensityGridSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
											intensityGridSeries.ContourLineType = ContourLineTypeXY.None;
											intensityGridSeries.Optimization = IntensitySeriesOptimization.DynamicData;
											intensityGridSeries.Fill = IntensityFillStyle.Paletted;
											intensityGridSeries.Title.Visible = false;
											intensityGridSeries.LegendBoxUnits = "";
											intensityGridSeries.LegendBoxValuesFormat = "0";
											intensityGridSeries.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
											intensityGridSeries.Clear();
											intensityGridSeries.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
											intensityPoints = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												intensityGridSeries.Title.Text = "Peak";
												intensityGridSeries.ValueRangePalette.MinValue = 0.0;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_minColor, this.m_mappingData.m_listRois[i2].m_dMinPeak));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_maxColor, this.m_mappingData.m_listRois[i2].m_dMaxPeak));
												for (int y25 = 0; y25 < this.m_mappingData.m_iMapSizeY; y25++)
												{
													for (int x25 = 0; x25 < this.m_mappingData.m_iMapSizeX; x25++)
													{
														int iIdx17 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y25 * this.m_mappingData.m_iMapSizeX + x25;
														int iYIdx17 = this.m_mappingData.m_iMapSizeY - y25 - 1;
														intensityPoints[x25, iYIdx17].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x25;
														intensityPoints[x25, iYIdx17].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y25;
														if (this.m_mappingData.m_listRois[i2].m_data[iIdx17].m_dPeak < this.m_mappingData.m_listRois[i2].m_dMinPeak)
														{
															intensityPoints[x25, iYIdx17].Value = this.m_mappingData.m_listRois[i2].m_dOrgMinPeak;
														}
														else if (this.m_mappingData.m_listRois[i2].m_data[iIdx17].m_dPeak > this.m_mappingData.m_listRois[i2].m_dMaxPeak)
														{
															intensityPoints[x25, iYIdx17].Value = this.m_mappingData.m_listRois[i2].m_dOrgMaxPeak;
														}
														else
														{
															intensityPoints[x25, iYIdx17].Value = this.m_mappingData.m_listRois[i2].m_data[iIdx17].m_dPeak;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												intensityGridSeries.Title.Text = "FWHM";
												intensityGridSeries.ValueRangePalette.MinValue = 0.0;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_minColor, this.m_mappingData.m_listRois[i2].m_dMinFwhm));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_maxColor, this.m_mappingData.m_listRois[i2].m_dMaxFwhm));
												for (int y26 = 0; y26 < this.m_mappingData.m_iMapSizeY; y26++)
												{
													for (int x26 = 0; x26 < this.m_mappingData.m_iMapSizeX; x26++)
													{
														int iIdx18 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y26 * this.m_mappingData.m_iMapSizeX + x26;
														int iYIdx18 = this.m_mappingData.m_iMapSizeY - y26 - 1;
														intensityPoints[x26, iYIdx18].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x26;
														intensityPoints[x26, iYIdx18].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y26;
														if (this.m_mappingData.m_listRois[i2].m_data[iIdx18].m_dFwhm < this.m_mappingData.m_listRois[i2].m_dMinFwhm)
														{
															intensityPoints[x26, iYIdx18].Value = this.m_mappingData.m_listRois[i2].m_dOrgMinFwhm;
														}
														else if (this.m_mappingData.m_listRois[i2].m_data[iIdx18].m_dFwhm > this.m_mappingData.m_listRois[i2].m_dMaxFwhm)
														{
															intensityPoints[x26, iYIdx18].Value = this.m_mappingData.m_listRois[i2].m_dOrgMaxFwhm;
														}
														else
														{
															intensityPoints[x26, iYIdx18].Value = this.m_mappingData.m_listRois[i2].m_data[iIdx18].m_dFwhm;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												intensityGridSeries.Title.Text = "Integration";
												intensityGridSeries.ValueRangePalette.MinValue = 0.0;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_minColor, this.m_mappingData.m_listRois[i2].m_dMinIntegral));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_maxColor, this.m_mappingData.m_listRois[i2].m_dMaxIntegral));
												for (int y27 = 0; y27 < this.m_mappingData.m_iMapSizeY; y27++)
												{
													for (int x27 = 0; x27 < this.m_mappingData.m_iMapSizeX; x27++)
													{
														int iIdx19 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y27 * this.m_mappingData.m_iMapSizeX + x27;
														int iYIdx19 = this.m_mappingData.m_iMapSizeY - y27 - 1;
														intensityPoints[x27, iYIdx19].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x27;
														intensityPoints[x27, iYIdx19].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y27;
														if (this.m_mappingData.m_listRois[i2].m_data[iIdx19].m_dIntegral < this.m_mappingData.m_listRois[i2].m_dMinIntegral)
														{
															intensityPoints[x27, iYIdx19].Value = this.m_mappingData.m_listRois[i2].m_dOrgMinIntegral;
														}
														else if (this.m_mappingData.m_listRois[i2].m_data[iIdx19].m_dIntegral > this.m_mappingData.m_listRois[i2].m_dMaxIntegral)
														{
															intensityPoints[x27, iYIdx19].Value = this.m_mappingData.m_listRois[i2].m_dOrgMaxIntegral;
														}
														else
														{
															intensityPoints[x27, iYIdx19].Value = this.m_mappingData.m_listRois[i2].m_data[iIdx19].m_dIntegral;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												intensityGridSeries.Title.Text = "Wavelength";
												intensityGridSeries.ValueRangePalette.MinValue = 0.0;
												intensityGridSeries.ValueRangePalette.Steps.Clear();
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_minColor, this.m_mappingData.m_listRois[i2].m_dMinWavelength));
												intensityGridSeries.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries.ValueRangePalette, this.m_mappingData.m_listRois[i2].m_maxColor, this.m_mappingData.m_listRois[i2].m_dMaxWavelength));
												for (int y28 = 0; y28 < this.m_mappingData.m_iMapSizeY; y28++)
												{
													for (int x28 = 0; x28 < this.m_mappingData.m_iMapSizeX; x28++)
													{
														int iIdx20 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y28 * this.m_mappingData.m_iMapSizeX + x28;
														int iYIdx20 = this.m_mappingData.m_iMapSizeY - y28 - 1;
														intensityPoints[x28, iYIdx20].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x28;
														intensityPoints[x28, iYIdx20].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y28;
														if (this.m_mappingData.m_listRois[i2].m_data[iIdx20].m_dWavelength < this.m_mappingData.m_listRois[i2].m_dMinWavelength)
														{
															intensityPoints[x28, iYIdx20].Value = this.m_mappingData.m_listRois[i2].m_dOrgMinWavelength;
														}
														else if (this.m_mappingData.m_listRois[i2].m_data[iIdx20].m_dWavelength > this.m_mappingData.m_listRois[i2].m_dMaxWavelength)
														{
															intensityPoints[x28, iYIdx20].Value = this.m_mappingData.m_listRois[i2].m_dOrgMaxWavelength;
														}
														else
														{
															intensityPoints[x28, iYIdx20].Value = this.m_mappingData.m_listRois[i2].m_data[iIdx20].m_dWavelength;
														}
													}
												}
												break;
											}
											intensityGridSeries.Data = intensityPoints;
											listIntensityGridSeries.Add(intensityGridSeries);
										}
										intensityGridSeries = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0];
										intensityGridSeries.ContourLineType = ContourLineTypeXY.None;
										intensityGridSeries.Optimization = IntensitySeriesOptimization.DynamicData;
										intensityGridSeries.Fill = IntensityFillStyle.FromSurfacePoints;
										intensityGridSeries.Title.Visible = false;
										intensityGridSeries.LegendBoxUnits = "";
										intensityGridSeries.LegendBoxValuesFormat = "0";
										intensityGridSeries.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
										intensityGridSeries.Clear();
										intensityGridSeries.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
										switch (this.m_mappingData.m_mapDataTarget)
										{
										case Constants.MAPDATA_TARGET.PEAK:
											intensityGridSeries.Title.Text = "Peak";
											break;
										case Constants.MAPDATA_TARGET.FWHM:
											intensityGridSeries.Title.Text = "FWHM";
											break;
										case Constants.MAPDATA_TARGET.INTEGRAL:
											intensityGridSeries.Title.Text = "Integration";
											break;
										case Constants.MAPDATA_TARGET.WAVELENGTH:
											intensityGridSeries.Title.Text = "Wavelength";
											break;
										}
										intensityPoints = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
										for (int y29 = 0; y29 < this.m_mappingData.m_iMapSizeY; y29++)
										{
											for (int x29 = 0; x29 < this.m_mappingData.m_iMapSizeX; x29++)
											{
												intensityPoints[x29, y29].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x29;
												intensityPoints[x29, y29].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y29;
												double dMax5 = double.MinValue;
												int iRoiIdx5 = 0;
												for (int i3 = 0; i3 < listIntensityGridSeries.Count; i3++)
												{
													if (dMax5 <= listIntensityGridSeries[i3].Data[x29, y29].Value)
													{
														dMax5 = listIntensityGridSeries[i3].Data[x29, y29].Value;
														iRoiIdx5 = i3;
													}
												}
												intensityPoints[x29, y29].Value = dMax5;
												Color pixelColor = default(Color);
												listIntensityGridSeries[iRoiIdx5].ValueRangePalette.GetColorByValue(dMax5, out pixelColor);
												intensityPoints[x29, y29].Color = pixelColor;
											}
										}
										listIntensityGridSeries.Clear();
									}
									intensityGridSeries.Data = intensityPoints;
									this.chart_mapMergedImage.ViewXY.ZoomToFit();
									int iWidth2 = this.chart_mapMergedImage.Width - this.chart_mapMergedImage.ViewXY.Margins.Left - this.chart_mapMergedImage.ViewXY.Margins.Right;
									int iHeight2 = this.chart_mapMergedImage.Height - this.chart_mapMergedImage.ViewXY.Margins.Top - this.chart_mapMergedImage.ViewXY.Margins.Bottom;
									float num4 = (float)iWidth2 / (float)iHeight2;
									float fImgAspect2 = (float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY;
									if (num4 > fImgAspect2)
									{
										double dDispWidth2 = (double)iHeight2 * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
										double dG3 = dRangeX * (double)iWidth2 / dDispWidth2;
										this.chart_mapMergedImage.ViewXY.XAxes[0].SetRange(-dG3 / 2.0, dG3 / 2.0);
										this.chart_mapMergedImage.ViewXY.YAxes[0].SetRange(-dRangeY / 2.0, dRangeY / 2.0);
									}
									else
									{
										double dDispHeight2 = (double)iWidth2 * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
										double dG4 = dRangeY * (double)iHeight2 / dDispHeight2;
										this.chart_mapMergedImage.ViewXY.XAxes[0].SetRange(-dRangeX / 2.0, dRangeX / 2.0);
										this.chart_mapMergedImage.ViewXY.YAxes[0].SetRange(-dG4 / 2.0, dG4 / 2.0);
									}
									this.chart_mapMergedImage.ViewXY.LegendBoxes[0].AutoSize = false;
									this.chart_mapMergedImage.ViewXY.LegendBoxes[0].Height = 240;
									this.chart_mapMergedImage.ViewXY.LegendBoxes[0].Width = 60;
									this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Clear();
									this.chart_mapMergedImage.View3D.SurfaceMeshSeries3D.Clear();
									iHeight2 = (int)this.chart_mapMergedImage.View3D.Dimensions.Z;
									iWidth2 = (int)this.chart_mapMergedImage.View3D.Dimensions.X;
									if (num4 > fImgAspect2)
									{
										double dDispWidth3 = (double)iHeight2 * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
										double dG5 = dRangeX * (double)iWidth2 / dDispWidth3;
										this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dG5 / 2.0, dG5 / 2.0);
										this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dRangeY / 2.0, dRangeY / 2.0);
									}
									else
									{
										double dDispHeight3 = (double)iWidth2 * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
										double dG6 = dRangeY * (double)iHeight2 / dDispHeight3;
										this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dRangeX / 2.0, dRangeX / 2.0);
										this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dG6 / 2.0, dG6 / 2.0);
									}
									double dMinY = double.MaxValue;
									double dMaxY = double.MinValue;
									if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
									{
										SurfaceGridSeries3D surfaceGridSeries3D = new SurfaceGridSeries3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
										surfaceGridSeries3D.Fill = SurfaceFillStyle.PalettedByY;
										surfaceGridSeries3D.WireframeType = SurfaceWireframeType3D.None;
										surfaceGridSeries3D.DrawWireframeThrough = false;
										surfaceGridSeries3D.SuppressLighting = true;
										surfaceGridSeries3D.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
										surfaceGridSeries3D.SetRangesXZ(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
										surfaceGridSeries3D.ContourLineType = ContourLineType3D.None;
										surfaceGridSeries3D.ColorSaturation = 100.0;
										switch (this.m_mappingData.m_arithmeticParam.m_operator)
										{
										case Constants.OPERATOR.ADD:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Addition";
											surfaceGridSeries3D.Title.Text = "Addition";
											break;
										case Constants.OPERATOR.SUB:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Subtraction";
											surfaceGridSeries3D.Title.Text = "Subtraction";
											break;
										case Constants.OPERATOR.MULTIPLY:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Multiplication";
											surfaceGridSeries3D.Title.Text = "Multiplication";
											break;
										case Constants.OPERATOR.DIVIDE:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Division";
											surfaceGridSeries3D.Title.Text = "Division";
											break;
										}
										this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dArithmeticMinValue2, dArithmeticMaxValue2);
										surfaceGridSeries3D.ContourPalette.Steps.Clear();
										surfaceGridSeries3D.ContourPalette.MinValue = dArithmeticMinValue2;
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue2));
										surfaceGridSeries3D.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue2));
										for (int y30 = 0; y30 < this.m_mappingData.m_iMapSizeY; y30++)
										{
											for (int x30 = 0; x30 < this.m_mappingData.m_iMapSizeX; x30++)
											{
												int iYIdx21 = this.m_mappingData.m_iMapSizeY - y30 - 1;
												surfaceGridSeries3D.Data[x30, iYIdx21].Y = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].Data[x30, iYIdx21].Value;
											}
										}
										surfaceGridSeries3D.InvalidateData();
										this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D);
										surfaceGridSeries3D.MouseTraceCellChanged += this.map_surfaceGridSeries3D_MouseTraceCellChanged;
										surfaceGridSeries3D.TraceMouseCell = false;
										surfaceGridSeries3D.MouseInteraction = true;
									}
									else
									{
										switch (this.m_mappingData.m_mapDataTarget)
										{
										case Constants.MAPDATA_TARGET.PEAK:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Peak";
											for (int i4 = 0; i4 < this.m_mappingData.m_listRois.Count; i4++)
											{
												if (this.m_mappingData.m_listRois[i4].m_dMinPeak < dMinY)
												{
													dMinY = this.m_mappingData.m_listRois[i4].m_dOrgMinPeak;
												}
												if (this.m_mappingData.m_listRois[i4].m_dMaxPeak > dMaxY)
												{
													dMaxY = this.m_mappingData.m_listRois[i4].m_dOrgMaxPeak;
												}
											}
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY, dMaxY);
											break;
										case Constants.MAPDATA_TARGET.FWHM:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "FWHM";
											for (int i5 = 0; i5 < this.m_mappingData.m_listRois.Count; i5++)
											{
												if (this.m_mappingData.m_listRois[i5].m_dMinFwhm < dMinY)
												{
													dMinY = this.m_mappingData.m_listRois[i5].m_dOrgMinFwhm;
												}
												if (this.m_mappingData.m_listRois[i5].m_dMaxFwhm > dMaxY)
												{
													dMaxY = this.m_mappingData.m_listRois[i5].m_dOrgMaxFwhm;
												}
											}
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY, dMaxY);
											break;
										case Constants.MAPDATA_TARGET.INTEGRAL:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Integration";
											for (int i6 = 0; i6 < this.m_mappingData.m_listRois.Count; i6++)
											{
												if (this.m_mappingData.m_listRois[i6].m_dMinIntegral < dMinY)
												{
													dMinY = this.m_mappingData.m_listRois[i6].m_dOrgMinIntegral;
												}
												if (this.m_mappingData.m_listRois[i6].m_dMaxIntegral > dMaxY)
												{
													dMaxY = this.m_mappingData.m_listRois[i6].m_dOrgMaxIntegral;
												}
											}
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY, dMaxY);
											break;
										case Constants.MAPDATA_TARGET.WAVELENGTH:
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Integration";
											for (int i7 = 0; i7 < this.m_mappingData.m_listRois.Count; i7++)
											{
												if (this.m_mappingData.m_listRois[i7].m_dMinWavelength < dMinY)
												{
													dMinY = this.m_mappingData.m_listRois[i7].m_dOrgMinWavelength;
												}
												if (this.m_mappingData.m_listRois[i7].m_dMaxWavelength > dMaxY)
												{
													dMaxY = this.m_mappingData.m_listRois[i7].m_dOrgMaxWavelength;
												}
											}
											this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY, dMaxY);
											break;
										}
										for (int i8 = 0; i8 < this.m_mappingData.m_listRois.Count; i8++)
										{
											SurfaceGridSeries3D surfaceGridSeries3D2 = new SurfaceGridSeries3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
											surfaceGridSeries3D2.Fill = SurfaceFillStyle.PalettedByY;
											surfaceGridSeries3D2.WireframeType = SurfaceWireframeType3D.None;
											surfaceGridSeries3D2.DrawWireframeThrough = false;
											surfaceGridSeries3D2.SuppressLighting = true;
											surfaceGridSeries3D2.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
											surfaceGridSeries3D2.SetRangesXZ(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
											surfaceGridSeries3D2.ContourLineType = ContourLineType3D.None;
											surfaceGridSeries3D2.ColorSaturation = 100.0;
											switch (this.m_mappingData.m_mapDataTarget)
											{
											case Constants.MAPDATA_TARGET.PEAK:
												surfaceGridSeries3D2.Title.Text = "Peak";
												surfaceGridSeries3D2.ContourPalette.Steps.Clear();
												surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_minColor, this.m_mappingData.m_listRois[i8].m_dMinPeak));
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_maxColor, this.m_mappingData.m_listRois[i8].m_dMaxPeak));
												for (int y31 = 0; y31 < this.m_mappingData.m_iMapSizeY; y31++)
												{
													for (int x31 = 0; x31 < this.m_mappingData.m_iMapSizeX; x31++)
													{
														int iIdx21 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y31 * this.m_mappingData.m_iMapSizeX + x31;
														int iYIdx22 = this.m_mappingData.m_iMapSizeY - y31 - 1;
														if (this.m_mappingData.m_listRois[i8].m_data[iIdx21].m_dPeak < this.m_mappingData.m_listRois[i8].m_dMinPeak)
														{
															surfaceGridSeries3D2.Data[x31, iYIdx22].Y = this.m_mappingData.m_listRois[i8].m_dOrgMinPeak;
														}
														else if (this.m_mappingData.m_listRois[i8].m_data[iIdx21].m_dPeak > this.m_mappingData.m_listRois[i8].m_dMaxPeak)
														{
															surfaceGridSeries3D2.Data[x31, iYIdx22].Y = this.m_mappingData.m_listRois[i8].m_dOrgMaxPeak;
														}
														else
														{
															surfaceGridSeries3D2.Data[x31, iYIdx22].Y = this.m_mappingData.m_listRois[i8].m_data[iIdx21].m_dPeak;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.FWHM:
												surfaceGridSeries3D2.Title.Text = "FWHM";
												surfaceGridSeries3D2.ContourPalette.Steps.Clear();
												surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_minColor, this.m_mappingData.m_listRois[i8].m_dMinFwhm));
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_maxColor, this.m_mappingData.m_listRois[i8].m_dMaxFwhm));
												for (int y32 = 0; y32 < this.m_mappingData.m_iMapSizeY; y32++)
												{
													for (int x32 = 0; x32 < this.m_mappingData.m_iMapSizeX; x32++)
													{
														int iIdx22 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y32 * this.m_mappingData.m_iMapSizeX + x32;
														int iYIdx23 = this.m_mappingData.m_iMapSizeY - y32 - 1;
														if (this.m_mappingData.m_listRois[i8].m_data[iIdx22].m_dFwhm < this.m_mappingData.m_listRois[i8].m_dMinFwhm)
														{
															surfaceGridSeries3D2.Data[x32, iYIdx23].Y = this.m_mappingData.m_listRois[i8].m_dOrgMinFwhm;
														}
														else if (this.m_mappingData.m_listRois[i8].m_data[iIdx22].m_dFwhm > this.m_mappingData.m_listRois[i8].m_dMaxFwhm)
														{
															surfaceGridSeries3D2.Data[x32, iYIdx23].Y = this.m_mappingData.m_listRois[i8].m_dOrgMaxFwhm;
														}
														else
														{
															surfaceGridSeries3D2.Data[x32, iYIdx23].Y = this.m_mappingData.m_listRois[i8].m_data[iIdx22].m_dFwhm;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.INTEGRAL:
												surfaceGridSeries3D2.Title.Text = "Integration";
												surfaceGridSeries3D2.ContourPalette.Steps.Clear();
												surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_minColor, this.m_mappingData.m_listRois[i8].m_dMinIntegral));
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_maxColor, this.m_mappingData.m_listRois[i8].m_dMaxIntegral));
												for (int y33 = 0; y33 < this.m_mappingData.m_iMapSizeY; y33++)
												{
													for (int x33 = 0; x33 < this.m_mappingData.m_iMapSizeX; x33++)
													{
														int iIdx23 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y33 * this.m_mappingData.m_iMapSizeX + x33;
														int iYIdx24 = this.m_mappingData.m_iMapSizeY - y33 - 1;
														if (this.m_mappingData.m_listRois[i8].m_data[iIdx23].m_dIntegral < this.m_mappingData.m_listRois[i8].m_dMinIntegral)
														{
															surfaceGridSeries3D2.Data[x33, iYIdx24].Y = this.m_mappingData.m_listRois[i8].m_dOrgMinIntegral;
														}
														else if (this.m_mappingData.m_listRois[i8].m_data[iIdx23].m_dIntegral > this.m_mappingData.m_listRois[i8].m_dMaxIntegral)
														{
															surfaceGridSeries3D2.Data[x33, iYIdx24].Y = this.m_mappingData.m_listRois[i8].m_dOrgMaxIntegral;
														}
														else
														{
															surfaceGridSeries3D2.Data[x33, iYIdx24].Y = this.m_mappingData.m_listRois[i8].m_data[iIdx23].m_dIntegral;
														}
													}
												}
												break;
											case Constants.MAPDATA_TARGET.WAVELENGTH:
												surfaceGridSeries3D2.Title.Text = "Wavelength";
												surfaceGridSeries3D2.ContourPalette.Steps.Clear();
												surfaceGridSeries3D2.ContourPalette.MinValue = 0.0;
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_minColor, this.m_mappingData.m_listRois[i8].m_dMinWavelength));
												surfaceGridSeries3D2.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D2.ContourPalette, this.m_mappingData.m_listRois[i8].m_maxColor, this.m_mappingData.m_listRois[i8].m_dMaxWavelength));
												for (int y34 = 0; y34 < this.m_mappingData.m_iMapSizeY; y34++)
												{
													for (int x34 = 0; x34 < this.m_mappingData.m_iMapSizeX; x34++)
													{
														int iIdx24 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + y34 * this.m_mappingData.m_iMapSizeX + x34;
														int iYIdx25 = this.m_mappingData.m_iMapSizeY - y34 - 1;
														if (this.m_mappingData.m_listRois[i8].m_data[iIdx24].m_dWavelength < this.m_mappingData.m_listRois[i8].m_dMinWavelength)
														{
															surfaceGridSeries3D2.Data[x34, iYIdx25].Y = this.m_mappingData.m_listRois[i8].m_dOrgMinWavelength;
														}
														else if (this.m_mappingData.m_listRois[i8].m_data[iIdx24].m_dWavelength > this.m_mappingData.m_listRois[i8].m_dMaxWavelength)
														{
															surfaceGridSeries3D2.Data[x34, iYIdx25].Y = this.m_mappingData.m_listRois[i8].m_dOrgMaxWavelength;
														}
														else
														{
															surfaceGridSeries3D2.Data[x34, iYIdx25].Y = this.m_mappingData.m_listRois[i8].m_data[iIdx24].m_dWavelength;
														}
													}
												}
												break;
											}
											surfaceGridSeries3D2.InvalidateData();
											this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D2);
											surfaceGridSeries3D2.MouseTraceCellChanged += this.map_surfaceGridSeries3D_MouseTraceCellChanged;
											surfaceGridSeries3D2.TraceMouseCell = false;
											surfaceGridSeries3D2.MouseInteraction = true;
										}
									}
									this.chart_mapMergedImage.View3D.LegendBox.AutoSize = false;
									this.chart_mapMergedImage.View3D.LegendBox.Height = 240;
									this.chart_mapMergedImage.View3D.LegendBox.Width = 65;
									this.chart_mapMergedImage.View3D.LegendBox.ShowIcons = false;
									this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
									this.chart_mapMergedImage.View3D.Rectangles.Clear();
									Rectangle3D _planeX = new Rectangle3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									_planeX.Center.SetValues(0.0, (this.chart_mapMergedImage.View3D.YAxisPrimary3D.Minimum + this.chart_mapMergedImage.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
									_planeX.Size.Height = (double)this.chart_mapMergedImage.View3D.Dimensions.Z;
									_planeX.Size.Width = (double)this.chart_mapMergedImage.View3D.Dimensions.Y;
									_planeX.Fill.UseImage = false;
									_planeX.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_mapMergedCrosshairColor);
									_planeX.Rotation.SetValues(0.0, 0.0, -90.0);
									_planeX.MouseInteraction = false;
									_planeX.Center.X = this.m_selectedIntensityPoint.X;
									this.chart_mapMergedImage.View3D.Rectangles.Add(_planeX);
									Rectangle3D _planeZ = new Rectangle3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									_planeZ.Center.SetValues(0.0, (this.chart_mapMergedImage.View3D.YAxisPrimary3D.Minimum + this.chart_mapMergedImage.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
									_planeZ.Size.Height = (double)this.chart_mapMergedImage.View3D.Dimensions.Y;
									_planeZ.Size.Width = (double)this.chart_mapMergedImage.View3D.Dimensions.Z;
									_planeZ.Fill.UseImage = false;
									_planeZ.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_mapMergedCrosshairColor);
									_planeZ.Rotation.SetValues(-90.0, 0.0, 0.0);
									_planeZ.MouseInteraction = false;
									_planeZ.Center.Z = this.m_selectedIntensityPoint.Y;
									this.chart_mapMergedImage.View3D.Rectangles.Add(_planeZ);
									this.lb_selectedPixel.Text = string.Concat(new string[]
									{
										"X(",
										this.m_iSelectedPosX.ToString(),
										"), Y(",
										this.m_iSelectedPosY.ToString(),
										")"
									});
								}
							}
						}
					}
					else
					{
						MainForm.MAP_IMAGE_UPDATE_TYPE mapImageUpdateType = this.m_mapImageUpdateType;
						if (mapImageUpdateType != MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE)
						{
							if (mapImageUpdateType == MainForm.MAP_IMAGE_UPDATE_TYPE.CROSSHAIR)
							{
								FreeformPointLineSeries freeformPointLineSeries2 = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[0];
								FreeformPointLineSeries horizontal2 = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[1];
								freeformPointLineSeries2.Points[0].X = this.m_selectedIntensityPoint.X;
								freeformPointLineSeries2.Points[1].X = this.m_selectedIntensityPoint.X;
								freeformPointLineSeries2.Points[0].Y = -99999999.0;
								freeformPointLineSeries2.Points[1].Y = 99999999.0;
								freeformPointLineSeries2.Visible = this.m_bIsMapCrosshairVisible;
								horizontal2.Points[0].X = -99999999.0;
								horizontal2.Points[1].X = 99999999.0;
								horizontal2.Points[0].Y = this.m_selectedIntensityPoint.Y;
								horizontal2.Points[1].Y = this.m_selectedIntensityPoint.Y;
								horizontal2.Visible = this.m_bIsMapCrosshairVisible;
								Rectangle3D planeX2 = this.chart_mapMergedImage.View3D.Rectangles[0];
								Rectangle3D rectangle3D2 = this.chart_mapMergedImage.View3D.Rectangles[1];
								planeX2.Center.X = this.m_selectedIntensityPoint.X;
								rectangle3D2.Center.Z = this.m_selectedIntensityPoint.Y;
								planeX2.Visible = this.m_bIsMapCrosshairVisible;
								rectangle3D2.Visible = this.m_bIsMapCrosshairVisible;
								this.lb_selectedPixel.Text = string.Concat(new string[]
								{
									"X(",
									this.m_iSelectedPosX.ToString(),
									"), Y(",
									this.m_iSelectedPosY.ToString(),
									")"
								});
							}
						}
						else
						{
							List<IntensityGridSeries> listIntensityGridSeries2 = new List<IntensityGridSeries>();
							double dArithmeticMinValue3 = double.MaxValue;
							double dArithmeticMaxValue3 = double.MinValue;
							IntensityGridSeries intensityGridSeries2;
							IntensityPoint[,] intensityPoints2;
							if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
							{
								intensityGridSeries2 = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0];
								intensityGridSeries2.ContourLineType = ContourLineTypeXY.None;
								intensityGridSeries2.Optimization = IntensitySeriesOptimization.DynamicData;
								intensityGridSeries2.Fill = IntensityFillStyle.Paletted;
								intensityGridSeries2.Title.Visible = false;
								intensityGridSeries2.LegendBoxUnits = "";
								intensityGridSeries2.LegendBoxValuesFormat = "0";
								intensityGridSeries2.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
								intensityGridSeries2.Clear();
								intensityGridSeries2.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
								intensityPoints2 = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
								switch (this.m_mappingData.m_arithmeticParam.m_operator)
								{
								case Constants.OPERATOR.ADD:
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries2.Title.Text = "Peak";
										for (int y35 = 0; y35 < this.m_mappingData.m_iMapSizeY; y35++)
										{
											for (int x35 = 0; x35 < this.m_mappingData.m_iMapSizeX; x35++)
											{
												int iIdx25 = y35 * this.m_mappingData.m_iMapSizeX + x35;
												int iYIdx26 = this.m_mappingData.m_iMapSizeY - y35 - 1;
												intensityPoints2[x35, iYIdx26].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x35;
												intensityPoints2[x35, iYIdx26].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y35;
												intensityPoints2[x35, iYIdx26].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx25].m_dPeak + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx25].m_dPeak;
												if (intensityPoints2[x35, iYIdx26].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x35, iYIdx26].Value;
												}
												if (intensityPoints2[x35, iYIdx26].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x35, iYIdx26].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries2.Title.Text = "FWHM";
										for (int y36 = 0; y36 < this.m_mappingData.m_iMapSizeY; y36++)
										{
											for (int x36 = 0; x36 < this.m_mappingData.m_iMapSizeX; x36++)
											{
												int iIdx26 = y36 * this.m_mappingData.m_iMapSizeX + x36;
												int iYIdx27 = this.m_mappingData.m_iMapSizeY - y36 - 1;
												intensityPoints2[x36, iYIdx27].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x36;
												intensityPoints2[x36, iYIdx27].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y36;
												intensityPoints2[x36, iYIdx27].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx26].m_dFwhm + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx26].m_dFwhm;
												if (intensityPoints2[x36, iYIdx27].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x36, iYIdx27].Value;
												}
												if (intensityPoints2[x36, iYIdx27].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x36, iYIdx27].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries2.Title.Text = "Integration";
										for (int y37 = 0; y37 < this.m_mappingData.m_iMapSizeY; y37++)
										{
											for (int x37 = 0; x37 < this.m_mappingData.m_iMapSizeX; x37++)
											{
												int iIdx27 = y37 * this.m_mappingData.m_iMapSizeX + x37;
												int iYIdx28 = this.m_mappingData.m_iMapSizeY - y37 - 1;
												intensityPoints2[x37, iYIdx28].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x37;
												intensityPoints2[x37, iYIdx28].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y37;
												intensityPoints2[x37, iYIdx28].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx27].m_dIntegral + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx27].m_dIntegral;
												if (intensityPoints2[x37, iYIdx28].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x37, iYIdx28].Value;
												}
												if (intensityPoints2[x37, iYIdx28].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x37, iYIdx28].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries2.Title.Text = "Wavelength";
										for (int y38 = 0; y38 < this.m_mappingData.m_iMapSizeY; y38++)
										{
											for (int x38 = 0; x38 < this.m_mappingData.m_iMapSizeX; x38++)
											{
												int iIdx28 = y38 * this.m_mappingData.m_iMapSizeX + x38;
												int iYIdx29 = this.m_mappingData.m_iMapSizeY - y38 - 1;
												intensityPoints2[x38, iYIdx29].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x38;
												intensityPoints2[x38, iYIdx29].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y38;
												intensityPoints2[x38, iYIdx29].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx28].m_dWavelength + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx28].m_dWavelength;
												if (intensityPoints2[x38, iYIdx29].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x38, iYIdx29].Value;
												}
												if (intensityPoints2[x38, iYIdx29].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x38, iYIdx29].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									}
									break;
								case Constants.OPERATOR.SUB:
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries2.Title.Text = "Peak";
										for (int y39 = 0; y39 < this.m_mappingData.m_iMapSizeY; y39++)
										{
											for (int x39 = 0; x39 < this.m_mappingData.m_iMapSizeX; x39++)
											{
												int iIdx29 = y39 * this.m_mappingData.m_iMapSizeX + x39;
												int iYIdx30 = this.m_mappingData.m_iMapSizeY - y39 - 1;
												intensityPoints2[x39, iYIdx30].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x39;
												intensityPoints2[x39, iYIdx30].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y39;
												intensityPoints2[x39, iYIdx30].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx29].m_dPeak - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx29].m_dPeak;
												if (intensityPoints2[x39, iYIdx30].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x39, iYIdx30].Value;
												}
												if (intensityPoints2[x39, iYIdx30].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x39, iYIdx30].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries2.Title.Text = "FWHM";
										for (int y40 = 0; y40 < this.m_mappingData.m_iMapSizeY; y40++)
										{
											for (int x40 = 0; x40 < this.m_mappingData.m_iMapSizeX; x40++)
											{
												int iIdx30 = y40 * this.m_mappingData.m_iMapSizeX + x40;
												int iYIdx31 = this.m_mappingData.m_iMapSizeY - y40 - 1;
												intensityPoints2[x40, iYIdx31].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x40;
												intensityPoints2[x40, iYIdx31].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y40;
												intensityPoints2[x40, iYIdx31].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx30].m_dFwhm - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx30].m_dFwhm;
												if (intensityPoints2[x40, iYIdx31].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x40, iYIdx31].Value;
												}
												if (intensityPoints2[x40, iYIdx31].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x40, iYIdx31].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries2.Title.Text = "Integration";
										for (int y41 = 0; y41 < this.m_mappingData.m_iMapSizeY; y41++)
										{
											for (int x41 = 0; x41 < this.m_mappingData.m_iMapSizeX; x41++)
											{
												int iIdx31 = y41 * this.m_mappingData.m_iMapSizeX + x41;
												int iYIdx32 = this.m_mappingData.m_iMapSizeY - y41 - 1;
												intensityPoints2[x41, iYIdx32].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x41;
												intensityPoints2[x41, iYIdx32].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y41;
												intensityPoints2[x41, iYIdx32].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx31].m_dIntegral - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx31].m_dIntegral;
												if (intensityPoints2[x41, iYIdx32].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x41, iYIdx32].Value;
												}
												if (intensityPoints2[x41, iYIdx32].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x41, iYIdx32].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries2.Title.Text = "Wavelength";
										for (int y42 = 0; y42 < this.m_mappingData.m_iMapSizeY; y42++)
										{
											for (int x42 = 0; x42 < this.m_mappingData.m_iMapSizeX; x42++)
											{
												int iIdx32 = y42 * this.m_mappingData.m_iMapSizeX + x42;
												int iYIdx33 = this.m_mappingData.m_iMapSizeY - y42 - 1;
												intensityPoints2[x42, iYIdx33].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x42;
												intensityPoints2[x42, iYIdx33].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y42;
												intensityPoints2[x42, iYIdx33].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx32].m_dWavelength - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx32].m_dWavelength;
												if (intensityPoints2[x42, iYIdx33].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x42, iYIdx33].Value;
												}
												if (intensityPoints2[x42, iYIdx33].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x42, iYIdx33].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									}
									break;
								case Constants.OPERATOR.MULTIPLY:
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries2.Title.Text = "Peak";
										for (int y43 = 0; y43 < this.m_mappingData.m_iMapSizeY; y43++)
										{
											for (int x43 = 0; x43 < this.m_mappingData.m_iMapSizeX; x43++)
											{
												int iIdx33 = y43 * this.m_mappingData.m_iMapSizeX + x43;
												int iYIdx34 = this.m_mappingData.m_iMapSizeY - y43 - 1;
												intensityPoints2[x43, iYIdx34].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x43;
												intensityPoints2[x43, iYIdx34].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y43;
												intensityPoints2[x43, iYIdx34].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx33].m_dPeak * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx33].m_dPeak;
												if (intensityPoints2[x43, iYIdx34].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x43, iYIdx34].Value;
												}
												if (intensityPoints2[x43, iYIdx34].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x43, iYIdx34].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries2.Title.Text = "FWHM";
										for (int y44 = 0; y44 < this.m_mappingData.m_iMapSizeY; y44++)
										{
											for (int x44 = 0; x44 < this.m_mappingData.m_iMapSizeX; x44++)
											{
												int iIdx34 = y44 * this.m_mappingData.m_iMapSizeX + x44;
												int iYIdx35 = this.m_mappingData.m_iMapSizeY - y44 - 1;
												intensityPoints2[x44, iYIdx35].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x44;
												intensityPoints2[x44, iYIdx35].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y44;
												intensityPoints2[x44, iYIdx35].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx34].m_dFwhm * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx34].m_dFwhm;
												if (intensityPoints2[x44, iYIdx35].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x44, iYIdx35].Value;
												}
												if (intensityPoints2[x44, iYIdx35].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x44, iYIdx35].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries2.Title.Text = "Integration";
										for (int y45 = 0; y45 < this.m_mappingData.m_iMapSizeY; y45++)
										{
											for (int x45 = 0; x45 < this.m_mappingData.m_iMapSizeX; x45++)
											{
												int iIdx35 = y45 * this.m_mappingData.m_iMapSizeX + x45;
												int iYIdx36 = this.m_mappingData.m_iMapSizeY - y45 - 1;
												intensityPoints2[x45, iYIdx36].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x45;
												intensityPoints2[x45, iYIdx36].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y45;
												intensityPoints2[x45, iYIdx36].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx35].m_dIntegral * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx35].m_dIntegral;
												if (intensityPoints2[x45, iYIdx36].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x45, iYIdx36].Value;
												}
												if (intensityPoints2[x45, iYIdx36].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x45, iYIdx36].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries2.Title.Text = "Wavelength";
										for (int y46 = 0; y46 < this.m_mappingData.m_iMapSizeY; y46++)
										{
											for (int x46 = 0; x46 < this.m_mappingData.m_iMapSizeX; x46++)
											{
												int iIdx36 = y46 * this.m_mappingData.m_iMapSizeX + x46;
												int iYIdx37 = this.m_mappingData.m_iMapSizeY - y46 - 1;
												intensityPoints2[x46, iYIdx37].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x46;
												intensityPoints2[x46, iYIdx37].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y46;
												intensityPoints2[x46, iYIdx37].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx36].m_dWavelength * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx36].m_dWavelength;
												if (intensityPoints2[x46, iYIdx37].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x46, iYIdx37].Value;
												}
												if (intensityPoints2[x46, iYIdx37].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x46, iYIdx37].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									}
									break;
								case Constants.OPERATOR.DIVIDE:
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries2.Title.Text = "Peak";
										for (int y47 = 0; y47 < this.m_mappingData.m_iMapSizeY; y47++)
										{
											for (int x47 = 0; x47 < this.m_mappingData.m_iMapSizeX; x47++)
											{
												int iIdx37 = y47 * this.m_mappingData.m_iMapSizeX + x47;
												int iYIdx38 = this.m_mappingData.m_iMapSizeY - y47 - 1;
												intensityPoints2[x47, iYIdx38].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x47;
												intensityPoints2[x47, iYIdx38].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y47;
												intensityPoints2[x47, iYIdx38].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx37].m_dPeak / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx37].m_dPeak;
												if (intensityPoints2[x47, iYIdx38].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x47, iYIdx38].Value;
												}
												if (intensityPoints2[x47, iYIdx38].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x47, iYIdx38].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries2.Title.Text = "FWHM";
										for (int y48 = 0; y48 < this.m_mappingData.m_iMapSizeY; y48++)
										{
											for (int x48 = 0; x48 < this.m_mappingData.m_iMapSizeX; x48++)
											{
												int iIdx38 = y48 * this.m_mappingData.m_iMapSizeX + x48;
												int iYIdx39 = this.m_mappingData.m_iMapSizeY - y48 - 1;
												intensityPoints2[x48, iYIdx39].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x48;
												intensityPoints2[x48, iYIdx39].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y48;
												intensityPoints2[x48, iYIdx39].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx38].m_dFwhm / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx38].m_dFwhm;
												if (intensityPoints2[x48, iYIdx39].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x48, iYIdx39].Value;
												}
												if (intensityPoints2[x48, iYIdx39].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x48, iYIdx39].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries2.Title.Text = "Integration";
										for (int y49 = 0; y49 < this.m_mappingData.m_iMapSizeY; y49++)
										{
											for (int x49 = 0; x49 < this.m_mappingData.m_iMapSizeX; x49++)
											{
												int iIdx39 = y49 * this.m_mappingData.m_iMapSizeX + x49;
												int iYIdx40 = this.m_mappingData.m_iMapSizeY - y49 - 1;
												intensityPoints2[x49, iYIdx40].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x49;
												intensityPoints2[x49, iYIdx40].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y49;
												intensityPoints2[x49, iYIdx40].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx39].m_dIntegral / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx39].m_dIntegral;
												if (intensityPoints2[x49, iYIdx40].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x49, iYIdx40].Value;
												}
												if (intensityPoints2[x49, iYIdx40].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x49, iYIdx40].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries2.Title.Text = "Wavelength";
										for (int y50 = 0; y50 < this.m_mappingData.m_iMapSizeY; y50++)
										{
											for (int x50 = 0; x50 < this.m_mappingData.m_iMapSizeX; x50++)
											{
												int iIdx40 = y50 * this.m_mappingData.m_iMapSizeX + x50;
												int iYIdx41 = this.m_mappingData.m_iMapSizeY - y50 - 1;
												intensityPoints2[x50, iYIdx41].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x50;
												intensityPoints2[x50, iYIdx41].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y50;
												intensityPoints2[x50, iYIdx41].Value = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx40].m_dWavelength / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx40].m_dWavelength;
												if (intensityPoints2[x50, iYIdx41].Value < dArithmeticMinValue3)
												{
													dArithmeticMinValue3 = intensityPoints2[x50, iYIdx41].Value;
												}
												if (intensityPoints2[x50, iYIdx41].Value > dArithmeticMaxValue3)
												{
													dArithmeticMaxValue3 = intensityPoints2[x50, iYIdx41].Value;
												}
											}
										}
										intensityGridSeries2.ValueRangePalette.MinValue = dArithmeticMinValue3;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
										break;
									}
									break;
								}
							}
							else
							{
								for (int i9 = 0; i9 < this.m_mappingData.m_listRois.Count; i9++)
								{
									intensityGridSeries2 = new IntensityGridSeries(this.chart_mapMergedImage.ViewXY, this.chart_mapMergedImage.ViewXY.XAxes[0], this.chart_mapMergedImage.ViewXY.YAxes[0]);
									intensityGridSeries2.ContourLineType = ContourLineTypeXY.None;
									intensityGridSeries2.Optimization = IntensitySeriesOptimization.DynamicData;
									intensityGridSeries2.Fill = IntensityFillStyle.Paletted;
									intensityGridSeries2.Title.Visible = false;
									intensityGridSeries2.LegendBoxUnits = "";
									intensityGridSeries2.LegendBoxValuesFormat = "0";
									intensityGridSeries2.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
									intensityGridSeries2.Clear();
									intensityGridSeries2.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
									intensityPoints2 = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										intensityGridSeries2.Title.Text = "Peak";
										intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_minColor, this.m_mappingData.m_listRois[i9].m_dMinPeak));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_maxColor, this.m_mappingData.m_listRois[i9].m_dMaxPeak));
										for (int y51 = 0; y51 < this.m_mappingData.m_iMapSizeY; y51++)
										{
											for (int x51 = 0; x51 < this.m_mappingData.m_iMapSizeX; x51++)
											{
												int iIdx41 = y51 * this.m_mappingData.m_iMapSizeX + x51;
												int iYIdx42 = this.m_mappingData.m_iMapSizeY - y51 - 1;
												intensityPoints2[x51, iYIdx42].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x51;
												intensityPoints2[x51, iYIdx42].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y51;
												if (this.m_mappingData.m_listRois[i9].m_data[iIdx41].m_dPeak < this.m_mappingData.m_listRois[i9].m_dMinPeak)
												{
													intensityPoints2[x51, iYIdx42].Value = this.m_mappingData.m_listRois[i9].m_dOrgMinPeak;
												}
												else if (this.m_mappingData.m_listRois[i9].m_data[iIdx41].m_dPeak > this.m_mappingData.m_listRois[i9].m_dMaxPeak)
												{
													intensityPoints2[x51, iYIdx42].Value = this.m_mappingData.m_listRois[i9].m_dOrgMaxPeak;
												}
												else
												{
													intensityPoints2[x51, iYIdx42].Value = this.m_mappingData.m_listRois[i9].m_data[iIdx41].m_dPeak;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										intensityGridSeries2.Title.Text = "FWHM";
										intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_minColor, this.m_mappingData.m_listRois[i9].m_dMinFwhm));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_maxColor, this.m_mappingData.m_listRois[i9].m_dMaxFwhm));
										for (int y52 = 0; y52 < this.m_mappingData.m_iMapSizeY; y52++)
										{
											for (int x52 = 0; x52 < this.m_mappingData.m_iMapSizeX; x52++)
											{
												int iIdx42 = y52 * this.m_mappingData.m_iMapSizeX + x52;
												int iYIdx43 = this.m_mappingData.m_iMapSizeY - y52 - 1;
												intensityPoints2[x52, iYIdx43].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x52;
												intensityPoints2[x52, iYIdx43].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y52;
												if (this.m_mappingData.m_listRois[i9].m_data[iIdx42].m_dFwhm < this.m_mappingData.m_listRois[i9].m_dMinFwhm)
												{
													intensityPoints2[x52, iYIdx43].Value = this.m_mappingData.m_listRois[i9].m_dOrgMinFwhm;
												}
												else if (this.m_mappingData.m_listRois[i9].m_data[iIdx42].m_dFwhm > this.m_mappingData.m_listRois[i9].m_dMaxFwhm)
												{
													intensityPoints2[x52, iYIdx43].Value = this.m_mappingData.m_listRois[i9].m_dOrgMaxFwhm;
												}
												else
												{
													intensityPoints2[x52, iYIdx43].Value = this.m_mappingData.m_listRois[i9].m_data[iIdx42].m_dFwhm;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										intensityGridSeries2.Title.Text = "Integration";
										intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_minColor, this.m_mappingData.m_listRois[i9].m_dMinIntegral));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_maxColor, this.m_mappingData.m_listRois[i9].m_dMaxIntegral));
										for (int y53 = 0; y53 < this.m_mappingData.m_iMapSizeY; y53++)
										{
											for (int x53 = 0; x53 < this.m_mappingData.m_iMapSizeX; x53++)
											{
												int iIdx43 = y53 * this.m_mappingData.m_iMapSizeX + x53;
												int iYIdx44 = this.m_mappingData.m_iMapSizeY - y53 - 1;
												intensityPoints2[x53, iYIdx44].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x53;
												intensityPoints2[x53, iYIdx44].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y53;
												if (this.m_mappingData.m_listRois[i9].m_data[iIdx43].m_dIntegral < this.m_mappingData.m_listRois[i9].m_dMinIntegral)
												{
													intensityPoints2[x53, iYIdx44].Value = this.m_mappingData.m_listRois[i9].m_dOrgMinIntegral;
												}
												else if (this.m_mappingData.m_listRois[i9].m_data[iIdx43].m_dIntegral > this.m_mappingData.m_listRois[i9].m_dMaxIntegral)
												{
													intensityPoints2[x53, iYIdx44].Value = this.m_mappingData.m_listRois[i9].m_dOrgMaxIntegral;
												}
												else
												{
													intensityPoints2[x53, iYIdx44].Value = this.m_mappingData.m_listRois[i9].m_data[iIdx43].m_dIntegral;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										intensityGridSeries2.Title.Text = "Wavelength";
										intensityGridSeries2.ValueRangePalette.MinValue = 0.0;
										intensityGridSeries2.ValueRangePalette.Steps.Clear();
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_minColor, this.m_mappingData.m_listRois[i9].m_dMinWavelength));
										intensityGridSeries2.ValueRangePalette.Steps.Add(new PaletteStep(intensityGridSeries2.ValueRangePalette, this.m_mappingData.m_listRois[i9].m_maxColor, this.m_mappingData.m_listRois[i9].m_dMaxWavelength));
										for (int y54 = 0; y54 < this.m_mappingData.m_iMapSizeY; y54++)
										{
											for (int x54 = 0; x54 < this.m_mappingData.m_iMapSizeX; x54++)
											{
												int iIdx44 = y54 * this.m_mappingData.m_iMapSizeX + x54;
												int iYIdx45 = this.m_mappingData.m_iMapSizeY - y54 - 1;
												intensityPoints2[x54, iYIdx45].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x54;
												intensityPoints2[x54, iYIdx45].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y54;
												if (this.m_mappingData.m_listRois[i9].m_data[iIdx44].m_dWavelength < this.m_mappingData.m_listRois[i9].m_dMinWavelength)
												{
													intensityPoints2[x54, iYIdx45].Value = this.m_mappingData.m_listRois[i9].m_dOrgMinWavelength;
												}
												else if (this.m_mappingData.m_listRois[i9].m_data[iIdx44].m_dWavelength > this.m_mappingData.m_listRois[i9].m_dMaxWavelength)
												{
													intensityPoints2[x54, iYIdx45].Value = this.m_mappingData.m_listRois[i9].m_dOrgMaxWavelength;
												}
												else
												{
													intensityPoints2[x54, iYIdx45].Value = this.m_mappingData.m_listRois[i9].m_data[iIdx44].m_dWavelength;
												}
											}
										}
										break;
									}
									intensityGridSeries2.Data = intensityPoints2;
									listIntensityGridSeries2.Add(intensityGridSeries2);
								}
								intensityGridSeries2 = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0];
								intensityGridSeries2.ContourLineType = ContourLineTypeXY.None;
								intensityGridSeries2.Optimization = IntensitySeriesOptimization.DynamicData;
								intensityGridSeries2.Fill = IntensityFillStyle.FromSurfacePoints;
								intensityGridSeries2.Title.Visible = false;
								intensityGridSeries2.LegendBoxUnits = "";
								intensityGridSeries2.LegendBoxValuesFormat = "0";
								intensityGridSeries2.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
								intensityGridSeries2.Clear();
								intensityGridSeries2.SetRangesXY(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
								switch (this.m_mappingData.m_mapDataTarget)
								{
								case Constants.MAPDATA_TARGET.PEAK:
									intensityGridSeries2.Title.Text = "Peak";
									break;
								case Constants.MAPDATA_TARGET.FWHM:
									intensityGridSeries2.Title.Text = "FWHM";
									break;
								case Constants.MAPDATA_TARGET.INTEGRAL:
									intensityGridSeries2.Title.Text = "Integration";
									break;
								case Constants.MAPDATA_TARGET.WAVELENGTH:
									intensityGridSeries2.Title.Text = "Wavelength";
									break;
								}
								intensityPoints2 = new IntensityPoint[this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY];
								for (int y55 = 0; y55 < this.m_mappingData.m_iMapSizeY; y55++)
								{
									for (int x55 = 0; x55 < this.m_mappingData.m_iMapSizeX; x55++)
									{
										intensityPoints2[x55, y55].X = dXRangeMin + this.m_mappingData.m_dMapStepXY * (double)x55;
										intensityPoints2[x55, y55].Y = dYRangeMin + this.m_mappingData.m_dMapStepXY * (double)y55;
										double dMax6 = double.MinValue;
										int iRoiIdx6 = 0;
										for (int i10 = 0; i10 < listIntensityGridSeries2.Count; i10++)
										{
											if (dMax6 <= listIntensityGridSeries2[i10].Data[x55, y55].Value)
											{
												dMax6 = listIntensityGridSeries2[i10].Data[x55, y55].Value;
												iRoiIdx6 = i10;
											}
										}
										intensityPoints2[x55, y55].Value = dMax6;
										Color pixelColor2 = default(Color);
										listIntensityGridSeries2[iRoiIdx6].ValueRangePalette.GetColorByValue(dMax6, out pixelColor2);
										intensityPoints2[x55, y55].Color = pixelColor2;
									}
								}
								listIntensityGridSeries2.Clear();
							}
							intensityGridSeries2.Data = intensityPoints2;
							this.chart_mapMergedImage.ViewXY.ZoomToFit();
							int iWidth3 = this.chart_mapMergedImage.Width - this.chart_mapMergedImage.ViewXY.Margins.Left - this.chart_mapMergedImage.ViewXY.Margins.Right;
							int iHeight3 = this.chart_mapMergedImage.Height - this.chart_mapMergedImage.ViewXY.Margins.Top - this.chart_mapMergedImage.ViewXY.Margins.Bottom;
							float num5 = (float)iWidth3 / (float)iHeight3;
							float fImgAspect3 = (float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY;
							if (num5 > fImgAspect3)
							{
								double dDispWidth4 = (double)iHeight3 * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
								double dG7 = dRangeX * (double)iWidth3 / dDispWidth4;
								this.chart_mapMergedImage.ViewXY.XAxes[0].SetRange(-dG7 / 2.0, dG7 / 2.0);
								this.chart_mapMergedImage.ViewXY.YAxes[0].SetRange(-dRangeY / 2.0, dRangeY / 2.0);
							}
							else
							{
								double dDispHeight4 = (double)iWidth3 * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
								double dG8 = dRangeY * (double)iHeight3 / dDispHeight4;
								this.chart_mapMergedImage.ViewXY.XAxes[0].SetRange(-dRangeX / 2.0, dRangeX / 2.0);
								this.chart_mapMergedImage.ViewXY.YAxes[0].SetRange(-dG8 / 2.0, dG8 / 2.0);
							}
							this.chart_mapMergedImage.ViewXY.LegendBoxes[0].AutoSize = false;
							this.chart_mapMergedImage.ViewXY.LegendBoxes[0].Height = 240;
							this.chart_mapMergedImage.ViewXY.LegendBoxes[0].Width = 60;
							this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Clear();
							iHeight3 = (int)this.chart_mapMergedImage.View3D.Dimensions.Z;
							iWidth3 = (int)this.chart_mapMergedImage.View3D.Dimensions.X;
							if (num5 > fImgAspect3)
							{
								double dDispWidth5 = (double)iHeight3 * (double)this.m_mappingData.m_iMapSizeX / (double)this.m_mappingData.m_iMapSizeY;
								double dG9 = dRangeX * (double)iWidth3 / dDispWidth5;
								this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dG9 / 2.0, dG9 / 2.0);
								this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dRangeY / 2.0, dRangeY / 2.0);
							}
							else
							{
								double dDispHeight5 = (double)iWidth3 * (double)this.m_mappingData.m_iMapSizeY / (double)this.m_mappingData.m_iMapSizeX;
								double dG10 = dRangeY * (double)iHeight3 / dDispHeight5;
								this.chart_mapMergedImage.View3D.XAxisPrimary3D.SetRange(-dRangeX / 2.0, dRangeX / 2.0);
								this.chart_mapMergedImage.View3D.ZAxisPrimary3D.SetRange(-dG10 / 2.0, dG10 / 2.0);
							}
							double dMinY2 = double.MaxValue;
							double dMaxY2 = double.MinValue;
							if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
							{
								SurfaceGridSeries3D surfaceGridSeries3D3 = new SurfaceGridSeries3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
								surfaceGridSeries3D3.Fill = SurfaceFillStyle.PalettedByY;
								surfaceGridSeries3D3.WireframeType = SurfaceWireframeType3D.None;
								surfaceGridSeries3D3.DrawWireframeThrough = false;
								surfaceGridSeries3D3.SuppressLighting = true;
								surfaceGridSeries3D3.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
								surfaceGridSeries3D3.SetRangesXZ(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
								surfaceGridSeries3D3.ContourLineType = ContourLineType3D.None;
								surfaceGridSeries3D3.ColorSaturation = 100.0;
								switch (this.m_mappingData.m_arithmeticParam.m_operator)
								{
								case Constants.OPERATOR.ADD:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Addition";
									surfaceGridSeries3D3.Title.Text = "Addition";
									break;
								case Constants.OPERATOR.SUB:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Subtraction";
									surfaceGridSeries3D3.Title.Text = "Subtraction";
									break;
								case Constants.OPERATOR.MULTIPLY:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Multiplication";
									surfaceGridSeries3D3.Title.Text = "Multiplication";
									break;
								case Constants.OPERATOR.DIVIDE:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Division";
									surfaceGridSeries3D3.Title.Text = "Division";
									break;
								}
								this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dArithmeticMinValue3, dArithmeticMaxValue3);
								surfaceGridSeries3D3.ContourPalette.Steps.Clear();
								surfaceGridSeries3D3.ContourPalette.MinValue = dArithmeticMinValue3;
								surfaceGridSeries3D3.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D3.ContourPalette, this.m_mapMergedMinColor, dArithmeticMinValue3));
								surfaceGridSeries3D3.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D3.ContourPalette, this.m_mapMergedMaxColor, dArithmeticMaxValue3));
								for (int y56 = 0; y56 < this.m_mappingData.m_iMapSizeY; y56++)
								{
									for (int x56 = 0; x56 < this.m_mappingData.m_iMapSizeX; x56++)
									{
										int iMapSizeX9 = this.m_mappingData.m_iMapSizeX;
										int iYIdx46 = this.m_mappingData.m_iMapSizeY - y56 - 1;
										surfaceGridSeries3D3.Data[x56, iYIdx46].Y = this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].Data[x56, iYIdx46].Value;
									}
								}
								surfaceGridSeries3D3.InvalidateData();
								this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D3);
								surfaceGridSeries3D3.MouseTraceCellChanged += this.map_surfaceGridSeries3D_MouseTraceCellChanged;
								surfaceGridSeries3D3.TraceMouseCell = false;
								surfaceGridSeries3D3.MouseInteraction = true;
							}
							else
							{
								switch (this.m_mappingData.m_mapDataTarget)
								{
								case Constants.MAPDATA_TARGET.PEAK:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Peak";
									for (int i11 = 0; i11 < this.m_mappingData.m_listRois.Count; i11++)
									{
										if (this.m_mappingData.m_listRois[i11].m_dMinPeak < dMinY2)
										{
											dMinY2 = this.m_mappingData.m_listRois[i11].m_dOrgMinPeak;
										}
										if (this.m_mappingData.m_listRois[i11].m_dMaxPeak > dMaxY2)
										{
											dMaxY2 = this.m_mappingData.m_listRois[i11].m_dOrgMaxPeak;
										}
									}
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY2, dMaxY2);
									break;
								case Constants.MAPDATA_TARGET.FWHM:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "FWHM";
									for (int i12 = 0; i12 < this.m_mappingData.m_listRois.Count; i12++)
									{
										if (this.m_mappingData.m_listRois[i12].m_dMinFwhm < dMinY2)
										{
											dMinY2 = this.m_mappingData.m_listRois[i12].m_dOrgMinFwhm;
										}
										if (this.m_mappingData.m_listRois[i12].m_dMaxFwhm > dMaxY2)
										{
											dMaxY2 = this.m_mappingData.m_listRois[i12].m_dOrgMaxFwhm;
										}
									}
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY2, dMaxY2);
									break;
								case Constants.MAPDATA_TARGET.INTEGRAL:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Integration";
									for (int i13 = 0; i13 < this.m_mappingData.m_listRois.Count; i13++)
									{
										if (this.m_mappingData.m_listRois[i13].m_dMinIntegral < dMinY2)
										{
											dMinY2 = this.m_mappingData.m_listRois[i13].m_dOrgMinIntegral;
										}
										if (this.m_mappingData.m_listRois[i13].m_dMaxIntegral > dMaxY2)
										{
											dMaxY2 = this.m_mappingData.m_listRois[i13].m_dOrgMaxIntegral;
										}
									}
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY2, dMaxY2);
									break;
								case Constants.MAPDATA_TARGET.WAVELENGTH:
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.Title.Text = "Integration";
									for (int i14 = 0; i14 < this.m_mappingData.m_listRois.Count; i14++)
									{
										if (this.m_mappingData.m_listRois[i14].m_dMinWavelength < dMinY2)
										{
											dMinY2 = this.m_mappingData.m_listRois[i14].m_dOrgMinWavelength;
										}
										if (this.m_mappingData.m_listRois[i14].m_dMaxWavelength > dMaxY2)
										{
											dMaxY2 = this.m_mappingData.m_listRois[i14].m_dOrgMaxWavelength;
										}
									}
									this.chart_mapMergedImage.View3D.YAxisPrimary3D.SetRange(dMinY2, dMaxY2);
									break;
								}
								for (int i15 = 0; i15 < this.m_mappingData.m_listRois.Count; i15++)
								{
									SurfaceGridSeries3D surfaceGridSeries3D4 = new SurfaceGridSeries3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
									surfaceGridSeries3D4.Fill = SurfaceFillStyle.PalettedByY;
									surfaceGridSeries3D4.WireframeType = SurfaceWireframeType3D.None;
									surfaceGridSeries3D4.DrawWireframeThrough = false;
									surfaceGridSeries3D4.SuppressLighting = true;
									surfaceGridSeries3D4.SetSize(this.m_mappingData.m_iMapSizeX, this.m_mappingData.m_iMapSizeY);
									surfaceGridSeries3D4.SetRangesXZ(-dRangeX / 2.0, dRangeX / 2.0, -dRangeY / 2.0, dRangeY / 2.0);
									surfaceGridSeries3D4.ContourLineType = ContourLineType3D.None;
									surfaceGridSeries3D4.ColorSaturation = 100.0;
									switch (this.m_mappingData.m_mapDataTarget)
									{
									case Constants.MAPDATA_TARGET.PEAK:
										surfaceGridSeries3D4.Title.Text = "Peak";
										surfaceGridSeries3D4.ContourPalette.Steps.Clear();
										surfaceGridSeries3D4.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_minColor, this.m_mappingData.m_listRois[i15].m_dMinPeak));
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_maxColor, this.m_mappingData.m_listRois[i15].m_dMaxPeak));
										for (int y57 = 0; y57 < this.m_mappingData.m_iMapSizeY; y57++)
										{
											for (int x57 = 0; x57 < this.m_mappingData.m_iMapSizeX; x57++)
											{
												int iIdx45 = y57 * this.m_mappingData.m_iMapSizeX + x57;
												int iYIdx47 = this.m_mappingData.m_iMapSizeY - y57 - 1;
												if (this.m_mappingData.m_listRois[i15].m_data[iIdx45].m_dPeak < this.m_mappingData.m_listRois[i15].m_dMinPeak)
												{
													surfaceGridSeries3D4.Data[x57, iYIdx47].Y = this.m_mappingData.m_listRois[i15].m_dOrgMinPeak;
												}
												else if (this.m_mappingData.m_listRois[i15].m_data[iIdx45].m_dPeak > this.m_mappingData.m_listRois[i15].m_dMaxPeak)
												{
													surfaceGridSeries3D4.Data[x57, iYIdx47].Y = this.m_mappingData.m_listRois[i15].m_dOrgMaxPeak;
												}
												else
												{
													surfaceGridSeries3D4.Data[x57, iYIdx47].Y = this.m_mappingData.m_listRois[i15].m_data[iIdx45].m_dPeak;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.FWHM:
										surfaceGridSeries3D4.Title.Text = "FWHM";
										surfaceGridSeries3D4.ContourPalette.Steps.Clear();
										surfaceGridSeries3D4.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_minColor, this.m_mappingData.m_listRois[i15].m_dMinFwhm));
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_maxColor, this.m_mappingData.m_listRois[i15].m_dMaxFwhm));
										for (int y58 = 0; y58 < this.m_mappingData.m_iMapSizeY; y58++)
										{
											for (int x58 = 0; x58 < this.m_mappingData.m_iMapSizeX; x58++)
											{
												int iIdx46 = y58 * this.m_mappingData.m_iMapSizeX + x58;
												int iYIdx48 = this.m_mappingData.m_iMapSizeY - y58 - 1;
												if (this.m_mappingData.m_listRois[i15].m_data[iIdx46].m_dFwhm < this.m_mappingData.m_listRois[i15].m_dMinFwhm)
												{
													surfaceGridSeries3D4.Data[x58, iYIdx48].Y = this.m_mappingData.m_listRois[i15].m_dOrgMinFwhm;
												}
												else if (this.m_mappingData.m_listRois[i15].m_data[iIdx46].m_dFwhm > this.m_mappingData.m_listRois[i15].m_dMaxFwhm)
												{
													surfaceGridSeries3D4.Data[x58, iYIdx48].Y = this.m_mappingData.m_listRois[i15].m_dOrgMaxFwhm;
												}
												else
												{
													surfaceGridSeries3D4.Data[x58, iYIdx48].Y = this.m_mappingData.m_listRois[i15].m_data[iIdx46].m_dFwhm;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.INTEGRAL:
										surfaceGridSeries3D4.Title.Text = "Integration";
										surfaceGridSeries3D4.ContourPalette.Steps.Clear();
										surfaceGridSeries3D4.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_minColor, this.m_mappingData.m_listRois[i15].m_dMinIntegral));
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_maxColor, this.m_mappingData.m_listRois[i15].m_dMaxIntegral));
										for (int y59 = 0; y59 < this.m_mappingData.m_iMapSizeY; y59++)
										{
											for (int x59 = 0; x59 < this.m_mappingData.m_iMapSizeX; x59++)
											{
												int iIdx47 = y59 * this.m_mappingData.m_iMapSizeX + x59;
												int iYIdx49 = this.m_mappingData.m_iMapSizeY - y59 - 1;
												if (this.m_mappingData.m_listRois[i15].m_data[iIdx47].m_dIntegral < this.m_mappingData.m_listRois[i15].m_dMinIntegral)
												{
													surfaceGridSeries3D4.Data[x59, iYIdx49].Y = this.m_mappingData.m_listRois[i15].m_dOrgMinIntegral;
												}
												else if (this.m_mappingData.m_listRois[i15].m_data[iIdx47].m_dIntegral > this.m_mappingData.m_listRois[i15].m_dMaxIntegral)
												{
													surfaceGridSeries3D4.Data[x59, iYIdx49].Y = this.m_mappingData.m_listRois[i15].m_dOrgMaxIntegral;
												}
												else
												{
													surfaceGridSeries3D4.Data[x59, iYIdx49].Y = this.m_mappingData.m_listRois[i15].m_data[iIdx47].m_dIntegral;
												}
											}
										}
										break;
									case Constants.MAPDATA_TARGET.WAVELENGTH:
										surfaceGridSeries3D4.Title.Text = "Wavelength";
										surfaceGridSeries3D4.ContourPalette.Steps.Clear();
										surfaceGridSeries3D4.ContourPalette.MinValue = 0.0;
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_minColor, this.m_mappingData.m_listRois[i15].m_dMinWavelength));
										surfaceGridSeries3D4.ContourPalette.Steps.Add(new PaletteStep(surfaceGridSeries3D4.ContourPalette, this.m_mappingData.m_listRois[i15].m_maxColor, this.m_mappingData.m_listRois[i15].m_dMaxWavelength));
										for (int y60 = 0; y60 < this.m_mappingData.m_iMapSizeY; y60++)
										{
											for (int x60 = 0; x60 < this.m_mappingData.m_iMapSizeX; x60++)
											{
												int iIdx48 = y60 * this.m_mappingData.m_iMapSizeX + x60;
												int iYIdx50 = this.m_mappingData.m_iMapSizeY - y60 - 1;
												if (this.m_mappingData.m_listRois[i15].m_data[iIdx48].m_dWavelength < this.m_mappingData.m_listRois[i15].m_dMinWavelength)
												{
													surfaceGridSeries3D4.Data[x60, iYIdx50].Y = this.m_mappingData.m_listRois[i15].m_dOrgMinWavelength;
												}
												else if (this.m_mappingData.m_listRois[i15].m_data[iIdx48].m_dWavelength > this.m_mappingData.m_listRois[i15].m_dMaxWavelength)
												{
													surfaceGridSeries3D4.Data[x60, iYIdx50].Y = this.m_mappingData.m_listRois[i15].m_dOrgMaxWavelength;
												}
												else
												{
													surfaceGridSeries3D4.Data[x60, iYIdx50].Y = this.m_mappingData.m_listRois[i15].m_data[iIdx48].m_dWavelength;
												}
											}
										}
										break;
									}
									surfaceGridSeries3D4.InvalidateData();
									this.chart_mapMergedImage.View3D.SurfaceGridSeries3D.Add(surfaceGridSeries3D4);
									surfaceGridSeries3D4.MouseTraceCellChanged += this.map_surfaceGridSeries3D_MouseTraceCellChanged;
									surfaceGridSeries3D4.TraceMouseCell = false;
									surfaceGridSeries3D4.MouseInteraction = true;
								}
							}
							this.chart_mapMergedImage.View3D.LegendBox.AutoSize = false;
							this.chart_mapMergedImage.View3D.LegendBox.Height = 240;
							this.chart_mapMergedImage.View3D.LegendBox.Width = 65;
							this.chart_mapMergedImage.View3D.LegendBox.ShowIcons = false;
							this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
							this.chart_mapMergedImage.View3D.Rectangles.Clear();
							Rectangle3D _planeX2 = new Rectangle3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
							_planeX2.Center.SetValues(0.0, (this.chart_mapMergedImage.View3D.YAxisPrimary3D.Minimum + this.chart_mapMergedImage.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
							_planeX2.Size.Height = (double)this.chart_mapMergedImage.View3D.Dimensions.Z;
							_planeX2.Size.Width = (double)this.chart_mapMergedImage.View3D.Dimensions.Y;
							_planeX2.Fill.UseImage = false;
							_planeX2.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_mapMergedCrosshairColor);
							_planeX2.Rotation.SetValues(0.0, 0.0, -90.0);
							_planeX2.MouseInteraction = false;
							_planeX2.Center.X = this.m_selectedIntensityPoint.X;
							this.chart_mapMergedImage.View3D.Rectangles.Add(_planeX2);
							Rectangle3D _planeZ2 = new Rectangle3D(this.chart_mapMergedImage.View3D, Axis3DBinding.Primary, Axis3DBinding.Primary, Axis3DBinding.Primary);
							_planeZ2.Center.SetValues(0.0, (this.chart_mapMergedImage.View3D.YAxisPrimary3D.Minimum + this.chart_mapMergedImage.View3D.YAxisPrimary3D.Maximum) / 2.0, 0.0);
							_planeZ2.Size.Height = (double)this.chart_mapMergedImage.View3D.Dimensions.Y;
							_planeZ2.Size.Width = (double)this.chart_mapMergedImage.View3D.Dimensions.Z;
							_planeZ2.Fill.UseImage = false;
							_planeZ2.Fill.Material.DiffuseColor = Color.FromArgb(50, this.m_mapMergedCrosshairColor);
							_planeZ2.Rotation.SetValues(-90.0, 0.0, 0.0);
							_planeZ2.MouseInteraction = false;
							_planeZ2.Center.Z = this.m_selectedIntensityPoint.Y;
							this.chart_mapMergedImage.View3D.Rectangles.Add(_planeZ2);
							this.lb_selectedPixel.Text = string.Concat(new string[]
							{
								"X(",
								this.m_iSelectedPosX.ToString(),
								"), Y(",
								this.m_iSelectedPosY.ToString(),
								")"
							});
						}
					}
					if (this.m_mappingData.m_iMapSizeX == 1 || this.m_mappingData.m_iMapSizeY == 1)
					{
						this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].PixelRendering = true;
					}
					else
					{
						this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].PixelRendering = false;
					}
					this.chart_mapMergedImage.EndUpdate();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				if (this.chart_mapMergedImage.GetBeginUpdateCount() > 0)
				{
					this.chart_mapMergedImage.EndUpdate();
				}
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0004460C File Offset: 0x0004280C
		private void UpdateMapROIImage(int iSelectedPosZ = 0)
		{
			try
			{
				this.mapRoiViewControl1.UpdateMapData(this.m_mappingData.m_mapDataTarget, iSelectedPosZ);
				this.mapRoiViewControl2.UpdateMapData(this.m_mappingData.m_mapDataTarget, iSelectedPosZ);
				this.mapRoiViewControl3.UpdateMapData(this.m_mappingData.m_mapDataTarget, iSelectedPosZ);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00008A84 File Offset: 0x00006C84
		private void UpdateMapInformation()
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00044698 File Offset: 0x00042898
		private void UpdateMapArithmeticResult()
		{
			try
			{
				if (this.lb_arithmeticResult.InvokeRequired)
				{
					MainForm.delUpdateMapArithmeticResult del = new MainForm.delUpdateMapArithmeticResult(this.UpdateMapArithmeticResult);
					this.lb_arithmeticResult.Invoke(del);
				}
				else
				{
					int iIdx = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
					switch (this.m_mappingData.m_arithmeticParam.m_operator)
					{
					case Constants.OPERATOR.ADD:
						switch (this.m_mappingData.m_mapDataTarget)
						{
						case Constants.MAPDATA_TARGET.PEAK:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak, 2).ToString(),
								" ＋ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.FWHM:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ＋ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.INTEGRAL:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ＋ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.WAVELENGTH:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ＋ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength + this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString()
							});
							break;
						}
						break;
					case Constants.OPERATOR.SUB:
						switch (this.m_mappingData.m_mapDataTarget)
						{
						case Constants.MAPDATA_TARGET.PEAK:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak, 2).ToString(),
								" － ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.FWHM:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm, 2).ToString(),
								" － ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.INTEGRAL:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral, 2).ToString(),
								" － ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.WAVELENGTH:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength, 2).ToString(),
								" － ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength - this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString()
							});
							break;
						}
						break;
					case Constants.OPERATOR.MULTIPLY:
						switch (this.m_mappingData.m_mapDataTarget)
						{
						case Constants.MAPDATA_TARGET.PEAK:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak, 2).ToString(),
								" × ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.FWHM:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm, 2).ToString(),
								" × ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.INTEGRAL:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral, 2).ToString(),
								" × ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.WAVELENGTH:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength, 2).ToString(),
								" × ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength * this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString()
							});
							break;
						}
						break;
					case Constants.OPERATOR.DIVIDE:
						switch (this.m_mappingData.m_mapDataTarget)
						{
						case Constants.MAPDATA_TARGET.PEAK:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak, 2).ToString(),
								" ÷ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.FWHM:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ÷ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dFwhm / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dFwhm, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.INTEGRAL:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ÷ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dIntegral / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dIntegral, 2).ToString()
							});
							break;
						case Constants.MAPDATA_TARGET.WAVELENGTH:
							this.lb_arithmeticResult.Text = string.Concat(new string[]
							{
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ÷ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString(),
								" ＝ ",
								Math.Round(this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dWavelength / this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dWavelength, 2).ToString()
							});
							break;
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00045918 File Offset: 0x00043B18
		private void chart_mapAccumSpectrum_MouseWheel(object sender, MouseEventArgs e)
		{
			try
			{
				if (e.Delta / 120 > 0)
				{
					ConstantLine constantLine = this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0];
					double value = constantLine.Value;
					constantLine.Value = value + 1.0;
				}
				else
				{
					ConstantLine constantLine2 = this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0];
					double value = constantLine2.Value;
					constantLine2.Value = value - 1.0;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000459C8 File Offset: 0x00043BC8
		private void map_constantLine_ValueChanged(object sender, ValueChangedEventArgs e)
		{
			try
			{
				e.CancelRendering = false;
				this.m_mappingData.m_dPeakThreshold = e.NewValue;
				for (int i = 0; i < this.m_mappingData.m_listRois.Count; i++)
				{
					this.m_mappingData.UpdateROI(i, this.m_mappingData.m_listRois[i].m_iStartIdx, this.m_mappingData.m_listRois[i].m_iEndIdx, 0, 0);
					this.m_listMapRoiViewControl[i].UpdateMapData(this.m_mappingData.m_mapDataTarget, 0);
				}
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapMergedImage();
				if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
				{
					this.UpdateMapArithmeticResult();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00045AC0 File Offset: 0x00043CC0
		private void chart_mapSingleSpectrum_MouseWheel(object sender, MouseEventArgs e)
		{
			try
			{
				if (e.Delta / 120 > 0)
				{
					this.m_iMapCrosshairPos++;
					if (this.m_iMapCrosshairPos >= this.m_mappingData.m_spectrumData.m_dXAxisData.Length)
					{
						this.m_iMapCrosshairPos--;
						return;
					}
				}
				else
				{
					this.m_iMapCrosshairPos--;
					if (this.m_iMapCrosshairPos < 0)
					{
						this.m_iMapCrosshairPos++;
						return;
					}
				}
				this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapCrosshairPos];
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00045BA8 File Offset: 0x00043DA8
		private void map_band_MouseOverOff(object sender, MouseEventArgs e)
		{
			try
			{
				for (int i = 0; i < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; i++)
				{
					if (this.m_iMapSelectedRoi == -1 || i != this.m_iMapSelectedRoi + 1)
					{
						this.chart_mapSingleSpectrum.ViewXY.Bands[i].RemoveHighlight();
					}
				}
				for (int j = 0; j < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; j++)
				{
					if (this.m_iMapSelectedRoi == -1 || j != this.m_iMapSelectedRoi + 1)
					{
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].RemoveHighlight();
					}
				}
				this.m_bIsRoiRegionChanging = false;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00045C94 File Offset: 0x00043E94
		private void map_band_MouseOverOn(object sender, MouseEventArgs e)
		{
			try
			{
				for (int i = 0; i < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; i++)
				{
					if (this.m_iMapSelectedRoi == -1 || i != this.m_iMapSelectedRoi + 1)
					{
						this.chart_mapSingleSpectrum.ViewXY.Bands[i].RemoveHighlight();
					}
				}
				for (int j = 0; j < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; j++)
				{
					if (this.m_iMapSelectedRoi == -1 || j != this.m_iMapSelectedRoi + 1)
					{
						this.chart_mapAccumSpectrum.ViewXY.Bands[j].RemoveHighlight();
					}
				}
				int iRoiIndex = 0;
				Band band = sender as Band;
				if (band.Title.Text.Contains("ROI"))
				{
					iRoiIndex = int.Parse(band.Title.Text.Substring(5)) + 1;
				}
				if (this.m_iSelectedRoi != -1)
				{
					this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
					this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
				}
				else
				{
					this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
					this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00045E38 File Offset: 0x00044038
		private void map_band_MouseClick(object sender, MouseEventArgs e)
		{
			try
			{
				for (int i = 0; i < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; i++)
				{
					this.chart_mapSingleSpectrum.ViewXY.Bands[i].RemoveHighlight();
					this.chart_mapSingleSpectrum.ViewXY.Bands[i].Fill.Color = Color.FromArgb(50, this.chart_mapSingleSpectrum.ViewXY.Bands[i].Fill.Color);
				}
				for (int j = 0; j < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; j++)
				{
					this.chart_mapAccumSpectrum.ViewXY.Bands[j].RemoveHighlight();
					this.chart_mapAccumSpectrum.ViewXY.Bands[j].Fill.Color = Color.FromArgb(50, this.chart_mapAccumSpectrum.ViewXY.Bands[j].Fill.Color);
				}
				Band band = sender as Band;
				int iRoiIndex = 0;
				if (e.Button == MouseButtons.Left)
				{
					if (band.Title.Text.Contains("ROI"))
					{
						iRoiIndex = int.Parse(band.Title.Text.Substring(5));
						this.m_iMapSelectedRoi = iRoiIndex;
						iRoiIndex++;
					}
					else
					{
						this.m_iMapSelectedRoi = -1;
					}
					if (this.m_iMapSelectedRoi != -1)
					{
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].Fill.Color = Color.FromArgb(150, this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].Fill.Color);
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].Fill.Color = Color.FromArgb(150, this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].Fill.Color);
					}
					else
					{
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
					}
				}
				else if (e.Button == MouseButtons.Right && band.OwnerView == this.chart_mapSingleSpectrum.ViewXY)
				{
					if (band.Title.Text.Contains("Window"))
					{
						this.m_iMapSelectedBand = 0;
					}
					else if (band.Title.Text.Contains("ROI"))
					{
						this.m_iMapSelectedBand = int.Parse(band.Title.Text.Substring(5)) + 1;
					}
					this.contextMenuStrip_chart.Show(Cursor.Position.X, Cursor.Position.Y);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000461A4 File Offset: 0x000443A4
		private void map_band_ValuesChanged(object sender, ValuesChangedEventArgs e)
		{
			try
			{
				e.CancelRendering = true;
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					this.m_bIsRoiRegionChanging = true;
					int iRoiIndex = 0;
					double dRangeMin = e.NewBeginValue;
					double dRangeMax = e.NewEndValue;
					int iStartIndex = 0;
					int iEndIndex = 0;
					if (e.NewBeginValue >= e.NewEndValue)
					{
						dRangeMin = e.NewEndValue;
						dRangeMax = e.NewBeginValue;
					}
					for (int i = 0; i < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (this.m_mappingData.m_spectrumData.m_dXAxisData[i] >= dRangeMin)
						{
							iStartIndex = i;
							break;
						}
					}
					for (int j = this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1; j >= 0; j--)
					{
						if (this.m_mappingData.m_spectrumData.m_dXAxisData[j] <= dRangeMax)
						{
							iEndIndex = j;
							break;
						}
					}
					if (iStartIndex != iEndIndex)
					{
						if (iStartIndex >= iEndIndex)
						{
							int num = iEndIndex;
							iEndIndex = iStartIndex;
							iStartIndex = num;
						}
						if (e.Band.Title.Text.Contains("ROI"))
						{
							iRoiIndex = int.Parse(e.Band.Title.Text.Substring(5));
							Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
							if (dataType != Constants.DATA_TYPE.MAPPING_2D)
							{
							}
							this.m_mappingData.m_listRois[iRoiIndex].m_iStartIdx = iStartIndex;
							this.m_mappingData.m_listRois[iRoiIndex].m_iEndIdx = iEndIndex;
							this.m_mappingData.UpdateROI(iRoiIndex, this.m_mappingData.m_listRois[iRoiIndex].m_iStartIdx, this.m_mappingData.m_listRois[iRoiIndex].m_iEndIdx, 0, 0);
							this.m_listMapRoiViewControl[iRoiIndex].UpdateMapData(this.m_mappingData.m_mapDataTarget, 0);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
							this.UpdateMapMergedImage();
							iRoiIndex++;
							this.cbx_roiList_SelectedIndexChanged(null, null);
						}
						else
						{
							this.m_iWindowStart = iStartIndex;
							this.m_iWindowEnd = iEndIndex;
						}
						for (int k = 0; k < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; k++)
						{
							this.chart_mapSingleSpectrum.ViewXY.Bands[k].RemoveHighlight();
						}
						for (int l = 0; l < this.chart_mapAccumSpectrum.ViewXY.Bands.Count; l++)
						{
							this.chart_mapAccumSpectrum.ViewXY.Bands[l].RemoveHighlight();
						}
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].ValuesChanged -= this.map_band_ValuesChanged;
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].ValuesChanged -= this.map_band_ValuesChanged;
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].SetHighlight();
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].ValueBegin = e.NewBeginValue;
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].ValueEnd = e.NewEndValue;
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].ValueBegin = e.NewBeginValue;
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].ValueEnd = e.NewEndValue;
						this.chart_mapSingleSpectrum.ViewXY.Bands[iRoiIndex].ValuesChanged += this.map_band_ValuesChanged;
						this.chart_mapAccumSpectrum.ViewXY.Bands[iRoiIndex].ValuesChanged += this.map_band_ValuesChanged;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000465C8 File Offset: 0x000447C8
		private void map_cursor_PositionChanged(object sender, PositionChangedEventArgs e)
		{
			try
			{
				if (this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points != null && this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points.Length != 0)
				{
					e.CancelRendering = true;
					this.chart_mapSingleSpectrum.BeginUpdate();
					LineSeriesCursor cursor = this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0];
					int iXIdx = 0;
					double dMinDiff = double.MaxValue;
					for (int i = 0; i < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i++)
					{
						if (Math.Abs(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[i].X - cursor.ValueAtXAxis) < dMinDiff)
						{
							iXIdx = i;
							dMinDiff = Math.Abs(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[i].X - cursor.ValueAtXAxis);
						}
					}
					double dY = this.m_mappingData.m_spectrumData.m_dYAxisData[iXIdx];
					cursor.ValueAtXAxis = this.m_mappingData.m_spectrumData.m_dXAxisData[iXIdx];
					this.m_iMapCrosshairPos = iXIdx;
					this.lb_mapValueX.Text = cursor.ValueAtXAxis.ToString();
					this.lb_mapValueCounts.Text = dY.ToString();
					this.lb_mapValuePixel.Text = iXIdx.ToString();
					for (int j = 0; j < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; j++)
					{
						if (this.m_iMapSelectedRoi == -1 || j != this.m_iMapSelectedRoi + 1)
						{
							this.chart_mapSingleSpectrum.ViewXY.Bands[j].RemoveHighlight();
						}
					}
					this.chart_mapSingleSpectrum.EndUpdate();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000467F4 File Offset: 0x000449F4
		private void map_marker_PositionChanged(object sender, PositionChangedSeriesEventMarkerEventArgs e)
		{
			try
			{
				SeriesEventMarker marker = sender as SeriesEventMarker;
				int iXIdx = 0;
				double dMinDiff = double.MaxValue;
				for (int i = 0; i < this.m_mappingData.m_spectrumData.m_dXAxisData.Length; i++)
				{
					if (Math.Abs(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[i].X - marker.XValue) < dMinDiff)
					{
						iXIdx = i;
						dMinDiff = Math.Abs(this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[i].X - marker.XValue);
					}
				}
				marker.PositionChanged -= this.map_marker_PositionChanged;
				marker.XValue = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[iXIdx].X;
				marker.PositionChanged += this.map_marker_PositionChanged;
				int iMarkerIndex = 0;
				for (int j = 0; j < this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count; j++)
				{
					if (marker == this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[j])
					{
						iMarkerIndex = j;
						break;
					}
				}
				if (iMarkerIndex == 0)
				{
					if (marker.XValue >= this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex + 1].XValue)
					{
						marker.XValue = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[iXIdx - 1].X;
						return;
					}
				}
				else if (iMarkerIndex == this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers.Count - 1)
				{
					if (marker.XValue <= this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex - 1].XValue)
					{
						marker.XValue = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[iXIdx + 1].X;
						return;
					}
				}
				else
				{
					if (marker.XValue >= this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex + 1].XValue)
					{
						marker.XValue = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[iXIdx - 1].X;
						return;
					}
					if (marker.XValue <= this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].SeriesEventMarkers[iMarkerIndex - 1].XValue)
					{
						marker.XValue = this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points[iXIdx + 1].X;
						return;
					}
				}
				this.m_mappingData.m_analysisParam.m_listPeakPos[iMarkerIndex] = iXIdx;
				marker.Label.Text = marker.XValue.ToString();
				this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
				this.UpdateMapSingleChart();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00046B90 File Offset: 0x00044D90
		private void map_intensityGridSeries_MouseTraceCellChanged(IntensitySeriesBase sender, int mouseX, int mouseY, int newCellColumn, int newCellRow, int nearestDataColumnIndex, int nearestDataRowIndex, IntensityPoint nearestCellCorner, float nearestCellCornerCoordX, float nearestCellCornerCoordY)
		{
			try
			{
				if (!this.m_bIsProcessMapping)
				{
					ViewXY viewXY = this.chart_mapMergedImage.ViewXY;
					IntensityGridSeries series = viewXY.IntensityGridSeries[0];
					double dXValue = 0.0;
					double dYValue = 0.0;
					viewXY.XAxes[0].CoordToValue(mouseX, out dXValue, true, true);
					viewXY.YAxes[0].CoordToValue((float)mouseY, out dYValue, true);
					int iX = (int)((dXValue + (series.RangeMaxX - series.RangeMinX) / 2.0) * ((double)series.SizeX / (series.RangeMaxX - series.RangeMinX)));
					int iY = (int)((double)series.SizeY - (dYValue + (series.RangeMaxY - series.RangeMinY) / 2.0) * ((double)series.SizeY / (series.RangeMaxY - series.RangeMinY)));
					if (iX != this.m_iSelectedPosX || iY != this.m_iSelectedPosY)
					{
						if (iX >= 0 && iX < series.SizeX && iY >= 0 && iY < series.SizeY)
						{
							this.m_iSelectedPosX = iX;
							this.m_iSelectedPosY = iY;
							this.m_selectedIntensityPoint.X = dXValue;
							this.m_selectedIntensityPoint.Y = dYValue;
							int iSelectedSpectrumIndex = 0;
							Constants.DATA_TYPE dataType = this.m_mappingData.m_dataType;
							if (dataType != Constants.DATA_TYPE.MAPPING_2D)
							{
								if (dataType == Constants.DATA_TYPE.MAPPING_3D)
								{
									iSelectedSpectrumIndex = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
								}
							}
							else
							{
								iSelectedSpectrumIndex = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
							}
							this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iSelectedSpectrumIndex]);
							this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.CROSSHAIR;
							this.UpdateMapMergedImage();
							for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
							{
								this.m_listMapRoiViewControl[i].UpdateCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
							}
							this.UpdateMapSingleChart();
							this.UpdateMapAccumChart();
							this.UpdateMapOpticalImage();
							if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
							{
								this.UpdateMapArithmeticResult();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00046E24 File Offset: 0x00045024
		private void map_surfaceGridSeries3D_MouseTraceCellChanged(object sender, MouseTraceCellChangedEventArgs e)
		{
			try
			{
				if (!this.m_bIsProcessMapping)
				{
					double dXValue = this.chart_mapMergedImage.View3D.SurfaceGridSeries3D[0].GetDataXValue(e.NewColumn, e.NewRow);
					double dYValue = this.chart_mapMergedImage.View3D.SurfaceGridSeries3D[0].GetDataZValue(e.NewColumn, e.NewRow);
					this.m_selectedIntensityPoint = new IntensityPoint(dXValue, dYValue, 0.0, default(Color));
					this.m_iSelectedPosX = e.NewColumn;
					this.m_iSelectedPosY = this.m_mappingData.m_iMapSizeY - e.NewRow - 1;
					int iSelectedSpectrumIndex = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
					this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iSelectedSpectrumIndex]);
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.CROSSHAIR;
					this.UpdateMapMergedImage();
					for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
					{
						this.m_listMapRoiViewControl[i].UpdateCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
					}
					this.UpdateMapSingleChart();
					this.UpdateMapAccumChart();
					if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
					{
						this.UpdateMapArithmeticResult();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00046FC8 File Offset: 0x000451C8
		private void tile_mapStart_Click(object sender, EventArgs e)
		{
			this.tile_mapStart.Click -= this.tile_mapStart_Click;
			try
			{
				if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeStage)
				{
					MessageBox.Show("Spectroscopy ccd or Stage does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					this.tile_mapStart.Click += this.tile_mapStart_Click;
					return;
				}
				if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsScanning)
				{
					MessageBox.Show("Another acquisition process is already running.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.tile_mapStart.Click += this.tile_mapStart_Click;
					return;
				}
				if (!this.m_bIsProcessMapping)
				{
					if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_spectrumData.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
					{
						MessageBox.Show("After Spectrum Scanning or HRS Scanning the system need to do 'X-Calibration' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					if (!int.TryParse(this.tbx_mapSizeX.Text, out this.m_iMapSizeX) || !int.TryParse(this.tbx_mapSizeY.Text, out this.m_iMapSizeY) || !int.TryParse(this.tbx_mapSizeZ.Text, out this.m_iMapSizeZ) || !double.TryParse(this.tbx_mapStepXY.Text, out this.m_dMapStepXY) || !double.TryParse(this.tbx_mapStepZ.Text, out this.m_dMapStepZ))
					{
						MessageBox.Show("Size or step values of mapping area were not setted available values.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					if (this.m_iMapSizeX * this.m_iMapSizeY < 2)
					{
						MessageBox.Show("Minimum value of size (X are 1, Y are 2) and (X are 2, Y are 1).", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					if (this.m_iMapSizeZ < 1)
					{
						MessageBox.Show("Minimum value of size Z is 1.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					if (this.m_dMapStepXY <= 0.0 || this.m_dMapStepZ <= 0.0)
					{
						MessageBox.Show("Step value of mapping area should be a floating point value greater than 0.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					this.m_stageControl.GetCurrentPosition(out this.m_dOriginPosX, out this.m_dOriginPosY, out this.m_dOriginPosZ);
					this.m_sysParam.m_stage.m_dCurrentPosX = this.m_dOriginPosX;
					this.m_sysParam.m_stage.m_dCurrentPosY = this.m_dOriginPosY;
					this.m_sysParam.m_stage.m_dCurrentPosZ = this.m_dOriginPosZ;
					if (this.rbtn_map2Axis.Checked)
					{
						this.m_iMapSizeZ = 1;
						this.m_dMapStepZ = 0.2;
					}
					else if (this.rbtn_map3Axis.Checked && Math.Abs(Math.Abs(this.m_dOriginPosZ) - (double)this.m_iMapSizeZ * this.m_dMapStepZ) > 500.0)
					{
						MessageBox.Show("Distance of z axis should shorter than 500㎛.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					this.m_dMapStepXY /= 1000.0;
					this.m_dMapStepZ /= 1000.0;
					this.m_dMovingDistanceX = (double)this.m_iMapSizeX * this.m_dMapStepXY;
					this.m_dMovingDistanceY = (double)this.m_iMapSizeY * this.m_dMapStepXY;
					this.m_dMovingDistanceZ = (double)this.m_iMapSizeZ * this.m_dMapStepZ;
					this.m_dMapPosOffset = 0.0;
					if (this.m_dOriginPosX - this.m_dMovingDistanceX / 2.0 < 0.0 || this.m_dOriginPosX + this.m_dMovingDistanceX / 2.0 > this.m_stageControl.m_dMaxX || this.m_dOriginPosY - this.m_dMovingDistanceY / 2.0 < 0.0 || this.m_dOriginPosY + this.m_dMovingDistanceY / 2.0 > this.m_stageControl.m_dMaxY)
					{
						MessageBox.Show("Mapping area should be narrower than working area of stage.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						this.tile_mapStart.Click += this.tile_mapStart_Click;
						return;
					}
					this.UpdateLog("Mapping start");
					if (this.m_bIsImageCcdAcquiring)
					{
						if (this.m_bIsOpticalImageRecording)
						{
							this.m_bIsOpticalImageRecording = false;
							this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
							this.m_opticalImageVideoWriter.Dispose();
						}
						switch (this.m_sysParam._imgCcdType)
						{
						case SysParam.IMG_CCD_TYPE.MIGHTEX:
							this.m_mightexCcdControl.StopFrameGrab();
							this.m_mightexCcdControl.FreeImageMem();
							break;
						case SysParam.IMG_CCD_TYPE.POINT_GREY:
							this.m_pointGreyCcdControl.StopGrab();
							break;
						case SysParam.IMG_CCD_TYPE.TOUPTEK:
							this.m_touptekCcdControl.StopFrameGrab();
							break;
						}
						this.m_bIsImageCcdAcquiring = false;
						this.btn_playImageCcd.Text = "Play";
						this.btn_AutoShutterNDFilter.Enabled = false;
					}
					if (this.m_motorControl != null && this.m_bIsInitializeMotor)
					{
						this.cbx_pinHole.Enabled = false;
						this.cbx_ndFilter.Enabled = false;
						this.numUpDown_ndFilter.Enabled = false;
						this.cbx_laserFilter.Enabled = false;
						this.cbx_beamSplitter.Enabled = false;
						Application.DoEvents();
						int iPulse = 0;
						this.m_motorControl.GetCurrentPos(4, ref iPulse);
						if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
						{
							this.m_motorControl.MoveHome(4);
						}
						this.m_motorControl.MoveBeamSplitter(1);
						this.cbx_pinHole.Enabled = true;
						this.cbx_ndFilter.Enabled = true;
						this.numUpDown_ndFilter.Enabled = true;
						this.cbx_laserFilter.Enabled = true;
						this.cbx_beamSplitter.Enabled = true;
						Application.DoEvents();
					}
					double dPitchX = 0.0;
					double dPitchY = 0.0;
					double dPitchZ = 0.0;
					this.m_tempSysParam = (SysParam)this.m_sysParam.Clone();
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							if (this.ckb_pointMapping.Checked)
							{
								if (this.m_sysParam.m_andorEM.m_shutterMode == SysParam.AndorEM.SHUTTER_MODE.FULLY_AUTO)
								{
									this.m_sysParam.m_andorEM.m_shutterMode = SysParam.AndorEM.SHUTTER_MODE.PERMANENTLY_OPEN;
								}
								if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
								{
									this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
								}
							}
							else
							{
								this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.RUN_TIL_ABORT;
								this.m_sysParam.m_andorEM.m_fKineticCycle = 0f;
							}
							if (this.m_sysParam.m_andorEM.m_iSingleTrackCentre == 0 && this.m_sysParam.m_andorEM.m_iSingleTrackHeight == 0)
							{
								this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
							}
							else
							{
								this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK;
							}
							this.m_sysParam.m_andorEM.m_iNumOfKinetic = 1;
							this.m_andorEMControl.SetupAcquisition();
							Thread.Sleep(1000);
							this.m_stageControl.GetPitch(out dPitchX, out dPitchY, out dPitchZ);
							this.m_dMovingVelocity = this.m_dMapStepXY / (double)this.m_sysParam.m_andorEM.m_fKineticCycle / dPitchX;
						}
					}
					else
					{
						if (this.ckb_pointMapping.Checked)
						{
							if (this.m_sysParam.m_andorIdus.m_shutterMode == SysParam.AndorIdus.SHUTTER_MODE.FULLY_AUTO)
							{
								this.m_sysParam.m_andorIdus.m_shutterMode = SysParam.AndorIdus.SHUTTER_MODE.PERMANENTLY_OPEN;
							}
							if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
							{
								this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
							}
						}
						else
						{
							this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.RUN_TIL_ABORT;
							this.m_sysParam.m_andorIdus.m_fKineticCycle = 0f;
						}
						if (this.m_sysParam.m_andorIdus.m_iSingleTrackCentre == 0 && this.m_sysParam.m_andorIdus.m_iSingleTrackHeight == 0)
						{
							this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.FVB;
						}
						else
						{
							this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK;
						}
						this.m_sysParam.m_andorIdus.m_iNumOfKinetic = 1;
						this.m_andorIdusControl.SetupAcquisition();
						Thread.Sleep(1000);
						this.m_stageControl.GetPitch(out dPitchX, out dPitchY, out dPitchZ);
						this.m_dMovingVelocity = this.m_dMapStepXY / (double)this.m_sysParam.m_andorIdus.m_fKineticCycle / dPitchX;
					}
					this.m_rectCurrentMapArea = new RectangleF(this.m_rectDisplayMapArea.Location, this.m_rectDisplayMapArea.Size);
					DateTime dateTime = new DateTime(1, 1, 1, 0, 0, 0);
					this.m_mappingData.m_listRois[0].m_minColor = Color.Black;
					this.m_mappingData.m_listRois[0].m_maxColor = Color.Red;
					this.m_mappingData.m_listRois[1].m_minColor = Color.Black;
					this.m_mappingData.m_listRois[1].m_maxColor = Color.Green;
					this.m_mappingData.m_listRois[2].m_minColor = Color.Black;
					this.m_mappingData.m_listRois[2].m_maxColor = Color.Blue;
					if (this.m_mappingData != null && this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
					{
						this.m_mappingData.m_listMapSpectrum.Clear();
					}
					this.m_mappingData.m_listMapSpectrum = new List<double[]>();
					if (this.rbtn_map2Axis.Checked)
					{
						this.m_mappingData.m_dataType = Constants.DATA_TYPE.MAPPING_2D;
						this.m_mappingData.m_dMapStepXY = this.m_dMapStepXY;
						this.m_mappingData.m_dMapStepZ = 0.2;
						this.m_mappingData.m_iMapSizeX = this.m_iMapSizeX;
						this.m_mappingData.m_iMapSizeY = this.m_iMapSizeY;
						this.m_mappingData.m_iMapSizeZ = 1;
						this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.PEAK;
						ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								if (this.ckb_pointMapping.Checked)
								{
									double dReturnTime = 0.113;
									dateTime = dateTime.AddSeconds((double)(this.m_sysParam.m_andorEM.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + dReturnTime * (double)this.m_iMapSizeX * (double)this.m_iMapSizeY);
								}
								else
								{
									double dReturnTime = 0.344;
									dateTime = dateTime.AddSeconds((double)(this.m_sysParam.m_andorEM.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + dReturnTime * (double)this.m_iMapSizeY);
								}
							}
						}
						else if (this.ckb_pointMapping.Checked)
						{
							double dReturnTime = 0.113;
							dateTime = dateTime.AddSeconds((double)(this.m_sysParam.m_andorIdus.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + dReturnTime * (double)this.m_iMapSizeX * (double)this.m_iMapSizeY);
						}
						else
						{
							double dReturnTime = 0.344;
							dateTime = dateTime.AddSeconds((double)(this.m_sysParam.m_andorIdus.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + dReturnTime * (double)this.m_iMapSizeY);
						}
						this.pbar_progress.Maximum = this.m_iMapSizeY;
						this.pbar_progress.Value = 0;
						if (this.ckb_pointMapping.Checked)
						{
							this.m_threadProcessMapping = new Thread(new ThreadStart(this.ProcessPointMapping2Axis));
							this.m_threadDisplayMapping = new Thread(new ThreadStart(this.DisplayPointMapping2Axis));
						}
						else
						{
							this.m_threadProcessMapping = new Thread(new ThreadStart(this.ProcessMapping2Axis));
							this.m_threadDisplayMapping = new Thread(new ThreadStart(this.DisplayMapping2Axis));
						}
					}
					else if (this.rbtn_map3Axis.Checked)
					{
						this.m_mappingData.m_dataType = Constants.DATA_TYPE.MAPPING_3D;
						this.m_mappingData.m_dMapStepXY = this.m_dMapStepXY;
						this.m_mappingData.m_dMapStepZ = this.m_dMapStepZ;
						this.m_mappingData.m_iMapSizeX = this.m_iMapSizeX;
						this.m_mappingData.m_iMapSizeY = this.m_iMapSizeY;
						this.m_mappingData.m_iMapSizeZ = this.m_iMapSizeZ;
						this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.PEAK;
						ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								dateTime = dateTime.AddSeconds(((double)(this.m_sysParam.m_andorEM.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + 0.5 * (double)this.m_iMapSizeY) * (double)this.m_iMapSizeZ);
							}
						}
						else
						{
							dateTime = dateTime.AddSeconds(((double)(this.m_sysParam.m_andorIdus.m_fKineticCycle * (float)this.m_iMapSizeX * (float)this.m_iMapSizeY) + 0.5 * (double)this.m_iMapSizeY) * (double)this.m_iMapSizeZ);
						}
						this.pbar_progress.Maximum = this.m_iMapSizeZ;
						this.pbar_progress.Value = 0;
						this.vScrollBar_mapDepth.ValueChanged -= this.vScrollBar_mapDepth_ValueChanged;
						this.vScrollBar_mapDepth.Minimum = 0;
						this.vScrollBar_mapDepth.Maximum = this.m_iMapSizeZ - 1;
						this.vScrollBar_mapDepth.Value = 0;
						this.vScrollBar_mapDepth.ValueChanged += this.vScrollBar_mapDepth_ValueChanged;
						if (this.ckb_pointMapping.Checked)
						{
							this.m_threadProcessMapping = new Thread(new ThreadStart(this.ProcessPointMapping3Axis));
							this.m_threadDisplayMapping = new Thread(new ThreadStart(this.DisplayPointMapping3Axis));
						}
						else
						{
							this.m_threadProcessMapping = new Thread(new ThreadStart(this.ProcessMapping3Axis));
							this.m_threadDisplayMapping = new Thread(new ThreadStart(this.DisplayMapping3Axis));
						}
					}
					this.m_mappingData.SetXAxisData(this.m_dMapXAxisData);
					this.m_mappingData.SetSysParam(this.m_sysParam);
					this.m_mappingData.UpdateData();
					this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					this.SetZeroPointCrosshair();
					this.m_selectedIntensityPoint = new IntensityPoint(0.0, 0.0, 0.0, default(Color));
					for (int i = 0; i < 3; i++)
					{
						this.m_listMapRoiViewControl[i].SetRoi(this, this.m_mappingData, ref this.m_listMapRoiViewControl, ref this.m_mappingData.m_listRois, i);
						this.m_listMapRoiViewControl[i].EnableEvent(false);
					}
					if (this.m_bmpMapOpticalImage != null)
					{
						this.m_mappingData.m_bmpOrg = (Bitmap)this.m_bmpMapOpticalImage.Clone();
					}
					this.m_mappingData.m_rectMapArea = new RectangleF(this.m_rectCurrentMapArea.Location, this.m_rectCurrentMapArea.Size);
					this.UpdateMapOpticalImage();
					this.m_iPointCount = 0;
					this.m_iLineCount = 0;
					this.m_iDepthCount = 1;
					LineSeriesCursor lineSeriesCursor = this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0];
					lineSeriesCursor.PositionChanged -= this.map_cursor_PositionChanged;
					lineSeriesCursor.ValueAtXAxis = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapCrosshairPos];
					lineSeriesCursor.PositionChanged += this.map_cursor_PositionChanged;
					Band band = this.chart_mapSingleSpectrum.ViewXY.Bands[0];
					band.ValuesChanged -= this.map_band_ValuesChanged;
					band.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
					band.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
					band.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
					band.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
					band.ValuesChanged += this.map_band_ValuesChanged;
					Band band2 = this.chart_mapAccumSpectrum.ViewXY.Bands[0];
					band2.ValuesChanged -= this.map_band_ValuesChanged;
					band2.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
					band2.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
					band2.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
					band2.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
					band2.ValuesChanged += this.map_band_ValuesChanged;
					for (int j = 0; j < this.m_mappingData.m_listRois.Count; j++)
					{
						Band bandSingle = this.chart_mapSingleSpectrum.ViewXY.Bands[j + 1];
						bandSingle.ValuesChanged -= this.map_band_ValuesChanged;
						bandSingle.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						bandSingle.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						if (bandSingle.ValueBegin == (double)this.m_iMapWindowStart && bandSingle.ValueEnd == (double)this.m_iMapWindowEnd)
						{
							bandSingle.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
							bandSingle.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
						}
						else
						{
							bandSingle.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iStartIdx];
							bandSingle.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iEndIdx];
						}
						bandSingle.ValuesChanged += this.map_band_ValuesChanged;
						Band bandAccum = this.chart_mapAccumSpectrum.ViewXY.Bands[j + 1];
						bandAccum.ValuesChanged -= this.map_band_ValuesChanged;
						bandAccum.MinLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[0];
						bandAccum.MaxLimit = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_spectrumData.m_dXAxisData.Length - 1];
						if (bandSingle.ValueBegin == (double)this.m_iMapWindowStart && bandSingle.ValueEnd == (double)this.m_iMapWindowEnd)
						{
							bandAccum.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowStart];
							bandAccum.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_iMapWindowEnd];
						}
						else
						{
							bandAccum.ValueBegin = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iStartIdx];
							bandAccum.ValueEnd = this.m_mappingData.m_spectrumData.m_dXAxisData[this.m_mappingData.m_listRois[j].m_iEndIdx];
						}
						bandAccum.ValuesChanged += this.map_band_ValuesChanged;
					}
					this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].ValueChanged -= this.map_constantLine_ValueChanged;
					this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = double.MaxValue;
					this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].ValueChanged += this.map_constantLine_ValueChanged;
					this.lb_mapDurationTime.Text = string.Concat(new string[]
					{
						"Estimated Duration\n",
						dateTime.Hour.ToString(),
						"h ",
						dateTime.Minute.ToString(),
						"m ",
						dateTime.Second.ToString(),
						"s "
					});
					this.tile_mapStart.Text = "Stop";
					this.tabControl_mainArea.SelectedIndex = 1;
					this.lb_status.Text = "Now Mapping.";
					this.pn_mappingAreaSetting.Enabled = false;
					this.pn_mappingDataSetting.Enabled = true;
					this.pn_mappingRoiColorSetting.Enabled = true;
					this.vScrollBar_mapDepth.Enabled = false;
					this.m_bIsProcessMapping = true;
					this.m_bIsMappingDone = false;
					this.m_bIsDisplayMappingDone = false;
					this.m_bEnableDisplayMapping = false;
					this.m_mappingStatus = Constants.MAPPING_STATUS.POSITION_INITIALIZING;
					this.m_mappingData.m_acqTime = DateTime.Now;
					this.m_threadProcessMapping.IsBackground = true;
					this.m_threadDisplayMapping.IsBackground = true;
					this.m_threadProcessMapping.Start();
					this.m_threadDisplayMapping.Start();
				}
				else
				{
					this.UpdateLog("Mapping stop");
					this.m_bIsProcessMapping = false;
					this.m_stageControl.Stop();
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AbortAcquisition();
						}
					}
					else
					{
						this.m_andorIdusControl.AbortAcquisition();
					}
					this.UpdateStatus("Mapping Stop...", true);
					while (!this.m_bIsMappingDone)
					{
						Constants.Delay(1);
					}
					this.m_stageControl.SetVelocity(this.m_stageControl.m_dXAxisVelocity, this.m_stageControl.m_dYAxisVelocity, this.m_stageControl.m_dZAxisVelocity);
					this.m_stageControl.MoveAbsoluteSingle(1, this.m_dOriginPosX, true);
					this.m_stageControl.MoveAbsoluteSingle(2, this.m_dOriginPosY, true);
					this.m_stageControl.MoveRelativeSingle(1, this.m_stageControl.m_dBacklash, true);
					this.m_stageControl.MoveRelativeSingle(1, -this.m_stageControl.m_dBacklash, true);
					this.m_stageControl.MoveRelativeSingle(2, this.m_stageControl.m_dBacklash, true);
					this.m_stageControl.MoveRelativeSingle(2, -this.m_stageControl.m_dBacklash, true);
					this.m_mappingData.m_listMapSpectrum.Clear();
					this.m_iLineCount = 0;
					this.tile_mapStart.Text = "Start Mapping";
					this.lb_status.Text = "Stopped Mapping.";
					this.pn_mappingAreaSetting.Enabled = true;
					this.pn_mappingDataSetting.Enabled = false;
					this.pn_mappingRoiColorSetting.Enabled = false;
					for (int k = 0; k < 3; k++)
					{
						this.m_listMapRoiViewControl[k].EnableEvent(true);
					}
					this.UpdateStatus("Mapping Stop...", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
			this.tile_mapStart.Click += this.tile_mapStart_Click;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0004873C File Offset: 0x0004693C
		private void rbtn_map2Axis_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_map2Axis.Checked)
			{
				this.tbx_mapSizeZ.Enabled = false;
				this.tbx_mapStepZ.Enabled = false;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00048763 File Offset: 0x00046963
		private void rbtn_map3Axis_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_map3Axis.Checked)
			{
				this.tbx_mapSizeZ.Enabled = true;
				this.tbx_mapStepZ.Enabled = true;
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00008A84 File Offset: 0x00006C84
		private void ckb_previewMapArea_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0004878C File Offset: 0x0004698C
		private void btn_captureOpticalImage_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Capture optical image");
			try
			{
				this.m_bmpMapOpticalImage = (Bitmap)this.m_bmpOpticalImage.Clone();
				this.m_rectCurrentMapArea = new RectangleF(this.m_rectDisplayMapArea.Location, this.m_rectDisplayMapArea.Size);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00048814 File Offset: 0x00046A14
		private void tbx_mapSizeX_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Application.DoEvents();
				int.TryParse(this.tbx_mapSizeX.Text, out this.m_iMapSizeX);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00048878 File Offset: 0x00046A78
		private void tbx_mapSizeY_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Application.DoEvents();
				int.TryParse(this.tbx_mapSizeY.Text, out this.m_iMapSizeY);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x000488DC File Offset: 0x00046ADC
		private void tbx_mapSizeZ_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Application.DoEvents();
				int.TryParse(this.tbx_mapSizeZ.Text, out this.m_iMapSizeZ);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00048940 File Offset: 0x00046B40
		private void tbx_mapStepXY_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Application.DoEvents();
				double.TryParse(this.tbx_mapStepXY.Text, out this.m_dMapStepXY);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000489A4 File Offset: 0x00046BA4
		private void tbx_mapStepZ_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Application.DoEvents();
				double.TryParse(this.tbx_mapStepZ.Text, out this.m_dMapStepZ);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00048A08 File Offset: 0x00046C08
		private void cbx_mapDataTarget_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change mapping data target");
			try
			{
				switch (this.cbx_mapDataTarget.SelectedIndex)
				{
				case 0:
					this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.PEAK;
					break;
				case 1:
					this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.FWHM;
					break;
				case 2:
					this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.INTEGRAL;
					break;
				case 3:
					this.m_mappingData.m_mapDataTarget = Constants.MAPDATA_TARGET.WAVELENGTH;
					break;
				}
				for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
				{
					this.m_listMapRoiViewControl[i].UpdateMapData(this.m_mappingData.m_mapDataTarget, 0);
				}
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapMergedImage();
				this.cbx_roiList_SelectedIndexChanged(null, null);
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00048AFC File Offset: 0x00046CFC
		private void ckb_arithmetic_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Show mapping arithmetic result");
			try
			{
				this.m_mappingData.m_arithmeticParam.m_bIsDisplay = this.ckb_arithmetic.Checked;
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapMergedImage();
				this.UpdateMapArithmeticResult();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00048B7C File Offset: 0x00046D7C
		private void cbx_arithmeticRoi1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_mappingData.m_arithmeticParam.m_iROI1 = this.cbx_arithmeticRoi1.SelectedIndex;
				if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
				{
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
					this.UpdateMapArithmeticResult();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00048C04 File Offset: 0x00046E04
		private void cbx_arithmeticRoi2_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_mappingData.m_arithmeticParam.m_iROI2 = this.cbx_arithmeticRoi2.SelectedIndex;
				if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
				{
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
					this.UpdateMapArithmeticResult();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00048C8C File Offset: 0x00046E8C
		private void cbx_arithmeticOperator_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_mappingData.m_arithmeticParam.m_operator = (Constants.OPERATOR)this.cbx_arithmeticOperator.SelectedIndex;
				if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
				{
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
					this.UpdateMapArithmeticResult();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00048D14 File Offset: 0x00046F14
		private void cbx_roiList_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				this.tbar_intensityMin.ValueChanged -= this.tbar_intensityMin_ValueChanged;
				this.tbar_intensityMax.ValueChanged -= this.tbar_intensityMax_ValueChanged;
				this.numUpDown_intensityMin.ValueChanged -= this.numUpDown_intensityMin_ValueChanged;
				this.numUpDown_intensityMax.ValueChanged -= this.numUpDown_intensityMax_ValueChanged;
				this.ckb_crosshairVisible.CheckedChanged -= this.ckb_crosshairVisible_CheckedChanged;
				if (iSelectedIndex == 0)
				{
					this.btn_minColor.BackColor = this.m_mapMergedMinColor;
					this.btn_maxColor.BackColor = this.m_mapMergedMaxColor;
					this.btn_crosshairColor.BackColor = this.m_mapMergedCrosshairColor;
					this.tbar_intensityMin.Enabled = false;
					this.tbar_intensityMax.Enabled = false;
					this.numUpDown_intensityMin.Enabled = false;
					this.numUpDown_intensityMax.Enabled = false;
					this.ckb_crosshairVisible.Checked = this.m_bIsMapCrosshairVisible;
				}
				else
				{
					iSelectedIndex--;
					this.btn_minColor.BackColor = this.m_mappingData.m_listRois[iSelectedIndex].m_minColor;
					this.btn_maxColor.BackColor = this.m_mappingData.m_listRois[iSelectedIndex].m_maxColor;
					this.btn_crosshairColor.BackColor = this.m_mappingData.m_listRois[iSelectedIndex].m_crosshairColor;
					this.ckb_crosshairVisible.Checked = this.m_mappingData.m_listRois[iSelectedIndex].m_bIsCrosshairVisible;
					switch (this.m_mappingData.m_mapDataTarget)
					{
					case Constants.MAPDATA_TARGET.PEAK:
						this.tbar_intensityMin.Minimum = 0;
						this.tbar_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxPeak;
						this.tbar_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak;
						this.tbar_intensityMax.Minimum = 0;
						this.tbar_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxPeak;
						this.tbar_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak;
						this.numUpDown_intensityMin.Minimum = 0m;
						this.numUpDown_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxPeak;
						this.numUpDown_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak;
						this.numUpDown_intensityMax.Minimum = 0m;
						this.numUpDown_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxPeak;
						this.numUpDown_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak;
						break;
					case Constants.MAPDATA_TARGET.FWHM:
						this.tbar_intensityMin.Minimum = 0;
						this.tbar_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxFwhm;
						this.tbar_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm;
						this.tbar_intensityMax.Minimum = 0;
						this.tbar_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxFwhm;
						this.tbar_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm;
						this.numUpDown_intensityMin.Minimum = 0m;
						this.numUpDown_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxFwhm;
						this.numUpDown_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm;
						this.numUpDown_intensityMax.Minimum = 0m;
						this.numUpDown_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxFwhm;
						this.numUpDown_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm;
						break;
					case Constants.MAPDATA_TARGET.INTEGRAL:
						this.tbar_intensityMin.Minimum = 0;
						this.tbar_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxIntegral;
						this.tbar_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral;
						this.tbar_intensityMax.Minimum = 0;
						this.tbar_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxIntegral;
						this.tbar_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral;
						this.numUpDown_intensityMin.Minimum = 0m;
						this.numUpDown_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxIntegral;
						this.numUpDown_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral;
						this.numUpDown_intensityMax.Minimum = 0m;
						this.numUpDown_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxIntegral;
						this.numUpDown_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral;
						break;
					case Constants.MAPDATA_TARGET.WAVELENGTH:
						this.tbar_intensityMin.Minimum = 0;
						this.tbar_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxWavelength;
						this.tbar_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength;
						this.tbar_intensityMax.Minimum = 0;
						this.tbar_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxWavelength;
						this.tbar_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength;
						this.numUpDown_intensityMin.Minimum = 0m;
						this.numUpDown_intensityMin.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxWavelength;
						this.numUpDown_intensityMin.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength;
						this.numUpDown_intensityMax.Minimum = 0m;
						this.numUpDown_intensityMax.Maximum = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dOrgMaxWavelength;
						this.numUpDown_intensityMax.Value = (int)this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength;
						break;
					}
					this.tbar_intensityMin.Enabled = true;
					this.tbar_intensityMax.Enabled = true;
					this.numUpDown_intensityMin.Enabled = true;
					this.numUpDown_intensityMax.Enabled = true;
				}
				this.tbar_intensityMin.ValueChanged += this.tbar_intensityMin_ValueChanged;
				this.tbar_intensityMax.ValueChanged += this.tbar_intensityMax_ValueChanged;
				this.numUpDown_intensityMin.ValueChanged += this.numUpDown_intensityMin_ValueChanged;
				this.numUpDown_intensityMax.ValueChanged += this.numUpDown_intensityMax_ValueChanged;
				this.ckb_crosshairVisible.CheckedChanged += this.ckb_crosshairVisible_CheckedChanged;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00049534 File Offset: 0x00047734
		private void btn_crosshairColor_Click(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				ColorDialog dlg = new ColorDialog();
				dlg.SolidColorOnly = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					if (iSelectedIndex == 0)
					{
						this.m_mapMergedCrosshairColor = dlg.Color;
						this.btn_crosshairColor.BackColor = dlg.Color;
						this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[0].LineStyle.Color = dlg.Color;
						this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[1].LineStyle.Color = dlg.Color;
						this.chart_mapMergedImage.View3D.Rectangles[0].Fill.Material.DiffuseColor = Color.FromArgb(50, dlg.Color);
						this.chart_mapMergedImage.View3D.Rectangles[1].Fill.Material.DiffuseColor = Color.FromArgb(50, dlg.Color);
					}
					else
					{
						iSelectedIndex--;
						this.m_mappingData.m_listRois[iSelectedIndex].m_crosshairColor = dlg.Color;
						this.m_mappingData.m_listRois[iSelectedIndex].m_bIsCrosshairVisible = this.ckb_crosshairVisible.Checked;
						this.btn_crosshairColor.BackColor = dlg.Color;
						this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000496E4 File Offset: 0x000478E4
		private void btn_minColor_Click(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				ColorDialog dlg = new ColorDialog();
				dlg.SolidColorOnly = true;
				if (iSelectedIndex == 0)
				{
					dlg.Color = this.m_mapMergedMinColor;
				}
				else
				{
					dlg.Color = this.m_mappingData.m_listRois[iSelectedIndex - 1].m_minColor;
				}
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					if (iSelectedIndex == 0)
					{
						this.m_mapMergedMinColor = dlg.Color;
						this.btn_minColor.BackColor = dlg.Color;
						this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
						this.UpdateMapMergedImage();
					}
					else
					{
						iSelectedIndex--;
						this.m_mappingData.m_listRois[iSelectedIndex].m_minColor = dlg.Color;
						this.btn_minColor.BackColor = dlg.Color;
						this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000497EC File Offset: 0x000479EC
		private void btn_maxColor_Click(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				ColorDialog dlg = new ColorDialog();
				dlg.SolidColorOnly = true;
				if (iSelectedIndex == 0)
				{
					dlg.Color = this.m_mapMergedMaxColor;
				}
				else
				{
					dlg.Color = this.m_mappingData.m_listRois[iSelectedIndex - 1].m_maxColor;
				}
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					if (iSelectedIndex == 0)
					{
						this.m_mapMergedMaxColor = dlg.Color;
						this.btn_maxColor.BackColor = dlg.Color;
						this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
						this.UpdateMapMergedImage();
					}
					else
					{
						iSelectedIndex--;
						this.m_mappingData.m_listRois[iSelectedIndex].m_maxColor = dlg.Color;
						this.btn_maxColor.BackColor = dlg.Color;
						this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000498F4 File Offset: 0x00047AF4
		private void tbar_intensityMin_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				if (iSelectedIndex != 0)
				{
					iSelectedIndex--;
					int iMinValue = this.tbar_intensityMin.Value;
					int iMaxValue = this.tbar_intensityMax.Value;
					this.numUpDown_intensityMin.ValueChanged -= this.numUpDown_intensityMin_ValueChanged;
					this.numUpDown_intensityMin.Value = iMinValue;
					this.numUpDown_intensityMin.ValueChanged += this.numUpDown_intensityMin_ValueChanged;
					switch (this.m_mappingData.m_mapDataTarget)
					{
					case Constants.MAPDATA_TARGET.PEAK:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.FWHM:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.INTEGRAL:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.WAVELENGTH:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength = (double)iMaxValue;
						break;
					}
					this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00049ABC File Offset: 0x00047CBC
		private void tbar_intensityMax_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				if (iSelectedIndex != 0)
				{
					iSelectedIndex--;
					int iMinValue = this.tbar_intensityMin.Value;
					int iMaxValue = this.tbar_intensityMax.Value;
					this.numUpDown_intensityMax.ValueChanged -= this.numUpDown_intensityMax_ValueChanged;
					this.numUpDown_intensityMax.Value = iMaxValue;
					this.numUpDown_intensityMax.ValueChanged += this.numUpDown_intensityMax_ValueChanged;
					switch (this.m_mappingData.m_mapDataTarget)
					{
					case Constants.MAPDATA_TARGET.PEAK:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.FWHM:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.INTEGRAL:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral = (double)iMaxValue;
						break;
					case Constants.MAPDATA_TARGET.WAVELENGTH:
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength = (double)iMinValue;
						this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength = (double)iMaxValue;
						break;
					}
					this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00049C84 File Offset: 0x00047E84
		private void numUpDown_intensityMin_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				if (iSelectedIndex != 0)
				{
					iSelectedIndex--;
					int iMinValue = Convert.ToInt32(this.numUpDown_intensityMin.Value);
					if (iMinValue < Convert.ToInt32(this.numUpDown_intensityMax.Value))
					{
						int iMaxValue = Convert.ToInt32(this.numUpDown_intensityMax.Value);
						if (iMaxValue > Convert.ToInt32(this.numUpDown_intensityMin.Value))
						{
							this.tbar_intensityMin.ValueChanged -= this.tbar_intensityMin_ValueChanged;
							this.tbar_intensityMin.Value = iMinValue;
							this.tbar_intensityMin.ValueChanged += this.tbar_intensityMin_ValueChanged;
							switch (this.m_mappingData.m_mapDataTarget)
							{
							case Constants.MAPDATA_TARGET.PEAK:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.FWHM:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.INTEGRAL:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.WAVELENGTH:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength = (double)iMaxValue;
								break;
							}
							this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00049E80 File Offset: 0x00048080
		private void numUpDown_intensityMax_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				if (iSelectedIndex != 0)
				{
					iSelectedIndex--;
					int iMinValue = Convert.ToInt32(this.numUpDown_intensityMin.Value);
					if (iMinValue < Convert.ToInt32(this.numUpDown_intensityMax.Value))
					{
						int iMaxValue = Convert.ToInt32(this.numUpDown_intensityMax.Value);
						if (iMaxValue > Convert.ToInt32(this.numUpDown_intensityMin.Value))
						{
							this.tbar_intensityMax.ValueChanged -= this.tbar_intensityMax_ValueChanged;
							this.tbar_intensityMax.Value = iMinValue;
							this.tbar_intensityMax.ValueChanged += this.tbar_intensityMax_ValueChanged;
							switch (this.m_mappingData.m_mapDataTarget)
							{
							case Constants.MAPDATA_TARGET.PEAK:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinPeak = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxPeak = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.FWHM:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinFwhm = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxFwhm = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.INTEGRAL:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinIntegral = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxIntegral = (double)iMaxValue;
								break;
							case Constants.MAPDATA_TARGET.WAVELENGTH:
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMinWavelength = (double)iMinValue;
								this.m_mappingData.m_listRois[iSelectedIndex].m_dMaxWavelength = (double)iMaxValue;
								break;
							}
							this.m_listMapRoiViewControl[iSelectedIndex].UpdateROI();
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0004A07C File Offset: 0x0004827C
		private void ckb_mapFindPeak_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Find peak - mapping");
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					this.m_mappingData.m_analysisParam.m_bEnableFindPeak = this.ckb_mapFindPeak.Checked;
					this.m_mappingData.m_analysisParam.m_iMaxPeakCount = Convert.ToInt32(this.numUpDown_mapPeakCount.Value);
					if (this.m_mappingData.m_analysisParam.m_bEnableFindPeak)
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
					}
					else
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					}
					this.UpdateMapSingleChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0004A154 File Offset: 0x00048354
		private void numUpDown_mapPeakCount_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change peak count - mapping");
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					if (this.m_mappingData.m_analysisParam.m_bEnableFindPeak)
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
						this.m_mappingData.m_analysisParam.m_iMaxPeakCount = Convert.ToInt32(this.numUpDown_mapPeakCount.Value);
						this.UpdateMapSingleChart();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0004A208 File Offset: 0x00048408
		private void btn_mapBackSub_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Set background subtraction - mapping");
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					if (MessageBox.Show("If the background is removed, the original data is not preserved.", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						this.UpdateStatus("Background subtraction...", true);
						this.m_mappingData.m_analysisParam.m_bEnableBackSub = true;
						this.m_mappingData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_mapBackSubPolyOrder.Value);
						for (int i = 0; i < this.m_mappingData.m_listMapSpectrum.Count; i++)
						{
							this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[i]);
							this.m_mappingData.m_spectrumData.BackgroundSubtraction(this.m_mappingData.m_analysisParam);
							this.m_mappingData.m_listMapSpectrum[i] = this.m_mappingData.m_spectrumData.m_dCorrectedYAxisData;
							this.UpdateProgress(this.m_mappingData.m_listMapSpectrum.Count, i + 1);
						}
						int iSelectedSpectrumIndex = this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
						this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iSelectedSpectrumIndex]);
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
						this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = 0.0;
						this.UpdateMapSingleChart();
						this.UpdateMapAccumChart();
						this.ckb_mapBackSub.CheckedChanged -= this.ckb_mapBackSub_CheckedChanged;
						this.ckb_mapBackSub.Checked = false;
						this.ckb_mapBackSub.CheckedChanged += this.ckb_mapBackSub_CheckedChanged;
						this.m_mappingData.m_analysisParam.m_bEnableBackSub = false;
						this.UpdateStatus("Done...", false);
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Done...", false);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0004A448 File Offset: 0x00048648
		private void ckb_mapBackSub_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Preview background - mapping");
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					this.m_mappingData.m_analysisParam.m_bEnableBackSub = this.ckb_mapBackSub.Checked;
					this.m_mappingData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_mapBackSubPolyOrder.Value);
					if (this.m_mappingData.m_analysisParam.m_bEnableBackSub)
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
					}
					else
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					}
					this.UpdateMapSingleChart();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0004A520 File Offset: 0x00048720
		private void numUpDown_mapBackSubPolyOrder_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateLog("Change background subtraction polynomial order");
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					this.m_mappingData.m_analysisParam.m_iBackSubPolyOrder = Convert.ToInt32(this.numUpDown_mapBackSubPolyOrder.Value);
					if (this.m_mappingData.m_analysisParam.m_bEnableBackSub)
					{
						this.m_mapChartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
						this.UpdateMapSingleChart();
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0004A5D4 File Offset: 0x000487D4
		private void vScrollBar_mapDepth_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedPosZ = this.vScrollBar_mapDepth.Value;
				this.m_iSelectedPosZ = iSelectedPosZ;
				int iSelectedSpectrumIndex = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * this.m_iSelectedPosZ + this.m_iSelectedPosY * this.m_mappingData.m_iMapSizeX + this.m_iSelectedPosX;
				this.m_mappingData.m_spectrumData.SetYAxisData(this.m_mappingData.m_listMapSpectrum[iSelectedSpectrumIndex]);
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapSingleChart();
				this.UpdateMapAccumChart();
				this.UpdateMapROIImage(iSelectedPosZ);
				this.UpdateMapMergedImage();
				if (this.m_mappingData.m_arithmeticParam.m_bIsDisplay)
				{
					this.UpdateMapArithmeticResult();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0004A6C0 File Offset: 0x000488C0
		private void chart_mapMergedImage_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.chart_mapMergedImage.ActiveView == ActiveView.View3D && e.Button == MouseButtons.Left)
				{
					this.chart_mapMergedImage.View3D.Camera.RotationX = 30.0;
					this.chart_mapMergedImage.View3D.Camera.RotationY = -20.0;
					this.chart_mapMergedImage.View3D.Camera.RotationZ = 0.0;
					this.chart_mapMergedImage.View3D.Camera.Target = new PointFloatXYZ(0f, 0f, 0f);
					this.chart_mapMergedImage.View3D.Dimensions.X = 150f;
					this.chart_mapMergedImage.View3D.Dimensions.Z = 150f;
					this.chart_mapMergedImage.View3D.Camera.ViewDistance = 180.0;
					if (this.ckb_stackView.Checked)
					{
						if ((float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY < 1f)
						{
							double dRatio = (double)this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_dMapStepXY / ((double)this.m_mappingData.m_iMapSizeZ * this.m_mappingData.m_dMapStepZ);
							dRatio = 150.0 / dRatio;
						}
						else
						{
							double dRatio = (double)this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_dMapStepXY / ((double)this.m_mappingData.m_iMapSizeZ * this.m_mappingData.m_dMapStepZ);
							dRatio = 150.0 / dRatio;
						}
						this.chart_mapMergedImage.View3D.Dimensions.Y = 100f;
					}
					else
					{
						this.chart_mapMergedImage.View3D.Dimensions.Y = 100f;
					}
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0004A904 File Offset: 0x00048B04
		private void chart_mapMergedImage_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				if (e.Button == MouseButtons.Left)
				{
					if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
					{
						if (this.chart_mapMergedImage.ViewXY.IntensityGridSeries != null && this.chart_mapMergedImage.ViewXY.IntensityGridSeries.Count != 0)
						{
							this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].TraceMouseCell = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0004A9C0 File Offset: 0x00048BC0
		private void chart_mapMergedImage_MouseLeave(object sender, EventArgs e)
		{
			try
			{
				if (this.chart_mapMergedImage.ViewXY.IntensityGridSeries != null && this.chart_mapMergedImage.ViewXY.IntensityGridSeries.Count != 0)
				{
					this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0004AA4C File Offset: 0x00048C4C
		private void chart_mapMergedImage_MouseUp(object sender, MouseEventArgs e)
		{
			try
			{
				if (e.Button == MouseButtons.Left && this.chart_mapMergedImage.ViewXY.IntensityGridSeries != null && this.chart_mapMergedImage.ViewXY.IntensityGridSeries.Count != 0)
				{
					this.chart_mapMergedImage.ViewXY.IntensityGridSeries[0].TraceMouseCell = false;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0004AAE4 File Offset: 0x00048CE4
		private void btn_mergedImageSave_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_mapMergedImage.SaveToFile(dlg.FileName);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0004AB24 File Offset: 0x00048D24
		private void rbtn_mergedImage2dView_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_mergedImage2dView.Checked)
			{
				this.chart_mapMergedImage.ActiveView = ActiveView.ViewXY;
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0004AB3F File Offset: 0x00048D3F
		private void rbtn_mergedImage3dView_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_mergedImage3dView.Checked)
			{
				this.chart_mapMergedImage.ActiveView = ActiveView.View3D;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0004AB5C File Offset: 0x00048D5C
		private void ckb_stackView_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.m_mappingData.m_listMapSpectrum != null && this.m_mappingData.m_listMapSpectrum.Count != 0)
				{
					if (this.ckb_stackView.Checked)
					{
						for (int i = 0; i < this.m_listMapRoiViewControl.Count; i++)
						{
							this.m_listMapRoiViewControl[i].CreateSurfacePoints();
						}
						this.chart_mapMergedImage.ActiveView = ActiveView.View3D;
						this.rbtn_mergedImage2dView.Enabled = false;
						this.rbtn_mergedImage3dView.Enabled = false;
						if ((float)this.m_mappingData.m_iMapSizeX / (float)this.m_mappingData.m_iMapSizeY < 1f)
						{
							double dRatio = (double)this.m_mappingData.m_iMapSizeY * this.m_mappingData.m_dMapStepXY / ((double)this.m_mappingData.m_iMapSizeZ * this.m_mappingData.m_dMapStepZ);
							dRatio = 150.0 / dRatio;
						}
						else
						{
							double dRatio = (double)this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_dMapStepXY / ((double)this.m_mappingData.m_iMapSizeZ * this.m_mappingData.m_dMapStepZ);
							dRatio = 150.0 / dRatio;
						}
						this.chart_mapMergedImage.View3D.Dimensions.Y = 100f;
						this.chart_mapMergedImage.View3D.WallOnBack.Visible = false;
						this.chart_mapMergedImage.View3D.WallOnBottom.Visible = false;
						this.chart_mapMergedImage.View3D.WallOnFront.Visible = false;
						this.chart_mapMergedImage.View3D.WallOnLeft.Visible = false;
						this.chart_mapMergedImage.View3D.WallOnRight.Visible = false;
						this.chart_mapMergedImage.View3D.WallOnTop.Visible = false;
					}
					else
					{
						this.rbtn_mergedImage2dView.Enabled = true;
						this.rbtn_mergedImage3dView.Enabled = true;
						if (this.rbtn_mergedImage2dView.Checked)
						{
							this.chart_mapMergedImage.ActiveView = ActiveView.ViewXY;
						}
						else if (this.rbtn_mergedImage3dView.Checked)
						{
							this.chart_mapMergedImage.ActiveView = ActiveView.View3D;
						}
						this.chart_mapMergedImage.View3D.Dimensions.Y = 100f;
						this.chart_mapMergedImage.View3D.WallOnBack.Visible = true;
						this.chart_mapMergedImage.View3D.WallOnBottom.Visible = true;
						this.chart_mapMergedImage.View3D.WallOnFront.Visible = true;
						this.chart_mapMergedImage.View3D.WallOnLeft.Visible = true;
						this.chart_mapMergedImage.View3D.WallOnRight.Visible = true;
						this.chart_mapMergedImage.View3D.WallOnTop.Visible = true;
					}
					this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
					this.UpdateMapMergedImage();
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0004AE70 File Offset: 0x00049070
		private void btn_mergedImageCopyToClipboard_Click(object sender, EventArgs e)
		{
			this.chart_mapMergedImage.CopyToClipboard();
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0004AE80 File Offset: 0x00049080
		private void btn_mergedImageSaveTargetData_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_mapMergedImage.SaveToFile(dlg.FileName);
				FileStream fileStreamTargetData = new FileStream(dlg.FileName.Substring(0, dlg.FileName.Length - 4) + "_ArithmeticData_" + this.m_mappingData.m_mapDataTarget.ToString() + ".csv", FileMode.Create, FileAccess.Write);
				StreamWriter streamWriterTargetData = new StreamWriter(fileStreamTargetData);
				string strDelimiter = ",";
				switch (this.m_mappingData.m_mapDataTarget)
				{
				case Constants.MAPDATA_TARGET.PEAK:
					for (int z = 0; z < this.m_mappingData.m_iMapSizeZ; z++)
					{
						for (int y = 0; y < this.m_mappingData.m_iMapSizeY; y++)
						{
							for (int x = 0; x < this.m_mappingData.m_iMapSizeX; x++)
							{
								int iIdx = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * z + this.m_mappingData.m_iMapSizeX * y + x;
								double dPeak = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx].m_dPeak;
								double dB = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx].m_dPeak;
								streamWriterTargetData.Write((dPeak + dB).ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.FWHM:
					for (int z2 = 0; z2 < this.m_mappingData.m_iMapSizeZ; z2++)
					{
						for (int y2 = 0; y2 < this.m_mappingData.m_iMapSizeY; y2++)
						{
							for (int x2 = 0; x2 < this.m_mappingData.m_iMapSizeX; x2++)
							{
								int iIdx2 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * z2 + this.m_mappingData.m_iMapSizeX * y2 + x2;
								double dFwhm = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx2].m_dFwhm;
								double dB = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx2].m_dFwhm;
								streamWriterTargetData.Write((dFwhm + dB).ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.INTEGRAL:
					for (int z3 = 0; z3 < this.m_mappingData.m_iMapSizeZ; z3++)
					{
						for (int y3 = 0; y3 < this.m_mappingData.m_iMapSizeY; y3++)
						{
							for (int x3 = 0; x3 < this.m_mappingData.m_iMapSizeX; x3++)
							{
								int iIdx3 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * z3 + this.m_mappingData.m_iMapSizeX * y3 + x3;
								double dIntegral = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx3].m_dIntegral;
								double dB = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx3].m_dIntegral;
								streamWriterTargetData.Write((dIntegral + dB).ToString() + strDelimiter);
							}
							streamWriterTargetData.WriteLine();
						}
					}
					break;
				case Constants.MAPDATA_TARGET.WAVELENGTH:
					for (int z4 = 0; z4 < this.m_mappingData.m_iMapSizeZ; z4++)
					{
						for (int y4 = 0; y4 < this.m_mappingData.m_iMapSizeY; y4++)
						{
							for (int x4 = 0; x4 < this.m_mappingData.m_iMapSizeX; x4++)
							{
								int iIdx4 = this.m_mappingData.m_iMapSizeX * this.m_mappingData.m_iMapSizeY * z4 + this.m_mappingData.m_iMapSizeX * y4 + x4;
								double dWavelength = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI1].m_data[iIdx4].m_dWavelength;
								double dB = this.m_mappingData.m_listRois[this.m_mappingData.m_arithmeticParam.m_iROI2].m_data[iIdx4].m_dWavelength;
								streamWriterTargetData.Write((dWavelength + dB).ToString() + strDelimiter);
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

		// Token: 0x06000324 RID: 804 RVA: 0x0004B37C File Offset: 0x0004957C
		private void chart_mapSingleSpectrum_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.chart_mapSingleSpectrum.ViewXY.IsMouseOverGraphArea(e.X, e.Y))
				{
					if (e.Button == MouseButtons.Left)
					{
						double dXValue = 0.0;
						this.chart_mapSingleSpectrum.ViewXY.XAxes[0].CoordToValue(e.X, out dXValue, true, true);
						this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = dXValue;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0004B440 File Offset: 0x00049640
		private void chart_mapAccumSpectrum_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (this.m_mappingData == null || this.m_mappingData.m_listMapSpectrum == null || this.m_mappingData.m_listMapSpectrum.Count == 0)
			{
				return;
			}
			try
			{
				if (this.chart_mapAccumSpectrum.ViewXY.IsMouseOverGraphArea(e.X, e.Y))
				{
					if (e.Button == MouseButtons.Left)
					{
						double dYValue = 0.0;
						this.chart_mapAccumSpectrum.ViewXY.YAxes[0].CoordToValue((float)e.Y, out dYValue, true);
						this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Value = dYValue;
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0004B52C File Offset: 0x0004972C
		private void tbar_intensityMin_MouseUp(object sender, MouseEventArgs e)
		{
			try
			{
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapMergedImage();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0004B580 File Offset: 0x00049780
		private void tbar_intensityMax_MouseUp(object sender, MouseEventArgs e)
		{
			try
			{
				this.m_mapImageUpdateType = MainForm.MAP_IMAGE_UPDATE_TYPE.IMAGE;
				this.UpdateMapMergedImage();
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00008A84 File Offset: 0x00006C84
		private void btn_opticalImageZoomInOut_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0004B5D4 File Offset: 0x000497D4
		private void btn_opticalImageSaveImage_Click(object sender, EventArgs e)
		{
			if (this.m_mappingData.m_bmpOrg != null)
			{
				SaveFileDialog dlg = new SaveFileDialog();
				dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
				dlg.AddExtension = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					switch (dlg.FilterIndex)
					{
					case 1:
						this.m_mappingData.m_bmpOrg.Save(dlg.FileName, ImageFormat.Png);
						return;
					case 2:
						this.m_mappingData.m_bmpOrg.Save(dlg.FileName, ImageFormat.Bmp);
						return;
					case 3:
						this.m_mappingData.m_bmpOrg.Save(dlg.FileName, ImageFormat.Jpeg);
						return;
					case 4:
						this.m_mappingData.m_bmpOrg.Save(dlg.FileName, ImageFormat.Tiff);
						return;
					case 5:
						this.m_mappingData.m_bmpOrg.Save(dlg.FileName, ImageFormat.Gif);
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0004B6C4 File Offset: 0x000498C4
		private void btn_opticalImageCopyToClipboard_Click(object sender, EventArgs e)
		{
			Clipboard.SetImage(this.m_mappingData.m_bmpOrg);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0004B6D8 File Offset: 0x000498D8
		private void btn_mapAccumChartSaveImage_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_mapAccumSpectrum.SaveToFile(dlg.FileName);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0004B718 File Offset: 0x00049918
		private void btn_mapSingleChartSaveImage_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "PNG (*.png)|*.png|BMP (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|TIFF (*.tif)|*.tif|GIF (*.gif)|*.gif";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.chart_mapSingleSpectrum.SaveToFile(dlg.FileName);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0004B758 File Offset: 0x00049958
		private void btn_mapSaveSingleSpectrum_Click(object sender, EventArgs e)
		{
			SaveFileDialog dlg = new SaveFileDialog();
			dlg.Filter = "RAON-Spec Spectrum File | *.rss";
			dlg.DefaultExt = "rss";
			dlg.AddExtension = true;
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				if (this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Points == null || this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].PointCount == 0)
				{
					MessageBox.Show("There is no data to save.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				this.m_mappingData.m_spectrumData.SaveData(dlg.FileName, null);
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0004B7F8 File Offset: 0x000499F8
		private void ckb_crosshairVisible_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				int iSelectedIndex = this.cbx_roiList.SelectedIndex;
				if (iSelectedIndex == 0)
				{
					this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[0].Visible = this.ckb_crosshairVisible.Checked;
					this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[1].Visible = this.ckb_crosshairVisible.Checked;
					this.chart_mapMergedImage.View3D.Rectangles[0].Visible = this.ckb_crosshairVisible.Checked;
					this.chart_mapMergedImage.View3D.Rectangles[1].Visible = this.ckb_crosshairVisible.Checked;
					this.m_bIsMapCrosshairVisible = this.ckb_crosshairVisible.Checked;
				}
				else
				{
					iSelectedIndex--;
					this.m_mappingData.m_listRois[iSelectedIndex].m_bIsCrosshairVisible = this.ckb_crosshairVisible.Checked;
					this.m_listMapRoiViewControl[iSelectedIndex].UpdateCrosshairPos(this.m_selectedIntensityPoint, this.m_iSelectedPosX, this.m_iSelectedPosY);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0004B950 File Offset: 0x00049B50
		private void LegendBox_CheckBoxStateChanged(object sender, CheckBoxStateChangedEventArgs e)
		{
			if (e.Series.GetType().Name == "Band")
			{
				Band band = e.Series as Band;
				for (int i = 0; i < this.chart_mapSingleSpectrum.ViewXY.Bands.Count; i++)
				{
					if (band.Title.Text == this.chart_mapSingleSpectrum.ViewXY.Bands[i].Title.Text)
					{
						band.Visible = e.IsChecked;
						this.chart_mapSingleSpectrum.ViewXY.Bands[i].Visible = e.IsChecked;
					}
				}
				return;
			}
			(e.Series as PointLineSeries).Visible = e.IsChecked;
			this.chart_mapSingleSpectrum.ViewXY.PointLineSeries[0].Visible = e.IsChecked;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0004BA40 File Offset: 0x00049C40
		private void ckb_showMapCrosshair_CheckedChanged(object sender, EventArgs e)
		{
			this.chart_mapAccumSpectrum.ViewXY.ConstantLines[0].Visible = this.ckb_showMapCrosshair.Checked;
			this.chart_mapSingleSpectrum.ViewXY.LineSeriesCursors[0].Visible = this.ckb_showMapCrosshair.Checked;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0004BA99 File Offset: 0x00049C99
		private void ckb_mapAreaManualSet_CheckedChanged(object sender, EventArgs e)
		{
			this.tbx_mapSizeX.Enabled = !this.ckb_mapAreaManualSet.Checked;
			this.tbx_mapSizeY.Enabled = !this.ckb_mapAreaManualSet.Checked;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0004BAD0 File Offset: 0x00049CD0
		internal void SetImageCCDCallBack(MightexCCDControl.ImageProperty frameProperty, uint pixelAvg, byte[] frameData)
		{
			try
			{
				Bitmap bmp = new Bitmap(frameProperty.Column / (frameProperty.Bin + 1), frameProperty.Row / (frameProperty.Bin + 1));
				BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadWrite, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
				IntPtr ptr = bmpData.Scan0;
				Marshal.Copy(frameData, 0, ptr, bmpData.Stride * bmpData.Height);
				bmp.UnlockBits(bmpData);
				if (!this.m_bIsCapturing)
				{
					this.UpdateOpticalImage((Bitmap)bmp.Clone());
				}
				this.m_bIsNewImageAcquired = true;
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0004BBA0 File Offset: 0x00049DA0
		internal void SetImageCCDCallBack(Bitmap bmp, bool bIsMirror, bool bIsFlip)
		{
			try
			{
				if (bmp != null)
				{
					Bitmap bmpSmall = new Bitmap(bmp.GetThumbnailImage(bmp.Width / 2, bmp.Height / 2, null, IntPtr.Zero));
					if (bIsMirror)
					{
						bmpSmall.RotateFlip(RotateFlipType.RotateNoneFlipX);
					}
					if (bIsFlip)
					{
						bmpSmall.RotateFlip(RotateFlipType.Rotate180FlipX);
					}
					this.UpdateOpticalImage((Bitmap)bmpSmall.Clone());
					this.m_bIsNewImageAcquired = true;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0004BC38 File Offset: 0x00049E38
		internal void OnEventImage()
		{
			try
			{
				if (this._bmp != null)
				{
					BitmapData bmpData = this._bmp.LockBits(new Rectangle(0, 0, this._bmp.Width, this._bmp.Height), ImageLockMode.WriteOnly, this._bmp.PixelFormat);
					Toupcam.FrameInfoV2 info = default(Toupcam.FrameInfoV2);
					this._toupCam.PullImageV2(bmpData.Scan0, 24, out info);
					this._bmp.UnlockBits(bmpData);
					Image<Bgr, byte> image = new Image<Bgr, byte>(this._bmp);
					Rectangle section = new Rectangle(new Point(this.m_sysParam.m_toupTek.m_imgControl._xStart, this.m_sysParam.m_toupTek.m_imgControl._yStart), new Size(this.m_sysParam.m_toupTek.m_imgControl._width, this.m_sysParam.m_toupTek.m_imgControl._height));
					image.ROI = section;
					Image<Bgr, byte> imgCrop = new Image<Bgr, byte>(section.Width, section.Height);
					image.CopyTo(imgCrop);
					image.ROI = Rectangle.Empty;
					if (!this.m_bIsCapturing)
					{
						this.UpdateOpticalImage(imgCrop.ToBitmap());
					}
					image.Dispose();
					imgCrop.Dispose();
					this.m_bIsNewImageAcquired = true;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0004BDC0 File Offset: 0x00049FC0
		private void UpdateOpticalImage(Bitmap bmpOpticalImage)
		{
			try
			{
				if (this.chart_opticalImage.InvokeRequired)
				{
					MainForm.delUpdateOpticalImage del = new MainForm.delUpdateOpticalImage(this.UpdateOpticalImage);
					this.chart_opticalImage.Invoke(del, new object[]
					{
						bmpOpticalImage
					});
				}
				else
				{
					this.chart_opticalImage.BeginUpdate();
					this.m_opticalImageAnnotation.AxisValuesBoundaries.SetValues((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2));
					this.chart_opticalImage.ViewXY.XAxes[0].SetRange((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 2));
					this.chart_opticalImage.ViewXY.YAxes[0].SetRange((double)(-(double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2), (double)(this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 2));
					this.chart_opticalImage.ViewXY.XAxes[1].SetRange(0.0, (double)bmpOpticalImage.Width);
					this.chart_opticalImage.ViewXY.YAxes[1].SetRange(0.0, (double)bmpOpticalImage.Height);
					Graphics graphics = Graphics.FromImage(bmpOpticalImage);
					Pen pen = new Pen(Color.OrangeRed);
					pen.Width = 1f;
					Font font = new Font(this.Font.Name, this.Font.Size * 2f, FontStyle.Bold);
					double dXPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / (double)bmpOpticalImage.Width;
					double dYPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / (double)bmpOpticalImage.Height;
					if (this.ckb_showLaserSpot.Checked)
					{
						Point ptTop = new Point(bmpOpticalImage.Width / 2, bmpOpticalImage.Height / 2 - 20);
						Point ptBottom = new Point(bmpOpticalImage.Width / 2, bmpOpticalImage.Height / 2 + 20);
						Point ptLeft = new Point(bmpOpticalImage.Width / 2 - 20, bmpOpticalImage.Height / 2);
						Point ptRight = new Point(bmpOpticalImage.Width / 2 + 20, bmpOpticalImage.Height / 2);
						graphics.DrawLine(pen, ptTop, ptBottom);
						graphics.DrawLine(pen, ptLeft, ptRight);
					}
					if (this.ckb_showLensInfo.Checked)
					{
						if (this.m_sysParam._imgCcdType == SysParam.IMG_CCD_TYPE.TOUPTEK)
						{
							font = new Font(this.Font.Name, this.Font.Size * (float)((double)bmpOpticalImage.Width / 300.0), FontStyle.Bold);
						}
						else
						{
							font = new Font(this.Font.Name, this.Font.Size * 2f, FontStyle.Bold);
						}
						graphics.DrawString(this.m_sysParam.m_lens.m_selectedLensInfo.m_strLensName, font, new SolidBrush(Color.Cyan), new PointF(10f, 10f));
						int iXGradation = this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / 8;
						int num = this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / 10;
						pen = new Pen(Color.Cyan);
						pen.Width = 2f;
						Rectangle rect = new Rectangle
						{
							X = (int)((double)bmpOpticalImage.Width - (double)bmpOpticalImage.Width * 0.08),
							Y = (int)((double)bmpOpticalImage.Height - (double)bmpOpticalImage.Height * 0.03),
							Width = (int)((double)iXGradation / dXPerPixel / 2.0),
							Height = (int)((double)bmpOpticalImage.Height * 0.01)
						};
						graphics.DrawRectangle(pen, rect);
						graphics.FillRectangle(new SolidBrush(Color.Cyan), rect);
						rect.X = (int)((double)bmpOpticalImage.Width - (double)bmpOpticalImage.Width * 0.08);
						rect.Y = (int)((double)bmpOpticalImage.Height - (double)bmpOpticalImage.Height * 0.07);
						font = new Font(this.Font.Name, this.Font.Size, FontStyle.Bold);
						if (this.m_sysParam._imgCcdType == SysParam.IMG_CCD_TYPE.TOUPTEK)
						{
							font = new Font(this.Font.Name, this.Font.Size * (float)((double)bmpOpticalImage.Width / 900.0), FontStyle.Bold);
						}
						else
						{
							font = new Font(this.Font.Name, this.Font.Size, FontStyle.Bold);
						}
						graphics.DrawString(Math.Round((double)iXGradation / 2.0, 2).ToString("F2") + " ㎛", font, new SolidBrush(Color.Cyan), new PointF((float)rect.X, (float)rect.Y));
					}
					if (this.ckbViewRange.Checked)
					{
						Graphics graphicsPreview = Graphics.FromImage(bmpOpticalImage);
						Pen penpreview = new Pen(Color.GreenYellow);
						switch (this.m_sysParam._imgCcdType)
						{
						case SysParam.IMG_CCD_TYPE.MIGHTEX:
							penpreview.Width = 2f;
							graphicsPreview.FillRectangle(new SolidBrush(Color.FromArgb(50, Color.Crimson)), (float)(this.m_sysParam.m_mightex.m_imgControl._rowSize / 2 - this.m_sysParam.m_mightex.m_imgControl._xStart) / 2f, (float)(this.m_sysParam.m_mightex.m_imgControl._columnSize / 2 - this.m_sysParam.m_mightex.m_imgControl._yStart) / 2f, (float)(2048 - this.m_sysParam.m_mightex.m_imgControl._rowSize) / 2f, (float)(1536 - this.m_sysParam.m_mightex.m_imgControl._columnSize) / 2f);
							break;
						case SysParam.IMG_CCD_TYPE.POINT_GREY:
						{
							penpreview.Width = 2f;
							float startY;
							if (this.m_sysParam.m_pointGrey.m_parameter.m_bIsFlip)
							{
								startY = (float)(this.m_sysParam.m_pointGrey.m_parameter._Format.height / 2U - (this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxHeight - this.m_sysParam.m_pointGrey.m_parameter._Format.height - this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY)) / 2f;
							}
							else
							{
								startY = (float)(this.m_sysParam.m_pointGrey.m_parameter._Format.height / 2U - this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY) / 2f;
							}
							float startX;
							if (this.m_sysParam.m_pointGrey.m_parameter.m_bIsMirror)
							{
								startX = (float)(this.m_sysParam.m_pointGrey.m_parameter._Format.width / 2U - (this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxWidth - this.m_sysParam.m_pointGrey.m_parameter._Format.width - this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX)) / 2f;
							}
							else
							{
								startX = (float)(this.m_sysParam.m_pointGrey.m_parameter._Format.width / 2U - this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX) / 2f;
							}
							graphicsPreview.FillRectangle(new SolidBrush(Color.FromArgb(50, Color.Crimson)), startX, startY, (float)(this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxWidth - this.m_sysParam.m_pointGrey.m_parameter._Format.width) / 2f, (float)(this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxHeight - this.m_sysParam.m_pointGrey.m_parameter._Format.height) / 2f);
							break;
						}
						case SysParam.IMG_CCD_TYPE.TOUPTEK:
							penpreview.Width = 2f;
							graphicsPreview.FillRectangle(new SolidBrush(Color.FromArgb(50, Color.Crimson)), (float)this.m_sysParam.m_toupTek.m_imgControl._width / 2f - (float)this.m_sysParam.m_toupTek.m_imgControl._xStart, (float)this.m_sysParam.m_toupTek.m_imgControl._height / 2f - (float)this.m_sysParam.m_toupTek.m_imgControl._yStart, (float)this.m_sysParam.m_toupTek.m_imgControl._maxWidth - (float)this.m_sysParam.m_toupTek.m_imgControl._width, (float)this.m_sysParam.m_toupTek.m_imgControl._maxHeight - (float)this.m_sysParam.m_toupTek.m_imgControl._height);
							break;
						}
					}
					if (this.tabControl_stageLensControl.SelectedIndex == 0)
					{
						if (this.m_ptLineStart.X != this.m_ptLineEnd.X || this.m_ptLineStart.Y != this.m_ptLineEnd.Y)
						{
							pen.Color = Color.Cyan;
							graphics.DrawLine(pen, this.m_ptLineStart, this.m_ptLineEnd);
							double dDistance = Math.Sqrt(Math.Pow((double)this.m_ptLineEnd.X * dXPerPixel - (double)this.m_ptLineStart.X * dXPerPixel, 2.0) + Math.Pow((double)this.m_ptLineEnd.Y * dYPerPixel - (double)this.m_ptLineStart.Y * dYPerPixel, 2.0));
							dDistance = Math.Round(dDistance, 2);
							if ((float)this.m_ptLineEnd.X + font.Size * (float)dDistance.ToString().Length > (float)bmpOpticalImage.Width)
							{
								if ((float)this.m_ptLineEnd.Y + font.Size > (float)bmpOpticalImage.Height)
								{
									graphics.DrawString(dDistance.ToString(), font, new SolidBrush(Color.Cyan), new PointF((float)this.m_ptLineEnd.X - font.Size * (float)dDistance.ToString().Length, (float)this.m_ptLineEnd.Y - font.Size));
								}
								else
								{
									graphics.DrawString(dDistance.ToString(), font, new SolidBrush(Color.Cyan), new PointF((float)this.m_ptLineEnd.X - font.Size * (float)dDistance.ToString().Length, (float)this.m_ptLineEnd.Y));
								}
							}
							else if ((float)this.m_ptLineEnd.Y + font.Size > (float)bmpOpticalImage.Height)
							{
								graphics.DrawString(dDistance.ToString(), font, new SolidBrush(Color.Cyan), new PointF((float)this.m_ptLineEnd.X, (float)this.m_ptLineEnd.Y - font.Size * 2f));
							}
							else
							{
								graphics.DrawString(dDistance.ToString(), font, new SolidBrush(Color.Cyan), new PointF((float)this.m_ptLineEnd.X, (float)this.m_ptLineEnd.Y));
							}
						}
					}
					else if (this.m_ptLineStart.X != this.m_ptLineEnd.X || this.m_ptLineStart.Y != this.m_ptLineEnd.Y)
					{
						graphics.DrawLine(pen, this.m_ptLineStart, this.m_ptLineEnd);
						double dDistance2 = (double)bmpOpticalImage.Width * ((double)this.m_iTargetLength / Math.Sqrt(Math.Pow((double)(this.m_ptLineEnd.X - this.m_ptLineStart.X), 2.0) + Math.Pow((double)(this.m_ptLineEnd.Y - this.m_ptLineStart.Y), 2.0)));
						dDistance2 = Math.Round(dDistance2, 2);
						this.tbx_newLensWidth.Text = ((int)dDistance2).ToString();
						dDistance2 = (double)bmpOpticalImage.Height * ((double)this.m_iTargetLength / Math.Sqrt(Math.Pow((double)(this.m_ptLineEnd.X - this.m_ptLineStart.X), 2.0) + Math.Pow((double)(this.m_ptLineEnd.Y - this.m_ptLineStart.Y), 2.0)));
						dDistance2 = Math.Round(dDistance2, 2);
						this.tbx_newLensHeight.Text = ((int)dDistance2).ToString();
					}
					float fWidth = (float)((double)this.m_iMapSizeX * this.m_dMapStepXY / dXPerPixel);
					float fHeight = (float)((double)this.m_iMapSizeY * this.m_dMapStepXY / dYPerPixel);
					float fX;
					float fY;
					if (this.ckb_mapAreaManualSet.Checked)
					{
						this.m_iMapSizeX = (int)((double)Math.Abs(this.m_ptLineEnd.X - this.m_ptLineStart.X) * dXPerPixel / this.m_dMapStepXY);
						this.m_iMapSizeY = (int)((double)Math.Abs(this.m_ptLineEnd.Y - this.m_ptLineStart.Y) * dYPerPixel / this.m_dMapStepXY);
						base.Invoke(new Action(delegate()
						{
							this.tbx_mapSizeX.Text = this.m_iMapSizeX.ToString();
							this.tbx_mapSizeY.Text = this.m_iMapSizeY.ToString();
						}));
						fX = (float)this.m_ptLineStart.X;
						fY = (float)this.m_ptLineStart.Y;
						if (this.m_ptLineStart.X > this.m_ptLineEnd.X)
						{
							fX = (float)this.m_ptLineEnd.X;
						}
						if (this.m_ptLineStart.Y > this.m_ptLineEnd.Y)
						{
							fY = (float)this.m_ptLineEnd.Y;
						}
					}
					else
					{
						fX = (float)(bmpOpticalImage.Width / 2) - fWidth / 2f;
						fY = (float)(bmpOpticalImage.Height / 2) - fHeight / 2f;
					}
					this.m_rectDisplayMapArea = new RectangleF(fX, fY, fWidth, fHeight);
					if (this.ckb_previewMapArea.Checked)
					{
						pen = new Pen(Color.Crimson);
						pen.Width = 1f;
						if (this.ckb_pointMapping.Checked)
						{
							graphics.DrawRectangle(pen, this.m_rectDisplayMapArea.X, this.m_rectDisplayMapArea.Y, this.m_rectDisplayMapArea.Width, this.m_rectDisplayMapArea.Height);
							float fXPixelStep = (float)(this.m_dMapStepXY / dXPerPixel);
							float fYPixelStep = (float)(this.m_dMapStepXY / dYPerPixel);
							for (int y = 0; y < this.m_iMapSizeY; y++)
							{
								for (int x = 0; x < this.m_iMapSizeX; x++)
								{
									graphics.DrawEllipse(pen, fX + fXPixelStep * (float)x + fXPixelStep / 2f - fXPixelStep / 2f / 2f, fY + fYPixelStep * (float)y + fYPixelStep / 2f - fYPixelStep / 2f / 2f, fXPixelStep / 2f, fYPixelStep / 2f);
								}
							}
						}
						else
						{
							graphics.FillRectangle(new SolidBrush(Color.FromArgb(50, Color.Crimson)), this.m_rectDisplayMapArea);
						}
					}
					this.m_opticalImageAnnotation.Fill.Bitmap.Image = bmpOpticalImage;
					this.m_bmpOpticalImage = (Bitmap)bmpOpticalImage.Clone();
					if (this.m_bIsScanning && this.m_bIsPositioning)
					{
						if (this.m_listScanningPosition != null && this.m_listScanningPosition.Count != 0)
						{
							pen = new Pen(Color.OrangeRed);
							pen.Width = 2f;
							for (int i = 0; i < this.m_listScanningPosition.Count; i++)
							{
								Point ptTop2 = new Point(this.m_listScanningPosition[i].X, this.m_listScanningPosition[i].Y - 10);
								Point ptBottom2 = new Point(this.m_listScanningPosition[i].X, this.m_listScanningPosition[i].Y + 10);
								Point ptLeft2 = new Point(this.m_listScanningPosition[i].X - 10, this.m_listScanningPosition[i].Y);
								Point ptRight2 = new Point(this.m_listScanningPosition[i].X + 10, this.m_listScanningPosition[i].Y);
								graphics.DrawLine(pen, ptTop2, ptBottom2);
								graphics.DrawLine(pen, ptLeft2, ptRight2);
							}
						}
					}
					else
					{
						this.chart_opticalImage.ViewXY.PointLineSeries[0].Clear();
					}
					this.chart_opticalImage.EndUpdate();
					if (this.m_bIsOpticalImageRecording && this.m_opticalImageVideoWriter != null)
					{
						using (Image<Bgr, byte> img = new Image<Bgr, byte>(bmpOpticalImage))
						{
							this.m_opticalImageVideoWriter.Write(img.Mat);
						}
					}
					if (Environment.TickCount - this.m_iLastTick >= 1000)
					{
						double dFps = (double)this.m_iFrameCount / (double)(this.m_stopwatch.ElapsedMilliseconds - this.m_lStartTime) * 1000.0;
						this.m_iLastTick = Environment.TickCount;
						this.m_stopwatch.Reset();
						this.m_stopwatch.Start();
						this.m_lStartTime = this.m_stopwatch.ElapsedMilliseconds;
						this.m_iFrameCount = 0;
						this.lb_fps.Text = "FPS : " + Math.Round(dFps, 2).ToString();
					}
					this.m_iFrameCount++;
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0004D094 File Offset: 0x0004B294
		private void btn_playImageCcd_Click(object sender, EventArgs e)
		{
			try
			{
				this.btn_playImageCcd.Click -= this.btn_playImageCcd_Click;
				if (this.m_bIsProcessMapping || this.m_bIsScanning || this.m_bIsAcquiringRealTime || this.m_bIsAcquiringSingle)
				{
					MessageBox.Show("During acquisition process Imaging ccd can not be played.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
				}
				else
				{
					switch (this.m_sysParam._imgCcdType)
					{
					case SysParam.IMG_CCD_TYPE.MIGHTEX:
						if (this.m_mightexCcdControl == null || !this.m_bIsInitializeImageCcd)
						{
							MessageBox.Show("Imaging ccd does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
							return;
						}
						break;
					case SysParam.IMG_CCD_TYPE.POINT_GREY:
						if (this.m_pointGreyCcdControl == null || !this.m_bIsInitializeImageCcd)
						{
							MessageBox.Show("Imaging ccd does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
							return;
						}
						break;
					case SysParam.IMG_CCD_TYPE.TOUPTEK:
						if (this.m_touptekCcdControl == null || !this.m_bIsInitializeImageCcd)
						{
							MessageBox.Show("Imaging ccd does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
							return;
						}
						break;
					}
					if (!this.m_bIsImageCcdAcquiring)
					{
						this.UpdateLog("Play imaging ccd");
						if (this.m_bIsAcquiringSingle)
						{
							this.btn_acquireSingle.Text = "Acquire Single";
							this.m_bIsAcquiringSingle = false;
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AbortAcquisition();
									this.m_andorEMControl.EnableControl(true);
								}
							}
							else
							{
								this.m_andorIdusControl.AbortAcquisition();
								this.m_andorIdusControl.EnableControl(true);
							}
						}
						if (this.m_bIsAcquiringRealTime)
						{
							this.m_bIsAcquiringRealTime = false;
							SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
							if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
							{
								if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
								{
									this.m_andorEMControl.AbortAcquisition();
									this.m_andorEMControl.EnableControl(true);
								}
							}
							else
							{
								this.m_andorIdusControl.AbortAcquisition();
								this.m_andorIdusControl.EnableControl(true);
							}
							while (!this.m_bIsAcqDone)
							{
								Constants.Delay(1);
							}
							this.btn_acquireRealTime.Text = "Real Time";
						}
						if (this.m_motorControl != null && this.m_bIsInitializeMotor)
						{
							this.cbx_pinHole.Enabled = false;
							this.cbx_ndFilter.Enabled = false;
							this.numUpDown_ndFilter.Enabled = false;
							this.cbx_laserFilter.Enabled = false;
							this.cbx_beamSplitter.Enabled = false;
							Application.DoEvents();
							int iPulse = 0;
							this.m_motorControl.GetCurrentPos(4, ref iPulse);
							if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
							{
								this.m_motorControl.MoveHome(4);
							}
							this.m_motorControl.MoveBeamSplitter(0);
							this.cbx_pinHole.Enabled = true;
							this.cbx_ndFilter.Enabled = true;
							this.numUpDown_ndFilter.Enabled = true;
							this.cbx_laserFilter.Enabled = true;
							this.cbx_beamSplitter.Enabled = true;
							Application.DoEvents();
						}
						this.m_iLastTick = 0;
						this.m_iFrameCount = 0;
						this.m_stopwatch = new Stopwatch();
						this.m_stopwatch.Start();
						this.m_lStartTime = this.m_stopwatch.ElapsedMilliseconds;
						switch (this.m_sysParam._imgCcdType)
						{
						case SysParam.IMG_CCD_TYPE.MIGHTEX:
							this.m_mightexCcdControl.StartFrameGrab(34952);
							break;
						case SysParam.IMG_CCD_TYPE.POINT_GREY:
							this.m_pointGreyCcdControl.StartGrab();
							break;
						case SysParam.IMG_CCD_TYPE.TOUPTEK:
							this.m_touptekCcdControl.StartFrameGrab();
							if (this._toupCam.Handle.IsClosed)
							{
								this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
								return;
							}
							break;
						}
						this.m_bIsImageCcdAcquiring = true;
						this.btn_AutoShutterNDFilter.Enabled = true;
						this.btn_playImageCcd.Text = "Stop";
					}
					else
					{
						this.UpdateLog("Stop imaging ccd");
						if (this.m_bIsOpticalImageRecording)
						{
							this.m_bIsOpticalImageRecording = false;
							this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
							this.m_opticalImageVideoWriter.Dispose();
						}
						this.m_bIsImageCcdAcquiring = false;
						switch (this.m_sysParam._imgCcdType)
						{
						case SysParam.IMG_CCD_TYPE.MIGHTEX:
							this.m_mightexCcdControl.StopFrameGrab();
							this.m_mightexCcdControl.FreeImageMem();
							break;
						case SysParam.IMG_CCD_TYPE.POINT_GREY:
							this.m_pointGreyCcdControl.StopGrab();
							break;
						case SysParam.IMG_CCD_TYPE.TOUPTEK:
							this.m_touptekCcdControl.StopFrameGrab();
							break;
						}
						this.btn_playImageCcd.Text = "Play";
						this.btn_AutoShutterNDFilter.Enabled = false;
					}
					this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
				}
			}
			catch (Exception ex)
			{
				this.btn_playImageCcd.Click += this.btn_playImageCcd_Click;
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.btn_AutoShutterNDFilter.Enabled = false;
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0004D5C0 File Offset: 0x0004B7C0
		private void chart_opticalImage_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.m_bIsInitializeImageCcd && this.m_bIsImageCcdAcquiring)
				{
					if (this.m_opticalImageAnnotation.IsMouseOver(e.X, e.Y, false))
					{
						ViewXY viewXY = this.chart_opticalImage.ViewXY;
						double dXValue = 0.0;
						double dYValue = 0.0;
						AxisX xAxis = viewXY.XAxes[1];
						AxisY axisY = viewXY.YAxes[1];
						xAxis.CoordToValue(e.X, out dXValue, true, true);
						axisY.CoordToValue((float)e.Y, out dYValue, true);
						if (e.Button == MouseButtons.Left)
						{
							this.m_ptLineStart.X = (int)dXValue;
							this.m_ptLineStart.Y = (int)((double)this.m_bmpOpticalImage.Height - dYValue);
							this.m_ptLineEnd.X = (int)dXValue;
							this.m_ptLineEnd.Y = (int)((double)this.m_bmpOpticalImage.Height - dYValue);
							if (this.m_bIsScanning && this.m_bIsPositioning && this.m_listScanningPosition.Count != this.m_iScanningCount)
							{
								Point pt = default(Point);
								pt.X = (int)dXValue;
								pt.Y = (int)((double)this.m_bmpOpticalImage.Height - dYValue);
								this.m_listScanningPosition.Add(pt);
								this.m_bIsPosSetDone = false;
							}
						}
						else if (e.Button == MouseButtons.Right)
						{
							if (this.m_bIsInitializeStage)
							{
								if (this.m_bIsScanning && this.m_bIsPositioning)
								{
									if (this.m_listScanningPosition.Count == this.m_iScanningCount)
									{
										this.m_bIsPositioning = false;
										this.m_bIsPosSetDone = true;
									}
								}
								else
								{
									double dXPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / (double)this.m_bmpOpticalImage.Width;
									double dYPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / (double)this.m_bmpOpticalImage.Height;
									double dX = (dXValue - (double)(this.m_bmpOpticalImage.Width / 2)) * dXPerPixel / 1000.0;
									double dY = (dYValue - (double)(this.m_bmpOpticalImage.Height / 2)) * dYPerPixel / 1000.0;
									dX = Math.Round(dX, 5);
									dY = Math.Round(dY, 5);
									this.m_stageControl.MoveRelativeSingle(1, -dX, true);
									this.m_stageControl.MoveRelativeSingle(2, dY, true);
								}
							}
						}
						else if (e.Button == MouseButtons.Middle && this.m_bIsScanning && this.m_bIsPositioning && this.m_listScanningPosition != null && this.m_listScanningPosition.Count != 0)
						{
							this.m_listScanningPosition.RemoveAt(this.m_listScanningPosition.Count - 1);
							this.m_bIsPosSetDone = false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0004D8D4 File Offset: 0x0004BAD4
		private void chart_opticalImage_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.m_bIsInitializeImageCcd && this.m_bIsImageCcdAcquiring)
				{
					if (this.m_opticalImageAnnotation.IsMouseOver(e.X, e.Y, false))
					{
						ViewXY viewXY = this.chart_opticalImage.ViewXY;
						AxisX xAxis = viewXY.XAxes[1];
						AxisY axisY = viewXY.YAxes[1];
						double dXValue = 0.0;
						double dYValue = 0.0;
						xAxis.CoordToValue(e.X, out dXValue, true, true);
						axisY.CoordToValue((float)e.Y, out dYValue, true);
						if (e.Button == MouseButtons.Left)
						{
							this.m_ptLineEnd.X = (int)dXValue;
							this.m_ptLineEnd.Y = (int)((double)this.m_bmpOpticalImage.Height - dYValue);
						}
						else
						{
							MouseButtons button = e.Button;
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0004D9EC File Offset: 0x0004BBEC
		private void chart_opticalImage_MouseWheel(object sender, MouseEventArgs e)
		{
			try
			{
				if (this.m_bIsInitializeImageCcd && this.m_bIsInitializeStage)
				{
					if (this.m_bIsImageCcdAcquiring)
					{
						double dZAxisMovement = 0.0;
						if (double.TryParse(this.tbx_stageZMovement.Text, out dZAxisMovement))
						{
							if (e.Delta / 120 > 0)
							{
								this.m_stageControl.MoveRelativeSingle(3, -dZAxisMovement, false);
							}
							else
							{
								this.m_stageControl.MoveRelativeSingle(3, dZAxisMovement, false);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0004DAA0 File Offset: 0x0004BCA0
		private void btn_recordOpticalImage_Click(object sender, EventArgs e)
		{
			if (!this.m_bIsImageCcdAcquiring)
			{
				return;
			}
			if (!this.m_bIsOpticalImageRecording)
			{
				string strFileName = Environment.CurrentDirectory + "\\";
				if (new DirectoryInfo(this.m_sysParam.m_strSnapshotPath).Exists)
				{
					strFileName = this.m_sysParam.m_strSnapshotPath;
				}
				strFileName = string.Concat(new string[]
				{
					strFileName,
					DateTime.Now.Hour.ToString(),
					"_",
					DateTime.Now.Minute.ToString(),
					"_",
					DateTime.Now.Second.ToString(),
					".avi"
				});
				int iCodec = VideoWriter.Fourcc('X', 'V', 'I', 'D');
				int iFps = 15;
				switch (this.m_sysParam._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					iFps = 1000 / (this.m_sysParam.m_mightex.m_imgControl._exposureTime / 1000);
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					iFps = this.m_sysParam.m_pointGrey.m_parameter.m_iFrameRate;
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					iFps = 15;
					break;
				}
				this.m_opticalImageVideoWriter = new VideoWriter(strFileName, iCodec, iFps, this.m_bmpOpticalImage.Size, true);
				this.m_bIsOpticalImageRecording = true;
				this.btn_recordOpticalImage.BackColor = Color.FromArgb(80, Color.Crimson);
				return;
			}
			this.m_bIsOpticalImageRecording = false;
			this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
			this.m_opticalImageVideoWriter.Dispose();
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0004DC3C File Offset: 0x0004BE3C
		private void SpectrumScanning()
		{
			bool bIsEnd = false;
			SysParam.CCD_TYPE ccdType;
			while (this.m_bIsScanning)
			{
				double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
				double dDv = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv;
				double dR = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle;
				double dF = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength;
				double dCenterWavelength = this.m_dScanningStart;
				double dStep = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iStep;
				double dRayleighWavelength = this.m_sysParam.m_calibration.m_dCurrentRayleigh;
				double dWavelengthStep = this.m_dScanningStart + this.m_dScanningStep;
				switch (this.m_sysParam.m_calibration.m_unit)
				{
				case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
					dCenterWavelength = dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dCenterWavelength * dRayleighWavelength);
					dWavelengthStep = dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dWavelengthStep * dRayleighWavelength);
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
					dCenterWavelength = 1240.0 / dCenterWavelength;
					dWavelengthStep = 1240.0 / dWavelengthStep;
					break;
				}
				dWavelengthStep -= dCenterWavelength;
				List<double> listSpectrumYData = new List<double>();
				List<double> listSpectrumXData = new List<double>();
				for (;;)
				{
					Thread.Sleep(1);
					if (!this.m_bIsScanning || bIsEnd || dCenterWavelength < (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMin || dCenterWavelength > (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax)
					{
						break;
					}
					double dScanAngleA = Math.Asin(Math.Pow(10.0, -6.0) * dGroove * dCenterWavelength / (2.0 * Math.Cos(dDv / 2.0 / 180.0 * 3.141592653589793))) * 180.0 / 3.141592653589793 - dDv / 2.0;
					double dScanAngleB = dScanAngleA + dDv;
					double dScanAngleRes = (dScanAngleA + dScanAngleB) / 2.0;
					double dResStep = dScanAngleRes * dStep / 360.0;
					dResStep = -dResStep;
					int iOffset = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset;
					SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
					if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
					{
						if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
						{
							double dDiff = 0.0;
							dResStep += (double)iOffset;
							this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = 0;
							this.m_motorControl.SetSysParam(this.m_sysParam);
							this.m_motorControl.MoveGrating((int)dResStep, 0);
							while (this.m_bIsScanning)
							{
								double dDegree = this.m_motorControl.GetGratingActualPos();
								if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == 1)
								{
									dDiff = dScanAngleRes - dDegree;
								}
								else if (this.m_sysParam.m_motor.m_motorInfos[3].m_iDirection == -1)
								{
									dDiff = dScanAngleRes + dDegree;
								}
								if (Math.Abs(dDiff) < 0.0002)
								{
									break;
								}
								int iPulse = (int)(dDiff / 0.00018);
								iPulse = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition - iPulse;
								this.m_motorControl.MoveGrating(iPulse, 0);
							}
							this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset = iOffset;
							this.m_motorControl.SetSysParam(this.m_sysParam);
						}
					}
					else
					{
						this.m_motorControl.MoveGrating((int)dResStep, 0);
					}
					double[] dXAxisData = new double[this.m_sysParam.m_calibration.m_iPixelCount];
					double[] dBeta = new double[this.m_sysParam.m_calibration.m_iPixelCount];
					for (int i = 0; i < this.m_sysParam.m_calibration.m_iPixelCount; i++)
					{
						dBeta[i] = dScanAngleB + dR - Math.Atan((this.m_sysParam.m_calibration.m_dPixelWidth * Math.Pow(10.0, -3.0) * ((double)this.m_sysParam.m_calibration.m_iPixelCount / 2.0 - (double)(i + 1)) + dF * Math.Sin(0.017453292519943295 * dR)) / (dF * Math.Cos(0.017453292519943295 * dR))) * 180.0 / 3.141592653589793;
						dXAxisData[i] = (Math.Sin(0.017453292519943295 * dScanAngleA) + Math.Sin(0.017453292519943295 * dBeta[i])) / (Math.Pow(10.0, -6.0) * dGroove);
					}
					switch (this.m_sysParam.m_calibration.m_unit)
					{
					case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
						for (int j = 0; j < this.m_sysParam.m_calibration.m_iPixelCount; j++)
						{
							dXAxisData[j] = Math.Pow(10.0, 7.0) * (1.0 / dRayleighWavelength - 1.0 / dXAxisData[j]);
						}
						break;
					case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
						for (int k = 0; k < this.m_sysParam.m_calibration.m_iPixelCount; k++)
						{
							dXAxisData[k] = 1240.0 / dXAxisData[k];
						}
						break;
					}
					for (int l = 0; l < dXAxisData.Length; l++)
					{
						dXAxisData[l] = Math.Round(dXAxisData[l], 2);
					}
					int[] iDataBuffer = null;
					ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						}
					}
					else if (!this.m_andorIdusControl.AcquireSingle(ref iDataBuffer))
					{
					}
					if (!this.m_bIsScanning || bIsEnd)
					{
						break;
					}
					Constants.DATA_TYPE dataType = this.m_spectrumData.m_dataType;
					if (dataType != Constants.DATA_TYPE.SPECTRUM_SCANNING)
					{
						if (dataType == Constants.DATA_TYPE.HRS_SCANNING)
						{
							listSpectrumYData.Add((double)iDataBuffer[iDataBuffer.Length / 2 - 1]);
							listSpectrumXData.Add(dXAxisData[dXAxisData.Length / 2 - 1]);
							if (listSpectrumXData[listSpectrumXData.Count - 1] >= this.m_dScanningEnd)
							{
								bIsEnd = true;
							}
							else
							{
								dCenterWavelength += dWavelengthStep;
							}
						}
					}
					else
					{
						if (listSpectrumYData.Count == 0)
						{
							int iMinIdx = 0;
							double dMinDiff = double.MaxValue;
							for (int m = 0; m < this.m_sysParam.m_calibration.m_iPixelCount; m++)
							{
								if (dMinDiff > Math.Abs(dXAxisData[m] - this.m_dScanningStart))
								{
									dMinDiff = Math.Abs(dXAxisData[m] - this.m_dScanningStart);
									iMinIdx = m;
								}
							}
							for (int n = iMinIdx; n < this.m_sysParam.m_calibration.m_iPixelCount; n++)
							{
								listSpectrumYData.Add((double)iDataBuffer[n]);
								listSpectrumXData.Add(dXAxisData[n]);
							}
						}
						else
						{
							for (int i2 = dXAxisData.Length / 2 + 1; i2 < dXAxisData.Length; i2++)
							{
								listSpectrumYData.Add((double)iDataBuffer[i2]);
								listSpectrumXData.Add(dXAxisData[i2]);
							}
						}
						if (dXAxisData[this.m_sysParam.m_calibration.m_iPixelCount - 1] >= this.m_dScanningEnd)
						{
							bIsEnd = true;
						}
						else
						{
							switch (this.m_sysParam.m_calibration.m_unit)
							{
							case SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH:
								dCenterWavelength = dXAxisData[this.m_sysParam.m_calibration.m_iPixelCount - 1];
								break;
							case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
								dCenterWavelength = dRayleighWavelength * Math.Pow(10.0, 7.0) / (Math.Pow(10.0, 7.0) - dXAxisData[this.m_sysParam.m_calibration.m_iPixelCount - 1] * dRayleighWavelength);
								break;
							case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
								dCenterWavelength = 1240.0 / dXAxisData[this.m_sysParam.m_calibration.m_iPixelCount - 1];
								break;
							}
						}
					}
					this.chart_spectrum.ViewXY.LineSeriesCursors[0].PositionChanged -= this.cursor_PositionChanged;
					this.chart_spectrum.ViewXY.LineSeriesCursors[0].ValueAtXAxis = listSpectrumXData[this.m_iCrosshairPos];
					this.chart_spectrum.ViewXY.LineSeriesCursors[0].PositionChanged += this.cursor_PositionChanged;
					this.chart_spectrum.ViewXY.Bands[0].ValuesChanged -= this.band_ValuesChanged;
					this.chart_spectrum.ViewXY.Bands[0].ValueBegin = listSpectrumXData[this.m_iWindowStart];
					this.chart_spectrum.ViewXY.Bands[0].ValueEnd = listSpectrumXData[this.m_iWindowEnd];
					this.chart_spectrum.ViewXY.Bands[0].ValuesChanged += this.band_ValuesChanged;
					this.m_spectrumData.SetSysParam(this.m_sysParam);
					this.m_spectrumData.SetXAxisData(listSpectrumXData.ToArray());
					this.m_spectrumData.SetYAxisData(listSpectrumYData.ToArray());
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
					this.UpdateChart();
				}
				if (this.m_bIsScanning)
				{
					if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING)
					{
						int iMinIdx = 0;
						double dMinDiff = double.MaxValue;
						for (int i3 = listSpectrumXData.Count - 1; i3 >= 0; i3--)
						{
							if (dMinDiff > Math.Abs(listSpectrumXData[i3] - this.m_dScanningEnd))
							{
								dMinDiff = Math.Abs(listSpectrumXData[i3] - this.m_dScanningEnd);
								iMinIdx = i3;
							}
						}
						listSpectrumXData.RemoveRange(iMinIdx + 2, listSpectrumXData.Count - (iMinIdx + 2));
						listSpectrumYData.RemoveRange(iMinIdx + 2, listSpectrumYData.Count - (iMinIdx + 2));
					}
					this.m_spectrumData.m_acqTime = DateTime.Now;
					this.m_spectrumData.SetSysParam(this.m_sysParam);
					this.m_spectrumData.SetXAxisData(listSpectrumXData.ToArray());
					this.m_spectrumData.SetYAxisData(listSpectrumYData.ToArray());
					this.m_iWindowStart = 0;
					this.m_iWindowEnd = this.m_spectrumData.m_dXAxisData.Length / 20;
					this.chart_spectrum.ViewXY.Bands[0].ValuesChanged -= this.band_ValuesChanged;
					this.chart_spectrum.ViewXY.Bands[0].MinLimit = this.m_spectrumData.m_dXAxisData[0];
					this.chart_spectrum.ViewXY.Bands[0].MaxLimit = this.m_spectrumData.m_dXAxisData[this.m_spectrumData.m_dXAxisData.Length - 1];
					this.chart_spectrum.ViewXY.Bands[0].ValueBegin = this.m_spectrumData.m_dXAxisData[this.m_iWindowStart];
					this.chart_spectrum.ViewXY.Bands[0].ValueEnd = this.m_spectrumData.m_dXAxisData[this.m_iWindowEnd];
					this.chart_spectrum.ViewXY.Bands[0].ValuesChanged += this.band_ValuesChanged;
				}
				if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub && this.ckb_backSub.Checked)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACK_SUB;
				}
				else if (this.m_spectrumData.m_analysisParam.m_bEnableBackSub)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.BACKGROUND;
				}
				else if (this.m_spectrumData.m_analysisParam.m_bEnableFindPeak)
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.FIND_PEAK;
				}
				else
				{
					this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				}
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.m_bIsScanning = false;
			}
			this.UpdateProgress(10, 0);
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_andorEMControl.EnableControl(true);
				}
			}
			else
			{
				this.m_andorIdusControl.EnableControl(true);
			}
			this.m_bIsScanningDone = true;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0004E944 File Offset: 0x0004CB44
		private void ZScanning()
		{
			List<double[]> listYAxisData = new List<double[]>();
			SysParam.CCD_TYPE ccdType;
			for (;;)
			{
				Thread.Sleep(1);
				if (!this.m_bIsScanning)
				{
					goto IL_103;
				}
				if (this.m_iCurrentScanningCount >= this.m_spectrumData.m_iScanningCount)
				{
					break;
				}
				int[] iDataBuffer = null;
				bool bIsSucceed = false;
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
						bIsSucceed = true;
					}
				}
				else
				{
					this.m_andorIdusControl.AcquireSingle(ref iDataBuffer);
					bIsSucceed = true;
				}
				if (bIsSucceed)
				{
					double[] dBuffer = new double[iDataBuffer.Length];
					Array.Copy(iDataBuffer, dBuffer, iDataBuffer.Length);
					listYAxisData.Add(dBuffer);
					this.m_spectrumData.SetSysParam(this.m_sysParam);
					this.m_spectrumData.SetYAxisData(iDataBuffer);
					this.UpdateChart();
					this.UpdateSpectrumImageChart();
					this.m_stageControl.MoveRelativeSingle(3, -this.m_spectrumData.m_dScanningZStep / 1000.0, false);
					this.m_iCurrentScanningCount++;
					this.UpdateProgress(this.m_iScanningCount, this.m_iCurrentScanningCount);
				}
			}
			this.m_bIsScanning = false;
			IL_103:
			this.m_spectrumData.SetSysParam(this.m_sysParam);
			if (this.m_iScanningCount == listYAxisData.Count)
			{
				double[] dYAxisData = new double[this.m_spectrumData.m_iScanningCount * this.m_spectrumData.m_dXAxisData.Length];
				for (int i = 0; i < listYAxisData.Count; i++)
				{
					Array.Copy(listYAxisData[i], 0, dYAxisData, i * this.m_spectrumData.m_dXAxisData.Length, this.m_spectrumData.m_dXAxisData.Length);
				}
				this.m_spectrumData.m_acqTime = DateTime.Now;
				this.m_spectrumData.SetYAxisData(dYAxisData);
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
			}
			this.m_stageControl.MoveAbsoluteSingle(3, this.m_dScanningOrgPosZ, false);
			this.UpdateProgress(this.m_iScanningCount, this.m_iCurrentScanningCount);
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_andorEMControl.EnableControl(true);
				}
			}
			else
			{
				this.m_andorIdusControl.EnableControl(true);
			}
			base.Invoke(new Action(delegate()
			{
				this.hScrollBar_2DKineticIndex.Enabled = true;
				this.hScrollBar_imageKineticIndex.Enabled = true;
				this.hScrollBar_3DKineticIndex.Enabled = true;
			}));
			this.m_bIsScanningDone = true;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0004EB78 File Offset: 0x0004CD78
		private void MultiPointsScanning()
		{
			MainForm.<>c__DisplayClass374_0 CS$<>8__locals1 = new MainForm.<>c__DisplayClass374_0();
			CS$<>8__locals1.<>4__this = this;
			List<double[]> listPosition = new List<double[]>();
			double dXPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / (double)this.m_bmpOpticalImage.Width;
			double dYPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / (double)this.m_bmpOpticalImage.Height;
			MessageBox.Show("After change the filter of microscope for acquire image, click 'Ok' button", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			this.m_bIsPositioning = true;
			while (!this.m_bIsPosSetDone)
			{
				Thread.Sleep(1);
				if (!this.m_bIsScanning)
				{
					this.m_bIsPositioning = false;
					this.m_bIsPosSetDone = true;
					this.m_bIsCapturing = false;
					this.m_bIsScanningDone = true;
					return;
				}
			}
			for (int k = 0; k < this.m_iScanningCount; k++)
			{
				double dX = (double)(this.m_listScanningPosition[k].X - this.m_bmpOpticalImage.Width / 2) * dXPerPixel / 1000.0;
				double dY = (double)(this.m_listScanningPosition[k].Y - this.m_bmpOpticalImage.Height / 2) * dYPerPixel / 1000.0;
				dX = Math.Round(dX, 5);
				dY = Math.Round(dY, 5);
				double[] dPosition = new double[]
				{
					this.m_sysParam.m_stage.m_dCurrentPosX - dX,
					this.m_sysParam.m_stage.m_dCurrentPosY - dY
				};
				listPosition.Add(dPosition);
			}
			int l;
			int i2;
			for (l = 0; l < this.m_iScanningCount; l = i2 + 1)
			{
				this.m_bIsCapturing = true;
				this.m_stageControl.MoveAbsoluteSingle(1, listPosition[l][0], true);
				this.m_stageControl.MoveAbsoluteSingle(2, listPosition[l][1], true);
				this.m_bIsNewImageAcquired = false;
				while (!this.m_bIsNewImageAcquired)
				{
					Thread.Sleep(1);
				}
				this.m_bIsCapturing = false;
				ImageChartControl imageChartControl = new ImageChartControl(this.m_sysParam.m_strSnapshotPath);
				imageChartControl.SetSpectrum(this, null, null);
				imageChartControl.SetImage(this, this.m_sysParam, this.m_bmpOpticalImage);
				this.m_listMultiPointShot.Add(imageChartControl);
				base.Invoke(new Action(delegate()
				{
					CS$<>8__locals1.<>4__this.pbar_progress.Maximum = CS$<>8__locals1.<>4__this.m_iScanningCount;
					CS$<>8__locals1.<>4__this.pbar_progress.Value = l + 1;
				}));
				i2 = l;
			}
			if (this.m_bIsImageCcdAcquiring)
			{
				if (this.m_bIsOpticalImageRecording)
				{
					this.m_bIsOpticalImageRecording = false;
					this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
					this.m_opticalImageVideoWriter.Dispose();
				}
				switch (this.m_sysParam._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					this.m_mightexCcdControl.StopFrameGrab();
					this.m_mightexCcdControl.FreeImageMem();
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					this.m_pointGreyCcdControl.StopGrab();
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					this.m_touptekCcdControl.StopFrameGrab();
					break;
				}
				this.m_bIsImageCcdAcquiring = false;
				base.Invoke(new Action(delegate()
				{
					CS$<>8__locals1.<>4__this.btn_playImageCcd.Text = "Play";
					CS$<>8__locals1.<>4__this.btn_AutoShutterNDFilter.Enabled = false;
				}));
			}
			if (this.m_motorControl != null && this.m_bIsInitializeMotor)
			{
				this.m_motorControl.MoveBeamSplitter(1);
			}
			MessageBox.Show("After change the filter of microscope for acquire signal, click 'Ok' button", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			int i;
			SysParam.CCD_TYPE ccdType;
			for (i = 0; i < this.m_iScanningCount; i = i2 + 1)
			{
				this.m_stageControl.MoveAbsoluteSingle(1, listPosition[i][0], true);
				this.m_stageControl.MoveAbsoluteSingle(2, listPosition[i][1], true);
				if (!this.m_bIsScanning)
				{
					this.m_bIsPositioning = false;
					this.m_bIsPosSetDone = true;
					this.m_bIsCapturing = false;
					this.m_bIsScanningDone = true;
					break;
				}
				int[] iDataBuffer = null;
				ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEMControl.AcquireSingle(ref iDataBuffer);
					}
				}
				else if (!this.m_andorIdusControl.AcquireSingle(ref iDataBuffer))
				{
				}
				this.m_spectrumData.SetSysParam(this.m_sysParam);
				if (this.toolStripComboBox_xAxisUnit.SelectedIndex != -1)
				{
					this.m_spectrumData.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.toolStripComboBox_xAxisUnit.SelectedIndex;
				}
				this.m_spectrumData.m_acqTime = DateTime.Now;
				this.m_spectrumData.SetYAxisData(iDataBuffer);
				this.m_chartUpdateType = Constants.CHART_UPDATE_TYPE.SPECTRUM;
				this.UpdateChart();
				this.UpdateSpectrumImageChart();
				this.Update3DChart();
				this.m_listMultiPointShot[i].SetSpectrum(this, this.m_spectrumData, this.m_spectrumData.m_dYAxisData);
				base.Invoke(new Action(delegate()
				{
					CS$<>8__locals1.<>4__this.pbar_progress.Maximum = CS$<>8__locals1.<>4__this.m_iScanningCount;
					CS$<>8__locals1.<>4__this.pbar_progress.Value = i + 1;
				}));
				i2 = i;
			}
			this.m_bIsScanning = false;
			this.m_bIsCapturing = false;
			this.m_stageControl.MoveAbsoluteSingle(1, this.m_dScanningOrgPosX, false);
			this.m_stageControl.MoveAbsoluteSingle(2, this.m_dScanningOrgPosY, false);
			CS$<>8__locals1.strUserComment = "";
			CS$<>8__locals1.strPrefix = "";
			base.Invoke(new Action(delegate()
			{
				CS$<>8__locals1.strUserComment = CS$<>8__locals1.<>4__this.tbx_userComment.Text;
				if (CS$<>8__locals1.strUserComment == "")
				{
					CS$<>8__locals1.strUserComment = null;
				}
				CS$<>8__locals1.strPrefix = CS$<>8__locals1.<>4__this.tbx_snapshotPrefix.Text;
				if (CS$<>8__locals1.strPrefix == "none" || CS$<>8__locals1.strPrefix == "")
				{
					CS$<>8__locals1.strPrefix = null;
				}
			}));
			for (int j = 0; j < this.m_listMultiPointShot.Count; j++)
			{
				int iIdx = j + 1;
				if (this.rbtn_snapshotWithNone.Checked)
				{
					this.m_listMultiPointShot[j].SaveData(iIdx, CS$<>8__locals1.strPrefix, CS$<>8__locals1.strUserComment);
				}
				else if (this.rbtn_snapshotWithCsv.Checked)
				{
					this.m_listMultiPointShot[j].SaveData(0, iIdx, CS$<>8__locals1.strPrefix, this.ckb_exportWithHeaderData.Checked, CS$<>8__locals1.strUserComment);
				}
				else if (this.rbtn_snapshotWithTxt.Checked)
				{
					this.m_listMultiPointShot[j].SaveData(1, iIdx, CS$<>8__locals1.strPrefix, this.ckb_exportWithHeaderData.Checked, CS$<>8__locals1.strUserComment);
				}
			}
			MessageBox.Show("Data was saved in the 'Snapshot' directory", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			base.Invoke(new Action(delegate()
			{
				CS$<>8__locals1.<>4__this.btn_startScanning.Text = "Start";
				CS$<>8__locals1.<>4__this.hScrollBar_2DKineticIndex.Enabled = true;
				CS$<>8__locals1.<>4__this.hScrollBar_imageKineticIndex.Enabled = true;
				CS$<>8__locals1.<>4__this.hScrollBar_3DKineticIndex.Enabled = true;
			}));
			ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					this.m_andorEMControl.EnableControl(true);
				}
			}
			else
			{
				this.m_andorIdusControl.EnableControl(true);
			}
			this.m_bIsScanningDone = true;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0004F1E4 File Offset: 0x0004D3E4
		private void rbtn_spectrumScanning_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_spectrumScanning.Checked)
			{
				this.tbx_scanningStart.Enabled = true;
				this.tbx_scanningEnd.Enabled = true;
				this.tbx_scanningStep.Enabled = false;
				this.tbx_scanningZStep.Enabled = false;
				this.tbx_scanningCount.Enabled = false;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0004F23C File Offset: 0x0004D43C
		private void rbtn_hrsScanning_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_hrsScanning.Checked)
			{
				this.tbx_scanningStart.Enabled = true;
				this.tbx_scanningEnd.Enabled = true;
				this.tbx_scanningStep.Enabled = true;
				this.tbx_scanningZStep.Enabled = false;
				this.tbx_scanningCount.Enabled = false;
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0004F294 File Offset: 0x0004D494
		private void rbtn_zScanning_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_zScanning.Checked)
			{
				this.tbx_scanningStart.Enabled = false;
				this.tbx_scanningEnd.Enabled = false;
				this.tbx_scanningStep.Enabled = false;
				this.tbx_scanningZStep.Enabled = true;
				this.tbx_scanningCount.Enabled = true;
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0004F2EC File Offset: 0x0004D4EC
		private void rbtn_multiPointsScanning_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_multiPointsScanning.Checked)
			{
				this.tbx_scanningStart.Enabled = false;
				this.tbx_scanningEnd.Enabled = false;
				this.tbx_scanningStep.Enabled = false;
				this.tbx_scanningZStep.Enabled = false;
				this.tbx_scanningCount.Enabled = true;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0004F344 File Offset: 0x0004D544
		private void btn_startScanning_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Scanning");
			try
			{
				SysParam.SYSTEM_TYPE systemType = this.m_sysParam._systemType;
				if (systemType != SysParam.SYSTEM_TYPE.ORG)
				{
					if (systemType == SysParam.SYSTEM_TYPE.CFG)
					{
						if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeStage)
						{
							MessageBox.Show("Spectroscopy ccd or stage does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
							return;
						}
					}
				}
				else if (this.m_sysParam.m_stage.m_type == SysParam.Stage.STAGE_TYPE.NONE)
				{
					if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeMotor)
					{
						MessageBox.Show("System does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
				}
				else if (!this.m_bIsInitializeSpectroCcd || !this.m_bIsInitializeMotor || !this.m_bIsInitializeStage)
				{
					MessageBox.Show("System does not initialized.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				if (this.m_bIsAcquiringSingle || this.m_bIsAcquiringRealTime || this.m_bIsProcessMapping)
				{
					MessageBox.Show("Another acquisition process is already running.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC || this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.IMAGE || this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
							{
								MessageBox.Show("Spectrum Scanning will only work Acquisition mode 'Single' or 'Accumulate' and Readout mode 'FVB'.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
						}
					}
					else if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC || this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.IMAGE || this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK)
					{
						MessageBox.Show("Spectrum Scanning will only work Acquisition mode 'Single' or 'Accumulate' and Readout mode 'FVB'.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					if (!this.m_bIsScanning)
					{
						double dMinRange = 0.0;
						double dMaxRange = (double)this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_iMax;
						double dGroove = this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove;
						double dTolerance = 0.01;
						if (dGroove > 200.0 && dGroove < 500.0)
						{
							dTolerance = 0.08;
						}
						else if (dGroove > 500.0 && dGroove < 700.0)
						{
							dTolerance = 0.04;
						}
						else if (dGroove > 1100.0 && dGroove < 1300.0)
						{
							dTolerance = 0.02;
						}
						else if (dGroove > 1700.0)
						{
							dTolerance = 0.01;
						}
						if (this.rbtn_spectrumScanning.Checked || this.rbtn_hrsScanning.Checked)
						{
							if (!double.TryParse(this.tbx_scanningStart.Text, out this.m_dScanningStart) || !double.TryParse(this.tbx_scanningEnd.Text, out this.m_dScanningEnd))
							{
								MessageBox.Show("Wavelength value should be a floating point value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (this.rbtn_hrsScanning.Checked && !double.TryParse(this.tbx_scanningStep.Text, out this.m_dScanningStep))
							{
								MessageBox.Show("Step value should be a floating point value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							switch (this.m_sysParam.m_calibration.m_unit)
							{
							case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
								dMinRange = 0.0;
								dMaxRange = Math.Pow(10.0, 7.0) * (1.0 / this.m_sysParam.m_calibration.m_dCurrentRayleigh - 1.0 / dMaxRange);
								dTolerance = Math.Pow(10.0, 7.0) * (1.0 / this.m_sysParam.m_calibration.m_dCurrentRayleigh - 1.0 / dTolerance);
								break;
							case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
								dMinRange = 0.0;
								dMaxRange = 1240.0 / dMaxRange;
								dTolerance = 1240.0 / this.m_dScanningStep;
								break;
							case SysParam.Calibration.CALIBRATION_UNIT.INDEX:
								return;
							}
							if (this.m_dScanningStart < dMinRange || this.m_dScanningEnd > dMaxRange)
							{
								MessageBox.Show(string.Concat(new string[]
								{
									"Current selected grating can only acquire from ",
									Math.Round(dMinRange, 2).ToString(),
									" to ",
									Math.Round(dMaxRange, 2).ToString(),
									"."
								}), "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (this.rbtn_hrsScanning.Checked && this.m_dScanningStep < dTolerance)
							{
								MessageBox.Show("Minum step of current selected grating is " + dTolerance.ToString() + ".", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							this.m_spectrumData.m_dataType = (this.rbtn_spectrumScanning.Checked ? Constants.DATA_TYPE.SPECTRUM_SCANNING : Constants.DATA_TYPE.HRS_SCANNING);
							this.m_threadScanning = new Thread(new ThreadStart(this.SpectrumScanning));
						}
						else if (this.rbtn_zScanning.Checked)
						{
							if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_spectrumData.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
							{
								MessageBox.Show("After Spectrum Scanning or HRS Scanning the system need to do 'X-Calibration' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (!double.TryParse(this.tbx_scanningZStep.Text, out this.m_dScanningZStep))
							{
								MessageBox.Show("Step value should be a floating point value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (!int.TryParse(this.tbx_scanningCount.Text, out this.m_iScanningCount))
							{
								MessageBox.Show("Count value should be an integer value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							this.m_stageControl.GetCurrentPosition(out this.m_dScanningOrgPosX, out this.m_dScanningOrgPosY, out this.m_dScanningOrgPosZ);
							this.m_spectrumData.m_dataType = Constants.DATA_TYPE.Z_SCANNING;
							this.m_threadScanning = new Thread(new ThreadStart(this.ZScanning));
							this.m_spectrumData.m_iScanningCount = this.m_iScanningCount;
							this.m_spectrumData.m_dScanningZStep = this.m_dScanningZStep;
							this.m_iCurrentScanningCount = 0;
							this.hScrollBar_2DKineticIndex.ValueChanged -= this.hScrollBar_2DKineticIndex_ValueChanged;
							this.hScrollBar_2DKineticIndex.Minimum = 0;
							this.hScrollBar_2DKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							this.hScrollBar_2DKineticIndex.Value = 0;
							this.hScrollBar_2DKineticIndex.ValueChanged += this.hScrollBar_2DKineticIndex_ValueChanged;
							this.hScrollBar_imageKineticIndex.ValueChanged -= this.hScrollBar_imageKineticIndex_ValueChanged;
							this.hScrollBar_imageKineticIndex.Minimum = 0;
							this.hScrollBar_imageKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							this.hScrollBar_imageKineticIndex.Value = 0;
							this.hScrollBar_imageKineticIndex.ValueChanged -= this.hScrollBar_imageKineticIndex_ValueChanged;
							this.hScrollBar_3DKineticIndex.ValueChanged -= this.hScrollBar_3DKineticIndex_ValueChanged;
							this.hScrollBar_3DKineticIndex.Minimum = 0;
							this.hScrollBar_3DKineticIndex.Maximum = this.m_spectrumData.m_iScanningCount - 1;
							this.hScrollBar_3DKineticIndex.Value = 0;
							this.hScrollBar_3DKineticIndex.ValueChanged -= this.hScrollBar_3DKineticIndex_ValueChanged;
						}
						else if (this.rbtn_multiPointsScanning.Checked)
						{
							if (this.m_spectrumData.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_spectrumData.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
							{
								MessageBox.Show("After Spectrum Scanning or HRS Scanning the system need to do 'X-Calibration' process.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (!int.TryParse(this.tbx_scanningCount.Text, out this.m_iScanningCount))
							{
								MessageBox.Show("Count value should be an integer value.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							if (this.m_listMultiPointShot != null)
							{
								this.m_listMultiPointShot.Clear();
							}
							this.m_listMultiPointShot = new List<ImageChartControl>();
							this.m_stageControl.GetCurrentPosition(out this.m_dScanningOrgPosX, out this.m_dScanningOrgPosY, out this.m_dScanningOrgPosZ);
							this.m_iCurrentPositionCount = 0;
							if (this.m_listScanningPosition != null)
							{
								this.m_listScanningPosition.Clear();
							}
							this.m_listScanningPosition = new List<Point>();
							this.m_spectrumData.m_dataType = Constants.DATA_TYPE.MULTI_POINTS_SCANNING;
							this.m_bIsPosSetDone = false;
							this.m_threadScanning = new Thread(new ThreadStart(this.MultiPointsScanning));
						}
						if (this.rbtn_multiPointsScanning.Checked)
						{
							if (!this.m_bIsImageCcdAcquiring)
							{
								if (this.m_motorControl != null && this.m_bIsInitializeMotor)
								{
									this.cbx_pinHole.Enabled = false;
									this.cbx_ndFilter.Enabled = false;
									this.numUpDown_ndFilter.Enabled = false;
									this.cbx_laserFilter.Enabled = false;
									this.cbx_beamSplitter.Enabled = false;
									Application.DoEvents();
									int iPulse = 0;
									this.m_motorControl.GetCurrentPos(4, ref iPulse);
									if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse)
									{
										this.m_motorControl.MoveHome(4);
									}
									this.m_motorControl.MoveBeamSplitter(0);
									this.cbx_pinHole.Enabled = true;
									this.cbx_ndFilter.Enabled = true;
									this.numUpDown_ndFilter.Enabled = true;
									this.cbx_laserFilter.Enabled = true;
									this.cbx_beamSplitter.Enabled = true;
									Application.DoEvents();
								}
								this.m_iLastTick = 0;
								this.m_iFrameCount = 0;
								this.m_stopwatch = new Stopwatch();
								this.m_stopwatch.Start();
								this.m_lStartTime = this.m_stopwatch.ElapsedMilliseconds;
								switch (this.m_sysParam._imgCcdType)
								{
								case SysParam.IMG_CCD_TYPE.MIGHTEX:
									this.m_mightexCcdControl.StartFrameGrab(34952);
									break;
								case SysParam.IMG_CCD_TYPE.POINT_GREY:
									this.m_pointGreyCcdControl.StartGrab();
									break;
								case SysParam.IMG_CCD_TYPE.TOUPTEK:
									this.m_touptekCcdControl.StartFrameGrab();
									break;
								}
								this.m_bIsImageCcdAcquiring = true;
								this.btn_playImageCcd.Text = "Stop";
							}
						}
						else
						{
							if (this.m_bIsImageCcdAcquiring)
							{
								if (this.m_bIsOpticalImageRecording)
								{
									this.m_bIsOpticalImageRecording = false;
									this.btn_recordOpticalImage.BackColor = Color.FromArgb(17, 17, 17);
									this.m_opticalImageVideoWriter.Dispose();
								}
								switch (this.m_sysParam._imgCcdType)
								{
								case SysParam.IMG_CCD_TYPE.MIGHTEX:
									this.m_mightexCcdControl.StopFrameGrab();
									this.m_mightexCcdControl.FreeImageMem();
									break;
								case SysParam.IMG_CCD_TYPE.POINT_GREY:
									this.m_pointGreyCcdControl.StopGrab();
									break;
								case SysParam.IMG_CCD_TYPE.TOUPTEK:
									this.m_touptekCcdControl.StopFrameGrab();
									break;
								}
								this.m_bIsImageCcdAcquiring = false;
								this.btn_playImageCcd.Text = "Play";
								this.btn_AutoShutterNDFilter.Enabled = false;
							}
							this.cbx_pinHole.Enabled = false;
							this.cbx_ndFilter.Enabled = false;
							this.numUpDown_ndFilter.Enabled = false;
							this.cbx_laserFilter.Enabled = false;
							Application.DoEvents();
							int iPulse2 = 0;
							this.m_motorControl.GetCurrentPos(4, ref iPulse2);
							if (this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition != iPulse2)
							{
								this.m_motorControl.MoveHome(4);
							}
							this.m_motorControl.MoveBeamSplitter(1);
							this.cbx_pinHole.Enabled = true;
							this.cbx_ndFilter.Enabled = true;
							this.numUpDown_ndFilter.Enabled = true;
							this.cbx_laserFilter.Enabled = true;
						}
						for (int i = 1; i < this.chart_spectrum.ViewXY.Bands.Count; i++)
						{
							this.chart_spectrum.ViewXY.Bands.RemoveAt(i);
							i--;
						}
						this.m_spectrumData.m_listRois.Clear();
						this.m_iCrosshairPos = 0;
						this.m_iWindowStart = 0;
						this.m_iWindowEnd = 49;
						if (this.rbtn_hrsScanning.Checked)
						{
							this.m_iWindowEnd = 0;
						}
						this.UpdateROI();
						this.m_bIsScanning = true;
						this.m_bIsScanningDone = false;
						this.m_threadScanning.Start();
						this.btn_startScanning.Text = "Stop";
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_andorEMControl.EnableControl(false);
							}
						}
						else
						{
							this.m_andorIdusControl.EnableControl(false);
						}
						this.tabControl_mainArea.SelectedIndex = 0;
					}
					else
					{
						this.m_bIsScanning = false;
						ccdType = this.m_sysParam._ccdType;
						if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
						{
							if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
							{
								this.m_andorEMControl.AbortAcquisition();
								this.m_andorEMControl.EnableControl(true);
							}
						}
						else
						{
							this.m_andorIdusControl.AbortAcquisition();
							this.m_andorIdusControl.EnableControl(true);
						}
						while (!this.m_bIsScanningDone)
						{
							Constants.Delay(1);
						}
						this.hScrollBar_2DKineticIndex.Enabled = false;
						this.hScrollBar_imageKineticIndex.Enabled = false;
						this.hScrollBar_3DKineticIndex.Enabled = false;
						this.vScrollBar_2DPixelIndex.Enabled = false;
						this.vScrollBar_3DPixelIndex.Enabled = false;
						this.btn_startScanning.Text = "Start";
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0005009C File Offset: 0x0004E29C
		public void RemoveImageChartControl(ImageChartControl control)
		{
			this.m_listSnapshot.Remove(control);
			this.pn_snapshotList.Controls.Clear();
			this.pn_snapshotList.SuspendLayout();
			for (int i = 0; i < this.m_listSnapshot.Count; i++)
			{
				this.pn_snapshotList.Controls.Add(this.m_listSnapshot[i]);
				this.m_listSnapshot[i].Top = 4 + i * this.m_listSnapshot[i].Height;
			}
			this.pn_snapshotList.ResumeLayout();
			if (this.m_listSnapshot.Count == 0)
			{
				this.pn_snapshotList.AutoScrollPosition = new Point(Math.Abs(this.pn_snapshotList.AutoScrollPosition.X), 0);
				return;
			}
			this.pn_snapshotList.AutoScrollPosition = new Point(Math.Abs(this.pn_snapshotList.AutoScrollPosition.X), this.m_listSnapshot.Count * (this.m_listSnapshot[0].Height - 10));
		}

		// Token: 0x06000344 RID: 836 RVA: 0x000501B4 File Offset: 0x0004E3B4
		private void btn_selectSnapshotPath_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog dlg = new FolderBrowserDialog();
			dlg.SelectedPath = this.m_sysParam.m_strSnapshotPath;
			dlg.Description = "Select directory for save snapshot";
			DirectoryInfo info = new DirectoryInfo(this.m_sysParam.m_strSnapshotPath);
			if (!info.Exists)
			{
				info.Create();
			}
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				this.m_sysParam.m_strSnapshotPath = dlg.SelectedPath + "\\";
				this.lb_snapshotPath.Text = this.m_sysParam.m_strSnapshotPath;
				if (this.m_listSnapshot != null && this.m_listSnapshot.Count != 0)
				{
					for (int i = 0; i < this.m_listSnapshot.Count; i++)
					{
						this.m_listSnapshot[i].SetSavePath(this.m_sysParam.m_strSnapshotPath);
					}
				}
				this.m_sysParam.SaveParam();
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00050294 File Offset: 0x0004E494
		private void btn_snapshotCheckAll_Click(object sender, EventArgs e)
		{
			if (this.m_listSnapshot == null || this.m_listSnapshot.Count == 0)
			{
				return;
			}
			this.m_bIsCheckedAll = !this.m_bIsCheckedAll;
			for (int i = 0; i < this.m_listSnapshot.Count; i++)
			{
				this.m_listSnapshot[i].CheckSelection(this.m_bIsCheckedAll);
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000502F4 File Offset: 0x0004E4F4
		private void btn_snapshotRemoveAll_Click(object sender, EventArgs e)
		{
			if (this.m_listSnapshot == null || this.m_listSnapshot.Count == 0)
			{
				return;
			}
			if (this.m_listSnapshot != null && this.m_listSnapshot.Count > 0)
			{
				if (MessageBox.Show("Unsaved data will be lost. Continue?", "RAON-Spec", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
				{
					return;
				}
				for (int i = 0; i < this.m_listSnapshot.Count; i++)
				{
					this.m_listSnapshot[i].Finalize();
				}
				this.m_listSnapshot.Clear();
				this.m_listSnapshot = null;
				this.m_listSnapshot = new List<ImageChartControl>();
				this.m_bIsCheckedAll = false;
				this.pn_snapshotList.Controls.Clear();
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000503A0 File Offset: 0x0004E5A0
		private void btn_saveSnapshot_Click(object sender, EventArgs e)
		{
			if (this.m_listSnapshot == null || this.m_listSnapshot.Count == 0)
			{
				return;
			}
			this.UpdateLog("Save snapshot");
			try
			{
				if (this.m_listSnapshot != null && this.m_listSnapshot.Count != 0)
				{
					this.UpdateStatus("Save snapshot", true);
					string strUserComment = this.tbx_userComment.Text;
					if (strUserComment == "")
					{
						strUserComment = null;
					}
					string strPrefix = this.tbx_snapshotPrefix.Text;
					if (strPrefix == "none" || strPrefix == "")
					{
						strPrefix = null;
					}
					for (int i = 0; i < this.m_listSnapshot.Count; i++)
					{
						int iIdx = -1;
						if (!this.rbtn_snapshotTimeSeries.Checked && this.rbtn_snapshotIndexSeries.Checked)
						{
							iIdx = i;
						}
						if (this.m_listSnapshot[i].m_bIsChecked)
						{
							if (this.rbtn_snapshotWithNone.Checked)
							{
								this.m_listSnapshot[i].SaveData(iIdx, strPrefix, strUserComment);
							}
							else if (this.rbtn_snapshotWithCsv.Checked)
							{
								this.m_listSnapshot[i].SaveData(0, iIdx, strPrefix, this.ckb_exportWithHeaderData.Checked, strUserComment);
							}
							else if (this.rbtn_snapshotWithTxt.Checked)
							{
								this.m_listSnapshot[i].SaveData(1, iIdx, strPrefix, this.ckb_exportWithHeaderData.Checked, strUserComment);
							}
						}
					}
					this.UpdateStatus("Snapshot saved", false);
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
				this.UpdateStatus("Snapshot saved", false);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00050568 File Offset: 0x0004E768
		private void btn_imageSnapshot_Click(object sender, EventArgs e)
		{
			this.UpdateLog("Image snapshot");
			try
			{
				if (this.m_bIsProcessMapping || this.m_bIsScanning || this.m_bIsAcquiringSingle || this.m_bIsAcquiringSingle)
				{
					MessageBox.Show("During acquisition process can not get snapshot.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					if (this.m_listSnapshot == null || this.m_listSnapshot.Count == 0)
					{
						this.m_listSnapshot = new List<ImageChartControl>();
					}
					if (this.m_listSnapshot.Count >= 20)
					{
						MessageBox.Show("Snapshots can not be captured over 20.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						string strPath = this.m_sysParam.m_strSnapshotPath;
						if (this.m_listSnapshot.Count == 0)
						{
							ImageChartControl imageChartControl = new ImageChartControl(strPath);
							imageChartControl.SetSpectrum(this, null, null);
							imageChartControl.SetImage(this, this.m_sysParam, this.m_bmpOpticalImage);
							this.m_listSnapshot.Add(imageChartControl);
						}
						else if (this.m_listSnapshot[this.m_listSnapshot.Count - 1].m_bmp == null)
						{
							this.m_listSnapshot[this.m_listSnapshot.Count - 1].SetImage(this, this.m_sysParam, this.m_bmpOpticalImage);
						}
						else
						{
							ImageChartControl imageChartControl2 = new ImageChartControl(strPath);
							imageChartControl2.SetSpectrum(this, null, null);
							imageChartControl2.SetImage(this, this.m_sysParam, this.m_bmpOpticalImage);
							this.m_listSnapshot.Add(imageChartControl2);
						}
						this.pn_snapshotList.Controls.Clear();
						this.pn_snapshotList.SuspendLayout();
						for (int i = 0; i < this.m_listSnapshot.Count; i++)
						{
							this.pn_snapshotList.Controls.Add(this.m_listSnapshot[i]);
							this.m_listSnapshot[i].Top = 4 + i * this.m_listSnapshot[i].Height;
						}
						this.pn_snapshotList.ResumeLayout();
						this.pn_snapshotList.AutoScrollPosition = new Point(Math.Abs(this.pn_snapshotList.AutoScrollPosition.X), this.m_listSnapshot.Count * (this.m_listSnapshot[0].Height - 10));
					}
				}
			}
			catch (Exception ex)
			{
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000507D4 File Offset: 0x0004E9D4
		private void btn_changeScreen_Click(object sender, EventArgs e)
		{
			Screen[] monitor = Screen.AllScreens;
			if (monitor.Length > 1)
			{
				int iCurrentScreen = 0;
				for (int i = 0; i < monitor.Length; i++)
				{
					if (monitor[i].Bounds.Contains(base.Bounds))
					{
						iCurrentScreen = i;
						break;
					}
				}
				iCurrentScreen++;
				if (iCurrentScreen == monitor.Length)
				{
					iCurrentScreen = 0;
				}
				base.Location = new Point(monitor[iCurrentScreen].Bounds.X, monitor[iCurrentScreen].Bounds.Y);
				base.Size = monitor[iCurrentScreen].WorkingArea.Size;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00050868 File Offset: 0x0004EA68
		private void btn_AutoShutterNDFilter_Click(object sender, EventArgs e)
		{
			try
			{
				this.btn_AutoShutterNDFilter.Click -= this.btn_AutoShutterNDFilter_Click;
				if (!this.m_blsviewGuideBeam)
				{
					this.m_blsviewGuideBeam = true;
					this.btn_AutoShutterNDFilter.Text = "Return";
					int iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
					if (iNDFilterMode != 0)
					{
						if (iNDFilterMode == 1)
						{
							this.m_dCurrentLaser = Convert.ToDouble(this.numUpDown_ndFilter.Value);
							this.numUpDown_ndFilter.Value = this.numUpDown_ndFilter.Minimum;
						}
					}
					else
					{
						this.m_dCurrentLaserIndex = this.cbx_ndFilter.SelectedIndex;
						this.cbx_ndFilter.SelectedIndex = 0;
					}
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.rbtn_shutterOpen.Checked = true;
						}
					}
					else
					{
						this.m_andorIdusControl.rbtn_shutterOpen.Checked = true;
					}
				}
				else
				{
					this.m_blsviewGuideBeam = false;
					this.btn_AutoShutterNDFilter.Text = "Guide Beam";
					SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
					if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
					{
						if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
						{
							this.m_andorEMControl.rbtn_shutterAuto.Checked = true;
						}
					}
					else
					{
						this.m_andorIdusControl.rbtn_shutterAuto.Checked = true;
					}
					int iNDFilterMode = this.m_sysParam.m_motor.m_iNDFilterMode;
					if (iNDFilterMode != 0)
					{
						if (iNDFilterMode == 1)
						{
							this.numUpDown_ndFilter.Value = Convert.ToDecimal(this.m_dCurrentLaser);
						}
					}
					else
					{
						this.cbx_ndFilter.SelectedIndex = this.m_dCurrentLaserIndex;
					}
				}
				this.btn_AutoShutterNDFilter.Click += this.btn_AutoShutterNDFilter_Click;
			}
			catch (Exception ex)
			{
				this.btn_AutoShutterNDFilter.Click += this.btn_AutoShutterNDFilter_Click;
				this.UpdateLog(ex.Message);
				this.UpdateLog(ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00050A60 File Offset: 0x0004EC60
		private void SetZeroPointCrosshair()
		{
			FreeformPointLineSeries freeformPointLineSeries = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[0];
			freeformPointLineSeries.Visible = true;
			freeformPointLineSeries.Points[0].X = 0.0;
			freeformPointLineSeries.Points[1].X = 0.0;
			freeformPointLineSeries.Points[0].Y = -99999999.0;
			freeformPointLineSeries.Points[1].Y = 99999999.0;
			FreeformPointLineSeries freeformPointLineSeries2 = this.chart_mapMergedImage.ViewXY.FreeformPointLineSeries[1];
			freeformPointLineSeries2.Visible = true;
			freeformPointLineSeries2.Points[0].X = -99999999.0;
			freeformPointLineSeries2.Points[1].X = 99999999.0;
			freeformPointLineSeries2.Points[0].Y = 0.0;
			freeformPointLineSeries2.Points[1].Y = 0.0;
			this.m_selectedIntensityPoint = new IntensityPoint(0.0, 0.0, 0.0, default(Color));
		}

		// Token: 0x04000243 RID: 579
		private bool m_bIsFormActivated;

		// Token: 0x04000244 RID: 580
		private LoadingForm m_loadingForm;

		// Token: 0x04000245 RID: 581
		private LightningChartUltimate chart_spectrum;

		// Token: 0x04000246 RID: 582
		private LightningChartUltimate chart_spectrumImage;

		// Token: 0x04000247 RID: 583
		private LightningChartUltimate chart_3dSpectrum;

		// Token: 0x04000248 RID: 584
		private LightningChartUltimate chart_opticalImage;

		// Token: 0x04000249 RID: 585
		private LightningChartUltimate chart_mapAccumSpectrum;

		// Token: 0x0400024A RID: 586
		private LightningChartUltimate chart_mapSingleSpectrum;

		// Token: 0x0400024B RID: 587
		private LightningChartUltimate chart_mapMergedImage;

		// Token: 0x0400024C RID: 588
		private LightningChartUltimate chart_mapOpticalImage;

		// Token: 0x0400024D RID: 589
		private MapRoiViewControl mapRoiViewControl1;

		// Token: 0x0400024E RID: 590
		private MapRoiViewControl mapRoiViewControl2;

		// Token: 0x0400024F RID: 591
		private MapRoiViewControl mapRoiViewControl3;

		// Token: 0x04000250 RID: 592
		private AndorCCDControl m_andorIdusControl;

		// Token: 0x04000251 RID: 593
		private AndorEMCCDControl m_andorEMControl;

		// Token: 0x04000252 RID: 594
		private MightexCCDControl m_mightexCcdControl;

		// Token: 0x04000253 RID: 595
		private ToupTekCCDControl m_touptekCcdControl;

		// Token: 0x04000254 RID: 596
		private PointGreyCCDControl m_pointGreyCcdControl;

		// Token: 0x04000255 RID: 597
		private StageControl m_stageControl;

		// Token: 0x04000256 RID: 598
		private MotorControl m_motorControl;

		// Token: 0x04000257 RID: 599
		private SysParam m_sysParam;

		// Token: 0x04000258 RID: 600
		private SysParam m_tempSysParam;

		// Token: 0x04000259 RID: 601
		private StatusForm m_statusForm;

		// Token: 0x0400025A RID: 602
		private bool m_bIsInitializeSpectroCcd;

		// Token: 0x0400025B RID: 603
		private bool m_bIsInitializeImageCcd;

		// Token: 0x0400025C RID: 604
		private bool m_bIsInitializeStage;

		// Token: 0x0400025D RID: 605
		private bool m_bIsInitializeMotor;

		// Token: 0x0400025E RID: 606
		private bool m_bIsRecording;

		// Token: 0x0400025F RID: 607
		private bool m_bIsInitialized;

		// Token: 0x04000260 RID: 608
		private VideoWriter m_videoWriter;

		// Token: 0x04000261 RID: 609
		private Thread m_threadRecord;

		// Token: 0x04000262 RID: 610
		private bool m_bIsAcquiringSingle;

		// Token: 0x04000263 RID: 611
		private bool m_bIsAcquiringRealTime;

		// Token: 0x04000264 RID: 612
		private bool m_bIsAcqDone;

		// Token: 0x04000265 RID: 613
		private SpectrumData m_spectrumData;

		// Token: 0x04000266 RID: 614
		private int m_iWindowSize = 50;

		// Token: 0x04000267 RID: 615
		private int m_iWindowStart;

		// Token: 0x04000268 RID: 616
		private int m_iWindowEnd = 49;

		// Token: 0x04000269 RID: 617
		private int m_iCrosshairPos;

		// Token: 0x0400026A RID: 618
		private int m_iSelectedRoi = -1;

		// Token: 0x0400026B RID: 619
		private int m_iSelectedBand = -1;

		// Token: 0x0400026C RID: 620
		private int m_iOrgKineticCount;

		// Token: 0x0400026D RID: 621
		private Thread m_threadAcquireSingle;

		// Token: 0x0400026E RID: 622
		private Thread m_threadAcquireRealTime;

		// Token: 0x0400026F RID: 623
		private Constants.CHART_UPDATE_TYPE m_chartUpdateType;

		// Token: 0x04000270 RID: 624
		private ToolTip m_toolTip;

		// Token: 0x04000271 RID: 625
		private bool m_bIsScanning;

		// Token: 0x04000272 RID: 626
		private bool m_bIsScanningDone;

		// Token: 0x04000273 RID: 627
		private bool m_bIsPositioning;

		// Token: 0x04000274 RID: 628
		private bool m_bIsCapturing;

		// Token: 0x04000275 RID: 629
		private bool m_bIsPosSetDone;

		// Token: 0x04000276 RID: 630
		private bool m_bIsNewImageAcquired;

		// Token: 0x04000277 RID: 631
		private double m_dScanningStart;

		// Token: 0x04000278 RID: 632
		private double m_dScanningEnd;

		// Token: 0x04000279 RID: 633
		private double m_dScanningStep;

		// Token: 0x0400027A RID: 634
		private double m_dScanningZStep;

		// Token: 0x0400027B RID: 635
		private double m_dScanningOrgPosX;

		// Token: 0x0400027C RID: 636
		private double m_dScanningOrgPosY;

		// Token: 0x0400027D RID: 637
		private double m_dScanningOrgPosZ;

		// Token: 0x0400027E RID: 638
		private int m_iScanningCount;

		// Token: 0x0400027F RID: 639
		private int m_iCurrentScanningCount;

		// Token: 0x04000280 RID: 640
		private int m_iCurrentPositionCount;

		// Token: 0x04000281 RID: 641
		private List<Point> m_listScanningPosition;

		// Token: 0x04000282 RID: 642
		private List<ImageChartControl> m_listMultiPointShot;

		// Token: 0x04000283 RID: 643
		private Thread m_threadScanning;

		// Token: 0x04000284 RID: 644
		private ManualResetEvent m_positionEvent;

		// Token: 0x04000285 RID: 645
		private bool m_bIsCheckedAll;

		// Token: 0x04000286 RID: 646
		private List<ImageChartControl> m_listSnapshot;

		// Token: 0x04000287 RID: 647
		private bool m_bIsProcessMapping;

		// Token: 0x04000288 RID: 648
		private bool m_bIsDisplayArithmetic;

		// Token: 0x04000289 RID: 649
		private bool m_bEnableDisplayMapping;

		// Token: 0x0400028A RID: 650
		private bool m_bIsRoiRegionChanging;

		// Token: 0x0400028B RID: 651
		private bool m_bIsMappingDone;

		// Token: 0x0400028C RID: 652
		private bool m_bIsDisplayMappingDone;

		// Token: 0x0400028D RID: 653
		private MappingData m_mappingData;

		// Token: 0x0400028E RID: 654
		private List<MapRoiViewControl> m_listMapRoiViewControl;

		// Token: 0x0400028F RID: 655
		private SpectrumData.ArithmeticParam m_mapArithmeticParam;

		// Token: 0x04000290 RID: 656
		private Constants.MAPPING_STATUS m_mappingStatus;

		// Token: 0x04000291 RID: 657
		private Constants.CHART_UPDATE_TYPE m_mapChartUpdateType;

		// Token: 0x04000292 RID: 658
		private double m_dMapStepXY = 0.2;

		// Token: 0x04000293 RID: 659
		private double m_dMapStepZ = 0.2;

		// Token: 0x04000294 RID: 660
		private double m_dMovingDistanceX;

		// Token: 0x04000295 RID: 661
		private double m_dMovingDistanceY;

		// Token: 0x04000296 RID: 662
		private double m_dMovingDistanceZ;

		// Token: 0x04000297 RID: 663
		private double m_dMapPosOffset;

		// Token: 0x04000298 RID: 664
		private double m_dMovingVelocity;

		// Token: 0x04000299 RID: 665
		private double m_dOriginPosX;

		// Token: 0x0400029A RID: 666
		private double m_dOriginPosY;

		// Token: 0x0400029B RID: 667
		private double m_dOriginPosZ;

		// Token: 0x0400029C RID: 668
		private double m_dZScaleFactor = 0.15;

		// Token: 0x0400029D RID: 669
		private double[] m_dMapXAxisData;

		// Token: 0x0400029E RID: 670
		private int m_iMapSizeX = 2;

		// Token: 0x0400029F RID: 671
		private int m_iMapSizeY = 2;

		// Token: 0x040002A0 RID: 672
		private int m_iMapSizeZ = 1;

		// Token: 0x040002A1 RID: 673
		private int m_iPointCount;

		// Token: 0x040002A2 RID: 674
		private int m_iLineCount;

		// Token: 0x040002A3 RID: 675
		private int m_iDepthCount;

		// Token: 0x040002A4 RID: 676
		private int m_iSelectedPosX;

		// Token: 0x040002A5 RID: 677
		private int m_iSelectedPosY;

		// Token: 0x040002A6 RID: 678
		private int m_iSelectedPosZ;

		// Token: 0x040002A7 RID: 679
		private int m_iMapWindowSize = 50;

		// Token: 0x040002A8 RID: 680
		private int m_iMapWindowStart;

		// Token: 0x040002A9 RID: 681
		private int m_iMapWindowEnd = 49;

		// Token: 0x040002AA RID: 682
		private int m_iMapCrosshairPos;

		// Token: 0x040002AB RID: 683
		private int m_iMapSelectedRoi = -1;

		// Token: 0x040002AC RID: 684
		private int m_iMapSelectedBand = -1;

		// Token: 0x040002AD RID: 685
		private int m_iStackInterpFactor = 200;

		// Token: 0x040002AE RID: 686
		private RectangleF m_rectDisplayMapArea;

		// Token: 0x040002AF RID: 687
		private RectangleF m_rectCurrentMapArea;

		// Token: 0x040002B0 RID: 688
		private Thread m_threadProcessMapping;

		// Token: 0x040002B1 RID: 689
		private Thread m_threadDisplayMapping;

		// Token: 0x040002B2 RID: 690
		private Bitmap m_bmpMapOpticalImage;

		// Token: 0x040002B3 RID: 691
		private AnnotationXY m_mapOpticalImageAnnotation;

		// Token: 0x040002B4 RID: 692
		private IntensityPoint m_selectedIntensityPoint;

		// Token: 0x040002B5 RID: 693
		private Color m_mapMergedMinColor = Color.Black;

		// Token: 0x040002B6 RID: 694
		private Color m_mapMergedMaxColor = Color.White;

		// Token: 0x040002B7 RID: 695
		private Color m_mapMergedCrosshairColor = Color.Cyan;

		// Token: 0x040002B8 RID: 696
		private bool m_bIsMapCrosshairVisible = true;

		// Token: 0x040002B9 RID: 697
		private bool m_blsviewGuideBeam;

		// Token: 0x040002BA RID: 698
		private double m_dCurrentLaser = 99.0;

		// Token: 0x040002BB RID: 699
		private int m_dCurrentLaserIndex;

		// Token: 0x040002BC RID: 700
		private MainForm.MAP_IMAGE_UPDATE_TYPE m_mapImageUpdateType;

		// Token: 0x040002BD RID: 701
		private int m_iPrevCalUnitIdx;

		// Token: 0x040002BE RID: 702
		private bool m_bIsAutoCalibration;

		// Token: 0x040002BF RID: 703
		private List<double> m_listManualCalibrationPixels;

		// Token: 0x040002C0 RID: 704
		private List<double> m_listManualCalibrationWavelengths;

		// Token: 0x040002C1 RID: 705
		private bool m_bIsImageCcdAcquiring;

		// Token: 0x040002C2 RID: 706
		private bool m_bIsOpticalImageRecording;

		// Token: 0x040002C3 RID: 707
		private AnnotationXY m_opticalImageAnnotation;

		// Token: 0x040002C4 RID: 708
		private Point m_ptLineStart;

		// Token: 0x040002C5 RID: 709
		private Point m_ptLineEnd;

		// Token: 0x040002C6 RID: 710
		private int m_iTargetLength;

		// Token: 0x040002C7 RID: 711
		private int m_iLastTick;

		// Token: 0x040002C8 RID: 712
		private int m_iFrameCount;

		// Token: 0x040002C9 RID: 713
		private long m_lStartTime;

		// Token: 0x040002CA RID: 714
		private Stopwatch m_stopwatch;

		// Token: 0x040002CB RID: 715
		private Bitmap m_bmpOpticalImage;

		// Token: 0x040002CC RID: 716
		private VideoWriter m_opticalImageVideoWriter;

		// Token: 0x040002CD RID: 717
		internal Toupcam _toupCam;

		// Token: 0x040002CE RID: 718
		internal Bitmap _bmp;

		// Token: 0x040002CF RID: 719
		private Thread m_threadInitializeStage;

		// Token: 0x040002D0 RID: 720
		private Thread m_threadInitializeMotor;

		// Token: 0x040002D1 RID: 721
		private double[] m_dNDFilterValues;

		// Token: 0x040002D2 RID: 722
		private const int WM_LBUTTONDOWN = 513;

		// Token: 0x040002D3 RID: 723
		private const int WM_LBUTTONUP = 514;

		// Token: 0x040002D4 RID: 724
		private const int WM_LBUTTONDBLCLK = 515;

		// Token: 0x040002D5 RID: 725
		private const int WM_RBUTTONDOWN = 516;

		// Token: 0x040002D6 RID: 726
		private const int WM_RBUTTONUP = 517;

		// Token: 0x040002D7 RID: 727
		private const int WM_RBUTTONDBLCLK = 518;

		// Token: 0x040002D8 RID: 728
		private const int WM_MOUSEWHEEL = 522;

		// Token: 0x040002D9 RID: 729
		private const int WM_MOUSEHWHEEL = 526;

		// Token: 0x040002DA RID: 730
		private const int CURSOR_SHOWING = 1;

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x060005D7 RID: 1495
		private delegate void delUpdateLog(string strMsg);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x060005DB RID: 1499
		private delegate void delUpdateChart();

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x060005DF RID: 1503
		private delegate void delUpdateOpticalImageChart();

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x060005E3 RID: 1507
		private delegate void delUpdateSpectrumImageChart();

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x060005E7 RID: 1511
		private delegate void delUpdate3DChart();

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x060005EB RID: 1515
		private delegate void delUpdateROI();

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x060005EF RID: 1519
		private delegate void delUpdateProgress(int iMax, int iValue);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x060005F3 RID: 1523
		private delegate void delUpdateSnapshot(int iScrollPos, int iType);

		// Token: 0x02000061 RID: 97
		private enum MAP_IMAGE_UPDATE_TYPE
		{
			// Token: 0x040007AE RID: 1966
			IMAGE,
			// Token: 0x040007AF RID: 1967
			CROSSHAIR
		}

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060005F7 RID: 1527
		private delegate void delUpdateMapSingleChart();

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060005FB RID: 1531
		private delegate void delUpdateMapAccumChart();

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060005FF RID: 1535
		private delegate void delUpdateMapOpticalImage();

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000603 RID: 1539
		private delegate void delUpdateMapMergedImage();

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000607 RID: 1543
		private delegate void delUpdateMapROIImage();

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x0600060B RID: 1547
		private delegate void delUpdateMapInformation();

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x0600060F RID: 1551
		private delegate void delUpdateMapProgress();

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x06000613 RID: 1555
		private delegate void delUpdateMapArithmeticResult();

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000617 RID: 1559
		private delegate void delUpdateOpticalImage(Bitmap bmpOpticalImage);

		// Token: 0x0200006B RID: 107
		private struct CURSORINFO
		{
			// Token: 0x040007B0 RID: 1968
			public int cbSize;

			// Token: 0x040007B1 RID: 1969
			public int flags;

			// Token: 0x040007B2 RID: 1970
			public IntPtr hCursor;

			// Token: 0x040007B3 RID: 1971
			public MainForm.POINTAPI ptScreenPos;
		}

		// Token: 0x0200006C RID: 108
		private struct POINTAPI
		{
			// Token: 0x040007B4 RID: 1972
			public int x;

			// Token: 0x040007B5 RID: 1973
			public int y;
		}
	}
}
