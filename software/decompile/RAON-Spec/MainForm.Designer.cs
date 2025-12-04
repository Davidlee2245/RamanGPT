namespace RAON_Spec
{
	// Token: 0x0200000C RID: 12
	public partial class MainForm : global::System.Windows.Forms.Form, global::System.Windows.Forms.IMessageFilter
	{
		// Token: 0x0600034C RID: 844 RVA: 0x00050BA4 File Offset: 0x0004EDA4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00050BC4 File Offset: 0x0004EDC4
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::RAON_Spec.MainForm));
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lb_title = new global::System.Windows.Forms.Label();
			this.btn_changeScreen = new global::System.Windows.Forms.Button();
			this.btn_minimize = new global::System.Windows.Forms.Button();
			this.btn_exit = new global::System.Windows.Forms.Button();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panel4 = new global::System.Windows.Forms.Panel();
			this.tabControl_mainArea = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage4 = new global::MetroFramework.Controls.MetroTabPage();
			this.panel90 = new global::System.Windows.Forms.Panel();
			this.tabControl_chartArea = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage2 = new global::MetroFramework.Controls.MetroTabPage();
			this.panel12 = new global::System.Windows.Forms.Panel();
			this.pn_spectrumChart = new global::System.Windows.Forms.Panel();
			this.panel13 = new global::System.Windows.Forms.Panel();
			this.ckb_chartAutoFit = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel71 = new global::System.Windows.Forms.Panel();
			this.ckb_showCrosshair = new global::MetroFramework.Controls.MetroCheckBox();
			this.lb_valuePixel = new global::System.Windows.Forms.Label();
			this.label7 = new global::System.Windows.Forms.Label();
			this.lb_valueCounts = new global::System.Windows.Forms.Label();
			this.label8 = new global::System.Windows.Forms.Label();
			this.lb_valueX = new global::System.Windows.Forms.Label();
			this.label9 = new global::System.Windows.Forms.Label();
			this.panel22 = new global::System.Windows.Forms.Panel();
			this.btn_chartSaveImage = new global::System.Windows.Forms.Button();
			this.panel14 = new global::System.Windows.Forms.Panel();
			this.ckb_showPeakData = new global::MetroFramework.Controls.MetroCheckBox();
			this.vScrollBar_2DPixelIndex = new global::System.Windows.Forms.VScrollBar();
			this.pn_spectrumTool = new global::System.Windows.Forms.Panel();
			this.btn_removeRoi = new global::System.Windows.Forms.Button();
			this.btn_addRoi = new global::System.Windows.Forms.Button();
			this.panel17 = new global::System.Windows.Forms.Panel();
			this.panel18 = new global::System.Windows.Forms.Panel();
			this.panel33 = new global::System.Windows.Forms.Panel();
			this.panel19 = new global::System.Windows.Forms.Panel();
			this.numUpDown_backSubPolyOrder = new global::System.Windows.Forms.NumericUpDown();
			this.panel20 = new global::System.Windows.Forms.Panel();
			this.ckb_backSub = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel21 = new global::System.Windows.Forms.Panel();
			this.btn_backSub = new global::System.Windows.Forms.Button();
			this.panel23 = new global::System.Windows.Forms.Panel();
			this.numUpDown_peakCount = new global::System.Windows.Forms.NumericUpDown();
			this.ckb_findPeak = new global::System.Windows.Forms.CheckBox();
			this.hScrollBar_2DKineticIndex = new global::System.Windows.Forms.HScrollBar();
			this.pn_spectrumAnalysis = new global::System.Windows.Forms.Panel();
			this.metroTabControl4 = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage7 = new global::MetroFramework.Controls.MetroTabPage();
			this.listView_arithmetic = new global::System.Windows.Forms.ListView();
			this.columnHeader4 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader5 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader6 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader7 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader8 = new global::System.Windows.Forms.ColumnHeader();
			this.panel25 = new global::System.Windows.Forms.Panel();
			this.cbx_Roi2 = new global::MetroFramework.Controls.MetroComboBox();
			this.metroLabel11 = new global::MetroFramework.Controls.MetroLabel();
			this.panel26 = new global::System.Windows.Forms.Panel();
			this.cbx_Roi1 = new global::MetroFramework.Controls.MetroComboBox();
			this.metroLabel12 = new global::MetroFramework.Controls.MetroLabel();
			this.metroTabControl5 = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage10 = new global::MetroFramework.Controls.MetroTabPage();
			this.listView_roiList = new global::System.Windows.Forms.ListView();
			this.columnHeader1 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new global::System.Windows.Forms.ColumnHeader();
			this.metroTabPage11 = new global::MetroFramework.Controls.MetroTabPage();
			this.pn_spectrumImage = new global::System.Windows.Forms.Panel();
			this.panel27 = new global::System.Windows.Forms.Panel();
			this.btn_imageChartSaveImage = new global::System.Windows.Forms.Button();
			this.hScrollBar_imageKineticIndex = new global::System.Windows.Forms.HScrollBar();
			this.metroTabPage12 = new global::MetroFramework.Controls.MetroTabPage();
			this.pn_3dSpectrum = new global::System.Windows.Forms.Panel();
			this.panel28 = new global::System.Windows.Forms.Panel();
			this.btn_3dChartSaveImage = new global::System.Windows.Forms.Button();
			this.vScrollBar_3DPixelIndex = new global::System.Windows.Forms.VScrollBar();
			this.hScrollBar_3DKineticIndex = new global::System.Windows.Forms.HScrollBar();
			this.pn_spectrumAcquisition = new global::System.Windows.Forms.Panel();
			this.btn_spectrumSnapshot = new global::System.Windows.Forms.Button();
			this.btn_acquireRealTime = new global::System.Windows.Forms.Button();
			this.btn_acquireSingle = new global::System.Windows.Forms.Button();
			this.panel92 = new global::System.Windows.Forms.Panel();
			this.panel93 = new global::System.Windows.Forms.Panel();
			this.panel91 = new global::System.Windows.Forms.Panel();
			this.panel94 = new global::System.Windows.Forms.Panel();
			this.panel98 = new global::System.Windows.Forms.Panel();
			this.pn_opticalImageChart = new global::System.Windows.Forms.Panel();
			this.panel56 = new global::System.Windows.Forms.Panel();
			this.ckb_showLensInfo = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel63 = new global::System.Windows.Forms.Panel();
			this.lb_fps = new global::System.Windows.Forms.Label();
			this.ckb_showLaserSpot = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel101 = new global::System.Windows.Forms.Panel();
			this.tabControl_stageLensControl = new global::MetroFramework.Controls.MetroTabControl();
			this.tabPage_lensCalibration = new global::MetroFramework.Controls.MetroTabPage();
			this.ckbViewRange = new global::System.Windows.Forms.CheckBox();
			this.btn_lensInfoApply = new global::System.Windows.Forms.Button();
			this.btn_lensInfoSave = new global::System.Windows.Forms.Button();
			this.tbx_selectedLensOffsetY = new global::System.Windows.Forms.TextBox();
			this.tbx_newLensOffsetY = new global::System.Windows.Forms.TextBox();
			this.label29 = new global::System.Windows.Forms.Label();
			this.tbx_selectedLensOffsetX = new global::System.Windows.Forms.TextBox();
			this.tbx_newLensOffsetX = new global::System.Windows.Forms.TextBox();
			this.label30 = new global::System.Windows.Forms.Label();
			this.tbx_selectedLensStartY = new global::System.Windows.Forms.TextBox();
			this.tbx_newLensStartY = new global::System.Windows.Forms.TextBox();
			this.label47 = new global::System.Windows.Forms.Label();
			this.label54 = new global::System.Windows.Forms.Label();
			this.cbx_lensList = new global::MetroFramework.Controls.MetroComboBox();
			this.tbx_selectedLensStartX = new global::System.Windows.Forms.TextBox();
			this.tbx_newLensStartX = new global::System.Windows.Forms.TextBox();
			this.label28 = new global::System.Windows.Forms.Label();
			this.label31 = new global::System.Windows.Forms.Label();
			this.label48 = new global::System.Windows.Forms.Label();
			this.tbx_selectedLensWidth = new global::System.Windows.Forms.TextBox();
			this.tbx_targetLength = new global::System.Windows.Forms.TextBox();
			this.label57 = new global::System.Windows.Forms.Label();
			this.tbx_newLensName = new global::System.Windows.Forms.TextBox();
			this.tbx_selectedLensHeight = new global::System.Windows.Forms.TextBox();
			this.tbx_newLensHeight = new global::System.Windows.Forms.TextBox();
			this.label49 = new global::System.Windows.Forms.Label();
			this.tbx_newLensWidth = new global::System.Windows.Forms.TextBox();
			this.tabPage_stageControl = new global::MetroFramework.Controls.MetroTabPage();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label1 = new global::System.Windows.Forms.Label();
			this.label51 = new global::System.Windows.Forms.Label();
			this.label52 = new global::System.Windows.Forms.Label();
			this.label53 = new global::System.Windows.Forms.Label();
			this.tbx_stageXUnit = new global::System.Windows.Forms.TextBox();
			this.tbx_stageZMovement = new global::System.Windows.Forms.TextBox();
			this.tbx_stageYUnit = new global::System.Windows.Forms.TextBox();
			this.label77 = new global::System.Windows.Forms.Label();
			this.tbx_stageZUnit = new global::System.Windows.Forms.TextBox();
			this.label33 = new global::System.Windows.Forms.Label();
			this.ckb_stageInitAtProgramStartup = new global::MetroFramework.Controls.MetroCheckBox();
			this.tbx_stageZPos = new global::System.Windows.Forms.TextBox();
			this.btn_setCurrentStagePos = new global::System.Windows.Forms.Button();
			this.tbx_stageYPos = new global::System.Windows.Forms.TextBox();
			this.btn_stageAbsMove = new global::System.Windows.Forms.Button();
			this.tbx_stageXPos = new global::System.Windows.Forms.TextBox();
			this.label46 = new global::System.Windows.Forms.Label();
			this.cbx_stageAbsPosList = new global::MetroFramework.Controls.MetroComboBox();
			this.label37 = new global::System.Windows.Forms.Label();
			this.label36 = new global::System.Windows.Forms.Label();
			this.panel104 = new global::System.Windows.Forms.Panel();
			this.panel105 = new global::System.Windows.Forms.Panel();
			this.pn_opticalImageAcquisition = new global::System.Windows.Forms.Panel();
			this.btn_AutoShutterNDFilter = new global::System.Windows.Forms.Button();
			this.btn_recordOpticalImage = new global::System.Windows.Forms.Button();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cbx_currentLens = new global::MetroFramework.Controls.MetroComboBox();
			this.btn_imageSnapshot = new global::System.Windows.Forms.Button();
			this.btn_playImageCcd = new global::System.Windows.Forms.Button();
			this.panel99 = new global::System.Windows.Forms.Panel();
			this.panel100 = new global::System.Windows.Forms.Panel();
			this.panel95 = new global::System.Windows.Forms.Panel();
			this.panel97 = new global::System.Windows.Forms.Panel();
			this.panel102 = new global::System.Windows.Forms.Panel();
			this.panel114 = new global::System.Windows.Forms.Panel();
			this.pn_snapshotList = new global::System.Windows.Forms.Panel();
			this.panel116 = new global::System.Windows.Forms.Panel();
			this.panel117 = new global::System.Windows.Forms.Panel();
			this.panel115 = new global::System.Windows.Forms.Panel();
			this.panel16 = new global::System.Windows.Forms.Panel();
			this.rbtn_snapshotTimeSeries = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_snapshotIndexSeries = new global::MetroFramework.Controls.MetroRadioButton();
			this.lb_snapshotPath = new global::System.Windows.Forms.Label();
			this.btn_selectSnapshotPath = new global::System.Windows.Forms.Button();
			this.label55 = new global::System.Windows.Forms.Label();
			this.btn_snapshotCheckAll = new global::System.Windows.Forms.Button();
			this.btn_snapshotRemoveAll = new global::System.Windows.Forms.Button();
			this.btn_saveSnapshot = new global::System.Windows.Forms.Button();
			this.rbtn_snapshotWithNone = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_snapshotWithCsv = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_snapshotWithTxt = new global::MetroFramework.Controls.MetroRadioButton();
			this.metroTabPage9 = new global::MetroFramework.Controls.MetroTabPage();
			this.panel119 = new global::System.Windows.Forms.Panel();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.panel120 = new global::System.Windows.Forms.Panel();
			this.pn_mapAccumSpectrum = new global::System.Windows.Forms.Panel();
			this.panel121 = new global::System.Windows.Forms.Panel();
			this.ckb_mapChartAutoFit = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel82 = new global::System.Windows.Forms.Panel();
			this.ckb_showMapCrosshair = new global::MetroFramework.Controls.MetroCheckBox();
			this.btn_mapAccumChartSaveImage = new global::System.Windows.Forms.Button();
			this.panel122 = new global::System.Windows.Forms.Panel();
			this.pn_mapSingleSpectrum = new global::System.Windows.Forms.Panel();
			this.panel123 = new global::System.Windows.Forms.Panel();
			this.lb_mapValuePixel = new global::System.Windows.Forms.Label();
			this.label56 = new global::System.Windows.Forms.Label();
			this.lb_mapValueCounts = new global::System.Windows.Forms.Label();
			this.label58 = new global::System.Windows.Forms.Label();
			this.lb_mapValueX = new global::System.Windows.Forms.Label();
			this.label63 = new global::System.Windows.Forms.Label();
			this.panel124 = new global::System.Windows.Forms.Panel();
			this.btn_mapSaveSingleSpectrum = new global::System.Windows.Forms.Button();
			this.btn_mapSingleChartSaveImage = new global::System.Windows.Forms.Button();
			this.metroTabControl1 = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage5 = new global::MetroFramework.Controls.MetroTabPage();
			this.pn_mapOpticalImageChart = new global::System.Windows.Forms.Panel();
			this.panel125 = new global::System.Windows.Forms.Panel();
			this.btn_opticalImageCopyToClipboard = new global::System.Windows.Forms.Button();
			this.btn_opticalImageSaveImage = new global::System.Windows.Forms.Button();
			this.panel126 = new global::System.Windows.Forms.Panel();
			this.panel29 = new global::System.Windows.Forms.Panel();
			this.vScrollBar_mapDepth = new global::System.Windows.Forms.VScrollBar();
			this.panel141 = new global::System.Windows.Forms.Panel();
			this.panel151 = new global::System.Windows.Forms.Panel();
			this.numUpDown_mapBackSubPolyOrder = new global::System.Windows.Forms.NumericUpDown();
			this.panel153 = new global::System.Windows.Forms.Panel();
			this.ckb_mapBackSub = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel155 = new global::System.Windows.Forms.Panel();
			this.btn_mapBackSub = new global::System.Windows.Forms.Button();
			this.panel156 = new global::System.Windows.Forms.Panel();
			this.numUpDown_mapPeakCount = new global::System.Windows.Forms.NumericUpDown();
			this.ckb_mapFindPeak = new global::System.Windows.Forms.CheckBox();
			this.panel118 = new global::System.Windows.Forms.Panel();
			this.panel133 = new global::System.Windows.Forms.Panel();
			this.metroTabControl3 = new global::MetroFramework.Controls.MetroTabControl();
			this.tabPage_roiList = new global::MetroFramework.Controls.MetroTabPage();
			this.pn_roiList = new global::System.Windows.Forms.Panel();
			this.pn_stackViewScale = new global::System.Windows.Forms.Panel();
			this.lb_mapStackScale = new global::System.Windows.Forms.Label();
			this.panel159 = new global::System.Windows.Forms.Panel();
			this.metroTabControl2 = new global::MetroFramework.Controls.MetroTabControl();
			this.metroTabPage6 = new global::MetroFramework.Controls.MetroTabPage();
			this.pn_mapMergedImageChart = new global::System.Windows.Forms.Panel();
			this.panel128 = new global::System.Windows.Forms.Panel();
			this.btn_mergedImageSaveTargetData = new global::System.Windows.Forms.Button();
			this.btn_mergedImageCopyToClipboard = new global::System.Windows.Forms.Button();
			this.btn_mergedImageSave = new global::System.Windows.Forms.Button();
			this.panel129 = new global::System.Windows.Forms.Panel();
			this.panel130 = new global::System.Windows.Forms.Panel();
			this.ckb_stackView = new global::MetroFramework.Controls.MetroCheckBox();
			this.lb_selectedPixel = new global::System.Windows.Forms.Label();
			this.rbtn_mergedImage3dView = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_mergedImage2dView = new global::MetroFramework.Controls.MetroRadioButton();
			this.panel131 = new global::System.Windows.Forms.Panel();
			this.lb_arithmeticResult = new global::System.Windows.Forms.Label();
			this.label66 = new global::System.Windows.Forms.Label();
			this.tabControl_menuList = new global::MetroFramework.Controls.MetroTabControl();
			this.tabPage_fileMenu = new global::MetroFramework.Controls.MetroTabPage();
			this.tile_loadConfig = new global::MetroFramework.Controls.MetroTile();
			this.panel39 = new global::System.Windows.Forms.Panel();
			this.tile_disconnectCCD = new global::MetroFramework.Controls.MetroTile();
			this.panel89 = new global::System.Windows.Forms.Panel();
			this.tile_record = new global::MetroFramework.Controls.MetroTile();
			this.btn_setXCalManualRange = new global::System.Windows.Forms.Button();
			this.ckb_xCalManualRange = new global::MetroFramework.Controls.MetroCheckBox();
			this.cbx_laserList = new global::MetroFramework.Controls.MetroComboBox();
			this.label22 = new global::System.Windows.Forms.Label();
			this.panel24 = new global::System.Windows.Forms.Panel();
			this.panel48 = new global::System.Windows.Forms.Panel();
			this.tile_saveConfig = new global::MetroFramework.Controls.MetroTile();
			this.tile_changeConfig = new global::MetroFramework.Controls.MetroTile();
			this.tile_exportData = new global::MetroFramework.Controls.MetroTile();
			this.panel49 = new global::System.Windows.Forms.Panel();
			this.panel50 = new global::System.Windows.Forms.Panel();
			this.panel51 = new global::System.Windows.Forms.Panel();
			this.panel15 = new global::System.Windows.Forms.Panel();
			this.ckb_saveAsRawData = new global::MetroFramework.Controls.MetroCheckBox();
			this.tbx_snapshotPrefix = new global::System.Windows.Forms.TextBox();
			this.ckb_exportWithHeaderData = new global::MetroFramework.Controls.MetroCheckBox();
			this.panel46 = new global::System.Windows.Forms.Panel();
			this.panel47 = new global::System.Windows.Forms.Panel();
			this.label21 = new global::System.Windows.Forms.Label();
			this.label23 = new global::System.Windows.Forms.Label();
			this.ckb_saveUserComment = new global::MetroFramework.Controls.MetroCheckBox();
			this.tbx_userComment = new global::System.Windows.Forms.TextBox();
			this.panel10 = new global::System.Windows.Forms.Panel();
			this.panel11 = new global::System.Windows.Forms.Panel();
			this.label3 = new global::System.Windows.Forms.Label();
			this.panel52 = new global::System.Windows.Forms.Panel();
			this.panel53 = new global::System.Windows.Forms.Panel();
			this.panel54 = new global::System.Windows.Forms.Panel();
			this.panel55 = new global::System.Windows.Forms.Panel();
			this.panel7 = new global::System.Windows.Forms.Panel();
			this.tile_fileSave = new global::MetroFramework.Controls.MetroTile();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.tile_fileOpen = new global::MetroFramework.Controls.MetroTile();
			this.tabPage_spectrographSetup = new global::MetroFramework.Controls.MetroTabPage();
			this.panel30 = new global::System.Windows.Forms.Panel();
			this.panel34 = new global::System.Windows.Forms.Panel();
			this.panel35 = new global::System.Windows.Forms.Panel();
			this.panel36 = new global::System.Windows.Forms.Panel();
			this.pn_scanning = new global::System.Windows.Forms.Panel();
			this.tbx_scanningStep = new global::System.Windows.Forms.TextBox();
			this.label10 = new global::System.Windows.Forms.Label();
			this.btn_startScanning = new global::System.Windows.Forms.Button();
			this.label17 = new global::System.Windows.Forms.Label();
			this.tbx_scanningCount = new global::System.Windows.Forms.TextBox();
			this.label13 = new global::System.Windows.Forms.Label();
			this.tbx_scanningZStep = new global::System.Windows.Forms.TextBox();
			this.tbx_scanningStart = new global::System.Windows.Forms.TextBox();
			this.label11 = new global::System.Windows.Forms.Label();
			this.label12 = new global::System.Windows.Forms.Label();
			this.tbx_scanningEnd = new global::System.Windows.Forms.TextBox();
			this.rbtn_multiPointsScanning = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_zScanning = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_hrsScanning = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_spectrumScanning = new global::MetroFramework.Controls.MetroRadioButton();
			this.panel31 = new global::System.Windows.Forms.Panel();
			this.panel32 = new global::System.Windows.Forms.Panel();
			this.label6 = new global::System.Windows.Forms.Label();
			this.panel78 = new global::System.Windows.Forms.Panel();
			this.panel79 = new global::System.Windows.Forms.Panel();
			this.panel80 = new global::System.Windows.Forms.Panel();
			this.panel81 = new global::System.Windows.Forms.Panel();
			this.pn_xCalibration = new global::System.Windows.Forms.Panel();
			this.lb_lamp = new global::System.Windows.Forms.Label();
			this.toggle_ledOn = new global::MetroFramework.Controls.MetroToggle();
			this.label18 = new global::System.Windows.Forms.Label();
			this.label19 = new global::System.Windows.Forms.Label();
			this.tbx_siFirstOrder = new global::System.Windows.Forms.TextBox();
			this.tbx_laserRayleigh = new global::System.Windows.Forms.TextBox();
			this.label20 = new global::System.Windows.Forms.Label();
			this.btn_reCalibration = new global::System.Windows.Forms.Button();
			this.btn_reAlignment = new global::System.Windows.Forms.Button();
			this.btn_xCalibrationReset = new global::System.Windows.Forms.Button();
			this.btn_saveLaserRayleigh = new global::System.Windows.Forms.Button();
			this.tbx_xCalibrationOffset = new global::System.Windows.Forms.TextBox();
			this.btn_xCalibrate = new global::System.Windows.Forms.Button();
			this.panel83 = new global::System.Windows.Forms.Panel();
			this.panel37 = new global::System.Windows.Forms.Panel();
			this.panel38 = new global::System.Windows.Forms.Panel();
			this.tbx_xCalRightSide = new global::System.Windows.Forms.TextBox();
			this.tbx_xCalCenter = new global::System.Windows.Forms.TextBox();
			this.panel86 = new global::System.Windows.Forms.Panel();
			this.panel87 = new global::System.Windows.Forms.Panel();
			this.tbx_xCalLeftSide = new global::System.Windows.Forms.TextBox();
			this.lb_xCalRangeMax = new global::System.Windows.Forms.Label();
			this.label90 = new global::System.Windows.Forms.Label();
			this.lb_xCalRangeMin = new global::System.Windows.Forms.Label();
			this.hScrollBar_xCalRange = new global::System.Windows.Forms.HScrollBar();
			this.cbx_currentGrating = new global::MetroFramework.Controls.MetroComboBox();
			this.panel64 = new global::System.Windows.Forms.Panel();
			this.panel65 = new global::System.Windows.Forms.Panel();
			this.label25 = new global::System.Windows.Forms.Label();
			this.label86 = new global::System.Windows.Forms.Label();
			this.label89 = new global::System.Windows.Forms.Label();
			this.label88 = new global::System.Windows.Forms.Label();
			this.cbx_xCalibrationUnit = new global::MetroFramework.Controls.MetroComboBox();
			this.tbx_xCalibrationCenter = new global::System.Windows.Forms.TextBox();
			this.panel62 = new global::System.Windows.Forms.Panel();
			this.panel60 = new global::System.Windows.Forms.Panel();
			this.panel61 = new global::System.Windows.Forms.Panel();
			this.panel59 = new global::System.Windows.Forms.Panel();
			this.pn_manualCalibration = new global::System.Windows.Forms.Panel();
			this.label27 = new global::System.Windows.Forms.Label();
			this.cbx_manualCalibrationUnit = new global::MetroFramework.Controls.MetroComboBox();
			this.btn_manualCalibrationReset = new global::System.Windows.Forms.Button();
			this.btn_manualCalibrate = new global::System.Windows.Forms.Button();
			this.cbx_calibrationOrder = new global::MetroFramework.Controls.MetroComboBox();
			this.label45 = new global::System.Windows.Forms.Label();
			this.grid_calibrationValues = new global::System.Windows.Forms.DataGridView();
			this._N = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this._Pixel = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this._Wavelength = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panel57 = new global::System.Windows.Forms.Panel();
			this.panel58 = new global::System.Windows.Forms.Panel();
			this.label24 = new global::System.Windows.Forms.Label();
			this.tabPage_spectroCcdControl = new global::MetroFramework.Controls.MetroTabPage();
			this.tabPage_imageCcdControl = new global::MetroFramework.Controls.MetroTabPage();
			this.tabPage_mapping = new global::MetroFramework.Controls.MetroTabPage();
			this.panel150 = new global::System.Windows.Forms.Panel();
			this.panel148 = new global::System.Windows.Forms.Panel();
			this.panel149 = new global::System.Windows.Forms.Panel();
			this.panel145 = new global::System.Windows.Forms.Panel();
			this.pn_mappingRoiColorSetting = new global::System.Windows.Forms.Panel();
			this.ckb_crosshairVisible = new global::MetroFramework.Controls.MetroCheckBox();
			this.tbar_intensityMax = new global::MetroFramework.Controls.MetroTrackBar();
			this.numUpDown_intensityMax = new global::System.Windows.Forms.NumericUpDown();
			this.tbar_intensityMin = new global::MetroFramework.Controls.MetroTrackBar();
			this.metroLabel5 = new global::MetroFramework.Controls.MetroLabel();
			this.metroLabel7 = new global::MetroFramework.Controls.MetroLabel();
			this.numUpDown_intensityMin = new global::System.Windows.Forms.NumericUpDown();
			this.btn_crosshairColor = new global::System.Windows.Forms.Button();
			this.btn_maxColor = new global::System.Windows.Forms.Button();
			this.btn_minColor = new global::System.Windows.Forms.Button();
			this.metroLabel8 = new global::MetroFramework.Controls.MetroLabel();
			this.metroLabel9 = new global::MetroFramework.Controls.MetroLabel();
			this.metroLabel10 = new global::MetroFramework.Controls.MetroLabel();
			this.cbx_roiList = new global::MetroFramework.Controls.MetroComboBox();
			this.metroLabel6 = new global::MetroFramework.Controls.MetroLabel();
			this.panel143 = new global::System.Windows.Forms.Panel();
			this.panel144 = new global::System.Windows.Forms.Panel();
			this.label69 = new global::System.Windows.Forms.Label();
			this.panel140 = new global::System.Windows.Forms.Panel();
			this.panel138 = new global::System.Windows.Forms.Panel();
			this.panel139 = new global::System.Windows.Forms.Panel();
			this.panel137 = new global::System.Windows.Forms.Panel();
			this.pn_mappingDataSetting = new global::System.Windows.Forms.Panel();
			this.metroLabel4 = new global::MetroFramework.Controls.MetroLabel();
			this.label61 = new global::System.Windows.Forms.Label();
			this.cbx_arithmeticOperator = new global::MetroFramework.Controls.MetroComboBox();
			this.ckb_arithmetic = new global::MetroFramework.Controls.MetroCheckBox();
			this.cbx_mapDataTarget = new global::MetroFramework.Controls.MetroComboBox();
			this.metroLabel3 = new global::MetroFramework.Controls.MetroLabel();
			this.panel135 = new global::System.Windows.Forms.Panel();
			this.panel136 = new global::System.Windows.Forms.Panel();
			this.metroLabel1 = new global::MetroFramework.Controls.MetroLabel();
			this.label68 = new global::System.Windows.Forms.Label();
			this.cbx_arithmeticRoi1 = new global::MetroFramework.Controls.MetroComboBox();
			this.metroLabel2 = new global::MetroFramework.Controls.MetroLabel();
			this.cbx_arithmeticRoi2 = new global::MetroFramework.Controls.MetroComboBox();
			this.panel77 = new global::System.Windows.Forms.Panel();
			this.panel75 = new global::System.Windows.Forms.Panel();
			this.panel76 = new global::System.Windows.Forms.Panel();
			this.panel74 = new global::System.Windows.Forms.Panel();
			this.pn_mappingAreaSetting = new global::System.Windows.Forms.Panel();
			this.ckb_mapAreaManualSet = new global::MetroFramework.Controls.MetroCheckBox();
			this.ckb_pointMapping = new global::MetroFramework.Controls.MetroCheckBox();
			this.btn_captureOpticalImage = new global::System.Windows.Forms.Button();
			this.panel72 = new global::System.Windows.Forms.Panel();
			this.panel73 = new global::System.Windows.Forms.Panel();
			this.ckb_previewMapArea = new global::MetroFramework.Controls.MetroCheckBox();
			this.groupBox20 = new global::System.Windows.Forms.GroupBox();
			this.label87 = new global::System.Windows.Forms.Label();
			this.tbx_mapStepZ = new global::System.Windows.Forms.TextBox();
			this.label84 = new global::System.Windows.Forms.Label();
			this.tbx_mapStepXY = new global::System.Windows.Forms.TextBox();
			this.label26 = new global::System.Windows.Forms.Label();
			this.groupBox12 = new global::System.Windows.Forms.GroupBox();
			this.label81 = new global::System.Windows.Forms.Label();
			this.tbx_mapSizeX = new global::System.Windows.Forms.TextBox();
			this.label82 = new global::System.Windows.Forms.Label();
			this.label83 = new global::System.Windows.Forms.Label();
			this.tbx_mapSizeZ = new global::System.Windows.Forms.TextBox();
			this.tbx_mapSizeY = new global::System.Windows.Forms.TextBox();
			this.groupBox23 = new global::System.Windows.Forms.GroupBox();
			this.rbtn_map3Axis = new global::MetroFramework.Controls.MetroRadioButton();
			this.rbtn_map2Axis = new global::MetroFramework.Controls.MetroRadioButton();
			this.panel70 = new global::System.Windows.Forms.Panel();
			this.panel68 = new global::System.Windows.Forms.Panel();
			this.panel69 = new global::System.Windows.Forms.Panel();
			this.panel67 = new global::System.Windows.Forms.Panel();
			this.panel66 = new global::System.Windows.Forms.Panel();
			this.lb_mapDurationTime = new global::System.Windows.Forms.Label();
			this.tile_mapStart = new global::MetroFramework.Controls.MetroTile();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.cbx_ndFilter = new global::MetroFramework.Controls.MetroComboBox();
			this.numUpDown_ndFilter = new global::System.Windows.Forms.NumericUpDown();
			this.label5 = new global::System.Windows.Forms.Label();
			this.cbx_beamSplitter = new global::MetroFramework.Controls.MetroComboBox();
			this.label65 = new global::System.Windows.Forms.Label();
			this.label64 = new global::System.Windows.Forms.Label();
			this.cbx_laserFilter = new global::MetroFramework.Controls.MetroComboBox();
			this.label14 = new global::System.Windows.Forms.Label();
			this.label15 = new global::System.Windows.Forms.Label();
			this.label16 = new global::System.Windows.Forms.Label();
			this.cbx_pinHole = new global::MetroFramework.Controls.MetroComboBox();
			this.label62 = new global::System.Windows.Forms.Label();
			this.label59 = new global::System.Windows.Forms.Label();
			this.lb_temperature = new global::System.Windows.Forms.Label();
			this.label60 = new global::System.Windows.Forms.Label();
			this.btn_motorIndicator = new global::System.Windows.Forms.Button();
			this.btn_stageIndicator = new global::System.Windows.Forms.Button();
			this.btn_imageCcdIndicator = new global::System.Windows.Forms.Button();
			this.btn_spectroCcdIndicator = new global::System.Windows.Forms.Button();
			this.pbar_progress = new global::MetroFramework.Controls.MetroProgressBar();
			this.lb_status = new global::System.Windows.Forms.Label();
			this.contextMenuStrip_chart = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.removeCosmicrayToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip_xAxis = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.xAxisUnitToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripComboBox_xAxisUnit = new global::System.Windows.Forms.ToolStripComboBox();
			this.timer_stagePosCheck = new global::System.Windows.Forms.Timer(this.components);
			this.timer_ccdTempCheck = new global::System.Windows.Forms.Timer(this.components);
			this.timer_record = new global::System.Windows.Forms.Timer(this.components);
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel4.SuspendLayout();
			this.tabControl_mainArea.SuspendLayout();
			this.metroTabPage4.SuspendLayout();
			this.panel90.SuspendLayout();
			this.tabControl_chartArea.SuspendLayout();
			this.metroTabPage2.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel13.SuspendLayout();
			this.pn_spectrumTool.SuspendLayout();
			this.panel17.SuspendLayout();
			this.panel19.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_backSubPolyOrder).BeginInit();
			this.panel23.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_peakCount).BeginInit();
			this.pn_spectrumAnalysis.SuspendLayout();
			this.metroTabControl4.SuspendLayout();
			this.metroTabPage7.SuspendLayout();
			this.panel25.SuspendLayout();
			this.metroTabControl5.SuspendLayout();
			this.metroTabPage10.SuspendLayout();
			this.metroTabPage11.SuspendLayout();
			this.panel27.SuspendLayout();
			this.metroTabPage12.SuspendLayout();
			this.panel28.SuspendLayout();
			this.pn_spectrumAcquisition.SuspendLayout();
			this.panel92.SuspendLayout();
			this.panel91.SuspendLayout();
			this.panel94.SuspendLayout();
			this.panel98.SuspendLayout();
			this.panel56.SuspendLayout();
			this.panel101.SuspendLayout();
			this.tabControl_stageLensControl.SuspendLayout();
			this.tabPage_lensCalibration.SuspendLayout();
			this.tabPage_stageControl.SuspendLayout();
			this.panel104.SuspendLayout();
			this.pn_opticalImageAcquisition.SuspendLayout();
			this.panel99.SuspendLayout();
			this.panel95.SuspendLayout();
			this.panel102.SuspendLayout();
			this.panel114.SuspendLayout();
			this.panel116.SuspendLayout();
			this.panel115.SuspendLayout();
			this.panel16.SuspendLayout();
			this.metroTabPage9.SuspendLayout();
			this.panel119.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.panel120.SuspendLayout();
			this.panel121.SuspendLayout();
			this.panel122.SuspendLayout();
			this.panel123.SuspendLayout();
			this.metroTabControl1.SuspendLayout();
			this.metroTabPage5.SuspendLayout();
			this.panel125.SuspendLayout();
			this.panel29.SuspendLayout();
			this.panel141.SuspendLayout();
			this.panel151.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_mapBackSubPolyOrder).BeginInit();
			this.panel156.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_mapPeakCount).BeginInit();
			this.panel118.SuspendLayout();
			this.panel133.SuspendLayout();
			this.metroTabControl3.SuspendLayout();
			this.tabPage_roiList.SuspendLayout();
			this.pn_roiList.SuspendLayout();
			this.pn_stackViewScale.SuspendLayout();
			this.metroTabControl2.SuspendLayout();
			this.metroTabPage6.SuspendLayout();
			this.panel128.SuspendLayout();
			this.panel129.SuspendLayout();
			this.panel131.SuspendLayout();
			this.tabControl_menuList.SuspendLayout();
			this.tabPage_fileMenu.SuspendLayout();
			this.panel49.SuspendLayout();
			this.panel15.SuspendLayout();
			this.panel46.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel53.SuspendLayout();
			this.tabPage_spectrographSetup.SuspendLayout();
			this.panel34.SuspendLayout();
			this.pn_scanning.SuspendLayout();
			this.panel31.SuspendLayout();
			this.panel79.SuspendLayout();
			this.pn_xCalibration.SuspendLayout();
			this.panel83.SuspendLayout();
			this.panel37.SuspendLayout();
			this.panel86.SuspendLayout();
			this.panel64.SuspendLayout();
			this.panel60.SuspendLayout();
			this.pn_manualCalibration.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grid_calibrationValues).BeginInit();
			this.panel57.SuspendLayout();
			this.tabPage_mapping.SuspendLayout();
			this.panel148.SuspendLayout();
			this.pn_mappingRoiColorSetting.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_intensityMax).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_intensityMin).BeginInit();
			this.panel143.SuspendLayout();
			this.panel138.SuspendLayout();
			this.pn_mappingDataSetting.SuspendLayout();
			this.panel135.SuspendLayout();
			this.panel75.SuspendLayout();
			this.pn_mappingAreaSetting.SuspendLayout();
			this.panel72.SuspendLayout();
			this.groupBox20.SuspendLayout();
			this.groupBox12.SuspendLayout();
			this.groupBox23.SuspendLayout();
			this.panel68.SuspendLayout();
			this.panel66.SuspendLayout();
			this.panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_ndFilter).BeginInit();
			this.contextMenuStrip_chart.SuspendLayout();
			this.contextMenuStrip_xAxis.SuspendLayout();
			base.SuspendLayout();
			this.panel1.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.panel1.Controls.Add(this.lb_title);
			this.panel1.Controls.Add(this.btn_changeScreen);
			this.panel1.Controls.Add(this.btn_minimize);
			this.panel1.Controls.Add(this.btn_exit);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(3, 6, 3, 6);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(1924, 24);
			this.panel1.TabIndex = 4;
			this.lb_title.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lb_title.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_title.ForeColor = global::System.Drawing.Color.White;
			this.lb_title.Location = new global::System.Drawing.Point(0, 0);
			this.lb_title.Name = "lb_title";
			this.lb_title.Size = new global::System.Drawing.Size(1834, 24);
			this.lb_title.TabIndex = 7;
			this.lb_title.Text = " RAON-Spec";
			this.lb_title.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_changeScreen.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.None;
			this.btn_changeScreen.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_changeScreen.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_changeScreen.ForeColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.btn_changeScreen.Image = global::RAON_Spec.Properties.Resources.application_go;
			this.btn_changeScreen.Location = new global::System.Drawing.Point(1834, 0);
			this.btn_changeScreen.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_changeScreen.Name = "btn_changeScreen";
			this.btn_changeScreen.Size = new global::System.Drawing.Size(30, 24);
			this.btn_changeScreen.TabIndex = 6;
			this.btn_changeScreen.UseVisualStyleBackColor = true;
			this.btn_changeScreen.Click += new global::System.EventHandler(this.btn_changeScreen_Click);
			this.btn_minimize.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.None;
			this.btn_minimize.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_minimize.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_minimize.ForeColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.btn_minimize.Image = (global::System.Drawing.Image)resources.GetObject("btn_minimize.Image");
			this.btn_minimize.Location = new global::System.Drawing.Point(1864, 0);
			this.btn_minimize.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_minimize.Name = "btn_minimize";
			this.btn_minimize.Size = new global::System.Drawing.Size(30, 24);
			this.btn_minimize.TabIndex = 3;
			this.btn_minimize.UseVisualStyleBackColor = true;
			this.btn_minimize.Click += new global::System.EventHandler(this.btn_minimize_Click);
			this.btn_exit.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_exit.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_exit.ForeColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.btn_exit.Image = (global::System.Drawing.Image)resources.GetObject("btn_exit.Image");
			this.btn_exit.Location = new global::System.Drawing.Point(1894, 0);
			this.btn_exit.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_exit.Name = "btn_exit";
			this.btn_exit.Size = new global::System.Drawing.Size(30, 24);
			this.btn_exit.TabIndex = 0;
			this.btn_exit.UseVisualStyleBackColor = true;
			this.btn_exit.Click += new global::System.EventHandler(this.btn_exit_Click);
			this.panel2.Controls.Add(this.panel4);
			this.panel2.Controls.Add(this.tabControl_menuList);
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 24);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1924, 1037);
			this.panel2.TabIndex = 5;
			this.panel4.Controls.Add(this.tabControl_mainArea);
			this.panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel4.Location = new global::System.Drawing.Point(0, 180);
			this.panel4.Name = "panel4";
			this.panel4.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel4.Size = new global::System.Drawing.Size(1924, 827);
			this.panel4.TabIndex = 10;
			this.tabControl_mainArea.Controls.Add(this.metroTabPage4);
			this.tabControl_mainArea.Controls.Add(this.metroTabPage9);
			this.tabControl_mainArea.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl_mainArea.Location = new global::System.Drawing.Point(0, 5);
			this.tabControl_mainArea.Name = "tabControl_mainArea";
			this.tabControl_mainArea.SelectedIndex = 0;
			this.tabControl_mainArea.Size = new global::System.Drawing.Size(1924, 817);
			this.tabControl_mainArea.Style = global::MetroFramework.MetroColorStyle.Purple;
			this.tabControl_mainArea.TabIndex = 1;
			this.tabControl_mainArea.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabControl_mainArea.UseSelectable = true;
			this.metroTabPage4.Controls.Add(this.panel90);
			this.metroTabPage4.Controls.Add(this.panel92);
			this.metroTabPage4.Controls.Add(this.panel91);
			this.metroTabPage4.ForeColor = global::System.Drawing.Color.White;
			this.metroTabPage4.HorizontalScrollbarBarColor = true;
			this.metroTabPage4.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage4.HorizontalScrollbarSize = 1;
			this.metroTabPage4.Location = new global::System.Drawing.Point(4, 38);
			this.metroTabPage4.Name = "metroTabPage4";
			this.metroTabPage4.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage4.Size = new global::System.Drawing.Size(1916, 775);
			this.metroTabPage4.TabIndex = 0;
			this.metroTabPage4.Text = "Acquisition     ";
			this.metroTabPage4.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage4.UseCustomForeColor = true;
			this.metroTabPage4.VerticalScrollbarBarColor = true;
			this.metroTabPage4.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage4.VerticalScrollbarSize = 10;
			this.panel90.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel90.Controls.Add(this.tabControl_chartArea);
			this.panel90.Controls.Add(this.pn_spectrumAcquisition);
			this.panel90.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel90.Location = new global::System.Drawing.Point(1, 1);
			this.panel90.Name = "panel90";
			this.panel90.Size = new global::System.Drawing.Size(942, 773);
			this.panel90.TabIndex = 3;
			this.tabControl_chartArea.Controls.Add(this.metroTabPage2);
			this.tabControl_chartArea.Controls.Add(this.metroTabPage11);
			this.tabControl_chartArea.Controls.Add(this.metroTabPage12);
			this.tabControl_chartArea.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tabControl_chartArea.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.tabControl_chartArea.Location = new global::System.Drawing.Point(0, 40);
			this.tabControl_chartArea.Name = "tabControl_chartArea";
			this.tabControl_chartArea.SelectedIndex = 0;
			this.tabControl_chartArea.Size = new global::System.Drawing.Size(942, 733);
			this.tabControl_chartArea.Style = global::MetroFramework.MetroColorStyle.Red;
			this.tabControl_chartArea.TabIndex = 102;
			this.tabControl_chartArea.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabControl_chartArea.UseSelectable = true;
			this.metroTabPage2.Controls.Add(this.panel12);
			this.metroTabPage2.Controls.Add(this.pn_spectrumAnalysis);
			this.metroTabPage2.HorizontalScrollbarBarColor = true;
			this.metroTabPage2.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage2.HorizontalScrollbarSize = 1;
			this.metroTabPage2.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage2.Name = "metroTabPage2";
			this.metroTabPage2.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage2.Size = new global::System.Drawing.Size(934, 695);
			this.metroTabPage2.TabIndex = 0;
			this.metroTabPage2.Text = "2D Chart     ";
			this.metroTabPage2.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage2.VerticalScrollbarBarColor = true;
			this.metroTabPage2.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage2.VerticalScrollbarSize = 10;
			this.panel12.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel12.Controls.Add(this.pn_spectrumChart);
			this.panel12.Controls.Add(this.panel13);
			this.panel12.Controls.Add(this.vScrollBar_2DPixelIndex);
			this.panel12.Controls.Add(this.pn_spectrumTool);
			this.panel12.Controls.Add(this.hScrollBar_2DKineticIndex);
			this.panel12.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel12.Location = new global::System.Drawing.Point(1, 1);
			this.panel12.Name = "panel12";
			this.panel12.Padding = new global::System.Windows.Forms.Padding(1, 1, 1, 5);
			this.panel12.Size = new global::System.Drawing.Size(932, 488);
			this.panel12.TabIndex = 98;
			this.pn_spectrumChart.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_spectrumChart.Location = new global::System.Drawing.Point(1, 31);
			this.pn_spectrumChart.Name = "pn_spectrumChart";
			this.pn_spectrumChart.Size = new global::System.Drawing.Size(913, 415);
			this.pn_spectrumChart.TabIndex = 105;
			this.panel13.Controls.Add(this.ckb_chartAutoFit);
			this.panel13.Controls.Add(this.panel71);
			this.panel13.Controls.Add(this.ckb_showCrosshair);
			this.panel13.Controls.Add(this.lb_valuePixel);
			this.panel13.Controls.Add(this.label7);
			this.panel13.Controls.Add(this.lb_valueCounts);
			this.panel13.Controls.Add(this.label8);
			this.panel13.Controls.Add(this.lb_valueX);
			this.panel13.Controls.Add(this.label9);
			this.panel13.Controls.Add(this.panel22);
			this.panel13.Controls.Add(this.btn_chartSaveImage);
			this.panel13.Controls.Add(this.panel14);
			this.panel13.Controls.Add(this.ckb_showPeakData);
			this.panel13.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel13.Location = new global::System.Drawing.Point(1, 446);
			this.panel13.Name = "panel13";
			this.panel13.Size = new global::System.Drawing.Size(913, 20);
			this.panel13.TabIndex = 104;
			this.ckb_chartAutoFit.AutoSize = true;
			this.ckb_chartAutoFit.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_chartAutoFit.Checked = true;
			this.ckb_chartAutoFit.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_chartAutoFit.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.ckb_chartAutoFit.ForeColor = global::System.Drawing.Color.White;
			this.ckb_chartAutoFit.Location = new global::System.Drawing.Point(617, 0);
			this.ckb_chartAutoFit.Name = "ckb_chartAutoFit";
			this.ckb_chartAutoFit.Size = new global::System.Drawing.Size(65, 20);
			this.ckb_chartAutoFit.TabIndex = 150;
			this.ckb_chartAutoFit.Text = "Auto Fit";
			this.ckb_chartAutoFit.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_chartAutoFit.UseSelectable = true;
			this.panel71.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel71.Location = new global::System.Drawing.Point(682, 0);
			this.panel71.Name = "panel71";
			this.panel71.Size = new global::System.Drawing.Size(10, 20);
			this.panel71.TabIndex = 149;
			this.ckb_showCrosshair.AutoSize = true;
			this.ckb_showCrosshair.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_showCrosshair.Checked = true;
			this.ckb_showCrosshair.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_showCrosshair.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.ckb_showCrosshair.ForeColor = global::System.Drawing.Color.White;
			this.ckb_showCrosshair.Location = new global::System.Drawing.Point(692, 0);
			this.ckb_showCrosshair.Name = "ckb_showCrosshair";
			this.ckb_showCrosshair.Size = new global::System.Drawing.Size(104, 20);
			this.ckb_showCrosshair.TabIndex = 148;
			this.ckb_showCrosshair.Text = "Show Crosshair";
			this.ckb_showCrosshair.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_showCrosshair.UseSelectable = true;
			this.ckb_showCrosshair.CheckedChanged += new global::System.EventHandler(this.ckb_showCrosshair_CheckedChanged);
			this.lb_valuePixel.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_valuePixel.Location = new global::System.Drawing.Point(379, 0);
			this.lb_valuePixel.Name = "lb_valuePixel";
			this.lb_valuePixel.Size = new global::System.Drawing.Size(100, 20);
			this.lb_valuePixel.TabIndex = 136;
			this.lb_valuePixel.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label7.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label7.Location = new global::System.Drawing.Point(337, 0);
			this.label7.Name = "label7";
			this.label7.Size = new global::System.Drawing.Size(42, 20);
			this.label7.TabIndex = 135;
			this.label7.Text = "Pixel :";
			this.label7.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_valueCounts.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_valueCounts.Location = new global::System.Drawing.Point(237, 0);
			this.lb_valueCounts.Name = "lb_valueCounts";
			this.lb_valueCounts.Size = new global::System.Drawing.Size(100, 20);
			this.lb_valueCounts.TabIndex = 134;
			this.lb_valueCounts.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label8.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label8.Location = new global::System.Drawing.Point(179, 0);
			this.label8.Name = "label8";
			this.label8.Size = new global::System.Drawing.Size(58, 20);
			this.label8.TabIndex = 133;
			this.label8.Text = "Counts :";
			this.label8.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_valueX.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_valueX.Location = new global::System.Drawing.Point(79, 0);
			this.lb_valueX.Name = "lb_valueX";
			this.lb_valueX.Size = new global::System.Drawing.Size(100, 20);
			this.lb_valueX.TabIndex = 132;
			this.lb_valueX.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label9.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label9.Location = new global::System.Drawing.Point(55, 0);
			this.label9.Name = "label9";
			this.label9.Size = new global::System.Drawing.Size(24, 20);
			this.label9.TabIndex = 131;
			this.label9.Text = "X :";
			this.label9.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel22.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel22.Location = new global::System.Drawing.Point(35, 0);
			this.panel22.Name = "panel22";
			this.panel22.Size = new global::System.Drawing.Size(20, 20);
			this.panel22.TabIndex = 130;
			this.btn_chartSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_chartSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_chartSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_chartSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_chartSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_chartSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_chartSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_chartSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_chartSaveImage.Image");
			this.btn_chartSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_chartSaveImage.Name = "btn_chartSaveImage";
			this.btn_chartSaveImage.Size = new global::System.Drawing.Size(35, 20);
			this.btn_chartSaveImage.TabIndex = 129;
			this.btn_chartSaveImage.UseVisualStyleBackColor = false;
			this.btn_chartSaveImage.Click += new global::System.EventHandler(this.btn_chartSaveImage_Click);
			this.panel14.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel14.Location = new global::System.Drawing.Point(796, 0);
			this.panel14.Name = "panel14";
			this.panel14.Size = new global::System.Drawing.Size(10, 20);
			this.panel14.TabIndex = 117;
			this.ckb_showPeakData.AutoSize = true;
			this.ckb_showPeakData.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_showPeakData.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.ckb_showPeakData.ForeColor = global::System.Drawing.Color.White;
			this.ckb_showPeakData.Location = new global::System.Drawing.Point(806, 0);
			this.ckb_showPeakData.Name = "ckb_showPeakData";
			this.ckb_showPeakData.Size = new global::System.Drawing.Size(107, 20);
			this.ckb_showPeakData.TabIndex = 116;
			this.ckb_showPeakData.Text = "Show Peak Data";
			this.ckb_showPeakData.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_showPeakData.UseSelectable = true;
			this.ckb_showPeakData.CheckedChanged += new global::System.EventHandler(this.ckb_showPeakData_CheckedChanged);
			this.vScrollBar_2DPixelIndex.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.vScrollBar_2DPixelIndex.Enabled = false;
			this.vScrollBar_2DPixelIndex.LargeChange = 1;
			this.vScrollBar_2DPixelIndex.Location = new global::System.Drawing.Point(914, 31);
			this.vScrollBar_2DPixelIndex.Name = "vScrollBar_2DPixelIndex";
			this.vScrollBar_2DPixelIndex.Size = new global::System.Drawing.Size(17, 435);
			this.vScrollBar_2DPixelIndex.TabIndex = 103;
			this.vScrollBar_2DPixelIndex.ValueChanged += new global::System.EventHandler(this.vScrollBar_2DPixelIndex_ValueChanged);
			this.pn_spectrumTool.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_spectrumTool.Controls.Add(this.btn_removeRoi);
			this.pn_spectrumTool.Controls.Add(this.btn_addRoi);
			this.pn_spectrumTool.Controls.Add(this.panel17);
			this.pn_spectrumTool.Controls.Add(this.panel33);
			this.pn_spectrumTool.Controls.Add(this.panel19);
			this.pn_spectrumTool.Controls.Add(this.panel20);
			this.pn_spectrumTool.Controls.Add(this.ckb_backSub);
			this.pn_spectrumTool.Controls.Add(this.panel21);
			this.pn_spectrumTool.Controls.Add(this.btn_backSub);
			this.pn_spectrumTool.Controls.Add(this.panel23);
			this.pn_spectrumTool.Controls.Add(this.ckb_findPeak);
			this.pn_spectrumTool.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pn_spectrumTool.Location = new global::System.Drawing.Point(1, 1);
			this.pn_spectrumTool.Name = "pn_spectrumTool";
			this.pn_spectrumTool.Size = new global::System.Drawing.Size(930, 30);
			this.pn_spectrumTool.TabIndex = 102;
			this.btn_removeRoi.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_removeRoi.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_removeRoi.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_removeRoi.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_removeRoi.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_removeRoi.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_removeRoi.ForeColor = global::System.Drawing.Color.White;
			this.btn_removeRoi.Image = (global::System.Drawing.Image)resources.GetObject("btn_removeRoi.Image");
			this.btn_removeRoi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_removeRoi.Location = new global::System.Drawing.Point(467, 0);
			this.btn_removeRoi.Name = "btn_removeRoi";
			this.btn_removeRoi.Size = new global::System.Drawing.Size(110, 30);
			this.btn_removeRoi.TabIndex = 159;
			this.btn_removeRoi.Text = "   Remove ROI";
			this.btn_removeRoi.UseVisualStyleBackColor = false;
			this.btn_removeRoi.Click += new global::System.EventHandler(this.btn_removeRoi_Click);
			this.btn_addRoi.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_addRoi.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_addRoi.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_addRoi.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_addRoi.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_addRoi.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_addRoi.ForeColor = global::System.Drawing.Color.White;
			this.btn_addRoi.Image = (global::System.Drawing.Image)resources.GetObject("btn_addRoi.Image");
			this.btn_addRoi.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_addRoi.Location = new global::System.Drawing.Point(357, 0);
			this.btn_addRoi.Name = "btn_addRoi";
			this.btn_addRoi.Size = new global::System.Drawing.Size(110, 30);
			this.btn_addRoi.TabIndex = 158;
			this.btn_addRoi.Text = "     Add ROI";
			this.btn_addRoi.UseVisualStyleBackColor = false;
			this.btn_addRoi.Click += new global::System.EventHandler(this.btn_addRoi_Click);
			this.panel17.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel17.Controls.Add(this.panel18);
			this.panel17.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel17.Location = new global::System.Drawing.Point(356, 0);
			this.panel17.Name = "panel17";
			this.panel17.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel17.Size = new global::System.Drawing.Size(1, 30);
			this.panel17.TabIndex = 157;
			this.panel18.BackColor = global::System.Drawing.Color.DimGray;
			this.panel18.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel18.Location = new global::System.Drawing.Point(0, 5);
			this.panel18.Name = "panel18";
			this.panel18.Size = new global::System.Drawing.Size(1, 20);
			this.panel18.TabIndex = 0;
			this.panel33.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel33.Location = new global::System.Drawing.Point(346, 0);
			this.panel33.Name = "panel33";
			this.panel33.Size = new global::System.Drawing.Size(10, 30);
			this.panel33.TabIndex = 156;
			this.panel19.Controls.Add(this.numUpDown_backSubPolyOrder);
			this.panel19.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel19.Location = new global::System.Drawing.Point(296, 0);
			this.panel19.Name = "panel19";
			this.panel19.Padding = new global::System.Windows.Forms.Padding(0, 3, 0, 0);
			this.panel19.Size = new global::System.Drawing.Size(50, 30);
			this.panel19.TabIndex = 151;
			this.numUpDown_backSubPolyOrder.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_backSubPolyOrder.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.numUpDown_backSubPolyOrder.ForeColor = global::System.Drawing.Color.DarkGray;
			this.numUpDown_backSubPolyOrder.Location = new global::System.Drawing.Point(0, 3);
			this.numUpDown_backSubPolyOrder.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.numUpDown_backSubPolyOrder.Name = "numUpDown_backSubPolyOrder";
			this.numUpDown_backSubPolyOrder.Size = new global::System.Drawing.Size(50, 25);
			this.numUpDown_backSubPolyOrder.TabIndex = 78;
			this.numUpDown_backSubPolyOrder.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.numUpDown_backSubPolyOrder;
			int[] array = new int[4];
			array[0] = 5;
			numericUpDown.Value = new decimal(array);
			this.numUpDown_backSubPolyOrder.ValueChanged += new global::System.EventHandler(this.numUpDown_backSubPolyOrder_ValueChanged);
			this.panel20.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel20.Location = new global::System.Drawing.Point(291, 0);
			this.panel20.Name = "panel20";
			this.panel20.Size = new global::System.Drawing.Size(5, 30);
			this.panel20.TabIndex = 150;
			this.ckb_backSub.AutoSize = true;
			this.ckb_backSub.CheckAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.ckb_backSub.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_backSub.ForeColor = global::System.Drawing.Color.White;
			this.ckb_backSub.Location = new global::System.Drawing.Point(275, 0);
			this.ckb_backSub.Name = "ckb_backSub";
			this.ckb_backSub.Size = new global::System.Drawing.Size(16, 30);
			this.ckb_backSub.TabIndex = 149;
			this.ckb_backSub.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_backSub.UseCustomForeColor = true;
			this.ckb_backSub.UseSelectable = true;
			this.ckb_backSub.CheckedChanged += new global::System.EventHandler(this.ckb_backSub_CheckedChanged);
			this.panel21.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel21.Location = new global::System.Drawing.Point(270, 0);
			this.panel21.Name = "panel21";
			this.panel21.Size = new global::System.Drawing.Size(5, 30);
			this.panel21.TabIndex = 148;
			this.btn_backSub.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_backSub.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_backSub.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_backSub.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_backSub.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_backSub.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_backSub.ForeColor = global::System.Drawing.Color.White;
			this.btn_backSub.Image = (global::System.Drawing.Image)resources.GetObject("btn_backSub.Image");
			this.btn_backSub.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_backSub.Location = new global::System.Drawing.Point(160, 0);
			this.btn_backSub.Name = "btn_backSub";
			this.btn_backSub.Size = new global::System.Drawing.Size(110, 30);
			this.btn_backSub.TabIndex = 130;
			this.btn_backSub.Text = "     Back Sub";
			this.btn_backSub.UseVisualStyleBackColor = false;
			this.btn_backSub.Click += new global::System.EventHandler(this.btn_backSub_Click);
			this.panel23.Controls.Add(this.numUpDown_peakCount);
			this.panel23.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel23.Location = new global::System.Drawing.Point(110, 0);
			this.panel23.Name = "panel23";
			this.panel23.Padding = new global::System.Windows.Forms.Padding(0, 3, 0, 0);
			this.panel23.Size = new global::System.Drawing.Size(50, 30);
			this.panel23.TabIndex = 129;
			this.numUpDown_peakCount.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_peakCount.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.numUpDown_peakCount.ForeColor = global::System.Drawing.Color.DarkGray;
			this.numUpDown_peakCount.Location = new global::System.Drawing.Point(0, 3);
			this.numUpDown_peakCount.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.numUpDown_peakCount.Name = "numUpDown_peakCount";
			this.numUpDown_peakCount.Size = new global::System.Drawing.Size(50, 25);
			this.numUpDown_peakCount.TabIndex = 78;
			this.numUpDown_peakCount.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numUpDown_peakCount;
			int[] array2 = new int[4];
			array2[0] = 5;
			numericUpDown2.Value = new decimal(array2);
			this.numUpDown_peakCount.ValueChanged += new global::System.EventHandler(this.numUpDown_peakCount_ValueChanged);
			this.ckb_findPeak.Appearance = global::System.Windows.Forms.Appearance.Button;
			this.ckb_findPeak.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_findPeak.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.ckb_findPeak.FlatAppearance.CheckedBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.ckb_findPeak.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.ckb_findPeak.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.ckb_findPeak.Image = (global::System.Drawing.Image)resources.GetObject("ckb_findPeak.Image");
			this.ckb_findPeak.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.ckb_findPeak.Location = new global::System.Drawing.Point(0, 0);
			this.ckb_findPeak.Name = "ckb_findPeak";
			this.ckb_findPeak.Size = new global::System.Drawing.Size(110, 30);
			this.ckb_findPeak.TabIndex = 128;
			this.ckb_findPeak.Text = "     Find Peak";
			this.ckb_findPeak.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.ckb_findPeak.UseVisualStyleBackColor = true;
			this.ckb_findPeak.CheckedChanged += new global::System.EventHandler(this.ckb_findPeak_CheckedChanged);
			this.hScrollBar_2DKineticIndex.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.hScrollBar_2DKineticIndex.Enabled = false;
			this.hScrollBar_2DKineticIndex.LargeChange = 1;
			this.hScrollBar_2DKineticIndex.Location = new global::System.Drawing.Point(1, 466);
			this.hScrollBar_2DKineticIndex.Name = "hScrollBar_2DKineticIndex";
			this.hScrollBar_2DKineticIndex.Size = new global::System.Drawing.Size(930, 17);
			this.hScrollBar_2DKineticIndex.TabIndex = 101;
			this.hScrollBar_2DKineticIndex.ValueChanged += new global::System.EventHandler(this.hScrollBar_2DKineticIndex_ValueChanged);
			this.pn_spectrumAnalysis.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_spectrumAnalysis.Controls.Add(this.metroTabControl4);
			this.pn_spectrumAnalysis.Controls.Add(this.metroTabControl5);
			this.pn_spectrumAnalysis.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pn_spectrumAnalysis.Location = new global::System.Drawing.Point(1, 489);
			this.pn_spectrumAnalysis.Name = "pn_spectrumAnalysis";
			this.pn_spectrumAnalysis.Size = new global::System.Drawing.Size(932, 205);
			this.pn_spectrumAnalysis.TabIndex = 97;
			this.metroTabControl4.Controls.Add(this.metroTabPage7);
			this.metroTabControl4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.metroTabControl4.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.metroTabControl4.Location = new global::System.Drawing.Point(395, 0);
			this.metroTabControl4.Name = "metroTabControl4";
			this.metroTabControl4.SelectedIndex = 0;
			this.metroTabControl4.Size = new global::System.Drawing.Size(537, 205);
			this.metroTabControl4.TabIndex = 109;
			this.metroTabControl4.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl4.UseSelectable = true;
			this.metroTabPage7.Controls.Add(this.listView_arithmetic);
			this.metroTabPage7.Controls.Add(this.panel25);
			this.metroTabPage7.HorizontalScrollbarBarColor = true;
			this.metroTabPage7.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage7.HorizontalScrollbarSize = 1;
			this.metroTabPage7.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage7.Name = "metroTabPage7";
			this.metroTabPage7.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage7.Size = new global::System.Drawing.Size(529, 167);
			this.metroTabPage7.TabIndex = 0;
			this.metroTabPage7.Text = "Arithmetic Operation     ";
			this.metroTabPage7.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage7.VerticalScrollbarBarColor = true;
			this.metroTabPage7.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage7.VerticalScrollbarSize = 10;
			this.listView_arithmetic.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.listView_arithmetic.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.listView_arithmetic.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.columnHeader4,
				this.columnHeader5,
				this.columnHeader6,
				this.columnHeader7,
				this.columnHeader8
			});
			this.listView_arithmetic.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView_arithmetic.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.listView_arithmetic.FullRowSelect = true;
			this.listView_arithmetic.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.listView_arithmetic.HideSelection = false;
			this.listView_arithmetic.Location = new global::System.Drawing.Point(1, 26);
			this.listView_arithmetic.MultiSelect = false;
			this.listView_arithmetic.Name = "listView_arithmetic";
			this.listView_arithmetic.Size = new global::System.Drawing.Size(527, 140);
			this.listView_arithmetic.TabIndex = 106;
			this.listView_arithmetic.UseCompatibleStateImageBehavior = false;
			this.listView_arithmetic.View = global::System.Windows.Forms.View.Details;
			this.columnHeader4.Width = 80;
			this.columnHeader5.Width = 90;
			this.columnHeader6.Width = 90;
			this.columnHeader7.Width = 90;
			this.columnHeader8.Width = 90;
			this.panel25.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel25.Controls.Add(this.cbx_Roi2);
			this.panel25.Controls.Add(this.metroLabel11);
			this.panel25.Controls.Add(this.panel26);
			this.panel25.Controls.Add(this.cbx_Roi1);
			this.panel25.Controls.Add(this.metroLabel12);
			this.panel25.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel25.Location = new global::System.Drawing.Point(1, 1);
			this.panel25.Name = "panel25";
			this.panel25.Size = new global::System.Drawing.Size(527, 25);
			this.panel25.TabIndex = 105;
			this.cbx_Roi2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cbx_Roi2.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_Roi2.FormattingEnabled = true;
			this.cbx_Roi2.ItemHeight = 19;
			this.cbx_Roi2.Location = new global::System.Drawing.Point(187, 0);
			this.cbx_Roi2.Name = "cbx_Roi2";
			this.cbx_Roi2.Size = new global::System.Drawing.Size(67, 25);
			this.cbx_Roi2.TabIndex = 123;
			this.cbx_Roi2.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_Roi2.UseSelectable = true;
			this.cbx_Roi2.SelectedIndexChanged += new global::System.EventHandler(this.cbx_Roi2_SelectedIndexChanged);
			this.metroLabel11.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel11.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.metroLabel11.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel11.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel11.Location = new global::System.Drawing.Point(137, 0);
			this.metroLabel11.Name = "metroLabel11";
			this.metroLabel11.Size = new global::System.Drawing.Size(50, 25);
			this.metroLabel11.TabIndex = 122;
			this.metroLabel11.Text = "ROI 2";
			this.metroLabel11.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.metroLabel11.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.panel26.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel26.Location = new global::System.Drawing.Point(117, 0);
			this.panel26.Name = "panel26";
			this.panel26.Size = new global::System.Drawing.Size(20, 25);
			this.panel26.TabIndex = 121;
			this.cbx_Roi1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.cbx_Roi1.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_Roi1.FormattingEnabled = true;
			this.cbx_Roi1.ItemHeight = 19;
			this.cbx_Roi1.Location = new global::System.Drawing.Point(50, 0);
			this.cbx_Roi1.Name = "cbx_Roi1";
			this.cbx_Roi1.Size = new global::System.Drawing.Size(67, 25);
			this.cbx_Roi1.TabIndex = 117;
			this.cbx_Roi1.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_Roi1.UseSelectable = true;
			this.cbx_Roi1.SelectedIndexChanged += new global::System.EventHandler(this.cbx_Roi1_SelectedIndexChanged);
			this.metroLabel12.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel12.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.metroLabel12.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel12.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel12.Location = new global::System.Drawing.Point(0, 0);
			this.metroLabel12.Name = "metroLabel12";
			this.metroLabel12.Size = new global::System.Drawing.Size(50, 25);
			this.metroLabel12.TabIndex = 116;
			this.metroLabel12.Text = "ROI 1";
			this.metroLabel12.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.metroLabel12.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl5.Controls.Add(this.metroTabPage10);
			this.metroTabControl5.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.metroTabControl5.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.metroTabControl5.Location = new global::System.Drawing.Point(0, 0);
			this.metroTabControl5.Name = "metroTabControl5";
			this.metroTabControl5.SelectedIndex = 0;
			this.metroTabControl5.Size = new global::System.Drawing.Size(395, 205);
			this.metroTabControl5.TabIndex = 108;
			this.metroTabControl5.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl5.UseSelectable = true;
			this.metroTabPage10.Controls.Add(this.listView_roiList);
			this.metroTabPage10.HorizontalScrollbarBarColor = true;
			this.metroTabPage10.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage10.HorizontalScrollbarSize = 1;
			this.metroTabPage10.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage10.Name = "metroTabPage10";
			this.metroTabPage10.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage10.Size = new global::System.Drawing.Size(387, 167);
			this.metroTabPage10.TabIndex = 0;
			this.metroTabPage10.Text = "ROI Analysis     ";
			this.metroTabPage10.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage10.VerticalScrollbarBarColor = true;
			this.metroTabPage10.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage10.VerticalScrollbarSize = 10;
			this.listView_roiList.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.listView_roiList.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.listView_roiList.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.columnHeader1,
				this.columnHeader2,
				this.columnHeader3
			});
			this.listView_roiList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.listView_roiList.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.listView_roiList.FullRowSelect = true;
			this.listView_roiList.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.None;
			this.listView_roiList.HideSelection = false;
			this.listView_roiList.Location = new global::System.Drawing.Point(1, 1);
			this.listView_roiList.MultiSelect = false;
			this.listView_roiList.Name = "listView_roiList";
			this.listView_roiList.Size = new global::System.Drawing.Size(385, 165);
			this.listView_roiList.TabIndex = 107;
			this.listView_roiList.UseCompatibleStateImageBehavior = false;
			this.listView_roiList.View = global::System.Windows.Forms.View.Details;
			this.columnHeader1.Width = 50;
			this.columnHeader2.Width = 150;
			this.columnHeader3.Width = 100;
			this.metroTabPage11.Controls.Add(this.pn_spectrumImage);
			this.metroTabPage11.Controls.Add(this.panel27);
			this.metroTabPage11.Controls.Add(this.hScrollBar_imageKineticIndex);
			this.metroTabPage11.HorizontalScrollbarBarColor = true;
			this.metroTabPage11.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage11.HorizontalScrollbarSize = 1;
			this.metroTabPage11.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage11.Name = "metroTabPage11";
			this.metroTabPage11.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage11.Size = new global::System.Drawing.Size(934, 695);
			this.metroTabPage11.TabIndex = 1;
			this.metroTabPage11.Text = "Image        ";
			this.metroTabPage11.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage11.VerticalScrollbarBarColor = true;
			this.metroTabPage11.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage11.VerticalScrollbarSize = 10;
			this.pn_spectrumImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_spectrumImage.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_spectrumImage.Location = new global::System.Drawing.Point(1, 1);
			this.pn_spectrumImage.Name = "pn_spectrumImage";
			this.pn_spectrumImage.Size = new global::System.Drawing.Size(932, 656);
			this.pn_spectrumImage.TabIndex = 110;
			this.panel27.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel27.Controls.Add(this.btn_imageChartSaveImage);
			this.panel27.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel27.Location = new global::System.Drawing.Point(1, 657);
			this.panel27.Name = "panel27";
			this.panel27.Size = new global::System.Drawing.Size(932, 20);
			this.panel27.TabIndex = 109;
			this.btn_imageChartSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_imageChartSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_imageChartSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_imageChartSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_imageChartSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_imageChartSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_imageChartSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_imageChartSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_imageChartSaveImage.Image");
			this.btn_imageChartSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_imageChartSaveImage.Name = "btn_imageChartSaveImage";
			this.btn_imageChartSaveImage.Size = new global::System.Drawing.Size(35, 20);
			this.btn_imageChartSaveImage.TabIndex = 129;
			this.btn_imageChartSaveImage.UseVisualStyleBackColor = false;
			this.btn_imageChartSaveImage.Click += new global::System.EventHandler(this.btn_imageChartSaveImage_Click);
			this.hScrollBar_imageKineticIndex.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.hScrollBar_imageKineticIndex.Enabled = false;
			this.hScrollBar_imageKineticIndex.LargeChange = 1;
			this.hScrollBar_imageKineticIndex.Location = new global::System.Drawing.Point(1, 677);
			this.hScrollBar_imageKineticIndex.Name = "hScrollBar_imageKineticIndex";
			this.hScrollBar_imageKineticIndex.Size = new global::System.Drawing.Size(932, 17);
			this.hScrollBar_imageKineticIndex.TabIndex = 107;
			this.hScrollBar_imageKineticIndex.ValueChanged += new global::System.EventHandler(this.hScrollBar_imageKineticIndex_ValueChanged);
			this.metroTabPage12.Controls.Add(this.pn_3dSpectrum);
			this.metroTabPage12.Controls.Add(this.panel28);
			this.metroTabPage12.Controls.Add(this.vScrollBar_3DPixelIndex);
			this.metroTabPage12.Controls.Add(this.hScrollBar_3DKineticIndex);
			this.metroTabPage12.HorizontalScrollbarBarColor = true;
			this.metroTabPage12.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage12.HorizontalScrollbarSize = 1;
			this.metroTabPage12.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage12.Name = "metroTabPage12";
			this.metroTabPage12.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage12.Size = new global::System.Drawing.Size(934, 695);
			this.metroTabPage12.TabIndex = 2;
			this.metroTabPage12.Text = "3D Chart     ";
			this.metroTabPage12.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage12.VerticalScrollbarBarColor = true;
			this.metroTabPage12.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage12.VerticalScrollbarSize = 10;
			this.pn_3dSpectrum.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_3dSpectrum.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_3dSpectrum.Location = new global::System.Drawing.Point(1, 1);
			this.pn_3dSpectrum.Name = "pn_3dSpectrum";
			this.pn_3dSpectrum.Size = new global::System.Drawing.Size(915, 656);
			this.pn_3dSpectrum.TabIndex = 111;
			this.panel28.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel28.Controls.Add(this.btn_3dChartSaveImage);
			this.panel28.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel28.Location = new global::System.Drawing.Point(1, 657);
			this.panel28.Name = "panel28";
			this.panel28.Size = new global::System.Drawing.Size(915, 20);
			this.panel28.TabIndex = 110;
			this.btn_3dChartSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_3dChartSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_3dChartSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_3dChartSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_3dChartSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_3dChartSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_3dChartSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_3dChartSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_3dChartSaveImage.Image");
			this.btn_3dChartSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_3dChartSaveImage.Name = "btn_3dChartSaveImage";
			this.btn_3dChartSaveImage.Size = new global::System.Drawing.Size(35, 20);
			this.btn_3dChartSaveImage.TabIndex = 129;
			this.btn_3dChartSaveImage.UseVisualStyleBackColor = false;
			this.btn_3dChartSaveImage.Click += new global::System.EventHandler(this.btn_3dChartSaveImage_Click);
			this.vScrollBar_3DPixelIndex.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.vScrollBar_3DPixelIndex.Enabled = false;
			this.vScrollBar_3DPixelIndex.LargeChange = 1;
			this.vScrollBar_3DPixelIndex.Location = new global::System.Drawing.Point(916, 1);
			this.vScrollBar_3DPixelIndex.Name = "vScrollBar_3DPixelIndex";
			this.vScrollBar_3DPixelIndex.Size = new global::System.Drawing.Size(17, 676);
			this.vScrollBar_3DPixelIndex.TabIndex = 104;
			this.vScrollBar_3DPixelIndex.ValueChanged += new global::System.EventHandler(this.vScrollBar_3DPixelIndex_ValueChanged);
			this.hScrollBar_3DKineticIndex.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.hScrollBar_3DKineticIndex.Enabled = false;
			this.hScrollBar_3DKineticIndex.LargeChange = 1;
			this.hScrollBar_3DKineticIndex.Location = new global::System.Drawing.Point(1, 677);
			this.hScrollBar_3DKineticIndex.Name = "hScrollBar_3DKineticIndex";
			this.hScrollBar_3DKineticIndex.Size = new global::System.Drawing.Size(932, 17);
			this.hScrollBar_3DKineticIndex.TabIndex = 102;
			this.hScrollBar_3DKineticIndex.ValueChanged += new global::System.EventHandler(this.hScrollBar_3DKineticIndex_ValueChanged);
			this.pn_spectrumAcquisition.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_spectrumAcquisition.Controls.Add(this.btn_spectrumSnapshot);
			this.pn_spectrumAcquisition.Controls.Add(this.btn_acquireRealTime);
			this.pn_spectrumAcquisition.Controls.Add(this.btn_acquireSingle);
			this.pn_spectrumAcquisition.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pn_spectrumAcquisition.Location = new global::System.Drawing.Point(0, 0);
			this.pn_spectrumAcquisition.Name = "pn_spectrumAcquisition";
			this.pn_spectrumAcquisition.Size = new global::System.Drawing.Size(942, 40);
			this.pn_spectrumAcquisition.TabIndex = 79;
			this.btn_spectrumSnapshot.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_spectrumSnapshot.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_spectrumSnapshot.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_spectrumSnapshot.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_spectrumSnapshot.Location = new global::System.Drawing.Point(239, 7);
			this.btn_spectrumSnapshot.Name = "btn_spectrumSnapshot";
			this.btn_spectrumSnapshot.Size = new global::System.Drawing.Size(110, 26);
			this.btn_spectrumSnapshot.TabIndex = 73;
			this.btn_spectrumSnapshot.Text = "Snapshot";
			this.btn_spectrumSnapshot.UseVisualStyleBackColor = false;
			this.btn_spectrumSnapshot.Click += new global::System.EventHandler(this.btn_spectrumSnapshot_Click);
			this.btn_acquireRealTime.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_acquireRealTime.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_acquireRealTime.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_acquireRealTime.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_acquireRealTime.Location = new global::System.Drawing.Point(123, 7);
			this.btn_acquireRealTime.Name = "btn_acquireRealTime";
			this.btn_acquireRealTime.Size = new global::System.Drawing.Size(110, 26);
			this.btn_acquireRealTime.TabIndex = 72;
			this.btn_acquireRealTime.Text = "Real Time";
			this.btn_acquireRealTime.UseVisualStyleBackColor = false;
			this.btn_acquireRealTime.Click += new global::System.EventHandler(this.btn_acquireRealTime_Click);
			this.btn_acquireSingle.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_acquireSingle.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_acquireSingle.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_acquireSingle.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_acquireSingle.Location = new global::System.Drawing.Point(7, 7);
			this.btn_acquireSingle.Name = "btn_acquireSingle";
			this.btn_acquireSingle.Size = new global::System.Drawing.Size(110, 26);
			this.btn_acquireSingle.TabIndex = 71;
			this.btn_acquireSingle.Text = "Acquire Single";
			this.btn_acquireSingle.UseVisualStyleBackColor = false;
			this.btn_acquireSingle.Click += new global::System.EventHandler(this.btn_acquireSingle_Click);
			this.panel92.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel92.Controls.Add(this.panel93);
			this.panel92.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel92.Location = new global::System.Drawing.Point(943, 1);
			this.panel92.Name = "panel92";
			this.panel92.Padding = new global::System.Windows.Forms.Padding(5);
			this.panel92.Size = new global::System.Drawing.Size(11, 773);
			this.panel92.TabIndex = 5;
			this.panel93.BackColor = global::System.Drawing.Color.DimGray;
			this.panel93.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel93.Location = new global::System.Drawing.Point(5, 5);
			this.panel93.Name = "panel93";
			this.panel93.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel93.Size = new global::System.Drawing.Size(1, 763);
			this.panel93.TabIndex = 3;
			this.panel91.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel91.Controls.Add(this.panel94);
			this.panel91.Controls.Add(this.panel95);
			this.panel91.Controls.Add(this.panel102);
			this.panel91.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel91.Location = new global::System.Drawing.Point(954, 1);
			this.panel91.Name = "panel91";
			this.panel91.Size = new global::System.Drawing.Size(961, 773);
			this.panel91.TabIndex = 4;
			this.panel94.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel94.Controls.Add(this.panel98);
			this.panel94.Controls.Add(this.panel101);
			this.panel94.Controls.Add(this.panel99);
			this.panel94.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel94.Location = new global::System.Drawing.Point(0, 0);
			this.panel94.Name = "panel94";
			this.panel94.Size = new global::System.Drawing.Size(961, 562);
			this.panel94.TabIndex = 3;
			this.panel98.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel98.Controls.Add(this.pn_opticalImageChart);
			this.panel98.Controls.Add(this.panel56);
			this.panel98.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel98.Location = new global::System.Drawing.Point(3, 0);
			this.panel98.Name = "panel98";
			this.panel98.Size = new global::System.Drawing.Size(705, 562);
			this.panel98.TabIndex = 4;
			this.pn_opticalImageChart.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_opticalImageChart.Location = new global::System.Drawing.Point(0, 0);
			this.pn_opticalImageChart.Name = "pn_opticalImageChart";
			this.pn_opticalImageChart.Size = new global::System.Drawing.Size(705, 545);
			this.pn_opticalImageChart.TabIndex = 106;
			this.panel56.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel56.Controls.Add(this.ckb_showLensInfo);
			this.panel56.Controls.Add(this.panel63);
			this.panel56.Controls.Add(this.lb_fps);
			this.panel56.Controls.Add(this.ckb_showLaserSpot);
			this.panel56.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel56.Location = new global::System.Drawing.Point(0, 545);
			this.panel56.Name = "panel56";
			this.panel56.Size = new global::System.Drawing.Size(705, 17);
			this.panel56.TabIndex = 42;
			this.ckb_showLensInfo.AutoSize = true;
			this.ckb_showLensInfo.Checked = true;
			this.ckb_showLensInfo.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_showLensInfo.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_showLensInfo.ForeColor = global::System.Drawing.Color.White;
			this.ckb_showLensInfo.Location = new global::System.Drawing.Point(119, 0);
			this.ckb_showLensInfo.Name = "ckb_showLensInfo";
			this.ckb_showLensInfo.Size = new global::System.Drawing.Size(103, 17);
			this.ckb_showLensInfo.TabIndex = 103;
			this.ckb_showLensInfo.Text = "Show Lens Info";
			this.ckb_showLensInfo.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_showLensInfo.UseCustomForeColor = true;
			this.ckb_showLensInfo.UseSelectable = true;
			this.panel63.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel63.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel63.Location = new global::System.Drawing.Point(109, 0);
			this.panel63.Name = "panel63";
			this.panel63.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel63.Size = new global::System.Drawing.Size(10, 17);
			this.panel63.TabIndex = 102;
			this.lb_fps.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.lb_fps.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lb_fps.ForeColor = global::System.Drawing.Color.DarkGray;
			this.lb_fps.Location = new global::System.Drawing.Point(573, 0);
			this.lb_fps.Name = "lb_fps";
			this.lb_fps.Size = new global::System.Drawing.Size(132, 17);
			this.lb_fps.TabIndex = 11;
			this.lb_fps.Text = "FPS : ";
			this.lb_fps.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.ckb_showLaserSpot.AutoSize = true;
			this.ckb_showLaserSpot.Checked = true;
			this.ckb_showLaserSpot.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_showLaserSpot.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_showLaserSpot.ForeColor = global::System.Drawing.Color.White;
			this.ckb_showLaserSpot.Location = new global::System.Drawing.Point(0, 0);
			this.ckb_showLaserSpot.Name = "ckb_showLaserSpot";
			this.ckb_showLaserSpot.Size = new global::System.Drawing.Size(109, 17);
			this.ckb_showLaserSpot.TabIndex = 101;
			this.ckb_showLaserSpot.Text = "Show Laser Spot";
			this.ckb_showLaserSpot.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_showLaserSpot.UseCustomForeColor = true;
			this.ckb_showLaserSpot.UseSelectable = true;
			this.panel101.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel101.Controls.Add(this.tabControl_stageLensControl);
			this.panel101.Controls.Add(this.panel104);
			this.panel101.Controls.Add(this.pn_opticalImageAcquisition);
			this.panel101.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel101.Location = new global::System.Drawing.Point(708, 0);
			this.panel101.Name = "panel101";
			this.panel101.Size = new global::System.Drawing.Size(253, 562);
			this.panel101.TabIndex = 6;
			this.tabControl_stageLensControl.Controls.Add(this.tabPage_stageControl);
			this.tabControl_stageLensControl.Controls.Add(this.tabPage_lensCalibration);
			this.tabControl_stageLensControl.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.tabControl_stageLensControl.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.tabControl_stageLensControl.Location = new global::System.Drawing.Point(0, 241);
			this.tabControl_stageLensControl.Name = "tabControl_stageLensControl";
			this.tabControl_stageLensControl.SelectedIndex = 1;
			this.tabControl_stageLensControl.Size = new global::System.Drawing.Size(253, 321);
			this.tabControl_stageLensControl.TabIndex = 109;
			this.tabControl_stageLensControl.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabControl_stageLensControl.UseSelectable = true;
			this.tabControl_stageLensControl.SelectedIndexChanged += new global::System.EventHandler(this.tabControl_stageLensControl_SelectedIndexChanged);
			this.tabPage_lensCalibration.Controls.Add(this.ckbViewRange);
			this.tabPage_lensCalibration.Controls.Add(this.btn_lensInfoApply);
			this.tabPage_lensCalibration.Controls.Add(this.btn_lensInfoSave);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensOffsetY);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensOffsetY);
			this.tabPage_lensCalibration.Controls.Add(this.label29);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensOffsetX);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensOffsetX);
			this.tabPage_lensCalibration.Controls.Add(this.label30);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensStartY);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensStartY);
			this.tabPage_lensCalibration.Controls.Add(this.label47);
			this.tabPage_lensCalibration.Controls.Add(this.label54);
			this.tabPage_lensCalibration.Controls.Add(this.cbx_lensList);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensStartX);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensStartX);
			this.tabPage_lensCalibration.Controls.Add(this.label28);
			this.tabPage_lensCalibration.Controls.Add(this.label31);
			this.tabPage_lensCalibration.Controls.Add(this.label48);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensWidth);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_targetLength);
			this.tabPage_lensCalibration.Controls.Add(this.label57);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensName);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_selectedLensHeight);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensHeight);
			this.tabPage_lensCalibration.Controls.Add(this.label49);
			this.tabPage_lensCalibration.Controls.Add(this.tbx_newLensWidth);
			this.tabPage_lensCalibration.ForeColor = global::System.Drawing.Color.Transparent;
			this.tabPage_lensCalibration.HorizontalScrollbarBarColor = true;
			this.tabPage_lensCalibration.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_lensCalibration.HorizontalScrollbarSize = 1;
			this.tabPage_lensCalibration.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_lensCalibration.Name = "tabPage_lensCalibration";
			this.tabPage_lensCalibration.Padding = new global::System.Windows.Forms.Padding(1);
			this.tabPage_lensCalibration.Size = new global::System.Drawing.Size(245, 283);
			this.tabPage_lensCalibration.TabIndex = 0;
			this.tabPage_lensCalibration.Text = "Lens Calibration     ";
			this.tabPage_lensCalibration.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_lensCalibration.VerticalScrollbarBarColor = true;
			this.tabPage_lensCalibration.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_lensCalibration.VerticalScrollbarSize = 10;
			this.ckbViewRange.AutoSize = true;
			this.ckbViewRange.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.ckbViewRange.Location = new global::System.Drawing.Point(5, 11);
			this.ckbViewRange.Name = "ckbViewRange";
			this.ckbViewRange.Size = new global::System.Drawing.Size(98, 21);
			this.ckbViewRange.TabIndex = 69;
			this.ckbViewRange.Text = "View Range";
			this.ckbViewRange.UseVisualStyleBackColor = false;
			this.btn_lensInfoApply.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_lensInfoApply.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_lensInfoApply.FlatAppearance.BorderSize = 0;
			this.btn_lensInfoApply.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_lensInfoApply.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_lensInfoApply.ForeColor = global::System.Drawing.Color.White;
			this.btn_lensInfoApply.Image = global::RAON_Spec.Properties.Resources.accept;
			this.btn_lensInfoApply.Location = new global::System.Drawing.Point(215, 255);
			this.btn_lensInfoApply.Name = "btn_lensInfoApply";
			this.btn_lensInfoApply.Size = new global::System.Drawing.Size(25, 25);
			this.btn_lensInfoApply.TabIndex = 54;
			this.btn_lensInfoApply.UseVisualStyleBackColor = false;
			this.btn_lensInfoApply.Click += new global::System.EventHandler(this.btn_lensInfoApply_Click);
			this.btn_lensInfoSave.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_lensInfoSave.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_lensInfoSave.FlatAppearance.BorderSize = 0;
			this.btn_lensInfoSave.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_lensInfoSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_lensInfoSave.ForeColor = global::System.Drawing.Color.White;
			this.btn_lensInfoSave.Image = global::RAON_Spec.Properties.Resources.disk;
			this.btn_lensInfoSave.Location = new global::System.Drawing.Point(215, 224);
			this.btn_lensInfoSave.Name = "btn_lensInfoSave";
			this.btn_lensInfoSave.Size = new global::System.Drawing.Size(25, 25);
			this.btn_lensInfoSave.TabIndex = 55;
			this.btn_lensInfoSave.UseVisualStyleBackColor = false;
			this.btn_lensInfoSave.Click += new global::System.EventHandler(this.btn_lensInfoSave_Click);
			this.tbx_selectedLensOffsetY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensOffsetY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensOffsetY.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensOffsetY.Location = new global::System.Drawing.Point(61, 255);
			this.tbx_selectedLensOffsetY.Name = "tbx_selectedLensOffsetY";
			this.tbx_selectedLensOffsetY.ReadOnly = true;
			this.tbx_selectedLensOffsetY.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensOffsetY.TabIndex = 68;
			this.tbx_selectedLensOffsetY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_newLensOffsetY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensOffsetY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensOffsetY.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensOffsetY.Location = new global::System.Drawing.Point(127, 255);
			this.tbx_newLensOffsetY.Name = "tbx_newLensOffsetY";
			this.tbx_newLensOffsetY.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensOffsetY.TabIndex = 64;
			this.tbx_newLensOffsetY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label29.AutoSize = true;
			this.label29.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label29.ForeColor = global::System.Drawing.Color.White;
			this.label29.Location = new global::System.Drawing.Point(2, 259);
			this.label29.Name = "label29";
			this.label29.Size = new global::System.Drawing.Size(55, 17);
			this.label29.TabIndex = 66;
			this.label29.Text = "Offset Y";
			this.tbx_selectedLensOffsetX.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensOffsetX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensOffsetX.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensOffsetX.Location = new global::System.Drawing.Point(61, 224);
			this.tbx_selectedLensOffsetX.Name = "tbx_selectedLensOffsetX";
			this.tbx_selectedLensOffsetX.ReadOnly = true;
			this.tbx_selectedLensOffsetX.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensOffsetX.TabIndex = 67;
			this.tbx_selectedLensOffsetX.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_newLensOffsetX.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensOffsetX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensOffsetX.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensOffsetX.Location = new global::System.Drawing.Point(127, 224);
			this.tbx_newLensOffsetX.Name = "tbx_newLensOffsetX";
			this.tbx_newLensOffsetX.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensOffsetX.TabIndex = 63;
			this.tbx_newLensOffsetX.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label30.AutoSize = true;
			this.label30.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label30.ForeColor = global::System.Drawing.Color.White;
			this.label30.Location = new global::System.Drawing.Point(2, 228);
			this.label30.Name = "label30";
			this.label30.Size = new global::System.Drawing.Size(56, 17);
			this.label30.TabIndex = 65;
			this.label30.Text = "Offset X";
			this.tbx_selectedLensStartY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensStartY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensStartY.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensStartY.Location = new global::System.Drawing.Point(61, 193);
			this.tbx_selectedLensStartY.Name = "tbx_selectedLensStartY";
			this.tbx_selectedLensStartY.ReadOnly = true;
			this.tbx_selectedLensStartY.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensStartY.TabIndex = 62;
			this.tbx_selectedLensStartY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_newLensStartY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensStartY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensStartY.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensStartY.Location = new global::System.Drawing.Point(127, 193);
			this.tbx_newLensStartY.Name = "tbx_newLensStartY";
			this.tbx_newLensStartY.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensStartY.TabIndex = 58;
			this.tbx_newLensStartY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label47.AutoSize = true;
			this.label47.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label47.ForeColor = global::System.Drawing.Color.White;
			this.label47.Location = new global::System.Drawing.Point(1, 41);
			this.label47.Name = "label47";
			this.label47.Size = new global::System.Drawing.Size(35, 17);
			this.label47.TabIndex = 45;
			this.label47.Text = "Lens";
			this.label54.AutoSize = true;
			this.label54.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label54.ForeColor = global::System.Drawing.Color.White;
			this.label54.Location = new global::System.Drawing.Point(2, 197);
			this.label54.Name = "label54";
			this.label54.Size = new global::System.Drawing.Size(47, 17);
			this.label54.TabIndex = 60;
			this.label54.Text = "Start Y";
			this.cbx_lensList.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_lensList.ForeColor = global::System.Drawing.Color.White;
			this.cbx_lensList.FormattingEnabled = true;
			this.cbx_lensList.ItemHeight = 19;
			this.cbx_lensList.Location = new global::System.Drawing.Point(1, 65);
			this.cbx_lensList.Name = "cbx_lensList";
			this.cbx_lensList.Size = new global::System.Drawing.Size(103, 25);
			this.cbx_lensList.TabIndex = 46;
			this.cbx_lensList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_lensList.UseCustomForeColor = true;
			this.cbx_lensList.UseSelectable = true;
			this.cbx_lensList.SelectedIndexChanged += new global::System.EventHandler(this.cbx_lensList_SelectedIndexChanged);
			this.tbx_selectedLensStartX.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensStartX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensStartX.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensStartX.Location = new global::System.Drawing.Point(61, 162);
			this.tbx_selectedLensStartX.Name = "tbx_selectedLensStartX";
			this.tbx_selectedLensStartX.ReadOnly = true;
			this.tbx_selectedLensStartX.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensStartX.TabIndex = 61;
			this.tbx_selectedLensStartX.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_newLensStartX.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensStartX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensStartX.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensStartX.Location = new global::System.Drawing.Point(127, 162);
			this.tbx_newLensStartX.Name = "tbx_newLensStartX";
			this.tbx_newLensStartX.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensStartX.TabIndex = 57;
			this.tbx_newLensStartX.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label28.AutoSize = true;
			this.label28.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label28.ForeColor = global::System.Drawing.Color.White;
			this.label28.Location = new global::System.Drawing.Point(219, 11);
			this.label28.Name = "label28";
			this.label28.Size = new global::System.Drawing.Size(21, 17);
			this.label28.TabIndex = 34;
			this.label28.Text = "㎛";
			this.label31.AutoSize = true;
			this.label31.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label31.ForeColor = global::System.Drawing.Color.White;
			this.label31.Location = new global::System.Drawing.Point(106, 11);
			this.label31.Name = "label31";
			this.label31.Size = new global::System.Drawing.Size(46, 17);
			this.label31.TabIndex = 32;
			this.label31.Text = "Target";
			this.label48.AutoSize = true;
			this.label48.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label48.ForeColor = global::System.Drawing.Color.White;
			this.label48.Location = new global::System.Drawing.Point(2, 104);
			this.label48.Name = "label48";
			this.label48.Size = new global::System.Drawing.Size(43, 17);
			this.label48.TabIndex = 47;
			this.label48.Text = "Width";
			this.tbx_selectedLensWidth.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensWidth.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensWidth.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensWidth.Location = new global::System.Drawing.Point(61, 100);
			this.tbx_selectedLensWidth.Name = "tbx_selectedLensWidth";
			this.tbx_selectedLensWidth.ReadOnly = true;
			this.tbx_selectedLensWidth.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensWidth.TabIndex = 50;
			this.tbx_selectedLensWidth.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_targetLength.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_targetLength.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_targetLength.ForeColor = global::System.Drawing.Color.White;
			this.tbx_targetLength.Location = new global::System.Drawing.Point(158, 7);
			this.tbx_targetLength.Name = "tbx_targetLength";
			this.tbx_targetLength.Size = new global::System.Drawing.Size(55, 25);
			this.tbx_targetLength.TabIndex = 33;
			this.tbx_targetLength.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_targetLength.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_targetLength_KeyDown);
			this.label57.AutoSize = true;
			this.label57.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label57.ForeColor = global::System.Drawing.Color.White;
			this.label57.Location = new global::System.Drawing.Point(2, 166);
			this.label57.Name = "label57";
			this.label57.Size = new global::System.Drawing.Size(48, 17);
			this.label57.TabIndex = 59;
			this.label57.Text = "Start X";
			this.tbx_newLensName.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensName.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensName.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensName.Location = new global::System.Drawing.Point(111, 65);
			this.tbx_newLensName.Name = "tbx_newLensName";
			this.tbx_newLensName.Size = new global::System.Drawing.Size(129, 25);
			this.tbx_newLensName.TabIndex = 49;
			this.tbx_selectedLensHeight.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_selectedLensHeight.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_selectedLensHeight.ForeColor = global::System.Drawing.Color.White;
			this.tbx_selectedLensHeight.Location = new global::System.Drawing.Point(61, 131);
			this.tbx_selectedLensHeight.Name = "tbx_selectedLensHeight";
			this.tbx_selectedLensHeight.ReadOnly = true;
			this.tbx_selectedLensHeight.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_selectedLensHeight.TabIndex = 51;
			this.tbx_selectedLensHeight.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_newLensHeight.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensHeight.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensHeight.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensHeight.Location = new global::System.Drawing.Point(126, 131);
			this.tbx_newLensHeight.Name = "tbx_newLensHeight";
			this.tbx_newLensHeight.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensHeight.TabIndex = 53;
			this.tbx_newLensHeight.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label49.AutoSize = true;
			this.label49.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label49.ForeColor = global::System.Drawing.Color.White;
			this.label49.Location = new global::System.Drawing.Point(2, 135);
			this.label49.Name = "label49";
			this.label49.Size = new global::System.Drawing.Size(47, 17);
			this.label49.TabIndex = 48;
			this.label49.Text = "Height";
			this.tbx_newLensWidth.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_newLensWidth.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_newLensWidth.ForeColor = global::System.Drawing.Color.White;
			this.tbx_newLensWidth.Location = new global::System.Drawing.Point(127, 100);
			this.tbx_newLensWidth.Name = "tbx_newLensWidth";
			this.tbx_newLensWidth.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_newLensWidth.TabIndex = 52;
			this.tbx_newLensWidth.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tabPage_stageControl.Controls.Add(this.label2);
			this.tabPage_stageControl.Controls.Add(this.label1);
			this.tabPage_stageControl.Controls.Add(this.label51);
			this.tabPage_stageControl.Controls.Add(this.label52);
			this.tabPage_stageControl.Controls.Add(this.label53);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageXUnit);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageZMovement);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageYUnit);
			this.tabPage_stageControl.Controls.Add(this.label77);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageZUnit);
			this.tabPage_stageControl.Controls.Add(this.label33);
			this.tabPage_stageControl.Controls.Add(this.ckb_stageInitAtProgramStartup);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageZPos);
			this.tabPage_stageControl.Controls.Add(this.btn_setCurrentStagePos);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageYPos);
			this.tabPage_stageControl.Controls.Add(this.btn_stageAbsMove);
			this.tabPage_stageControl.Controls.Add(this.tbx_stageXPos);
			this.tabPage_stageControl.Controls.Add(this.label46);
			this.tabPage_stageControl.Controls.Add(this.cbx_stageAbsPosList);
			this.tabPage_stageControl.Controls.Add(this.label37);
			this.tabPage_stageControl.Controls.Add(this.label36);
			this.tabPage_stageControl.HorizontalScrollbarBarColor = true;
			this.tabPage_stageControl.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_stageControl.HorizontalScrollbarSize = 1;
			this.tabPage_stageControl.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_stageControl.Name = "tabPage_stageControl";
			this.tabPage_stageControl.Padding = new global::System.Windows.Forms.Padding(1);
			this.tabPage_stageControl.Size = new global::System.Drawing.Size(245, 283);
			this.tabPage_stageControl.TabIndex = 1;
			this.tabPage_stageControl.Text = "Stage Control     ";
			this.tabPage_stageControl.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_stageControl.VerticalScrollbarBarColor = true;
			this.tabPage_stageControl.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_stageControl.VerticalScrollbarSize = 10;
			this.label2.AutoSize = true;
			this.label2.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label2.ForeColor = global::System.Drawing.Color.White;
			this.label2.Location = new global::System.Drawing.Point(219, 11);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(21, 17);
			this.label2.TabIndex = 122;
			this.label2.Text = "㎜";
			this.label1.AutoSize = true;
			this.label1.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label1.ForeColor = global::System.Drawing.Color.White;
			this.label1.Location = new global::System.Drawing.Point(4, 59);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(131, 17);
			this.label1.TabIndex = 121;
			this.label1.Text = "Current Position (㎜)";
			this.label51.AutoSize = true;
			this.label51.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label51.ForeColor = global::System.Drawing.Color.White;
			this.label51.Location = new global::System.Drawing.Point(4, 202);
			this.label51.Name = "label51";
			this.label51.Size = new global::System.Drawing.Size(16, 17);
			this.label51.TabIndex = 118;
			this.label51.Text = "X";
			this.label52.AutoSize = true;
			this.label52.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label52.ForeColor = global::System.Drawing.Color.White;
			this.label52.Location = new global::System.Drawing.Point(84, 202);
			this.label52.Name = "label52";
			this.label52.Size = new global::System.Drawing.Size(15, 17);
			this.label52.TabIndex = 119;
			this.label52.Text = "Y";
			this.label53.AutoSize = true;
			this.label53.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label53.ForeColor = global::System.Drawing.Color.White;
			this.label53.Location = new global::System.Drawing.Point(163, 202);
			this.label53.Name = "label53";
			this.label53.Size = new global::System.Drawing.Size(16, 17);
			this.label53.TabIndex = 120;
			this.label53.Text = "Z";
			this.tbx_stageXUnit.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageXUnit.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageXUnit.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageXUnit.Location = new global::System.Drawing.Point(27, 198);
			this.tbx_stageXUnit.Name = "tbx_stageXUnit";
			this.tbx_stageXUnit.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageXUnit.TabIndex = 115;
			this.tbx_stageXUnit.Text = "1.0";
			this.tbx_stageXUnit.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_stageZMovement.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageZMovement.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageZMovement.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageZMovement.Location = new global::System.Drawing.Point(158, 7);
			this.tbx_stageZMovement.Name = "tbx_stageZMovement";
			this.tbx_stageZMovement.Size = new global::System.Drawing.Size(55, 25);
			this.tbx_stageZMovement.TabIndex = 103;
			this.tbx_stageZMovement.Text = "0.001";
			this.tbx_stageYUnit.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageYUnit.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageYUnit.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageYUnit.Location = new global::System.Drawing.Point(106, 198);
			this.tbx_stageYUnit.Name = "tbx_stageYUnit";
			this.tbx_stageYUnit.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageYUnit.TabIndex = 116;
			this.tbx_stageYUnit.Text = "1.0";
			this.tbx_stageYUnit.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label77.AutoSize = true;
			this.label77.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label77.ForeColor = global::System.Drawing.Color.White;
			this.label77.Location = new global::System.Drawing.Point(91, 11);
			this.label77.Name = "label77";
			this.label77.Size = new global::System.Drawing.Size(61, 17);
			this.label77.TabIndex = 102;
			this.label77.Text = "Focusing";
			this.tbx_stageZUnit.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageZUnit.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageZUnit.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageZUnit.Location = new global::System.Drawing.Point(186, 198);
			this.tbx_stageZUnit.Name = "tbx_stageZUnit";
			this.tbx_stageZUnit.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageZUnit.TabIndex = 117;
			this.tbx_stageZUnit.Text = "1.0";
			this.tbx_stageZUnit.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label33.AutoSize = true;
			this.label33.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label33.ForeColor = global::System.Drawing.Color.White;
			this.label33.Location = new global::System.Drawing.Point(4, 87);
			this.label33.Name = "label33";
			this.label33.Size = new global::System.Drawing.Size(16, 17);
			this.label33.TabIndex = 104;
			this.label33.Text = "X";
			this.ckb_stageInitAtProgramStartup.AutoSize = true;
			this.ckb_stageInitAtProgramStartup.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.ckb_stageInitAtProgramStartup.Checked = true;
			this.ckb_stageInitAtProgramStartup.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_stageInitAtProgramStartup.ForeColor = global::System.Drawing.Color.White;
			this.ckb_stageInitAtProgramStartup.Location = new global::System.Drawing.Point(7, 264);
			this.ckb_stageInitAtProgramStartup.Name = "ckb_stageInitAtProgramStartup";
			this.ckb_stageInitAtProgramStartup.Size = new global::System.Drawing.Size(168, 15);
			this.ckb_stageInitAtProgramStartup.TabIndex = 114;
			this.ckb_stageInitAtProgramStartup.Text = "Initialize at program startup";
			this.ckb_stageInitAtProgramStartup.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_stageInitAtProgramStartup.UseCustomForeColor = true;
			this.ckb_stageInitAtProgramStartup.UseSelectable = true;
			this.ckb_stageInitAtProgramStartup.CheckedChanged += new global::System.EventHandler(this.ckb_stageInitAtProgramStartup_CheckedChanged);
			this.tbx_stageZPos.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageZPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageZPos.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageZPos.Location = new global::System.Drawing.Point(186, 83);
			this.tbx_stageZPos.Name = "tbx_stageZPos";
			this.tbx_stageZPos.ReadOnly = true;
			this.tbx_stageZPos.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageZPos.TabIndex = 109;
			this.tbx_stageZPos.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.btn_setCurrentStagePos.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_setCurrentStagePos.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_setCurrentStagePos.ForeColor = global::System.Drawing.Color.DarkGray;
			this.btn_setCurrentStagePos.Location = new global::System.Drawing.Point(107, 164);
			this.btn_setCurrentStagePos.Name = "btn_setCurrentStagePos";
			this.btn_setCurrentStagePos.Padding = new global::System.Windows.Forms.Padding(3, 0, 0, 0);
			this.btn_setCurrentStagePos.Size = new global::System.Drawing.Size(25, 25);
			this.btn_setCurrentStagePos.TabIndex = 113;
			this.btn_setCurrentStagePos.Text = "▽";
			this.btn_setCurrentStagePos.UseVisualStyleBackColor = false;
			this.btn_setCurrentStagePos.Click += new global::System.EventHandler(this.btn_setCurrentStagePos_Click);
			this.tbx_stageYPos.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageYPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageYPos.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageYPos.Location = new global::System.Drawing.Point(106, 83);
			this.tbx_stageYPos.Name = "tbx_stageYPos";
			this.tbx_stageYPos.ReadOnly = true;
			this.tbx_stageYPos.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageYPos.TabIndex = 108;
			this.tbx_stageYPos.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.btn_stageAbsMove.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_stageAbsMove.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_stageAbsMove.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_stageAbsMove.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_stageAbsMove.ForeColor = global::System.Drawing.Color.White;
			this.btn_stageAbsMove.Location = new global::System.Drawing.Point(138, 164);
			this.btn_stageAbsMove.Name = "btn_stageAbsMove";
			this.btn_stageAbsMove.Size = new global::System.Drawing.Size(98, 25);
			this.btn_stageAbsMove.TabIndex = 112;
			this.btn_stageAbsMove.Text = "Move";
			this.btn_stageAbsMove.UseVisualStyleBackColor = false;
			this.btn_stageAbsMove.Click += new global::System.EventHandler(this.btn_stageAbsMove_Click);
			this.tbx_stageXPos.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_stageXPos.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_stageXPos.ForeColor = global::System.Drawing.Color.White;
			this.tbx_stageXPos.Location = new global::System.Drawing.Point(27, 83);
			this.tbx_stageXPos.Name = "tbx_stageXPos";
			this.tbx_stageXPos.ReadOnly = true;
			this.tbx_stageXPos.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_stageXPos.TabIndex = 107;
			this.tbx_stageXPos.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label46.AutoSize = true;
			this.label46.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label46.ForeColor = global::System.Drawing.Color.White;
			this.label46.Location = new global::System.Drawing.Point(4, 140);
			this.label46.Name = "label46";
			this.label46.Size = new global::System.Drawing.Size(120, 17);
			this.label46.TabIndex = 111;
			this.label46.Text = "Select Position (㎜)";
			this.cbx_stageAbsPosList.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.cbx_stageAbsPosList.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_stageAbsPosList.ForeColor = global::System.Drawing.Color.White;
			this.cbx_stageAbsPosList.FormattingEnabled = true;
			this.cbx_stageAbsPosList.ItemHeight = 19;
			this.cbx_stageAbsPosList.Location = new global::System.Drawing.Point(7, 164);
			this.cbx_stageAbsPosList.Name = "cbx_stageAbsPosList";
			this.cbx_stageAbsPosList.Size = new global::System.Drawing.Size(94, 25);
			this.cbx_stageAbsPosList.TabIndex = 110;
			this.cbx_stageAbsPosList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_stageAbsPosList.UseCustomForeColor = true;
			this.cbx_stageAbsPosList.UseSelectable = true;
			this.cbx_stageAbsPosList.SelectedIndexChanged += new global::System.EventHandler(this.cbx_stageAbsPosList_SelectedIndexChanged);
			this.label37.AutoSize = true;
			this.label37.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label37.ForeColor = global::System.Drawing.Color.White;
			this.label37.Location = new global::System.Drawing.Point(163, 87);
			this.label37.Name = "label37";
			this.label37.Size = new global::System.Drawing.Size(16, 17);
			this.label37.TabIndex = 106;
			this.label37.Text = "Z";
			this.label36.AutoSize = true;
			this.label36.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label36.ForeColor = global::System.Drawing.Color.White;
			this.label36.Location = new global::System.Drawing.Point(84, 87);
			this.label36.Name = "label36";
			this.label36.Size = new global::System.Drawing.Size(15, 17);
			this.label36.TabIndex = 105;
			this.label36.Text = "Y";
			this.panel104.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel104.Controls.Add(this.panel105);
			this.panel104.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel104.Location = new global::System.Drawing.Point(0, 130);
			this.panel104.Name = "panel104";
			this.panel104.Padding = new global::System.Windows.Forms.Padding(5);
			this.panel104.Size = new global::System.Drawing.Size(253, 11);
			this.panel104.TabIndex = 4;
			this.panel105.BackColor = global::System.Drawing.Color.DimGray;
			this.panel105.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel105.Location = new global::System.Drawing.Point(5, 5);
			this.panel105.Name = "panel105";
			this.panel105.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel105.Size = new global::System.Drawing.Size(243, 1);
			this.panel105.TabIndex = 3;
			this.pn_opticalImageAcquisition.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_opticalImageAcquisition.Controls.Add(this.btn_AutoShutterNDFilter);
			this.pn_opticalImageAcquisition.Controls.Add(this.btn_recordOpticalImage);
			this.pn_opticalImageAcquisition.Controls.Add(this.label4);
			this.pn_opticalImageAcquisition.Controls.Add(this.cbx_currentLens);
			this.pn_opticalImageAcquisition.Controls.Add(this.btn_imageSnapshot);
			this.pn_opticalImageAcquisition.Controls.Add(this.btn_playImageCcd);
			this.pn_opticalImageAcquisition.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pn_opticalImageAcquisition.Location = new global::System.Drawing.Point(0, 0);
			this.pn_opticalImageAcquisition.Name = "pn_opticalImageAcquisition";
			this.pn_opticalImageAcquisition.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_opticalImageAcquisition.Size = new global::System.Drawing.Size(253, 130);
			this.pn_opticalImageAcquisition.TabIndex = 3;
			this.btn_AutoShutterNDFilter.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_AutoShutterNDFilter.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_AutoShutterNDFilter.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_AutoShutterNDFilter.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_AutoShutterNDFilter.ForeColor = global::System.Drawing.Color.White;
			this.btn_AutoShutterNDFilter.Location = new global::System.Drawing.Point(134, 8);
			this.btn_AutoShutterNDFilter.Name = "btn_AutoShutterNDFilter";
			this.btn_AutoShutterNDFilter.Size = new global::System.Drawing.Size(110, 26);
			this.btn_AutoShutterNDFilter.TabIndex = 50;
			this.btn_AutoShutterNDFilter.Text = "Guide Beam";
			this.btn_AutoShutterNDFilter.UseVisualStyleBackColor = false;
			this.btn_AutoShutterNDFilter.Click += new global::System.EventHandler(this.btn_AutoShutterNDFilter_Click);
			this.btn_recordOpticalImage.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_recordOpticalImage.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_recordOpticalImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_recordOpticalImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_recordOpticalImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_recordOpticalImage.Location = new global::System.Drawing.Point(6, 40);
			this.btn_recordOpticalImage.Name = "btn_recordOpticalImage";
			this.btn_recordOpticalImage.Size = new global::System.Drawing.Size(110, 26);
			this.btn_recordOpticalImage.TabIndex = 49;
			this.btn_recordOpticalImage.Text = "Record";
			this.btn_recordOpticalImage.UseVisualStyleBackColor = false;
			this.btn_recordOpticalImage.Click += new global::System.EventHandler(this.btn_recordOpticalImage_Click);
			this.label4.AutoSize = true;
			this.label4.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label4.ForeColor = global::System.Drawing.Color.White;
			this.label4.Location = new global::System.Drawing.Point(5, 77);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(85, 17);
			this.label4.TabIndex = 47;
			this.label4.Text = "Current Lens";
			this.cbx_currentLens.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_currentLens.ForeColor = global::System.Drawing.Color.White;
			this.cbx_currentLens.FormattingEnabled = true;
			this.cbx_currentLens.ItemHeight = 19;
			this.cbx_currentLens.Location = new global::System.Drawing.Point(5, 97);
			this.cbx_currentLens.Name = "cbx_currentLens";
			this.cbx_currentLens.Size = new global::System.Drawing.Size(239, 25);
			this.cbx_currentLens.TabIndex = 48;
			this.cbx_currentLens.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_currentLens.UseCustomForeColor = true;
			this.cbx_currentLens.UseSelectable = true;
			this.cbx_currentLens.SelectedIndexChanged += new global::System.EventHandler(this.cbx_currentLens_SelectedIndexChanged);
			this.btn_imageSnapshot.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_imageSnapshot.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_imageSnapshot.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_imageSnapshot.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_imageSnapshot.ForeColor = global::System.Drawing.Color.White;
			this.btn_imageSnapshot.Location = new global::System.Drawing.Point(134, 40);
			this.btn_imageSnapshot.Name = "btn_imageSnapshot";
			this.btn_imageSnapshot.Size = new global::System.Drawing.Size(110, 26);
			this.btn_imageSnapshot.TabIndex = 23;
			this.btn_imageSnapshot.Text = "Snapshot";
			this.btn_imageSnapshot.UseVisualStyleBackColor = false;
			this.btn_imageSnapshot.Click += new global::System.EventHandler(this.btn_imageSnapshot_Click);
			this.btn_playImageCcd.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_playImageCcd.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_playImageCcd.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_playImageCcd.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_playImageCcd.ForeColor = global::System.Drawing.Color.White;
			this.btn_playImageCcd.Location = new global::System.Drawing.Point(6, 8);
			this.btn_playImageCcd.Name = "btn_playImageCcd";
			this.btn_playImageCcd.Size = new global::System.Drawing.Size(110, 26);
			this.btn_playImageCcd.TabIndex = 22;
			this.btn_playImageCcd.Text = "Stop";
			this.btn_playImageCcd.UseVisualStyleBackColor = false;
			this.btn_playImageCcd.Click += new global::System.EventHandler(this.btn_playImageCcd_Click);
			this.panel99.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel99.Controls.Add(this.panel100);
			this.panel99.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel99.Location = new global::System.Drawing.Point(0, 0);
			this.panel99.Name = "panel99";
			this.panel99.Padding = new global::System.Windows.Forms.Padding(1, 5, 1, 5);
			this.panel99.Size = new global::System.Drawing.Size(3, 562);
			this.panel99.TabIndex = 5;
			this.panel100.BackColor = global::System.Drawing.Color.DimGray;
			this.panel100.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel100.Location = new global::System.Drawing.Point(1, 5);
			this.panel100.Name = "panel100";
			this.panel100.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel100.Size = new global::System.Drawing.Size(1, 552);
			this.panel100.TabIndex = 3;
			this.panel95.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel95.Controls.Add(this.panel97);
			this.panel95.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel95.Location = new global::System.Drawing.Point(0, 562);
			this.panel95.Name = "panel95";
			this.panel95.Padding = new global::System.Windows.Forms.Padding(5);
			this.panel95.Size = new global::System.Drawing.Size(961, 11);
			this.panel95.TabIndex = 4;
			this.panel97.BackColor = global::System.Drawing.Color.DimGray;
			this.panel97.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel97.Location = new global::System.Drawing.Point(5, 5);
			this.panel97.Name = "panel97";
			this.panel97.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel97.Size = new global::System.Drawing.Size(951, 1);
			this.panel97.TabIndex = 3;
			this.panel102.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel102.Controls.Add(this.panel114);
			this.panel102.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel102.Location = new global::System.Drawing.Point(0, 573);
			this.panel102.Name = "panel102";
			this.panel102.Size = new global::System.Drawing.Size(961, 200);
			this.panel102.TabIndex = 5;
			this.panel114.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel114.Controls.Add(this.pn_snapshotList);
			this.panel114.Controls.Add(this.panel116);
			this.panel114.Controls.Add(this.panel115);
			this.panel114.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel114.Location = new global::System.Drawing.Point(0, 2);
			this.panel114.Name = "panel114";
			this.panel114.Size = new global::System.Drawing.Size(961, 198);
			this.panel114.TabIndex = 4;
			this.pn_snapshotList.AutoScroll = true;
			this.pn_snapshotList.AutoSize = true;
			this.pn_snapshotList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_snapshotList.Location = new global::System.Drawing.Point(0, 21);
			this.pn_snapshotList.Name = "pn_snapshotList";
			this.pn_snapshotList.Size = new global::System.Drawing.Size(961, 177);
			this.pn_snapshotList.TabIndex = 33;
			this.panel116.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel116.Controls.Add(this.panel117);
			this.panel116.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel116.Location = new global::System.Drawing.Point(0, 20);
			this.panel116.Name = "panel116";
			this.panel116.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel116.Size = new global::System.Drawing.Size(961, 1);
			this.panel116.TabIndex = 32;
			this.panel117.BackColor = global::System.Drawing.Color.DimGray;
			this.panel117.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel117.Location = new global::System.Drawing.Point(5, 0);
			this.panel117.Name = "panel117";
			this.panel117.Size = new global::System.Drawing.Size(951, 1);
			this.panel117.TabIndex = 3;
			this.panel115.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel115.Controls.Add(this.panel16);
			this.panel115.Controls.Add(this.lb_snapshotPath);
			this.panel115.Controls.Add(this.btn_selectSnapshotPath);
			this.panel115.Controls.Add(this.label55);
			this.panel115.Controls.Add(this.btn_snapshotCheckAll);
			this.panel115.Controls.Add(this.btn_snapshotRemoveAll);
			this.panel115.Controls.Add(this.btn_saveSnapshot);
			this.panel115.Controls.Add(this.rbtn_snapshotWithNone);
			this.panel115.Controls.Add(this.rbtn_snapshotWithCsv);
			this.panel115.Controls.Add(this.rbtn_snapshotWithTxt);
			this.panel115.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel115.Location = new global::System.Drawing.Point(0, 0);
			this.panel115.Name = "panel115";
			this.panel115.Padding = new global::System.Windows.Forms.Padding(0, 0, 5, 0);
			this.panel115.Size = new global::System.Drawing.Size(961, 20);
			this.panel115.TabIndex = 4;
			this.panel16.Controls.Add(this.rbtn_snapshotTimeSeries);
			this.panel16.Controls.Add(this.rbtn_snapshotIndexSeries);
			this.panel16.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel16.Location = new global::System.Drawing.Point(535, 0);
			this.panel16.Margin = new global::System.Windows.Forms.Padding(0);
			this.panel16.Name = "panel16";
			this.panel16.Size = new global::System.Drawing.Size(106, 20);
			this.panel16.TabIndex = 51;
			this.rbtn_snapshotTimeSeries.AutoSize = true;
			this.rbtn_snapshotTimeSeries.Checked = true;
			this.rbtn_snapshotTimeSeries.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.rbtn_snapshotTimeSeries.Location = new global::System.Drawing.Point(7, 0);
			this.rbtn_snapshotTimeSeries.Name = "rbtn_snapshotTimeSeries";
			this.rbtn_snapshotTimeSeries.Size = new global::System.Drawing.Size(47, 20);
			this.rbtn_snapshotTimeSeries.TabIndex = 44;
			this.rbtn_snapshotTimeSeries.TabStop = true;
			this.rbtn_snapshotTimeSeries.Text = "time";
			this.rbtn_snapshotTimeSeries.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_snapshotTimeSeries.UseCustomForeColor = true;
			this.rbtn_snapshotTimeSeries.UseSelectable = true;
			this.rbtn_snapshotIndexSeries.AutoSize = true;
			this.rbtn_snapshotIndexSeries.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.rbtn_snapshotIndexSeries.Location = new global::System.Drawing.Point(54, 0);
			this.rbtn_snapshotIndexSeries.Name = "rbtn_snapshotIndexSeries";
			this.rbtn_snapshotIndexSeries.Size = new global::System.Drawing.Size(52, 20);
			this.rbtn_snapshotIndexSeries.TabIndex = 43;
			this.rbtn_snapshotIndexSeries.Text = "index";
			this.rbtn_snapshotIndexSeries.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_snapshotIndexSeries.UseCustomForeColor = true;
			this.rbtn_snapshotIndexSeries.UseSelectable = true;
			this.lb_snapshotPath.BackColor = global::System.Drawing.Color.Transparent;
			this.lb_snapshotPath.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_snapshotPath.ForeColor = global::System.Drawing.Color.White;
			this.lb_snapshotPath.Location = new global::System.Drawing.Point(85, 0);
			this.lb_snapshotPath.Name = "lb_snapshotPath";
			this.lb_snapshotPath.Size = new global::System.Drawing.Size(445, 20);
			this.lb_snapshotPath.TabIndex = 50;
			this.lb_snapshotPath.Text = " ...";
			this.lb_snapshotPath.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_selectSnapshotPath.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_selectSnapshotPath.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.btn_selectSnapshotPath.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_selectSnapshotPath.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_selectSnapshotPath.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_selectSnapshotPath.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_selectSnapshotPath.Image = (global::System.Drawing.Image)resources.GetObject("btn_selectSnapshotPath.Image");
			this.btn_selectSnapshotPath.Location = new global::System.Drawing.Point(641, 0);
			this.btn_selectSnapshotPath.Name = "btn_selectSnapshotPath";
			this.btn_selectSnapshotPath.Size = new global::System.Drawing.Size(30, 20);
			this.btn_selectSnapshotPath.TabIndex = 48;
			this.btn_selectSnapshotPath.UseVisualStyleBackColor = false;
			this.btn_selectSnapshotPath.Click += new global::System.EventHandler(this.btn_selectSnapshotPath_Click);
			this.label55.BackColor = global::System.Drawing.Color.Transparent;
			this.label55.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label55.ForeColor = global::System.Drawing.Color.White;
			this.label55.Location = new global::System.Drawing.Point(0, 0);
			this.label55.Name = "label55";
			this.label55.Size = new global::System.Drawing.Size(85, 20);
			this.label55.TabIndex = 46;
			this.label55.Text = " Snapshot";
			this.label55.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_snapshotCheckAll.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_snapshotCheckAll.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.btn_snapshotCheckAll.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_snapshotCheckAll.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_snapshotCheckAll.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_snapshotCheckAll.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_snapshotCheckAll.Image = (global::System.Drawing.Image)resources.GetObject("btn_snapshotCheckAll.Image");
			this.btn_snapshotCheckAll.Location = new global::System.Drawing.Point(671, 0);
			this.btn_snapshotCheckAll.Name = "btn_snapshotCheckAll";
			this.btn_snapshotCheckAll.Size = new global::System.Drawing.Size(30, 20);
			this.btn_snapshotCheckAll.TabIndex = 45;
			this.btn_snapshotCheckAll.UseVisualStyleBackColor = false;
			this.btn_snapshotCheckAll.Click += new global::System.EventHandler(this.btn_snapshotCheckAll_Click);
			this.btn_snapshotRemoveAll.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_snapshotRemoveAll.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.btn_snapshotRemoveAll.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_snapshotRemoveAll.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_snapshotRemoveAll.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_snapshotRemoveAll.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_snapshotRemoveAll.Image = (global::System.Drawing.Image)resources.GetObject("btn_snapshotRemoveAll.Image");
			this.btn_snapshotRemoveAll.Location = new global::System.Drawing.Point(701, 0);
			this.btn_snapshotRemoveAll.Name = "btn_snapshotRemoveAll";
			this.btn_snapshotRemoveAll.Size = new global::System.Drawing.Size(30, 20);
			this.btn_snapshotRemoveAll.TabIndex = 44;
			this.btn_snapshotRemoveAll.UseVisualStyleBackColor = false;
			this.btn_snapshotRemoveAll.Click += new global::System.EventHandler(this.btn_snapshotRemoveAll_Click);
			this.btn_saveSnapshot.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_saveSnapshot.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.btn_saveSnapshot.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_saveSnapshot.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_saveSnapshot.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_saveSnapshot.ForeColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_saveSnapshot.Image = (global::System.Drawing.Image)resources.GetObject("btn_saveSnapshot.Image");
			this.btn_saveSnapshot.Location = new global::System.Drawing.Point(731, 0);
			this.btn_saveSnapshot.Name = "btn_saveSnapshot";
			this.btn_saveSnapshot.Size = new global::System.Drawing.Size(30, 20);
			this.btn_saveSnapshot.TabIndex = 43;
			this.btn_saveSnapshot.UseVisualStyleBackColor = false;
			this.btn_saveSnapshot.Click += new global::System.EventHandler(this.btn_saveSnapshot_Click);
			this.rbtn_snapshotWithNone.AutoSize = true;
			this.rbtn_snapshotWithNone.Checked = true;
			this.rbtn_snapshotWithNone.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.rbtn_snapshotWithNone.Location = new global::System.Drawing.Point(761, 0);
			this.rbtn_snapshotWithNone.Name = "rbtn_snapshotWithNone";
			this.rbtn_snapshotWithNone.Size = new global::System.Drawing.Size(50, 20);
			this.rbtn_snapshotWithNone.TabIndex = 42;
			this.rbtn_snapshotWithNone.TabStop = true;
			this.rbtn_snapshotWithNone.Text = "none";
			this.rbtn_snapshotWithNone.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_snapshotWithNone.UseCustomForeColor = true;
			this.rbtn_snapshotWithNone.UseSelectable = true;
			this.rbtn_snapshotWithCsv.AutoSize = true;
			this.rbtn_snapshotWithCsv.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.rbtn_snapshotWithCsv.Location = new global::System.Drawing.Point(811, 0);
			this.rbtn_snapshotWithCsv.Name = "rbtn_snapshotWithCsv";
			this.rbtn_snapshotWithCsv.Size = new global::System.Drawing.Size(74, 20);
			this.rbtn_snapshotWithCsv.TabIndex = 38;
			this.rbtn_snapshotWithCsv.Text = "with *.csv";
			this.rbtn_snapshotWithCsv.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_snapshotWithCsv.UseCustomForeColor = true;
			this.rbtn_snapshotWithCsv.UseSelectable = true;
			this.rbtn_snapshotWithTxt.AutoSize = true;
			this.rbtn_snapshotWithTxt.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.rbtn_snapshotWithTxt.Location = new global::System.Drawing.Point(885, 0);
			this.rbtn_snapshotWithTxt.Name = "rbtn_snapshotWithTxt";
			this.rbtn_snapshotWithTxt.Size = new global::System.Drawing.Size(71, 20);
			this.rbtn_snapshotWithTxt.TabIndex = 37;
			this.rbtn_snapshotWithTxt.Text = "with *.txt";
			this.rbtn_snapshotWithTxt.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_snapshotWithTxt.UseCustomForeColor = true;
			this.rbtn_snapshotWithTxt.UseSelectable = true;
			this.metroTabPage9.Controls.Add(this.panel119);
			this.metroTabPage9.Controls.Add(this.panel141);
			this.metroTabPage9.Controls.Add(this.panel118);
			this.metroTabPage9.HorizontalScrollbarBarColor = true;
			this.metroTabPage9.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage9.HorizontalScrollbarSize = 1;
			this.metroTabPage9.Location = new global::System.Drawing.Point(4, 38);
			this.metroTabPage9.Name = "metroTabPage9";
			this.metroTabPage9.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage9.Size = new global::System.Drawing.Size(1916, 775);
			this.metroTabPage9.TabIndex = 2;
			this.metroTabPage9.Text = "Mapping     ";
			this.metroTabPage9.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage9.VerticalScrollbarBarColor = true;
			this.metroTabPage9.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage9.VerticalScrollbarSize = 10;
			this.panel119.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel119.Controls.Add(this.tableLayoutPanel1);
			this.panel119.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel119.Location = new global::System.Drawing.Point(1, 31);
			this.panel119.Name = "panel119";
			this.panel119.Size = new global::System.Drawing.Size(1914, 381);
			this.panel119.TabIndex = 11;
			this.tableLayoutPanel1.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tableLayoutPanel1.ColumnCount = 4;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 39.5f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 39.5f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Absolute, 30f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 21f));
			this.tableLayoutPanel1.Controls.Add(this.panel120, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.panel122, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.metroTabControl1, 3, 0);
			this.tableLayoutPanel1.Controls.Add(this.panel29, 2, 0);
			this.tableLayoutPanel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 1;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 100f));
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(1914, 381);
			this.tableLayoutPanel1.TabIndex = 106;
			this.panel120.Controls.Add(this.pn_mapAccumSpectrum);
			this.panel120.Controls.Add(this.panel121);
			this.panel120.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel120.Location = new global::System.Drawing.Point(3, 3);
			this.panel120.Name = "panel120";
			this.panel120.Size = new global::System.Drawing.Size(738, 375);
			this.panel120.TabIndex = 0;
			this.pn_mapAccumSpectrum.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_mapAccumSpectrum.Location = new global::System.Drawing.Point(0, 0);
			this.pn_mapAccumSpectrum.Name = "pn_mapAccumSpectrum";
			this.pn_mapAccumSpectrum.Size = new global::System.Drawing.Size(738, 355);
			this.pn_mapAccumSpectrum.TabIndex = 106;
			this.panel121.Controls.Add(this.ckb_mapChartAutoFit);
			this.panel121.Controls.Add(this.panel82);
			this.panel121.Controls.Add(this.ckb_showMapCrosshair);
			this.panel121.Controls.Add(this.btn_mapAccumChartSaveImage);
			this.panel121.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel121.ForeColor = global::System.Drawing.Color.DarkGray;
			this.panel121.Location = new global::System.Drawing.Point(0, 355);
			this.panel121.Name = "panel121";
			this.panel121.Size = new global::System.Drawing.Size(738, 20);
			this.panel121.TabIndex = 105;
			this.ckb_mapChartAutoFit.AutoSize = true;
			this.ckb_mapChartAutoFit.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_mapChartAutoFit.Checked = true;
			this.ckb_mapChartAutoFit.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_mapChartAutoFit.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.ckb_mapChartAutoFit.ForeColor = global::System.Drawing.Color.White;
			this.ckb_mapChartAutoFit.Location = new global::System.Drawing.Point(559, 0);
			this.ckb_mapChartAutoFit.Name = "ckb_mapChartAutoFit";
			this.ckb_mapChartAutoFit.Size = new global::System.Drawing.Size(65, 20);
			this.ckb_mapChartAutoFit.TabIndex = 154;
			this.ckb_mapChartAutoFit.Text = "Auto Fit";
			this.ckb_mapChartAutoFit.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_mapChartAutoFit.UseSelectable = true;
			this.panel82.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel82.Location = new global::System.Drawing.Point(624, 0);
			this.panel82.Name = "panel82";
			this.panel82.Size = new global::System.Drawing.Size(10, 20);
			this.panel82.TabIndex = 153;
			this.ckb_showMapCrosshair.AutoSize = true;
			this.ckb_showMapCrosshair.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_showMapCrosshair.Checked = true;
			this.ckb_showMapCrosshair.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_showMapCrosshair.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.ckb_showMapCrosshair.ForeColor = global::System.Drawing.Color.White;
			this.ckb_showMapCrosshair.Location = new global::System.Drawing.Point(634, 0);
			this.ckb_showMapCrosshair.Name = "ckb_showMapCrosshair";
			this.ckb_showMapCrosshair.Size = new global::System.Drawing.Size(104, 20);
			this.ckb_showMapCrosshair.TabIndex = 152;
			this.ckb_showMapCrosshair.Text = "Show Crosshair";
			this.ckb_showMapCrosshair.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_showMapCrosshair.UseSelectable = true;
			this.ckb_showMapCrosshair.CheckedChanged += new global::System.EventHandler(this.ckb_showMapCrosshair_CheckedChanged);
			this.btn_mapAccumChartSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapAccumChartSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mapAccumChartSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapAccumChartSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mapAccumChartSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mapAccumChartSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mapAccumChartSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_mapAccumChartSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_mapAccumChartSaveImage.Image");
			this.btn_mapAccumChartSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_mapAccumChartSaveImage.Name = "btn_mapAccumChartSaveImage";
			this.btn_mapAccumChartSaveImage.Size = new global::System.Drawing.Size(35, 20);
			this.btn_mapAccumChartSaveImage.TabIndex = 117;
			this.btn_mapAccumChartSaveImage.UseVisualStyleBackColor = false;
			this.btn_mapAccumChartSaveImage.Click += new global::System.EventHandler(this.btn_mapAccumChartSaveImage_Click);
			this.panel122.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel122.Controls.Add(this.pn_mapSingleSpectrum);
			this.panel122.Controls.Add(this.panel123);
			this.panel122.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel122.Location = new global::System.Drawing.Point(747, 3);
			this.panel122.Name = "panel122";
			this.panel122.Size = new global::System.Drawing.Size(738, 375);
			this.panel122.TabIndex = 1;
			this.pn_mapSingleSpectrum.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_mapSingleSpectrum.Location = new global::System.Drawing.Point(0, 0);
			this.pn_mapSingleSpectrum.Name = "pn_mapSingleSpectrum";
			this.pn_mapSingleSpectrum.Size = new global::System.Drawing.Size(738, 355);
			this.pn_mapSingleSpectrum.TabIndex = 107;
			this.panel123.Controls.Add(this.lb_mapValuePixel);
			this.panel123.Controls.Add(this.label56);
			this.panel123.Controls.Add(this.lb_mapValueCounts);
			this.panel123.Controls.Add(this.label58);
			this.panel123.Controls.Add(this.lb_mapValueX);
			this.panel123.Controls.Add(this.label63);
			this.panel123.Controls.Add(this.panel124);
			this.panel123.Controls.Add(this.btn_mapSaveSingleSpectrum);
			this.panel123.Controls.Add(this.btn_mapSingleChartSaveImage);
			this.panel123.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel123.ForeColor = global::System.Drawing.Color.DarkGray;
			this.panel123.Location = new global::System.Drawing.Point(0, 355);
			this.panel123.Name = "panel123";
			this.panel123.Size = new global::System.Drawing.Size(738, 20);
			this.panel123.TabIndex = 105;
			this.lb_mapValuePixel.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_mapValuePixel.Location = new global::System.Drawing.Point(414, 0);
			this.lb_mapValuePixel.Name = "lb_mapValuePixel";
			this.lb_mapValuePixel.Size = new global::System.Drawing.Size(100, 20);
			this.lb_mapValuePixel.TabIndex = 142;
			this.lb_mapValuePixel.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label56.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label56.Location = new global::System.Drawing.Point(372, 0);
			this.label56.Name = "label56";
			this.label56.Size = new global::System.Drawing.Size(42, 20);
			this.label56.TabIndex = 141;
			this.label56.Text = "Pixel :";
			this.label56.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_mapValueCounts.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_mapValueCounts.Location = new global::System.Drawing.Point(272, 0);
			this.lb_mapValueCounts.Name = "lb_mapValueCounts";
			this.lb_mapValueCounts.Size = new global::System.Drawing.Size(100, 20);
			this.lb_mapValueCounts.TabIndex = 140;
			this.lb_mapValueCounts.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label58.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label58.Location = new global::System.Drawing.Point(214, 0);
			this.label58.Name = "label58";
			this.label58.Size = new global::System.Drawing.Size(58, 20);
			this.label58.TabIndex = 139;
			this.label58.Text = "Counts :";
			this.label58.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_mapValueX.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_mapValueX.Location = new global::System.Drawing.Point(114, 0);
			this.lb_mapValueX.Name = "lb_mapValueX";
			this.lb_mapValueX.Size = new global::System.Drawing.Size(100, 20);
			this.lb_mapValueX.TabIndex = 138;
			this.lb_mapValueX.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label63.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label63.Location = new global::System.Drawing.Point(90, 0);
			this.label63.Name = "label63";
			this.label63.Size = new global::System.Drawing.Size(24, 20);
			this.label63.TabIndex = 137;
			this.label63.Text = "X :";
			this.label63.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel124.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel124.Location = new global::System.Drawing.Point(70, 0);
			this.panel124.Name = "panel124";
			this.panel124.Size = new global::System.Drawing.Size(20, 20);
			this.panel124.TabIndex = 136;
			this.btn_mapSaveSingleSpectrum.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapSaveSingleSpectrum.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mapSaveSingleSpectrum.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapSaveSingleSpectrum.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mapSaveSingleSpectrum.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mapSaveSingleSpectrum.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mapSaveSingleSpectrum.ForeColor = global::System.Drawing.Color.White;
			this.btn_mapSaveSingleSpectrum.Image = (global::System.Drawing.Image)resources.GetObject("btn_mapSaveSingleSpectrum.Image");
			this.btn_mapSaveSingleSpectrum.Location = new global::System.Drawing.Point(35, 0);
			this.btn_mapSaveSingleSpectrum.Name = "btn_mapSaveSingleSpectrum";
			this.btn_mapSaveSingleSpectrum.Size = new global::System.Drawing.Size(35, 20);
			this.btn_mapSaveSingleSpectrum.TabIndex = 135;
			this.btn_mapSaveSingleSpectrum.UseVisualStyleBackColor = false;
			this.btn_mapSaveSingleSpectrum.Click += new global::System.EventHandler(this.btn_mapSaveSingleSpectrum_Click);
			this.btn_mapSingleChartSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapSingleChartSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mapSingleChartSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapSingleChartSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mapSingleChartSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mapSingleChartSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mapSingleChartSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_mapSingleChartSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_mapSingleChartSaveImage.Image");
			this.btn_mapSingleChartSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_mapSingleChartSaveImage.Name = "btn_mapSingleChartSaveImage";
			this.btn_mapSingleChartSaveImage.Size = new global::System.Drawing.Size(35, 20);
			this.btn_mapSingleChartSaveImage.TabIndex = 121;
			this.btn_mapSingleChartSaveImage.UseVisualStyleBackColor = false;
			this.btn_mapSingleChartSaveImage.Click += new global::System.EventHandler(this.btn_mapSingleChartSaveImage_Click);
			this.metroTabControl1.Controls.Add(this.metroTabPage5);
			this.metroTabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.metroTabControl1.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.metroTabControl1.Location = new global::System.Drawing.Point(1521, 3);
			this.metroTabControl1.Name = "metroTabControl1";
			this.metroTabControl1.SelectedIndex = 0;
			this.metroTabControl1.Size = new global::System.Drawing.Size(390, 375);
			this.metroTabControl1.Style = global::MetroFramework.MetroColorStyle.Red;
			this.metroTabControl1.TabIndex = 2;
			this.metroTabControl1.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl1.UseSelectable = true;
			this.metroTabPage5.Controls.Add(this.pn_mapOpticalImageChart);
			this.metroTabPage5.Controls.Add(this.panel125);
			this.metroTabPage5.Controls.Add(this.panel126);
			this.metroTabPage5.HorizontalScrollbarBarColor = true;
			this.metroTabPage5.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage5.HorizontalScrollbarSize = 1;
			this.metroTabPage5.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage5.Name = "metroTabPage5";
			this.metroTabPage5.Padding = new global::System.Windows.Forms.Padding(2, 1, 1, 1);
			this.metroTabPage5.Size = new global::System.Drawing.Size(382, 337);
			this.metroTabPage5.TabIndex = 0;
			this.metroTabPage5.Text = "Optical Image        ";
			this.metroTabPage5.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage5.VerticalScrollbarBarColor = true;
			this.metroTabPage5.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage5.VerticalScrollbarSize = 10;
			this.pn_mapOpticalImageChart.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_mapOpticalImageChart.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_mapOpticalImageChart.Location = new global::System.Drawing.Point(2, 1);
			this.pn_mapOpticalImageChart.Name = "pn_mapOpticalImageChart";
			this.pn_mapOpticalImageChart.Size = new global::System.Drawing.Size(379, 307);
			this.pn_mapOpticalImageChart.TabIndex = 9;
			this.panel125.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel125.Controls.Add(this.btn_opticalImageCopyToClipboard);
			this.panel125.Controls.Add(this.btn_opticalImageSaveImage);
			this.panel125.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel125.Location = new global::System.Drawing.Point(2, 308);
			this.panel125.Name = "panel125";
			this.panel125.Size = new global::System.Drawing.Size(379, 25);
			this.panel125.TabIndex = 8;
			this.btn_opticalImageCopyToClipboard.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_opticalImageCopyToClipboard.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_opticalImageCopyToClipboard.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_opticalImageCopyToClipboard.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_opticalImageCopyToClipboard.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_opticalImageCopyToClipboard.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_opticalImageCopyToClipboard.ForeColor = global::System.Drawing.Color.White;
			this.btn_opticalImageCopyToClipboard.Image = (global::System.Drawing.Image)resources.GetObject("btn_opticalImageCopyToClipboard.Image");
			this.btn_opticalImageCopyToClipboard.Location = new global::System.Drawing.Point(30, 0);
			this.btn_opticalImageCopyToClipboard.Name = "btn_opticalImageCopyToClipboard";
			this.btn_opticalImageCopyToClipboard.Size = new global::System.Drawing.Size(30, 25);
			this.btn_opticalImageCopyToClipboard.TabIndex = 182;
			this.btn_opticalImageCopyToClipboard.UseVisualStyleBackColor = false;
			this.btn_opticalImageCopyToClipboard.Click += new global::System.EventHandler(this.btn_opticalImageCopyToClipboard_Click);
			this.btn_opticalImageSaveImage.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_opticalImageSaveImage.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_opticalImageSaveImage.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_opticalImageSaveImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_opticalImageSaveImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_opticalImageSaveImage.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_opticalImageSaveImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_opticalImageSaveImage.Image = (global::System.Drawing.Image)resources.GetObject("btn_opticalImageSaveImage.Image");
			this.btn_opticalImageSaveImage.Location = new global::System.Drawing.Point(0, 0);
			this.btn_opticalImageSaveImage.Name = "btn_opticalImageSaveImage";
			this.btn_opticalImageSaveImage.Size = new global::System.Drawing.Size(30, 25);
			this.btn_opticalImageSaveImage.TabIndex = 181;
			this.btn_opticalImageSaveImage.UseVisualStyleBackColor = false;
			this.btn_opticalImageSaveImage.Click += new global::System.EventHandler(this.btn_opticalImageSaveImage_Click);
			this.panel126.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel126.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel126.Location = new global::System.Drawing.Point(2, 333);
			this.panel126.Name = "panel126";
			this.panel126.Size = new global::System.Drawing.Size(379, 3);
			this.panel126.TabIndex = 2;
			this.panel29.Controls.Add(this.vScrollBar_mapDepth);
			this.panel29.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel29.Location = new global::System.Drawing.Point(1491, 3);
			this.panel29.Name = "panel29";
			this.panel29.Padding = new global::System.Windows.Forms.Padding(3, 40, 3, 70);
			this.panel29.Size = new global::System.Drawing.Size(24, 375);
			this.panel29.TabIndex = 3;
			this.vScrollBar_mapDepth.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.vScrollBar_mapDepth.Enabled = false;
			this.vScrollBar_mapDepth.LargeChange = 1;
			this.vScrollBar_mapDepth.Location = new global::System.Drawing.Point(3, 40);
			this.vScrollBar_mapDepth.Maximum = 10;
			this.vScrollBar_mapDepth.Name = "vScrollBar_mapDepth";
			this.vScrollBar_mapDepth.Size = new global::System.Drawing.Size(18, 265);
			this.vScrollBar_mapDepth.TabIndex = 0;
			this.vScrollBar_mapDepth.ValueChanged += new global::System.EventHandler(this.vScrollBar_mapDepth_ValueChanged);
			this.panel141.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel141.Controls.Add(this.panel151);
			this.panel141.Controls.Add(this.panel153);
			this.panel141.Controls.Add(this.ckb_mapBackSub);
			this.panel141.Controls.Add(this.panel155);
			this.panel141.Controls.Add(this.btn_mapBackSub);
			this.panel141.Controls.Add(this.panel156);
			this.panel141.Controls.Add(this.ckb_mapFindPeak);
			this.panel141.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel141.Location = new global::System.Drawing.Point(1, 1);
			this.panel141.Name = "panel141";
			this.panel141.Size = new global::System.Drawing.Size(1914, 30);
			this.panel141.TabIndex = 10;
			this.panel151.Controls.Add(this.numUpDown_mapBackSubPolyOrder);
			this.panel151.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel151.Location = new global::System.Drawing.Point(296, 0);
			this.panel151.Name = "panel151";
			this.panel151.Padding = new global::System.Windows.Forms.Padding(0, 3, 0, 0);
			this.panel151.Size = new global::System.Drawing.Size(50, 30);
			this.panel151.TabIndex = 162;
			this.numUpDown_mapBackSubPolyOrder.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_mapBackSubPolyOrder.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.numUpDown_mapBackSubPolyOrder.ForeColor = global::System.Drawing.Color.DarkGray;
			this.numUpDown_mapBackSubPolyOrder.Location = new global::System.Drawing.Point(0, 3);
			this.numUpDown_mapBackSubPolyOrder.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.numUpDown_mapBackSubPolyOrder.Name = "numUpDown_mapBackSubPolyOrder";
			this.numUpDown_mapBackSubPolyOrder.Size = new global::System.Drawing.Size(50, 25);
			this.numUpDown_mapBackSubPolyOrder.TabIndex = 78;
			this.numUpDown_mapBackSubPolyOrder.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numUpDown_mapBackSubPolyOrder;
			int[] array3 = new int[4];
			array3[0] = 5;
			numericUpDown3.Value = new decimal(array3);
			this.numUpDown_mapBackSubPolyOrder.ValueChanged += new global::System.EventHandler(this.numUpDown_mapBackSubPolyOrder_ValueChanged);
			this.panel153.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel153.Location = new global::System.Drawing.Point(291, 0);
			this.panel153.Name = "panel153";
			this.panel153.Size = new global::System.Drawing.Size(5, 30);
			this.panel153.TabIndex = 161;
			this.ckb_mapBackSub.AutoSize = true;
			this.ckb_mapBackSub.CheckAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.ckb_mapBackSub.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_mapBackSub.ForeColor = global::System.Drawing.Color.White;
			this.ckb_mapBackSub.Location = new global::System.Drawing.Point(275, 0);
			this.ckb_mapBackSub.Name = "ckb_mapBackSub";
			this.ckb_mapBackSub.Size = new global::System.Drawing.Size(16, 30);
			this.ckb_mapBackSub.TabIndex = 160;
			this.ckb_mapBackSub.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_mapBackSub.UseCustomForeColor = true;
			this.ckb_mapBackSub.UseSelectable = true;
			this.ckb_mapBackSub.CheckedChanged += new global::System.EventHandler(this.ckb_mapBackSub_CheckedChanged);
			this.panel155.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel155.Location = new global::System.Drawing.Point(270, 0);
			this.panel155.Name = "panel155";
			this.panel155.Size = new global::System.Drawing.Size(5, 30);
			this.panel155.TabIndex = 159;
			this.btn_mapBackSub.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapBackSub.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mapBackSub.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mapBackSub.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mapBackSub.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mapBackSub.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mapBackSub.ForeColor = global::System.Drawing.Color.White;
			this.btn_mapBackSub.Image = (global::System.Drawing.Image)resources.GetObject("btn_mapBackSub.Image");
			this.btn_mapBackSub.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_mapBackSub.Location = new global::System.Drawing.Point(160, 0);
			this.btn_mapBackSub.Name = "btn_mapBackSub";
			this.btn_mapBackSub.Size = new global::System.Drawing.Size(110, 30);
			this.btn_mapBackSub.TabIndex = 158;
			this.btn_mapBackSub.Text = "     Back Sub";
			this.btn_mapBackSub.UseVisualStyleBackColor = false;
			this.btn_mapBackSub.Click += new global::System.EventHandler(this.btn_mapBackSub_Click);
			this.panel156.Controls.Add(this.numUpDown_mapPeakCount);
			this.panel156.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel156.Location = new global::System.Drawing.Point(110, 0);
			this.panel156.Name = "panel156";
			this.panel156.Padding = new global::System.Windows.Forms.Padding(0, 3, 0, 0);
			this.panel156.Size = new global::System.Drawing.Size(50, 30);
			this.panel156.TabIndex = 157;
			this.numUpDown_mapPeakCount.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_mapPeakCount.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.numUpDown_mapPeakCount.ForeColor = global::System.Drawing.Color.DarkGray;
			this.numUpDown_mapPeakCount.Location = new global::System.Drawing.Point(0, 3);
			this.numUpDown_mapPeakCount.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.numUpDown_mapPeakCount.Name = "numUpDown_mapPeakCount";
			this.numUpDown_mapPeakCount.Size = new global::System.Drawing.Size(50, 25);
			this.numUpDown_mapPeakCount.TabIndex = 78;
			this.numUpDown_mapPeakCount.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.numUpDown_mapPeakCount;
			int[] array4 = new int[4];
			array4[0] = 5;
			numericUpDown4.Value = new decimal(array4);
			this.numUpDown_mapPeakCount.ValueChanged += new global::System.EventHandler(this.numUpDown_mapPeakCount_ValueChanged);
			this.ckb_mapFindPeak.Appearance = global::System.Windows.Forms.Appearance.Button;
			this.ckb_mapFindPeak.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_mapFindPeak.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.ckb_mapFindPeak.FlatAppearance.CheckedBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.ckb_mapFindPeak.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.ckb_mapFindPeak.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.ckb_mapFindPeak.ForeColor = global::System.Drawing.Color.White;
			this.ckb_mapFindPeak.Image = (global::System.Drawing.Image)resources.GetObject("ckb_mapFindPeak.Image");
			this.ckb_mapFindPeak.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.ckb_mapFindPeak.Location = new global::System.Drawing.Point(0, 0);
			this.ckb_mapFindPeak.Name = "ckb_mapFindPeak";
			this.ckb_mapFindPeak.Size = new global::System.Drawing.Size(110, 30);
			this.ckb_mapFindPeak.TabIndex = 156;
			this.ckb_mapFindPeak.Text = "     Find Peak";
			this.ckb_mapFindPeak.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.ckb_mapFindPeak.UseVisualStyleBackColor = true;
			this.ckb_mapFindPeak.CheckedChanged += new global::System.EventHandler(this.ckb_mapFindPeak_CheckedChanged);
			this.panel118.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel118.Controls.Add(this.panel133);
			this.panel118.Controls.Add(this.panel159);
			this.panel118.Controls.Add(this.metroTabControl2);
			this.panel118.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel118.Location = new global::System.Drawing.Point(1, 412);
			this.panel118.Name = "panel118";
			this.panel118.Size = new global::System.Drawing.Size(1914, 362);
			this.panel118.TabIndex = 4;
			this.panel133.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel133.Controls.Add(this.metroTabControl3);
			this.panel133.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel133.Location = new global::System.Drawing.Point(440, 0);
			this.panel133.Name = "panel133";
			this.panel133.Size = new global::System.Drawing.Size(1474, 362);
			this.panel133.TabIndex = 55;
			this.metroTabControl3.Controls.Add(this.tabPage_roiList);
			this.metroTabControl3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.metroTabControl3.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.metroTabControl3.Location = new global::System.Drawing.Point(0, 0);
			this.metroTabControl3.Name = "metroTabControl3";
			this.metroTabControl3.SelectedIndex = 0;
			this.metroTabControl3.Size = new global::System.Drawing.Size(1474, 362);
			this.metroTabControl3.Style = global::MetroFramework.MetroColorStyle.Blue;
			this.metroTabControl3.TabIndex = 5;
			this.metroTabControl3.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl3.UseSelectable = true;
			this.tabPage_roiList.Controls.Add(this.pn_roiList);
			this.tabPage_roiList.HorizontalScrollbar = true;
			this.tabPage_roiList.HorizontalScrollbarBarColor = true;
			this.tabPage_roiList.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_roiList.HorizontalScrollbarSize = 1;
			this.tabPage_roiList.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_roiList.Name = "tabPage_roiList";
			this.tabPage_roiList.Padding = new global::System.Windows.Forms.Padding(1);
			this.tabPage_roiList.Size = new global::System.Drawing.Size(1466, 324);
			this.tabPage_roiList.TabIndex = 0;
			this.tabPage_roiList.Text = "ROI List                   ";
			this.tabPage_roiList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_roiList.VerticalScrollbar = true;
			this.tabPage_roiList.VerticalScrollbarBarColor = true;
			this.tabPage_roiList.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_roiList.VerticalScrollbarSize = 10;
			this.pn_roiList.AutoScroll = true;
			this.pn_roiList.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_roiList.Controls.Add(this.pn_stackViewScale);
			this.pn_roiList.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_roiList.Location = new global::System.Drawing.Point(1, 1);
			this.pn_roiList.Name = "pn_roiList";
			this.pn_roiList.Size = new global::System.Drawing.Size(1464, 322);
			this.pn_roiList.TabIndex = 4;
			this.pn_stackViewScale.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_stackViewScale.Controls.Add(this.lb_mapStackScale);
			this.pn_stackViewScale.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pn_stackViewScale.Location = new global::System.Drawing.Point(0, 305);
			this.pn_stackViewScale.Name = "pn_stackViewScale";
			this.pn_stackViewScale.Size = new global::System.Drawing.Size(1464, 17);
			this.pn_stackViewScale.TabIndex = 5;
			this.lb_mapStackScale.AutoSize = true;
			this.lb_mapStackScale.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_mapStackScale.ForeColor = global::System.Drawing.Color.DarkGray;
			this.lb_mapStackScale.Location = new global::System.Drawing.Point(0, 0);
			this.lb_mapStackScale.Name = "lb_mapStackScale";
			this.lb_mapStackScale.Size = new global::System.Drawing.Size(254, 17);
			this.lb_mapStackScale.TabIndex = 172;
			this.lb_mapStackScale.Text = "Stack View Scale - X : Y : Z = 1 : 1 : 0.15";
			this.lb_mapStackScale.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_mapStackScale.Visible = false;
			this.panel159.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel159.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel159.Location = new global::System.Drawing.Point(395, 0);
			this.panel159.Name = "panel159";
			this.panel159.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel159.Size = new global::System.Drawing.Size(45, 362);
			this.panel159.TabIndex = 54;
			this.metroTabControl2.Controls.Add(this.metroTabPage6);
			this.metroTabControl2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.metroTabControl2.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.metroTabControl2.Location = new global::System.Drawing.Point(0, 0);
			this.metroTabControl2.Name = "metroTabControl2";
			this.metroTabControl2.SelectedIndex = 0;
			this.metroTabControl2.Size = new global::System.Drawing.Size(395, 362);
			this.metroTabControl2.Style = global::MetroFramework.MetroColorStyle.Yellow;
			this.metroTabControl2.TabIndex = 53;
			this.metroTabControl2.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabControl2.UseSelectable = true;
			this.metroTabPage6.Controls.Add(this.pn_mapMergedImageChart);
			this.metroTabPage6.Controls.Add(this.panel128);
			this.metroTabPage6.Controls.Add(this.panel131);
			this.metroTabPage6.HorizontalScrollbarBarColor = true;
			this.metroTabPage6.HorizontalScrollbarHighlightOnWheel = false;
			this.metroTabPage6.HorizontalScrollbarSize = 1;
			this.metroTabPage6.Location = new global::System.Drawing.Point(4, 34);
			this.metroTabPage6.Name = "metroTabPage6";
			this.metroTabPage6.Padding = new global::System.Windows.Forms.Padding(1);
			this.metroTabPage6.Size = new global::System.Drawing.Size(387, 324);
			this.metroTabPage6.TabIndex = 0;
			this.metroTabPage6.Text = "Merged Image      ";
			this.metroTabPage6.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroTabPage6.VerticalScrollbarBarColor = true;
			this.metroTabPage6.VerticalScrollbarHighlightOnWheel = false;
			this.metroTabPage6.VerticalScrollbarSize = 10;
			this.pn_mapMergedImageChart.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_mapMergedImageChart.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_mapMergedImageChart.Location = new global::System.Drawing.Point(1, 1);
			this.pn_mapMergedImageChart.Name = "pn_mapMergedImageChart";
			this.pn_mapMergedImageChart.Size = new global::System.Drawing.Size(385, 280);
			this.pn_mapMergedImageChart.TabIndex = 8;
			this.panel128.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel128.Controls.Add(this.btn_mergedImageSaveTargetData);
			this.panel128.Controls.Add(this.btn_mergedImageCopyToClipboard);
			this.panel128.Controls.Add(this.btn_mergedImageSave);
			this.panel128.Controls.Add(this.panel129);
			this.panel128.Controls.Add(this.ckb_stackView);
			this.panel128.Controls.Add(this.lb_selectedPixel);
			this.panel128.Controls.Add(this.rbtn_mergedImage3dView);
			this.panel128.Controls.Add(this.rbtn_mergedImage2dView);
			this.panel128.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel128.Location = new global::System.Drawing.Point(1, 281);
			this.panel128.Name = "panel128";
			this.panel128.Size = new global::System.Drawing.Size(385, 25);
			this.panel128.TabIndex = 7;
			this.btn_mergedImageSaveTargetData.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageSaveTargetData.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mergedImageSaveTargetData.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageSaveTargetData.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mergedImageSaveTargetData.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mergedImageSaveTargetData.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mergedImageSaveTargetData.ForeColor = global::System.Drawing.Color.White;
			this.btn_mergedImageSaveTargetData.Image = (global::System.Drawing.Image)resources.GetObject("btn_mergedImageSaveTargetData.Image");
			this.btn_mergedImageSaveTargetData.Location = new global::System.Drawing.Point(225, 0);
			this.btn_mergedImageSaveTargetData.Name = "btn_mergedImageSaveTargetData";
			this.btn_mergedImageSaveTargetData.Size = new global::System.Drawing.Size(30, 25);
			this.btn_mergedImageSaveTargetData.TabIndex = 164;
			this.btn_mergedImageSaveTargetData.UseVisualStyleBackColor = false;
			this.btn_mergedImageSaveTargetData.Click += new global::System.EventHandler(this.btn_mergedImageSaveTargetData_Click);
			this.btn_mergedImageCopyToClipboard.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageCopyToClipboard.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mergedImageCopyToClipboard.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageCopyToClipboard.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mergedImageCopyToClipboard.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mergedImageCopyToClipboard.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mergedImageCopyToClipboard.ForeColor = global::System.Drawing.Color.White;
			this.btn_mergedImageCopyToClipboard.Image = (global::System.Drawing.Image)resources.GetObject("btn_mergedImageCopyToClipboard.Image");
			this.btn_mergedImageCopyToClipboard.Location = new global::System.Drawing.Point(195, 0);
			this.btn_mergedImageCopyToClipboard.Name = "btn_mergedImageCopyToClipboard";
			this.btn_mergedImageCopyToClipboard.Size = new global::System.Drawing.Size(30, 25);
			this.btn_mergedImageCopyToClipboard.TabIndex = 163;
			this.btn_mergedImageCopyToClipboard.UseVisualStyleBackColor = false;
			this.btn_mergedImageCopyToClipboard.Click += new global::System.EventHandler(this.btn_mergedImageCopyToClipboard_Click);
			this.btn_mergedImageSave.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageSave.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btn_mergedImageSave.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_mergedImageSave.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_mergedImageSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_mergedImageSave.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_mergedImageSave.ForeColor = global::System.Drawing.Color.White;
			this.btn_mergedImageSave.Image = (global::System.Drawing.Image)resources.GetObject("btn_mergedImageSave.Image");
			this.btn_mergedImageSave.Location = new global::System.Drawing.Point(165, 0);
			this.btn_mergedImageSave.Name = "btn_mergedImageSave";
			this.btn_mergedImageSave.Size = new global::System.Drawing.Size(30, 25);
			this.btn_mergedImageSave.TabIndex = 162;
			this.btn_mergedImageSave.UseVisualStyleBackColor = false;
			this.btn_mergedImageSave.Click += new global::System.EventHandler(this.btn_mergedImageSave_Click);
			this.panel129.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel129.Controls.Add(this.panel130);
			this.panel129.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel129.Location = new global::System.Drawing.Point(159, 0);
			this.panel129.Name = "panel129";
			this.panel129.Padding = new global::System.Windows.Forms.Padding(5, 7, 0, 7);
			this.panel129.Size = new global::System.Drawing.Size(6, 25);
			this.panel129.TabIndex = 161;
			this.panel130.BackColor = global::System.Drawing.Color.DimGray;
			this.panel130.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel130.Location = new global::System.Drawing.Point(5, 7);
			this.panel130.Name = "panel130";
			this.panel130.Size = new global::System.Drawing.Size(1, 11);
			this.panel130.TabIndex = 0;
			this.ckb_stackView.AutoSize = true;
			this.ckb_stackView.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.ckb_stackView.ForeColor = global::System.Drawing.Color.White;
			this.ckb_stackView.Location = new global::System.Drawing.Point(80, 0);
			this.ckb_stackView.Name = "ckb_stackView";
			this.ckb_stackView.Size = new global::System.Drawing.Size(79, 25);
			this.ckb_stackView.TabIndex = 160;
			this.ckb_stackView.Text = "Stack View";
			this.ckb_stackView.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_stackView.UseCustomForeColor = true;
			this.ckb_stackView.UseSelectable = true;
			this.ckb_stackView.CheckedChanged += new global::System.EventHandler(this.ckb_stackView_CheckedChanged);
			this.lb_selectedPixel.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lb_selectedPixel.Font = new global::System.Drawing.Font("맑은 고딕", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_selectedPixel.ForeColor = global::System.Drawing.Color.DarkGray;
			this.lb_selectedPixel.Location = new global::System.Drawing.Point(291, 0);
			this.lb_selectedPixel.Name = "lb_selectedPixel";
			this.lb_selectedPixel.Size = new global::System.Drawing.Size(94, 25);
			this.lb_selectedPixel.TabIndex = 119;
			this.lb_selectedPixel.Text = "...";
			this.lb_selectedPixel.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.rbtn_mergedImage3dView.BackColor = global::System.Drawing.Color.DimGray;
			this.rbtn_mergedImage3dView.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.rbtn_mergedImage3dView.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_mergedImage3dView.Location = new global::System.Drawing.Point(40, 0);
			this.rbtn_mergedImage3dView.Name = "rbtn_mergedImage3dView";
			this.rbtn_mergedImage3dView.Size = new global::System.Drawing.Size(40, 25);
			this.rbtn_mergedImage3dView.TabIndex = 109;
			this.rbtn_mergedImage3dView.Text = "3D";
			this.rbtn_mergedImage3dView.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_mergedImage3dView.UseSelectable = true;
			this.rbtn_mergedImage3dView.CheckedChanged += new global::System.EventHandler(this.rbtn_mergedImage3dView_CheckedChanged);
			this.rbtn_mergedImage2dView.BackColor = global::System.Drawing.Color.DimGray;
			this.rbtn_mergedImage2dView.Checked = true;
			this.rbtn_mergedImage2dView.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.rbtn_mergedImage2dView.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_mergedImage2dView.Location = new global::System.Drawing.Point(0, 0);
			this.rbtn_mergedImage2dView.Name = "rbtn_mergedImage2dView";
			this.rbtn_mergedImage2dView.Size = new global::System.Drawing.Size(40, 25);
			this.rbtn_mergedImage2dView.TabIndex = 108;
			this.rbtn_mergedImage2dView.TabStop = true;
			this.rbtn_mergedImage2dView.Text = "2D";
			this.rbtn_mergedImage2dView.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_mergedImage2dView.UseSelectable = true;
			this.rbtn_mergedImage2dView.CheckedChanged += new global::System.EventHandler(this.rbtn_mergedImage2dView_CheckedChanged);
			this.panel131.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel131.Controls.Add(this.lb_arithmeticResult);
			this.panel131.Controls.Add(this.label66);
			this.panel131.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel131.Location = new global::System.Drawing.Point(1, 306);
			this.panel131.Name = "panel131";
			this.panel131.Size = new global::System.Drawing.Size(385, 17);
			this.panel131.TabIndex = 2;
			this.lb_arithmeticResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lb_arithmeticResult.ForeColor = global::System.Drawing.Color.DarkGray;
			this.lb_arithmeticResult.Location = new global::System.Drawing.Point(122, 0);
			this.lb_arithmeticResult.Name = "lb_arithmeticResult";
			this.lb_arithmeticResult.Size = new global::System.Drawing.Size(263, 17);
			this.lb_arithmeticResult.TabIndex = 172;
			this.lb_arithmeticResult.Text = "...";
			this.lb_arithmeticResult.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label66.AutoSize = true;
			this.label66.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.label66.ForeColor = global::System.Drawing.Color.DarkGray;
			this.label66.Location = new global::System.Drawing.Point(0, 0);
			this.label66.Name = "label66";
			this.label66.Size = new global::System.Drawing.Size(122, 17);
			this.label66.TabIndex = 171;
			this.label66.Text = "Arithmetic Result : ";
			this.label66.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.tabControl_menuList.Controls.Add(this.tabPage_fileMenu);
			this.tabControl_menuList.Controls.Add(this.tabPage_spectrographSetup);
			this.tabControl_menuList.Controls.Add(this.tabPage_spectroCcdControl);
			this.tabControl_menuList.Controls.Add(this.tabPage_imageCcdControl);
			this.tabControl_menuList.Controls.Add(this.tabPage_mapping);
			this.tabControl_menuList.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tabControl_menuList.FontSize = global::MetroFramework.MetroTabControlSize.Small;
			this.tabControl_menuList.Location = new global::System.Drawing.Point(0, 0);
			this.tabControl_menuList.Name = "tabControl_menuList";
			this.tabControl_menuList.SelectedIndex = 2;
			this.tabControl_menuList.Size = new global::System.Drawing.Size(1924, 180);
			this.tabControl_menuList.Style = global::MetroFramework.MetroColorStyle.Teal;
			this.tabControl_menuList.TabIndex = 9;
			this.tabControl_menuList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabControl_menuList.UseSelectable = true;
			this.tabPage_fileMenu.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tabPage_fileMenu.Controls.Add(this.tile_loadConfig);
			this.tabPage_fileMenu.Controls.Add(this.panel39);
			this.tabPage_fileMenu.Controls.Add(this.tile_disconnectCCD);
			this.tabPage_fileMenu.Controls.Add(this.panel89);
			this.tabPage_fileMenu.Controls.Add(this.tile_record);
			this.tabPage_fileMenu.Controls.Add(this.btn_setXCalManualRange);
			this.tabPage_fileMenu.Controls.Add(this.ckb_xCalManualRange);
			this.tabPage_fileMenu.Controls.Add(this.cbx_laserList);
			this.tabPage_fileMenu.Controls.Add(this.label22);
			this.tabPage_fileMenu.Controls.Add(this.panel24);
			this.tabPage_fileMenu.Controls.Add(this.panel48);
			this.tabPage_fileMenu.Controls.Add(this.tile_saveConfig);
			this.tabPage_fileMenu.Controls.Add(this.tile_changeConfig);
			this.tabPage_fileMenu.Controls.Add(this.tile_exportData);
			this.tabPage_fileMenu.Controls.Add(this.panel49);
			this.tabPage_fileMenu.Controls.Add(this.panel51);
			this.tabPage_fileMenu.Controls.Add(this.panel15);
			this.tabPage_fileMenu.Controls.Add(this.panel52);
			this.tabPage_fileMenu.Controls.Add(this.panel53);
			this.tabPage_fileMenu.Controls.Add(this.panel55);
			this.tabPage_fileMenu.Controls.Add(this.panel7);
			this.tabPage_fileMenu.Controls.Add(this.tile_fileSave);
			this.tabPage_fileMenu.Controls.Add(this.panel5);
			this.tabPage_fileMenu.Controls.Add(this.tile_fileOpen);
			this.tabPage_fileMenu.HorizontalScrollbarBarColor = true;
			this.tabPage_fileMenu.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_fileMenu.HorizontalScrollbarSize = 1;
			this.tabPage_fileMenu.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_fileMenu.Name = "tabPage_fileMenu";
			this.tabPage_fileMenu.Padding = new global::System.Windows.Forms.Padding(3, 8, 3, 8);
			this.tabPage_fileMenu.Size = new global::System.Drawing.Size(1916, 142);
			this.tabPage_fileMenu.TabIndex = 0;
			this.tabPage_fileMenu.Text = "File";
			this.tabPage_fileMenu.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_fileMenu.UseCustomBackColor = true;
			this.tabPage_fileMenu.VerticalScrollbarBarColor = true;
			this.tabPage_fileMenu.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_fileMenu.VerticalScrollbarSize = 10;
			this.tile_loadConfig.ActiveControl = null;
			this.tile_loadConfig.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_loadConfig.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_loadConfig.Location = new global::System.Drawing.Point(628, 8);
			this.tile_loadConfig.Name = "tile_loadConfig";
			this.tile_loadConfig.Size = new global::System.Drawing.Size(115, 126);
			this.tile_loadConfig.TabIndex = 82;
			this.tile_loadConfig.Text = "Load Config";
			this.tile_loadConfig.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_loadConfig.TileImage = global::RAON_Spec.Properties.Resources.config;
			this.tile_loadConfig.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_loadConfig.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_loadConfig.UseCustomBackColor = true;
			this.tile_loadConfig.UseSelectable = true;
			this.tile_loadConfig.UseTileImage = true;
			this.tile_loadConfig.Click += new global::System.EventHandler(this.tile_loadConfig_Click);
			this.panel39.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel39.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel39.Location = new global::System.Drawing.Point(618, 8);
			this.panel39.Name = "panel39";
			this.panel39.Size = new global::System.Drawing.Size(10, 126);
			this.panel39.TabIndex = 83;
			this.tile_disconnectCCD.ActiveControl = null;
			this.tile_disconnectCCD.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_disconnectCCD.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_disconnectCCD.Location = new global::System.Drawing.Point(503, 8);
			this.tile_disconnectCCD.Name = "tile_disconnectCCD";
			this.tile_disconnectCCD.Size = new global::System.Drawing.Size(115, 126);
			this.tile_disconnectCCD.TabIndex = 84;
			this.tile_disconnectCCD.Text = "Disconnect";
			this.tile_disconnectCCD.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_disconnectCCD.TileImage = global::RAON_Spec.Properties.Resources._switch;
			this.tile_disconnectCCD.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_disconnectCCD.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_disconnectCCD.UseCustomBackColor = true;
			this.tile_disconnectCCD.UseSelectable = true;
			this.tile_disconnectCCD.UseTileImage = true;
			this.tile_disconnectCCD.Click += new global::System.EventHandler(this.tile_disconnectCCD_Click);
			this.panel89.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel89.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel89.Location = new global::System.Drawing.Point(493, 8);
			this.panel89.Name = "panel89";
			this.panel89.Size = new global::System.Drawing.Size(10, 126);
			this.panel89.TabIndex = 76;
			this.tile_record.ActiveControl = null;
			this.tile_record.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_record.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_record.Location = new global::System.Drawing.Point(378, 8);
			this.tile_record.Name = "tile_record";
			this.tile_record.Size = new global::System.Drawing.Size(115, 126);
			this.tile_record.TabIndex = 75;
			this.tile_record.Text = "Record";
			this.tile_record.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_record.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_record.TileImage");
			this.tile_record.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_record.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_record.UseCustomBackColor = true;
			this.tile_record.UseSelectable = true;
			this.tile_record.UseTileImage = true;
			this.tile_record.Click += new global::System.EventHandler(this.tile_record_Click);
			this.btn_setXCalManualRange.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_setXCalManualRange.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_setXCalManualRange.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_setXCalManualRange.ForeColor = global::System.Drawing.Color.White;
			this.btn_setXCalManualRange.Location = new global::System.Drawing.Point(1276, 98);
			this.btn_setXCalManualRange.Name = "btn_setXCalManualRange";
			this.btn_setXCalManualRange.Size = new global::System.Drawing.Size(62, 25);
			this.btn_setXCalManualRange.TabIndex = 152;
			this.btn_setXCalManualRange.Text = "Set";
			this.btn_setXCalManualRange.UseVisualStyleBackColor = true;
			this.btn_setXCalManualRange.Visible = false;
			this.btn_setXCalManualRange.Click += new global::System.EventHandler(this.btn_setXCalManualRange_Click);
			this.ckb_xCalManualRange.AutoSize = true;
			this.ckb_xCalManualRange.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_xCalManualRange.ForeColor = global::System.Drawing.Color.White;
			this.ckb_xCalManualRange.Location = new global::System.Drawing.Point(1207, 105);
			this.ckb_xCalManualRange.Name = "ckb_xCalManualRange";
			this.ckb_xCalManualRange.Size = new global::System.Drawing.Size(63, 15);
			this.ckb_xCalManualRange.TabIndex = 151;
			this.ckb_xCalManualRange.Text = "Manual";
			this.ckb_xCalManualRange.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_xCalManualRange.UseSelectable = true;
			this.ckb_xCalManualRange.Visible = false;
			this.ckb_xCalManualRange.CheckedChanged += new global::System.EventHandler(this.ckb_xCalManualRange_CheckedChanged);
			this.cbx_laserList.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_laserList.ForeColor = global::System.Drawing.Color.White;
			this.cbx_laserList.FormattingEnabled = true;
			this.cbx_laserList.ItemHeight = 19;
			this.cbx_laserList.Items.AddRange(new object[]
			{
				"nm",
				"cm-1"
			});
			this.cbx_laserList.Location = new global::System.Drawing.Point(1374, 95);
			this.cbx_laserList.Name = "cbx_laserList";
			this.cbx_laserList.Size = new global::System.Drawing.Size(34, 25);
			this.cbx_laserList.TabIndex = 70;
			this.cbx_laserList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_laserList.UseCustomForeColor = true;
			this.cbx_laserList.UseSelectable = true;
			this.cbx_laserList.Visible = false;
			this.cbx_laserList.SelectedIndexChanged += new global::System.EventHandler(this.cbx_laserList_SelectedIndexChanged);
			this.label22.AutoSize = true;
			this.label22.ForeColor = global::System.Drawing.Color.White;
			this.label22.Location = new global::System.Drawing.Point(1371, 75);
			this.label22.Name = "label22";
			this.label22.Size = new global::System.Drawing.Size(39, 17);
			this.label22.TabIndex = 72;
			this.label22.Text = "Laser";
			this.label22.Visible = false;
			this.panel24.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel24.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel24.Location = new global::System.Drawing.Point(368, 8);
			this.panel24.Name = "panel24";
			this.panel24.Size = new global::System.Drawing.Size(10, 126);
			this.panel24.TabIndex = 68;
			this.panel48.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel48.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel48.Location = new global::System.Drawing.Point(1431, 8);
			this.panel48.Name = "panel48";
			this.panel48.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel48.Size = new global::System.Drawing.Size(10, 126);
			this.panel48.TabIndex = 62;
			this.tile_saveConfig.ActiveControl = null;
			this.tile_saveConfig.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_saveConfig.Location = new global::System.Drawing.Point(951, 5);
			this.tile_saveConfig.Name = "tile_saveConfig";
			this.tile_saveConfig.Size = new global::System.Drawing.Size(115, 126);
			this.tile_saveConfig.TabIndex = 79;
			this.tile_saveConfig.Text = "Save Config";
			this.tile_saveConfig.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_saveConfig.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_saveConfig.TileImage");
			this.tile_saveConfig.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_saveConfig.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_saveConfig.UseCustomBackColor = true;
			this.tile_saveConfig.UseSelectable = true;
			this.tile_saveConfig.UseTileImage = true;
			this.tile_saveConfig.Visible = false;
			this.tile_changeConfig.ActiveControl = null;
			this.tile_changeConfig.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_changeConfig.Location = new global::System.Drawing.Point(830, 7);
			this.tile_changeConfig.Name = "tile_changeConfig";
			this.tile_changeConfig.Size = new global::System.Drawing.Size(115, 126);
			this.tile_changeConfig.TabIndex = 77;
			this.tile_changeConfig.Text = "Change Config";
			this.tile_changeConfig.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_changeConfig.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_changeConfig.TileImage");
			this.tile_changeConfig.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_changeConfig.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_changeConfig.UseCustomBackColor = true;
			this.tile_changeConfig.UseSelectable = true;
			this.tile_changeConfig.UseTileImage = true;
			this.tile_changeConfig.Visible = false;
			this.tile_changeConfig.Click += new global::System.EventHandler(this.tile_changeConfig_Click);
			this.tile_exportData.ActiveControl = null;
			this.tile_exportData.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_exportData.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_exportData.Location = new global::System.Drawing.Point(253, 8);
			this.tile_exportData.Name = "tile_exportData";
			this.tile_exportData.Size = new global::System.Drawing.Size(115, 126);
			this.tile_exportData.TabIndex = 65;
			this.tile_exportData.Text = "Export";
			this.tile_exportData.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_exportData.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_exportData.TileImage");
			this.tile_exportData.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_exportData.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_exportData.UseCustomBackColor = true;
			this.tile_exportData.UseSelectable = true;
			this.tile_exportData.UseTileImage = true;
			this.tile_exportData.Click += new global::System.EventHandler(this.tile_exportData_Click);
			this.panel49.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel49.Controls.Add(this.panel50);
			this.panel49.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel49.Location = new global::System.Drawing.Point(1441, 8);
			this.panel49.Name = "panel49";
			this.panel49.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel49.Size = new global::System.Drawing.Size(1, 126);
			this.panel49.TabIndex = 61;
			this.panel50.BackColor = global::System.Drawing.Color.DimGray;
			this.panel50.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel50.Location = new global::System.Drawing.Point(0, 5);
			this.panel50.Name = "panel50";
			this.panel50.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel50.Size = new global::System.Drawing.Size(1, 116);
			this.panel50.TabIndex = 3;
			this.panel51.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel51.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel51.Location = new global::System.Drawing.Point(1442, 8);
			this.panel51.Name = "panel51";
			this.panel51.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel51.Size = new global::System.Drawing.Size(10, 126);
			this.panel51.TabIndex = 60;
			this.panel15.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel15.Controls.Add(this.ckb_saveAsRawData);
			this.panel15.Controls.Add(this.tbx_snapshotPrefix);
			this.panel15.Controls.Add(this.ckb_exportWithHeaderData);
			this.panel15.Controls.Add(this.panel46);
			this.panel15.Controls.Add(this.label21);
			this.panel15.Controls.Add(this.label23);
			this.panel15.Controls.Add(this.ckb_saveUserComment);
			this.panel15.Controls.Add(this.tbx_userComment);
			this.panel15.Controls.Add(this.panel10);
			this.panel15.Controls.Add(this.label3);
			this.panel15.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel15.Location = new global::System.Drawing.Point(1452, 8);
			this.panel15.Name = "panel15";
			this.panel15.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel15.Size = new global::System.Drawing.Size(440, 126);
			this.panel15.TabIndex = 59;
			this.ckb_saveAsRawData.AutoSize = true;
			this.ckb_saveAsRawData.ForeColor = global::System.Drawing.Color.White;
			this.ckb_saveAsRawData.Location = new global::System.Drawing.Point(259, 108);
			this.ckb_saveAsRawData.Name = "ckb_saveAsRawData";
			this.ckb_saveAsRawData.Size = new global::System.Drawing.Size(106, 15);
			this.ckb_saveAsRawData.TabIndex = 108;
			this.ckb_saveAsRawData.Text = "Save as rawdata";
			this.ckb_saveAsRawData.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_saveAsRawData.UseCustomForeColor = true;
			this.ckb_saveAsRawData.UseSelectable = true;
			this.tbx_snapshotPrefix.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_snapshotPrefix.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_snapshotPrefix.ForeColor = global::System.Drawing.Color.White;
			this.tbx_snapshotPrefix.Location = new global::System.Drawing.Point(259, 62);
			this.tbx_snapshotPrefix.Name = "tbx_snapshotPrefix";
			this.tbx_snapshotPrefix.Size = new global::System.Drawing.Size(175, 25);
			this.tbx_snapshotPrefix.TabIndex = 107;
			this.ckb_exportWithHeaderData.AutoSize = true;
			this.ckb_exportWithHeaderData.ForeColor = global::System.Drawing.Color.White;
			this.ckb_exportWithHeaderData.Location = new global::System.Drawing.Point(259, 90);
			this.ckb_exportWithHeaderData.Name = "ckb_exportWithHeaderData";
			this.ckb_exportWithHeaderData.Size = new global::System.Drawing.Size(148, 15);
			this.ckb_exportWithHeaderData.TabIndex = 106;
			this.ckb_exportWithHeaderData.Text = "Export with header data";
			this.ckb_exportWithHeaderData.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_exportWithHeaderData.UseCustomForeColor = true;
			this.ckb_exportWithHeaderData.UseSelectable = true;
			this.panel46.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel46.Controls.Add(this.panel47);
			this.panel46.Location = new global::System.Drawing.Point(242, 37);
			this.panel46.Name = "panel46";
			this.panel46.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel46.Size = new global::System.Drawing.Size(11, 86);
			this.panel46.TabIndex = 105;
			this.panel47.BackColor = global::System.Drawing.Color.DimGray;
			this.panel47.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel47.Location = new global::System.Drawing.Point(5, 0);
			this.panel47.Name = "panel47";
			this.panel47.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel47.Size = new global::System.Drawing.Size(1, 86);
			this.panel47.TabIndex = 3;
			this.label21.AutoSize = true;
			this.label21.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label21.ForeColor = global::System.Drawing.Color.White;
			this.label21.Location = new global::System.Drawing.Point(259, 39);
			this.label21.Name = "label21";
			this.label21.Size = new global::System.Drawing.Size(101, 17);
			this.label21.TabIndex = 104;
			this.label21.Text = "Snapshot Prefix";
			this.label21.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label23.AutoSize = true;
			this.label23.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label23.ForeColor = global::System.Drawing.Color.White;
			this.label23.Location = new global::System.Drawing.Point(3, 39);
			this.label23.Name = "label23";
			this.label23.Size = new global::System.Drawing.Size(97, 17);
			this.label23.TabIndex = 103;
			this.label23.Text = "User Comment";
			this.ckb_saveUserComment.AutoSize = true;
			this.ckb_saveUserComment.ForeColor = global::System.Drawing.Color.White;
			this.ckb_saveUserComment.Location = new global::System.Drawing.Point(106, 40);
			this.ckb_saveUserComment.Name = "ckb_saveUserComment";
			this.ckb_saveUserComment.Size = new global::System.Drawing.Size(130, 15);
			this.ckb_saveUserComment.TabIndex = 102;
			this.ckb_saveUserComment.Text = "Save User Comment";
			this.ckb_saveUserComment.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_saveUserComment.UseCustomForeColor = true;
			this.ckb_saveUserComment.UseSelectable = true;
			this.tbx_userComment.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_userComment.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_userComment.ForeColor = global::System.Drawing.Color.White;
			this.tbx_userComment.Location = new global::System.Drawing.Point(6, 62);
			this.tbx_userComment.Multiline = true;
			this.tbx_userComment.Name = "tbx_userComment";
			this.tbx_userComment.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.tbx_userComment.Size = new global::System.Drawing.Size(230, 61);
			this.tbx_userComment.TabIndex = 50;
			this.panel10.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel10.Controls.Add(this.panel11);
			this.panel10.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel10.Location = new global::System.Drawing.Point(0, 30);
			this.panel10.Name = "panel10";
			this.panel10.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel10.Size = new global::System.Drawing.Size(440, 1);
			this.panel10.TabIndex = 31;
			this.panel11.BackColor = global::System.Drawing.Color.DimGray;
			this.panel11.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel11.Location = new global::System.Drawing.Point(5, 0);
			this.panel11.Name = "panel11";
			this.panel11.Size = new global::System.Drawing.Size(430, 1);
			this.panel11.TabIndex = 3;
			this.label3.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label3.ForeColor = global::System.Drawing.Color.White;
			this.label3.Location = new global::System.Drawing.Point(0, 5);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(440, 25);
			this.label3.TabIndex = 30;
			this.label3.Text = " File Setting";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel52.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel52.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel52.Location = new global::System.Drawing.Point(1892, 8);
			this.panel52.Name = "panel52";
			this.panel52.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel52.Size = new global::System.Drawing.Size(10, 126);
			this.panel52.TabIndex = 58;
			this.panel53.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel53.Controls.Add(this.panel54);
			this.panel53.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel53.Location = new global::System.Drawing.Point(1902, 8);
			this.panel53.Name = "panel53";
			this.panel53.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel53.Size = new global::System.Drawing.Size(1, 126);
			this.panel53.TabIndex = 57;
			this.panel54.BackColor = global::System.Drawing.Color.DimGray;
			this.panel54.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel54.Location = new global::System.Drawing.Point(0, 5);
			this.panel54.Name = "panel54";
			this.panel54.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel54.Size = new global::System.Drawing.Size(1, 116);
			this.panel54.TabIndex = 3;
			this.panel55.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel55.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.panel55.Location = new global::System.Drawing.Point(1903, 8);
			this.panel55.Name = "panel55";
			this.panel55.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel55.Size = new global::System.Drawing.Size(10, 126);
			this.panel55.TabIndex = 56;
			this.panel7.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel7.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel7.Location = new global::System.Drawing.Point(243, 8);
			this.panel7.Name = "panel7";
			this.panel7.Size = new global::System.Drawing.Size(10, 126);
			this.panel7.TabIndex = 34;
			this.tile_fileSave.ActiveControl = null;
			this.tile_fileSave.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_fileSave.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_fileSave.Location = new global::System.Drawing.Point(128, 8);
			this.tile_fileSave.Name = "tile_fileSave";
			this.tile_fileSave.Size = new global::System.Drawing.Size(115, 126);
			this.tile_fileSave.TabIndex = 64;
			this.tile_fileSave.Text = "Save";
			this.tile_fileSave.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_fileSave.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_fileSave.TileImage");
			this.tile_fileSave.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_fileSave.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_fileSave.UseCustomBackColor = true;
			this.tile_fileSave.UseSelectable = true;
			this.tile_fileSave.UseTileImage = true;
			this.tile_fileSave.Click += new global::System.EventHandler(this.tile_fileSave_Click);
			this.panel5.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel5.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel5.Location = new global::System.Drawing.Point(118, 8);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(10, 126);
			this.panel5.TabIndex = 63;
			this.tile_fileOpen.ActiveControl = null;
			this.tile_fileOpen.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_fileOpen.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tile_fileOpen.Location = new global::System.Drawing.Point(3, 8);
			this.tile_fileOpen.Name = "tile_fileOpen";
			this.tile_fileOpen.Size = new global::System.Drawing.Size(115, 126);
			this.tile_fileOpen.Style = global::MetroFramework.MetroColorStyle.Blue;
			this.tile_fileOpen.TabIndex = 30;
			this.tile_fileOpen.Text = "Open";
			this.tile_fileOpen.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.tile_fileOpen.TileImage = (global::System.Drawing.Image)resources.GetObject("tile_fileOpen.TileImage");
			this.tile_fileOpen.TileImageAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.tile_fileOpen.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_fileOpen.UseCustomBackColor = true;
			this.tile_fileOpen.UseSelectable = true;
			this.tile_fileOpen.UseTileImage = true;
			this.tile_fileOpen.Click += new global::System.EventHandler(this.tile_fileOpen_Click);
			this.tabPage_spectrographSetup.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tabPage_spectrographSetup.Controls.Add(this.panel30);
			this.tabPage_spectrographSetup.Controls.Add(this.panel34);
			this.tabPage_spectrographSetup.Controls.Add(this.panel36);
			this.tabPage_spectrographSetup.Controls.Add(this.pn_scanning);
			this.tabPage_spectrographSetup.Controls.Add(this.panel78);
			this.tabPage_spectrographSetup.Controls.Add(this.panel79);
			this.tabPage_spectrographSetup.Controls.Add(this.panel81);
			this.tabPage_spectrographSetup.Controls.Add(this.pn_xCalibration);
			this.tabPage_spectrographSetup.Controls.Add(this.panel62);
			this.tabPage_spectrographSetup.Controls.Add(this.panel60);
			this.tabPage_spectrographSetup.Controls.Add(this.panel59);
			this.tabPage_spectrographSetup.Controls.Add(this.pn_manualCalibration);
			this.tabPage_spectrographSetup.HorizontalScrollbarBarColor = true;
			this.tabPage_spectrographSetup.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_spectrographSetup.HorizontalScrollbarSize = 1;
			this.tabPage_spectrographSetup.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_spectrographSetup.Name = "tabPage_spectrographSetup";
			this.tabPage_spectrographSetup.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage_spectrographSetup.Size = new global::System.Drawing.Size(1916, 142);
			this.tabPage_spectrographSetup.TabIndex = 7;
			this.tabPage_spectrographSetup.Text = "Spectrograph Setup / Tools       ";
			this.tabPage_spectrographSetup.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_spectrographSetup.UseCustomBackColor = true;
			this.tabPage_spectrographSetup.VerticalScrollbarBarColor = true;
			this.tabPage_spectrographSetup.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_spectrographSetup.VerticalScrollbarSize = 10;
			this.panel30.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel30.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel30.Location = new global::System.Drawing.Point(1846, 3);
			this.panel30.Name = "panel30";
			this.panel30.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel30.Size = new global::System.Drawing.Size(5, 136);
			this.panel30.TabIndex = 48;
			this.panel34.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel34.Controls.Add(this.panel35);
			this.panel34.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel34.Location = new global::System.Drawing.Point(1845, 3);
			this.panel34.Name = "panel34";
			this.panel34.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel34.Size = new global::System.Drawing.Size(1, 136);
			this.panel34.TabIndex = 47;
			this.panel35.BackColor = global::System.Drawing.Color.DimGray;
			this.panel35.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel35.Location = new global::System.Drawing.Point(0, 5);
			this.panel35.Name = "panel35";
			this.panel35.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel35.Size = new global::System.Drawing.Size(1, 126);
			this.panel35.TabIndex = 3;
			this.panel36.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel36.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel36.Location = new global::System.Drawing.Point(1840, 3);
			this.panel36.Name = "panel36";
			this.panel36.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel36.Size = new global::System.Drawing.Size(5, 136);
			this.panel36.TabIndex = 46;
			this.pn_scanning.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_scanning.Controls.Add(this.tbx_scanningStep);
			this.pn_scanning.Controls.Add(this.label10);
			this.pn_scanning.Controls.Add(this.btn_startScanning);
			this.pn_scanning.Controls.Add(this.label17);
			this.pn_scanning.Controls.Add(this.tbx_scanningCount);
			this.pn_scanning.Controls.Add(this.label13);
			this.pn_scanning.Controls.Add(this.tbx_scanningZStep);
			this.pn_scanning.Controls.Add(this.tbx_scanningStart);
			this.pn_scanning.Controls.Add(this.label11);
			this.pn_scanning.Controls.Add(this.label12);
			this.pn_scanning.Controls.Add(this.tbx_scanningEnd);
			this.pn_scanning.Controls.Add(this.rbtn_multiPointsScanning);
			this.pn_scanning.Controls.Add(this.rbtn_zScanning);
			this.pn_scanning.Controls.Add(this.rbtn_hrsScanning);
			this.pn_scanning.Controls.Add(this.rbtn_spectrumScanning);
			this.pn_scanning.Controls.Add(this.panel31);
			this.pn_scanning.Controls.Add(this.label6);
			this.pn_scanning.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_scanning.Location = new global::System.Drawing.Point(1362, 3);
			this.pn_scanning.Name = "pn_scanning";
			this.pn_scanning.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_scanning.Size = new global::System.Drawing.Size(478, 136);
			this.pn_scanning.TabIndex = 45;
			this.tbx_scanningStep.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_scanningStep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_scanningStep.ForeColor = global::System.Drawing.Color.White;
			this.tbx_scanningStep.Location = new global::System.Drawing.Point(48, 107);
			this.tbx_scanningStep.Name = "tbx_scanningStep";
			this.tbx_scanningStep.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_scanningStep.TabIndex = 87;
			this.tbx_scanningStep.Text = "1";
			this.tbx_scanningStep.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label10.AutoSize = true;
			this.label10.ForeColor = global::System.Drawing.Color.White;
			this.label10.Location = new global::System.Drawing.Point(6, 111);
			this.label10.Name = "label10";
			this.label10.Size = new global::System.Drawing.Size(34, 17);
			this.label10.TabIndex = 88;
			this.label10.Text = "Step";
			this.btn_startScanning.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_startScanning.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_startScanning.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_startScanning.ForeColor = global::System.Drawing.Color.White;
			this.btn_startScanning.Location = new global::System.Drawing.Point(357, 107);
			this.btn_startScanning.Name = "btn_startScanning";
			this.btn_startScanning.Size = new global::System.Drawing.Size(110, 25);
			this.btn_startScanning.TabIndex = 86;
			this.btn_startScanning.Text = "Start";
			this.btn_startScanning.UseVisualStyleBackColor = true;
			this.btn_startScanning.Click += new global::System.EventHandler(this.btn_startScanning_Click);
			this.label17.AutoSize = true;
			this.label17.ForeColor = global::System.Drawing.Color.White;
			this.label17.Location = new global::System.Drawing.Point(354, 75);
			this.label17.Name = "label17";
			this.label17.Size = new global::System.Drawing.Size(44, 17);
			this.label17.TabIndex = 85;
			this.label17.Text = "Count";
			this.tbx_scanningCount.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_scanningCount.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_scanningCount.ForeColor = global::System.Drawing.Color.White;
			this.tbx_scanningCount.Location = new global::System.Drawing.Point(405, 71);
			this.tbx_scanningCount.Name = "tbx_scanningCount";
			this.tbx_scanningCount.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_scanningCount.TabIndex = 84;
			this.tbx_scanningCount.Text = "1";
			this.tbx_scanningCount.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label13.AutoSize = true;
			this.label13.ForeColor = global::System.Drawing.Color.White;
			this.label13.Location = new global::System.Drawing.Point(220, 75);
			this.label13.Name = "label13";
			this.label13.Size = new global::System.Drawing.Size(60, 17);
			this.label13.TabIndex = 83;
			this.label13.Text = "Step (㎛)";
			this.tbx_scanningZStep.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_scanningZStep.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_scanningZStep.ForeColor = global::System.Drawing.Color.White;
			this.tbx_scanningZStep.Location = new global::System.Drawing.Point(287, 71);
			this.tbx_scanningZStep.Name = "tbx_scanningZStep";
			this.tbx_scanningZStep.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_scanningZStep.TabIndex = 82;
			this.tbx_scanningZStep.Text = "1";
			this.tbx_scanningZStep.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_scanningStart.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_scanningStart.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_scanningStart.ForeColor = global::System.Drawing.Color.White;
			this.tbx_scanningStart.Location = new global::System.Drawing.Point(48, 71);
			this.tbx_scanningStart.Name = "tbx_scanningStart";
			this.tbx_scanningStart.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_scanningStart.TabIndex = 78;
			this.tbx_scanningStart.Text = "1";
			this.tbx_scanningStart.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label11.AutoSize = true;
			this.label11.ForeColor = global::System.Drawing.Color.White;
			this.label11.Location = new global::System.Drawing.Point(115, 75);
			this.label11.Name = "label11";
			this.label11.Size = new global::System.Drawing.Size(31, 17);
			this.label11.TabIndex = 81;
			this.label11.Text = "End";
			this.label12.AutoSize = true;
			this.label12.ForeColor = global::System.Drawing.Color.White;
			this.label12.Location = new global::System.Drawing.Point(6, 75);
			this.label12.Name = "label12";
			this.label12.Size = new global::System.Drawing.Size(35, 17);
			this.label12.TabIndex = 79;
			this.label12.Text = "Start";
			this.tbx_scanningEnd.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_scanningEnd.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_scanningEnd.ForeColor = global::System.Drawing.Color.White;
			this.tbx_scanningEnd.Location = new global::System.Drawing.Point(153, 71);
			this.tbx_scanningEnd.Name = "tbx_scanningEnd";
			this.tbx_scanningEnd.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_scanningEnd.TabIndex = 80;
			this.tbx_scanningEnd.Text = "1";
			this.tbx_scanningEnd.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.rbtn_multiPointsScanning.AutoSize = true;
			this.rbtn_multiPointsScanning.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_multiPointsScanning.Location = new global::System.Drawing.Point(332, 39);
			this.rbtn_multiPointsScanning.Name = "rbtn_multiPointsScanning";
			this.rbtn_multiPointsScanning.Size = new global::System.Drawing.Size(139, 15);
			this.rbtn_multiPointsScanning.TabIndex = 71;
			this.rbtn_multiPointsScanning.Text = "Multi Points Scanning";
			this.rbtn_multiPointsScanning.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_multiPointsScanning.UseCustomForeColor = true;
			this.rbtn_multiPointsScanning.UseSelectable = true;
			this.rbtn_multiPointsScanning.CheckedChanged += new global::System.EventHandler(this.rbtn_multiPointsScanning_CheckedChanged);
			this.rbtn_zScanning.AutoSize = true;
			this.rbtn_zScanning.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_zScanning.Location = new global::System.Drawing.Point(244, 39);
			this.rbtn_zScanning.Name = "rbtn_zScanning";
			this.rbtn_zScanning.Size = new global::System.Drawing.Size(82, 15);
			this.rbtn_zScanning.TabIndex = 70;
			this.rbtn_zScanning.Text = "Z Scanning";
			this.rbtn_zScanning.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_zScanning.UseCustomForeColor = true;
			this.rbtn_zScanning.UseSelectable = true;
			this.rbtn_zScanning.CheckedChanged += new global::System.EventHandler(this.rbtn_zScanning_CheckedChanged);
			this.rbtn_hrsScanning.AutoSize = true;
			this.rbtn_hrsScanning.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_hrsScanning.Location = new global::System.Drawing.Point(141, 39);
			this.rbtn_hrsScanning.Name = "rbtn_hrsScanning";
			this.rbtn_hrsScanning.Size = new global::System.Drawing.Size(97, 15);
			this.rbtn_hrsScanning.TabIndex = 69;
			this.rbtn_hrsScanning.Text = "HRS Scanning";
			this.rbtn_hrsScanning.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_hrsScanning.UseCustomForeColor = true;
			this.rbtn_hrsScanning.UseSelectable = true;
			this.rbtn_hrsScanning.CheckedChanged += new global::System.EventHandler(this.rbtn_hrsScanning_CheckedChanged);
			this.rbtn_spectrumScanning.AutoSize = true;
			this.rbtn_spectrumScanning.Checked = true;
			this.rbtn_spectrumScanning.ForeColor = global::System.Drawing.Color.White;
			this.rbtn_spectrumScanning.Location = new global::System.Drawing.Point(9, 39);
			this.rbtn_spectrumScanning.Name = "rbtn_spectrumScanning";
			this.rbtn_spectrumScanning.Size = new global::System.Drawing.Size(126, 15);
			this.rbtn_spectrumScanning.TabIndex = 43;
			this.rbtn_spectrumScanning.TabStop = true;
			this.rbtn_spectrumScanning.Text = "Spectrum Scanning";
			this.rbtn_spectrumScanning.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_spectrumScanning.UseCustomForeColor = true;
			this.rbtn_spectrumScanning.UseSelectable = true;
			this.rbtn_spectrumScanning.CheckedChanged += new global::System.EventHandler(this.rbtn_spectrumScanning_CheckedChanged);
			this.panel31.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel31.Controls.Add(this.panel32);
			this.panel31.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel31.Location = new global::System.Drawing.Point(0, 30);
			this.panel31.Name = "panel31";
			this.panel31.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel31.Size = new global::System.Drawing.Size(478, 1);
			this.panel31.TabIndex = 31;
			this.panel32.BackColor = global::System.Drawing.Color.DimGray;
			this.panel32.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel32.Location = new global::System.Drawing.Point(5, 0);
			this.panel32.Name = "panel32";
			this.panel32.Size = new global::System.Drawing.Size(468, 1);
			this.panel32.TabIndex = 3;
			this.label6.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label6.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label6.ForeColor = global::System.Drawing.Color.White;
			this.label6.Location = new global::System.Drawing.Point(0, 5);
			this.label6.Name = "label6";
			this.label6.Size = new global::System.Drawing.Size(478, 25);
			this.label6.TabIndex = 30;
			this.label6.Text = " Scanning";
			this.label6.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel78.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel78.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel78.Location = new global::System.Drawing.Point(1357, 3);
			this.panel78.Name = "panel78";
			this.panel78.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel78.Size = new global::System.Drawing.Size(5, 136);
			this.panel78.TabIndex = 44;
			this.panel79.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel79.Controls.Add(this.panel80);
			this.panel79.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel79.Location = new global::System.Drawing.Point(1356, 3);
			this.panel79.Name = "panel79";
			this.panel79.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel79.Size = new global::System.Drawing.Size(1, 136);
			this.panel79.TabIndex = 43;
			this.panel80.BackColor = global::System.Drawing.Color.DimGray;
			this.panel80.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel80.Location = new global::System.Drawing.Point(0, 5);
			this.panel80.Name = "panel80";
			this.panel80.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel80.Size = new global::System.Drawing.Size(1, 126);
			this.panel80.TabIndex = 3;
			this.panel81.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel81.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel81.Location = new global::System.Drawing.Point(1351, 3);
			this.panel81.Name = "panel81";
			this.panel81.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel81.Size = new global::System.Drawing.Size(5, 136);
			this.panel81.TabIndex = 42;
			this.pn_xCalibration.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_xCalibration.Controls.Add(this.lb_lamp);
			this.pn_xCalibration.Controls.Add(this.toggle_ledOn);
			this.pn_xCalibration.Controls.Add(this.label18);
			this.pn_xCalibration.Controls.Add(this.label19);
			this.pn_xCalibration.Controls.Add(this.tbx_siFirstOrder);
			this.pn_xCalibration.Controls.Add(this.tbx_laserRayleigh);
			this.pn_xCalibration.Controls.Add(this.label20);
			this.pn_xCalibration.Controls.Add(this.btn_reCalibration);
			this.pn_xCalibration.Controls.Add(this.btn_reAlignment);
			this.pn_xCalibration.Controls.Add(this.btn_xCalibrationReset);
			this.pn_xCalibration.Controls.Add(this.btn_saveLaserRayleigh);
			this.pn_xCalibration.Controls.Add(this.tbx_xCalibrationOffset);
			this.pn_xCalibration.Controls.Add(this.btn_xCalibrate);
			this.pn_xCalibration.Controls.Add(this.panel83);
			this.pn_xCalibration.Controls.Add(this.lb_xCalRangeMax);
			this.pn_xCalibration.Controls.Add(this.label90);
			this.pn_xCalibration.Controls.Add(this.lb_xCalRangeMin);
			this.pn_xCalibration.Controls.Add(this.hScrollBar_xCalRange);
			this.pn_xCalibration.Controls.Add(this.cbx_currentGrating);
			this.pn_xCalibration.Controls.Add(this.panel64);
			this.pn_xCalibration.Controls.Add(this.label25);
			this.pn_xCalibration.Controls.Add(this.label86);
			this.pn_xCalibration.Controls.Add(this.label89);
			this.pn_xCalibration.Controls.Add(this.label88);
			this.pn_xCalibration.Controls.Add(this.cbx_xCalibrationUnit);
			this.pn_xCalibration.Controls.Add(this.tbx_xCalibrationCenter);
			this.pn_xCalibration.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_xCalibration.Location = new global::System.Drawing.Point(453, 3);
			this.pn_xCalibration.Name = "pn_xCalibration";
			this.pn_xCalibration.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_xCalibration.Size = new global::System.Drawing.Size(898, 136);
			this.pn_xCalibration.TabIndex = 37;
			this.lb_lamp.AutoSize = true;
			this.lb_lamp.ForeColor = global::System.Drawing.Color.White;
			this.lb_lamp.Location = new global::System.Drawing.Point(781, 75);
			this.lb_lamp.Name = "lb_lamp";
			this.lb_lamp.Size = new global::System.Drawing.Size(40, 17);
			this.lb_lamp.TabIndex = 99;
			this.lb_lamp.Text = "Lamp";
			this.lb_lamp.Visible = false;
			this.toggle_ledOn.DisplayStatus = false;
			this.toggle_ledOn.Location = new global::System.Drawing.Point(832, 71);
			this.toggle_ledOn.Name = "toggle_ledOn";
			this.toggle_ledOn.Size = new global::System.Drawing.Size(60, 25);
			this.toggle_ledOn.Style = global::MetroFramework.MetroColorStyle.Green;
			this.toggle_ledOn.TabIndex = 98;
			this.toggle_ledOn.Text = "Off";
			this.toggle_ledOn.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.toggle_ledOn.UseSelectable = true;
			this.toggle_ledOn.Visible = false;
			this.toggle_ledOn.CheckedChanged += new global::System.EventHandler(this.toggle_ledOn_CheckedChanged);
			this.label18.AutoSize = true;
			this.label18.ForeColor = global::System.Drawing.Color.White;
			this.label18.Location = new global::System.Drawing.Point(519, 74);
			this.label18.Name = "label18";
			this.label18.Size = new global::System.Drawing.Size(66, 17);
			this.label18.TabIndex = 88;
			this.label18.Text = "Si 1st (㎚)";
			this.label19.AutoSize = true;
			this.label19.ForeColor = global::System.Drawing.Color.White;
			this.label19.Location = new global::System.Drawing.Point(519, 41);
			this.label19.Name = "label19";
			this.label19.Size = new global::System.Drawing.Size(125, 17);
			this.label19.TabIndex = 90;
			this.label19.Text = "Rayleigh Correction";
			this.tbx_siFirstOrder.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_siFirstOrder.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_siFirstOrder.ForeColor = global::System.Drawing.Color.White;
			this.tbx_siFirstOrder.Location = new global::System.Drawing.Point(591, 70);
			this.tbx_siFirstOrder.Name = "tbx_siFirstOrder";
			this.tbx_siFirstOrder.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_siFirstOrder.TabIndex = 89;
			this.tbx_siFirstOrder.Text = "1";
			this.tbx_siFirstOrder.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_siFirstOrder.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_siFirstOrder_KeyDown);
			this.tbx_laserRayleigh.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_laserRayleigh.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_laserRayleigh.ForeColor = global::System.Drawing.Color.White;
			this.tbx_laserRayleigh.Location = new global::System.Drawing.Point(591, 102);
			this.tbx_laserRayleigh.Name = "tbx_laserRayleigh";
			this.tbx_laserRayleigh.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_laserRayleigh.TabIndex = 71;
			this.tbx_laserRayleigh.Text = "1";
			this.tbx_laserRayleigh.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.label20.AutoSize = true;
			this.label20.ForeColor = global::System.Drawing.Color.White;
			this.label20.Location = new global::System.Drawing.Point(519, 105);
			this.label20.Name = "label20";
			this.label20.Size = new global::System.Drawing.Size(58, 17);
			this.label20.TabIndex = 67;
			this.label20.Text = "Rayleigh";
			this.btn_reCalibration.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_reCalibration.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_reCalibration.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_reCalibration.ForeColor = global::System.Drawing.Color.White;
			this.btn_reCalibration.Location = new global::System.Drawing.Point(418, 102);
			this.btn_reCalibration.Name = "btn_reCalibration";
			this.btn_reCalibration.Size = new global::System.Drawing.Size(80, 26);
			this.btn_reCalibration.TabIndex = 87;
			this.btn_reCalibration.Text = "Optimize";
			this.btn_reCalibration.UseVisualStyleBackColor = true;
			this.btn_reCalibration.Click += new global::System.EventHandler(this.btn_reCalibration_Click);
			this.btn_reAlignment.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_reAlignment.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_reAlignment.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_reAlignment.ForeColor = global::System.Drawing.Color.OrangeRed;
			this.btn_reAlignment.Location = new global::System.Drawing.Point(784, 102);
			this.btn_reAlignment.Name = "btn_reAlignment";
			this.btn_reAlignment.Size = new global::System.Drawing.Size(108, 26);
			this.btn_reAlignment.TabIndex = 77;
			this.btn_reAlignment.Text = "Re-Alignment";
			this.btn_reAlignment.UseVisualStyleBackColor = true;
			this.btn_reAlignment.Visible = false;
			this.btn_reAlignment.Click += new global::System.EventHandler(this.btn_reAlignment_Click);
			this.btn_xCalibrationReset.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_xCalibrationReset.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_xCalibrationReset.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_xCalibrationReset.ForeColor = global::System.Drawing.Color.White;
			this.btn_xCalibrationReset.Location = new global::System.Drawing.Point(323, 71);
			this.btn_xCalibrationReset.Name = "btn_xCalibrationReset";
			this.btn_xCalibrationReset.Size = new global::System.Drawing.Size(80, 25);
			this.btn_xCalibrationReset.TabIndex = 69;
			this.btn_xCalibrationReset.Text = "Reset";
			this.btn_xCalibrationReset.UseVisualStyleBackColor = true;
			this.btn_xCalibrationReset.Click += new global::System.EventHandler(this.btn_xCalibrationReset_Click);
			this.btn_saveLaserRayleigh.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_saveLaserRayleigh.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_saveLaserRayleigh.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_saveLaserRayleigh.ForeColor = global::System.Drawing.Color.White;
			this.btn_saveLaserRayleigh.Location = new global::System.Drawing.Point(650, 36);
			this.btn_saveLaserRayleigh.Name = "btn_saveLaserRayleigh";
			this.btn_saveLaserRayleigh.Size = new global::System.Drawing.Size(90, 26);
			this.btn_saveLaserRayleigh.TabIndex = 76;
			this.btn_saveLaserRayleigh.Text = "Save/Apply";
			this.btn_saveLaserRayleigh.UseVisualStyleBackColor = true;
			this.btn_saveLaserRayleigh.Click += new global::System.EventHandler(this.btn_saveLaserRayleigh_Click);
			this.tbx_xCalibrationOffset.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_xCalibrationOffset.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_xCalibrationOffset.ForeColor = global::System.Drawing.Color.White;
			this.tbx_xCalibrationOffset.Location = new global::System.Drawing.Point(438, 37);
			this.tbx_xCalibrationOffset.Name = "tbx_xCalibrationOffset";
			this.tbx_xCalibrationOffset.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_xCalibrationOffset.TabIndex = 75;
			this.tbx_xCalibrationOffset.Text = "0";
			this.tbx_xCalibrationOffset.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_xCalibrationOffset.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_xCalibrationOffset_KeyDown);
			this.btn_xCalibrate.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_xCalibrate.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_xCalibrate.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_xCalibrate.ForeColor = global::System.Drawing.Color.White;
			this.btn_xCalibrate.Location = new global::System.Drawing.Point(418, 71);
			this.btn_xCalibrate.Name = "btn_xCalibrate";
			this.btn_xCalibrate.Size = new global::System.Drawing.Size(80, 25);
			this.btn_xCalibrate.TabIndex = 68;
			this.btn_xCalibrate.Text = "Calibrate";
			this.btn_xCalibrate.UseVisualStyleBackColor = true;
			this.btn_xCalibrate.Click += new global::System.EventHandler(this.btn_xCalibrate_Click);
			this.panel83.Controls.Add(this.panel37);
			this.panel83.Controls.Add(this.tbx_xCalRightSide);
			this.panel83.Controls.Add(this.tbx_xCalCenter);
			this.panel83.Controls.Add(this.panel86);
			this.panel83.Controls.Add(this.tbx_xCalLeftSide);
			this.panel83.Location = new global::System.Drawing.Point(60, 98);
			this.panel83.Name = "panel83";
			this.panel83.Size = new global::System.Drawing.Size(205, 18);
			this.panel83.TabIndex = 86;
			this.panel37.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel37.Controls.Add(this.panel38);
			this.panel37.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel37.Location = new global::System.Drawing.Point(135, 0);
			this.panel37.Name = "panel37";
			this.panel37.Padding = new global::System.Windows.Forms.Padding(2, 5, 2, 5);
			this.panel37.Size = new global::System.Drawing.Size(5, 18);
			this.panel37.TabIndex = 95;
			this.panel38.BackColor = global::System.Drawing.Color.DimGray;
			this.panel38.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel38.Location = new global::System.Drawing.Point(2, 5);
			this.panel38.Name = "panel38";
			this.panel38.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel38.Size = new global::System.Drawing.Size(1, 8);
			this.panel38.TabIndex = 3;
			this.tbx_xCalRightSide.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_xCalRightSide.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.tbx_xCalRightSide.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.tbx_xCalRightSide.ForeColor = global::System.Drawing.Color.White;
			this.tbx_xCalRightSide.Location = new global::System.Drawing.Point(140, 0);
			this.tbx_xCalRightSide.Name = "tbx_xCalRightSide";
			this.tbx_xCalRightSide.ReadOnly = true;
			this.tbx_xCalRightSide.Size = new global::System.Drawing.Size(65, 18);
			this.tbx_xCalRightSide.TabIndex = 93;
			this.tbx_xCalRightSide.Text = "1";
			this.tbx_xCalRightSide.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.tbx_xCalCenter.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_xCalCenter.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.tbx_xCalCenter.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tbx_xCalCenter.ForeColor = global::System.Drawing.Color.White;
			this.tbx_xCalCenter.Location = new global::System.Drawing.Point(70, 0);
			this.tbx_xCalCenter.Name = "tbx_xCalCenter";
			this.tbx_xCalCenter.ReadOnly = true;
			this.tbx_xCalCenter.Size = new global::System.Drawing.Size(65, 18);
			this.tbx_xCalCenter.TabIndex = 94;
			this.tbx_xCalCenter.Text = "1";
			this.tbx_xCalCenter.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.panel86.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel86.Controls.Add(this.panel87);
			this.panel86.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel86.Location = new global::System.Drawing.Point(65, 0);
			this.panel86.Name = "panel86";
			this.panel86.Padding = new global::System.Windows.Forms.Padding(2, 5, 2, 5);
			this.panel86.Size = new global::System.Drawing.Size(5, 18);
			this.panel86.TabIndex = 86;
			this.panel87.BackColor = global::System.Drawing.Color.DimGray;
			this.panel87.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel87.Location = new global::System.Drawing.Point(2, 5);
			this.panel87.Name = "panel87";
			this.panel87.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel87.Size = new global::System.Drawing.Size(1, 8);
			this.panel87.TabIndex = 3;
			this.tbx_xCalLeftSide.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_xCalLeftSide.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.tbx_xCalLeftSide.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.tbx_xCalLeftSide.ForeColor = global::System.Drawing.Color.White;
			this.tbx_xCalLeftSide.Location = new global::System.Drawing.Point(0, 0);
			this.tbx_xCalLeftSide.Name = "tbx_xCalLeftSide";
			this.tbx_xCalLeftSide.ReadOnly = true;
			this.tbx_xCalLeftSide.Size = new global::System.Drawing.Size(65, 18);
			this.tbx_xCalLeftSide.TabIndex = 92;
			this.tbx_xCalLeftSide.Text = "1";
			this.tbx_xCalLeftSide.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.lb_xCalRangeMax.ForeColor = global::System.Drawing.Color.White;
			this.lb_xCalRangeMax.Location = new global::System.Drawing.Point(251, 70);
			this.lb_xCalRangeMax.Name = "lb_xCalRangeMax";
			this.lb_xCalRangeMax.Size = new global::System.Drawing.Size(65, 25);
			this.lb_xCalRangeMax.TabIndex = 82;
			this.lb_xCalRangeMax.Text = "-";
			this.lb_xCalRangeMax.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.label90.AutoSize = true;
			this.label90.ForeColor = global::System.Drawing.Color.White;
			this.label90.Location = new global::System.Drawing.Point(389, 41);
			this.label90.Name = "label90";
			this.label90.Size = new global::System.Drawing.Size(43, 17);
			this.label90.TabIndex = 74;
			this.label90.Text = "Offset";
			this.lb_xCalRangeMin.ForeColor = global::System.Drawing.Color.White;
			this.lb_xCalRangeMin.Location = new global::System.Drawing.Point(8, 70);
			this.lb_xCalRangeMin.Name = "lb_xCalRangeMin";
			this.lb_xCalRangeMin.Size = new global::System.Drawing.Size(65, 25);
			this.lb_xCalRangeMin.TabIndex = 81;
			this.lb_xCalRangeMin.Text = "-";
			this.lb_xCalRangeMin.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.hScrollBar_xCalRange.Location = new global::System.Drawing.Point(76, 70);
			this.hScrollBar_xCalRange.Name = "hScrollBar_xCalRange";
			this.hScrollBar_xCalRange.Size = new global::System.Drawing.Size(172, 25);
			this.hScrollBar_xCalRange.TabIndex = 80;
			this.hScrollBar_xCalRange.ValueChanged += new global::System.EventHandler(this.hScrollBar_xCalRange_ValueChanged);
			this.cbx_currentGrating.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_currentGrating.ForeColor = global::System.Drawing.Color.White;
			this.cbx_currentGrating.FormattingEnabled = true;
			this.cbx_currentGrating.ItemHeight = 19;
			this.cbx_currentGrating.Location = new global::System.Drawing.Point(64, 37);
			this.cbx_currentGrating.Name = "cbx_currentGrating";
			this.cbx_currentGrating.Size = new global::System.Drawing.Size(70, 25);
			this.cbx_currentGrating.TabIndex = 76;
			this.cbx_currentGrating.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_currentGrating.UseCustomForeColor = true;
			this.cbx_currentGrating.UseSelectable = true;
			this.panel64.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel64.Controls.Add(this.panel65);
			this.panel64.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel64.Location = new global::System.Drawing.Point(0, 30);
			this.panel64.Name = "panel64";
			this.panel64.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel64.Size = new global::System.Drawing.Size(898, 1);
			this.panel64.TabIndex = 31;
			this.panel65.BackColor = global::System.Drawing.Color.DimGray;
			this.panel65.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel65.Location = new global::System.Drawing.Point(5, 0);
			this.panel65.Name = "panel65";
			this.panel65.Size = new global::System.Drawing.Size(888, 1);
			this.panel65.TabIndex = 3;
			this.label25.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label25.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label25.ForeColor = global::System.Drawing.Color.White;
			this.label25.Location = new global::System.Drawing.Point(0, 5);
			this.label25.Name = "label25";
			this.label25.Size = new global::System.Drawing.Size(898, 25);
			this.label25.TabIndex = 30;
			this.label25.Text = " Spectrograph Calibration";
			this.label25.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label86.AutoSize = true;
			this.label86.ForeColor = global::System.Drawing.Color.White;
			this.label86.Location = new global::System.Drawing.Point(270, 41);
			this.label86.Name = "label86";
			this.label86.Size = new global::System.Drawing.Size(47, 17);
			this.label86.TabIndex = 67;
			this.label86.Text = "Center";
			this.label89.AutoSize = true;
			this.label89.ForeColor = global::System.Drawing.Color.White;
			this.label89.Location = new global::System.Drawing.Point(6, 41);
			this.label89.Name = "label89";
			this.label89.Size = new global::System.Drawing.Size(52, 17);
			this.label89.TabIndex = 73;
			this.label89.Text = "Grating";
			this.label88.AutoSize = true;
			this.label88.ForeColor = global::System.Drawing.Color.White;
			this.label88.Location = new global::System.Drawing.Point(140, 41);
			this.label88.Name = "label88";
			this.label88.Size = new global::System.Drawing.Size(32, 17);
			this.label88.TabIndex = 72;
			this.label88.Text = "Unit";
			this.cbx_xCalibrationUnit.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_xCalibrationUnit.ForeColor = global::System.Drawing.Color.White;
			this.cbx_xCalibrationUnit.FormattingEnabled = true;
			this.cbx_xCalibrationUnit.ItemHeight = 19;
			this.cbx_xCalibrationUnit.Items.AddRange(new object[]
			{
				"nm",
				"cm-1"
			});
			this.cbx_xCalibrationUnit.Location = new global::System.Drawing.Point(178, 37);
			this.cbx_xCalibrationUnit.Name = "cbx_xCalibrationUnit";
			this.cbx_xCalibrationUnit.Size = new global::System.Drawing.Size(70, 25);
			this.cbx_xCalibrationUnit.TabIndex = 70;
			this.cbx_xCalibrationUnit.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_xCalibrationUnit.UseCustomForeColor = true;
			this.cbx_xCalibrationUnit.UseSelectable = true;
			this.cbx_xCalibrationUnit.SelectedIndexChanged += new global::System.EventHandler(this.cbx_xCalibrationUnit_SelectedIndexChanged);
			this.tbx_xCalibrationCenter.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_xCalibrationCenter.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_xCalibrationCenter.ForeColor = global::System.Drawing.Color.White;
			this.tbx_xCalibrationCenter.Location = new global::System.Drawing.Point(323, 37);
			this.tbx_xCalibrationCenter.Name = "tbx_xCalibrationCenter";
			this.tbx_xCalibrationCenter.Size = new global::System.Drawing.Size(60, 25);
			this.tbx_xCalibrationCenter.TabIndex = 71;
			this.tbx_xCalibrationCenter.Text = "1";
			this.tbx_xCalibrationCenter.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_xCalibrationCenter.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_xCalibrationCenter_KeyDown);
			this.panel62.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel62.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel62.Location = new global::System.Drawing.Point(448, 3);
			this.panel62.Name = "panel62";
			this.panel62.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel62.Size = new global::System.Drawing.Size(5, 136);
			this.panel62.TabIndex = 36;
			this.panel60.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel60.Controls.Add(this.panel61);
			this.panel60.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel60.Location = new global::System.Drawing.Point(447, 3);
			this.panel60.Name = "panel60";
			this.panel60.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel60.Size = new global::System.Drawing.Size(1, 136);
			this.panel60.TabIndex = 35;
			this.panel61.BackColor = global::System.Drawing.Color.DimGray;
			this.panel61.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel61.Location = new global::System.Drawing.Point(0, 5);
			this.panel61.Name = "panel61";
			this.panel61.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel61.Size = new global::System.Drawing.Size(1, 126);
			this.panel61.TabIndex = 3;
			this.panel59.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel59.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel59.Location = new global::System.Drawing.Point(442, 3);
			this.panel59.Name = "panel59";
			this.panel59.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel59.Size = new global::System.Drawing.Size(5, 136);
			this.panel59.TabIndex = 34;
			this.pn_manualCalibration.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_manualCalibration.Controls.Add(this.label27);
			this.pn_manualCalibration.Controls.Add(this.cbx_manualCalibrationUnit);
			this.pn_manualCalibration.Controls.Add(this.btn_manualCalibrationReset);
			this.pn_manualCalibration.Controls.Add(this.btn_manualCalibrate);
			this.pn_manualCalibration.Controls.Add(this.cbx_calibrationOrder);
			this.pn_manualCalibration.Controls.Add(this.label45);
			this.pn_manualCalibration.Controls.Add(this.grid_calibrationValues);
			this.pn_manualCalibration.Controls.Add(this.panel57);
			this.pn_manualCalibration.Controls.Add(this.label24);
			this.pn_manualCalibration.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_manualCalibration.Location = new global::System.Drawing.Point(3, 3);
			this.pn_manualCalibration.Name = "pn_manualCalibration";
			this.pn_manualCalibration.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_manualCalibration.Size = new global::System.Drawing.Size(439, 136);
			this.pn_manualCalibration.TabIndex = 32;
			this.label27.AutoSize = true;
			this.label27.ForeColor = global::System.Drawing.Color.White;
			this.label27.Location = new global::System.Drawing.Point(323, 37);
			this.label27.Name = "label27";
			this.label27.Size = new global::System.Drawing.Size(32, 17);
			this.label27.TabIndex = 74;
			this.label27.Text = "Unit";
			this.cbx_manualCalibrationUnit.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_manualCalibrationUnit.ForeColor = global::System.Drawing.Color.White;
			this.cbx_manualCalibrationUnit.FormattingEnabled = true;
			this.cbx_manualCalibrationUnit.ItemHeight = 19;
			this.cbx_manualCalibrationUnit.Items.AddRange(new object[]
			{
				"nm",
				"cm-1"
			});
			this.cbx_manualCalibrationUnit.Location = new global::System.Drawing.Point(326, 57);
			this.cbx_manualCalibrationUnit.Name = "cbx_manualCalibrationUnit";
			this.cbx_manualCalibrationUnit.Size = new global::System.Drawing.Size(80, 25);
			this.cbx_manualCalibrationUnit.TabIndex = 73;
			this.cbx_manualCalibrationUnit.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_manualCalibrationUnit.UseCustomForeColor = true;
			this.cbx_manualCalibrationUnit.UseSelectable = true;
			this.cbx_manualCalibrationUnit.SelectedIndexChanged += new global::System.EventHandler(this.cbx_manualCalibrationUnit_SelectedIndexChanged);
			this.btn_manualCalibrationReset.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_manualCalibrationReset.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_manualCalibrationReset.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_manualCalibrationReset.ForeColor = global::System.Drawing.Color.White;
			this.btn_manualCalibrationReset.Location = new global::System.Drawing.Point(324, 107);
			this.btn_manualCalibrationReset.Name = "btn_manualCalibrationReset";
			this.btn_manualCalibrationReset.Size = new global::System.Drawing.Size(108, 25);
			this.btn_manualCalibrationReset.TabIndex = 35;
			this.btn_manualCalibrationReset.Text = "Reset";
			this.btn_manualCalibrationReset.UseVisualStyleBackColor = true;
			this.btn_manualCalibrationReset.Click += new global::System.EventHandler(this.btn_manualCalibrationReset_Click);
			this.btn_manualCalibrate.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_manualCalibrate.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_manualCalibrate.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_manualCalibrate.ForeColor = global::System.Drawing.Color.White;
			this.btn_manualCalibrate.Location = new global::System.Drawing.Point(210, 107);
			this.btn_manualCalibrate.Name = "btn_manualCalibrate";
			this.btn_manualCalibrate.Size = new global::System.Drawing.Size(108, 25);
			this.btn_manualCalibrate.TabIndex = 34;
			this.btn_manualCalibrate.Text = "Calibrate";
			this.btn_manualCalibrate.UseVisualStyleBackColor = true;
			this.btn_manualCalibrate.Click += new global::System.EventHandler(this.btn_manualCalibrate_Click);
			this.cbx_calibrationOrder.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_calibrationOrder.ForeColor = global::System.Drawing.Color.White;
			this.cbx_calibrationOrder.FormattingEnabled = true;
			this.cbx_calibrationOrder.ItemHeight = 19;
			this.cbx_calibrationOrder.Items.AddRange(new object[]
			{
				"Quadratic",
				"Cubic"
			});
			this.cbx_calibrationOrder.Location = new global::System.Drawing.Point(212, 57);
			this.cbx_calibrationOrder.Name = "cbx_calibrationOrder";
			this.cbx_calibrationOrder.Size = new global::System.Drawing.Size(108, 25);
			this.cbx_calibrationOrder.TabIndex = 33;
			this.cbx_calibrationOrder.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_calibrationOrder.UseCustomForeColor = true;
			this.cbx_calibrationOrder.UseSelectable = true;
			this.label45.AutoSize = true;
			this.label45.ForeColor = global::System.Drawing.Color.White;
			this.label45.Location = new global::System.Drawing.Point(210, 37);
			this.label45.Name = "label45";
			this.label45.Size = new global::System.Drawing.Size(110, 17);
			this.label45.TabIndex = 32;
			this.label45.Text = "Polynomial order";
			dataGridViewCellStyle.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle.ForeColor = global::System.Drawing.Color.DarkGray;
			this.grid_calibrationValues.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.grid_calibrationValues.BackgroundColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.grid_calibrationValues.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			dataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			dataGridViewCellStyle2.ForeColor = global::System.Drawing.Color.Black;
			dataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.grid_calibrationValues.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.grid_calibrationValues.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grid_calibrationValues.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this._N,
				this._Pixel,
				this._Wavelength
			});
			dataGridViewCellStyle3.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle3.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			dataGridViewCellStyle3.ForeColor = global::System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle3.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle3.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle3.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.grid_calibrationValues.DefaultCellStyle = dataGridViewCellStyle3;
			this.grid_calibrationValues.EnableHeadersVisualStyles = false;
			this.grid_calibrationValues.GridColor = global::System.Drawing.Color.DarkGray;
			this.grid_calibrationValues.Location = new global::System.Drawing.Point(7, 37);
			this.grid_calibrationValues.Name = "grid_calibrationValues";
			dataGridViewCellStyle4.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle4.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle4.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			dataGridViewCellStyle4.ForeColor = global::System.Drawing.Color.DarkGray;
			dataGridViewCellStyle4.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle4.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle4.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.grid_calibrationValues.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
			this.grid_calibrationValues.RowHeadersWidth = 4;
			dataGridViewCellStyle5.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle5.ForeColor = global::System.Drawing.Color.DarkGray;
			this.grid_calibrationValues.RowsDefaultCellStyle = dataGridViewCellStyle5;
			this.grid_calibrationValues.RowTemplate.Height = 23;
			this.grid_calibrationValues.Size = new global::System.Drawing.Size(197, 96);
			this.grid_calibrationValues.TabIndex = 6;
			dataGridViewCellStyle6.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle6.ForeColor = global::System.Drawing.Color.DarkGray;
			this._N.DefaultCellStyle = dataGridViewCellStyle6;
			this._N.HeaderText = "N";
			this._N.Name = "_N";
			this._N.ReadOnly = true;
			this._N.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this._N.Width = 30;
			dataGridViewCellStyle7.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle7.ForeColor = global::System.Drawing.Color.DarkGray;
			this._Pixel.DefaultCellStyle = dataGridViewCellStyle7;
			this._Pixel.HeaderText = "Pixel";
			this._Pixel.Name = "_Pixel";
			this._Pixel.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this._Pixel.Width = 72;
			dataGridViewCellStyle8.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle8.ForeColor = global::System.Drawing.Color.DarkGray;
			this._Wavelength.DefaultCellStyle = dataGridViewCellStyle8;
			this._Wavelength.HeaderText = "cm-1";
			this._Wavelength.Name = "_Wavelength";
			this._Wavelength.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
			this._Wavelength.Width = 72;
			this.panel57.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel57.Controls.Add(this.panel58);
			this.panel57.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel57.Location = new global::System.Drawing.Point(0, 30);
			this.panel57.Name = "panel57";
			this.panel57.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel57.Size = new global::System.Drawing.Size(439, 1);
			this.panel57.TabIndex = 31;
			this.panel58.BackColor = global::System.Drawing.Color.DimGray;
			this.panel58.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel58.Location = new global::System.Drawing.Point(5, 0);
			this.panel58.Name = "panel58";
			this.panel58.Size = new global::System.Drawing.Size(429, 1);
			this.panel58.TabIndex = 3;
			this.label24.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label24.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label24.ForeColor = global::System.Drawing.Color.White;
			this.label24.Location = new global::System.Drawing.Point(0, 5);
			this.label24.Name = "label24";
			this.label24.Size = new global::System.Drawing.Size(439, 25);
			this.label24.TabIndex = 30;
			this.label24.Text = " Manual Calibration";
			this.label24.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.tabPage_spectroCcdControl.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tabPage_spectroCcdControl.ForeColor = global::System.Drawing.Color.DimGray;
			this.tabPage_spectroCcdControl.HorizontalScrollbarBarColor = true;
			this.tabPage_spectroCcdControl.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_spectroCcdControl.HorizontalScrollbarSize = 1;
			this.tabPage_spectroCcdControl.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_spectroCcdControl.Name = "tabPage_spectroCcdControl";
			this.tabPage_spectroCcdControl.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage_spectroCcdControl.Size = new global::System.Drawing.Size(1916, 142);
			this.tabPage_spectroCcdControl.TabIndex = 1;
			this.tabPage_spectroCcdControl.Text = "CCD Control       ";
			this.tabPage_spectroCcdControl.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_spectroCcdControl.UseCustomBackColor = true;
			this.tabPage_spectroCcdControl.VerticalScrollbarBarColor = true;
			this.tabPage_spectroCcdControl.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_spectroCcdControl.VerticalScrollbarSize = 10;
			this.tabPage_imageCcdControl.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tabPage_imageCcdControl.HorizontalScrollbarBarColor = true;
			this.tabPage_imageCcdControl.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_imageCcdControl.HorizontalScrollbarSize = 1;
			this.tabPage_imageCcdControl.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_imageCcdControl.Name = "tabPage_imageCcdControl";
			this.tabPage_imageCcdControl.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage_imageCcdControl.Size = new global::System.Drawing.Size(1916, 142);
			this.tabPage_imageCcdControl.TabIndex = 6;
			this.tabPage_imageCcdControl.Text = "Image CCD Control       ";
			this.tabPage_imageCcdControl.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_imageCcdControl.UseCustomBackColor = true;
			this.tabPage_imageCcdControl.VerticalScrollbarBarColor = true;
			this.tabPage_imageCcdControl.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_imageCcdControl.VerticalScrollbarSize = 10;
			this.tabPage_mapping.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tabPage_mapping.Controls.Add(this.panel150);
			this.tabPage_mapping.Controls.Add(this.panel148);
			this.tabPage_mapping.Controls.Add(this.panel145);
			this.tabPage_mapping.Controls.Add(this.pn_mappingRoiColorSetting);
			this.tabPage_mapping.Controls.Add(this.panel140);
			this.tabPage_mapping.Controls.Add(this.panel138);
			this.tabPage_mapping.Controls.Add(this.panel137);
			this.tabPage_mapping.Controls.Add(this.pn_mappingDataSetting);
			this.tabPage_mapping.Controls.Add(this.panel77);
			this.tabPage_mapping.Controls.Add(this.panel75);
			this.tabPage_mapping.Controls.Add(this.panel74);
			this.tabPage_mapping.Controls.Add(this.pn_mappingAreaSetting);
			this.tabPage_mapping.Controls.Add(this.panel70);
			this.tabPage_mapping.Controls.Add(this.panel68);
			this.tabPage_mapping.Controls.Add(this.panel67);
			this.tabPage_mapping.Controls.Add(this.panel66);
			this.tabPage_mapping.ForeColor = global::System.Drawing.Color.White;
			this.tabPage_mapping.HorizontalScrollbarBarColor = true;
			this.tabPage_mapping.HorizontalScrollbarHighlightOnWheel = false;
			this.tabPage_mapping.HorizontalScrollbarSize = 1;
			this.tabPage_mapping.Location = new global::System.Drawing.Point(4, 34);
			this.tabPage_mapping.Name = "tabPage_mapping";
			this.tabPage_mapping.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage_mapping.Size = new global::System.Drawing.Size(1916, 142);
			this.tabPage_mapping.TabIndex = 8;
			this.tabPage_mapping.Text = "Mapping       ";
			this.tabPage_mapping.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tabPage_mapping.UseCustomBackColor = true;
			this.tabPage_mapping.VerticalScrollbarBarColor = true;
			this.tabPage_mapping.VerticalScrollbarHighlightOnWheel = false;
			this.tabPage_mapping.VerticalScrollbarSize = 10;
			this.panel150.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel150.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel150.Location = new global::System.Drawing.Point(1569, 3);
			this.panel150.Name = "panel150";
			this.panel150.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel150.Size = new global::System.Drawing.Size(5, 136);
			this.panel150.TabIndex = 49;
			this.panel148.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel148.Controls.Add(this.panel149);
			this.panel148.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel148.Location = new global::System.Drawing.Point(1568, 3);
			this.panel148.Name = "panel148";
			this.panel148.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel148.Size = new global::System.Drawing.Size(1, 136);
			this.panel148.TabIndex = 48;
			this.panel149.BackColor = global::System.Drawing.Color.DimGray;
			this.panel149.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel149.Location = new global::System.Drawing.Point(0, 5);
			this.panel149.Name = "panel149";
			this.panel149.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel149.Size = new global::System.Drawing.Size(1, 126);
			this.panel149.TabIndex = 3;
			this.panel145.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel145.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel145.Location = new global::System.Drawing.Point(1563, 3);
			this.panel145.Name = "panel145";
			this.panel145.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel145.Size = new global::System.Drawing.Size(5, 136);
			this.panel145.TabIndex = 47;
			this.pn_mappingRoiColorSetting.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_mappingRoiColorSetting.Controls.Add(this.ckb_crosshairVisible);
			this.pn_mappingRoiColorSetting.Controls.Add(this.tbar_intensityMax);
			this.pn_mappingRoiColorSetting.Controls.Add(this.numUpDown_intensityMax);
			this.pn_mappingRoiColorSetting.Controls.Add(this.tbar_intensityMin);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel5);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel7);
			this.pn_mappingRoiColorSetting.Controls.Add(this.numUpDown_intensityMin);
			this.pn_mappingRoiColorSetting.Controls.Add(this.btn_crosshairColor);
			this.pn_mappingRoiColorSetting.Controls.Add(this.btn_maxColor);
			this.pn_mappingRoiColorSetting.Controls.Add(this.btn_minColor);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel8);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel9);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel10);
			this.pn_mappingRoiColorSetting.Controls.Add(this.cbx_roiList);
			this.pn_mappingRoiColorSetting.Controls.Add(this.metroLabel6);
			this.pn_mappingRoiColorSetting.Controls.Add(this.panel143);
			this.pn_mappingRoiColorSetting.Controls.Add(this.label69);
			this.pn_mappingRoiColorSetting.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_mappingRoiColorSetting.Location = new global::System.Drawing.Point(1149, 3);
			this.pn_mappingRoiColorSetting.Name = "pn_mappingRoiColorSetting";
			this.pn_mappingRoiColorSetting.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_mappingRoiColorSetting.Size = new global::System.Drawing.Size(414, 136);
			this.pn_mappingRoiColorSetting.TabIndex = 46;
			this.ckb_crosshairVisible.AutoSize = true;
			this.ckb_crosshairVisible.Checked = true;
			this.ckb_crosshairVisible.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.ckb_crosshairVisible.ForeColor = global::System.Drawing.Color.White;
			this.ckb_crosshairVisible.Location = new global::System.Drawing.Point(351, 43);
			this.ckb_crosshairVisible.Name = "ckb_crosshairVisible";
			this.ckb_crosshairVisible.Size = new global::System.Drawing.Size(57, 15);
			this.ckb_crosshairVisible.TabIndex = 183;
			this.ckb_crosshairVisible.Text = "Visible";
			this.ckb_crosshairVisible.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_crosshairVisible.UseCustomForeColor = true;
			this.ckb_crosshairVisible.UseSelectable = true;
			this.ckb_crosshairVisible.CheckedChanged += new global::System.EventHandler(this.ckb_crosshairVisible_CheckedChanged);
			this.tbar_intensityMax.BackColor = global::System.Drawing.Color.Transparent;
			this.tbar_intensityMax.LargeChange = 1;
			this.tbar_intensityMax.Location = new global::System.Drawing.Point(189, 103);
			this.tbar_intensityMax.Name = "tbar_intensityMax";
			this.tbar_intensityMax.Size = new global::System.Drawing.Size(145, 23);
			this.tbar_intensityMax.TabIndex = 182;
			this.tbar_intensityMax.Text = "metroTrackBar2";
			this.tbar_intensityMax.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tbar_intensityMax.ValueChanged += new global::System.EventHandler(this.tbar_intensityMax_ValueChanged);
			this.tbar_intensityMax.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.tbar_intensityMax_MouseUp);
			this.numUpDown_intensityMax.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_intensityMax.Font = new global::System.Drawing.Font("맑은 고딕", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.numUpDown_intensityMax.ForeColor = global::System.Drawing.Color.White;
			this.numUpDown_intensityMax.Location = new global::System.Drawing.Point(340, 103);
			this.numUpDown_intensityMax.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			global::System.Windows.Forms.NumericUpDown numericUpDown5 = this.numUpDown_intensityMax;
			int[] array5 = new int[4];
			array5[0] = 30;
			numericUpDown5.Maximum = new decimal(array5);
			global::System.Windows.Forms.NumericUpDown numericUpDown6 = this.numUpDown_intensityMax;
			int[] array6 = new int[4];
			array6[0] = 3;
			numericUpDown6.Minimum = new decimal(array6);
			this.numUpDown_intensityMax.Name = "numUpDown_intensityMax";
			this.numUpDown_intensityMax.Size = new global::System.Drawing.Size(68, 23);
			this.numUpDown_intensityMax.TabIndex = 181;
			this.numUpDown_intensityMax.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown7 = this.numUpDown_intensityMax;
			int[] array7 = new int[4];
			array7[0] = 3;
			numericUpDown7.Value = new decimal(array7);
			this.numUpDown_intensityMax.ValueChanged += new global::System.EventHandler(this.numUpDown_intensityMax_ValueChanged);
			this.tbar_intensityMin.BackColor = global::System.Drawing.Color.Transparent;
			this.tbar_intensityMin.LargeChange = 1;
			this.tbar_intensityMin.Location = new global::System.Drawing.Point(189, 72);
			this.tbar_intensityMin.Name = "tbar_intensityMin";
			this.tbar_intensityMin.Size = new global::System.Drawing.Size(145, 23);
			this.tbar_intensityMin.TabIndex = 180;
			this.tbar_intensityMin.Text = "metroTrackBar1";
			this.tbar_intensityMin.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.tbar_intensityMin.ValueChanged += new global::System.EventHandler(this.tbar_intensityMin_ValueChanged);
			this.tbar_intensityMin.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.tbar_intensityMin_MouseUp);
			this.metroLabel5.AutoSize = true;
			this.metroLabel5.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel5.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel5.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel5.Location = new global::System.Drawing.Point(119, 107);
			this.metroLabel5.Name = "metroLabel5";
			this.metroLabel5.Size = new global::System.Drawing.Size(66, 15);
			this.metroLabel5.TabIndex = 179;
			this.metroLabel5.Text = "Max Range";
			this.metroLabel5.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel5.UseCustomForeColor = true;
			this.metroLabel7.AutoSize = true;
			this.metroLabel7.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel7.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel7.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel7.Location = new global::System.Drawing.Point(119, 76);
			this.metroLabel7.Name = "metroLabel7";
			this.metroLabel7.Size = new global::System.Drawing.Size(64, 15);
			this.metroLabel7.TabIndex = 178;
			this.metroLabel7.Text = "Min Range";
			this.metroLabel7.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel7.UseCustomForeColor = true;
			this.numUpDown_intensityMin.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_intensityMin.Font = new global::System.Drawing.Font("맑은 고딕", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.numUpDown_intensityMin.ForeColor = global::System.Drawing.Color.White;
			this.numUpDown_intensityMin.Location = new global::System.Drawing.Point(340, 72);
			this.numUpDown_intensityMin.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			global::System.Windows.Forms.NumericUpDown numericUpDown8 = this.numUpDown_intensityMin;
			int[] array8 = new int[4];
			array8[0] = 30;
			numericUpDown8.Maximum = new decimal(array8);
			global::System.Windows.Forms.NumericUpDown numericUpDown9 = this.numUpDown_intensityMin;
			int[] array9 = new int[4];
			array9[0] = 3;
			numericUpDown9.Minimum = new decimal(array9);
			this.numUpDown_intensityMin.Name = "numUpDown_intensityMin";
			this.numUpDown_intensityMin.Size = new global::System.Drawing.Size(68, 23);
			this.numUpDown_intensityMin.TabIndex = 177;
			this.numUpDown_intensityMin.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown10 = this.numUpDown_intensityMin;
			int[] array10 = new int[4];
			array10[0] = 3;
			numericUpDown10.Value = new decimal(array10);
			this.numUpDown_intensityMin.ValueChanged += new global::System.EventHandler(this.numUpDown_intensityMin_ValueChanged);
			this.btn_crosshairColor.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_crosshairColor.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_crosshairColor.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_crosshairColor.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_crosshairColor.ForeColor = global::System.Drawing.Color.White;
			this.btn_crosshairColor.Location = new global::System.Drawing.Point(309, 41);
			this.btn_crosshairColor.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_crosshairColor.Name = "btn_crosshairColor";
			this.btn_crosshairColor.Size = new global::System.Drawing.Size(25, 19);
			this.btn_crosshairColor.TabIndex = 176;
			this.btn_crosshairColor.UseVisualStyleBackColor = false;
			this.btn_crosshairColor.Click += new global::System.EventHandler(this.btn_crosshairColor_Click);
			this.btn_maxColor.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_maxColor.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_maxColor.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_maxColor.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_maxColor.ForeColor = global::System.Drawing.Color.White;
			this.btn_maxColor.Location = new global::System.Drawing.Point(72, 105);
			this.btn_maxColor.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_maxColor.Name = "btn_maxColor";
			this.btn_maxColor.Size = new global::System.Drawing.Size(25, 19);
			this.btn_maxColor.TabIndex = 175;
			this.btn_maxColor.UseVisualStyleBackColor = false;
			this.btn_maxColor.Click += new global::System.EventHandler(this.btn_maxColor_Click);
			this.btn_minColor.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_minColor.FlatAppearance.BorderColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_minColor.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_minColor.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.btn_minColor.ForeColor = global::System.Drawing.Color.White;
			this.btn_minColor.Location = new global::System.Drawing.Point(72, 74);
			this.btn_minColor.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btn_minColor.Name = "btn_minColor";
			this.btn_minColor.Size = new global::System.Drawing.Size(25, 19);
			this.btn_minColor.TabIndex = 174;
			this.btn_minColor.UseVisualStyleBackColor = false;
			this.btn_minColor.Click += new global::System.EventHandler(this.btn_minColor_Click);
			this.metroLabel8.AutoSize = true;
			this.metroLabel8.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel8.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel8.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel8.Location = new global::System.Drawing.Point(6, 107);
			this.metroLabel8.Name = "metroLabel8";
			this.metroLabel8.Size = new global::System.Drawing.Size(62, 15);
			this.metroLabel8.TabIndex = 173;
			this.metroLabel8.Text = "Max Color";
			this.metroLabel8.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel8.UseCustomForeColor = true;
			this.metroLabel9.AutoSize = true;
			this.metroLabel9.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel9.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel9.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel9.Location = new global::System.Drawing.Point(215, 43);
			this.metroLabel9.Name = "metroLabel9";
			this.metroLabel9.Size = new global::System.Drawing.Size(88, 15);
			this.metroLabel9.TabIndex = 172;
			this.metroLabel9.Text = "Crosshair Color";
			this.metroLabel9.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel9.UseCustomForeColor = true;
			this.metroLabel10.AutoSize = true;
			this.metroLabel10.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel10.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel10.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel10.Location = new global::System.Drawing.Point(6, 76);
			this.metroLabel10.Name = "metroLabel10";
			this.metroLabel10.Size = new global::System.Drawing.Size(60, 15);
			this.metroLabel10.TabIndex = 171;
			this.metroLabel10.Text = "Min Color";
			this.metroLabel10.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel10.UseCustomForeColor = true;
			this.cbx_roiList.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_roiList.ForeColor = global::System.Drawing.Color.White;
			this.cbx_roiList.FormattingEnabled = true;
			this.cbx_roiList.ItemHeight = 19;
			this.cbx_roiList.Items.AddRange(new object[]
			{
				"Merged Image",
				"ROI #0",
				"ROI #1",
				"ROI #2"
			});
			this.cbx_roiList.Location = new global::System.Drawing.Point(72, 38);
			this.cbx_roiList.Name = "cbx_roiList";
			this.cbx_roiList.Size = new global::System.Drawing.Size(112, 25);
			this.cbx_roiList.TabIndex = 170;
			this.cbx_roiList.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_roiList.UseCustomForeColor = true;
			this.cbx_roiList.UseSelectable = true;
			this.cbx_roiList.SelectedIndexChanged += new global::System.EventHandler(this.cbx_roiList_SelectedIndexChanged);
			this.metroLabel6.AutoSize = true;
			this.metroLabel6.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel6.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel6.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel6.Location = new global::System.Drawing.Point(6, 43);
			this.metroLabel6.Name = "metroLabel6";
			this.metroLabel6.Size = new global::System.Drawing.Size(60, 15);
			this.metroLabel6.TabIndex = 169;
			this.metroLabel6.Text = "Select ROI";
			this.metroLabel6.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel6.UseCustomForeColor = true;
			this.panel143.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel143.Controls.Add(this.panel144);
			this.panel143.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel143.Location = new global::System.Drawing.Point(0, 30);
			this.panel143.Name = "panel143";
			this.panel143.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel143.Size = new global::System.Drawing.Size(414, 1);
			this.panel143.TabIndex = 31;
			this.panel144.BackColor = global::System.Drawing.Color.DimGray;
			this.panel144.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel144.Location = new global::System.Drawing.Point(5, 0);
			this.panel144.Name = "panel144";
			this.panel144.Size = new global::System.Drawing.Size(404, 1);
			this.panel144.TabIndex = 3;
			this.label69.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label69.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label69.ForeColor = global::System.Drawing.Color.White;
			this.label69.Location = new global::System.Drawing.Point(0, 5);
			this.label69.Name = "label69";
			this.label69.Size = new global::System.Drawing.Size(414, 25);
			this.label69.TabIndex = 30;
			this.label69.Text = " ROI Color Setting";
			this.label69.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.panel140.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel140.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel140.Location = new global::System.Drawing.Point(1144, 3);
			this.panel140.Name = "panel140";
			this.panel140.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel140.Size = new global::System.Drawing.Size(5, 136);
			this.panel140.TabIndex = 45;
			this.panel138.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel138.Controls.Add(this.panel139);
			this.panel138.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel138.Location = new global::System.Drawing.Point(1143, 3);
			this.panel138.Name = "panel138";
			this.panel138.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel138.Size = new global::System.Drawing.Size(1, 136);
			this.panel138.TabIndex = 44;
			this.panel139.BackColor = global::System.Drawing.Color.DimGray;
			this.panel139.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel139.Location = new global::System.Drawing.Point(0, 5);
			this.panel139.Name = "panel139";
			this.panel139.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel139.Size = new global::System.Drawing.Size(1, 126);
			this.panel139.TabIndex = 3;
			this.panel137.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel137.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel137.Location = new global::System.Drawing.Point(1138, 3);
			this.panel137.Name = "panel137";
			this.panel137.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel137.Size = new global::System.Drawing.Size(5, 136);
			this.panel137.TabIndex = 43;
			this.pn_mappingDataSetting.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_mappingDataSetting.Controls.Add(this.metroLabel4);
			this.pn_mappingDataSetting.Controls.Add(this.label61);
			this.pn_mappingDataSetting.Controls.Add(this.cbx_arithmeticOperator);
			this.pn_mappingDataSetting.Controls.Add(this.ckb_arithmetic);
			this.pn_mappingDataSetting.Controls.Add(this.cbx_mapDataTarget);
			this.pn_mappingDataSetting.Controls.Add(this.metroLabel3);
			this.pn_mappingDataSetting.Controls.Add(this.panel135);
			this.pn_mappingDataSetting.Controls.Add(this.metroLabel1);
			this.pn_mappingDataSetting.Controls.Add(this.label68);
			this.pn_mappingDataSetting.Controls.Add(this.cbx_arithmeticRoi1);
			this.pn_mappingDataSetting.Controls.Add(this.metroLabel2);
			this.pn_mappingDataSetting.Controls.Add(this.cbx_arithmeticRoi2);
			this.pn_mappingDataSetting.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_mappingDataSetting.Location = new global::System.Drawing.Point(760, 3);
			this.pn_mappingDataSetting.Name = "pn_mappingDataSetting";
			this.pn_mappingDataSetting.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_mappingDataSetting.Size = new global::System.Drawing.Size(378, 136);
			this.pn_mappingDataSetting.TabIndex = 42;
			this.metroLabel4.AutoSize = true;
			this.metroLabel4.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel4.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel4.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel4.Location = new global::System.Drawing.Point(147, 75);
			this.metroLabel4.Name = "metroLabel4";
			this.metroLabel4.Size = new global::System.Drawing.Size(170, 15);
			this.metroLabel4.TabIndex = 171;
			this.metroLabel4.Text = "Result = ROI 1 [Operator] ROI 2";
			this.metroLabel4.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel4.UseCustomForeColor = true;
			this.label61.AutoSize = true;
			this.label61.ForeColor = global::System.Drawing.Color.White;
			this.label61.Location = new global::System.Drawing.Point(6, 43);
			this.label61.Name = "label61";
			this.label61.Size = new global::System.Drawing.Size(115, 17);
			this.label61.TabIndex = 170;
			this.label61.Text = "Display Data Type";
			this.cbx_arithmeticOperator.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_arithmeticOperator.ForeColor = global::System.Drawing.Color.White;
			this.cbx_arithmeticOperator.FormattingEnabled = true;
			this.cbx_arithmeticOperator.ItemHeight = 19;
			this.cbx_arithmeticOperator.Items.AddRange(new object[]
			{
				"＋",
				"－",
				"×",
				"÷"
			});
			this.cbx_arithmeticOperator.Location = new global::System.Drawing.Point(310, 98);
			this.cbx_arithmeticOperator.Name = "cbx_arithmeticOperator";
			this.cbx_arithmeticOperator.Size = new global::System.Drawing.Size(60, 25);
			this.cbx_arithmeticOperator.TabIndex = 118;
			this.cbx_arithmeticOperator.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_arithmeticOperator.UseCustomForeColor = true;
			this.cbx_arithmeticOperator.UseSelectable = true;
			this.cbx_arithmeticOperator.SelectedIndexChanged += new global::System.EventHandler(this.cbx_arithmeticOperator_SelectedIndexChanged);
			this.ckb_arithmetic.AutoSize = true;
			this.ckb_arithmetic.BackColor = global::System.Drawing.Color.DimGray;
			this.ckb_arithmetic.ForeColor = global::System.Drawing.Color.White;
			this.ckb_arithmetic.Location = new global::System.Drawing.Point(6, 75);
			this.ckb_arithmetic.Name = "ckb_arithmetic";
			this.ckb_arithmetic.Size = new global::System.Drawing.Size(135, 15);
			this.ckb_arithmetic.TabIndex = 120;
			this.ckb_arithmetic.Text = "Arithmetic Operation";
			this.ckb_arithmetic.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_arithmetic.UseCustomForeColor = true;
			this.ckb_arithmetic.UseSelectable = true;
			this.ckb_arithmetic.CheckedChanged += new global::System.EventHandler(this.ckb_arithmetic_CheckedChanged);
			this.cbx_mapDataTarget.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_mapDataTarget.FormattingEnabled = true;
			this.cbx_mapDataTarget.ItemHeight = 19;
			this.cbx_mapDataTarget.Items.AddRange(new object[]
			{
				"Peak",
				"FWHM",
				"Integration",
				"Wavelength"
			});
			this.cbx_mapDataTarget.Location = new global::System.Drawing.Point(147, 40);
			this.cbx_mapDataTarget.Name = "cbx_mapDataTarget";
			this.cbx_mapDataTarget.Size = new global::System.Drawing.Size(99, 25);
			this.cbx_mapDataTarget.TabIndex = 169;
			this.cbx_mapDataTarget.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_mapDataTarget.UseSelectable = true;
			this.cbx_mapDataTarget.SelectedIndexChanged += new global::System.EventHandler(this.cbx_mapDataTarget_SelectedIndexChanged);
			this.metroLabel3.AutoSize = true;
			this.metroLabel3.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel3.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel3.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel3.ForeColor = global::System.Drawing.Color.White;
			this.metroLabel3.Location = new global::System.Drawing.Point(125, 103);
			this.metroLabel3.Name = "metroLabel3";
			this.metroLabel3.Size = new global::System.Drawing.Size(35, 15);
			this.metroLabel3.TabIndex = 116;
			this.metroLabel3.Text = "ROI 2";
			this.metroLabel3.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel3.UseCustomForeColor = true;
			this.panel135.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel135.Controls.Add(this.panel136);
			this.panel135.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel135.Location = new global::System.Drawing.Point(0, 30);
			this.panel135.Name = "panel135";
			this.panel135.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel135.Size = new global::System.Drawing.Size(378, 1);
			this.panel135.TabIndex = 31;
			this.panel136.BackColor = global::System.Drawing.Color.DimGray;
			this.panel136.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel136.Location = new global::System.Drawing.Point(5, 0);
			this.panel136.Name = "panel136";
			this.panel136.Size = new global::System.Drawing.Size(368, 1);
			this.panel136.TabIndex = 3;
			this.metroLabel1.AutoSize = true;
			this.metroLabel1.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel1.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel1.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel1.ForeColor = global::System.Drawing.Color.White;
			this.metroLabel1.Location = new global::System.Drawing.Point(244, 103);
			this.metroLabel1.Name = "metroLabel1";
			this.metroLabel1.Size = new global::System.Drawing.Size(54, 15);
			this.metroLabel1.TabIndex = 114;
			this.metroLabel1.Text = "Operator";
			this.metroLabel1.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel1.UseCustomForeColor = true;
			this.label68.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label68.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label68.ForeColor = global::System.Drawing.Color.White;
			this.label68.Location = new global::System.Drawing.Point(0, 5);
			this.label68.Name = "label68";
			this.label68.Size = new global::System.Drawing.Size(378, 25);
			this.label68.TabIndex = 30;
			this.label68.Text = " Mapping Data Setting";
			this.label68.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cbx_arithmeticRoi1.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_arithmeticRoi1.ForeColor = global::System.Drawing.Color.White;
			this.cbx_arithmeticRoi1.FormattingEnabled = true;
			this.cbx_arithmeticRoi1.ItemHeight = 19;
			this.cbx_arithmeticRoi1.Items.AddRange(new object[]
			{
				"ROI #0",
				"ROI #1",
				"ROI #2"
			});
			this.cbx_arithmeticRoi1.Location = new global::System.Drawing.Point(53, 98);
			this.cbx_arithmeticRoi1.Name = "cbx_arithmeticRoi1";
			this.cbx_arithmeticRoi1.Size = new global::System.Drawing.Size(60, 25);
			this.cbx_arithmeticRoi1.TabIndex = 115;
			this.cbx_arithmeticRoi1.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_arithmeticRoi1.UseCustomForeColor = true;
			this.cbx_arithmeticRoi1.UseSelectable = true;
			this.cbx_arithmeticRoi1.SelectedIndexChanged += new global::System.EventHandler(this.cbx_arithmeticRoi1_SelectedIndexChanged);
			this.metroLabel2.AutoSize = true;
			this.metroLabel2.BackColor = global::System.Drawing.Color.Transparent;
			this.metroLabel2.FontSize = global::MetroFramework.MetroLabelSize.Small;
			this.metroLabel2.FontWeight = global::MetroFramework.MetroLabelWeight.Regular;
			this.metroLabel2.ForeColor = global::System.Drawing.Color.White;
			this.metroLabel2.Location = new global::System.Drawing.Point(6, 103);
			this.metroLabel2.Name = "metroLabel2";
			this.metroLabel2.Size = new global::System.Drawing.Size(35, 15);
			this.metroLabel2.TabIndex = 112;
			this.metroLabel2.Text = "ROI 1";
			this.metroLabel2.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.metroLabel2.UseCustomForeColor = true;
			this.cbx_arithmeticRoi2.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_arithmeticRoi2.ForeColor = global::System.Drawing.Color.White;
			this.cbx_arithmeticRoi2.FormattingEnabled = true;
			this.cbx_arithmeticRoi2.ItemHeight = 19;
			this.cbx_arithmeticRoi2.Items.AddRange(new object[]
			{
				"ROI #0",
				"ROI #1",
				"ROI #2"
			});
			this.cbx_arithmeticRoi2.Location = new global::System.Drawing.Point(172, 98);
			this.cbx_arithmeticRoi2.Name = "cbx_arithmeticRoi2";
			this.cbx_arithmeticRoi2.Size = new global::System.Drawing.Size(60, 25);
			this.cbx_arithmeticRoi2.TabIndex = 113;
			this.cbx_arithmeticRoi2.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_arithmeticRoi2.UseCustomForeColor = true;
			this.cbx_arithmeticRoi2.UseSelectable = true;
			this.cbx_arithmeticRoi2.SelectedIndexChanged += new global::System.EventHandler(this.cbx_arithmeticRoi2_SelectedIndexChanged);
			this.panel77.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel77.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel77.Location = new global::System.Drawing.Point(755, 3);
			this.panel77.Name = "panel77";
			this.panel77.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel77.Size = new global::System.Drawing.Size(5, 136);
			this.panel77.TabIndex = 41;
			this.panel75.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel75.Controls.Add(this.panel76);
			this.panel75.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel75.Location = new global::System.Drawing.Point(754, 3);
			this.panel75.Name = "panel75";
			this.panel75.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel75.Size = new global::System.Drawing.Size(1, 136);
			this.panel75.TabIndex = 40;
			this.panel76.BackColor = global::System.Drawing.Color.DimGray;
			this.panel76.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel76.Location = new global::System.Drawing.Point(0, 5);
			this.panel76.Name = "panel76";
			this.panel76.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel76.Size = new global::System.Drawing.Size(1, 126);
			this.panel76.TabIndex = 3;
			this.panel74.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel74.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel74.Location = new global::System.Drawing.Point(749, 3);
			this.panel74.Name = "panel74";
			this.panel74.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel74.Size = new global::System.Drawing.Size(5, 136);
			this.panel74.TabIndex = 39;
			this.pn_mappingAreaSetting.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_mappingAreaSetting.Controls.Add(this.ckb_mapAreaManualSet);
			this.pn_mappingAreaSetting.Controls.Add(this.ckb_pointMapping);
			this.pn_mappingAreaSetting.Controls.Add(this.btn_captureOpticalImage);
			this.pn_mappingAreaSetting.Controls.Add(this.panel72);
			this.pn_mappingAreaSetting.Controls.Add(this.ckb_previewMapArea);
			this.pn_mappingAreaSetting.Controls.Add(this.groupBox20);
			this.pn_mappingAreaSetting.Controls.Add(this.label26);
			this.pn_mappingAreaSetting.Controls.Add(this.groupBox12);
			this.pn_mappingAreaSetting.Controls.Add(this.groupBox23);
			this.pn_mappingAreaSetting.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.pn_mappingAreaSetting.Location = new global::System.Drawing.Point(154, 3);
			this.pn_mappingAreaSetting.Name = "pn_mappingAreaSetting";
			this.pn_mappingAreaSetting.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.pn_mappingAreaSetting.Size = new global::System.Drawing.Size(595, 136);
			this.pn_mappingAreaSetting.TabIndex = 38;
			this.ckb_mapAreaManualSet.AutoSize = true;
			this.ckb_mapAreaManualSet.ForeColor = global::System.Drawing.Color.White;
			this.ckb_mapAreaManualSet.Location = new global::System.Drawing.Point(262, 43);
			this.ckb_mapAreaManualSet.Name = "ckb_mapAreaManualSet";
			this.ckb_mapAreaManualSet.Size = new global::System.Drawing.Size(103, 15);
			this.ckb_mapAreaManualSet.TabIndex = 70;
			this.ckb_mapAreaManualSet.Text = "Manual Setting";
			this.ckb_mapAreaManualSet.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_mapAreaManualSet.UseCustomForeColor = true;
			this.ckb_mapAreaManualSet.UseSelectable = true;
			this.ckb_mapAreaManualSet.CheckedChanged += new global::System.EventHandler(this.ckb_mapAreaManualSet_CheckedChanged);
			this.ckb_pointMapping.AutoSize = true;
			this.ckb_pointMapping.ForeColor = global::System.Drawing.Color.White;
			this.ckb_pointMapping.Location = new global::System.Drawing.Point(154, 43);
			this.ckb_pointMapping.Name = "ckb_pointMapping";
			this.ckb_pointMapping.Size = new global::System.Drawing.Size(102, 15);
			this.ckb_pointMapping.TabIndex = 69;
			this.ckb_pointMapping.Text = "Point Mapping";
			this.ckb_pointMapping.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_pointMapping.UseCustomForeColor = true;
			this.ckb_pointMapping.UseSelectable = true;
			this.btn_captureOpticalImage.BackColor = global::System.Drawing.Color.Transparent;
			this.btn_captureOpticalImage.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
			this.btn_captureOpticalImage.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(40, 40, 40);
			this.btn_captureOpticalImage.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn_captureOpticalImage.ForeColor = global::System.Drawing.Color.White;
			this.btn_captureOpticalImage.Location = new global::System.Drawing.Point(399, 37);
			this.btn_captureOpticalImage.Name = "btn_captureOpticalImage";
			this.btn_captureOpticalImage.Size = new global::System.Drawing.Size(191, 26);
			this.btn_captureOpticalImage.TabIndex = 67;
			this.btn_captureOpticalImage.Text = "Capture Optical Image";
			this.btn_captureOpticalImage.UseVisualStyleBackColor = false;
			this.btn_captureOpticalImage.Click += new global::System.EventHandler(this.btn_captureOpticalImage_Click);
			this.panel72.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel72.Controls.Add(this.panel73);
			this.panel72.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel72.Location = new global::System.Drawing.Point(0, 30);
			this.panel72.Name = "panel72";
			this.panel72.Padding = new global::System.Windows.Forms.Padding(5, 0, 5, 0);
			this.panel72.Size = new global::System.Drawing.Size(595, 1);
			this.panel72.TabIndex = 31;
			this.panel73.BackColor = global::System.Drawing.Color.DimGray;
			this.panel73.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel73.Location = new global::System.Drawing.Point(5, 0);
			this.panel73.Name = "panel73";
			this.panel73.Size = new global::System.Drawing.Size(585, 1);
			this.panel73.TabIndex = 3;
			this.ckb_previewMapArea.AutoSize = true;
			this.ckb_previewMapArea.ForeColor = global::System.Drawing.Color.White;
			this.ckb_previewMapArea.Location = new global::System.Drawing.Point(6, 43);
			this.ckb_previewMapArea.Name = "ckb_previewMapArea";
			this.ckb_previewMapArea.Size = new global::System.Drawing.Size(142, 15);
			this.ckb_previewMapArea.TabIndex = 66;
			this.ckb_previewMapArea.Text = "Preview Mapping Area";
			this.ckb_previewMapArea.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.ckb_previewMapArea.UseCustomForeColor = true;
			this.ckb_previewMapArea.UseSelectable = true;
			this.ckb_previewMapArea.CheckedChanged += new global::System.EventHandler(this.ckb_previewMapArea_CheckedChanged);
			this.groupBox20.Controls.Add(this.label87);
			this.groupBox20.Controls.Add(this.tbx_mapStepZ);
			this.groupBox20.Controls.Add(this.label84);
			this.groupBox20.Controls.Add(this.tbx_mapStepXY);
			this.groupBox20.ForeColor = global::System.Drawing.Color.White;
			this.groupBox20.Location = new global::System.Drawing.Point(399, 75);
			this.groupBox20.Name = "groupBox20";
			this.groupBox20.Size = new global::System.Drawing.Size(191, 53);
			this.groupBox20.TabIndex = 65;
			this.groupBox20.TabStop = false;
			this.groupBox20.Text = "Step (㎛)";
			this.label87.AutoSize = true;
			this.label87.BackColor = global::System.Drawing.Color.Transparent;
			this.label87.Location = new global::System.Drawing.Point(106, 22);
			this.label87.Name = "label87";
			this.label87.Size = new global::System.Drawing.Size(16, 17);
			this.label87.TabIndex = 57;
			this.label87.Text = "Z";
			this.tbx_mapStepZ.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_mapStepZ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_mapStepZ.ForeColor = global::System.Drawing.Color.DarkGray;
			this.tbx_mapStepZ.Location = new global::System.Drawing.Point(128, 19);
			this.tbx_mapStepZ.Name = "tbx_mapStepZ";
			this.tbx_mapStepZ.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_mapStepZ.TabIndex = 58;
			this.tbx_mapStepZ.Text = "0.2";
			this.tbx_mapStepZ.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_mapStepZ.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_mapStepZ_KeyDown);
			this.label84.AutoSize = true;
			this.label84.BackColor = global::System.Drawing.Color.Transparent;
			this.label84.Location = new global::System.Drawing.Point(6, 22);
			this.label84.Name = "label84";
			this.label84.Size = new global::System.Drawing.Size(38, 17);
			this.label84.TabIndex = 55;
			this.label84.Text = "X / Y";
			this.tbx_mapStepXY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_mapStepXY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_mapStepXY.ForeColor = global::System.Drawing.Color.DarkGray;
			this.tbx_mapStepXY.Location = new global::System.Drawing.Point(50, 19);
			this.tbx_mapStepXY.Name = "tbx_mapStepXY";
			this.tbx_mapStepXY.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_mapStepXY.TabIndex = 56;
			this.tbx_mapStepXY.Text = "0.2";
			this.tbx_mapStepXY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_mapStepXY.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_mapStepXY_KeyDown);
			this.label26.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.label26.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label26.ForeColor = global::System.Drawing.Color.White;
			this.label26.Location = new global::System.Drawing.Point(0, 5);
			this.label26.Name = "label26";
			this.label26.Size = new global::System.Drawing.Size(595, 25);
			this.label26.TabIndex = 30;
			this.label26.Text = " Mapping Area Setting";
			this.label26.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.groupBox12.Controls.Add(this.label81);
			this.groupBox12.Controls.Add(this.tbx_mapSizeX);
			this.groupBox12.Controls.Add(this.label82);
			this.groupBox12.Controls.Add(this.label83);
			this.groupBox12.Controls.Add(this.tbx_mapSizeZ);
			this.groupBox12.Controls.Add(this.tbx_mapSizeY);
			this.groupBox12.ForeColor = global::System.Drawing.Color.White;
			this.groupBox12.Location = new global::System.Drawing.Point(141, 75);
			this.groupBox12.Name = "groupBox12";
			this.groupBox12.Size = new global::System.Drawing.Size(252, 53);
			this.groupBox12.TabIndex = 64;
			this.groupBox12.TabStop = false;
			this.groupBox12.Text = "Size";
			this.label81.AutoSize = true;
			this.label81.BackColor = global::System.Drawing.Color.Transparent;
			this.label81.Location = new global::System.Drawing.Point(6, 22);
			this.label81.Name = "label81";
			this.label81.Size = new global::System.Drawing.Size(16, 17);
			this.label81.TabIndex = 50;
			this.label81.Text = "X";
			this.tbx_mapSizeX.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_mapSizeX.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_mapSizeX.ForeColor = global::System.Drawing.Color.DarkGray;
			this.tbx_mapSizeX.Location = new global::System.Drawing.Point(28, 19);
			this.tbx_mapSizeX.Name = "tbx_mapSizeX";
			this.tbx_mapSizeX.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_mapSizeX.TabIndex = 49;
			this.tbx_mapSizeX.Text = "2";
			this.tbx_mapSizeX.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_mapSizeX.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_mapSizeX_KeyDown);
			this.label82.AutoSize = true;
			this.label82.BackColor = global::System.Drawing.Color.Transparent;
			this.label82.Location = new global::System.Drawing.Point(84, 22);
			this.label82.Name = "label82";
			this.label82.Size = new global::System.Drawing.Size(15, 17);
			this.label82.TabIndex = 51;
			this.label82.Text = "Y";
			this.label83.AutoSize = true;
			this.label83.BackColor = global::System.Drawing.Color.Transparent;
			this.label83.Location = new global::System.Drawing.Point(161, 22);
			this.label83.Name = "label83";
			this.label83.Size = new global::System.Drawing.Size(16, 17);
			this.label83.TabIndex = 52;
			this.label83.Text = "Z";
			this.tbx_mapSizeZ.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_mapSizeZ.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_mapSizeZ.ForeColor = global::System.Drawing.Color.DarkGray;
			this.tbx_mapSizeZ.Location = new global::System.Drawing.Point(183, 19);
			this.tbx_mapSizeZ.Name = "tbx_mapSizeZ";
			this.tbx_mapSizeZ.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_mapSizeZ.TabIndex = 54;
			this.tbx_mapSizeZ.Text = "1";
			this.tbx_mapSizeZ.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_mapSizeZ.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_mapSizeZ_KeyDown);
			this.tbx_mapSizeY.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.tbx_mapSizeY.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.tbx_mapSizeY.ForeColor = global::System.Drawing.Color.DarkGray;
			this.tbx_mapSizeY.Location = new global::System.Drawing.Point(105, 19);
			this.tbx_mapSizeY.Name = "tbx_mapSizeY";
			this.tbx_mapSizeY.Size = new global::System.Drawing.Size(50, 25);
			this.tbx_mapSizeY.TabIndex = 53;
			this.tbx_mapSizeY.Text = "2";
			this.tbx_mapSizeY.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.tbx_mapSizeY.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbx_mapSizeY_KeyDown);
			this.groupBox23.Controls.Add(this.rbtn_map3Axis);
			this.groupBox23.Controls.Add(this.rbtn_map2Axis);
			this.groupBox23.ForeColor = global::System.Drawing.Color.White;
			this.groupBox23.Location = new global::System.Drawing.Point(6, 75);
			this.groupBox23.Name = "groupBox23";
			this.groupBox23.Size = new global::System.Drawing.Size(129, 53);
			this.groupBox23.TabIndex = 63;
			this.groupBox23.TabStop = false;
			this.groupBox23.Text = "Axis";
			this.rbtn_map3Axis.AutoSize = true;
			this.rbtn_map3Axis.Location = new global::System.Drawing.Point(65, 24);
			this.rbtn_map3Axis.Name = "rbtn_map3Axis";
			this.rbtn_map3Axis.Size = new global::System.Drawing.Size(54, 15);
			this.rbtn_map3Axis.TabIndex = 2;
			this.rbtn_map3Axis.Text = "3 Axis";
			this.rbtn_map3Axis.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_map3Axis.UseCustomForeColor = true;
			this.rbtn_map3Axis.UseSelectable = true;
			this.rbtn_map3Axis.CheckedChanged += new global::System.EventHandler(this.rbtn_map3Axis_CheckedChanged);
			this.rbtn_map2Axis.AutoSize = true;
			this.rbtn_map2Axis.Checked = true;
			this.rbtn_map2Axis.Location = new global::System.Drawing.Point(6, 24);
			this.rbtn_map2Axis.Name = "rbtn_map2Axis";
			this.rbtn_map2Axis.Size = new global::System.Drawing.Size(54, 15);
			this.rbtn_map2Axis.TabIndex = 1;
			this.rbtn_map2Axis.TabStop = true;
			this.rbtn_map2Axis.Text = "2 Axis";
			this.rbtn_map2Axis.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.rbtn_map2Axis.UseCustomForeColor = true;
			this.rbtn_map2Axis.UseSelectable = true;
			this.rbtn_map2Axis.CheckedChanged += new global::System.EventHandler(this.rbtn_map2Axis_CheckedChanged);
			this.panel70.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel70.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel70.Location = new global::System.Drawing.Point(149, 3);
			this.panel70.Name = "panel70";
			this.panel70.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel70.Size = new global::System.Drawing.Size(5, 136);
			this.panel70.TabIndex = 37;
			this.panel68.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel68.Controls.Add(this.panel69);
			this.panel68.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel68.Location = new global::System.Drawing.Point(148, 3);
			this.panel68.Name = "panel68";
			this.panel68.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel68.Size = new global::System.Drawing.Size(1, 136);
			this.panel68.TabIndex = 36;
			this.panel69.BackColor = global::System.Drawing.Color.DimGray;
			this.panel69.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel69.Location = new global::System.Drawing.Point(0, 5);
			this.panel69.Name = "panel69";
			this.panel69.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel69.Size = new global::System.Drawing.Size(1, 126);
			this.panel69.TabIndex = 3;
			this.panel67.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel67.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel67.Location = new global::System.Drawing.Point(143, 3);
			this.panel67.Name = "panel67";
			this.panel67.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel67.Size = new global::System.Drawing.Size(5, 136);
			this.panel67.TabIndex = 35;
			this.panel66.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel66.Controls.Add(this.lb_mapDurationTime);
			this.panel66.Controls.Add(this.tile_mapStart);
			this.panel66.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel66.Location = new global::System.Drawing.Point(3, 3);
			this.panel66.Name = "panel66";
			this.panel66.Padding = new global::System.Windows.Forms.Padding(0, 5, 0, 5);
			this.panel66.Size = new global::System.Drawing.Size(140, 136);
			this.panel66.TabIndex = 3;
			this.lb_mapDurationTime.BackColor = global::System.Drawing.Color.Transparent;
			this.lb_mapDurationTime.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lb_mapDurationTime.ForeColor = global::System.Drawing.Color.DarkGray;
			this.lb_mapDurationTime.Location = new global::System.Drawing.Point(0, 71);
			this.lb_mapDurationTime.Name = "lb_mapDurationTime";
			this.lb_mapDurationTime.Size = new global::System.Drawing.Size(140, 60);
			this.lb_mapDurationTime.TabIndex = 29;
			this.lb_mapDurationTime.Text = "...";
			this.lb_mapDurationTime.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.tile_mapStart.ActiveControl = null;
			this.tile_mapStart.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			this.tile_mapStart.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.tile_mapStart.Location = new global::System.Drawing.Point(0, 5);
			this.tile_mapStart.Name = "tile_mapStart";
			this.tile_mapStart.Size = new global::System.Drawing.Size(140, 60);
			this.tile_mapStart.TabIndex = 28;
			this.tile_mapStart.Text = "Start Mapping";
			this.tile_mapStart.TileTextFontWeight = global::MetroFramework.MetroTileTextWeight.Regular;
			this.tile_mapStart.UseCustomBackColor = true;
			this.tile_mapStart.UseCustomForeColor = true;
			this.tile_mapStart.UseSelectable = true;
			this.tile_mapStart.Click += new global::System.EventHandler(this.tile_mapStart_Click);
			this.panel3.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel3.Controls.Add(this.cbx_ndFilter);
			this.panel3.Controls.Add(this.numUpDown_ndFilter);
			this.panel3.Controls.Add(this.label5);
			this.panel3.Controls.Add(this.cbx_beamSplitter);
			this.panel3.Controls.Add(this.label65);
			this.panel3.Controls.Add(this.label64);
			this.panel3.Controls.Add(this.cbx_laserFilter);
			this.panel3.Controls.Add(this.label14);
			this.panel3.Controls.Add(this.label15);
			this.panel3.Controls.Add(this.label16);
			this.panel3.Controls.Add(this.cbx_pinHole);
			this.panel3.Controls.Add(this.label62);
			this.panel3.Controls.Add(this.label59);
			this.panel3.Controls.Add(this.lb_temperature);
			this.panel3.Controls.Add(this.label60);
			this.panel3.Controls.Add(this.btn_motorIndicator);
			this.panel3.Controls.Add(this.btn_stageIndicator);
			this.panel3.Controls.Add(this.btn_imageCcdIndicator);
			this.panel3.Controls.Add(this.btn_spectroCcdIndicator);
			this.panel3.Controls.Add(this.pbar_progress);
			this.panel3.Controls.Add(this.lb_status);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel3.ForeColor = global::System.Drawing.Color.DarkGray;
			this.panel3.Location = new global::System.Drawing.Point(0, 1007);
			this.panel3.Name = "panel3";
			this.panel3.Padding = new global::System.Windows.Forms.Padding(1);
			this.panel3.Size = new global::System.Drawing.Size(1924, 30);
			this.panel3.TabIndex = 8;
			this.cbx_ndFilter.Enabled = false;
			this.cbx_ndFilter.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_ndFilter.ForeColor = global::System.Drawing.Color.White;
			this.cbx_ndFilter.FormattingEnabled = true;
			this.cbx_ndFilter.ItemHeight = 19;
			this.cbx_ndFilter.Location = new global::System.Drawing.Point(1405, 2);
			this.cbx_ndFilter.Name = "cbx_ndFilter";
			this.cbx_ndFilter.Size = new global::System.Drawing.Size(75, 25);
			this.cbx_ndFilter.TabIndex = 80;
			this.cbx_ndFilter.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_ndFilter.UseCustomForeColor = true;
			this.cbx_ndFilter.UseSelectable = true;
			this.cbx_ndFilter.Visible = false;
			this.cbx_ndFilter.SelectedIndexChanged += new global::System.EventHandler(this.cbx_ndFilter_SelectedIndexChanged);
			this.numUpDown_ndFilter.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.numUpDown_ndFilter.DecimalPlaces = 2;
			this.numUpDown_ndFilter.ForeColor = global::System.Drawing.Color.White;
			this.numUpDown_ndFilter.Increment = new decimal(new int[]
			{
				1,
				0,
				0,
				131072
			});
			this.numUpDown_ndFilter.Location = new global::System.Drawing.Point(850, 2);
			this.numUpDown_ndFilter.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.numUpDown_ndFilter.Name = "numUpDown_ndFilter";
			this.numUpDown_ndFilter.Size = new global::System.Drawing.Size(75, 25);
			this.numUpDown_ndFilter.TabIndex = 79;
			this.numUpDown_ndFilter.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.numUpDown_ndFilter.Value = new decimal(new int[]
			{
				9999,
				0,
				0,
				131072
			});
			this.numUpDown_ndFilter.Visible = false;
			this.numUpDown_ndFilter.ValueChanged += new global::System.EventHandler(this.numUpDown_ndFilter_ValueChanged);
			this.label5.AutoSize = true;
			this.label5.ForeColor = global::System.Drawing.Color.White;
			this.label5.Location = new global::System.Drawing.Point(1164, 6);
			this.label5.Name = "label5";
			this.label5.Size = new global::System.Drawing.Size(87, 17);
			this.label5.TabIndex = 39;
			this.label5.Text = "Beam Splitter";
			this.cbx_beamSplitter.Enabled = false;
			this.cbx_beamSplitter.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_beamSplitter.ForeColor = global::System.Drawing.Color.White;
			this.cbx_beamSplitter.FormattingEnabled = true;
			this.cbx_beamSplitter.ItemHeight = 19;
			this.cbx_beamSplitter.Items.AddRange(new object[]
			{
				"Image",
				"Signal"
			});
			this.cbx_beamSplitter.Location = new global::System.Drawing.Point(1257, 2);
			this.cbx_beamSplitter.Name = "cbx_beamSplitter";
			this.cbx_beamSplitter.Size = new global::System.Drawing.Size(98, 25);
			this.cbx_beamSplitter.TabIndex = 37;
			this.cbx_beamSplitter.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_beamSplitter.UseCustomForeColor = true;
			this.cbx_beamSplitter.UseSelectable = true;
			this.cbx_beamSplitter.SelectedIndexChanged += new global::System.EventHandler(this.cbx_beamSplitter_SelectedIndexChanged);
			this.label65.AutoSize = true;
			this.label65.ForeColor = global::System.Drawing.Color.White;
			this.label65.Location = new global::System.Drawing.Point(963, 6);
			this.label65.Name = "label65";
			this.label65.Size = new global::System.Drawing.Size(72, 17);
			this.label65.TabIndex = 38;
			this.label65.Text = "Laser Filter";
			this.label64.AutoSize = true;
			this.label64.ForeColor = global::System.Drawing.Color.White;
			this.label64.Location = new global::System.Drawing.Point(784, 6);
			this.label64.Name = "label64";
			this.label64.Size = new global::System.Drawing.Size(60, 17);
			this.label64.TabIndex = 37;
			this.label64.Text = "ND Filter";
			this.cbx_laserFilter.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_laserFilter.ForeColor = global::System.Drawing.Color.White;
			this.cbx_laserFilter.FormattingEnabled = true;
			this.cbx_laserFilter.ItemHeight = 19;
			this.cbx_laserFilter.Location = new global::System.Drawing.Point(1041, 2);
			this.cbx_laserFilter.Name = "cbx_laserFilter";
			this.cbx_laserFilter.Size = new global::System.Drawing.Size(73, 25);
			this.cbx_laserFilter.TabIndex = 36;
			this.cbx_laserFilter.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_laserFilter.UseCustomForeColor = true;
			this.cbx_laserFilter.UseSelectable = true;
			this.cbx_laserFilter.SelectedIndexChanged += new global::System.EventHandler(this.cbx_laserFilter_SelectedIndexChanged);
			this.label14.AutoSize = true;
			this.label14.ForeColor = global::System.Drawing.Color.White;
			this.label14.Location = new global::System.Drawing.Point(1120, 6);
			this.label14.Name = "label14";
			this.label14.Size = new global::System.Drawing.Size(21, 17);
			this.label14.TabIndex = 4;
			this.label14.Text = "㎚";
			this.label15.AutoSize = true;
			this.label15.ForeColor = global::System.Drawing.Color.White;
			this.label15.Location = new global::System.Drawing.Point(931, 6);
			this.label15.Name = "label15";
			this.label15.Size = new global::System.Drawing.Size(19, 17);
			this.label15.TabIndex = 3;
			this.label15.Text = "%";
			this.label16.AutoSize = true;
			this.label16.ForeColor = global::System.Drawing.Color.White;
			this.label16.Location = new global::System.Drawing.Point(744, 6);
			this.label16.Name = "label16";
			this.label16.Size = new global::System.Drawing.Size(21, 17);
			this.label16.TabIndex = 2;
			this.label16.Text = "㎛";
			this.cbx_pinHole.Enabled = false;
			this.cbx_pinHole.FontSize = global::MetroFramework.MetroComboBoxSize.Small;
			this.cbx_pinHole.ForeColor = global::System.Drawing.Color.White;
			this.cbx_pinHole.FormattingEnabled = true;
			this.cbx_pinHole.ItemHeight = 19;
			this.cbx_pinHole.Location = new global::System.Drawing.Point(665, 2);
			this.cbx_pinHole.Name = "cbx_pinHole";
			this.cbx_pinHole.Size = new global::System.Drawing.Size(73, 25);
			this.cbx_pinHole.TabIndex = 34;
			this.cbx_pinHole.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.cbx_pinHole.UseCustomForeColor = true;
			this.cbx_pinHole.UseSelectable = true;
			this.cbx_pinHole.SelectedIndexChanged += new global::System.EventHandler(this.cbx_pinHole_SelectedIndexChanged);
			this.label62.AutoSize = true;
			this.label62.ForeColor = global::System.Drawing.Color.White;
			this.label62.Location = new global::System.Drawing.Point(601, 6);
			this.label62.Name = "label62";
			this.label62.Size = new global::System.Drawing.Size(58, 17);
			this.label62.TabIndex = 34;
			this.label62.Text = "Pin Hole";
			this.label59.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.label59.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.label59.ForeColor = global::System.Drawing.Color.White;
			this.label59.Location = new global::System.Drawing.Point(1594, 1);
			this.label59.Name = "label59";
			this.label59.Size = new global::System.Drawing.Size(96, 28);
			this.label59.TabIndex = 12;
			this.label59.Text = "Temperature : ";
			this.label59.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lb_temperature.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lb_temperature.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_temperature.ForeColor = global::System.Drawing.Color.Green;
			this.lb_temperature.Location = new global::System.Drawing.Point(1690, 1);
			this.lb_temperature.Name = "lb_temperature";
			this.lb_temperature.Size = new global::System.Drawing.Size(30, 28);
			this.lb_temperature.TabIndex = 11;
			this.lb_temperature.Text = "...";
			this.lb_temperature.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label60.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.label60.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.label60.ForeColor = global::System.Drawing.Color.White;
			this.label60.Location = new global::System.Drawing.Point(1720, 1);
			this.label60.Name = "label60";
			this.label60.Size = new global::System.Drawing.Size(53, 28);
			this.label60.TabIndex = 10;
			this.label60.Text = "℃";
			this.label60.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn_motorIndicator.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_motorIndicator.Enabled = false;
			this.btn_motorIndicator.ForeColor = global::System.Drawing.Color.White;
			this.btn_motorIndicator.Location = new global::System.Drawing.Point(386, 8);
			this.btn_motorIndicator.Name = "btn_motorIndicator";
			this.btn_motorIndicator.Size = new global::System.Drawing.Size(30, 15);
			this.btn_motorIndicator.TabIndex = 7;
			this.btn_motorIndicator.UseVisualStyleBackColor = false;
			this.btn_stageIndicator.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_stageIndicator.Enabled = false;
			this.btn_stageIndicator.ForeColor = global::System.Drawing.Color.White;
			this.btn_stageIndicator.Location = new global::System.Drawing.Point(350, 8);
			this.btn_stageIndicator.Name = "btn_stageIndicator";
			this.btn_stageIndicator.Size = new global::System.Drawing.Size(30, 15);
			this.btn_stageIndicator.TabIndex = 6;
			this.btn_stageIndicator.UseVisualStyleBackColor = false;
			this.btn_imageCcdIndicator.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_imageCcdIndicator.Enabled = false;
			this.btn_imageCcdIndicator.ForeColor = global::System.Drawing.Color.White;
			this.btn_imageCcdIndicator.Location = new global::System.Drawing.Point(314, 8);
			this.btn_imageCcdIndicator.Name = "btn_imageCcdIndicator";
			this.btn_imageCcdIndicator.Size = new global::System.Drawing.Size(30, 15);
			this.btn_imageCcdIndicator.TabIndex = 5;
			this.btn_imageCcdIndicator.UseVisualStyleBackColor = false;
			this.btn_spectroCcdIndicator.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.btn_spectroCcdIndicator.Enabled = false;
			this.btn_spectroCcdIndicator.ForeColor = global::System.Drawing.Color.White;
			this.btn_spectroCcdIndicator.Location = new global::System.Drawing.Point(278, 8);
			this.btn_spectroCcdIndicator.Name = "btn_spectroCcdIndicator";
			this.btn_spectroCcdIndicator.Size = new global::System.Drawing.Size(30, 15);
			this.btn_spectroCcdIndicator.TabIndex = 4;
			this.btn_spectroCcdIndicator.UseVisualStyleBackColor = false;
			this.pbar_progress.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.pbar_progress.HideProgressText = false;
			this.pbar_progress.Location = new global::System.Drawing.Point(1773, 1);
			this.pbar_progress.Name = "pbar_progress";
			this.pbar_progress.Size = new global::System.Drawing.Size(150, 28);
			this.pbar_progress.TabIndex = 1;
			this.pbar_progress.Theme = global::MetroFramework.MetroThemeStyle.Light;
			this.lb_status.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lb_status.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_status.ForeColor = global::System.Drawing.Color.White;
			this.lb_status.Location = new global::System.Drawing.Point(1, 1);
			this.lb_status.Name = "lb_status";
			this.lb_status.Size = new global::System.Drawing.Size(271, 28);
			this.lb_status.TabIndex = 0;
			this.lb_status.Text = "Status";
			this.lb_status.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.contextMenuStrip_chart.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.removeCosmicrayToolStripMenuItem
			});
			this.contextMenuStrip_chart.Name = "contextMenuStrip_chart";
			this.contextMenuStrip_chart.Size = new global::System.Drawing.Size(178, 26);
			this.removeCosmicrayToolStripMenuItem.Name = "removeCosmicrayToolStripMenuItem";
			this.removeCosmicrayToolStripMenuItem.Size = new global::System.Drawing.Size(177, 22);
			this.removeCosmicrayToolStripMenuItem.Text = "Remove Cosmicray";
			this.removeCosmicrayToolStripMenuItem.Click += new global::System.EventHandler(this.removeCosmicrayToolStripMenuItem_Click);
			this.contextMenuStrip_xAxis.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.xAxisUnitToolStripMenuItem
			});
			this.contextMenuStrip_xAxis.Name = "contextMenuStrip_xAxis";
			this.contextMenuStrip_xAxis.Size = new global::System.Drawing.Size(134, 26);
			this.xAxisUnitToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripComboBox_xAxisUnit
			});
			this.xAxisUnitToolStripMenuItem.Name = "xAxisUnitToolStripMenuItem";
			this.xAxisUnitToolStripMenuItem.Size = new global::System.Drawing.Size(133, 22);
			this.xAxisUnitToolStripMenuItem.Text = "X Axis Unit";
			this.xAxisUnitToolStripMenuItem.Click += new global::System.EventHandler(this.xAxisUnitToolStripMenuItem_Click);
			this.toolStripComboBox_xAxisUnit.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.toolStripComboBox_xAxisUnit.DropDownWidth = 130;
			this.toolStripComboBox_xAxisUnit.Items.AddRange(new object[]
			{
				"Wavelength (nm)",
				"Raman Shift (cm-1)"
			});
			this.toolStripComboBox_xAxisUnit.Name = "toolStripComboBox_xAxisUnit";
			this.toolStripComboBox_xAxisUnit.Size = new global::System.Drawing.Size(130, 23);
			this.toolStripComboBox_xAxisUnit.SelectedIndexChanged += new global::System.EventHandler(this.toolStripComboBox_xAxisUnit_SelectedIndexChanged);
			this.timer_stagePosCheck.Tick += new global::System.EventHandler(this.timer_stagePosCheck_Tick);
			this.timer_ccdTempCheck.Tick += new global::System.EventHandler(this.timer_ccdTempCheck_Tick);
			this.timer_record.Tick += new global::System.EventHandler(this.timer_record_Tick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.FromArgb(0, 122, 204);
			base.ClientSize = new global::System.Drawing.Size(1924, 1061);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MainForm";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "RAON-Spec";
			base.Activated += new global::System.EventHandler(this.MainForm_Activated);
			base.Deactivate += new global::System.EventHandler(this.MainForm_Deactivate);
			base.Load += new global::System.EventHandler(this.MainForm_Load);
			base.SizeChanged += new global::System.EventHandler(this.MainForm_SizeChanged);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			this.tabControl_mainArea.ResumeLayout(false);
			this.metroTabPage4.ResumeLayout(false);
			this.panel90.ResumeLayout(false);
			this.tabControl_chartArea.ResumeLayout(false);
			this.metroTabPage2.ResumeLayout(false);
			this.panel12.ResumeLayout(false);
			this.panel13.ResumeLayout(false);
			this.panel13.PerformLayout();
			this.pn_spectrumTool.ResumeLayout(false);
			this.pn_spectrumTool.PerformLayout();
			this.panel17.ResumeLayout(false);
			this.panel19.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_backSubPolyOrder).EndInit();
			this.panel23.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_peakCount).EndInit();
			this.pn_spectrumAnalysis.ResumeLayout(false);
			this.metroTabControl4.ResumeLayout(false);
			this.metroTabPage7.ResumeLayout(false);
			this.panel25.ResumeLayout(false);
			this.metroTabControl5.ResumeLayout(false);
			this.metroTabPage10.ResumeLayout(false);
			this.metroTabPage11.ResumeLayout(false);
			this.panel27.ResumeLayout(false);
			this.metroTabPage12.ResumeLayout(false);
			this.panel28.ResumeLayout(false);
			this.pn_spectrumAcquisition.ResumeLayout(false);
			this.panel92.ResumeLayout(false);
			this.panel91.ResumeLayout(false);
			this.panel94.ResumeLayout(false);
			this.panel98.ResumeLayout(false);
			this.panel56.ResumeLayout(false);
			this.panel56.PerformLayout();
			this.panel101.ResumeLayout(false);
			this.tabControl_stageLensControl.ResumeLayout(false);
			this.tabPage_lensCalibration.ResumeLayout(false);
			this.tabPage_lensCalibration.PerformLayout();
			this.tabPage_stageControl.ResumeLayout(false);
			this.tabPage_stageControl.PerformLayout();
			this.panel104.ResumeLayout(false);
			this.pn_opticalImageAcquisition.ResumeLayout(false);
			this.pn_opticalImageAcquisition.PerformLayout();
			this.panel99.ResumeLayout(false);
			this.panel95.ResumeLayout(false);
			this.panel102.ResumeLayout(false);
			this.panel114.ResumeLayout(false);
			this.panel114.PerformLayout();
			this.panel116.ResumeLayout(false);
			this.panel115.ResumeLayout(false);
			this.panel115.PerformLayout();
			this.panel16.ResumeLayout(false);
			this.panel16.PerformLayout();
			this.metroTabPage9.ResumeLayout(false);
			this.panel119.ResumeLayout(false);
			this.tableLayoutPanel1.ResumeLayout(false);
			this.panel120.ResumeLayout(false);
			this.panel121.ResumeLayout(false);
			this.panel121.PerformLayout();
			this.panel122.ResumeLayout(false);
			this.panel123.ResumeLayout(false);
			this.metroTabControl1.ResumeLayout(false);
			this.metroTabPage5.ResumeLayout(false);
			this.panel125.ResumeLayout(false);
			this.panel29.ResumeLayout(false);
			this.panel141.ResumeLayout(false);
			this.panel141.PerformLayout();
			this.panel151.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_mapBackSubPolyOrder).EndInit();
			this.panel156.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_mapPeakCount).EndInit();
			this.panel118.ResumeLayout(false);
			this.panel133.ResumeLayout(false);
			this.metroTabControl3.ResumeLayout(false);
			this.tabPage_roiList.ResumeLayout(false);
			this.pn_roiList.ResumeLayout(false);
			this.pn_stackViewScale.ResumeLayout(false);
			this.pn_stackViewScale.PerformLayout();
			this.metroTabControl2.ResumeLayout(false);
			this.metroTabPage6.ResumeLayout(false);
			this.panel128.ResumeLayout(false);
			this.panel128.PerformLayout();
			this.panel129.ResumeLayout(false);
			this.panel131.ResumeLayout(false);
			this.panel131.PerformLayout();
			this.tabControl_menuList.ResumeLayout(false);
			this.tabPage_fileMenu.ResumeLayout(false);
			this.tabPage_fileMenu.PerformLayout();
			this.panel49.ResumeLayout(false);
			this.panel15.ResumeLayout(false);
			this.panel15.PerformLayout();
			this.panel46.ResumeLayout(false);
			this.panel10.ResumeLayout(false);
			this.panel53.ResumeLayout(false);
			this.tabPage_spectrographSetup.ResumeLayout(false);
			this.panel34.ResumeLayout(false);
			this.pn_scanning.ResumeLayout(false);
			this.pn_scanning.PerformLayout();
			this.panel31.ResumeLayout(false);
			this.panel79.ResumeLayout(false);
			this.pn_xCalibration.ResumeLayout(false);
			this.pn_xCalibration.PerformLayout();
			this.panel83.ResumeLayout(false);
			this.panel83.PerformLayout();
			this.panel37.ResumeLayout(false);
			this.panel86.ResumeLayout(false);
			this.panel64.ResumeLayout(false);
			this.panel60.ResumeLayout(false);
			this.pn_manualCalibration.ResumeLayout(false);
			this.pn_manualCalibration.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grid_calibrationValues).EndInit();
			this.panel57.ResumeLayout(false);
			this.tabPage_mapping.ResumeLayout(false);
			this.panel148.ResumeLayout(false);
			this.pn_mappingRoiColorSetting.ResumeLayout(false);
			this.pn_mappingRoiColorSetting.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_intensityMax).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_intensityMin).EndInit();
			this.panel143.ResumeLayout(false);
			this.panel138.ResumeLayout(false);
			this.pn_mappingDataSetting.ResumeLayout(false);
			this.pn_mappingDataSetting.PerformLayout();
			this.panel135.ResumeLayout(false);
			this.panel75.ResumeLayout(false);
			this.pn_mappingAreaSetting.ResumeLayout(false);
			this.pn_mappingAreaSetting.PerformLayout();
			this.panel72.ResumeLayout(false);
			this.groupBox20.ResumeLayout(false);
			this.groupBox20.PerformLayout();
			this.groupBox12.ResumeLayout(false);
			this.groupBox12.PerformLayout();
			this.groupBox23.ResumeLayout(false);
			this.groupBox23.PerformLayout();
			this.panel68.ResumeLayout(false);
			this.panel66.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUpDown_ndFilter).EndInit();
			this.contextMenuStrip_chart.ResumeLayout(false);
			this.contextMenuStrip_xAxis.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040002DB RID: 731
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040002DC RID: 732
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040002DD RID: 733
		private global::System.Windows.Forms.Button btn_minimize;

		// Token: 0x040002DE RID: 734
		private global::System.Windows.Forms.Button btn_exit;

		// Token: 0x040002DF RID: 735
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040002E0 RID: 736
		private global::System.Windows.Forms.Panel panel4;

		// Token: 0x040002E1 RID: 737
		private global::MetroFramework.Controls.MetroTabControl tabControl_mainArea;

		// Token: 0x040002E2 RID: 738
		private global::MetroFramework.Controls.MetroTabPage metroTabPage4;

		// Token: 0x040002E3 RID: 739
		private global::MetroFramework.Controls.MetroTabPage metroTabPage9;

		// Token: 0x040002E4 RID: 740
		private global::MetroFramework.Controls.MetroTabControl tabControl_menuList;

		// Token: 0x040002E5 RID: 741
		private global::MetroFramework.Controls.MetroTabPage tabPage_fileMenu;

		// Token: 0x040002E6 RID: 742
		private global::MetroFramework.Controls.MetroTabPage tabPage_spectroCcdControl;

		// Token: 0x040002E7 RID: 743
		private global::MetroFramework.Controls.MetroTabPage tabPage_imageCcdControl;

		// Token: 0x040002E8 RID: 744
		private global::MetroFramework.Controls.MetroTabPage tabPage_spectrographSetup;

		// Token: 0x040002E9 RID: 745
		private global::MetroFramework.Controls.MetroTabPage tabPage_mapping;

		// Token: 0x040002EA RID: 746
		private global::System.Windows.Forms.Panel panel3;

		// Token: 0x040002EB RID: 747
		private global::MetroFramework.Controls.MetroComboBox cbx_beamSplitter;

		// Token: 0x040002EC RID: 748
		private global::System.Windows.Forms.Label label65;

		// Token: 0x040002ED RID: 749
		private global::System.Windows.Forms.Label label64;

		// Token: 0x040002EE RID: 750
		private global::MetroFramework.Controls.MetroComboBox cbx_laserFilter;

		// Token: 0x040002EF RID: 751
		private global::System.Windows.Forms.Label label14;

		// Token: 0x040002F0 RID: 752
		private global::System.Windows.Forms.Label label15;

		// Token: 0x040002F1 RID: 753
		private global::System.Windows.Forms.Label label16;

		// Token: 0x040002F2 RID: 754
		private global::MetroFramework.Controls.MetroComboBox cbx_pinHole;

		// Token: 0x040002F3 RID: 755
		private global::System.Windows.Forms.Label label62;

		// Token: 0x040002F4 RID: 756
		private global::System.Windows.Forms.Label label59;

		// Token: 0x040002F5 RID: 757
		private global::System.Windows.Forms.Label lb_temperature;

		// Token: 0x040002F6 RID: 758
		private global::System.Windows.Forms.Label label60;

		// Token: 0x040002F7 RID: 759
		private global::System.Windows.Forms.Button btn_motorIndicator;

		// Token: 0x040002F8 RID: 760
		private global::System.Windows.Forms.Button btn_stageIndicator;

		// Token: 0x040002F9 RID: 761
		private global::System.Windows.Forms.Button btn_imageCcdIndicator;

		// Token: 0x040002FA RID: 762
		private global::System.Windows.Forms.Button btn_spectroCcdIndicator;

		// Token: 0x040002FB RID: 763
		private global::MetroFramework.Controls.MetroProgressBar pbar_progress;

		// Token: 0x040002FC RID: 764
		private global::System.Windows.Forms.Label lb_status;

		// Token: 0x040002FD RID: 765
		private global::MetroFramework.Controls.MetroTile tile_fileOpen;

		// Token: 0x040002FE RID: 766
		private global::System.Windows.Forms.Panel pn_xCalibration;

		// Token: 0x040002FF RID: 767
		private global::MetroFramework.Controls.MetroComboBox cbx_currentGrating;

		// Token: 0x04000300 RID: 768
		private global::System.Windows.Forms.Panel panel64;

		// Token: 0x04000301 RID: 769
		private global::System.Windows.Forms.Panel panel65;

		// Token: 0x04000302 RID: 770
		private global::System.Windows.Forms.TextBox tbx_xCalibrationOffset;

		// Token: 0x04000303 RID: 771
		private global::System.Windows.Forms.Label label25;

		// Token: 0x04000304 RID: 772
		private global::System.Windows.Forms.Label label90;

		// Token: 0x04000305 RID: 773
		private global::System.Windows.Forms.Label label86;

		// Token: 0x04000306 RID: 774
		private global::System.Windows.Forms.Label label89;

		// Token: 0x04000307 RID: 775
		private global::System.Windows.Forms.Button btn_xCalibrate;

		// Token: 0x04000308 RID: 776
		private global::System.Windows.Forms.Label label88;

		// Token: 0x04000309 RID: 777
		private global::MetroFramework.Controls.MetroComboBox cbx_xCalibrationUnit;

		// Token: 0x0400030A RID: 778
		private global::System.Windows.Forms.TextBox tbx_xCalibrationCenter;

		// Token: 0x0400030B RID: 779
		private global::System.Windows.Forms.Button btn_xCalibrationReset;

		// Token: 0x0400030C RID: 780
		private global::System.Windows.Forms.Panel panel62;

		// Token: 0x0400030D RID: 781
		private global::System.Windows.Forms.Panel panel60;

		// Token: 0x0400030E RID: 782
		private global::System.Windows.Forms.Panel panel61;

		// Token: 0x0400030F RID: 783
		private global::System.Windows.Forms.Panel panel59;

		// Token: 0x04000310 RID: 784
		private global::System.Windows.Forms.Panel pn_manualCalibration;

		// Token: 0x04000311 RID: 785
		private global::System.Windows.Forms.Button btn_manualCalibrationReset;

		// Token: 0x04000312 RID: 786
		private global::System.Windows.Forms.Button btn_manualCalibrate;

		// Token: 0x04000313 RID: 787
		private global::MetroFramework.Controls.MetroComboBox cbx_calibrationOrder;

		// Token: 0x04000314 RID: 788
		private global::System.Windows.Forms.Label label45;

		// Token: 0x04000315 RID: 789
		private global::System.Windows.Forms.DataGridView grid_calibrationValues;

		// Token: 0x04000316 RID: 790
		private global::System.Windows.Forms.DataGridViewTextBoxColumn _N;

		// Token: 0x04000317 RID: 791
		private global::System.Windows.Forms.DataGridViewTextBoxColumn _Pixel;

		// Token: 0x04000318 RID: 792
		private global::System.Windows.Forms.DataGridViewTextBoxColumn _Wavelength;

		// Token: 0x04000319 RID: 793
		private global::System.Windows.Forms.Panel panel57;

		// Token: 0x0400031A RID: 794
		private global::System.Windows.Forms.Panel panel58;

		// Token: 0x0400031B RID: 795
		private global::System.Windows.Forms.Label label24;

		// Token: 0x0400031C RID: 796
		private global::System.Windows.Forms.Panel pn_mappingAreaSetting;

		// Token: 0x0400031D RID: 797
		private global::System.Windows.Forms.Button btn_captureOpticalImage;

		// Token: 0x0400031E RID: 798
		private global::System.Windows.Forms.Panel panel72;

		// Token: 0x0400031F RID: 799
		private global::System.Windows.Forms.Panel panel73;

		// Token: 0x04000320 RID: 800
		private global::MetroFramework.Controls.MetroCheckBox ckb_previewMapArea;

		// Token: 0x04000321 RID: 801
		private global::System.Windows.Forms.GroupBox groupBox20;

		// Token: 0x04000322 RID: 802
		private global::System.Windows.Forms.Label label87;

		// Token: 0x04000323 RID: 803
		private global::System.Windows.Forms.TextBox tbx_mapStepZ;

		// Token: 0x04000324 RID: 804
		private global::System.Windows.Forms.Label label84;

		// Token: 0x04000325 RID: 805
		private global::System.Windows.Forms.TextBox tbx_mapStepXY;

		// Token: 0x04000326 RID: 806
		private global::System.Windows.Forms.Label label26;

		// Token: 0x04000327 RID: 807
		private global::System.Windows.Forms.GroupBox groupBox12;

		// Token: 0x04000328 RID: 808
		private global::System.Windows.Forms.Label label81;

		// Token: 0x04000329 RID: 809
		private global::System.Windows.Forms.TextBox tbx_mapSizeX;

		// Token: 0x0400032A RID: 810
		private global::System.Windows.Forms.Label label82;

		// Token: 0x0400032B RID: 811
		private global::System.Windows.Forms.Label label83;

		// Token: 0x0400032C RID: 812
		private global::System.Windows.Forms.TextBox tbx_mapSizeZ;

		// Token: 0x0400032D RID: 813
		private global::System.Windows.Forms.TextBox tbx_mapSizeY;

		// Token: 0x0400032E RID: 814
		private global::System.Windows.Forms.GroupBox groupBox23;

		// Token: 0x0400032F RID: 815
		private global::MetroFramework.Controls.MetroRadioButton rbtn_map3Axis;

		// Token: 0x04000330 RID: 816
		private global::MetroFramework.Controls.MetroRadioButton rbtn_map2Axis;

		// Token: 0x04000331 RID: 817
		private global::System.Windows.Forms.Panel panel70;

		// Token: 0x04000332 RID: 818
		private global::System.Windows.Forms.Panel panel68;

		// Token: 0x04000333 RID: 819
		private global::System.Windows.Forms.Panel panel69;

		// Token: 0x04000334 RID: 820
		private global::System.Windows.Forms.Panel panel67;

		// Token: 0x04000335 RID: 821
		private global::System.Windows.Forms.Panel panel66;

		// Token: 0x04000336 RID: 822
		private global::System.Windows.Forms.Label lb_mapDurationTime;

		// Token: 0x04000337 RID: 823
		private global::MetroFramework.Controls.MetroTile tile_mapStart;

		// Token: 0x04000338 RID: 824
		private global::System.Windows.Forms.Panel panel92;

		// Token: 0x04000339 RID: 825
		private global::System.Windows.Forms.Panel panel93;

		// Token: 0x0400033A RID: 826
		private global::System.Windows.Forms.Panel panel91;

		// Token: 0x0400033B RID: 827
		private global::System.Windows.Forms.Panel panel94;

		// Token: 0x0400033C RID: 828
		private global::System.Windows.Forms.Panel panel90;

		// Token: 0x0400033D RID: 829
		private global::System.Windows.Forms.Panel panel78;

		// Token: 0x0400033E RID: 830
		private global::System.Windows.Forms.Panel panel79;

		// Token: 0x0400033F RID: 831
		private global::System.Windows.Forms.Panel panel80;

		// Token: 0x04000340 RID: 832
		private global::System.Windows.Forms.Panel panel81;

		// Token: 0x04000341 RID: 833
		private global::System.Windows.Forms.Panel panel77;

		// Token: 0x04000342 RID: 834
		private global::System.Windows.Forms.Panel panel75;

		// Token: 0x04000343 RID: 835
		private global::System.Windows.Forms.Panel panel76;

		// Token: 0x04000344 RID: 836
		private global::System.Windows.Forms.Panel panel74;

		// Token: 0x04000345 RID: 837
		private global::System.Windows.Forms.Panel panel102;

		// Token: 0x04000346 RID: 838
		private global::System.Windows.Forms.Panel panel95;

		// Token: 0x04000347 RID: 839
		private global::System.Windows.Forms.Panel panel97;

		// Token: 0x04000348 RID: 840
		private global::System.Windows.Forms.Panel panel101;

		// Token: 0x04000349 RID: 841
		private global::System.Windows.Forms.TextBox tbx_selectedLensStartY;

		// Token: 0x0400034A RID: 842
		private global::System.Windows.Forms.Label label47;

		// Token: 0x0400034B RID: 843
		private global::MetroFramework.Controls.MetroComboBox cbx_lensList;

		// Token: 0x0400034C RID: 844
		private global::System.Windows.Forms.TextBox tbx_newLensStartY;

		// Token: 0x0400034D RID: 845
		private global::System.Windows.Forms.Label label54;

		// Token: 0x0400034E RID: 846
		private global::System.Windows.Forms.TextBox tbx_selectedLensStartX;

		// Token: 0x0400034F RID: 847
		private global::System.Windows.Forms.TextBox tbx_newLensStartX;

		// Token: 0x04000350 RID: 848
		private global::System.Windows.Forms.Button btn_lensInfoSave;

		// Token: 0x04000351 RID: 849
		private global::System.Windows.Forms.Button btn_lensInfoApply;

		// Token: 0x04000352 RID: 850
		private global::System.Windows.Forms.Label label48;

		// Token: 0x04000353 RID: 851
		private global::System.Windows.Forms.TextBox tbx_selectedLensWidth;

		// Token: 0x04000354 RID: 852
		private global::System.Windows.Forms.Label label57;

		// Token: 0x04000355 RID: 853
		private global::System.Windows.Forms.TextBox tbx_selectedLensHeight;

		// Token: 0x04000356 RID: 854
		private global::System.Windows.Forms.Label label49;

		// Token: 0x04000357 RID: 855
		private global::System.Windows.Forms.TextBox tbx_newLensName;

		// Token: 0x04000358 RID: 856
		private global::System.Windows.Forms.TextBox tbx_newLensWidth;

		// Token: 0x04000359 RID: 857
		private global::System.Windows.Forms.TextBox tbx_newLensHeight;

		// Token: 0x0400035A RID: 858
		private global::System.Windows.Forms.Label label28;

		// Token: 0x0400035B RID: 859
		private global::System.Windows.Forms.TextBox tbx_targetLength;

		// Token: 0x0400035C RID: 860
		private global::System.Windows.Forms.Label label31;

		// Token: 0x0400035D RID: 861
		private global::System.Windows.Forms.Panel pn_opticalImageAcquisition;

		// Token: 0x0400035E RID: 862
		private global::System.Windows.Forms.Button btn_imageSnapshot;

		// Token: 0x0400035F RID: 863
		private global::MetroFramework.Controls.MetroCheckBox ckb_showLaserSpot;

		// Token: 0x04000360 RID: 864
		private global::System.Windows.Forms.Button btn_playImageCcd;

		// Token: 0x04000361 RID: 865
		private global::System.Windows.Forms.Panel panel99;

		// Token: 0x04000362 RID: 866
		private global::System.Windows.Forms.Panel panel100;

		// Token: 0x04000363 RID: 867
		private global::System.Windows.Forms.Panel panel98;

		// Token: 0x04000364 RID: 868
		private global::System.Windows.Forms.Panel panel114;

		// Token: 0x04000365 RID: 869
		private global::System.Windows.Forms.Panel pn_snapshotList;

		// Token: 0x04000366 RID: 870
		private global::System.Windows.Forms.Panel panel116;

		// Token: 0x04000367 RID: 871
		private global::System.Windows.Forms.Panel panel117;

		// Token: 0x04000368 RID: 872
		private global::System.Windows.Forms.Panel panel115;

		// Token: 0x04000369 RID: 873
		private global::System.Windows.Forms.Label label51;

		// Token: 0x0400036A RID: 874
		private global::System.Windows.Forms.Label label52;

		// Token: 0x0400036B RID: 875
		private global::System.Windows.Forms.Label label53;

		// Token: 0x0400036C RID: 876
		private global::System.Windows.Forms.TextBox tbx_stageXUnit;

		// Token: 0x0400036D RID: 877
		private global::System.Windows.Forms.TextBox tbx_stageYUnit;

		// Token: 0x0400036E RID: 878
		private global::System.Windows.Forms.TextBox tbx_stageZUnit;

		// Token: 0x0400036F RID: 879
		private global::MetroFramework.Controls.MetroCheckBox ckb_stageInitAtProgramStartup;

		// Token: 0x04000370 RID: 880
		private global::System.Windows.Forms.Button btn_setCurrentStagePos;

		// Token: 0x04000371 RID: 881
		private global::System.Windows.Forms.Button btn_stageAbsMove;

		// Token: 0x04000372 RID: 882
		private global::System.Windows.Forms.Label label46;

		// Token: 0x04000373 RID: 883
		private global::MetroFramework.Controls.MetroComboBox cbx_stageAbsPosList;

		// Token: 0x04000374 RID: 884
		private global::System.Windows.Forms.Label label33;

		// Token: 0x04000375 RID: 885
		private global::System.Windows.Forms.Label label36;

		// Token: 0x04000376 RID: 886
		private global::System.Windows.Forms.Label label37;

		// Token: 0x04000377 RID: 887
		private global::System.Windows.Forms.TextBox tbx_stageXPos;

		// Token: 0x04000378 RID: 888
		private global::System.Windows.Forms.TextBox tbx_stageYPos;

		// Token: 0x04000379 RID: 889
		private global::System.Windows.Forms.TextBox tbx_stageZPos;

		// Token: 0x0400037A RID: 890
		private global::System.Windows.Forms.TextBox tbx_stageZMovement;

		// Token: 0x0400037B RID: 891
		private global::System.Windows.Forms.Label label77;

		// Token: 0x0400037C RID: 892
		private global::System.Windows.Forms.Panel panel118;

		// Token: 0x0400037D RID: 893
		private global::MetroFramework.Controls.MetroCheckBox ckb_arithmetic;

		// Token: 0x0400037E RID: 894
		private global::MetroFramework.Controls.MetroComboBox cbx_arithmeticOperator;

		// Token: 0x0400037F RID: 895
		private global::MetroFramework.Controls.MetroLabel metroLabel3;

		// Token: 0x04000380 RID: 896
		private global::MetroFramework.Controls.MetroComboBox cbx_arithmeticRoi1;

		// Token: 0x04000381 RID: 897
		private global::MetroFramework.Controls.MetroLabel metroLabel1;

		// Token: 0x04000382 RID: 898
		private global::MetroFramework.Controls.MetroComboBox cbx_arithmeticRoi2;

		// Token: 0x04000383 RID: 899
		private global::MetroFramework.Controls.MetroLabel metroLabel2;

		// Token: 0x04000384 RID: 900
		private global::System.Windows.Forms.Panel pn_mappingDataSetting;

		// Token: 0x04000385 RID: 901
		private global::System.Windows.Forms.Panel panel135;

		// Token: 0x04000386 RID: 902
		private global::System.Windows.Forms.Panel panel136;

		// Token: 0x04000387 RID: 903
		private global::System.Windows.Forms.Label label68;

		// Token: 0x04000388 RID: 904
		private global::System.Windows.Forms.Panel panel119;

		// Token: 0x04000389 RID: 905
		private global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		// Token: 0x0400038A RID: 906
		private global::System.Windows.Forms.Panel panel120;

		// Token: 0x0400038B RID: 907
		private global::System.Windows.Forms.Panel panel121;

		// Token: 0x0400038C RID: 908
		private global::System.Windows.Forms.Button btn_mapAccumChartSaveImage;

		// Token: 0x0400038D RID: 909
		private global::System.Windows.Forms.Panel panel122;

		// Token: 0x0400038E RID: 910
		private global::System.Windows.Forms.Panel panel123;

		// Token: 0x0400038F RID: 911
		private global::System.Windows.Forms.Button btn_mapSingleChartSaveImage;

		// Token: 0x04000390 RID: 912
		private global::MetroFramework.Controls.MetroTabControl metroTabControl1;

		// Token: 0x04000391 RID: 913
		private global::MetroFramework.Controls.MetroTabPage metroTabPage5;

		// Token: 0x04000392 RID: 914
		private global::System.Windows.Forms.Panel panel125;

		// Token: 0x04000393 RID: 915
		private global::System.Windows.Forms.Panel panel126;

		// Token: 0x04000394 RID: 916
		private global::System.Windows.Forms.Panel panel141;

		// Token: 0x04000395 RID: 917
		private global::System.Windows.Forms.Panel panel150;

		// Token: 0x04000396 RID: 918
		private global::System.Windows.Forms.Panel panel148;

		// Token: 0x04000397 RID: 919
		private global::System.Windows.Forms.Panel panel149;

		// Token: 0x04000398 RID: 920
		private global::System.Windows.Forms.Panel panel145;

		// Token: 0x04000399 RID: 921
		private global::System.Windows.Forms.Panel pn_mappingRoiColorSetting;

		// Token: 0x0400039A RID: 922
		private global::MetroFramework.Controls.MetroTrackBar tbar_intensityMax;

		// Token: 0x0400039B RID: 923
		private global::System.Windows.Forms.NumericUpDown numUpDown_intensityMax;

		// Token: 0x0400039C RID: 924
		private global::MetroFramework.Controls.MetroTrackBar tbar_intensityMin;

		// Token: 0x0400039D RID: 925
		private global::MetroFramework.Controls.MetroLabel metroLabel5;

		// Token: 0x0400039E RID: 926
		private global::MetroFramework.Controls.MetroLabel metroLabel7;

		// Token: 0x0400039F RID: 927
		private global::System.Windows.Forms.NumericUpDown numUpDown_intensityMin;

		// Token: 0x040003A0 RID: 928
		private global::System.Windows.Forms.Button btn_crosshairColor;

		// Token: 0x040003A1 RID: 929
		private global::System.Windows.Forms.Button btn_maxColor;

		// Token: 0x040003A2 RID: 930
		private global::System.Windows.Forms.Button btn_minColor;

		// Token: 0x040003A3 RID: 931
		private global::MetroFramework.Controls.MetroLabel metroLabel8;

		// Token: 0x040003A4 RID: 932
		private global::MetroFramework.Controls.MetroLabel metroLabel9;

		// Token: 0x040003A5 RID: 933
		private global::MetroFramework.Controls.MetroLabel metroLabel10;

		// Token: 0x040003A6 RID: 934
		private global::MetroFramework.Controls.MetroComboBox cbx_roiList;

		// Token: 0x040003A7 RID: 935
		private global::MetroFramework.Controls.MetroLabel metroLabel6;

		// Token: 0x040003A8 RID: 936
		private global::System.Windows.Forms.Panel panel143;

		// Token: 0x040003A9 RID: 937
		private global::System.Windows.Forms.Panel panel144;

		// Token: 0x040003AA RID: 938
		private global::System.Windows.Forms.Label label69;

		// Token: 0x040003AB RID: 939
		private global::System.Windows.Forms.Panel panel140;

		// Token: 0x040003AC RID: 940
		private global::System.Windows.Forms.Panel panel138;

		// Token: 0x040003AD RID: 941
		private global::System.Windows.Forms.Panel panel139;

		// Token: 0x040003AE RID: 942
		private global::System.Windows.Forms.Panel panel137;

		// Token: 0x040003AF RID: 943
		private global::MetroFramework.Controls.MetroLabel metroLabel4;

		// Token: 0x040003B0 RID: 944
		private global::System.Windows.Forms.Label label61;

		// Token: 0x040003B1 RID: 945
		private global::MetroFramework.Controls.MetroComboBox cbx_mapDataTarget;

		// Token: 0x040003B2 RID: 946
		private global::System.Windows.Forms.Panel panel133;

		// Token: 0x040003B3 RID: 947
		private global::MetroFramework.Controls.MetroTabControl metroTabControl3;

		// Token: 0x040003B4 RID: 948
		private global::MetroFramework.Controls.MetroTabPage tabPage_roiList;

		// Token: 0x040003B5 RID: 949
		private global::System.Windows.Forms.Panel pn_roiList;

		// Token: 0x040003B6 RID: 950
		private global::System.Windows.Forms.Panel panel159;

		// Token: 0x040003B7 RID: 951
		private global::MetroFramework.Controls.MetroTabControl metroTabControl2;

		// Token: 0x040003B8 RID: 952
		private global::MetroFramework.Controls.MetroTabPage metroTabPage6;

		// Token: 0x040003B9 RID: 953
		private global::System.Windows.Forms.Panel pn_mapMergedImageChart;

		// Token: 0x040003BA RID: 954
		private global::System.Windows.Forms.Panel panel128;

		// Token: 0x040003BB RID: 955
		private global::System.Windows.Forms.Label lb_selectedPixel;

		// Token: 0x040003BC RID: 956
		private global::MetroFramework.Controls.MetroRadioButton rbtn_mergedImage3dView;

		// Token: 0x040003BD RID: 957
		private global::MetroFramework.Controls.MetroRadioButton rbtn_mergedImage2dView;

		// Token: 0x040003BE RID: 958
		private global::System.Windows.Forms.Panel panel131;

		// Token: 0x040003BF RID: 959
		private global::System.Windows.Forms.Label lb_arithmeticResult;

		// Token: 0x040003C0 RID: 960
		private global::System.Windows.Forms.Label label66;

		// Token: 0x040003C1 RID: 961
		private global::System.Windows.Forms.Panel panel151;

		// Token: 0x040003C2 RID: 962
		private global::System.Windows.Forms.NumericUpDown numUpDown_mapBackSubPolyOrder;

		// Token: 0x040003C3 RID: 963
		private global::System.Windows.Forms.Panel panel153;

		// Token: 0x040003C4 RID: 964
		private global::MetroFramework.Controls.MetroCheckBox ckb_mapBackSub;

		// Token: 0x040003C5 RID: 965
		private global::System.Windows.Forms.Panel panel155;

		// Token: 0x040003C6 RID: 966
		private global::System.Windows.Forms.Button btn_mapBackSub;

		// Token: 0x040003C7 RID: 967
		private global::System.Windows.Forms.Panel panel156;

		// Token: 0x040003C8 RID: 968
		private global::System.Windows.Forms.NumericUpDown numUpDown_mapPeakCount;

		// Token: 0x040003C9 RID: 969
		private global::System.Windows.Forms.CheckBox ckb_mapFindPeak;

		// Token: 0x040003CA RID: 970
		private global::System.Windows.Forms.Button btn_spectrumSnapshot;

		// Token: 0x040003CB RID: 971
		private global::System.Windows.Forms.Button btn_acquireRealTime;

		// Token: 0x040003CC RID: 972
		private global::System.Windows.Forms.Button btn_acquireSingle;

		// Token: 0x040003CD RID: 973
		private global::System.Windows.Forms.Panel pn_spectrumAcquisition;

		// Token: 0x040003CE RID: 974
		private global::MetroFramework.Controls.MetroTabControl tabControl_chartArea;

		// Token: 0x040003CF RID: 975
		private global::MetroFramework.Controls.MetroTabPage metroTabPage2;

		// Token: 0x040003D0 RID: 976
		private global::System.Windows.Forms.Panel panel12;

		// Token: 0x040003D1 RID: 977
		private global::System.Windows.Forms.Panel panel13;

		// Token: 0x040003D2 RID: 978
		private global::System.Windows.Forms.Label lb_valuePixel;

		// Token: 0x040003D3 RID: 979
		private global::System.Windows.Forms.Label label7;

		// Token: 0x040003D4 RID: 980
		private global::System.Windows.Forms.Label lb_valueCounts;

		// Token: 0x040003D5 RID: 981
		private global::System.Windows.Forms.Label label8;

		// Token: 0x040003D6 RID: 982
		private global::System.Windows.Forms.Label lb_valueX;

		// Token: 0x040003D7 RID: 983
		private global::System.Windows.Forms.Label label9;

		// Token: 0x040003D8 RID: 984
		private global::System.Windows.Forms.Panel panel22;

		// Token: 0x040003D9 RID: 985
		private global::System.Windows.Forms.Button btn_chartSaveImage;

		// Token: 0x040003DA RID: 986
		private global::System.Windows.Forms.Panel panel14;

		// Token: 0x040003DB RID: 987
		private global::MetroFramework.Controls.MetroCheckBox ckb_showPeakData;

		// Token: 0x040003DC RID: 988
		private global::System.Windows.Forms.VScrollBar vScrollBar_2DPixelIndex;

		// Token: 0x040003DD RID: 989
		private global::System.Windows.Forms.Panel pn_spectrumTool;

		// Token: 0x040003DE RID: 990
		private global::System.Windows.Forms.Panel panel19;

		// Token: 0x040003DF RID: 991
		private global::System.Windows.Forms.NumericUpDown numUpDown_backSubPolyOrder;

		// Token: 0x040003E0 RID: 992
		private global::System.Windows.Forms.Panel panel20;

		// Token: 0x040003E1 RID: 993
		private global::MetroFramework.Controls.MetroCheckBox ckb_backSub;

		// Token: 0x040003E2 RID: 994
		private global::System.Windows.Forms.Panel panel21;

		// Token: 0x040003E3 RID: 995
		private global::System.Windows.Forms.Button btn_backSub;

		// Token: 0x040003E4 RID: 996
		private global::System.Windows.Forms.Panel panel23;

		// Token: 0x040003E5 RID: 997
		private global::System.Windows.Forms.NumericUpDown numUpDown_peakCount;

		// Token: 0x040003E6 RID: 998
		private global::System.Windows.Forms.CheckBox ckb_findPeak;

		// Token: 0x040003E7 RID: 999
		private global::System.Windows.Forms.HScrollBar hScrollBar_2DKineticIndex;

		// Token: 0x040003E8 RID: 1000
		private global::System.Windows.Forms.Panel pn_spectrumAnalysis;

		// Token: 0x040003E9 RID: 1001
		private global::MetroFramework.Controls.MetroTabControl metroTabControl4;

		// Token: 0x040003EA RID: 1002
		private global::MetroFramework.Controls.MetroTabPage metroTabPage7;

		// Token: 0x040003EB RID: 1003
		private global::System.Windows.Forms.ListView listView_arithmetic;

		// Token: 0x040003EC RID: 1004
		private global::System.Windows.Forms.ColumnHeader columnHeader4;

		// Token: 0x040003ED RID: 1005
		private global::System.Windows.Forms.ColumnHeader columnHeader5;

		// Token: 0x040003EE RID: 1006
		private global::System.Windows.Forms.ColumnHeader columnHeader6;

		// Token: 0x040003EF RID: 1007
		private global::System.Windows.Forms.ColumnHeader columnHeader7;

		// Token: 0x040003F0 RID: 1008
		private global::System.Windows.Forms.ColumnHeader columnHeader8;

		// Token: 0x040003F1 RID: 1009
		private global::System.Windows.Forms.Panel panel25;

		// Token: 0x040003F2 RID: 1010
		private global::MetroFramework.Controls.MetroComboBox cbx_Roi2;

		// Token: 0x040003F3 RID: 1011
		private global::MetroFramework.Controls.MetroLabel metroLabel11;

		// Token: 0x040003F4 RID: 1012
		private global::System.Windows.Forms.Panel panel26;

		// Token: 0x040003F5 RID: 1013
		private global::MetroFramework.Controls.MetroComboBox cbx_Roi1;

		// Token: 0x040003F6 RID: 1014
		private global::MetroFramework.Controls.MetroLabel metroLabel12;

		// Token: 0x040003F7 RID: 1015
		private global::MetroFramework.Controls.MetroTabControl metroTabControl5;

		// Token: 0x040003F8 RID: 1016
		private global::MetroFramework.Controls.MetroTabPage metroTabPage10;

		// Token: 0x040003F9 RID: 1017
		private global::System.Windows.Forms.ListView listView_roiList;

		// Token: 0x040003FA RID: 1018
		private global::System.Windows.Forms.ColumnHeader columnHeader1;

		// Token: 0x040003FB RID: 1019
		private global::System.Windows.Forms.ColumnHeader columnHeader2;

		// Token: 0x040003FC RID: 1020
		private global::System.Windows.Forms.ColumnHeader columnHeader3;

		// Token: 0x040003FD RID: 1021
		private global::MetroFramework.Controls.MetroTabPage metroTabPage11;

		// Token: 0x040003FE RID: 1022
		private global::System.Windows.Forms.Panel panel27;

		// Token: 0x040003FF RID: 1023
		private global::System.Windows.Forms.Button btn_imageChartSaveImage;

		// Token: 0x04000400 RID: 1024
		private global::System.Windows.Forms.HScrollBar hScrollBar_imageKineticIndex;

		// Token: 0x04000401 RID: 1025
		private global::MetroFramework.Controls.MetroTabPage metroTabPage12;

		// Token: 0x04000402 RID: 1026
		private global::System.Windows.Forms.Panel panel28;

		// Token: 0x04000403 RID: 1027
		private global::System.Windows.Forms.Button btn_3dChartSaveImage;

		// Token: 0x04000404 RID: 1028
		private global::System.Windows.Forms.VScrollBar vScrollBar_3DPixelIndex;

		// Token: 0x04000405 RID: 1029
		private global::System.Windows.Forms.HScrollBar hScrollBar_3DKineticIndex;

		// Token: 0x04000406 RID: 1030
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip_chart;

		// Token: 0x04000407 RID: 1031
		private global::System.Windows.Forms.ToolStripMenuItem removeCosmicrayToolStripMenuItem;

		// Token: 0x04000408 RID: 1032
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip_xAxis;

		// Token: 0x04000409 RID: 1033
		private global::System.Windows.Forms.ToolStripMenuItem xAxisUnitToolStripMenuItem;

		// Token: 0x0400040A RID: 1034
		private global::System.Windows.Forms.ToolStripComboBox toolStripComboBox_xAxisUnit;

		// Token: 0x0400040B RID: 1035
		private global::System.Windows.Forms.Label label5;

		// Token: 0x0400040C RID: 1036
		private global::System.Windows.Forms.Panel panel29;

		// Token: 0x0400040D RID: 1037
		private global::System.Windows.Forms.VScrollBar vScrollBar_mapDepth;

		// Token: 0x0400040E RID: 1038
		private global::System.Windows.Forms.Timer timer_stagePosCheck;

		// Token: 0x0400040F RID: 1039
		private global::System.Windows.Forms.Button btn_removeRoi;

		// Token: 0x04000410 RID: 1040
		private global::System.Windows.Forms.Button btn_addRoi;

		// Token: 0x04000411 RID: 1041
		private global::System.Windows.Forms.Panel panel17;

		// Token: 0x04000412 RID: 1042
		private global::System.Windows.Forms.Panel panel18;

		// Token: 0x04000413 RID: 1043
		private global::System.Windows.Forms.Panel panel33;

		// Token: 0x04000414 RID: 1044
		private global::MetroFramework.Controls.MetroTabControl tabControl_stageLensControl;

		// Token: 0x04000415 RID: 1045
		private global::MetroFramework.Controls.MetroTabPage tabPage_lensCalibration;

		// Token: 0x04000416 RID: 1046
		private global::MetroFramework.Controls.MetroTabPage tabPage_stageControl;

		// Token: 0x04000417 RID: 1047
		private global::System.Windows.Forms.Panel panel104;

		// Token: 0x04000418 RID: 1048
		private global::System.Windows.Forms.Panel panel105;

		// Token: 0x04000419 RID: 1049
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400041A RID: 1050
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400041B RID: 1051
		private global::System.Windows.Forms.Timer timer_ccdTempCheck;

		// Token: 0x0400041C RID: 1052
		private global::System.Windows.Forms.Button btn_mergedImageSaveTargetData;

		// Token: 0x0400041D RID: 1053
		private global::System.Windows.Forms.Button btn_mergedImageCopyToClipboard;

		// Token: 0x0400041E RID: 1054
		private global::System.Windows.Forms.Button btn_mergedImageSave;

		// Token: 0x0400041F RID: 1055
		private global::System.Windows.Forms.Panel panel129;

		// Token: 0x04000420 RID: 1056
		private global::System.Windows.Forms.Panel panel130;

		// Token: 0x04000421 RID: 1057
		private global::MetroFramework.Controls.MetroCheckBox ckb_stackView;

		// Token: 0x04000422 RID: 1058
		private global::System.Windows.Forms.Panel panel7;

		// Token: 0x04000423 RID: 1059
		private global::System.Windows.Forms.Label label4;

		// Token: 0x04000424 RID: 1060
		private global::MetroFramework.Controls.MetroComboBox cbx_currentLens;

		// Token: 0x04000425 RID: 1061
		private global::System.Windows.Forms.Button btn_opticalImageCopyToClipboard;

		// Token: 0x04000426 RID: 1062
		private global::System.Windows.Forms.Button btn_opticalImageSaveImage;

		// Token: 0x04000427 RID: 1063
		private global::System.Windows.Forms.Label lb_mapValuePixel;

		// Token: 0x04000428 RID: 1064
		private global::System.Windows.Forms.Label label56;

		// Token: 0x04000429 RID: 1065
		private global::System.Windows.Forms.Label lb_mapValueCounts;

		// Token: 0x0400042A RID: 1066
		private global::System.Windows.Forms.Label label58;

		// Token: 0x0400042B RID: 1067
		private global::System.Windows.Forms.Label lb_mapValueX;

		// Token: 0x0400042C RID: 1068
		private global::System.Windows.Forms.Label label63;

		// Token: 0x0400042D RID: 1069
		private global::System.Windows.Forms.Panel panel124;

		// Token: 0x0400042E RID: 1070
		private global::System.Windows.Forms.Button btn_mapSaveSingleSpectrum;

		// Token: 0x0400042F RID: 1071
		private global::MetroFramework.Controls.MetroRadioButton rbtn_snapshotWithCsv;

		// Token: 0x04000430 RID: 1072
		private global::MetroFramework.Controls.MetroRadioButton rbtn_snapshotWithTxt;

		// Token: 0x04000431 RID: 1073
		private global::System.Windows.Forms.Button btn_snapshotCheckAll;

		// Token: 0x04000432 RID: 1074
		private global::System.Windows.Forms.Button btn_snapshotRemoveAll;

		// Token: 0x04000433 RID: 1075
		private global::System.Windows.Forms.Button btn_saveSnapshot;

		// Token: 0x04000434 RID: 1076
		private global::MetroFramework.Controls.MetroRadioButton rbtn_snapshotWithNone;

		// Token: 0x04000435 RID: 1077
		private global::MetroFramework.Controls.MetroCheckBox ckb_crosshairVisible;

		// Token: 0x04000436 RID: 1078
		private global::System.Windows.Forms.Label label55;

		// Token: 0x04000437 RID: 1079
		private global::System.Windows.Forms.Panel panel30;

		// Token: 0x04000438 RID: 1080
		private global::System.Windows.Forms.Panel panel34;

		// Token: 0x04000439 RID: 1081
		private global::System.Windows.Forms.Panel panel35;

		// Token: 0x0400043A RID: 1082
		private global::System.Windows.Forms.Panel panel36;

		// Token: 0x0400043B RID: 1083
		private global::System.Windows.Forms.Panel pn_scanning;

		// Token: 0x0400043C RID: 1084
		private global::System.Windows.Forms.Button btn_startScanning;

		// Token: 0x0400043D RID: 1085
		private global::System.Windows.Forms.Label label17;

		// Token: 0x0400043E RID: 1086
		private global::System.Windows.Forms.TextBox tbx_scanningCount;

		// Token: 0x0400043F RID: 1087
		private global::System.Windows.Forms.Label label13;

		// Token: 0x04000440 RID: 1088
		private global::System.Windows.Forms.TextBox tbx_scanningZStep;

		// Token: 0x04000441 RID: 1089
		private global::System.Windows.Forms.TextBox tbx_scanningStart;

		// Token: 0x04000442 RID: 1090
		private global::System.Windows.Forms.Label label11;

		// Token: 0x04000443 RID: 1091
		private global::System.Windows.Forms.Label label12;

		// Token: 0x04000444 RID: 1092
		private global::System.Windows.Forms.TextBox tbx_scanningEnd;

		// Token: 0x04000445 RID: 1093
		private global::MetroFramework.Controls.MetroRadioButton rbtn_multiPointsScanning;

		// Token: 0x04000446 RID: 1094
		private global::MetroFramework.Controls.MetroRadioButton rbtn_zScanning;

		// Token: 0x04000447 RID: 1095
		private global::MetroFramework.Controls.MetroRadioButton rbtn_hrsScanning;

		// Token: 0x04000448 RID: 1096
		private global::MetroFramework.Controls.MetroRadioButton rbtn_spectrumScanning;

		// Token: 0x04000449 RID: 1097
		private global::System.Windows.Forms.Panel panel31;

		// Token: 0x0400044A RID: 1098
		private global::System.Windows.Forms.Panel panel32;

		// Token: 0x0400044B RID: 1099
		private global::System.Windows.Forms.Label label6;

		// Token: 0x0400044C RID: 1100
		private global::System.Windows.Forms.Button btn_selectSnapshotPath;

		// Token: 0x0400044D RID: 1101
		private global::System.Windows.Forms.Label lb_snapshotPath;

		// Token: 0x0400044E RID: 1102
		private global::System.Windows.Forms.TextBox tbx_scanningStep;

		// Token: 0x0400044F RID: 1103
		private global::System.Windows.Forms.Label label10;

		// Token: 0x04000450 RID: 1104
		private global::System.Windows.Forms.NumericUpDown numUpDown_ndFilter;

		// Token: 0x04000451 RID: 1105
		private global::MetroFramework.Controls.MetroComboBox cbx_ndFilter;

		// Token: 0x04000452 RID: 1106
		private global::System.Windows.Forms.Button btn_reAlignment;

		// Token: 0x04000453 RID: 1107
		private global::System.Windows.Forms.Button btn_saveLaserRayleigh;

		// Token: 0x04000454 RID: 1108
		private global::System.Windows.Forms.Label label20;

		// Token: 0x04000455 RID: 1109
		private global::System.Windows.Forms.Label label22;

		// Token: 0x04000456 RID: 1110
		private global::MetroFramework.Controls.MetroComboBox cbx_laserList;

		// Token: 0x04000457 RID: 1111
		private global::System.Windows.Forms.TextBox tbx_laserRayleigh;

		// Token: 0x04000458 RID: 1112
		private global::System.Windows.Forms.Panel panel48;

		// Token: 0x04000459 RID: 1113
		private global::System.Windows.Forms.Panel panel49;

		// Token: 0x0400045A RID: 1114
		private global::System.Windows.Forms.Panel panel50;

		// Token: 0x0400045B RID: 1115
		private global::System.Windows.Forms.Panel panel51;

		// Token: 0x0400045C RID: 1116
		private global::System.Windows.Forms.Panel panel15;

		// Token: 0x0400045D RID: 1117
		private global::System.Windows.Forms.TextBox tbx_snapshotPrefix;

		// Token: 0x0400045E RID: 1118
		private global::MetroFramework.Controls.MetroCheckBox ckb_exportWithHeaderData;

		// Token: 0x0400045F RID: 1119
		private global::System.Windows.Forms.Panel panel46;

		// Token: 0x04000460 RID: 1120
		private global::System.Windows.Forms.Panel panel47;

		// Token: 0x04000461 RID: 1121
		private global::System.Windows.Forms.Label label21;

		// Token: 0x04000462 RID: 1122
		private global::System.Windows.Forms.Label label23;

		// Token: 0x04000463 RID: 1123
		private global::MetroFramework.Controls.MetroCheckBox ckb_saveUserComment;

		// Token: 0x04000464 RID: 1124
		private global::System.Windows.Forms.TextBox tbx_userComment;

		// Token: 0x04000465 RID: 1125
		private global::System.Windows.Forms.Panel panel10;

		// Token: 0x04000466 RID: 1126
		private global::System.Windows.Forms.Panel panel11;

		// Token: 0x04000467 RID: 1127
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000468 RID: 1128
		private global::System.Windows.Forms.Panel panel52;

		// Token: 0x04000469 RID: 1129
		private global::System.Windows.Forms.Panel panel53;

		// Token: 0x0400046A RID: 1130
		private global::System.Windows.Forms.Panel panel54;

		// Token: 0x0400046B RID: 1131
		private global::System.Windows.Forms.Panel panel55;

		// Token: 0x0400046C RID: 1132
		private global::System.Windows.Forms.Panel panel56;

		// Token: 0x0400046D RID: 1133
		private global::MetroFramework.Controls.MetroCheckBox ckb_showLensInfo;

		// Token: 0x0400046E RID: 1134
		private global::System.Windows.Forms.Panel panel63;

		// Token: 0x0400046F RID: 1135
		private global::System.Windows.Forms.Label lb_fps;

		// Token: 0x04000470 RID: 1136
		private global::System.Windows.Forms.Button btn_recordOpticalImage;

		// Token: 0x04000471 RID: 1137
		private global::MetroFramework.Controls.MetroCheckBox ckb_chartAutoFit;

		// Token: 0x04000472 RID: 1138
		private global::System.Windows.Forms.Panel panel71;

		// Token: 0x04000473 RID: 1139
		private global::MetroFramework.Controls.MetroCheckBox ckb_showCrosshair;

		// Token: 0x04000474 RID: 1140
		private global::System.Windows.Forms.Panel panel82;

		// Token: 0x04000475 RID: 1141
		private global::MetroFramework.Controls.MetroCheckBox ckb_showMapCrosshair;

		// Token: 0x04000476 RID: 1142
		private global::MetroFramework.Controls.MetroCheckBox ckb_mapChartAutoFit;

		// Token: 0x04000477 RID: 1143
		private global::System.Windows.Forms.Label lb_xCalRangeMax;

		// Token: 0x04000478 RID: 1144
		private global::System.Windows.Forms.Label lb_xCalRangeMin;

		// Token: 0x04000479 RID: 1145
		private global::System.Windows.Forms.HScrollBar hScrollBar_xCalRange;

		// Token: 0x0400047A RID: 1146
		private global::System.Windows.Forms.Panel panel83;

		// Token: 0x0400047B RID: 1147
		private global::System.Windows.Forms.Panel panel86;

		// Token: 0x0400047C RID: 1148
		private global::System.Windows.Forms.Panel panel87;

		// Token: 0x0400047D RID: 1149
		private global::System.Windows.Forms.Panel panel24;

		// Token: 0x0400047E RID: 1150
		private global::MetroFramework.Controls.MetroTile tile_exportData;

		// Token: 0x0400047F RID: 1151
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x04000480 RID: 1152
		private global::MetroFramework.Controls.MetroTile tile_fileSave;

		// Token: 0x04000481 RID: 1153
		private global::MetroFramework.Controls.MetroTile tile_saveConfig;

		// Token: 0x04000482 RID: 1154
		private global::MetroFramework.Controls.MetroTile tile_changeConfig;

		// Token: 0x04000483 RID: 1155
		private global::System.Windows.Forms.Panel panel89;

		// Token: 0x04000484 RID: 1156
		private global::MetroFramework.Controls.MetroTile tile_record;

		// Token: 0x04000485 RID: 1157
		private global::System.Windows.Forms.Timer timer_record;

		// Token: 0x04000486 RID: 1158
		private global::System.Windows.Forms.Label label27;

		// Token: 0x04000487 RID: 1159
		private global::MetroFramework.Controls.MetroComboBox cbx_manualCalibrationUnit;

		// Token: 0x04000488 RID: 1160
		private global::System.Windows.Forms.Panel panel16;

		// Token: 0x04000489 RID: 1161
		private global::MetroFramework.Controls.MetroRadioButton rbtn_snapshotTimeSeries;

		// Token: 0x0400048A RID: 1162
		private global::MetroFramework.Controls.MetroRadioButton rbtn_snapshotIndexSeries;

		// Token: 0x0400048B RID: 1163
		private global::MetroFramework.Controls.MetroCheckBox ckb_pointMapping;

		// Token: 0x0400048C RID: 1164
		private global::MetroFramework.Controls.MetroCheckBox ckb_mapAreaManualSet;

		// Token: 0x0400048D RID: 1165
		private global::System.Windows.Forms.Button btn_reCalibration;

		// Token: 0x0400048E RID: 1166
		private global::System.Windows.Forms.Label label18;

		// Token: 0x0400048F RID: 1167
		private global::System.Windows.Forms.TextBox tbx_siFirstOrder;

		// Token: 0x04000490 RID: 1168
		private global::System.Windows.Forms.TextBox tbx_xCalRightSide;

		// Token: 0x04000491 RID: 1169
		private global::System.Windows.Forms.TextBox tbx_xCalLeftSide;

		// Token: 0x04000492 RID: 1170
		private global::System.Windows.Forms.Button btn_setXCalManualRange;

		// Token: 0x04000493 RID: 1171
		private global::MetroFramework.Controls.MetroCheckBox ckb_xCalManualRange;

		// Token: 0x04000494 RID: 1172
		private global::System.Windows.Forms.Panel panel37;

		// Token: 0x04000495 RID: 1173
		private global::System.Windows.Forms.Panel panel38;

		// Token: 0x04000496 RID: 1174
		private global::System.Windows.Forms.TextBox tbx_xCalCenter;

		// Token: 0x04000497 RID: 1175
		private global::MetroFramework.Controls.MetroTile tile_disconnectCCD;

		// Token: 0x04000498 RID: 1176
		private global::System.Windows.Forms.Panel panel39;

		// Token: 0x04000499 RID: 1177
		private global::MetroFramework.Controls.MetroTile tile_loadConfig;

		// Token: 0x0400049A RID: 1178
		private global::System.Windows.Forms.Label label19;

		// Token: 0x0400049B RID: 1179
		private global::System.Windows.Forms.Label lb_lamp;

		// Token: 0x0400049C RID: 1180
		private global::MetroFramework.Controls.MetroToggle toggle_ledOn;

		// Token: 0x0400049D RID: 1181
		private global::System.Windows.Forms.Panel pn_mapOpticalImageChart;

		// Token: 0x0400049E RID: 1182
		private global::System.Windows.Forms.Panel pn_spectrumChart;

		// Token: 0x0400049F RID: 1183
		private global::System.Windows.Forms.Panel pn_opticalImageChart;

		// Token: 0x040004A0 RID: 1184
		private global::System.Windows.Forms.Panel pn_spectrumImage;

		// Token: 0x040004A1 RID: 1185
		private global::System.Windows.Forms.Panel pn_3dSpectrum;

		// Token: 0x040004A2 RID: 1186
		private global::System.Windows.Forms.Panel pn_mapAccumSpectrum;

		// Token: 0x040004A3 RID: 1187
		private global::System.Windows.Forms.Panel pn_mapSingleSpectrum;

		// Token: 0x040004A4 RID: 1188
		private global::System.Windows.Forms.Panel pn_stackViewScale;

		// Token: 0x040004A5 RID: 1189
		private global::System.Windows.Forms.Label lb_mapStackScale;

		// Token: 0x040004A6 RID: 1190
		private global::System.Windows.Forms.TextBox tbx_selectedLensOffsetY;

		// Token: 0x040004A7 RID: 1191
		private global::System.Windows.Forms.TextBox tbx_newLensOffsetY;

		// Token: 0x040004A8 RID: 1192
		private global::System.Windows.Forms.Label label29;

		// Token: 0x040004A9 RID: 1193
		private global::System.Windows.Forms.TextBox tbx_selectedLensOffsetX;

		// Token: 0x040004AA RID: 1194
		private global::System.Windows.Forms.TextBox tbx_newLensOffsetX;

		// Token: 0x040004AB RID: 1195
		private global::System.Windows.Forms.Label label30;

		// Token: 0x040004AC RID: 1196
		private global::System.Windows.Forms.Button btn_changeScreen;

		// Token: 0x040004AD RID: 1197
		private global::System.Windows.Forms.Label lb_title;

		// Token: 0x040004AE RID: 1198
		private global::System.Windows.Forms.Button btn_AutoShutterNDFilter;

		// Token: 0x040004AF RID: 1199
		public global::MetroFramework.Controls.MetroCheckBox ckb_saveAsRawData;

		// Token: 0x040004B0 RID: 1200
		private global::System.Windows.Forms.CheckBox ckbViewRange;
	}
}
