using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using ATMCD64CS;
using FlyCapture2Managed;

namespace RAON_Spec
{
	// Token: 0x02000016 RID: 22
	public class SysParam : ICloneable
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x00087014 File Offset: 0x00085214
		public SysParam(bool bIsEmpty = false)
		{
			this.m_andorIdus = new SysParam.AndorIdus();
			this.m_andorEM = new SysParam.AndorEM();
			this.m_mightex = new SysParam.Mightex();
			this.m_pointGrey = new SysParam.PointGrey();
			this.m_toupTek = new SysParam.ToupTek();
			this.m_stage = new SysParam.Stage();
			this.m_motor = new SysParam.Motor();
			this.m_lens = new SysParam.Lens();
			this.m_calibration = new SysParam.Calibration();
			if (!bIsEmpty)
			{
				this.LoadParam();
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00087094 File Offset: 0x00085294
		public object Clone()
		{
			return new SysParam(true)
			{
				_systemType = this._systemType,
				_ccdType = this._ccdType,
				_imgCcdType = this._imgCcdType,
				_gratingType = this._gratingType,
				m_andorIdus = (SysParam.AndorIdus)this.m_andorIdus.Clone(),
				m_andorEM = (SysParam.AndorEM)this.m_andorEM.Clone(),
				m_mightex = (SysParam.Mightex)this.m_mightex.Clone(),
				m_pointGrey = (SysParam.PointGrey)this.m_pointGrey.Clone(),
				m_toupTek = (SysParam.ToupTek)this.m_toupTek.Clone(),
				m_stage = (SysParam.Stage)this.m_stage.Clone(),
				m_motor = (SysParam.Motor)this.m_motor.Clone(),
				m_lens = (SysParam.Lens)this.m_lens.Clone(),
				m_calibration = (SysParam.Calibration)this.m_calibration.Clone(),
				m_strSnapshotPath = this.m_strSnapshotPath
			};
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000871AC File Offset: 0x000853AC
		public void LoadParam()
		{
			try
			{
				IniFile iniFile = new IniFile(Environment.CurrentDirectory + "\\Config.ini");
				string section = "SYSTEM_INFO";
				string key = "SystemType";
				string value = iniFile.ReadValue(section, key);
				if (value != null)
				{
					this._systemType = (SysParam.SYSTEM_TYPE)int.Parse(value);
				}
				else
				{
					this._systemType = SysParam.SYSTEM_TYPE.ORG;
				}
				key = "CCDType";
				value = iniFile.ReadValue(section, key);
				this._ccdType = (SysParam.CCD_TYPE)int.Parse(value);
				key = "ImageCCDType";
				value = iniFile.ReadValue(section, key);
				this._imgCcdType = (SysParam.IMG_CCD_TYPE)int.Parse(value);
				key = "GratingType";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this._gratingType = SysParam.GRATING_TYPE.HARMONIC;
				}
				else
				{
					this._gratingType = (SysParam.GRATING_TYPE)int.Parse(value);
				}
				key = "SnapshotPath";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					iniFile.WriteValue(section, key, string.Concat(new string[]
					{
						Environment.CurrentDirectory,
						"\\Snapshot\\",
						DateTime.Now.Year.ToString(),
						"_",
						DateTime.Now.Month.ToString(),
						"_",
						DateTime.Now.Day.ToString(),
						"\\"
					}));
					this.m_strSnapshotPath = string.Concat(new string[]
					{
						Environment.CurrentDirectory,
						"\\Snapshot\\",
						DateTime.Now.Year.ToString(),
						"_",
						DateTime.Now.Month.ToString(),
						"_",
						DateTime.Now.Day.ToString(),
						"\\"
					});
				}
				else
				{
					this.m_strSnapshotPath = value;
				}
				DirectoryInfo directory = new DirectoryInfo(this.m_strSnapshotPath);
				if (!directory.Exists)
				{
					try
					{
						directory.Create();
					}
					catch (Exception)
					{
						this.m_strSnapshotPath = string.Concat(new string[]
						{
							Environment.CurrentDirectory,
							"\\Snapshot\\",
							DateTime.Now.Year.ToString(),
							"_",
							DateTime.Now.Month.ToString(),
							"_",
							DateTime.Now.Day.ToString(),
							"\\"
						});
					}
				}
				key = "EngineerSetup";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_bEnableEngineerSetup = false;
				}
				else
				{
					this.m_bEnableEngineerSetup = bool.Parse(value);
				}
				SysParam.CCD_TYPE ccdType = this._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						section = "ANDOR_EM";
						key = "AcquisitionMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_acquisitionMode = (SysParam.AndorEM.ACQUISITION_MODE)int.Parse(value);
						key = "TriggerMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_triggerMode = (SysParam.AndorEM.TRIGGER_MODE)int.Parse(value);
						key = "ReadoutMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_readoutMode = (SysParam.AndorEM.READOUT_MODE)int.Parse(value);
						key = "ExposureTime";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_fExposureTime = float.Parse(value);
						key = "NumberOfAccumulation";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iNumOfAccum = int.Parse(value);
						key = "AccumulationCycle";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_fAccumCycle = float.Parse(value);
						key = "NumberOfKinetic";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iNumOfKinetic = int.Parse(value);
						key = "KineticCycle";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_fKineticCycle = float.Parse(value);
						key = "VSSpeedIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iVSSpeedIdx = int.Parse(value);
						key = "ReadoutRateIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iHSReadoutRateIdx = int.Parse(value);
						key = "PreAmplifierGainIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iHSPreAmpGainIdx = int.Parse(value);
						key = "ShutterMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_shutterMode = (SysParam.AndorEM.SHUTTER_MODE)int.Parse(value);
						key = "TargetTemperature";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iTargetTemperature = int.Parse(value);
						key = "EnableCooler";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_bEnableCooler = bool.Parse(value);
						key = "EnableCoolerAtStart";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_bEnableCoolerAtStart = bool.Parse(value);
						key = "EnableCosmicRayFilter";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_bEnableCosmicRayFilter = bool.Parse(value);
						key = "EnableEMGain";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_bEnableEMGain = bool.Parse(value);
						key = "EMGain";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iEMGain = int.Parse(value);
						key = "BaselineClamp";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_bEnableBaselineClamp = bool.Parse(value);
						key = "Reverse";
						value = iniFile.ReadValue(section, key);
						if (value == null || value == "")
						{
							this.m_andorEM.m_bIsReverse = true;
						}
						else
						{
							this.m_andorEM.m_bIsReverse = bool.Parse(value);
						}
						key = "DeadColumn";
						value = iniFile.ReadValue(section, key);
						if (value == null || value == "")
						{
							this.m_andorEM.m_iDeadColumn = -1;
						}
						else
						{
							this.m_andorEM.m_iDeadColumn = int.Parse(value);
						}
						key = "TrackCentre";
						value = iniFile.ReadValue(section, key);
						if (value == null || value == "")
						{
							this.m_andorEM.m_iSingleTrackCentre = 0;
						}
						else
						{
							this.m_andorEM.m_iSingleTrackCentre = int.Parse(value);
						}
						key = "TrackHeight";
						value = iniFile.ReadValue(section, key);
						if (value == null || value == "")
						{
							this.m_andorEM.m_iSingleTrackHeight = 0;
						}
						else
						{
							this.m_andorEM.m_iSingleTrackHeight = int.Parse(value);
						}
						key = "NumberOfTrack";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iNumOfTrack = int.Parse(value);
						this.m_andorEM.m_iTracks = new int[this.m_andorEM.m_iNumOfTrack * 2];
						for (int i = 0; i < this.m_andorEM.m_iNumOfTrack * 2; i++)
						{
							key = "Track" + i.ToString();
							value = iniFile.ReadValue(section, key);
							this.m_andorEM.m_iTracks[i] = int.Parse(value);
						}
						key = "DefaultAcquisitionMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_defaultAcquisitionMode = (SysParam.AndorEM.ACQUISITION_MODE)int.Parse(value);
						key = "DefaultReadoutMode";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_defaultReadoutMode = (SysParam.AndorEM.READOUT_MODE)int.Parse(value);
						key = "DefaultExposureTime";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_fDefaultExposureTime = float.Parse(value);
						key = "DefaultVSSpeedIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iDefaultVSSpeedIdx = int.Parse(value);
						key = "DefaultReadoutRateIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iDefaultHSReadoutRateIdx = int.Parse(value);
						key = "DefaultPreAmplifierGainIndex";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iDefaultHSPreAmpgainIdx = int.Parse(value);
						key = "DefaultTemperature";
						value = iniFile.ReadValue(section, key);
						this.m_andorEM.m_iDefaultTemperature = int.Parse(value);
					}
				}
				else
				{
					section = "ANDOR_IDUS";
					key = "AcquisitionMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_acquisitionMode = (SysParam.AndorIdus.ACQUISITION_MODE)int.Parse(value);
					key = "TriggerMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_triggerMode = (SysParam.AndorIdus.TRIGGER_MODE)int.Parse(value);
					key = "ReadoutMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_readoutMode = (SysParam.AndorIdus.READOUT_MODE)int.Parse(value);
					key = "ExposureTime";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_fExposureTime = float.Parse(value);
					key = "NumberOfAccumulation";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iNumOfAccum = int.Parse(value);
					key = "AccumulationCycle";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_fAccumCycle = float.Parse(value);
					key = "NumberOfKinetic";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iNumOfKinetic = int.Parse(value);
					key = "KineticCycle";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_fKineticCycle = float.Parse(value);
					key = "VSSpeedIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iVSSpeedIdx = int.Parse(value);
					key = "ReadoutRateIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iHSReadoutRateIdx = int.Parse(value);
					key = "PreAmplifierGainIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iHSPreAmpGainIdx = int.Parse(value);
					key = "ShutterMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_shutterMode = (SysParam.AndorIdus.SHUTTER_MODE)int.Parse(value);
					key = "TargetTemperature";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iTargetTemperature = int.Parse(value);
					key = "EnableCooler";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_bEnableCooler = bool.Parse(value);
					key = "EnableCoolerAtStart";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_bEnableCoolerAtStart = bool.Parse(value);
					key = "EnableCosmicRayFilter";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_bEnableCosmicRayFilter = bool.Parse(value);
					key = "Reverse";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_andorIdus.m_bIsReverse = true;
					}
					else
					{
						this.m_andorIdus.m_bIsReverse = bool.Parse(value);
					}
					key = "DeadColumn";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_andorIdus.m_iDeadColumn = -1;
					}
					else
					{
						this.m_andorIdus.m_iDeadColumn = int.Parse(value);
					}
					key = "TrackCentre";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_andorIdus.m_iSingleTrackCentre = 0;
					}
					else
					{
						this.m_andorIdus.m_iSingleTrackCentre = int.Parse(value);
					}
					key = "TrackHeight";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_andorIdus.m_iSingleTrackHeight = 0;
					}
					else
					{
						this.m_andorIdus.m_iSingleTrackHeight = int.Parse(value);
					}
					key = "NumberOfTrack";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iNumOfTrack = int.Parse(value);
					this.m_andorIdus.m_iTracks = new int[this.m_andorIdus.m_iNumOfTrack * 2];
					for (int j = 0; j < this.m_andorIdus.m_iNumOfTrack * 2; j++)
					{
						key = "Track" + j.ToString();
						value = iniFile.ReadValue(section, key);
						this.m_andorIdus.m_iTracks[j] = int.Parse(value);
					}
					key = "DefaultAcquisitionMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_defaultAcquisitionMode = (SysParam.AndorIdus.ACQUISITION_MODE)int.Parse(value);
					key = "DefaultReadoutMode";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_defaultReadoutMode = (SysParam.AndorIdus.READOUT_MODE)int.Parse(value);
					key = "DefaultExposureTime";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_fDefaultExposureTime = float.Parse(value);
					key = "DefaultVSSpeedIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iDefaultVSSpeedIdx = int.Parse(value);
					key = "DefaultReadoutRateIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iDefaultHSReadoutRateIdx = int.Parse(value);
					key = "DefaultPreAmplifierGainIndex";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iDefaultHSPreAmpGainIdx = int.Parse(value);
					key = "DefaultTemperature";
					value = iniFile.ReadValue(section, key);
					this.m_andorIdus.m_iDefaultTemperature = int.Parse(value);
				}
				switch (this._imgCcdType)
				{
				case SysParam.IMG_CCD_TYPE.MIGHTEX:
					section = "MIGHTEX";
					key = "Resolution";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_resolution = (SysParam.Mightex.RESOLUTION)int.Parse(value);
					key = "GainR";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._redGain = int.Parse(value);
					key = "GainG";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._greenGain = int.Parse(value);
					key = "GainB";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._blueGain = int.Parse(value);
					key = "StartPosX";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._xStart = int.Parse(value);
					key = "StartPosY";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._yStart = int.Parse(value);
					key = "ExposureTime";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._exposureTime = int.Parse(value);
					if (this.m_mightex.m_imgControl._exposureTime == 0)
					{
						this.m_mightex.m_imgControl._exposureTime = 30;
					}
					key = "Mirror";
					value = iniFile.ReadValue(section, key);
					if (bool.Parse(value))
					{
						this.m_mightex.m_imgControl._horzMirror = 1;
					}
					else
					{
						this.m_mightex.m_imgControl._horzMirror = 0;
					}
					key = "Flip";
					value = iniFile.ReadValue(section, key);
					if (bool.Parse(value))
					{
						this.m_mightex.m_imgControl._vertFlip = 1;
					}
					else
					{
						this.m_mightex.m_imgControl._vertFlip = 0;
					}
					key = "Gamma";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._gamma = (int)(float.Parse(value) * 10f);
					key = "Contrast";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._contrast = int.Parse(value);
					key = "Brightness";
					value = iniFile.ReadValue(section, key);
					this.m_mightex.m_imgControl._bright = int.Parse(value);
					break;
				case SysParam.IMG_CCD_TYPE.POINT_GREY:
					section = "POINT_GREY";
					key = "Width";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Format.width = uint.Parse(value);
					key = "Height";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Format.height = uint.Parse(value);
					key = "StartX";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Format.offsetX = uint.Parse(value);
					key = "StartY";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Format.offsetY = uint.Parse(value);
					key = "FrameRate";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._FrameRate.absValue = float.Parse(value);
					key = "ShutterTime";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Shutter.absValue = float.Parse(value);
					key = "Gain";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter.m_fGain = float.Parse(value);
					key = "Brightness";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Brightness.absValue = float.Parse(value);
					key = "Gamma";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._Gamma.absValue = float.Parse(value);
					key = "WhiteBalanceRed";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._WhiteBalance.valueA = uint.Parse(value);
					key = "WhiteBalanceBlue";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._WhiteBalance.valueB = uint.Parse(value);
					key = "AutoWhiteBalance";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter._WhiteBalance.autoManualMode = bool.Parse(value);
					key = "Flip";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter.m_bIsFlip = bool.Parse(value);
					key = "Mirror";
					value = iniFile.ReadValue(section, key);
					this.m_pointGrey.m_parameter.m_bIsMirror = bool.Parse(value);
					break;
				case SysParam.IMG_CCD_TYPE.TOUPTEK:
					section = "TOUPTEK";
					key = "Width";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._width = int.Parse(value);
					key = "Height";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._height = int.Parse(value);
					key = "StartPosX";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._xStart = int.Parse(value);
					key = "StartPosY";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._yStart = int.Parse(value);
					key = "ExposureTime";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._exposureTime = int.Parse(value);
					key = "Size";
					value = iniFile.ReadValue(section, key);
					if (value == null)
					{
						this.m_toupTek.m_imgControl._size = 0;
					}
					else
					{
						this.m_toupTek.m_imgControl._size = int.Parse(value);
					}
					key = "Speed";
					value = iniFile.ReadValue(section, key);
					if (value == null)
					{
						this.m_toupTek.m_imgControl._speed = 0;
					}
					else
					{
						this.m_toupTek.m_imgControl._speed = int.Parse(value);
					}
					key = "Flip";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._vertFlip = bool.Parse(value);
					key = "Mirror";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._horzMirror = bool.Parse(value);
					key = "Temp";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._temp = int.Parse(value);
					key = "Tint";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._tint = int.Parse(value);
					key = "Gamma";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._gamma = int.Parse(value);
					key = "Contrast";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._contrast = int.Parse(value);
					key = "Brightness";
					value = iniFile.ReadValue(section, key);
					this.m_toupTek.m_imgControl._bright = int.Parse(value);
					break;
				}
				section = "STAGE_INFO";
				key = "Type";
				value = iniFile.ReadValue(section, key);
				this.m_stage.m_type = (SysParam.Stage.STAGE_TYPE)int.Parse(value);
				key = "InitializeStartup";
				value = iniFile.ReadValue(section, key);
				this.m_stage.m_bIsInitializeStartup = bool.Parse(value);
				key = "MaxX";
				value = iniFile.ReadValue(section, key);
				this.m_stage.m_iStageMaxX = int.Parse(value);
				key = "MaxY";
				value = iniFile.ReadValue(section, key);
				this.m_stage.m_iStageMaxY = int.Parse(value);
				key = "Velocity";
				value = iniFile.ReadValue(section, key);
				int iKeyIdx;
				if (value == null || value == "")
				{
					this.m_stage.m_dVelocityX = 10.0;
					this.m_stage.m_dVelocityY = 10.0;
					this.m_stage.m_dVelocityZ = 0.1;
					iKeyIdx = 4;
				}
				else
				{
					this.m_stage.m_dVelocityX = double.Parse(value.Split(new char[]
					{
						'/'
					})[0]);
					this.m_stage.m_dVelocityY = double.Parse(value.Split(new char[]
					{
						'/'
					})[1]);
					this.m_stage.m_dVelocityZ = double.Parse(value.Split(new char[]
					{
						'/'
					})[2]);
					iKeyIdx = 5;
				}
				string[] strKeys = iniFile.GetKeys(section);
				for (int k = iKeyIdx; k < strKeys.Length; k++)
				{
					key = strKeys[k];
					value = iniFile.ReadValue(section, key);
					double[] dPos = new double[]
					{
						double.Parse(value.Split(new char[]
						{
							'/'
						})[0]),
						double.Parse(value.Split(new char[]
						{
							'/'
						})[1]),
						double.Parse(value.Split(new char[]
						{
							'/'
						})[2])
					};
					this.m_stage.m_listStageAbsPos.Add(dPos);
				}
				section = "MOTOR_INFO";
				key = "DeviceType";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_motor.m_devType = SysParam.Motor.DEVICE_TYPE.RS232;
				}
				else
				{
					this.m_motor.m_devType = (SysParam.Motor.DEVICE_TYPE)int.Parse(value);
				}
				key = "Port";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_motor.m_iPortNum = 2;
				}
				else
				{
					this.m_motor.m_iPortNum = int.Parse(value);
				}
				key = "TotalMotor";
				value = iniFile.ReadValue(section, key);
				int iTotalMotor = int.Parse(value);
				this.m_motor.m_iTotalMotors = iTotalMotor;
				for (int l = 0; l < iTotalMotor; l++)
				{
					section = "MOTOR_" + (l + 1).ToString();
					key = "Enable";
					value = iniFile.ReadValue(section, key);
					this.m_motor.m_motorInfos[l] = new SysParam.Motor.MotorInfo((byte)l);
					this.m_motor.m_motorInfos[l].m_bEnable = bool.Parse(value);
					if (this.m_motor.m_motorInfos[l].m_bEnable)
					{
						this.m_motor.m_iConnectedMotors++;
					}
					if (this.m_motor.m_devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
					{
						key = "IPAddr";
						value = iniFile.ReadValue(section, key);
						if (value == null || value == "")
						{
							this.m_motor.m_motorInfos[l].m_strIPAddr = "192.168.0.2";
						}
						else
						{
							this.m_motor.m_motorInfos[l].m_strIPAddr = value;
						}
					}
					key = "HomingVelocity";
					value = iniFile.ReadValue(section, key);
					this.m_motor.m_motorInfos[l].m_iHomingVelocity = int.Parse(value);
					key = "MovingVelocity";
					value = iniFile.ReadValue(section, key);
					this.m_motor.m_motorInfos[l].m_iMovingVelocity = int.Parse(value);
					key = "IdleStatusP";
					value = iniFile.ReadValue(section, key);
					this.m_motor.m_motorInfos[l].m_strIdleStatusP = value;
					key = "IdleStatusN";
					value = iniFile.ReadValue(section, key);
					this.m_motor.m_motorInfos[l].m_strIdleStatusN = value;
					key = "MotorType";
					value = iniFile.ReadValue(section, key);
					if (!(value == "ND_FILTER"))
					{
						if (!(value == "LASER_FILTER"))
						{
							if (!(value == "PIN_HOLE"))
							{
								if (!(value == "GRATING"))
								{
									if (value == "BEAM_SPLITTER")
									{
										this.m_motor.m_motorInfos[l].m_type = SysParam.Motor.MOTOR_TYPE.BEAM_SPLITTER;
										this.m_motor.m_motorInfos[l].m_iPosTable = new int[2];
										section = "BEAM_SPLITTER";
										key = "Image";
										value = iniFile.ReadValue(section, key);
										this.m_motor.m_motorInfos[l].m_iPosTable[0] = int.Parse(value);
										key = "Signal";
										value = iniFile.ReadValue(section, key);
										this.m_motor.m_motorInfos[l].m_iPosTable[1] = int.Parse(value);
										this.m_motor.m_motorInfos[l].m_iOffset = -this.m_motor.m_motorInfos[l].m_iPosTable[0];
									}
								}
								else
								{
									this.m_motor.m_motorInfos[l].m_type = SysParam.Motor.MOTOR_TYPE.GRATING;
									if (this._gratingType != SysParam.GRATING_TYPE.HARMONIC)
									{
										section = "ENCODER";
										key = "GratingOffset";
										value = iniFile.ReadValue(section, key);
										this.m_motor.m_motorInfos[l].m_iPosTable = new int[1];
										this.m_motor.m_motorInfos[l].m_iPosTable[0] = int.Parse(value);
										key = "Direction";
										value = iniFile.ReadValue(section, key);
										if (value == null || value == "")
										{
											this.m_motor.m_motorInfos[l].m_iDirection = -1;
										}
										else
										{
											this.m_motor.m_motorInfos[l].m_iDirection = int.Parse(value);
										}
									}
								}
							}
							else
							{
								this.m_motor.m_motorInfos[l].m_type = SysParam.Motor.MOTOR_TYPE.PIN_HOLE;
								section = "PIN_HOLE";
								key = "Min";
								value = iniFile.ReadValue(section, key);
								this.m_motor.m_motorInfos[l].m_iOffset = int.Parse(value);
								key = "Step";
								value = iniFile.ReadValue(section, key);
								this.m_motor.m_motorInfos[l].m_iStep = int.Parse(value);
								key = "MinSize";
								value = iniFile.ReadValue(section, key);
								int num = int.Parse(value);
								key = "MaxSize";
								value = iniFile.ReadValue(section, key);
								int iMaxSize = int.Parse(value);
								List<int> listPinHoleSize = new List<int>();
								for (int m = num; m <= iMaxSize; m += 10)
								{
									listPinHoleSize.Add(m);
								}
								this.m_motor.m_motorInfos[l].m_iPosTable = listPinHoleSize.ToArray();
							}
						}
						else
						{
							this.m_motor.m_motorInfos[l].m_type = SysParam.Motor.MOTOR_TYPE.LASER_FILTER;
							section = "LASER_FILTER";
							this.m_motor.m_strLaserFilterKeys = iniFile.GetKeys(section);
							this.m_motor.m_motorInfos[l].m_iPosTable = new int[this.m_motor.m_strLaserFilterKeys.Length];
							for (int n = 0; n < this.m_motor.m_motorInfos[l].m_iPosTable.Length; n++)
							{
								key = this.m_motor.m_strLaserFilterKeys[n];
								value = iniFile.ReadValue(section, key);
								this.m_motor.m_motorInfos[l].m_iPosTable[n] = int.Parse(value);
							}
							this.m_motor.m_motorInfos[l].m_iOffset = -this.m_motor.m_motorInfos[l].m_iPosTable[0];
						}
					}
					else
					{
						this.m_motor.m_motorInfos[l].m_type = SysParam.Motor.MOTOR_TYPE.ND_FILTER;
						section = "ND_FILTER";
						this.m_motor.m_strNDFilterKeys = iniFile.GetKeys(section);
						this.m_motor.m_motorInfos[l].m_iPosTable = new int[this.m_motor.m_strNDFilterKeys.Length - 1];
						for (int j2 = 0; j2 < this.m_motor.m_motorInfos[l].m_iPosTable.Length; j2++)
						{
							key = this.m_motor.m_strNDFilterKeys[j2 + 1].ToString();
							value = iniFile.ReadValue(section, key);
							this.m_motor.m_motorInfos[l].m_iPosTable[j2] = int.Parse(value);
						}
						this.m_motor.m_motorInfos[l].m_iOffset = -this.m_motor.m_motorInfos[l].m_iPosTable[0];
						key = "Mode";
						value = iniFile.ReadValue(section, key);
						this.m_motor.m_iNDFilterMode = int.Parse(value);
					}
				}
				section = "LENS_INFO";
				key = "TotalLens";
				value = iniFile.ReadValue(section, key);
				this.m_lens.m_lensInfos = new SysParam.Lens.LensInfo[int.Parse(value)];
				for (int i2 = 0; i2 < this.m_lens.m_lensInfos.Length; i2++)
				{
					this.m_lens.m_lensInfos[i2] = new SysParam.Lens.LensInfo();
				}
				key = "SelectedLens";
				value = iniFile.ReadValue(section, key);
				this.m_lens.m_iSelectedLens = int.Parse(value);
				for (int i3 = 0; i3 < this.m_lens.m_lensInfos.Length; i3++)
				{
					section = "LENS_" + (i3 + 1).ToString();
					key = "Enable";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_bEnable = bool.Parse(value);
					key = "Name";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_strLensName = value;
					key = "Width";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_iWidth = int.Parse(value);
					key = "Height";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_iHeight = int.Parse(value);
					key = "StartX";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_iStartX = int.Parse(value);
					key = "StartY";
					value = iniFile.ReadValue(section, key);
					this.m_lens.m_lensInfos[i3].m_iStartY = int.Parse(value);
					key = "OffsetX";
					value = iniFile.ReadValue(section, key);
					if (value != null && value != "")
					{
						this.m_lens.m_lensInfos[i3].m_dOffsetX = double.Parse(value);
					}
					key = "OffsetY";
					value = iniFile.ReadValue(section, key);
					if (value != null && value != "")
					{
						this.m_lens.m_lensInfos[i3].m_dOffsetY = double.Parse(value);
					}
				}
				this.m_lens.m_selectedLensInfo = this.m_lens.m_lensInfos[this.m_lens.m_iSelectedLens];
				section = "CALIBRATION_INFO";
				key = "CurrentCalibrationType";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_type = (SysParam.Calibration.CALIBRATION_TYPE)int.Parse(value);
				section = "AUTO_CALIBRATION";
				key = "GratingCount";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_grating = new SysParam.Calibration.Grating[int.Parse(value)];
				key = "SelectedType";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iSelectedGrating = int.Parse(value);
				key = "PixelCount";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iPixelCount = int.Parse(value);
				key = "PeakThreshold";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iPeakThreshold = int.Parse(value);
				key = "CalibrationThreshold";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_calibration.m_iCalibrationThreshold = 800;
				}
				else
				{
					this.m_calibration.m_iCalibrationThreshold = int.Parse(value);
				}
				key = "PulsePerPixel";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iPulsePerPixel = int.Parse(value);
				key = "PixelWidth";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_dPixelWidth = double.Parse(value);
				key = "DefaultPixelWidth";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_calibration.m_dDefaultPixelWidth = 25.9;
				}
				else
				{
					this.m_calibration.m_dDefaultPixelWidth = double.Parse(value);
				}
				key = "PixelWidthMargin";
				value = iniFile.ReadValue(section, key);
				if (value == null || value == "")
				{
					this.m_calibration.m_dPixelWidthMargin = 0.3;
				}
				else
				{
					this.m_calibration.m_dPixelWidthMargin = double.Parse(value);
				}
				key = "RayleighCount";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_dRayleighWavelength = new double[int.Parse(value)];
				key = "SelectedRayleigh";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iSelectedRayleigh = int.Parse(value);
				key = "DefaultRayleigh";
				value = iniFile.ReadValue(section, key);
				if (value != null && value != "")
				{
					this.m_calibration.m_iDefaultRayleigh = int.Parse(value);
				}
				else
				{
					this.m_calibration.m_iDefaultRayleigh = -1;
				}
				for (int i4 = 0; i4 < this.m_calibration.m_dRayleighWavelength.Length; i4++)
				{
					key = "RayleighWavelength" + (i4 + 1).ToString();
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_dRayleighWavelength[i4] = double.Parse(value);
				}
				this.m_calibration.m_dCurrentRayleigh = this.m_calibration.m_dRayleighWavelength[this.m_calibration.m_iSelectedRayleigh];
				for (int i5 = 0; i5 < this.m_calibration.m_grating.Length; i5++)
				{
					this.m_calibration.m_grating[i5] = new SysParam.Calibration.Grating();
					section = "TYPE-" + i5.ToString();
					key = "Name";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_strName = value;
					key = "dV";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_dDv = double.Parse(value);
					key = "Groove";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_dGroove = double.Parse(value);
					for (int j3 = 0; j3 < 4; j3++)
					{
						key = "Center" + j3.ToString();
						value = iniFile.ReadValue(section, key);
						this.m_calibration.m_grating[i5].m_dCenterValue[j3] = double.Parse(value);
					}
					key = "Step";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_iStep = int.Parse(value);
					key = "TitleAngle";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_dTitleAngle = double.Parse(value);
					key = "FocalLength";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_dFocalLength = double.Parse(value);
					key = "Unit";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_iUnit = int.Parse(value);
					key = "Min";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_iMin = int.Parse(value);
					key = "Max";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_grating[i5].m_iMax = int.Parse(value);
					key = "CalibrationThreshold";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_calibration.m_grating[i5].m_iCalibrationThreshold = this.m_calibration.m_iCalibrationThreshold;
					}
					else
					{
						this.m_calibration.m_grating[i5].m_iCalibrationThreshold = int.Parse(value);
					}
					key = "TrackCentre";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_calibration.m_grating[i5].m_iTrackCentre = 0;
					}
					else
					{
						this.m_calibration.m_grating[i5].m_iTrackCentre = int.Parse(value);
					}
					key = "TrackHeight";
					value = iniFile.ReadValue(section, key);
					if (value == null || value == "")
					{
						this.m_calibration.m_grating[i5].m_iTrackHeight = 0;
					}
					else
					{
						this.m_calibration.m_grating[i5].m_iTrackHeight = int.Parse(value);
					}
				}
				this.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iUnit;
				section = "MANUAL_CALIBRATION";
				key = "PolynomialOrder";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_iPolynomialOrder = int.Parse(value);
				key = "Count";
				value = iniFile.ReadValue(section, key);
				this.m_calibration.m_dPixel = new double[int.Parse(value)];
				this.m_calibration.m_dWavelength = new double[int.Parse(value)];
				for (int i6 = 0; i6 < this.m_calibration.m_dPixel.Length; i6++)
				{
					key = "PixelPos" + (i6 + 1).ToString();
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_dPixel[i6] = double.Parse(value);
					key = "WavelengthPos" + (i6 + 1).ToString();
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_dWavelength[i6] = double.Parse(value);
				}
				if (this.m_calibration.m_type == SysParam.Calibration.CALIBRATION_TYPE.MANUAL)
				{
					key = "Unit";
					value = iniFile.ReadValue(section, key);
					this.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)int.Parse(value);
				}
				ccdType = this._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						this.m_andorEM.m_iSingleTrackCentre = this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iTrackCentre;
						this.m_andorEM.m_iSingleTrackHeight = this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iTrackHeight;
					}
				}
				else
				{
					this.m_andorIdus.m_iSingleTrackCentre = this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iTrackCentre;
					this.m_andorIdus.m_iSingleTrackHeight = this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iTrackHeight;
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Can not load config file.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				Process.GetCurrentProcess().Kill();
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00008A84 File Offset: 0x00006C84
		public void LoadParam(string strFileName)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00089738 File Offset: 0x00087938
		public void SaveParam()
		{
			IniFile iniFile = new IniFile(Environment.CurrentDirectory + "\\Config.ini");
			string section = "SYSTEM_INFO";
			string key = "CCDType";
			int num = (int)this._ccdType;
			string value = num.ToString();
			iniFile.WriteValue(section, key, value);
			key = "ImageCCDType";
			num = (int)this._imgCcdType;
			value = num.ToString();
			iniFile.WriteValue(section, key, value);
			key = "SnapshotPath";
			value = this.m_strSnapshotPath;
			iniFile.WriteValue(section, key, value);
			SysParam.CCD_TYPE ccdType = this._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					section = "ANDOR_EM";
					key = "AcquisitionMode";
					num = (int)this.m_andorEM.m_acquisitionMode;
					value = num.ToString();
					iniFile.WriteValue(section, key, value);
					key = "TriggerMode";
					num = (int)this.m_andorEM.m_triggerMode;
					value = num.ToString();
					iniFile.WriteValue(section, key, value);
					key = "ReadoutMode";
					num = (int)this.m_andorEM.m_readoutMode;
					value = num.ToString();
					iniFile.WriteValue(section, key, value);
					key = "ExposureTime";
					value = this.m_andorEM.m_fExposureTime.ToString();
					iniFile.WriteValue(section, key, value);
					key = "NumberOfAccumulation";
					value = this.m_andorEM.m_iNumOfAccum.ToString();
					iniFile.WriteValue(section, key, value);
					key = "AccumulationCycle";
					value = this.m_andorEM.m_fAccumCycle.ToString();
					iniFile.WriteValue(section, key, value);
					key = "NumberOfKinetic";
					value = this.m_andorEM.m_iNumOfKinetic.ToString();
					iniFile.WriteValue(section, key, value);
					key = "KineticCycle";
					value = this.m_andorEM.m_fKineticCycle.ToString();
					iniFile.WriteValue(section, key, value);
					key = "VSSpeedIndex";
					value = this.m_andorEM.m_iVSSpeedIdx.ToString();
					iniFile.WriteValue(section, key, value);
					key = "ReadoutRateIndex";
					value = this.m_andorEM.m_iHSReadoutRateIdx.ToString();
					iniFile.WriteValue(section, key, value);
					key = "PreAmplifierGainIndex";
					value = this.m_andorEM.m_iHSPreAmpGainIdx.ToString();
					iniFile.WriteValue(section, key, value);
					key = "ShutterMode";
					num = (int)this.m_andorEM.m_shutterMode;
					value = num.ToString();
					iniFile.WriteValue(section, key, value);
					key = "TargetTemperature";
					value = this.m_andorEM.m_iTargetTemperature.ToString();
					iniFile.WriteValue(section, key, value);
					key = "EnableCooler";
					value = this.m_andorEM.m_bEnableCooler.ToString();
					iniFile.WriteValue(section, key, value);
					key = "EnableCoolerAtStart";
					value = this.m_andorEM.m_bEnableCoolerAtStart.ToString();
					iniFile.WriteValue(section, key, value);
					key = "EnableCosmicRayFilter";
					value = this.m_andorEM.m_bEnableCosmicRayFilter.ToString();
					iniFile.WriteValue(section, key, value);
					key = "EnableEMGain";
					value = this.m_andorEM.m_bEnableEMGain.ToString();
					iniFile.WriteValue(section, key, value);
					key = "EMGain";
					value = this.m_andorEM.m_iEMGain.ToString();
					iniFile.WriteValue(section, key, value);
					key = "BaselineClamp";
					value = this.m_andorEM.m_bEnableBaselineClamp.ToString();
					iniFile.WriteValue(section, key, value);
					key = "NumberOfTrack";
					value = this.m_andorEM.m_iNumOfTrack.ToString();
					iniFile.WriteValue(section, key, value);
					for (int i = 0; i < this.m_andorEM.m_iNumOfTrack * 2; i++)
					{
						key = "Track" + i.ToString();
						value = this.m_andorEM.m_iTracks[i].ToString();
						iniFile.WriteValue(section, key, value);
					}
				}
			}
			else
			{
				section = "ANDOR_IDUS";
				key = "AcquisitionMode";
				num = (int)this.m_andorIdus.m_acquisitionMode;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
				key = "TriggerMode";
				num = (int)this.m_andorIdus.m_triggerMode;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ReadoutMode";
				num = (int)this.m_andorIdus.m_readoutMode;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ExposureTime";
				value = this.m_andorIdus.m_fExposureTime.ToString();
				iniFile.WriteValue(section, key, value);
				key = "NumberOfAccumulation";
				value = this.m_andorIdus.m_iNumOfAccum.ToString();
				iniFile.WriteValue(section, key, value);
				key = "AccumulationCycle";
				value = this.m_andorIdus.m_fAccumCycle.ToString();
				iniFile.WriteValue(section, key, value);
				key = "NumberOfKinetic";
				value = this.m_andorIdus.m_iNumOfKinetic.ToString();
				iniFile.WriteValue(section, key, value);
				key = "KineticCycle";
				value = this.m_andorIdus.m_fKineticCycle.ToString();
				iniFile.WriteValue(section, key, value);
				key = "VSSpeedIndex";
				value = this.m_andorIdus.m_iVSSpeedIdx.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ReadoutRateIndex";
				value = this.m_andorIdus.m_iHSReadoutRateIdx.ToString();
				iniFile.WriteValue(section, key, value);
				key = "PreAmplifierGainIndex";
				value = this.m_andorIdus.m_iHSPreAmpGainIdx.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ShutterMode";
				num = (int)this.m_andorIdus.m_shutterMode;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
				key = "TargetTemperature";
				value = this.m_andorIdus.m_iTargetTemperature.ToString();
				iniFile.WriteValue(section, key, value);
				key = "EnableCooler";
				value = this.m_andorIdus.m_bEnableCooler.ToString();
				iniFile.WriteValue(section, key, value);
				key = "EnableCoolerAtStart";
				value = this.m_andorIdus.m_bEnableCoolerAtStart.ToString();
				iniFile.WriteValue(section, key, value);
				key = "EnableCosmicRayFilter";
				value = this.m_andorIdus.m_bEnableCosmicRayFilter.ToString();
				iniFile.WriteValue(section, key, value);
				key = "NumberOfTrack";
				value = this.m_andorIdus.m_iNumOfTrack.ToString();
				iniFile.WriteValue(section, key, value);
				for (int j = 0; j < this.m_andorIdus.m_iNumOfTrack * 2; j++)
				{
					key = "Track" + j.ToString();
					value = this.m_andorIdus.m_iTracks[j].ToString();
					iniFile.WriteValue(section, key, value);
				}
			}
			switch (this._imgCcdType)
			{
			case SysParam.IMG_CCD_TYPE.MIGHTEX:
				section = "MIGHTEX";
				key = "Resolution";
				num = (int)this.m_mightex.m_resolution;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
				key = "GainR";
				value = this.m_mightex.m_imgControl._redGain.ToString();
				iniFile.WriteValue(section, key, value);
				key = "GainG";
				value = this.m_mightex.m_imgControl._greenGain.ToString();
				iniFile.WriteValue(section, key, value);
				key = "GainB";
				value = this.m_mightex.m_imgControl._blueGain.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartPosX";
				value = this.m_mightex.m_imgControl._xStart.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartPosY";
				value = this.m_mightex.m_imgControl._yStart.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ExposureTime";
				value = (this.m_mightex.m_imgControl._exposureTime / 1000).ToString();
				iniFile.WriteValue(section, key, value);
				key = "Mirror";
				value = Convert.ToBoolean(this.m_mightex.m_imgControl._horzMirror).ToString();
				iniFile.WriteValue(section, key, value);
				key = "Flip";
				value = Convert.ToBoolean(this.m_mightex.m_imgControl._vertFlip).ToString();
				iniFile.WriteValue(section, key, value);
				key = "Gamma";
				value = ((double)this.m_mightex.m_imgControl._gamma / 10.0).ToString();
				iniFile.WriteValue(section, key, value);
				key = "Contrast";
				value = this.m_mightex.m_imgControl._contrast.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Brightness";
				value = this.m_mightex.m_imgControl._bright.ToString();
				iniFile.WriteValue(section, key, value);
				break;
			case SysParam.IMG_CCD_TYPE.POINT_GREY:
				section = "POINT_GREY";
				key = "Width";
				value = this.m_pointGrey.m_parameter._Format.width.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Height";
				value = this.m_pointGrey.m_parameter._Format.height.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartX";
				value = this.m_pointGrey.m_parameter._Format.offsetX.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartY";
				value = this.m_pointGrey.m_parameter._Format.offsetY.ToString();
				iniFile.WriteValue(section, key, value);
				key = "FrameRate";
				value = this.m_pointGrey.m_parameter._FrameRate.absValue.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ShutterTime";
				value = this.m_pointGrey.m_parameter._Shutter.absValue.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Gain";
				value = this.m_pointGrey.m_parameter._Gain.absValue.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Brightness";
				value = this.m_pointGrey.m_parameter._Brightness.absValue.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Gamma";
				value = this.m_pointGrey.m_parameter._Gamma.absValue.ToString();
				iniFile.WriteValue(section, key, value);
				key = "WhiteBalanceRed";
				value = this.m_pointGrey.m_parameter._WhiteBalance.valueA.ToString();
				iniFile.WriteValue(section, key, value);
				key = "WhiteBalanceBlue";
				value = this.m_pointGrey.m_parameter._WhiteBalance.valueB.ToString();
				iniFile.WriteValue(section, key, value);
				key = "AutoWhiteBalance";
				value = this.m_pointGrey.m_parameter._WhiteBalance.autoManualMode.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Flip";
				value = this.m_pointGrey.m_parameter.m_bIsFlip.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Mirror";
				value = this.m_pointGrey.m_parameter.m_bIsMirror.ToString();
				iniFile.WriteValue(section, key, value);
				break;
			case SysParam.IMG_CCD_TYPE.TOUPTEK:
				section = "TOUPTEK";
				key = "Width";
				value = this.m_toupTek.m_imgControl._width.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Height";
				value = this.m_toupTek.m_imgControl._height.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartPosX";
				value = this.m_toupTek.m_imgControl._xStart.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartPosY";
				value = this.m_toupTek.m_imgControl._yStart.ToString();
				iniFile.WriteValue(section, key, value);
				key = "ExposureTime";
				value = this.m_toupTek.m_imgControl._exposureTime.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Flip";
				value = this.m_toupTek.m_imgControl._vertFlip.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Mirror";
				value = this.m_toupTek.m_imgControl._horzMirror.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Temp";
				value = this.m_toupTek.m_imgControl._temp.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Tint";
				value = this.m_toupTek.m_imgControl._tint.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Gamma";
				value = this.m_toupTek.m_imgControl._gamma.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Contrast";
				value = this.m_toupTek.m_imgControl._contrast.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Brightness";
				value = this.m_toupTek.m_imgControl._bright.ToString();
				iniFile.WriteValue(section, key, value);
				break;
			}
			section = "STAGE_INFO";
			key = "InitializeStartup";
			value = this.m_stage.m_bIsInitializeStartup.ToString();
			iniFile.WriteValue(section, key, value);
			key = "MaxX";
			value = this.m_stage.m_iStageMaxX.ToString();
			iniFile.WriteValue(section, key, value);
			key = "MaxY";
			value = this.m_stage.m_iStageMaxY.ToString();
			iniFile.WriteValue(section, key, value);
			for (int k = 0; k < this.m_stage.m_listStageAbsPos.Count; k++)
			{
				key = "Pos" + (k + 1).ToString();
				value = string.Concat(new string[]
				{
					this.m_stage.m_listStageAbsPos[k][0].ToString(),
					"/",
					this.m_stage.m_listStageAbsPos[k][1].ToString(),
					"/",
					this.m_stage.m_listStageAbsPos[k][2].ToString()
				});
				iniFile.WriteValue(section, key, value);
			}
			for (int l = 0; l < this.m_motor.m_iTotalMotors; l++)
			{
				section = "MOTOR_" + (l + 1).ToString();
				switch (this.m_motor.m_motorInfos[l].m_type)
				{
				case SysParam.Motor.MOTOR_TYPE.LASER_FILTER:
					section = "LASER_FILTER";
					if (this.m_motor.m_strLaserFilterKeys != null && this.m_motor.m_strLaserFilterKeys.Length != 0)
					{
						for (int m = 0; m < this.m_motor.m_strLaserFilterKeys.Length; m++)
						{
							key = this.m_motor.m_strLaserFilterKeys[m];
							value = this.m_motor.m_motorInfos[l].m_iPosTable[m].ToString();
							iniFile.WriteValue(section, key, value);
						}
					}
					break;
				}
			}
			section = "LENS_INFO";
			key = "TotalLens";
			value = this.m_lens.m_lensInfos.Length.ToString();
			iniFile.WriteValue(section, key, value);
			key = "SelectedLens";
			value = this.m_lens.m_iSelectedLens.ToString();
			iniFile.WriteValue(section, key, value);
			for (int n = 0; n < this.m_lens.m_lensInfos.Length; n++)
			{
				section = "LENS_" + (n + 1).ToString();
				key = "Enable";
				value = this.m_lens.m_lensInfos[n].m_bEnable.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Name";
				value = this.m_lens.m_lensInfos[n].m_strLensName;
				iniFile.WriteValue(section, key, value);
				key = "Width";
				value = this.m_lens.m_lensInfos[n].m_iWidth.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Height";
				value = this.m_lens.m_lensInfos[n].m_iHeight.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartX";
				value = this.m_lens.m_lensInfos[n].m_iStartX.ToString();
				iniFile.WriteValue(section, key, value);
				key = "StartY";
				value = this.m_lens.m_lensInfos[n].m_iStartY.ToString();
				iniFile.WriteValue(section, key, value);
				key = "OffsetX";
				value = this.m_lens.m_lensInfos[n].m_dOffsetX.ToString();
				iniFile.WriteValue(section, key, value);
				key = "OffsetY";
				value = this.m_lens.m_lensInfos[n].m_dOffsetY.ToString();
				iniFile.WriteValue(section, key, value);
			}
			section = "CALIBRATION_INFO";
			key = "CurrentCalibrationType";
			num = (int)this.m_calibration.m_type;
			value = num.ToString();
			iniFile.WriteValue(section, key, value);
			section = "AUTO_CALIBRATION";
			key = "GratingCount";
			value = this.m_calibration.m_grating.Length.ToString();
			iniFile.WriteValue(section, key, value);
			key = "SelectedType";
			value = this.m_calibration.m_iSelectedGrating.ToString();
			iniFile.WriteValue(section, key, value);
			key = "PixelCount";
			value = this.m_calibration.m_iPixelCount.ToString();
			iniFile.WriteValue(section, key, value);
			key = "PeakThreshold";
			value = this.m_calibration.m_iPeakThreshold.ToString();
			iniFile.WriteValue(section, key, value);
			key = "PulsePerPixel";
			value = this.m_calibration.m_iPulsePerPixel.ToString();
			iniFile.WriteValue(section, key, value);
			key = "PixelWidth";
			value = this.m_calibration.m_dPixelWidth.ToString();
			iniFile.WriteValue(section, key, value);
			key = "RayleighCount";
			value = this.m_calibration.m_dRayleighWavelength.Length.ToString();
			iniFile.WriteValue(section, key, value);
			key = "SelectedRayleigh";
			value = this.m_calibration.m_iSelectedRayleigh.ToString();
			iniFile.WriteValue(section, key, value);
			for (int i2 = 0; i2 < this.m_calibration.m_dRayleighWavelength.Length; i2++)
			{
				key = "RayleighWavelength" + (i2 + 1).ToString();
				value = this.m_calibration.m_dRayleighWavelength[i2].ToString();
				iniFile.WriteValue(section, key, value);
			}
			for (int i3 = 0; i3 < this.m_calibration.m_grating.Length; i3++)
			{
				section = "TYPE-" + i3.ToString();
				key = "Name";
				value = this.m_calibration.m_grating[i3].m_strName;
				iniFile.WriteValue(section, key, value);
				key = "dV";
				value = this.m_calibration.m_grating[i3].m_dDv.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Groove";
				value = this.m_calibration.m_grating[i3].m_dGroove.ToString();
				iniFile.WriteValue(section, key, value);
				for (int j2 = 0; j2 < 4; j2++)
				{
					key = "Center" + j2.ToString();
					value = this.m_calibration.m_grating[i3].m_dCenterValue[j2].ToString();
					iniFile.WriteValue(section, key, value);
				}
				key = "Step";
				value = this.m_calibration.m_grating[i3].m_iStep.ToString();
				iniFile.WriteValue(section, key, value);
				key = "TitleAngle";
				value = this.m_calibration.m_grating[i3].m_dTitleAngle.ToString();
				iniFile.WriteValue(section, key, value);
				key = "FocalLength";
				value = this.m_calibration.m_grating[i3].m_dFocalLength.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Unit";
				value = this.m_calibration.m_grating[this.m_calibration.m_iSelectedGrating].m_iUnit.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Min";
				value = this.m_calibration.m_grating[i3].m_iMin.ToString();
				iniFile.WriteValue(section, key, value);
				key = "Max";
				value = this.m_calibration.m_grating[i3].m_iMax.ToString();
				iniFile.WriteValue(section, key, value);
			}
			section = "MANUAL_CALIBRATION";
			key = "PolynomialOrder";
			value = this.m_calibration.m_iPolynomialOrder.ToString();
			iniFile.WriteValue(section, key, value);
			key = "Count";
			value = this.m_calibration.m_dPixel.Length.ToString();
			iniFile.WriteValue(section, key, value);
			for (int i4 = 0; i4 < this.m_calibration.m_dPixel.Length; i4++)
			{
				key = "PixelPos" + (i4 + 1).ToString();
				value = this.m_calibration.m_dPixel[i4].ToString();
				iniFile.WriteValue(section, key, value);
				key = "WavelengthPos" + (i4 + 1).ToString();
				value = this.m_calibration.m_dWavelength[i4].ToString();
				iniFile.WriteValue(section, key, value);
			}
			if (this.m_calibration.m_type == SysParam.Calibration.CALIBRATION_TYPE.MANUAL)
			{
				key = "Unit";
				num = (int)this.m_calibration.m_unit;
				value = num.ToString();
				iniFile.WriteValue(section, key, value);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00008A84 File Offset: 0x00006C84
		public void SaveParam(string strFileName)
		{
		}

		// Token: 0x040005C7 RID: 1479
		public SysParam.SYSTEM_TYPE _systemType;

		// Token: 0x040005C8 RID: 1480
		public SysParam.CCD_TYPE _ccdType;

		// Token: 0x040005C9 RID: 1481
		public SysParam.IMG_CCD_TYPE _imgCcdType;

		// Token: 0x040005CA RID: 1482
		public SysParam.GRATING_TYPE _gratingType;

		// Token: 0x040005CB RID: 1483
		public SysParam.AndorIdus m_andorIdus;

		// Token: 0x040005CC RID: 1484
		public SysParam.AndorEM m_andorEM;

		// Token: 0x040005CD RID: 1485
		public SysParam.Mightex m_mightex;

		// Token: 0x040005CE RID: 1486
		public SysParam.PointGrey m_pointGrey;

		// Token: 0x040005CF RID: 1487
		public SysParam.ToupTek m_toupTek;

		// Token: 0x040005D0 RID: 1488
		public SysParam.Stage m_stage;

		// Token: 0x040005D1 RID: 1489
		public SysParam.Motor m_motor;

		// Token: 0x040005D2 RID: 1490
		public SysParam.Lens m_lens;

		// Token: 0x040005D3 RID: 1491
		public SysParam.Calibration m_calibration;

		// Token: 0x040005D4 RID: 1492
		public string m_strSnapshotPath;

		// Token: 0x040005D5 RID: 1493
		public bool m_bEnableEngineerSetup;

		// Token: 0x0200007E RID: 126
		public enum SYSTEM_TYPE
		{
			// Token: 0x0400081B RID: 2075
			ORG,
			// Token: 0x0400081C RID: 2076
			CFG
		}

		// Token: 0x0200007F RID: 127
		public enum CCD_TYPE
		{
			// Token: 0x0400081E RID: 2078
			ANDOR_IDUS,
			// Token: 0x0400081F RID: 2079
			ANDOR_EM
		}

		// Token: 0x02000080 RID: 128
		public enum IMG_CCD_TYPE
		{
			// Token: 0x04000821 RID: 2081
			MIGHTEX,
			// Token: 0x04000822 RID: 2082
			POINT_GREY,
			// Token: 0x04000823 RID: 2083
			TOUPTEK
		}

		// Token: 0x02000081 RID: 129
		public enum GRATING_TYPE
		{
			// Token: 0x04000825 RID: 2085
			HARMONIC,
			// Token: 0x04000826 RID: 2086
			ENCODER,
			// Token: 0x04000827 RID: 2087
			COMBINED_ENCODER
		}

		// Token: 0x02000082 RID: 130
		public class AndorIdus : ICloneable
		{
			// Token: 0x06000647 RID: 1607 RVA: 0x000915CC File Offset: 0x0008F7CC
			public object Clone()
			{
				SysParam.AndorIdus andorIdus = new SysParam.AndorIdus();
				andorIdus.m_acquisitionMode = this.m_acquisitionMode;
				andorIdus.m_readoutMode = this.m_readoutMode;
				andorIdus.m_triggerMode = this.m_triggerMode;
				andorIdus.m_shutterMode = this.m_shutterMode;
				andorIdus.m_accumulationType = this.m_accumulationType;
				andorIdus.m_andorCaps = this.m_andorCaps;
				andorIdus.m_strHeadModel = this.m_strHeadModel;
				andorIdus.m_bEnableCooler = this.m_bEnableCooler;
				andorIdus.m_bEnableCoolerAtStart = this.m_bEnableCoolerAtStart;
				andorIdus.m_bEnableCosmicRayFilter = this.m_bEnableCosmicRayFilter;
				andorIdus.m_bIsReverse = this.m_bIsReverse;
				andorIdus.m_iTargetTemperature = this.m_iTargetTemperature;
				andorIdus.m_iCurrentTemperature = this.m_iCurrentTemperature;
				andorIdus.m_iMinTemperature = this.m_iMinTemperature;
				andorIdus.m_iMaxTemperature = this.m_iMaxTemperature;
				andorIdus.m_iXPixels = this.m_iXPixels;
				andorIdus.m_iYPixels = this.m_iYPixels;
				andorIdus.m_iDataLength = this.m_iDataLength;
				andorIdus.m_iFirst = this.m_iFirst;
				andorIdus.m_iLast = this.m_iLast;
				andorIdus.m_iValidFirst = this.m_iValidFirst;
				andorIdus.m_iValidLast = this.m_iValidLast;
				andorIdus.m_iNumOfAccum = this.m_iNumOfAccum;
				andorIdus.m_iNumOfKinetic = this.m_iNumOfKinetic;
				andorIdus.m_iShutterOpenTime = this.m_iShutterOpenTime;
				andorIdus.m_iShutterCloseTime = this.m_iShutterCloseTime;
				andorIdus.m_iVSSpeedIdx = this.m_iVSSpeedIdx;
				andorIdus.m_iHSReadoutRateIdx = this.m_iHSReadoutRateIdx;
				andorIdus.m_iHSPreAmpGainIdx = this.m_iHSPreAmpGainIdx;
				andorIdus.m_iAcqCount = this.m_iAcqCount;
				andorIdus.m_iDeadColumn = this.m_iDeadColumn;
				andorIdus.m_iNumOfTrack = this.m_iNumOfTrack;
				if (this.m_iTracks != null && this.m_iTracks.Length != 0)
				{
					andorIdus.m_iTracks = new int[this.m_iTracks.Length];
					Array.Copy(this.m_iTracks, andorIdus.m_iTracks, this.m_iTracks.Length);
				}
				andorIdus.m_fExposureTime = this.m_fExposureTime;
				andorIdus.m_fAccumCycle = this.m_fAccumCycle;
				andorIdus.m_fKineticCycle = this.m_fKineticCycle;
				andorIdus.m_fCurrentVSSpeed = this.m_fCurrentVSSpeed;
				andorIdus.m_fCurrentHSReadoutRate = this.m_fCurrentHSReadoutRate;
				andorIdus.m_fCurrentHSPreAmpGain = this.m_fCurrentHSPreAmpGain;
				if (this.m_fVSSpeeds != null && this.m_fVSSpeeds.Length != 0)
				{
					andorIdus.m_fVSSpeeds = new float[this.m_fVSSpeeds.Length];
					Array.Copy(this.m_fVSSpeeds, andorIdus.m_fVSSpeeds, this.m_fVSSpeeds.Length);
				}
				if (this.m_fHSPreAmpGains != null && this.m_fHSPreAmpGains.Length != 0)
				{
					andorIdus.m_fHSPreAmpGains = new float[this.m_fHSPreAmpGains.Length];
					Array.Copy(this.m_fHSPreAmpGains, andorIdus.m_fHSPreAmpGains, this.m_fHSPreAmpGains.Length);
				}
				if (this.m_fHSReadoutRates != null && this.m_fHSReadoutRates.Length != 0)
				{
					andorIdus.m_fHSReadoutRates = new float[this.m_fHSReadoutRates.Length];
					Array.Copy(this.m_fHSReadoutRates, andorIdus.m_fHSReadoutRates, this.m_fHSReadoutRates.Length);
				}
				andorIdus.m_defaultAcquisitionMode = this.m_defaultAcquisitionMode;
				andorIdus.m_defaultReadoutMode = this.m_defaultReadoutMode;
				andorIdus.m_fDefaultExposureTime = this.m_fDefaultExposureTime;
				andorIdus.m_iDefaultHSReadoutRateIdx = this.m_iDefaultHSReadoutRateIdx;
				andorIdus.m_iDefaultHSPreAmpGainIdx = this.m_iDefaultHSPreAmpGainIdx;
				andorIdus.m_iDefaultVSSpeedIdx = this.m_iDefaultVSSpeedIdx;
				andorIdus.m_iDefaultTemperature = this.m_iDefaultTemperature;
				andorIdus.m_iSingleTrackCentre = this.m_iSingleTrackCentre;
				andorIdus.m_iSingleTrackHeight = this.m_iSingleTrackHeight;
				return andorIdus;
			}

			// Token: 0x04000828 RID: 2088
			public SysParam.AndorIdus.ACQUISITION_MODE m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;

			// Token: 0x04000829 RID: 2089
			public SysParam.AndorIdus.READOUT_MODE m_readoutMode;

			// Token: 0x0400082A RID: 2090
			public SysParam.AndorIdus.TRIGGER_MODE m_triggerMode;

			// Token: 0x0400082B RID: 2091
			public SysParam.AndorIdus.SHUTTER_MODE m_shutterMode;

			// Token: 0x0400082C RID: 2092
			public SysParam.AndorIdus.ACCUMULATION_TYPE m_accumulationType;

			// Token: 0x0400082D RID: 2093
			public AndorSDK.AndorCapabilities m_andorCaps;

			// Token: 0x0400082E RID: 2094
			public string m_strHeadModel;

			// Token: 0x0400082F RID: 2095
			public bool m_bEnableCooler;

			// Token: 0x04000830 RID: 2096
			public bool m_bEnableCoolerAtStart;

			// Token: 0x04000831 RID: 2097
			public bool m_bEnableCosmicRayFilter;

			// Token: 0x04000832 RID: 2098
			public bool m_bIsReverse;

			// Token: 0x04000833 RID: 2099
			public int m_iTargetTemperature;

			// Token: 0x04000834 RID: 2100
			public int m_iCurrentTemperature;

			// Token: 0x04000835 RID: 2101
			public int m_iMinTemperature;

			// Token: 0x04000836 RID: 2102
			public int m_iMaxTemperature;

			// Token: 0x04000837 RID: 2103
			public int m_iXPixels;

			// Token: 0x04000838 RID: 2104
			public int m_iYPixels;

			// Token: 0x04000839 RID: 2105
			public int m_iDataLength;

			// Token: 0x0400083A RID: 2106
			public int m_iFirst;

			// Token: 0x0400083B RID: 2107
			public int m_iLast;

			// Token: 0x0400083C RID: 2108
			public int m_iValidFirst;

			// Token: 0x0400083D RID: 2109
			public int m_iValidLast;

			// Token: 0x0400083E RID: 2110
			public int m_iNumOfAccum;

			// Token: 0x0400083F RID: 2111
			public int m_iNumOfKinetic;

			// Token: 0x04000840 RID: 2112
			public int m_iShutterOpenTime;

			// Token: 0x04000841 RID: 2113
			public int m_iShutterCloseTime;

			// Token: 0x04000842 RID: 2114
			public int m_iVSSpeedIdx;

			// Token: 0x04000843 RID: 2115
			public int m_iHSReadoutRateIdx;

			// Token: 0x04000844 RID: 2116
			public int m_iHSPreAmpGainIdx;

			// Token: 0x04000845 RID: 2117
			public int m_iNumOfTrack;

			// Token: 0x04000846 RID: 2118
			public int[] m_iTracks;

			// Token: 0x04000847 RID: 2119
			public int m_iAcqCount;

			// Token: 0x04000848 RID: 2120
			public int m_iDeadColumn;

			// Token: 0x04000849 RID: 2121
			public int m_iSingleTrackCentre;

			// Token: 0x0400084A RID: 2122
			public int m_iSingleTrackHeight;

			// Token: 0x0400084B RID: 2123
			public float m_fExposureTime;

			// Token: 0x0400084C RID: 2124
			public float m_fAccumCycle;

			// Token: 0x0400084D RID: 2125
			public float m_fKineticCycle;

			// Token: 0x0400084E RID: 2126
			public float m_fCurrentVSSpeed;

			// Token: 0x0400084F RID: 2127
			public float m_fCurrentHSPreAmpGain;

			// Token: 0x04000850 RID: 2128
			public float m_fCurrentHSReadoutRate;

			// Token: 0x04000851 RID: 2129
			public float[] m_fVSSpeeds;

			// Token: 0x04000852 RID: 2130
			public float[] m_fHSPreAmpGains;

			// Token: 0x04000853 RID: 2131
			public float[] m_fHSReadoutRates;

			// Token: 0x04000854 RID: 2132
			public SysParam.AndorIdus.ACQUISITION_MODE m_defaultAcquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;

			// Token: 0x04000855 RID: 2133
			public SysParam.AndorIdus.READOUT_MODE m_defaultReadoutMode;

			// Token: 0x04000856 RID: 2134
			public float m_fDefaultExposureTime;

			// Token: 0x04000857 RID: 2135
			public int m_iDefaultHSReadoutRateIdx;

			// Token: 0x04000858 RID: 2136
			public int m_iDefaultHSPreAmpGainIdx;

			// Token: 0x04000859 RID: 2137
			public int m_iDefaultVSSpeedIdx;

			// Token: 0x0400085A RID: 2138
			public int m_iDefaultTemperature;

			// Token: 0x0200008E RID: 142
			public enum ACQUISITION_MODE
			{
				// Token: 0x040008CE RID: 2254
				SINGLE = 1,
				// Token: 0x040008CF RID: 2255
				ACCUMULATE,
				// Token: 0x040008D0 RID: 2256
				KINETIC,
				// Token: 0x040008D1 RID: 2257
				RUN_TIL_ABORT = 5
			}

			// Token: 0x0200008F RID: 143
			public enum READOUT_MODE
			{
				// Token: 0x040008D3 RID: 2259
				FVB,
				// Token: 0x040008D4 RID: 2260
				MULTI_TRACK = 2,
				// Token: 0x040008D5 RID: 2261
				SINGLE_TRACK,
				// Token: 0x040008D6 RID: 2262
				IMAGE
			}

			// Token: 0x02000090 RID: 144
			public enum TRIGGER_MODE
			{
				// Token: 0x040008D8 RID: 2264
				INTERNAL
			}

			// Token: 0x02000091 RID: 145
			public enum SHUTTER_MODE
			{
				// Token: 0x040008DA RID: 2266
				FULLY_AUTO,
				// Token: 0x040008DB RID: 2267
				PERMANENTLY_OPEN,
				// Token: 0x040008DC RID: 2268
				PERMANENTLY_CLOSE,
				// Token: 0x040008DD RID: 2269
				OPEN_FOR_FVB_SERIES = 4,
				// Token: 0x040008DE RID: 2270
				OPEN_FOR_ANY_SERIES
			}

			// Token: 0x02000092 RID: 146
			public enum ACCUMULATION_TYPE
			{
				// Token: 0x040008E0 RID: 2272
				SUM,
				// Token: 0x040008E1 RID: 2273
				AVERAGE
			}
		}

		// Token: 0x02000083 RID: 131
		public class AndorEM
		{
			// Token: 0x06000649 RID: 1609 RVA: 0x00091920 File Offset: 0x0008FB20
			public object Clone()
			{
				SysParam.AndorEM param = new SysParam.AndorEM();
				param.m_acquisitionMode = this.m_acquisitionMode;
				param.m_readoutMode = this.m_readoutMode;
				param.m_triggerMode = this.m_triggerMode;
				param.m_shutterMode = this.m_shutterMode;
				param.m_accumulationType = this.m_accumulationType;
				param.m_andorCaps = this.m_andorCaps;
				param.m_strHeadModel = this.m_strHeadModel;
				param.m_bEnableCooler = this.m_bEnableCooler;
				param.m_bEnableCoolerAtStart = this.m_bEnableCoolerAtStart;
				param.m_bEnableCosmicRayFilter = this.m_bEnableCosmicRayFilter;
				param.m_bIsReverse = this.m_bIsReverse;
				param.m_iTargetTemperature = this.m_iTargetTemperature;
				param.m_iCurrentTemperature = this.m_iCurrentTemperature;
				param.m_iMinTemperature = this.m_iMinTemperature;
				param.m_iMaxTemperature = this.m_iMaxTemperature;
				param.m_iXPixels = this.m_iXPixels;
				param.m_iYPixels = this.m_iYPixels;
				param.m_iDataLength = this.m_iDataLength;
				param.m_iFirst = this.m_iFirst;
				param.m_iLast = this.m_iLast;
				param.m_iValidFirst = this.m_iValidFirst;
				param.m_iValidLast = this.m_iValidLast;
				param.m_iNumOfAccum = this.m_iNumOfAccum;
				param.m_iNumOfKinetic = this.m_iNumOfKinetic;
				param.m_iShutterOpenTime = this.m_iShutterOpenTime;
				param.m_iShutterCloseTime = this.m_iShutterCloseTime;
				param.m_iVSSpeedIdx = this.m_iVSSpeedIdx;
				param.m_iHSReadoutRateIdx = this.m_iHSReadoutRateIdx;
				param.m_iHSPreAmpGainIdx = this.m_iHSPreAmpGainIdx;
				param.m_iAcqCount = this.m_iAcqCount;
				param.m_iDeadColumn = this.m_iDeadColumn;
				param.m_iNumOfTrack = this.m_iNumOfTrack;
				if (this.m_iTracks != null && this.m_iTracks.Length != 0)
				{
					param.m_iTracks = new int[this.m_iTracks.Length];
					Array.Copy(this.m_iTracks, param.m_iTracks, this.m_iTracks.Length);
				}
				param.m_fExposureTime = this.m_fExposureTime;
				param.m_fAccumCycle = this.m_fAccumCycle;
				param.m_fKineticCycle = this.m_fKineticCycle;
				param.m_fCurrentVSSpeed = this.m_fCurrentVSSpeed;
				param.m_fCurrentHSReadoutRate = this.m_fCurrentHSReadoutRate;
				param.m_fCurrentHSPreAmpGain = this.m_fCurrentHSPreAmpGain;
				if (this.m_fVSSpeeds != null && this.m_fVSSpeeds.Length != 0)
				{
					param.m_fVSSpeeds = new float[this.m_fVSSpeeds.Length];
					Array.Copy(this.m_fVSSpeeds, param.m_fVSSpeeds, this.m_fVSSpeeds.Length);
				}
				if (this.m_fHSPreAmpGains != null && this.m_fHSPreAmpGains.Length != 0)
				{
					param.m_fHSPreAmpGains = new float[this.m_fHSPreAmpGains.Length];
					Array.Copy(this.m_fHSPreAmpGains, param.m_fHSPreAmpGains, this.m_fHSPreAmpGains.Length);
				}
				if (this.m_fHSReadoutRates != null && this.m_fHSReadoutRates.Length != 0)
				{
					param.m_fHSReadoutRates = new float[this.m_fHSReadoutRates.Length];
					Array.Copy(this.m_fHSReadoutRates, param.m_fHSReadoutRates, this.m_fHSReadoutRates.Length);
				}
				param.m_bEnableEMGain = this.m_bEnableEMGain;
				param.m_iMinEMGain = this.m_iMinEMGain;
				param.m_iMaxEMGain = this.m_iMaxEMGain;
				param.m_iEMGain = this.m_iEMGain;
				param.m_bEnableBaselineClamp = this.m_bEnableBaselineClamp;
				param.m_defaultAcquisitionMode = this.m_defaultAcquisitionMode;
				param.m_defaultReadoutMode = this.m_defaultReadoutMode;
				param.m_fDefaultExposureTime = this.m_fDefaultExposureTime;
				param.m_iDefaultHSReadoutRateIdx = this.m_iDefaultHSReadoutRateIdx;
				param.m_iDefaultHSPreAmpgainIdx = this.m_iDefaultHSPreAmpgainIdx;
				param.m_iDefaultVSSpeedIdx = this.m_iDefaultVSSpeedIdx;
				param.m_iDefaultTemperature = this.m_iDefaultTemperature;
				param.m_iSingleTrackCentre = this.m_iSingleTrackCentre;
				param.m_iSingleTrackHeight = this.m_iSingleTrackHeight;
				return param;
			}

			// Token: 0x0400085B RID: 2139
			public SysParam.AndorEM.ACQUISITION_MODE m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;

			// Token: 0x0400085C RID: 2140
			public SysParam.AndorEM.READOUT_MODE m_readoutMode;

			// Token: 0x0400085D RID: 2141
			public SysParam.AndorEM.TRIGGER_MODE m_triggerMode;

			// Token: 0x0400085E RID: 2142
			public SysParam.AndorEM.SHUTTER_MODE m_shutterMode;

			// Token: 0x0400085F RID: 2143
			public SysParam.AndorEM.ACCUMULATION_TYPE m_accumulationType;

			// Token: 0x04000860 RID: 2144
			public AndorSDK.AndorCapabilities m_andorCaps;

			// Token: 0x04000861 RID: 2145
			public string m_strHeadModel;

			// Token: 0x04000862 RID: 2146
			public bool m_bEnableCooler;

			// Token: 0x04000863 RID: 2147
			public bool m_bEnableCoolerAtStart;

			// Token: 0x04000864 RID: 2148
			public bool m_bEnableCosmicRayFilter;

			// Token: 0x04000865 RID: 2149
			public bool m_bIsReverse;

			// Token: 0x04000866 RID: 2150
			public bool m_bEnableEMGain;

			// Token: 0x04000867 RID: 2151
			public bool m_bEnableBaselineClamp;

			// Token: 0x04000868 RID: 2152
			public int m_iTargetTemperature;

			// Token: 0x04000869 RID: 2153
			public int m_iCurrentTemperature;

			// Token: 0x0400086A RID: 2154
			public int m_iMinTemperature;

			// Token: 0x0400086B RID: 2155
			public int m_iMaxTemperature;

			// Token: 0x0400086C RID: 2156
			public int m_iXPixels;

			// Token: 0x0400086D RID: 2157
			public int m_iYPixels;

			// Token: 0x0400086E RID: 2158
			public int m_iDataLength;

			// Token: 0x0400086F RID: 2159
			public int m_iFirst;

			// Token: 0x04000870 RID: 2160
			public int m_iLast;

			// Token: 0x04000871 RID: 2161
			public int m_iValidFirst;

			// Token: 0x04000872 RID: 2162
			public int m_iValidLast;

			// Token: 0x04000873 RID: 2163
			public int m_iNumOfAccum;

			// Token: 0x04000874 RID: 2164
			public int m_iNumOfKinetic;

			// Token: 0x04000875 RID: 2165
			public int m_iShutterOpenTime;

			// Token: 0x04000876 RID: 2166
			public int m_iShutterCloseTime;

			// Token: 0x04000877 RID: 2167
			public int m_iVSSpeedIdx;

			// Token: 0x04000878 RID: 2168
			public int m_iHSReadoutRateIdx;

			// Token: 0x04000879 RID: 2169
			public int m_iHSPreAmpGainIdx;

			// Token: 0x0400087A RID: 2170
			public int m_iNumOfTrack;

			// Token: 0x0400087B RID: 2171
			public int[] m_iTracks;

			// Token: 0x0400087C RID: 2172
			public int m_iAcqCount;

			// Token: 0x0400087D RID: 2173
			public int m_iDeadColumn;

			// Token: 0x0400087E RID: 2174
			public int m_iSingleTrackCentre;

			// Token: 0x0400087F RID: 2175
			public int m_iSingleTrackHeight;

			// Token: 0x04000880 RID: 2176
			public int m_iMinEMGain;

			// Token: 0x04000881 RID: 2177
			public int m_iMaxEMGain;

			// Token: 0x04000882 RID: 2178
			public int m_iEMGain;

			// Token: 0x04000883 RID: 2179
			public float m_fExposureTime;

			// Token: 0x04000884 RID: 2180
			public float m_fAccumCycle;

			// Token: 0x04000885 RID: 2181
			public float m_fKineticCycle;

			// Token: 0x04000886 RID: 2182
			public float m_fCurrentVSSpeed;

			// Token: 0x04000887 RID: 2183
			public float m_fCurrentHSPreAmpGain;

			// Token: 0x04000888 RID: 2184
			public float m_fCurrentHSReadoutRate;

			// Token: 0x04000889 RID: 2185
			public float[] m_fVSSpeeds;

			// Token: 0x0400088A RID: 2186
			public float[] m_fHSPreAmpGains;

			// Token: 0x0400088B RID: 2187
			public float[] m_fHSReadoutRates;

			// Token: 0x0400088C RID: 2188
			public SysParam.AndorEM.ACQUISITION_MODE m_defaultAcquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;

			// Token: 0x0400088D RID: 2189
			public SysParam.AndorEM.READOUT_MODE m_defaultReadoutMode;

			// Token: 0x0400088E RID: 2190
			public float m_fDefaultExposureTime;

			// Token: 0x0400088F RID: 2191
			public int m_iDefaultHSReadoutRateIdx;

			// Token: 0x04000890 RID: 2192
			public int m_iDefaultHSPreAmpgainIdx;

			// Token: 0x04000891 RID: 2193
			public int m_iDefaultVSSpeedIdx;

			// Token: 0x04000892 RID: 2194
			public int m_iDefaultTemperature;

			// Token: 0x02000093 RID: 147
			public enum ACQUISITION_MODE
			{
				// Token: 0x040008E3 RID: 2275
				SINGLE = 1,
				// Token: 0x040008E4 RID: 2276
				ACCUMULATE,
				// Token: 0x040008E5 RID: 2277
				KINETIC,
				// Token: 0x040008E6 RID: 2278
				RUN_TIL_ABORT = 5
			}

			// Token: 0x02000094 RID: 148
			public enum READOUT_MODE
			{
				// Token: 0x040008E8 RID: 2280
				FVB,
				// Token: 0x040008E9 RID: 2281
				IMAGE = 4,
				// Token: 0x040008EA RID: 2282
				SINGLE_TRACK = 3,
				// Token: 0x040008EB RID: 2283
				MULTI_TRACK = 2
			}

			// Token: 0x02000095 RID: 149
			public enum TRIGGER_MODE
			{
				// Token: 0x040008ED RID: 2285
				INTERNAL
			}

			// Token: 0x02000096 RID: 150
			public enum SHUTTER_MODE
			{
				// Token: 0x040008EF RID: 2287
				FULLY_AUTO,
				// Token: 0x040008F0 RID: 2288
				PERMANENTLY_OPEN,
				// Token: 0x040008F1 RID: 2289
				PERMANENTLY_CLOSE,
				// Token: 0x040008F2 RID: 2290
				OPEN_FOR_FVB_SERIES = 4,
				// Token: 0x040008F3 RID: 2291
				OPEN_FOR_ANY_SERIES
			}

			// Token: 0x02000097 RID: 151
			public enum ACCUMULATION_TYPE
			{
				// Token: 0x040008F5 RID: 2293
				SUM,
				// Token: 0x040008F6 RID: 2294
				AVERAGE
			}
		}

		// Token: 0x02000084 RID: 132
		public class Mightex : ICloneable
		{
			// Token: 0x0600064B RID: 1611 RVA: 0x00091CB0 File Offset: 0x0008FEB0
			public object Clone()
			{
				SysParam.Mightex mightex = new SysParam.Mightex();
				mightex.m_resolution = this.m_resolution;
				mightex.m_imgControl._resolution = this.m_imgControl._resolution;
				mightex.m_imgControl._rowSize = this.m_imgControl._rowSize;
				mightex.m_imgControl._columnSize = this.m_imgControl._columnSize;
				mightex.m_imgControl._binMode = this.m_imgControl._binMode;
				mightex.m_imgControl._xStart = this.m_imgControl._xStart;
				mightex.m_imgControl._yStart = this.m_imgControl._yStart;
				mightex.m_imgControl._greenGain = this.m_imgControl._greenGain;
				mightex.m_imgControl._blueGain = this.m_imgControl._blueGain;
				mightex.m_imgControl._redGain = this.m_imgControl._redGain;
				mightex.m_imgControl._exposureTime = this.m_imgControl._exposureTime;
				mightex.m_imgControl._gamma = this.m_imgControl._gamma;
				mightex.m_imgControl._contrast = this.m_imgControl._contrast;
				mightex.m_imgControl._bright = this.m_imgControl._bright;
				mightex.m_imgControl._sharpLevel = this.m_imgControl._sharpLevel;
				mightex.m_imgControl._blkWhtMode = this.m_imgControl._blkWhtMode;
				mightex.m_imgControl._horzMirror = this.m_imgControl._horzMirror;
				mightex.m_imgControl._vertFlip = this.m_imgControl._vertFlip;
				return mightex;
			}

			// Token: 0x04000893 RID: 2195
			public SysParam.Mightex.RESOLUTION m_resolution = SysParam.Mightex.RESOLUTION.VGA;

			// Token: 0x04000894 RID: 2196
			public SysParam.Mightex.ImageControl m_imgControl;

			// Token: 0x02000098 RID: 152
			public enum IMAGES
			{
				// Token: 0x040008F8 RID: 2296
				RAW,
				// Token: 0x040008F9 RID: 2297
				BMP,
				// Token: 0x040008FA RID: 2298
				JPG
			}

			// Token: 0x02000099 RID: 153
			public enum CAM_WORKMODE
			{
				// Token: 0x040008FC RID: 2300
				VIDEO,
				// Token: 0x040008FD RID: 2301
				EXT_TRIG
			}

			// Token: 0x0200009A RID: 154
			public enum FRAME_TYPE
			{
				// Token: 0x040008FF RID: 2303
				RAW,
				// Token: 0x04000900 RID: 2304
				DIB
			}

			// Token: 0x0200009B RID: 155
			public enum SHARPNESS_LEV
			{
				// Token: 0x04000902 RID: 2306
				NORMAL,
				// Token: 0x04000903 RID: 2307
				SHARP,
				// Token: 0x04000904 RID: 2308
				SHARPER,
				// Token: 0x04000905 RID: 2309
				SHARPEST
			}

			// Token: 0x0200009C RID: 156
			public enum RESOLUTION
			{
				// Token: 0x04000907 RID: 2311
				TINY,
				// Token: 0x04000908 RID: 2312
				LITTLE,
				// Token: 0x04000909 RID: 2313
				SMALL,
				// Token: 0x0400090A RID: 2314
				MOBILE,
				// Token: 0x0400090B RID: 2315
				VGA,
				// Token: 0x0400090C RID: 2316
				SVGA,
				// Token: 0x0400090D RID: 2317
				UVGA,
				// Token: 0x0400090E RID: 2318
				VGALARGE,
				// Token: 0x0400090F RID: 2319
				CUSTOM
			}

			// Token: 0x0200009D RID: 157
			public enum CAMERA_BIT
			{
				// Token: 0x04000911 RID: 2321
				BIT_8_CAMERA = 8,
				// Token: 0x04000912 RID: 2322
				BIT_10_CAMERA = 10
			}

			// Token: 0x0200009E RID: 158
			public struct ImageControl
			{
				// Token: 0x04000913 RID: 2323
				[XmlElement("Revision")]
				public SysParam.Mightex.RESOLUTION _resolution;

				// Token: 0x04000914 RID: 2324
				public int _rowSize;

				// Token: 0x04000915 RID: 2325
				public int _columnSize;

				// Token: 0x04000916 RID: 2326
				public int _binMode;

				// Token: 0x04000917 RID: 2327
				public int _xStart;

				// Token: 0x04000918 RID: 2328
				public int _yStart;

				// Token: 0x04000919 RID: 2329
				public int _greenGain;

				// Token: 0x0400091A RID: 2330
				public int _blueGain;

				// Token: 0x0400091B RID: 2331
				public int _redGain;

				// Token: 0x0400091C RID: 2332
				public int _exposureTime;

				// Token: 0x0400091D RID: 2333
				public int _gamma;

				// Token: 0x0400091E RID: 2334
				public int _contrast;

				// Token: 0x0400091F RID: 2335
				public int _bright;

				// Token: 0x04000920 RID: 2336
				public int _sharpLevel;

				// Token: 0x04000921 RID: 2337
				public int _blkWhtMode;

				// Token: 0x04000922 RID: 2338
				public int _horzMirror;

				// Token: 0x04000923 RID: 2339
				public int _vertFlip;
			}
		}

		// Token: 0x02000085 RID: 133
		public class PointGrey : ICloneable
		{
			// Token: 0x0600064D RID: 1613 RVA: 0x00091E54 File Offset: 0x00090054
			public object Clone()
			{
				return new SysParam.PointGrey
				{
					m_parameter = 
					{
						m_uiPacketSize = this.m_parameter.m_uiPacketSize,
						m_fPercentSpeed = this.m_parameter.m_fPercentSpeed,
						m_bIsSupported = this.m_parameter.m_bIsSupported,
						m_iWidth = this.m_parameter.m_iWidth,
						m_iHeight = this.m_parameter.m_iHeight,
						m_iStartX = this.m_parameter.m_iStartX,
						m_iStartY = this.m_parameter.m_iStartY,
						m_iFrameRate = this.m_parameter.m_iFrameRate,
						m_iShutterTime = this.m_parameter.m_iShutterTime,
						m_fExposureTime = this.m_parameter.m_fExposureTime,
						m_fGain = this.m_parameter.m_fGain,
						m_bIsFlip = this.m_parameter.m_bIsFlip,
						m_bIsMirror = this.m_parameter.m_bIsMirror,
						_Brightness = this.m_parameter._Brightness,
						_AutoExposure = this.m_parameter._AutoExposure,
						_Sharpness = this.m_parameter._Sharpness,
						_WhiteBalance = this.m_parameter._WhiteBalance,
						_Hue = this.m_parameter._Hue,
						_Saturation = this.m_parameter._Saturation,
						_Gamma = this.m_parameter._Gamma,
						_Iris = this.m_parameter._Iris,
						_Focus = this.m_parameter._Focus,
						_Zoom = this.m_parameter._Zoom,
						_Pan = this.m_parameter._Pan,
						_Tilt = this.m_parameter._Tilt,
						_Shutter = this.m_parameter._Shutter,
						_Gain = this.m_parameter._Gain,
						_TriggerMode = this.m_parameter._TriggerMode,
						_TriggerDelay = this.m_parameter._TriggerDelay,
						_FrameRate = this.m_parameter._FrameRate,
						_Temperature = this.m_parameter._Temperature,
						_BrightnessInfo = this.m_parameter._BrightnessInfo,
						_AutoExposureInfo = this.m_parameter._AutoExposureInfo,
						_SharpnessInfo = this.m_parameter._SharpnessInfo,
						_WhiteBalanceInfo = this.m_parameter._WhiteBalanceInfo,
						_HueInfo = this.m_parameter._HueInfo,
						_SaturationInfo = this.m_parameter._SaturationInfo,
						_GammaInfo = this.m_parameter._GammaInfo,
						_IrisInfo = this.m_parameter._IrisInfo,
						_FocusInfo = this.m_parameter._FocusInfo,
						_ZoomInfo = this.m_parameter._ZoomInfo,
						_PanInfo = this.m_parameter._PanInfo,
						_TiltInfo = this.m_parameter._TiltInfo,
						_ShutterInfo = this.m_parameter._ShutterInfo,
						_GainInfo = this.m_parameter._GainInfo,
						_TriggerModeInfo = this.m_parameter._TriggerModeInfo,
						_TriggerDelayInfo = this.m_parameter._TriggerDelayInfo,
						_FrameRateInfo = this.m_parameter._FrameRateInfo,
						_TemperatureInfo = this.m_parameter._TemperatureInfo,
						_Format = this.m_parameter._Format,
						_FormatInfo = this.m_parameter._FormatInfo
					}
				};
			}

			// Token: 0x04000895 RID: 2197
			public SysParam.PointGrey.Parameter m_parameter = new SysParam.PointGrey.Parameter();

			// Token: 0x0200009F RID: 159
			public class Parameter
			{
				// Token: 0x0600065E RID: 1630 RVA: 0x00092D14 File Offset: 0x00090F14
				public Parameter()
				{
					this._Brightness = new CameraProperty(PropertyType.Brightness);
					this._AutoExposure = new CameraProperty(PropertyType.AutoExposure);
					this._Sharpness = new CameraProperty(PropertyType.Sharpness);
					this._WhiteBalance = new CameraProperty(PropertyType.WhiteBalance);
					this._Hue = new CameraProperty(PropertyType.Hue);
					this._Saturation = new CameraProperty(PropertyType.Saturation);
					this._Gamma = new CameraProperty(PropertyType.Gamma);
					this._Iris = new CameraProperty(PropertyType.Iris);
					this._Focus = new CameraProperty(PropertyType.Focus);
					this._Zoom = new CameraProperty(PropertyType.Zoom);
					this._Pan = new CameraProperty(PropertyType.Pan);
					this._Tilt = new CameraProperty(PropertyType.Tilt);
					this._Shutter = new CameraProperty(PropertyType.Shutter);
					this._Gain = new CameraProperty(PropertyType.Gain);
					this._TriggerMode = new CameraProperty(PropertyType.TriggerMode);
					this._TriggerDelay = new CameraProperty(PropertyType.TriggerDelay);
					this._FrameRate = new CameraProperty(PropertyType.FrameRate);
					this._Temperature = new CameraProperty(PropertyType.Temperature);
					this._BrightnessInfo = new CameraPropertyInfo(PropertyType.Brightness);
					this._AutoExposureInfo = new CameraPropertyInfo(PropertyType.AutoExposure);
					this._SharpnessInfo = new CameraPropertyInfo(PropertyType.Sharpness);
					this._WhiteBalanceInfo = new CameraPropertyInfo(PropertyType.WhiteBalance);
					this._HueInfo = new CameraPropertyInfo(PropertyType.Hue);
					this._SaturationInfo = new CameraPropertyInfo(PropertyType.Saturation);
					this._GammaInfo = new CameraPropertyInfo(PropertyType.Gamma);
					this._IrisInfo = new CameraPropertyInfo(PropertyType.Iris);
					this._FocusInfo = new CameraPropertyInfo(PropertyType.Focus);
					this._ZoomInfo = new CameraPropertyInfo(PropertyType.Zoom);
					this._PanInfo = new CameraPropertyInfo(PropertyType.Pan);
					this._TiltInfo = new CameraPropertyInfo(PropertyType.Tilt);
					this._ShutterInfo = new CameraPropertyInfo(PropertyType.Shutter);
					this._GainInfo = new CameraPropertyInfo(PropertyType.Gain);
					this._TriggerModeInfo = new CameraPropertyInfo(PropertyType.TriggerMode);
					this._TriggerDelayInfo = new CameraPropertyInfo(PropertyType.TriggerDelay);
					this._FrameRateInfo = new CameraPropertyInfo(PropertyType.FrameRate);
					this._TemperatureInfo = new CameraPropertyInfo(PropertyType.Temperature);
					this._Format = new Format7ImageSettings();
					this._FormatInfo = new Format7Info();
				}

				// Token: 0x04000924 RID: 2340
				public uint m_uiPacketSize;

				// Token: 0x04000925 RID: 2341
				public float m_fPercentSpeed;

				// Token: 0x04000926 RID: 2342
				public bool m_bIsSupported;

				// Token: 0x04000927 RID: 2343
				public int m_iWidth;

				// Token: 0x04000928 RID: 2344
				public int m_iHeight;

				// Token: 0x04000929 RID: 2345
				public int m_iStartX;

				// Token: 0x0400092A RID: 2346
				public int m_iStartY;

				// Token: 0x0400092B RID: 2347
				public int m_iFrameRate;

				// Token: 0x0400092C RID: 2348
				public int m_iShutterTime;

				// Token: 0x0400092D RID: 2349
				public float m_fExposureTime;

				// Token: 0x0400092E RID: 2350
				public float m_fGain;

				// Token: 0x0400092F RID: 2351
				public bool m_bIsFlip;

				// Token: 0x04000930 RID: 2352
				public bool m_bIsMirror;

				// Token: 0x04000931 RID: 2353
				public CameraProperty _Brightness;

				// Token: 0x04000932 RID: 2354
				public CameraProperty _AutoExposure;

				// Token: 0x04000933 RID: 2355
				public CameraProperty _Sharpness;

				// Token: 0x04000934 RID: 2356
				public CameraProperty _WhiteBalance;

				// Token: 0x04000935 RID: 2357
				public CameraProperty _Hue;

				// Token: 0x04000936 RID: 2358
				public CameraProperty _Saturation;

				// Token: 0x04000937 RID: 2359
				public CameraProperty _Gamma;

				// Token: 0x04000938 RID: 2360
				public CameraProperty _Iris;

				// Token: 0x04000939 RID: 2361
				public CameraProperty _Focus;

				// Token: 0x0400093A RID: 2362
				public CameraProperty _Zoom;

				// Token: 0x0400093B RID: 2363
				public CameraProperty _Pan;

				// Token: 0x0400093C RID: 2364
				public CameraProperty _Tilt;

				// Token: 0x0400093D RID: 2365
				public CameraProperty _Shutter;

				// Token: 0x0400093E RID: 2366
				public CameraProperty _Gain;

				// Token: 0x0400093F RID: 2367
				public CameraProperty _TriggerMode;

				// Token: 0x04000940 RID: 2368
				public CameraProperty _TriggerDelay;

				// Token: 0x04000941 RID: 2369
				public CameraProperty _FrameRate;

				// Token: 0x04000942 RID: 2370
				public CameraProperty _Temperature;

				// Token: 0x04000943 RID: 2371
				public CameraPropertyInfo _BrightnessInfo;

				// Token: 0x04000944 RID: 2372
				public CameraPropertyInfo _AutoExposureInfo;

				// Token: 0x04000945 RID: 2373
				public CameraPropertyInfo _SharpnessInfo;

				// Token: 0x04000946 RID: 2374
				public CameraPropertyInfo _WhiteBalanceInfo;

				// Token: 0x04000947 RID: 2375
				public CameraPropertyInfo _HueInfo;

				// Token: 0x04000948 RID: 2376
				public CameraPropertyInfo _SaturationInfo;

				// Token: 0x04000949 RID: 2377
				public CameraPropertyInfo _GammaInfo;

				// Token: 0x0400094A RID: 2378
				public CameraPropertyInfo _IrisInfo;

				// Token: 0x0400094B RID: 2379
				public CameraPropertyInfo _FocusInfo;

				// Token: 0x0400094C RID: 2380
				public CameraPropertyInfo _ZoomInfo;

				// Token: 0x0400094D RID: 2381
				public CameraPropertyInfo _PanInfo;

				// Token: 0x0400094E RID: 2382
				public CameraPropertyInfo _TiltInfo;

				// Token: 0x0400094F RID: 2383
				public CameraPropertyInfo _ShutterInfo;

				// Token: 0x04000950 RID: 2384
				public CameraPropertyInfo _GainInfo;

				// Token: 0x04000951 RID: 2385
				public CameraPropertyInfo _TriggerModeInfo;

				// Token: 0x04000952 RID: 2386
				public CameraPropertyInfo _TriggerDelayInfo;

				// Token: 0x04000953 RID: 2387
				public CameraPropertyInfo _FrameRateInfo;

				// Token: 0x04000954 RID: 2388
				public CameraPropertyInfo _TemperatureInfo;

				// Token: 0x04000955 RID: 2389
				public Format7ImageSettings _Format;

				// Token: 0x04000956 RID: 2390
				public Format7Info _FormatInfo;
			}
		}

		// Token: 0x02000086 RID: 134
		public class ToupTek : ICloneable
		{
			// Token: 0x0600064F RID: 1615 RVA: 0x000922DC File Offset: 0x000904DC
			public object Clone()
			{
				SysParam.ToupTek toupTek = new SysParam.ToupTek();
				toupTek.m_imgControl._maxWidth = this.m_imgControl._maxWidth;
				toupTek.m_imgControl._maxHeight = this.m_imgControl._maxHeight;
				toupTek.m_imgControl._width = this.m_imgControl._width;
				toupTek.m_imgControl._height = this.m_imgControl._height;
				toupTek.m_imgControl._xStart = this.m_imgControl._xStart;
				toupTek.m_imgControl._yStart = this.m_imgControl._yStart;
				toupTek.m_imgControl._exposureTime = this.m_imgControl._exposureTime;
				toupTek.m_imgControl._size = this.m_imgControl._size;
				toupTek.m_imgControl._speed = this.m_imgControl._speed;
				toupTek.m_imgControl._gamma = this.m_imgControl._gamma;
				toupTek.m_imgControl._contrast = this.m_imgControl._contrast;
				toupTek.m_imgControl._bright = this.m_imgControl._bright;
				toupTek.m_imgControl._temp = this.m_imgControl._temp;
				toupTek.m_imgControl._tint = this.m_imgControl._tint;
				toupTek.m_imgControl._horzMirror = this.m_imgControl._horzMirror;
				toupTek.m_imgControl._vertFlip = this.m_imgControl._vertFlip;
				return toupTek;
			}

			// Token: 0x04000896 RID: 2198
			public SysParam.ToupTek.ImageControl m_imgControl;

			// Token: 0x020000A0 RID: 160
			public struct ImageControl
			{
				// Token: 0x04000957 RID: 2391
				[XmlElement("Revision")]
				public int _maxWidth;

				// Token: 0x04000958 RID: 2392
				public int _maxHeight;

				// Token: 0x04000959 RID: 2393
				public int _width;

				// Token: 0x0400095A RID: 2394
				public int _height;

				// Token: 0x0400095B RID: 2395
				public int _xStart;

				// Token: 0x0400095C RID: 2396
				public int _yStart;

				// Token: 0x0400095D RID: 2397
				public int _exposureTime;

				// Token: 0x0400095E RID: 2398
				public int _size;

				// Token: 0x0400095F RID: 2399
				public int _speed;

				// Token: 0x04000960 RID: 2400
				public int _gamma;

				// Token: 0x04000961 RID: 2401
				public int _contrast;

				// Token: 0x04000962 RID: 2402
				public int _bright;

				// Token: 0x04000963 RID: 2403
				public int _temp;

				// Token: 0x04000964 RID: 2404
				public int _tint;

				// Token: 0x04000965 RID: 2405
				public bool _horzMirror;

				// Token: 0x04000966 RID: 2406
				public bool _vertFlip;
			}
		}

		// Token: 0x02000087 RID: 135
		public class Stage : ICloneable
		{
			// Token: 0x06000651 RID: 1617 RVA: 0x00092450 File Offset: 0x00090650
			public object Clone()
			{
				return new SysParam.Stage
				{
					m_type = this.m_type,
					m_bIsInitializeStartup = this.m_bIsInitializeStartup,
					m_iStageMaxX = this.m_iStageMaxX,
					m_iStageMaxY = this.m_iStageMaxY,
					m_dCurrentPosX = this.m_dCurrentPosX,
					m_dCurrentPosY = this.m_dCurrentPosY,
					m_dCurrentPosZ = this.m_dCurrentPosZ,
					m_dVelocityX = this.m_dVelocityX,
					m_dVelocityY = this.m_dVelocityY,
					m_dVelocityZ = this.m_dVelocityZ,
					m_listStageAbsPos = this.m_listStageAbsPos.ToList<double[]>()
				};
			}

			// Token: 0x04000897 RID: 2199
			public SysParam.Stage.STAGE_TYPE m_type;

			// Token: 0x04000898 RID: 2200
			public bool m_bIsInitializeStartup;

			// Token: 0x04000899 RID: 2201
			public int m_iStageMaxX;

			// Token: 0x0400089A RID: 2202
			public int m_iStageMaxY;

			// Token: 0x0400089B RID: 2203
			public double m_dCurrentPosX;

			// Token: 0x0400089C RID: 2204
			public double m_dCurrentPosY;

			// Token: 0x0400089D RID: 2205
			public double m_dCurrentPosZ;

			// Token: 0x0400089E RID: 2206
			public double m_dVelocityX;

			// Token: 0x0400089F RID: 2207
			public double m_dVelocityY;

			// Token: 0x040008A0 RID: 2208
			public double m_dVelocityZ;

			// Token: 0x040008A1 RID: 2209
			public List<double[]> m_listStageAbsPos = new List<double[]>();

			// Token: 0x020000A1 RID: 161
			public enum STAGE_TYPE
			{
				// Token: 0x04000968 RID: 2408
				NONE,
				// Token: 0x04000969 RID: 2409
				TANGO_DESKTOP_MOXA,
				// Token: 0x0400096A RID: 2410
				TANGO_PCI_E,
				// Token: 0x0400096B RID: 2411
				TANGO_DESKTOP_USB
			}
		}

		// Token: 0x02000088 RID: 136
		public class Motor : ICloneable
		{
			// Token: 0x06000653 RID: 1619 RVA: 0x00092500 File Offset: 0x00090700
			public object Clone()
			{
				SysParam.Motor motor = new SysParam.Motor();
				motor.m_devType = this.m_devType;
				motor.m_iTotalMotors = this.m_iTotalMotors;
				motor.m_iConnectedMotors = this.m_iConnectedMotors;
				motor.m_iPortNum = this.m_iPortNum;
				motor.m_dCurrentNDFilter = this.m_dCurrentNDFilter;
				motor.m_dCurrentLaserFilter = this.m_dCurrentLaserFilter;
				motor.m_iCurrentPinHole = this.m_iCurrentPinHole;
				motor.m_strNDFilterKeys = new string[this.m_strNDFilterKeys.Length];
				Array.Copy(this.m_strNDFilterKeys, motor.m_strNDFilterKeys, this.m_strNDFilterKeys.Length);
				motor.m_strLaserFilterKeys = new string[this.m_strLaserFilterKeys.Length];
				Array.Copy(this.m_strLaserFilterKeys, motor.m_strLaserFilterKeys, this.m_strLaserFilterKeys.Length);
				motor.m_iNDFilterMode = this.m_iNDFilterMode;
				for (int i = 0; i < motor.m_motorInfos.Length; i++)
				{
					if (this.m_motorInfos[i] != null)
					{
						motor.m_motorInfos[i] = new SysParam.Motor.MotorInfo((byte)i);
						motor.m_motorInfos[i].m_type = this.m_motorInfos[i].m_type;
						motor.m_motorInfos[i].m_byMotorNum = this.m_motorInfos[i].m_byMotorNum;
						motor.m_motorInfos[i].m_bEnable = this.m_motorInfos[i].m_bEnable;
						motor.m_motorInfos[i].m_strIPAddr = this.m_motorInfos[i].m_strIPAddr;
						motor.m_motorInfos[i].m_iHomingVelocity = this.m_motorInfos[i].m_iHomingVelocity;
						motor.m_motorInfos[i].m_iMovingVelocity = this.m_motorInfos[i].m_iMovingVelocity;
						motor.m_motorInfos[i].m_iOffset = this.m_motorInfos[i].m_iOffset;
						motor.m_motorInfos[i].m_iStep = this.m_motorInfos[i].m_iStep;
						motor.m_motorInfos[i].m_iCurrentPosition = this.m_motorInfos[i].m_iCurrentPosition;
						motor.m_motorInfos[i].m_iDirection = this.m_motorInfos[i].m_iDirection;
						if (this.m_motorInfos[i].m_iPosTable != null && this.m_motorInfos[i].m_iPosTable.Length != 0)
						{
							motor.m_motorInfos[i].m_iPosTable = new int[this.m_motorInfos[i].m_iPosTable.Length];
							Array.Copy(this.m_motorInfos[i].m_iPosTable, motor.m_motorInfos[i].m_iPosTable, this.m_motorInfos[i].m_iPosTable.Length);
						}
						motor.m_motorInfos[i].m_strIdleStatusP = this.m_motorInfos[i].m_strIdleStatusP;
						motor.m_motorInfos[i].m_strIdleStatusN = this.m_motorInfos[i].m_strIdleStatusN;
					}
				}
				return motor;
			}

			// Token: 0x040008A2 RID: 2210
			public SysParam.Motor.DEVICE_TYPE m_devType;

			// Token: 0x040008A3 RID: 2211
			public int m_iTotalMotors;

			// Token: 0x040008A4 RID: 2212
			public int m_iConnectedMotors;

			// Token: 0x040008A5 RID: 2213
			public int m_iPortNum = 2;

			// Token: 0x040008A6 RID: 2214
			public double m_dCurrentNDFilter;

			// Token: 0x040008A7 RID: 2215
			public double m_dCurrentLaserFilter;

			// Token: 0x040008A8 RID: 2216
			public int m_iCurrentPinHole;

			// Token: 0x040008A9 RID: 2217
			public int m_iNDFilterMode;

			// Token: 0x040008AA RID: 2218
			public string[] m_strNDFilterKeys;

			// Token: 0x040008AB RID: 2219
			public string[] m_strLaserFilterKeys;

			// Token: 0x040008AC RID: 2220
			public SysParam.Motor.MotorInfo[] m_motorInfos = new SysParam.Motor.MotorInfo[6];

			// Token: 0x020000A2 RID: 162
			public enum DEVICE_TYPE
			{
				// Token: 0x0400096D RID: 2413
				RS232,
				// Token: 0x0400096E RID: 2414
				ETHERNET
			}

			// Token: 0x020000A3 RID: 163
			public enum MOTOR_TYPE
			{
				// Token: 0x04000970 RID: 2416
				ND_FILTER,
				// Token: 0x04000971 RID: 2417
				LASER_FILTER,
				// Token: 0x04000972 RID: 2418
				PIN_HOLE,
				// Token: 0x04000973 RID: 2419
				GRATING,
				// Token: 0x04000974 RID: 2420
				BEAM_SPLITTER
			}

			// Token: 0x020000A4 RID: 164
			public class MotorInfo
			{
				// Token: 0x0600065F RID: 1631 RVA: 0x00092EFF File Offset: 0x000910FF
				public MotorInfo(byte byMotorNum)
				{
					this.m_byMotorNum = byMotorNum;
				}

				// Token: 0x04000975 RID: 2421
				public SysParam.Motor.MOTOR_TYPE m_type;

				// Token: 0x04000976 RID: 2422
				public byte m_byMotorNum;

				// Token: 0x04000977 RID: 2423
				public bool m_bEnable;

				// Token: 0x04000978 RID: 2424
				public string m_strIPAddr;

				// Token: 0x04000979 RID: 2425
				public int m_iHomingVelocity;

				// Token: 0x0400097A RID: 2426
				public int m_iMovingVelocity;

				// Token: 0x0400097B RID: 2427
				public int m_iOffset;

				// Token: 0x0400097C RID: 2428
				public int m_iStep;

				// Token: 0x0400097D RID: 2429
				public int m_iCurrentPosition;

				// Token: 0x0400097E RID: 2430
				public int m_iDirection;

				// Token: 0x0400097F RID: 2431
				public int[] m_iPosTable;

				// Token: 0x04000980 RID: 2432
				public string m_strIdleStatusP = "0x03400000";

				// Token: 0x04000981 RID: 2433
				public string m_strIdleStatusN = "0x07400000";
			}
		}

		// Token: 0x02000089 RID: 137
		public class Lens : ICloneable
		{
			// Token: 0x06000655 RID: 1621 RVA: 0x000927C4 File Offset: 0x000909C4
			public object Clone()
			{
				SysParam.Lens lens = new SysParam.Lens();
				lens.m_lensInfos = new SysParam.Lens.LensInfo[this.m_lensInfos.Length];
				for (int i = 0; i < this.m_lensInfos.Length; i++)
				{
					lens.m_lensInfos[i] = new SysParam.Lens.LensInfo();
					lens.m_lensInfos[i].m_bEnable = this.m_lensInfos[i].m_bEnable;
					lens.m_lensInfos[i].m_strLensName = this.m_lensInfos[i].m_strLensName;
					lens.m_lensInfos[i].m_iWidth = this.m_lensInfos[i].m_iWidth;
					lens.m_lensInfos[i].m_iHeight = this.m_lensInfos[i].m_iHeight;
					lens.m_lensInfos[i].m_iStartX = this.m_lensInfos[i].m_iStartX;
					lens.m_lensInfos[i].m_iStartY = this.m_lensInfos[i].m_iStartY;
					lens.m_lensInfos[i].m_dOffsetX = this.m_lensInfos[i].m_dOffsetX;
					lens.m_lensInfos[i].m_dOffsetY = this.m_lensInfos[i].m_dOffsetY;
				}
				lens.m_selectedLensInfo = new SysParam.Lens.LensInfo();
				lens.m_selectedLensInfo.m_bEnable = this.m_selectedLensInfo.m_bEnable;
				lens.m_selectedLensInfo.m_strLensName = this.m_selectedLensInfo.m_strLensName;
				lens.m_selectedLensInfo.m_iWidth = this.m_selectedLensInfo.m_iWidth;
				lens.m_selectedLensInfo.m_iHeight = this.m_selectedLensInfo.m_iHeight;
				lens.m_selectedLensInfo.m_iStartX = this.m_selectedLensInfo.m_iStartX;
				lens.m_selectedLensInfo.m_iStartY = this.m_selectedLensInfo.m_iStartY;
				lens.m_selectedLensInfo.m_dOffsetX = this.m_selectedLensInfo.m_dOffsetX;
				lens.m_selectedLensInfo.m_dOffsetY = this.m_selectedLensInfo.m_dOffsetY;
				lens.m_iSelectedLens = this.m_iSelectedLens;
				return lens;
			}

			// Token: 0x040008AD RID: 2221
			public SysParam.Lens.LensInfo[] m_lensInfos;

			// Token: 0x040008AE RID: 2222
			public SysParam.Lens.LensInfo m_selectedLensInfo;

			// Token: 0x040008AF RID: 2223
			public int m_iSelectedLens;

			// Token: 0x020000A5 RID: 165
			public class LensInfo
			{
				// Token: 0x04000982 RID: 2434
				public bool m_bEnable;

				// Token: 0x04000983 RID: 2435
				public string m_strLensName;

				// Token: 0x04000984 RID: 2436
				public int m_iWidth;

				// Token: 0x04000985 RID: 2437
				public int m_iHeight;

				// Token: 0x04000986 RID: 2438
				public int m_iStartX;

				// Token: 0x04000987 RID: 2439
				public int m_iStartY;

				// Token: 0x04000988 RID: 2440
				public double m_dOffsetX;

				// Token: 0x04000989 RID: 2441
				public double m_dOffsetY;
			}
		}

		// Token: 0x0200008A RID: 138
		public class Calibration : ICloneable
		{
			// Token: 0x06000657 RID: 1623 RVA: 0x000929A8 File Offset: 0x00090BA8
			public object Clone()
			{
				SysParam.Calibration calibration = new SysParam.Calibration();
				calibration.m_type = this.m_type;
				calibration.m_unit = this.m_unit;
				calibration.m_grating = new SysParam.Calibration.Grating[this.m_grating.Length];
				for (int i = 0; i < this.m_grating.Length; i++)
				{
					calibration.m_grating[i] = new SysParam.Calibration.Grating();
					calibration.m_grating[i].m_strName = this.m_grating[i].m_strName;
					calibration.m_grating[i].m_dDv = this.m_grating[i].m_dDv;
					calibration.m_grating[i].m_dGroove = this.m_grating[i].m_dGroove;
					calibration.m_grating[i].m_dCenterValue = new double[this.m_grating[i].m_dCenterValue.Length];
					Array.Copy(this.m_grating[i].m_dCenterValue, calibration.m_grating[i].m_dCenterValue, this.m_grating[i].m_dCenterValue.Length);
					calibration.m_grating[i].m_dOffset = this.m_grating[i].m_dOffset;
					calibration.m_grating[i].m_dTitleAngle = this.m_grating[i].m_dTitleAngle;
					calibration.m_grating[i].m_dFocalLength = this.m_grating[i].m_dFocalLength;
					calibration.m_grating[i].m_iUnit = this.m_grating[i].m_iUnit;
					calibration.m_grating[i].m_iMin = this.m_grating[i].m_iMin;
					calibration.m_grating[i].m_iMax = this.m_grating[i].m_iMax;
					calibration.m_grating[i].m_iStep = this.m_grating[i].m_iStep;
					calibration.m_grating[i].m_iCalibrationThreshold = this.m_grating[i].m_iCalibrationThreshold;
					calibration.m_grating[i].m_iTrackCentre = this.m_grating[i].m_iTrackCentre;
					calibration.m_grating[i].m_iTrackHeight = this.m_grating[i].m_iTrackHeight;
				}
				calibration.m_iGratingCount = this.m_iGratingCount;
				calibration.m_iSelectedGrating = this.m_iSelectedGrating;
				calibration.m_iPixelCount = this.m_iPixelCount;
				calibration.m_iPulsePerPixel = this.m_iPulsePerPixel;
				calibration.m_iPeakThreshold = this.m_iPeakThreshold;
				calibration.m_iCalibrationThreshold = this.m_iCalibrationThreshold;
				calibration.m_iSelectedRayleigh = this.m_iSelectedRayleigh;
				calibration.m_iDefaultRayleigh = this.m_iDefaultRayleigh;
				calibration.m_dPixelWidth = this.m_dPixelWidth;
				calibration.m_dDefaultPixelWidth = this.m_dDefaultPixelWidth;
				calibration.m_dPixelWidthMargin = this.m_dPixelWidthMargin;
				calibration.m_dCurrentRayleigh = this.m_dCurrentRayleigh;
				calibration.m_dRayleighWavelength = new double[this.m_dRayleighWavelength.Length];
				Array.Copy(this.m_dRayleighWavelength, calibration.m_dRayleighWavelength, this.m_dRayleighWavelength.Length);
				calibration.m_iPolynomialOrder = this.m_iPolynomialOrder;
				calibration.m_dPixel = new double[this.m_dPixel.Length];
				Array.Copy(this.m_dPixel, calibration.m_dPixel, this.m_dPixel.Length);
				calibration.m_dWavelength = new double[this.m_dWavelength.Length];
				Array.Copy(this.m_dWavelength, calibration.m_dWavelength, this.m_dWavelength.Length);
				calibration.m_iMinIdx = this.m_iMinIdx;
				calibration.m_iMaxIdx = this.m_iMaxIdx;
				calibration.m_dMinValue = this.m_dMinValue;
				calibration.m_dMaxValue = this.m_dMaxValue;
				return calibration;
			}

			// Token: 0x040008B0 RID: 2224
			public SysParam.Calibration.CALIBRATION_TYPE m_type;

			// Token: 0x040008B1 RID: 2225
			public SysParam.Calibration.CALIBRATION_UNIT m_unit = SysParam.Calibration.CALIBRATION_UNIT.INDEX;

			// Token: 0x040008B2 RID: 2226
			public SysParam.Calibration.Grating[] m_grating;

			// Token: 0x040008B3 RID: 2227
			public int m_iGratingCount;

			// Token: 0x040008B4 RID: 2228
			public int m_iSelectedGrating;

			// Token: 0x040008B5 RID: 2229
			public int m_iPixelCount;

			// Token: 0x040008B6 RID: 2230
			public int m_iPulsePerPixel;

			// Token: 0x040008B7 RID: 2231
			public int m_iPeakThreshold;

			// Token: 0x040008B8 RID: 2232
			public int m_iCalibrationThreshold;

			// Token: 0x040008B9 RID: 2233
			public int m_iSelectedRayleigh;

			// Token: 0x040008BA RID: 2234
			public int m_iDefaultRayleigh = -1;

			// Token: 0x040008BB RID: 2235
			public int m_iMinIdx;

			// Token: 0x040008BC RID: 2236
			public int m_iMaxIdx;

			// Token: 0x040008BD RID: 2237
			public double m_dPixelWidth;

			// Token: 0x040008BE RID: 2238
			public double m_dCurrentRayleigh;

			// Token: 0x040008BF RID: 2239
			public double[] m_dRayleighWavelength;

			// Token: 0x040008C0 RID: 2240
			public double m_dMinValue;

			// Token: 0x040008C1 RID: 2241
			public double m_dMaxValue;

			// Token: 0x040008C2 RID: 2242
			public double m_dDefaultPixelWidth;

			// Token: 0x040008C3 RID: 2243
			public double m_dPixelWidthMargin;

			// Token: 0x040008C4 RID: 2244
			public int m_iPolynomialOrder;

			// Token: 0x040008C5 RID: 2245
			public double[] m_dPixel;

			// Token: 0x040008C6 RID: 2246
			public double[] m_dWavelength;

			// Token: 0x020000A6 RID: 166
			public enum CALIBRATION_TYPE
			{
				// Token: 0x0400098B RID: 2443
				AUTO_RESET,
				// Token: 0x0400098C RID: 2444
				FULL_AUTO,
				// Token: 0x0400098D RID: 2445
				MANUAL,
				// Token: 0x0400098E RID: 2446
				NONE
			}

			// Token: 0x020000A7 RID: 167
			public enum CALIBRATION_UNIT
			{
				// Token: 0x04000990 RID: 2448
				WAVELENGTH,
				// Token: 0x04000991 RID: 2449
				RAMAN_SHIFT,
				// Token: 0x04000992 RID: 2450
				ELECTRON_VOLT,
				// Token: 0x04000993 RID: 2451
				INDEX
			}

			// Token: 0x020000A8 RID: 168
			public class Grating
			{
				// Token: 0x04000994 RID: 2452
				public string m_strName;

				// Token: 0x04000995 RID: 2453
				public double m_dDv;

				// Token: 0x04000996 RID: 2454
				public double m_dGroove;

				// Token: 0x04000997 RID: 2455
				public double m_dOffset;

				// Token: 0x04000998 RID: 2456
				public double m_dTitleAngle;

				// Token: 0x04000999 RID: 2457
				public double m_dFocalLength;

				// Token: 0x0400099A RID: 2458
				public double[] m_dCenterValue = new double[4];

				// Token: 0x0400099B RID: 2459
				public int m_iUnit;

				// Token: 0x0400099C RID: 2460
				public int m_iMin;

				// Token: 0x0400099D RID: 2461
				public int m_iMax;

				// Token: 0x0400099E RID: 2462
				public int m_iStep;

				// Token: 0x0400099F RID: 2463
				public int m_iCalibrationThreshold;

				// Token: 0x040009A0 RID: 2464
				public int m_iTrackCentre;

				// Token: 0x040009A1 RID: 2465
				public int m_iTrackHeight;
			}
		}
	}
}
