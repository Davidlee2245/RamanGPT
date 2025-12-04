using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace RAON_Spec
{
	// Token: 0x0200000D RID: 13
	public class MappingData
	{
		// Token: 0x06000356 RID: 854 RVA: 0x00067526 File Offset: 0x00065726
		public MappingData()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00067550 File Offset: 0x00065750
		public MappingData(SysParam sysParam)
		{
			this.m_sysParam = (SysParam)sysParam.Clone();
			this.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
			this.m_spectrumData = new SpectrumData(this.m_sysParam);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000675BC File Offset: 0x000657BC
		public void SetSysParam(SysParam sysParam)
		{
			this.m_sysParam = (SysParam)sysParam.Clone();
			this.m_spectrumData.SetSysParam(this.m_sysParam);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000675E0 File Offset: 0x000657E0
		public SysParam GetSysParam()
		{
			return this.m_sysParam;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000675E8 File Offset: 0x000657E8
		public void SetXAxisData(double[] dXAxisData)
		{
			this.m_spectrumData.SetXAxisData(dXAxisData);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000675F8 File Offset: 0x000657F8
		public void LoadData(string strFileName)
		{
			Form form = Application.OpenForms["MainForm"];
			BinaryReader binaryReader = new BinaryReader(new FileStream(strFileName, FileMode.Open, FileAccess.Read));
			this.m_sysParam = new SysParam(false);
			this.m_spectrumData = new SpectrumData();
			string strData = binaryReader.ReadString();
			string[] strPart = strData.Split(new char[]
			{
				'/'
			});
			string a = strPart[1];
			if (!(a == "MAPPING_2D"))
			{
				if (a == "MAPPING_3D")
				{
					this.m_dataType = Constants.DATA_TYPE.MAPPING_3D;
				}
			}
			else
			{
				this.m_dataType = Constants.DATA_TYPE.MAPPING_2D;
			}
			strData = binaryReader.ReadString();
			if (strData.Contains("Acquisition Time"))
			{
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_acqTime = Convert.ToDateTime(strPart[1]);
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_spectrumData.m_strUserComment = strPart[1];
			}
			else
			{
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_spectrumData.m_strUserComment = strPart[1];
			}
			binaryReader.ReadString();
			binaryReader.ReadString();
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			a = strPart[1];
			if (!(a == "ANDOR_IDUS"))
			{
				if (a == "ANDOR_EM")
				{
					this.m_sysParam._ccdType = SysParam.CCD_TYPE.ANDOR_EM;
				}
			}
			else
			{
				this.m_sysParam._ccdType = SysParam.CCD_TYPE.ANDOR_IDUS;
			}
			binaryReader.ReadString();
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					a = strPart[1];
					if (!(a == "SINGLE"))
					{
						if (!(a == "ACCUMULATE"))
						{
							if (!(a == "KINETIC"))
							{
								if (a == "RUN_TIL_ABORT")
								{
									this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
								}
							}
							else
							{
								this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.KINETIC;
							}
						}
						else
						{
							this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE;
						}
					}
					else
					{
						this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
					}
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					a = strPart[1];
					if (!(a == "FVB"))
					{
						if (!(a == "IMAGE"))
						{
							if (a == "MULTI_TRACK")
							{
								this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.MULTI_TRACK;
							}
						}
						else
						{
							this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.IMAGE;
						}
					}
					else
					{
						this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
					}
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorEM.m_fExposureTime = float.Parse(strPart[1]);
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorEM.m_fVSSpeeds = new float[]
					{
						float.Parse(strPart[1])
					};
					this.m_sysParam.m_andorEM.m_fCurrentVSSpeed = this.m_sysParam.m_andorEM.m_fVSSpeeds[0];
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorEM.m_fHSReadoutRates = new float[]
					{
						float.Parse(strPart[1])
					};
					this.m_sysParam.m_andorEM.m_fCurrentHSReadoutRate = this.m_sysParam.m_andorEM.m_fHSReadoutRates[0];
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorEM.m_fHSPreAmpGains = new float[]
					{
						float.Parse(strPart[1])
					};
					this.m_sysParam.m_andorEM.m_fCurrentHSPreAmpGain = this.m_sysParam.m_andorEM.m_fHSPreAmpGains[0];
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorEM.m_bEnableEMGain = bool.Parse(strPart[1]);
					this.m_sysParam.m_andorEM.m_iEMGain = int.Parse(strPart[2]);
				}
			}
			else
			{
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				a = strPart[1];
				if (!(a == "SINGLE"))
				{
					if (!(a == "ACCUMULATE"))
					{
						if (!(a == "KINETIC"))
						{
							if (a == "RUN_TIL_ABORT")
							{
								this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
							}
						}
						else
						{
							this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.KINETIC;
						}
					}
					else
					{
						this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE;
					}
				}
				else
				{
					this.m_sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
				}
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				a = strPart[1];
				if (!(a == "FVB"))
				{
					if (!(a == "SINGLE_TRACK"))
					{
						if (!(a == "IMAGE"))
						{
							if (a == "MULTI_TRACK")
							{
								this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK;
							}
						}
						else
						{
							this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.IMAGE;
						}
					}
					else
					{
						this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK;
					}
				}
				else
				{
					this.m_sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.FVB;
				}
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_sysParam.m_andorIdus.m_fExposureTime = float.Parse(strPart[1]);
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_sysParam.m_andorIdus.m_fVSSpeeds = new float[]
				{
					float.Parse(strPart[1])
				};
				this.m_sysParam.m_andorIdus.m_fCurrentVSSpeed = this.m_sysParam.m_andorIdus.m_fVSSpeeds[0];
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_sysParam.m_andorIdus.m_fHSReadoutRates = new float[]
				{
					float.Parse(strPart[1])
				};
				this.m_sysParam.m_andorIdus.m_fCurrentHSReadoutRate = this.m_sysParam.m_andorIdus.m_fHSReadoutRates[0];
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_sysParam.m_andorIdus.m_fHSPreAmpGains = new float[]
				{
					float.Parse(strPart[1])
				};
				this.m_sysParam.m_andorIdus.m_fCurrentHSPreAmpGain = this.m_sysParam.m_andorIdus.m_fHSPreAmpGains[0];
			}
			binaryReader.ReadString();
			binaryReader.ReadString();
			this.m_sysParam.m_lens.m_selectedLensInfo = new SysParam.Lens.LensInfo();
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_lens.m_selectedLensInfo.m_strLensName = strPart[1];
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			strPart = strPart[1].Split(new char[]
			{
				','
			});
			this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth = int.Parse(strPart[0]);
			this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight = int.Parse(strPart[1]);
			binaryReader.ReadString();
			binaryReader.ReadString();
			this.m_sysParam.m_calibration.m_grating = new SysParam.Calibration.Grating[1];
			this.m_sysParam.m_calibration.m_grating[0] = new SysParam.Calibration.Grating();
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_type = (SysParam.Calibration.CALIBRATION_TYPE)int.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_unit = (SysParam.Calibration.CALIBRATION_UNIT)int.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_dCurrentRayleigh = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_dPixelWidth = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_strName = strPart[1];
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit] = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dGroove = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dDv = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dFocalLength = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dTitleAngle = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_grating[0].m_dOffset = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_calibration.m_iPolynomialOrder = int.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			int iDataCount = int.Parse(strPart[1]);
			this.m_sysParam.m_calibration.m_dPixel = new double[iDataCount];
			this.m_sysParam.m_calibration.m_dWavelength = new double[iDataCount];
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			strPart = strPart[1].Split(new char[]
			{
				','
			});
			for (int i = 0; i < iDataCount; i++)
			{
				this.m_sysParam.m_calibration.m_dPixel[i] = double.Parse(strPart[i]);
			}
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			strPart = strPart[1].Split(new char[]
			{
				','
			});
			for (int j = 0; j < iDataCount; j++)
			{
				this.m_sysParam.m_calibration.m_dWavelength[j] = double.Parse(strPart[j]);
			}
			binaryReader.ReadString();
			binaryReader.ReadString();
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_motor.m_dCurrentNDFilter = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_motor.m_dCurrentLaserFilter = double.Parse(strPart[1]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_sysParam.m_motor.m_iCurrentPinHole = int.Parse(strPart[1]);
			binaryReader.ReadString();
			strData = binaryReader.ReadString();
			if (strData.Contains("Stage"))
			{
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_sysParam.m_stage.m_dCurrentPosX = double.Parse(strPart[1]);
				this.m_sysParam.m_stage.m_dCurrentPosY = double.Parse(strPart[3]);
				this.m_sysParam.m_stage.m_dCurrentPosZ = double.Parse(strPart[5]);
				binaryReader.ReadString();
				binaryReader.ReadString();
			}
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_spectrumData.m_iXPixels = int.Parse(strPart[1]);
			this.m_spectrumData.m_iYPixels = int.Parse(strPart[3]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_iMapSizeX = int.Parse(strPart[1]);
			this.m_iMapSizeY = int.Parse(strPart[3]);
			this.m_iMapSizeZ = int.Parse(strPart[5]);
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			this.m_dMapStepXY = double.Parse(strPart[1]);
			this.m_dMapStepZ = double.Parse(strPart[3]);
			binaryReader.ReadString();
			binaryReader.ReadString();
			double[] dXAxisData = new double[this.m_spectrumData.m_iXPixels];
			for (int x = 0; x < this.m_spectrumData.m_iXPixels; x++)
			{
				dXAxisData[x] = binaryReader.ReadDouble();
			}
			this.m_spectrumData.SetXAxisData(dXAxisData);
			this.m_listMapSpectrum = new List<double[]>();
			this.m_dPeakThreshold = double.MaxValue;
			binaryReader.ReadString();
			byte[] byBuffer = binaryReader.ReadBytes(this.m_spectrumData.m_iXPixels * this.m_iMapSizeX * this.m_iMapSizeY * this.m_iMapSizeZ * 8);
			Constants.DATA_TYPE dataType = this.m_dataType;
			if (dataType != Constants.DATA_TYPE.MAPPING_2D)
			{
				if (dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					for (int z = 0; z < this.m_iMapSizeZ; z++)
					{
						for (int y = 0; y < this.m_iMapSizeY; y++)
						{
							for (int x2 = 0; x2 < this.m_iMapSizeX; x2++)
							{
								int iIdx = this.m_iMapSizeX * this.m_iMapSizeY * z + this.m_iMapSizeX * y + x2;
								double[] dYAxisData = new double[this.m_spectrumData.m_iXPixels];
								for (int k = 0; k < this.m_spectrumData.m_iXPixels; k++)
								{
									int iOffset = (iIdx * this.m_spectrumData.m_iXPixels + k) * 8;
									dYAxisData[k] = BitConverter.ToDouble(byBuffer, iOffset);
									if (this.m_dPeakThreshold > dYAxisData[k])
									{
										this.m_dPeakThreshold = dYAxisData[k];
									}
								}
								this.m_listMapSpectrum.Add(dYAxisData.ToArray<double>());
							}
						}
					}
				}
			}
			else
			{
				for (int y2 = 0; y2 < this.m_iMapSizeY; y2++)
				{
					for (int x3 = 0; x3 < this.m_iMapSizeX; x3++)
					{
						int iIdx2 = this.m_iMapSizeX * y2 + x3;
						double[] dYAxisData2 = new double[this.m_spectrumData.m_iXPixels];
						for (int l = 0; l < this.m_spectrumData.m_iXPixels; l++)
						{
							int iOffset2 = (iIdx2 * this.m_spectrumData.m_iXPixels + l) * 8;
							dYAxisData2[l] = BitConverter.ToDouble(byBuffer, iOffset2);
							if (this.m_dPeakThreshold > dYAxisData2[l])
							{
								this.m_dPeakThreshold = dYAxisData2[l];
							}
						}
						this.m_listMapSpectrum.Add(dYAxisData2.ToArray<double>());
					}
				}
			}
			string strImgFileName = "";
			if (strFileName.Contains(".ezm"))
			{
				strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".ezm")) + ".bmp";
			}
			else if (strFileName.Contains(".rsm"))
			{
				strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".rsm")) + ".bmp";
			}
			if (new FileInfo(strImgFileName).Exists)
			{
				this.m_bmpOrg = new Bitmap(strImgFileName);
				double dXPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth / (double)this.m_bmpOrg.Width;
				double dYPerPixel = (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight / (double)this.m_bmpOrg.Height;
				float fXPixelLength = (float)((double)this.m_iMapSizeX * this.m_dMapStepXY / dXPerPixel);
				float fYpixelLength = (float)((double)this.m_iMapSizeY * this.m_dMapStepXY / dYPerPixel);
				this.m_rectMapArea = new RectangleF((float)(this.m_bmpOrg.Width / 2) - fXPixelLength / 2f, (float)(this.m_bmpOrg.Height / 2) - fYpixelLength / 2f, fXPixelLength, fYpixelLength);
			}
			this.m_spectrumData.SetYAxisData(this.m_listMapSpectrum[0].ToArray<double>());
			this.m_spectrumData.SetSysParam(this.m_sysParam);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000686F4 File Offset: 0x000668F4
		public void SaveData(string strFileName, string strUserComment = null)
		{
			Form form = Application.OpenForms["MainForm"];
			FileStream fileStream = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
			BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			binaryWriter.Write("File Type/" + this.m_dataType.ToString());
			binaryWriter.Write("Acquisition Time/" + this.m_acqTime.ToString());
			binaryWriter.Write("User Comment/" + this.m_spectrumData.m_strUserComment);
			binaryWriter.Write("\n");
			binaryWriter.Write("Spectroscopy CCD");
			binaryWriter.Write("Type/" + this.m_sysParam._ccdType.ToString());
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					binaryWriter.Write("Acquisition Setting");
					binaryWriter.Write("Acquisition Mode/" + this.m_sysParam.m_andorEM.m_acquisitionMode.ToString());
					binaryWriter.Write("Readout Mode/" + this.m_sysParam.m_andorEM.m_readoutMode.ToString());
					binaryWriter.Write("Exposure Time/" + this.m_sysParam.m_andorEM.m_fExposureTime.ToString());
					binaryWriter.Write("Vertical Shift Speed/" + this.m_sysParam.m_andorEM.m_fCurrentVSSpeed.ToString());
					binaryWriter.Write("Readout Rate/" + this.m_sysParam.m_andorEM.m_fCurrentHSReadoutRate.ToString());
					binaryWriter.Write("Pre-Amplifier Gain/" + this.m_sysParam.m_andorEM.m_fCurrentHSPreAmpGain.ToString());
					binaryWriter.Write("EM Gain/" + this.m_sysParam.m_andorEM.m_bEnableEMGain.ToString() + "/" + this.m_sysParam.m_andorEM.m_iEMGain.ToString());
				}
			}
			else
			{
				binaryWriter.Write("Acquisition Setting");
				binaryWriter.Write("Acquisition Mode/" + this.m_sysParam.m_andorIdus.m_acquisitionMode.ToString());
				binaryWriter.Write("Readout Mode/" + this.m_sysParam.m_andorIdus.m_readoutMode.ToString());
				binaryWriter.Write("Exposure Time/" + this.m_sysParam.m_andorIdus.m_fExposureTime.ToString());
				binaryWriter.Write("Vertical Shift Speed/" + this.m_sysParam.m_andorIdus.m_fCurrentVSSpeed.ToString());
				binaryWriter.Write("Readout Rate/" + this.m_sysParam.m_andorIdus.m_fCurrentHSReadoutRate.ToString());
				binaryWriter.Write("Pre-Amplifier Gain/" + this.m_sysParam.m_andorIdus.m_fCurrentHSPreAmpGain.ToString());
			}
			binaryWriter.Write("\n");
			binaryWriter.Write("Lens Information");
			binaryWriter.Write("Magnification/" + this.m_sysParam.m_lens.m_selectedLensInfo.m_strLensName.ToString());
			binaryWriter.Write("FOV/" + this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth.ToString() + "," + this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight.ToString());
			binaryWriter.Write("\n");
			binaryWriter.Write("Calibration");
			BinaryWriter binaryWriter2 = binaryWriter;
			string str = "Type/";
			int num = (int)this.m_sysParam.m_calibration.m_type;
			binaryWriter2.Write(str + num.ToString());
			BinaryWriter binaryWriter3 = binaryWriter;
			string str2 = "Unit/";
			num = (int)this.m_sysParam.m_calibration.m_unit;
			binaryWriter3.Write(str2 + num.ToString());
			binaryWriter.Write("Rayleigh/" + this.m_sysParam.m_calibration.m_dCurrentRayleigh.ToString());
			binaryWriter.Write("Pixel Width/" + this.m_sysParam.m_calibration.m_dPixelWidth.ToString());
			if (this.m_sysParam.m_calibration.m_grating.Length == 1 && this.m_sysParam.m_calibration.m_iSelectedGrating != 0)
			{
				binaryWriter.Write("Grating/" + this.m_sysParam.m_calibration.m_grating[0].m_strName.ToString());
				binaryWriter.Write("Center Wavelength/" + this.m_sysParam.m_calibration.m_grating[0].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString());
				binaryWriter.Write("Groove/" + this.m_sysParam.m_calibration.m_grating[0].m_dGroove.ToString());
				binaryWriter.Write("dV/" + this.m_sysParam.m_calibration.m_grating[0].m_dDv.ToString());
				binaryWriter.Write("Focal Length/" + this.m_sysParam.m_calibration.m_grating[0].m_dFocalLength.ToString());
				binaryWriter.Write("Title Angle/" + this.m_sysParam.m_calibration.m_grating[0].m_dTitleAngle.ToString());
				binaryWriter.Write("Offset/" + this.m_sysParam.m_calibration.m_grating[0].m_dOffset.ToString());
			}
			else
			{
				binaryWriter.Write("Grating/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName.ToString());
				binaryWriter.Write("Center Wavelength/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString());
				binaryWriter.Write("Groove/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove.ToString());
				binaryWriter.Write("dV/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv.ToString());
				binaryWriter.Write("Focal Length/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength.ToString());
				binaryWriter.Write("Title Angle/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle.ToString());
				binaryWriter.Write("Offset/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dOffset.ToString());
			}
			binaryWriter.Write("Polynomial Order/" + this.m_sysParam.m_calibration.m_iPolynomialOrder.ToString());
			binaryWriter.Write("Count/" + this.m_sysParam.m_calibration.m_dPixel.Length.ToString());
			string strData = "";
			for (int i = 0; i < this.m_sysParam.m_calibration.m_dPixel.Length; i++)
			{
				strData = strData + this.m_sysParam.m_calibration.m_dPixel[i].ToString() + ",";
			}
			binaryWriter.Write("Pixel/" + strData.ToString());
			strData = "";
			for (int j = 0; j < this.m_sysParam.m_calibration.m_dWavelength.Length; j++)
			{
				strData = strData + this.m_sysParam.m_calibration.m_dWavelength[j].ToString() + ",";
			}
			binaryWriter.Write("Wavelength/" + strData.ToString());
			binaryWriter.Write("\n");
			binaryWriter.Write("Motor Information");
			binaryWriter.Write("ND Filter/" + this.m_sysParam.m_motor.m_dCurrentNDFilter.ToString());
			binaryWriter.Write("Laser Filter/" + this.m_sysParam.m_motor.m_dCurrentLaserFilter.ToString());
			binaryWriter.Write("Pin Hole/" + this.m_sysParam.m_motor.m_iCurrentPinHole.ToString());
			binaryWriter.Write("\n");
			binaryWriter.Write("Stage Information");
			binaryWriter.Write(string.Concat(new string[]
			{
				"X/",
				this.m_sysParam.m_stage.m_dCurrentPosX.ToString(),
				"/Y/",
				this.m_sysParam.m_stage.m_dCurrentPosY.ToString(),
				"/Z/",
				this.m_sysParam.m_stage.m_dCurrentPosZ.ToString()
			}));
			binaryWriter.Write("\n");
			binaryWriter.Write("Size");
			binaryWriter.Write("X Pixels/" + this.m_spectrumData.m_iXPixels.ToString() + "/Y Pixels/" + this.m_spectrumData.m_iYPixels.ToString());
			binaryWriter.Write(string.Concat(new string[]
			{
				"Width/",
				this.m_iMapSizeX.ToString(),
				"/Height/",
				this.m_iMapSizeY.ToString(),
				"/Depth/",
				this.m_iMapSizeZ.ToString()
			}));
			binaryWriter.Write("Step XY/" + this.m_dMapStepXY.ToString() + "/Step Z/" + this.m_dMapStepZ.ToString());
			binaryWriter.Write("\n");
			binaryWriter.Write("X Axis Data");
			for (int x = 0; x < this.m_spectrumData.m_iXPixels; x++)
			{
				binaryWriter.Write(this.m_spectrumData.m_dXAxisData[x]);
			}
			binaryWriter.Write("Y Axis Data");
			Constants.DATA_TYPE dataType = this.m_dataType;
			if (dataType != Constants.DATA_TYPE.MAPPING_2D)
			{
				if (dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					for (int z = 0; z < this.m_iMapSizeZ; z++)
					{
						for (int y = 0; y < this.m_iMapSizeY; y++)
						{
							for (int x2 = 0; x2 < this.m_iMapSizeX; x2++)
							{
								int iIdx = this.m_iMapSizeX * this.m_iMapSizeY * z + this.m_iMapSizeX * y + x2;
								for (int k = 0; k < this.m_spectrumData.m_iXPixels; k++)
								{
									binaryWriter.Write(this.m_listMapSpectrum[iIdx][k]);
								}
							}
						}
					}
				}
			}
			else
			{
				for (int y2 = 0; y2 < this.m_iMapSizeY; y2++)
				{
					for (int x3 = 0; x3 < this.m_iMapSizeX; x3++)
					{
						int iIdx2 = this.m_iMapSizeX * y2 + x3;
						for (int l = 0; l < this.m_spectrumData.m_iXPixels; l++)
						{
							binaryWriter.Write(this.m_listMapSpectrum[iIdx2][l]);
						}
					}
				}
			}
			binaryWriter.Close();
			fileStream.Close();
			if (this.m_bmpOrg != null)
			{
				using (MemoryStream ms = new MemoryStream())
				{
					this.m_bmpOrg.Save(ms, ImageFormat.Bmp);
					Image image = Image.FromStream(ms);
					string strImgFileName = "";
					if (strFileName.Contains(".ezm"))
					{
						strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".ezm")) + ".bmp";
					}
					else if (strFileName.Contains(".rsm"))
					{
						strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".rsm")) + ".bmp";
					}
					image.Save(strImgFileName, ImageFormat.Bmp);
				}
			}
			if (strUserComment != null)
			{
				string strCommentFileName = "";
				if (strFileName.Contains(".ezm"))
				{
					strCommentFileName = strFileName.Substring(0, strFileName.IndexOf(".ezm")) + "_comment.txt";
				}
				else if (strFileName.Contains(".rsm"))
				{
					strCommentFileName = strFileName.Substring(0, strFileName.IndexOf(".rsm")) + "_comment.txt";
				}
				FileStream fileStream2 = new FileStream(strCommentFileName, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream2);
				streamWriter.WriteLine(strUserComment);
				streamWriter.Close();
				fileStream2.Close();
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00069404 File Offset: 0x00067604
		public void ExportData(string strFileName, bool bWithHeader = false)
		{
			FileStream fileStreamMapCsvData = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
			StreamWriter streamWriterMapCsvData = new StreamWriter(fileStreamMapCsvData);
			FileStream[] fileStreamTargetData = new FileStream[3];
			StreamWriter[] streamWriterTargetData = new StreamWriter[3];
			string strDelimiter = "";
			if (strFileName.Contains(".txt"))
			{
				string strMapFileName = strFileName.Substring(0, strFileName.IndexOf(".txt"));
				strDelimiter = "\t";
				for (int i = 0; i < 3; i++)
				{
					fileStreamTargetData[i] = new FileStream(string.Concat(new string[]
					{
						strMapFileName,
						"_ROI_#",
						(i + 1).ToString(),
						"_",
						this.m_mapDataTarget.ToString(),
						".txt"
					}), FileMode.Create, FileAccess.Write);
					streamWriterTargetData[i] = new StreamWriter(fileStreamTargetData[i]);
				}
			}
			else if (strFileName.Contains(".csv"))
			{
				string strMapFileName = strFileName.Substring(0, strFileName.IndexOf(".csv"));
				strDelimiter = ",";
				for (int j = 0; j < 3; j++)
				{
					fileStreamTargetData[j] = new FileStream(string.Concat(new string[]
					{
						strMapFileName,
						"_ROI_#",
						(j + 1).ToString(),
						"_",
						this.m_mapDataTarget.ToString(),
						".csv"
					}), FileMode.Create, FileAccess.Write);
					streamWriterTargetData[j] = new StreamWriter(fileStreamTargetData[j]);
				}
			}
			if (bWithHeader)
			{
				streamWriterMapCsvData.WriteLine("Spectrograph Setup");
				streamWriterMapCsvData.WriteLine("Type" + strDelimiter + this.m_sysParam.m_calibration.m_type.ToString());
				streamWriterMapCsvData.WriteLine("Unit" + strDelimiter + this.m_sysParam.m_calibration.m_unit.ToString());
				streamWriterMapCsvData.WriteLine("Rayleigh" + strDelimiter + this.m_sysParam.m_calibration.m_dCurrentRayleigh.ToString() + "nm");
				streamWriterMapCsvData.WriteLine("Grating" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName);
				switch (this.m_sysParam.m_calibration.m_unit)
				{
				case SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH:
					streamWriterMapCsvData.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[0].ToString() + "nm");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
					streamWriterMapCsvData.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[1].ToString() + "cm-1");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
					streamWriterMapCsvData.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[2].ToString() + "eV");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.INDEX:
					streamWriterMapCsvData.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[3].ToString() + "px");
					break;
				}
				streamWriterMapCsvData.WriteLine("Measuring Condition");
				SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						streamWriterMapCsvData.WriteLine("Acquisition Mode" + strDelimiter + this.m_sysParam.m_andorEM.m_acquisitionMode.ToString());
						streamWriterMapCsvData.WriteLine("Readout Mode" + strDelimiter + this.m_sysParam.m_andorEM.m_readoutMode.ToString());
						streamWriterMapCsvData.WriteLine("Vertical Shift Speed" + strDelimiter + this.m_sysParam.m_andorEM.m_fVSSpeeds[this.m_sysParam.m_andorEM.m_iVSSpeedIdx].ToString());
						streamWriterMapCsvData.WriteLine("Readout Rate" + strDelimiter + this.m_sysParam.m_andorEM.m_fHSReadoutRates[this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx].ToString() + "kHz at 16-bit");
						streamWriterMapCsvData.WriteLine("Pre-Amplifier Gain" + strDelimiter + this.m_sysParam.m_andorEM.m_fHSPreAmpGains[this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx].ToString());
						streamWriterMapCsvData.WriteLine("Exposure Time" + strDelimiter + this.m_sysParam.m_andorEM.m_fExposureTime.ToString() + "s");
						if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
						{
							streamWriterMapCsvData.WriteLine("EM Gain" + strDelimiter + this.m_sysParam.m_andorEM.m_iEMGain.ToString());
						}
					}
				}
				else
				{
					streamWriterMapCsvData.WriteLine("Acquisition Mode" + strDelimiter + this.m_sysParam.m_andorIdus.m_acquisitionMode.ToString());
					if (this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK)
					{
						streamWriterMapCsvData.WriteLine("Readout Mode" + strDelimiter + "FVB");
					}
					else
					{
						streamWriterMapCsvData.WriteLine("Readout Mode" + strDelimiter + this.m_sysParam.m_andorIdus.m_readoutMode.ToString());
					}
					streamWriterMapCsvData.WriteLine("Vertical Shift Speed" + strDelimiter + this.m_sysParam.m_andorIdus.m_fVSSpeeds[this.m_sysParam.m_andorIdus.m_iVSSpeedIdx].ToString());
					streamWriterMapCsvData.WriteLine("Readout Rate" + strDelimiter + this.m_sysParam.m_andorIdus.m_fHSReadoutRates[this.m_sysParam.m_andorIdus.m_iHSReadoutRateIdx].ToString() + "kHz at 16-bit");
					streamWriterMapCsvData.WriteLine("Pre-Amplifier Gain" + strDelimiter + this.m_sysParam.m_andorIdus.m_fHSPreAmpGains[this.m_sysParam.m_andorIdus.m_iHSPreAmpGainIdx].ToString());
					streamWriterMapCsvData.WriteLine("Exposure Time" + strDelimiter + this.m_sysParam.m_andorIdus.m_fExposureTime.ToString() + "s");
				}
				streamWriterMapCsvData.WriteLine("Laser Filter" + strDelimiter + this.m_sysParam.m_motor.m_dCurrentLaserFilter.ToString() + "nm");
				streamWriterMapCsvData.WriteLine("ND FIlter" + strDelimiter + this.m_sysParam.m_motor.m_dCurrentNDFilter.ToString() + "%");
				streamWriterMapCsvData.WriteLine("Pinhole" + strDelimiter + this.m_sysParam.m_motor.m_iCurrentPinHole.ToString() + "um");
				streamWriterMapCsvData.WriteLine("Lens Magnification" + strDelimiter + this.m_sysParam.m_lens.m_selectedLensInfo.m_strLensName.ToString());
				streamWriterMapCsvData.WriteLine(string.Concat(new string[]
				{
					"Stage Position X",
					strDelimiter,
					this.m_sysParam.m_stage.m_dCurrentPosX.ToString(),
					strDelimiter,
					"Stage Position Y",
					strDelimiter,
					this.m_sysParam.m_stage.m_dCurrentPosY.ToString(),
					strDelimiter,
					"Stage Position Z",
					strDelimiter,
					this.m_sysParam.m_stage.m_dCurrentPosZ.ToString()
				}));
				streamWriterMapCsvData.WriteLine(string.Concat(new string[]
				{
					"X Pixels",
					strDelimiter,
					this.m_spectrumData.m_iXPixels.ToString(),
					strDelimiter,
					"Y Pixels",
					strDelimiter,
					this.m_spectrumData.m_iYPixels.ToString()
				}));
				streamWriterMapCsvData.WriteLine(string.Concat(new string[]
				{
					"Map Width",
					strDelimiter,
					this.m_iMapSizeX.ToString(),
					strDelimiter,
					"Map Height",
					strDelimiter,
					this.m_iMapSizeY.ToString(),
					strDelimiter,
					"Map Depth",
					strDelimiter,
					this.m_iMapSizeZ.ToString()
				}));
				streamWriterMapCsvData.WriteLine(string.Concat(new string[]
				{
					"Step X/Y",
					strDelimiter,
					this.m_dMapStepXY.ToString(),
					"um",
					strDelimiter,
					"Step Z",
					strDelimiter,
					this.m_dMapStepZ.ToString(),
					"um"
				}));
			}
			streamWriterMapCsvData.WriteLine();
			for (int x = 0; x < this.m_spectrumData.m_iXPixels; x++)
			{
				streamWriterMapCsvData.Write(this.m_spectrumData.m_dXAxisData[x].ToString() + strDelimiter);
			}
			streamWriterMapCsvData.WriteLine();
			for (int z = 0; z < this.m_iMapSizeZ; z++)
			{
				for (int y = 0; y < this.m_iMapSizeY; y++)
				{
					for (int x2 = 0; x2 < this.m_iMapSizeX; x2++)
					{
						int iIdx = this.m_iMapSizeX * this.m_iMapSizeY * z + this.m_iMapSizeX * y + x2;
						for (int k = 0; k < this.m_spectrumData.m_iXPixels; k++)
						{
							streamWriterMapCsvData.Write(this.m_listMapSpectrum[iIdx][k].ToString() + strDelimiter);
						}
						streamWriterMapCsvData.WriteLine();
					}
				}
			}
			switch (this.m_mapDataTarget)
			{
			case Constants.MAPDATA_TARGET.PEAK:
				for (int z2 = 0; z2 < this.m_iMapSizeZ; z2++)
				{
					for (int y2 = 0; y2 < this.m_iMapSizeY; y2++)
					{
						for (int x3 = 0; x3 < this.m_iMapSizeX; x3++)
						{
							int iIdx2 = this.m_iMapSizeX * this.m_iMapSizeY * z2 + this.m_iMapSizeX * y2 + x3;
							for (int l = 0; l < this.m_listRois.Count; l++)
							{
								streamWriterTargetData[l].Write(this.m_listRois[l].m_data[iIdx2].m_dPeak.ToString() + strDelimiter);
							}
						}
						for (int m = 0; m < this.m_listRois.Count; m++)
						{
							streamWriterTargetData[m].WriteLine();
						}
					}
				}
				break;
			case Constants.MAPDATA_TARGET.FWHM:
				for (int z3 = 0; z3 < this.m_iMapSizeZ; z3++)
				{
					for (int y3 = 0; y3 < this.m_iMapSizeY; y3++)
					{
						for (int x4 = 0; x4 < this.m_iMapSizeX; x4++)
						{
							int iIdx3 = this.m_iMapSizeX * this.m_iMapSizeY * z3 + this.m_iMapSizeX * y3 + x4;
							for (int n = 0; n < this.m_listRois.Count; n++)
							{
								streamWriterTargetData[n].Write(this.m_listRois[n].m_data[iIdx3].m_dFwhm.ToString() + strDelimiter);
							}
						}
						for (int i2 = 0; i2 < this.m_listRois.Count; i2++)
						{
							streamWriterTargetData[i2].WriteLine();
						}
					}
				}
				break;
			case Constants.MAPDATA_TARGET.INTEGRAL:
				for (int z4 = 0; z4 < this.m_iMapSizeZ; z4++)
				{
					for (int y4 = 0; y4 < this.m_iMapSizeY; y4++)
					{
						for (int x5 = 0; x5 < this.m_iMapSizeX; x5++)
						{
							int iIdx4 = this.m_iMapSizeX * this.m_iMapSizeY * z4 + this.m_iMapSizeX * y4 + x5;
							for (int i3 = 0; i3 < this.m_listRois.Count; i3++)
							{
								streamWriterTargetData[i3].Write(this.m_listRois[i3].m_data[iIdx4].m_dIntegral.ToString() + strDelimiter);
							}
						}
						for (int i4 = 0; i4 < this.m_listRois.Count; i4++)
						{
							streamWriterTargetData[i4].WriteLine();
						}
					}
				}
				break;
			case Constants.MAPDATA_TARGET.WAVELENGTH:
				for (int z5 = 0; z5 < this.m_iMapSizeZ; z5++)
				{
					for (int y5 = 0; y5 < this.m_iMapSizeY; y5++)
					{
						for (int x6 = 0; x6 < this.m_iMapSizeX; x6++)
						{
							int iIdx5 = this.m_iMapSizeX * this.m_iMapSizeY * z5 + this.m_iMapSizeX * y5 + x6;
							for (int i5 = 0; i5 < this.m_listRois.Count; i5++)
							{
								streamWriterTargetData[i5].Write(this.m_listRois[i5].m_data[iIdx5].m_dWavelength.ToString() + strDelimiter);
							}
						}
						for (int i6 = 0; i6 < this.m_listRois.Count; i6++)
						{
							streamWriterTargetData[i6].WriteLine();
						}
					}
				}
				break;
			}
			fileStreamMapCsvData.Close();
			streamWriterMapCsvData.Close();
			for (int i7 = 0; i7 < 3; i7++)
			{
				streamWriterTargetData[i7].Close();
				fileStreamTargetData[i7].Close();
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0006A1D0 File Offset: 0x000683D0
		public void AddROI(int iStartIdx, int iEndIdx, int iDepth = 0, bool bIsEmpty = false)
		{
			MappingData.MapROI mapRoi = new MappingData.MapROI();
			mapRoi.m_strRoiName = "ROI #" + this.m_listRois.Count.ToString();
			mapRoi.m_iRoiNumber = this.m_listRois.Count;
			mapRoi.m_iStartIdx = iStartIdx;
			mapRoi.m_iEndIdx = iEndIdx;
			mapRoi.m_iMapSizeX = this.m_iMapSizeX;
			mapRoi.m_iMapSizeY = this.m_iMapSizeY;
			mapRoi.m_iMapSizeZ = this.m_iMapSizeZ;
			mapRoi.m_dMapStepXY = this.m_dMapStepXY;
			mapRoi.m_dMapStepZ = this.m_dMapStepZ;
			if (bIsEmpty)
			{
				mapRoi.m_iStartIdx = 0;
				mapRoi.m_iEndIdx = 49;
			}
			else
			{
				mapRoi.m_data = new MappingData.MapROI.Data[this.m_iMapSizeX * this.m_iMapSizeY];
				for (int i = 0; i < mapRoi.m_data.Length; i++)
				{
					mapRoi.m_data[i] = new MappingData.MapROI.Data();
				}
			}
			this.m_listRois.Add(mapRoi);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0006A2BC File Offset: 0x000684BC
		public void SetROIInfo(int iRoiIdx, int iStartIdx, int iEndIdx, int iDepth = 0)
		{
			this.m_listRois[iRoiIdx].m_data = null;
			this.m_listRois[iRoiIdx].m_iStartIdx = iStartIdx;
			this.m_listRois[iRoiIdx].m_iEndIdx = iEndIdx;
			this.m_listRois[iRoiIdx].m_iMapSizeX = this.m_iMapSizeX;
			this.m_listRois[iRoiIdx].m_iMapSizeY = this.m_iMapSizeY;
			this.m_listRois[iRoiIdx].m_iMapSizeZ = this.m_iMapSizeZ;
			this.m_listRois[iRoiIdx].m_dMapStepXY = this.m_dMapStepXY;
			this.m_listRois[iRoiIdx].m_dMapStepZ = this.m_dMapStepZ;
			Constants.DATA_TYPE dataType = this.m_dataType;
			if (dataType != Constants.DATA_TYPE.MAPPING_2D)
			{
				if (dataType == Constants.DATA_TYPE.MAPPING_3D)
				{
					this.m_listRois[iRoiIdx].m_data = new MappingData.MapROI.Data[this.m_iMapSizeX * this.m_iMapSizeY * this.m_iMapSizeZ];
				}
			}
			else
			{
				this.m_listRois[iRoiIdx].m_data = new MappingData.MapROI.Data[this.m_iMapSizeX * this.m_iMapSizeY];
			}
			for (int i = 0; i < this.m_listRois[iRoiIdx].m_data.Length; i++)
			{
				this.m_listRois[iRoiIdx].m_data[i] = new MappingData.MapROI.Data();
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0006A40C File Offset: 0x0006860C
		public void UpdateData()
		{
			for (int i = 0; i < this.m_listRois.Count; i++)
			{
				this.SetROIInfo(i, this.m_listRois[i].m_iStartIdx, this.m_listRois[i].m_iEndIdx, this.m_listRois[i].m_iMapSizeZ);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0006A46C File Offset: 0x0006866C
		public void RemoveROI(int iRoiIdx)
		{
			this.m_listRois.RemoveAt(iRoiIdx);
			for (int i = 0; i < this.m_listRois.Count; i++)
			{
				this.m_listRois[i].m_strRoiName = "ROI #" + i.ToString();
				this.m_listRois[i].m_iRoiNumber = i;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0006A4D0 File Offset: 0x000686D0
		public void UpdateROI(int iRoiIdx, int iStartIdx, int iEndIdx, int iDepth = 0, int iBegin = 0)
		{
			this.m_listRois[iRoiIdx].m_dMaxPeak = double.MinValue;
			this.m_listRois[iRoiIdx].m_dMinPeak = double.MaxValue;
			this.m_listRois[iRoiIdx].m_dMaxFwhm = double.MinValue;
			this.m_listRois[iRoiIdx].m_dMinFwhm = double.MaxValue;
			this.m_listRois[iRoiIdx].m_dMaxIntegral = double.MinValue;
			this.m_listRois[iRoiIdx].m_dMinIntegral = double.MaxValue;
			this.m_listRois[iRoiIdx].m_dOrgMinPeak = double.MaxValue;
			this.m_listRois[iRoiIdx].m_dOrgMaxPeak = double.MinValue;
			this.m_listRois[iRoiIdx].m_dOrgMinFwhm = double.MaxValue;
			this.m_listRois[iRoiIdx].m_dOrgMaxFwhm = double.MinValue;
			this.m_listRois[iRoiIdx].m_dOrgMaxIntegral = double.MinValue;
			this.m_listRois[iRoiIdx].m_dOrgMinIntegral = double.MaxValue;
			Constants.DATA_TYPE dataType = this.m_dataType;
			if (dataType == Constants.DATA_TYPE.MAPPING_2D)
			{
				for (int listIdx = iBegin; listIdx < this.m_listMapSpectrum.Count; listIdx++)
				{
					SpectrumData.ROI _roi = new SpectrumData.ROI();
					_roi.m_dXAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
					_roi.m_dYAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
					_roi.m_dNormYAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
					Array sourceArray = this.m_listMapSpectrum[listIdx].ToArray<double>();
					Array.Copy(this.m_spectrumData.m_dXAxisData, this.m_listRois[iRoiIdx].m_iStartIdx, _roi.m_dXAxisData, 0, this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx);
					Array.Copy(sourceArray, this.m_listRois[iRoiIdx].m_iStartIdx, _roi.m_dYAxisData, 0, this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx);
					SpectrumData.Analysis.CalculateROI(ref _roi, this.m_dPeakThreshold, false);
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeakPos = _roi.m_dXAxisData[_roi.m_iMaxIdx];
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak = _roi.m_dMaxValue;
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm = _roi.m_dFwhm;
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral = _roi.m_dIntegral;
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dMin = 0.0;
					this.m_listRois[iRoiIdx].m_data[listIdx].m_dWavelength = _roi.m_dXAxisData[_roi.m_iMaxIdx];
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak > this.m_listRois[iRoiIdx].m_dMaxPeak)
					{
						this.m_listRois[iRoiIdx].m_dMaxPeak = this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak;
						this.m_listRois[iRoiIdx].m_dOrgMaxPeak = this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak;
					}
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak < this.m_listRois[iRoiIdx].m_dMinPeak)
					{
						this.m_listRois[iRoiIdx].m_dMinPeak = this.m_listRois[iRoiIdx].m_data[listIdx].m_dPeak;
					}
					this.m_listRois[iRoiIdx].m_dOrgMinPeak = 0.0;
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm > this.m_listRois[iRoiIdx].m_dMaxFwhm)
					{
						this.m_listRois[iRoiIdx].m_dMaxFwhm = this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm;
						this.m_listRois[iRoiIdx].m_dOrgMaxFwhm = this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm;
					}
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm < this.m_listRois[iRoiIdx].m_dMinFwhm)
					{
						this.m_listRois[iRoiIdx].m_dMinFwhm = this.m_listRois[iRoiIdx].m_data[listIdx].m_dFwhm;
					}
					this.m_listRois[iRoiIdx].m_dOrgMinFwhm = 0.0;
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral > this.m_listRois[iRoiIdx].m_dMaxIntegral)
					{
						this.m_listRois[iRoiIdx].m_dMaxIntegral = this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral;
						this.m_listRois[iRoiIdx].m_dOrgMaxIntegral = this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral;
					}
					if (this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral < this.m_listRois[iRoiIdx].m_dMinIntegral)
					{
						this.m_listRois[iRoiIdx].m_dMinIntegral = this.m_listRois[iRoiIdx].m_data[listIdx].m_dIntegral;
					}
					this.m_listRois[iRoiIdx].m_dOrgMinIntegral = 0.0;
					this.m_listRois[iRoiIdx].m_dMaxWavelength = _roi.m_dXAxisData[_roi.m_dXAxisData.Length - 1];
					this.m_listRois[iRoiIdx].m_dMinWavelength = _roi.m_dXAxisData[0];
					this.m_listRois[iRoiIdx].m_dOrgMaxWavelength = _roi.m_dXAxisData[_roi.m_dXAxisData.Length - 1];
					this.m_listRois[iRoiIdx].m_dOrgMinWavelength = _roi.m_dXAxisData[0];
					_roi = null;
				}
				return;
			}
			if (dataType != Constants.DATA_TYPE.MAPPING_3D)
			{
				return;
			}
			for (int listIdx2 = iBegin; listIdx2 < this.m_listMapSpectrum.Count; listIdx2++)
			{
				SpectrumData.ROI _roi2 = new SpectrumData.ROI();
				_roi2.m_dXAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
				_roi2.m_dYAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
				_roi2.m_dNormYAxisData = new double[this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx];
				Array sourceArray2 = this.m_listMapSpectrum[listIdx2].ToArray<double>();
				Array.Copy(this.m_spectrumData.m_dXAxisData, this.m_listRois[iRoiIdx].m_iStartIdx, _roi2.m_dXAxisData, 0, this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx);
				Array.Copy(sourceArray2, this.m_listRois[iRoiIdx].m_iStartIdx, _roi2.m_dYAxisData, 0, this.m_listRois[iRoiIdx].m_iEndIdx - this.m_listRois[iRoiIdx].m_iStartIdx);
				SpectrumData.Analysis.CalculateROI(ref _roi2, this.m_dPeakThreshold, false);
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeakPos = _roi2.m_dXAxisData[_roi2.m_iMaxIdx];
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak = _roi2.m_dMaxValue;
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm = _roi2.m_dFwhm;
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral = _roi2.m_dIntegral;
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dMin = 0.0;
				this.m_listRois[iRoiIdx].m_data[listIdx2].m_dWavelength = _roi2.m_dXAxisData[_roi2.m_iMaxIdx];
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak > this.m_listRois[iRoiIdx].m_dMaxPeak)
				{
					this.m_listRois[iRoiIdx].m_dMaxPeak = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak;
					this.m_listRois[iRoiIdx].m_dOrgMaxPeak = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak;
				}
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak < this.m_listRois[iRoiIdx].m_dMinPeak)
				{
					this.m_listRois[iRoiIdx].m_dMinPeak = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dPeak;
				}
				this.m_listRois[iRoiIdx].m_dOrgMinPeak = 0.0;
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm > this.m_listRois[iRoiIdx].m_dMaxFwhm)
				{
					this.m_listRois[iRoiIdx].m_dMaxFwhm = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm;
					this.m_listRois[iRoiIdx].m_dOrgMaxFwhm = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm;
				}
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm < this.m_listRois[iRoiIdx].m_dMinFwhm)
				{
					this.m_listRois[iRoiIdx].m_dMinFwhm = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dFwhm;
				}
				this.m_listRois[iRoiIdx].m_dOrgMinFwhm = 0.0;
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral > this.m_listRois[iRoiIdx].m_dMaxIntegral)
				{
					this.m_listRois[iRoiIdx].m_dMaxIntegral = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral;
					this.m_listRois[iRoiIdx].m_dOrgMaxIntegral = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral;
				}
				if (this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral < this.m_listRois[iRoiIdx].m_dMinIntegral)
				{
					this.m_listRois[iRoiIdx].m_dMinIntegral = this.m_listRois[iRoiIdx].m_data[listIdx2].m_dIntegral;
				}
				this.m_listRois[iRoiIdx].m_dOrgMinIntegral = 0.0;
				this.m_listRois[iRoiIdx].m_dMaxWavelength = _roi2.m_dXAxisData[_roi2.m_dXAxisData.Length - 1];
				this.m_listRois[iRoiIdx].m_dMinWavelength = _roi2.m_dXAxisData[0];
				this.m_listRois[iRoiIdx].m_dOrgMaxWavelength = _roi2.m_dXAxisData[_roi2.m_dXAxisData.Length - 1];
				this.m_listRois[iRoiIdx].m_dOrgMinWavelength = _roi2.m_dXAxisData[0];
				_roi2 = null;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00008A84 File Offset: 0x00006C84
		public void UpdateROIInfo()
		{
		}

		// Token: 0x040004B1 RID: 1201
		public List<MappingData.MapROI> m_listRois = new List<MappingData.MapROI>();

		// Token: 0x040004B2 RID: 1202
		public Constants.DATA_TYPE m_dataType;

		// Token: 0x040004B3 RID: 1203
		public Constants.MAPDATA_TARGET m_mapDataTarget;

		// Token: 0x040004B4 RID: 1204
		public SysParam m_sysParam;

		// Token: 0x040004B5 RID: 1205
		public SpectrumData.ArithmeticParam m_arithmeticParam = new SpectrumData.ArithmeticParam();

		// Token: 0x040004B6 RID: 1206
		public SpectrumData.AnalysisParam m_analysisParam = new SpectrumData.AnalysisParam();

		// Token: 0x040004B7 RID: 1207
		public SpectrumData m_spectrumData;

		// Token: 0x040004B8 RID: 1208
		public List<double[]> m_listMapSpectrum;

		// Token: 0x040004B9 RID: 1209
		public Bitmap m_bmpOrg;

		// Token: 0x040004BA RID: 1210
		public RectangleF m_rectMapArea;

		// Token: 0x040004BB RID: 1211
		public DateTime m_acqTime;

		// Token: 0x040004BC RID: 1212
		public int m_iMapSizeX;

		// Token: 0x040004BD RID: 1213
		public int m_iMapSizeY;

		// Token: 0x040004BE RID: 1214
		public int m_iMapSizeZ;

		// Token: 0x040004BF RID: 1215
		public double m_dMapStepXY;

		// Token: 0x040004C0 RID: 1216
		public double m_dMapStepZ;

		// Token: 0x040004C1 RID: 1217
		public double m_dPeakThreshold;

		// Token: 0x040004C2 RID: 1218
		public string m_strUserComment;

		// Token: 0x040004C3 RID: 1219
		public Constants.XAXIS_UNIT m_xAxisUnit;

		// Token: 0x02000071 RID: 113
		public class MapROI
		{
			// Token: 0x040007BF RID: 1983
			public MappingData.MapROI.Data[] m_data;

			// Token: 0x040007C0 RID: 1984
			public Color m_minColor = Color.Black;

			// Token: 0x040007C1 RID: 1985
			public Color m_maxColor = Color.White;

			// Token: 0x040007C2 RID: 1986
			public Color m_crosshairColor = Color.Cyan;

			// Token: 0x040007C3 RID: 1987
			public string m_strRoiName;

			// Token: 0x040007C4 RID: 1988
			public bool m_bIsCrosshairVisible = true;

			// Token: 0x040007C5 RID: 1989
			public int m_iRoiNumber;

			// Token: 0x040007C6 RID: 1990
			public int m_iStartIdx;

			// Token: 0x040007C7 RID: 1991
			public int m_iEndIdx;

			// Token: 0x040007C8 RID: 1992
			public int m_iMapSizeX;

			// Token: 0x040007C9 RID: 1993
			public int m_iMapSizeY;

			// Token: 0x040007CA RID: 1994
			public int m_iMapSizeZ;

			// Token: 0x040007CB RID: 1995
			public double m_dMapStepXY;

			// Token: 0x040007CC RID: 1996
			public double m_dMapStepZ;

			// Token: 0x040007CD RID: 1997
			public double m_dMaxPeak = double.MinValue;

			// Token: 0x040007CE RID: 1998
			public double m_dMinPeak = double.MaxValue;

			// Token: 0x040007CF RID: 1999
			public double m_dMaxFwhm = double.MinValue;

			// Token: 0x040007D0 RID: 2000
			public double m_dMinFwhm = double.MaxValue;

			// Token: 0x040007D1 RID: 2001
			public double m_dMaxIntegral = double.MinValue;

			// Token: 0x040007D2 RID: 2002
			public double m_dMinIntegral = double.MaxValue;

			// Token: 0x040007D3 RID: 2003
			public double m_dMaxWavelength;

			// Token: 0x040007D4 RID: 2004
			public double m_dMinWavelength;

			// Token: 0x040007D5 RID: 2005
			public double m_dOrgMaxPeak = double.MinValue;

			// Token: 0x040007D6 RID: 2006
			public double m_dOrgMinPeak;

			// Token: 0x040007D7 RID: 2007
			public double m_dOrgMaxFwhm = double.MinValue;

			// Token: 0x040007D8 RID: 2008
			public double m_dOrgMinFwhm;

			// Token: 0x040007D9 RID: 2009
			public double m_dOrgMaxIntegral = double.MinValue;

			// Token: 0x040007DA RID: 2010
			public double m_dOrgMinIntegral;

			// Token: 0x040007DB RID: 2011
			public double m_dOrgMaxWavelength;

			// Token: 0x040007DC RID: 2012
			public double m_dOrgMinWavelength;

			// Token: 0x0200008D RID: 141
			public class Data
			{
				// Token: 0x040008C7 RID: 2247
				public double m_dPeakPos;

				// Token: 0x040008C8 RID: 2248
				public double m_dPeak;

				// Token: 0x040008C9 RID: 2249
				public double m_dFwhm;

				// Token: 0x040008CA RID: 2250
				public double m_dIntegral;

				// Token: 0x040008CB RID: 2251
				public double m_dMin;

				// Token: 0x040008CC RID: 2252
				public double m_dWavelength;
			}
		}
	}
}
