using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MathNet.Numerics;
using MathNet.Numerics.LinearRegression;

namespace RAON_Spec
{
	// Token: 0x02000013 RID: 19
	public class SpectrumData : ICloneable
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00080B67 File Offset: 0x0007ED67
		public SpectrumData()
		{
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00080B90 File Offset: 0x0007ED90
		public SpectrumData(SysParam sysParam)
		{
			this.m_sysParam = (SysParam)sysParam.Clone();
			this.m_xAxisUnit = (Constants.XAXIS_UNIT)this.m_sysParam.m_calibration.m_unit;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00080BEC File Offset: 0x0007EDEC
		public void SetSysParam(SysParam sysParam)
		{
			this.m_sysParam = (SysParam)sysParam.Clone();
			if (this.m_iXPixels == 0 && this.m_iYPixels == 0)
			{
				SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
				if (ccdType == SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					this.m_iXPixels = this.m_sysParam.m_andorIdus.m_iXPixels;
					this.m_iYPixels = this.m_sysParam.m_andorIdus.m_iYPixels;
					return;
				}
				if (ccdType != SysParam.CCD_TYPE.ANDOR_EM)
				{
					return;
				}
				this.m_iXPixels = this.m_sysParam.m_andorEM.m_iXPixels;
				this.m_iYPixels = this.m_sysParam.m_andorEM.m_iYPixels;
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00080C87 File Offset: 0x0007EE87
		public SysParam GetSysParam()
		{
			return this.m_sysParam;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00080C90 File Offset: 0x0007EE90
		public bool BackgroundSubtraction(SpectrumData.AnalysisParam analysisParam)
		{
			this.m_dCorrectedYAxisData = new double[this.m_dYAxisData.Length];
			this.m_dBackground = new double[this.m_dYAxisData.Length];
			int iCount = this.m_dYAxisData.Length / this.m_dXAxisData.Length;
			switch (analysisParam.m_backSubMethod)
			{
			case Constants.BACKSUB_METHOD.POLYFIT:
				for (int i = 0; i < iCount; i++)
				{
					int iOffset = i * this.m_dXAxisData.Length;
					double[] dTemp = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					double[] dBack = new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset, dTemp, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.BackSubByPolyFit(analysisParam.m_iBackSubPolyOrder, this.m_dXAxisData, dTemp, ref dBack), 0, this.m_dCorrectedYAxisData, iOffset, this.m_dXAxisData.Length);
					Array.Copy(dBack, 0, this.m_dBackground, iOffset, this.m_dXAxisData.Length);
					dBack = null;
				}
				break;
			case Constants.BACKSUB_METHOD.MDE:
				for (int j = 0; j < iCount; j++)
				{
					int iOffset2 = j * this.m_dXAxisData.Length;
					double[] dTemp2 = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					double[] dBack2 = new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset2, dTemp2, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.BackSubByMDE(analysisParam.m_iBackSubWindowSize, dTemp2, ref dBack2), 0, this.m_dCorrectedYAxisData, iOffset2, this.m_dXAxisData.Length);
					Array.Copy(dBack2, 0, this.m_dBackground, iOffset2, this.m_dXAxisData.Length);
					dBack2 = null;
				}
				break;
			case Constants.BACKSUB_METHOD.MANUAL:
				for (int k = 0; k < iCount; k++)
				{
					int iOffset3 = k * this.m_dXAxisData.Length;
					double[] dXAxisData = new double[analysisParam.m_iBackSubPeakCount];
					double[] dYAxisData = new double[analysisParam.m_iBackSubPeakCount];
					double[] dOrgYAxisData = new double[this.m_dXAxisData.Length];
					double[] dBack3 = new double[this.m_dXAxisData.Length];
					for (int l = 0; l < analysisParam.m_listPeakPos.Count; l++)
					{
						dXAxisData[l] = this.m_dXAxisData[analysisParam.m_listPeakPos[l]];
						dYAxisData[l] = this.m_dYAxisData[iOffset3 + analysisParam.m_listPeakPos[l]];
					}
					Array.Copy(this.m_dYAxisData, iOffset3, dOrgYAxisData, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.BackSubByManual(this.m_dXAxisData, dOrgYAxisData, analysisParam.m_iBackSubPolyOrder, dXAxisData, dYAxisData, ref dBack3), 0, this.m_dCorrectedYAxisData, iOffset3, this.m_dXAxisData.Length);
					Array.Copy(dBack3, 0, this.m_dBackground, iOffset3, this.m_dXAxisData.Length);
					dBack3 = null;
				}
				break;
			case Constants.BACKSUB_METHOD.FILE:
				if (this.m_dFileBackground == null)
				{
					return false;
				}
				for (int m = 0; m < iCount; m++)
				{
					int iOffset4 = m * this.m_dXAxisData.Length;
					double[] dTemp3 = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset4, dTemp3, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.BackSubByData(dTemp3, this.m_dFileBackground), 0, this.m_dCorrectedYAxisData, iOffset4, this.m_dXAxisData.Length);
					Array.Copy(this.m_dFileBackground, 0, this.m_dBackground, iOffset4, this.m_dXAxisData.Length);
				}
				break;
			case Constants.BACKSUB_METHOD.CURRENT:
				if (this.m_dCurrentBackground == null)
				{
					return false;
				}
				for (int n = 0; n < iCount; n++)
				{
					int iOffset5 = n * this.m_dXAxisData.Length;
					double[] dTemp4 = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset5, dTemp4, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.BackSubByData(dTemp4, this.m_dCurrentBackground), 0, this.m_dCorrectedYAxisData, iOffset5, this.m_dXAxisData.Length);
					Array.Copy(this.m_dCurrentBackground, 0, this.m_dBackground, iOffset5, this.m_dXAxisData.Length);
				}
				break;
			}
			return true;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000810C0 File Offset: 0x0007F2C0
		public void Smoothing(SpectrumData.AnalysisParam analysisParam)
		{
			this.m_dSmoothedYAxisData = new double[this.m_dYAxisData.Length];
			int iCount = this.m_dYAxisData.Length / this.m_dXAxisData.Length;
			switch (analysisParam.m_smoothMethod)
			{
			case Constants.SMOOTH_METHOD.SAV_GORAY:
				for (int i = 0; i < iCount; i++)
				{
					int iOffset = i * this.m_dXAxisData.Length;
					double[] dTemp = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset, dTemp, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.SmoothBySavitzkiGoray(analysisParam.m_iSmoothPolyOrder, analysisParam.m_iSmoothWindowSize, dTemp), 0, this.m_dSmoothedYAxisData, iOffset, this.m_dXAxisData.Length);
				}
				return;
			case Constants.SMOOTH_METHOD.MOV_AVG:
				for (int j = 0; j < iCount; j++)
				{
					int iOffset2 = j * this.m_dXAxisData.Length;
					double[] dTemp2 = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset2, dTemp2, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.SmoothByMovingAverage(analysisParam.m_iSmoothWindowSize, dTemp2), 0, this.m_dSmoothedYAxisData, iOffset2, this.m_dXAxisData.Length);
				}
				return;
			case Constants.SMOOTH_METHOD.MEDIAN:
				for (int k = 0; k < iCount; k++)
				{
					int iOffset3 = k * this.m_dXAxisData.Length;
					double[] dTemp3 = new double[this.m_dXAxisData.Length];
					new double[this.m_dXAxisData.Length];
					Array.Copy(this.m_dYAxisData, iOffset3, dTemp3, 0, this.m_dXAxisData.Length);
					Array.Copy(SpectrumData.Analysis.SmoothByMedian(analysisParam.m_iSmoothWindowSize, dTemp3), 0, this.m_dSmoothedYAxisData, iOffset3, this.m_dXAxisData.Length);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00081274 File Offset: 0x0007F474
		public bool GetBackgroundData(string strFilePath)
		{
			FileStream fileStream = new FileStream(strFilePath, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			SysParam sysParam = new SysParam(true);
			string[] strPart = binaryReader.ReadString().Split(new char[]
			{
				'/'
			});
			string text = strPart[1];
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
					if (!(text == "IMAGE"))
					{
						goto IL_1AD;
					}
					break;
				case 6:
					if (!(text == "SINGLE"))
					{
						goto IL_1AD;
					}
					goto IL_1AD;
				case 7:
				case 9:
				case 15:
				case 16:
				case 18:
				case 20:
					goto IL_1AD;
				case 8:
					if (!(text == "SCANNING"))
					{
						goto IL_1AD;
					}
					break;
				case 10:
				{
					char c = text[8];
					if (c != '2')
					{
						if (c != '3')
						{
							if (c != 'N')
							{
								goto IL_1AD;
							}
							if (!(text == "Z_SCANNING"))
							{
								goto IL_1AD;
							}
						}
						else if (!(text == "MAPPING_3D"))
						{
							goto IL_1AD;
						}
					}
					else if (!(text == "MAPPING_2D"))
					{
						goto IL_1AD;
					}
					break;
				}
				case 11:
					if (!(text == "MULTI_TRACK"))
					{
						goto IL_1AD;
					}
					break;
				case 12:
					if (!(text == "HRS_SCANNING"))
					{
						goto IL_1AD;
					}
					break;
				case 13:
					if (!(text == "KINETIC_IMAGE"))
					{
						goto IL_1AD;
					}
					break;
				case 14:
					if (!(text == "KINETIC_SINGLE"))
					{
						goto IL_1AD;
					}
					break;
				case 17:
					if (!(text == "SPECTRUM_SCANNING"))
					{
						goto IL_1AD;
					}
					break;
				case 19:
					if (!(text == "KINETIC_MULTI_TRACK"))
					{
						goto IL_1AD;
					}
					break;
				case 21:
					if (!(text == "MULTI_POINTS_SCANNING"))
					{
						goto IL_1AD;
					}
					break;
				default:
					goto IL_1AD;
				}
				return false;
			}
			IL_1AD:
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			strPart = binaryReader.ReadString().Split(new char[]
			{
				'/'
			});
			if (strPart[1] == "ANDOR_IDUS")
			{
				sysParam._ccdType = SysParam.CCD_TYPE.ANDOR_IDUS;
			}
			binaryReader.ReadString();
			SysParam.CCD_TYPE ccdType = sysParam._ccdType;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					strPart = binaryReader.ReadString().Split(new char[]
					{
						'/'
					});
					text = strPart[1];
					if (!(text == "SINGLE"))
					{
						if (!(text == "ACCUMULATE"))
						{
							if (!(text == "KINETIC"))
							{
								if (text == "RUN_TIL_ABORT")
								{
									sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
								}
							}
							else
							{
								sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.KINETIC;
							}
						}
						else
						{
							sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE;
						}
					}
					else
					{
						sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
					}
					strPart = binaryReader.ReadString().Split(new char[]
					{
						'/'
					});
					text = strPart[1];
					if (!(text == "FVB"))
					{
						if (!(text == "IMAGE"))
						{
							if (text == "MULTI_TRACK")
							{
								sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.MULTI_TRACK;
							}
						}
						else
						{
							sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.IMAGE;
						}
					}
					else
					{
						sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
					}
					binaryReader.ReadString();
					if (sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
					{
						binaryReader.ReadString();
						binaryReader.ReadString();
					}
					if (sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
					{
						binaryReader.ReadString();
						binaryReader.ReadString();
						binaryReader.ReadString();
						binaryReader.ReadString();
					}
					if (sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
					{
						binaryReader.ReadString();
						binaryReader.ReadString();
					}
					binaryReader.ReadString();
					binaryReader.ReadString();
					binaryReader.ReadString();
					strPart = binaryReader.ReadString().Split(new char[]
					{
						'/'
					});
					sysParam.m_andorEM.m_bEnableEMGain = bool.Parse(strPart[1]);
					sysParam.m_andorEM.m_iEMGain = int.Parse(strPart[2]);
				}
			}
			else
			{
				strPart = binaryReader.ReadString().Split(new char[]
				{
					'/'
				});
				text = strPart[1];
				if (!(text == "SINGLE"))
				{
					if (!(text == "ACCUMULATE"))
					{
						if (!(text == "KINETIC"))
						{
							if (text == "RUN_TIL_ABORT")
							{
								sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
							}
						}
						else
						{
							sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.KINETIC;
						}
					}
					else
					{
						sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE;
					}
				}
				else
				{
					sysParam.m_andorIdus.m_acquisitionMode = SysParam.AndorIdus.ACQUISITION_MODE.SINGLE;
				}
				strPart = binaryReader.ReadString().Split(new char[]
				{
					'/'
				});
				text = strPart[1];
				if (!(text == "FVB"))
				{
					if (!(text == "SINGLE_TRACK"))
					{
						if (!(text == "IMAGE"))
						{
							if (text == "MULTI_TRACK")
							{
								sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK;
							}
						}
						else
						{
							sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.IMAGE;
						}
					}
					else
					{
						sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK;
					}
				}
				else
				{
					sysParam.m_andorIdus.m_readoutMode = SysParam.AndorIdus.READOUT_MODE.FVB;
				}
				binaryReader.ReadString();
				if (sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
				{
					binaryReader.ReadString();
					binaryReader.ReadString();
				}
				if (sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
				{
					binaryReader.ReadString();
					binaryReader.ReadString();
					binaryReader.ReadString();
					binaryReader.ReadString();
				}
				if (sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK)
				{
					binaryReader.ReadString();
					binaryReader.ReadString();
				}
				binaryReader.ReadString();
				binaryReader.ReadString();
				binaryReader.ReadString();
			}
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			binaryReader.ReadString();
			strPart = binaryReader.ReadString().Split(new char[]
			{
				'/'
			});
			int iXPixels = int.Parse(strPart[1]);
			int.Parse(strPart[3]);
			binaryReader.ReadString();
			binaryReader.ReadString();
			double[] dXAxisData = new double[iXPixels];
			this.m_dFileBackground = new double[iXPixels];
			for (int x = 0; x < iXPixels; x++)
			{
				dXAxisData[x] = binaryReader.ReadDouble();
			}
			this.m_dFileBackground = new double[iXPixels];
			binaryReader.ReadString();
			for (int x2 = 0; x2 < iXPixels; x2++)
			{
				this.m_dFileBackground[x2] = binaryReader.ReadDouble();
			}
			binaryReader.Close();
			fileStream.Close();
			return dXAxisData[0] == this.m_dXAxisData[0] && dXAxisData[iXPixels - 1] == this.m_dXAxisData[this.m_iXPixels - 1];
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00081979 File Offset: 0x0007FB79
		public void SetBackgroundData(double[] dBackground)
		{
			this.m_dCurrentBackground = new double[dBackground.Length];
			Array.Copy(dBackground, this.m_dCurrentBackground, dBackground.Length);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00081998 File Offset: 0x0007FB98
		public void SetXAxisData(double[] dXAxisData)
		{
			this.m_dXAxisData = new double[dXAxisData.Length];
			Array.Copy(dXAxisData, this.m_dXAxisData, dXAxisData.Length);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000819B7 File Offset: 0x0007FBB7
		public void SetYAxisData(double[] dYAxisData)
		{
			this.m_dYAxisData = new double[dYAxisData.Length];
			Array.Copy(dYAxisData, this.m_dYAxisData, dYAxisData.Length);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000819B7 File Offset: 0x0007FBB7
		public void SetYAxisData(int[] iYAxisData)
		{
			this.m_dYAxisData = new double[iYAxisData.Length];
			Array.Copy(iYAxisData, this.m_dYAxisData, iYAxisData.Length);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000819D8 File Offset: 0x0007FBD8
		public void AddROI(int iStartIdx, int iEndIdx, int iPixelIdx = 0, int iKineticIdx = 0)
		{
			SpectrumData.ROI roi = new SpectrumData.ROI();
			roi.m_strRoiName = "ROI #" + this.m_listRois.Count.ToString();
			roi.m_iRoiNumber = this.m_listRois.Count;
			roi.m_iStartIdx = iStartIdx;
			roi.m_iEndIdx = iEndIdx;
			roi.m_dXAxisData = new double[iEndIdx - iStartIdx];
			roi.m_dYAxisData = new double[iEndIdx - iStartIdx];
			roi.m_dNormYAxisData = new double[iEndIdx - iStartIdx];
			int iIdx = 0;
			switch (this.m_dataType)
			{
			case Constants.DATA_TYPE.SINGLE:
			case Constants.DATA_TYPE.SPECTRUM_SCANNING:
			case Constants.DATA_TYPE.HRS_SCANNING:
			case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
				for (int i = iStartIdx; i < iEndIdx; i++)
				{
					roi.m_dXAxisData[iIdx] = this.m_dXAxisData[i];
					roi.m_dYAxisData[iIdx] = this.m_dYAxisData[i];
					iIdx++;
				}
				break;
			case Constants.DATA_TYPE.IMAGE:
			case Constants.DATA_TYPE.MULTI_TRACK:
				iStartIdx = iPixelIdx * this.m_iXPixels + iStartIdx;
				iEndIdx = iPixelIdx * this.m_iXPixels + iEndIdx;
				for (int j = iStartIdx; j < iEndIdx; j++)
				{
					roi.m_dXAxisData[iIdx] = this.m_dXAxisData[j];
					roi.m_dYAxisData[iIdx] = this.m_dYAxisData[j];
					iIdx++;
				}
				break;
			case Constants.DATA_TYPE.KINETIC_SINGLE:
			case Constants.DATA_TYPE.Z_SCANNING:
				iStartIdx = iKineticIdx * this.m_iXPixels + iStartIdx;
				iEndIdx = iKineticIdx * this.m_iXPixels + iEndIdx;
				for (int k = iStartIdx; k < iEndIdx; k++)
				{
					roi.m_dXAxisData[iIdx] = this.m_dXAxisData[k];
					roi.m_dYAxisData[iIdx] = this.m_dYAxisData[k];
					iIdx++;
				}
				break;
			case Constants.DATA_TYPE.KINETIC_IMAGE:
			case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
				iStartIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iStartIdx;
				iEndIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iEndIdx;
				for (int l = iStartIdx; l < iEndIdx; l++)
				{
					roi.m_dXAxisData[iIdx] = this.m_dXAxisData[l];
					roi.m_dYAxisData[iIdx] = this.m_dYAxisData[l];
					iIdx++;
				}
				break;
			}
			SpectrumData.Analysis.CalculateROI(ref roi, double.MinValue, true);
			this.m_listRois.Add(roi);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00081C00 File Offset: 0x0007FE00
		public void RemoveROI(int iRoiIdx)
		{
			this.m_listRois.RemoveAt(iRoiIdx);
			for (int i = 0; i < this.m_listRois.Count; i++)
			{
				this.UpdateROI(i, this.m_listRois[i].m_iStartIdx, this.m_listRois[i].m_iEndIdx, 0, 0);
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00081C5C File Offset: 0x0007FE5C
		public void UpdateROI(int iRoiIdx, int iStartIdx, int iEndIdx, int iPixelIdx = 0, int iKineticIdx = 0)
		{
			SpectrumData.ROI roi = new SpectrumData.ROI();
			roi.m_strRoiName = "ROI #" + iRoiIdx.ToString();
			roi.m_iRoiNumber = iRoiIdx;
			roi.m_iStartIdx = iStartIdx;
			roi.m_iEndIdx = iEndIdx;
			roi.m_dXAxisData = new double[iEndIdx - iStartIdx];
			roi.m_dYAxisData = new double[iEndIdx - iStartIdx];
			roi.m_dNormYAxisData = new double[iEndIdx - iStartIdx];
			int iIdx = 0;
			int x = iStartIdx;
			if (this.m_analysisParam.m_bEnableBackSub)
			{
				switch (this.m_dataType)
				{
				case Constants.DATA_TYPE.SINGLE:
				case Constants.DATA_TYPE.SPECTRUM_SCANNING:
				case Constants.DATA_TYPE.HRS_SCANNING:
				case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
					for (int i = iStartIdx; i < iEndIdx; i++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[i];
						roi.m_dYAxisData[iIdx] = this.m_dCorrectedYAxisData[i];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.IMAGE:
				case Constants.DATA_TYPE.MULTI_TRACK:
					iStartIdx = iPixelIdx * this.m_iXPixels + iStartIdx;
					iEndIdx = iPixelIdx * this.m_iXPixels + iEndIdx;
					for (int j = iStartIdx; j < iEndIdx; j++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dCorrectedYAxisData[j];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.KINETIC_SINGLE:
				case Constants.DATA_TYPE.Z_SCANNING:
					iStartIdx = iKineticIdx * this.m_iXPixels + iStartIdx;
					iEndIdx = iKineticIdx * this.m_iXPixels + iEndIdx;
					for (int k = iStartIdx; k < iEndIdx; k++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dCorrectedYAxisData[k];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.KINETIC_IMAGE:
				case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
					iStartIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iStartIdx;
					iEndIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iEndIdx;
					for (int l = iStartIdx; l < iEndIdx; l++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dCorrectedYAxisData[l];
						iIdx++;
					}
					break;
				}
			}
			else
			{
				switch (this.m_dataType)
				{
				case Constants.DATA_TYPE.SINGLE:
				case Constants.DATA_TYPE.SPECTRUM_SCANNING:
				case Constants.DATA_TYPE.HRS_SCANNING:
				case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
					for (int m = iStartIdx; m < iEndIdx; m++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[m];
						roi.m_dYAxisData[iIdx] = this.m_dYAxisData[m];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.IMAGE:
				case Constants.DATA_TYPE.MULTI_TRACK:
					iStartIdx = iPixelIdx * this.m_iXPixels + iStartIdx;
					iEndIdx = iPixelIdx * this.m_iXPixels + iEndIdx;
					for (int n = iStartIdx; n < iEndIdx; n++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dYAxisData[n];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.KINETIC_SINGLE:
				case Constants.DATA_TYPE.Z_SCANNING:
					iStartIdx = iKineticIdx * this.m_iXPixels + iStartIdx;
					iEndIdx = iKineticIdx * this.m_iXPixels + iEndIdx;
					for (int i2 = iStartIdx; i2 < iEndIdx; i2++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dYAxisData[i2];
						iIdx++;
					}
					break;
				case Constants.DATA_TYPE.KINETIC_IMAGE:
				case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
					iStartIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iStartIdx;
					iEndIdx = iPixelIdx * this.m_iXPixels + this.m_iXPixels * this.m_iYPixels * iKineticIdx + iEndIdx;
					for (int i3 = iStartIdx; i3 < iEndIdx; i3++)
					{
						roi.m_dXAxisData[iIdx] = this.m_dXAxisData[x++];
						roi.m_dYAxisData[iIdx] = this.m_dYAxisData[i3];
						iIdx++;
					}
					break;
				}
			}
			SpectrumData.Analysis.CalculateROI(ref roi, double.MinValue, true);
			this.m_listRois[iRoiIdx] = roi;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00082030 File Offset: 0x00080230
		public void SaveData(string strFileName, string strUserComment = null)
		{
			MainForm mainForm = Application.OpenForms["MainForm"] as MainForm;
			FileStream fileStream = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
			BinaryWriter binaryWriter = new BinaryWriter(fileStream);
			double[] dYAxisData;
			if (this.m_analysisParam.m_bEnableBackSub)
			{
				if (mainForm.ckb_saveAsRawData.Checked)
				{
					dYAxisData = new double[this.m_dYAxisData.Length];
					Array.Copy(this.m_dYAxisData, dYAxisData, this.m_dYAxisData.Length);
				}
				else
				{
					dYAxisData = new double[this.m_dCorrectedYAxisData.Length];
					Array.Copy(this.m_dCorrectedYAxisData, dYAxisData, this.m_dCorrectedYAxisData.Length);
				}
			}
			else
			{
				dYAxisData = new double[this.m_dYAxisData.Length];
				Array.Copy(this.m_dYAxisData, dYAxisData, this.m_dYAxisData.Length);
			}
			binaryWriter.Write("File Type/" + this.m_dataType.ToString());
			binaryWriter.Write("Acquisition Time/" + this.m_acqTime.ToString());
			binaryWriter.Write("User Comment/" + this.m_strUserComment);
			binaryWriter.Write("\n");
			binaryWriter.Write("Spectroscopy CCD");
			binaryWriter.Write("Type/" + this.m_sysParam._ccdType.ToString());
			SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
			string strData;
			if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
			{
				if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
				{
					binaryWriter.Write("Acquisition Setting");
					binaryWriter.Write("Acquisition Mode/" + this.m_sysParam.m_andorEM.m_acquisitionMode.ToString());
					binaryWriter.Write("Readout Mode/" + this.m_sysParam.m_andorEM.m_readoutMode.ToString());
					binaryWriter.Write("Exposure Time/" + this.m_sysParam.m_andorEM.m_fExposureTime.ToString());
					if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
					{
						binaryWriter.Write("Number of Accumulation/" + this.m_sysParam.m_andorEM.m_iNumOfAccum.ToString());
						binaryWriter.Write("Accumulation Cycle/" + this.m_sysParam.m_andorEM.m_fAccumCycle.ToString());
					}
					if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
					{
						binaryWriter.Write("Number of Accumulation/" + this.m_sysParam.m_andorEM.m_iNumOfAccum.ToString());
						binaryWriter.Write("Accumulation Cycle/" + this.m_sysParam.m_andorEM.m_fAccumCycle.ToString());
						binaryWriter.Write("Number of Kinetic/" + this.m_sysParam.m_andorEM.m_iNumOfKinetic.ToString());
						binaryWriter.Write("Kinetic Cycle/" + this.m_sysParam.m_andorEM.m_fKineticCycle.ToString());
					}
					if (this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
					{
						binaryWriter.Write("Number of Track/" + this.m_sysParam.m_andorEM.m_iNumOfTrack.ToString());
						strData = "";
						for (int i = 0; i < this.m_sysParam.m_andorEM.m_iTracks.Length; i++)
						{
							strData = strData + this.m_sysParam.m_andorEM.m_iTracks[i].ToString() + ",";
						}
						binaryWriter.Write("Tracks/" + strData);
					}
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
				if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
				{
					binaryWriter.Write("Number of Accumulation/" + this.m_sysParam.m_andorIdus.m_iNumOfAccum.ToString());
					binaryWriter.Write("Accumulation Cycle/" + this.m_sysParam.m_andorIdus.m_fAccumCycle.ToString());
				}
				if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
				{
					binaryWriter.Write("Number of Accumulation/" + this.m_sysParam.m_andorIdus.m_iNumOfAccum.ToString());
					binaryWriter.Write("Accumulation Cycle/" + this.m_sysParam.m_andorIdus.m_fAccumCycle.ToString());
					binaryWriter.Write("Number of Kinetic/" + this.m_sysParam.m_andorIdus.m_iNumOfKinetic.ToString());
					binaryWriter.Write("Kinetic Cycle/" + this.m_sysParam.m_andorIdus.m_fKineticCycle.ToString());
				}
				if (this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK)
				{
					binaryWriter.Write("Number of Track/" + this.m_sysParam.m_andorIdus.m_iNumOfTrack.ToString());
					strData = "";
					for (int j = 0; j < this.m_sysParam.m_andorIdus.m_iTracks.Length; j++)
					{
						strData = strData + this.m_sysParam.m_andorIdus.m_iTracks[j].ToString() + ",";
					}
					binaryWriter.Write("Tracks/" + strData);
				}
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
			binaryWriter.Write("Grating/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName.ToString());
			binaryWriter.Write("Center Wavelength/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString());
			binaryWriter.Write("Groove/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dGroove.ToString());
			binaryWriter.Write("dV/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dDv.ToString());
			binaryWriter.Write("Focal Length/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dFocalLength.ToString());
			binaryWriter.Write("Title Angle/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dTitleAngle.ToString());
			binaryWriter.Write("Offset/" + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dOffset.ToString());
			binaryWriter.Write("Polynomial Order/" + this.m_sysParam.m_calibration.m_iPolynomialOrder.ToString());
			binaryWriter.Write("Count/" + this.m_sysParam.m_calibration.m_dPixel.Length.ToString());
			strData = "";
			for (int k = 0; k < this.m_sysParam.m_calibration.m_dPixel.Length; k++)
			{
				strData = strData + this.m_sysParam.m_calibration.m_dPixel[k].ToString() + ",";
			}
			binaryWriter.Write("Pixel/" + strData.ToString());
			strData = "";
			for (int l = 0; l < this.m_sysParam.m_calibration.m_dWavelength.Length; l++)
			{
				strData = strData + this.m_sysParam.m_calibration.m_dWavelength[l].ToString() + ",";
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
			binaryWriter.Write("X Pixels/" + this.m_iXPixels.ToString() + "/Y Pixels/" + this.m_iYPixels.ToString());
			if (this.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
			{
				binaryWriter.Write("Data Count/" + this.m_dXAxisData.Length.ToString());
			}
			else if (this.m_dataType == Constants.DATA_TYPE.Z_SCANNING)
			{
				binaryWriter.Write("Scanning Count/" + this.m_iScanningCount.ToString() + "/Scanning Step/" + this.m_dScanningZStep.ToString());
			}
			binaryWriter.Write("\n");
			binaryWriter.Write("X Axis Data");
			if (this.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
			{
				for (int x = 0; x < this.m_dXAxisData.Length; x++)
				{
					binaryWriter.Write(this.m_dXAxisData[x]);
				}
			}
			else
			{
				for (int x2 = 0; x2 < this.m_iXPixels; x2++)
				{
					binaryWriter.Write(this.m_dXAxisData[x2]);
				}
			}
			binaryWriter.Write("Y Axis Data");
			switch (this.m_dataType)
			{
			case Constants.DATA_TYPE.SINGLE:
			case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
				for (int x3 = 0; x3 < this.m_iXPixels; x3++)
				{
					binaryWriter.Write(dYAxisData[x3]);
				}
				break;
			case Constants.DATA_TYPE.IMAGE:
				for (int y = 0; y < this.m_iYPixels; y++)
				{
					for (int x4 = 0; x4 < this.m_iXPixels; x4++)
					{
						int iIdx = y * this.m_iXPixels + x4;
						binaryWriter.Write(dYAxisData[iIdx]);
					}
				}
				break;
			case Constants.DATA_TYPE.MULTI_TRACK:
				for (int y2 = 0; y2 < this.m_iTrackCount; y2++)
				{
					for (int x5 = 0; x5 < this.m_iXPixels; x5++)
					{
						int iIdx2 = y2 * this.m_iXPixels + x5;
						binaryWriter.Write(dYAxisData[iIdx2]);
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_SINGLE:
				for (int y3 = 0; y3 < this.m_iKineticCount; y3++)
				{
					for (int x6 = 0; x6 < this.m_iXPixels; x6++)
					{
						int iIdx3 = y3 * this.m_iXPixels + x6;
						binaryWriter.Write(dYAxisData[iIdx3]);
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_IMAGE:
				for (int m = 0; m < this.m_iKineticCount; m++)
				{
					for (int y4 = 0; y4 < this.m_iYPixels; y4++)
					{
						for (int x7 = 0; x7 < this.m_iXPixels; x7++)
						{
							int iIdx4 = (m * this.m_iYPixels + y4) * this.m_iXPixels + x7;
							binaryWriter.Write(dYAxisData[iIdx4]);
						}
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
				for (int n = 0; n < this.m_iKineticCount; n++)
				{
					for (int y5 = 0; y5 < this.m_iTrackCount; y5++)
					{
						for (int x8 = 0; x8 < this.m_iXPixels; x8++)
						{
							int iIdx5 = (n * this.m_iTrackCount + y5) * this.m_iXPixels + x8;
							binaryWriter.Write(dYAxisData[iIdx5]);
						}
					}
				}
				break;
			case Constants.DATA_TYPE.SPECTRUM_SCANNING:
			case Constants.DATA_TYPE.HRS_SCANNING:
				for (int x9 = 0; x9 < dYAxisData.Length; x9++)
				{
					binaryWriter.Write(dYAxisData[x9]);
				}
				break;
			case Constants.DATA_TYPE.Z_SCANNING:
				for (int y6 = 0; y6 < this.m_iScanningCount; y6++)
				{
					for (int x10 = 0; x10 < this.m_iXPixels; x10++)
					{
						int iIdx6 = y6 * this.m_iXPixels + x10;
						binaryWriter.Write(dYAxisData[iIdx6]);
					}
				}
				break;
			}
			binaryWriter.Write("\n");
			binaryWriter.Close();
			fileStream.Close();
			if (strUserComment != null)
			{
				string strCommentFileName = "";
				if (strFileName.Contains(".ezs"))
				{
					strCommentFileName = strFileName.Substring(0, strFileName.IndexOf(".ezs")) + "_comment.txt";
				}
				else if (strFileName.Contains(".rss"))
				{
					strCommentFileName = strFileName.Substring(0, strFileName.IndexOf(".rss")) + "_comment.txt";
				}
				FileStream fileStream2 = new FileStream(strCommentFileName, FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(fileStream2);
				streamWriter.WriteLine(strUserComment);
				streamWriter.Close();
				fileStream2.Close();
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00083050 File Offset: 0x00081250
		public void LoadData(string strFileName)
		{
			Form form = Application.OpenForms["MainForm"];
			FileStream fileStream = new FileStream(strFileName, FileMode.Open, FileAccess.Read);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			this.m_sysParam = new SysParam(false);
			string strData = binaryReader.ReadString();
			string[] strPart = strData.Split(new char[]
			{
				'/'
			});
			string text = strPart[1];
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
					if (text == "IMAGE")
					{
						this.m_dataType = Constants.DATA_TYPE.IMAGE;
					}
					break;
				case 6:
					if (text == "SINGLE")
					{
						this.m_dataType = Constants.DATA_TYPE.SINGLE;
					}
					break;
				case 10:
					if (text == "Z_SCANNING")
					{
						this.m_dataType = Constants.DATA_TYPE.Z_SCANNING;
					}
					break;
				case 11:
					if (text == "MULTI_TRACK")
					{
						this.m_dataType = Constants.DATA_TYPE.MULTI_TRACK;
					}
					break;
				case 12:
					if (text == "HRS_SCANNING")
					{
						this.m_dataType = Constants.DATA_TYPE.HRS_SCANNING;
					}
					break;
				case 13:
					if (text == "KINETIC_IMAGE")
					{
						this.m_dataType = Constants.DATA_TYPE.KINETIC_IMAGE;
					}
					break;
				case 14:
					if (text == "KINETIC_SINGLE")
					{
						this.m_dataType = Constants.DATA_TYPE.KINETIC_SINGLE;
					}
					break;
				case 17:
					if (text == "SPECTRUM_SCANNING")
					{
						this.m_dataType = Constants.DATA_TYPE.SPECTRUM_SCANNING;
					}
					break;
				case 19:
					if (text == "KINETIC_MULTI_TRACK")
					{
						this.m_dataType = Constants.DATA_TYPE.KINETIC_MULTI_TRACK;
					}
					break;
				case 21:
					if (text == "MULTI_POINTS_SCANNING")
					{
						this.m_dataType = Constants.DATA_TYPE.MULTI_POINTS_SCANNING;
					}
					break;
				}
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
				this.m_strUserComment = strPart[1];
			}
			else
			{
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_strUserComment = strPart[1];
			}
			binaryReader.ReadString();
			binaryReader.ReadString();
			strData = binaryReader.ReadString();
			strPart = strData.Split(new char[]
			{
				'/'
			});
			text = strPart[1];
			if (!(text == "ANDOR_IDUS"))
			{
				if (text == "ANDOR_EM")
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
					text = strPart[1];
					if (!(text == "SINGLE"))
					{
						if (!(text == "ACCUMULATE"))
						{
							if (!(text == "KINETIC"))
							{
								if (text == "RUN_TIL_ABORT")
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
					text = strPart[1];
					if (!(text == "FVB"))
					{
						if (!(text == "IMAGE"))
						{
							if (text == "MULTI_TRACK")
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
					if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
					{
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_sysParam.m_andorEM.m_iNumOfAccum = int.Parse(strPart[1]);
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_sysParam.m_andorEM.m_fAccumCycle = float.Parse(strPart[1]);
					}
					if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
					{
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_sysParam.m_andorEM.m_iNumOfAccum = int.Parse(strPart[1]);
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_sysParam.m_andorEM.m_fAccumCycle = float.Parse(strPart[1]);
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_iKineticCount = int.Parse(strPart[1]);
						this.m_sysParam.m_andorEM.m_iNumOfKinetic = this.m_iKineticCount;
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_dKineticCycleTime = (double)float.Parse(strPart[1]);
						this.m_sysParam.m_andorEM.m_fKineticCycle = (float)this.m_dKineticCycleTime;
					}
					if (this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
					{
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_iTrackCount = int.Parse(strPart[1]);
						this.m_sysParam.m_andorEM.m_iNumOfTrack = this.m_iTrackCount;
						strData = binaryReader.ReadString();
						strPart = strData.Split(new char[]
						{
							'/'
						});
						this.m_iTracks = new int[this.m_iTrackCount * 2];
						for (int i = 1; i < this.m_iTrackCount * 2 + 1; i++)
						{
							this.m_iTracks[i - 1] = int.Parse(strPart[i]);
						}
						this.m_sysParam.m_andorEM.m_iTracks = this.m_iTracks.ToArray<int>();
					}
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
				text = strPart[1];
				if (!(text == "SINGLE"))
				{
					if (!(text == "ACCUMULATE"))
					{
						if (!(text == "KINETIC"))
						{
							if (text == "RUN_TIL_ABORT")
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
				text = strPart[1];
				if (!(text == "FVB"))
				{
					if (!(text == "SINGLE_TRACK"))
					{
						if (!(text == "IMAGE"))
						{
							if (text == "MULTI_TRACK")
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
				if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
				{
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorIdus.m_iNumOfAccum = int.Parse(strPart[1]);
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorIdus.m_fAccumCycle = float.Parse(strPart[1]);
				}
				if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
				{
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorIdus.m_iNumOfAccum = int.Parse(strPart[1]);
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_sysParam.m_andorIdus.m_fAccumCycle = float.Parse(strPart[1]);
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_iKineticCount = int.Parse(strPart[1]);
					this.m_sysParam.m_andorIdus.m_iNumOfKinetic = this.m_iKineticCount;
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_dKineticCycleTime = (double)float.Parse(strPart[1]);
					this.m_sysParam.m_andorIdus.m_fKineticCycle = (float)this.m_dKineticCycleTime;
				}
				if (this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK)
				{
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_iTrackCount = int.Parse(strPart[1]);
					this.m_sysParam.m_andorIdus.m_iNumOfTrack = this.m_iTrackCount;
					strData = binaryReader.ReadString();
					strPart = strData.Split(new char[]
					{
						'/'
					});
					this.m_iTracks = new int[this.m_iTrackCount * 2];
					for (int j = 1; j < this.m_iTrackCount * 2 + 1; j++)
					{
						this.m_iTracks[j - 1] = int.Parse(strPart[j]);
					}
					this.m_sysParam.m_andorIdus.m_iTracks = this.m_iTracks.ToArray<int>();
				}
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
			for (int k = 0; k < iDataCount; k++)
			{
				this.m_sysParam.m_calibration.m_dPixel[k] = double.Parse(strPart[k]);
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
			for (int l = 0; l < iDataCount; l++)
			{
				this.m_sysParam.m_calibration.m_dWavelength[l] = double.Parse(strPart[l]);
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
			this.m_iXPixels = int.Parse(strPart[1]);
			this.m_iYPixels = int.Parse(strPart[3]);
			if (this.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
			{
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				iDataCount = int.Parse(strPart[1]);
				strData = binaryReader.ReadString();
				strData = binaryReader.ReadString();
				this.m_dXAxisData = new double[iDataCount];
				for (int x = 0; x < iDataCount; x++)
				{
					this.m_dXAxisData[x] = binaryReader.ReadDouble();
				}
			}
			else if (this.m_dataType == Constants.DATA_TYPE.Z_SCANNING)
			{
				strData = binaryReader.ReadString();
				strPart = strData.Split(new char[]
				{
					'/'
				});
				this.m_iScanningCount = int.Parse(strPart[1]);
				this.m_dScanningZStep = double.Parse(strPart[3]);
				strData = binaryReader.ReadString();
				strData = binaryReader.ReadString();
				this.m_dXAxisData = new double[this.m_iXPixels];
				for (int x2 = 0; x2 < this.m_iXPixels; x2++)
				{
					this.m_dXAxisData[x2] = binaryReader.ReadDouble();
				}
			}
			else
			{
				strData = binaryReader.ReadString();
				strData = binaryReader.ReadString();
				this.m_dXAxisData = new double[this.m_iXPixels];
				for (int x3 = 0; x3 < this.m_iXPixels; x3++)
				{
					this.m_dXAxisData[x3] = binaryReader.ReadDouble();
				}
			}
			switch (this.m_dataType)
			{
			case Constants.DATA_TYPE.SINGLE:
			case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
				this.m_dYAxisData = new double[this.m_iXPixels];
				strData = binaryReader.ReadString();
				for (int x4 = 0; x4 < this.m_iXPixels; x4++)
				{
					this.m_dYAxisData[x4] = binaryReader.ReadDouble();
				}
				break;
			case Constants.DATA_TYPE.IMAGE:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iYPixels];
				strData = binaryReader.ReadString();
				for (int y = 0; y < this.m_iYPixels; y++)
				{
					for (int x5 = 0; x5 < this.m_iXPixels; x5++)
					{
						int iIdx = y * this.m_iXPixels + x5;
						this.m_dYAxisData[iIdx] = binaryReader.ReadDouble();
					}
				}
				break;
			case Constants.DATA_TYPE.MULTI_TRACK:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iTrackCount];
				strData = binaryReader.ReadString();
				for (int y2 = 0; y2 < this.m_iTrackCount; y2++)
				{
					for (int x6 = 0; x6 < this.m_iXPixels; x6++)
					{
						int iIdx2 = y2 * this.m_iXPixels + x6;
						this.m_dYAxisData[iIdx2] = binaryReader.ReadDouble();
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_SINGLE:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iKineticCount];
				strData = binaryReader.ReadString();
				for (int y3 = 0; y3 < this.m_iKineticCount; y3++)
				{
					for (int x7 = 0; x7 < this.m_iXPixels; x7++)
					{
						int iIdx3 = y3 * this.m_iXPixels + x7;
						this.m_dYAxisData[iIdx3] = binaryReader.ReadDouble();
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_IMAGE:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iYPixels * this.m_iKineticCount];
				strData = binaryReader.ReadString();
				for (int m = 0; m < this.m_iKineticCount; m++)
				{
					for (int y4 = 0; y4 < this.m_iYPixels; y4++)
					{
						for (int x8 = 0; x8 < this.m_iXPixels; x8++)
						{
							int iIdx4 = (m * this.m_iYPixels + y4) * this.m_iXPixels + x8;
							this.m_dYAxisData[iIdx4] = binaryReader.ReadDouble();
						}
					}
				}
				break;
			case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iTrackCount * this.m_iKineticCount];
				strData = binaryReader.ReadString();
				for (int n = 0; n < this.m_iKineticCount; n++)
				{
					for (int y5 = 0; y5 < this.m_iTrackCount; y5++)
					{
						for (int x9 = 0; x9 < this.m_iXPixels; x9++)
						{
							int iIdx5 = (n * this.m_iTrackCount + y5) * this.m_iXPixels + x9;
							this.m_dYAxisData[iIdx5] = binaryReader.ReadDouble();
						}
					}
				}
				break;
			case Constants.DATA_TYPE.SPECTRUM_SCANNING:
			case Constants.DATA_TYPE.HRS_SCANNING:
				this.m_dYAxisData = new double[iDataCount];
				strData = binaryReader.ReadString();
				for (int x10 = 0; x10 < iDataCount; x10++)
				{
					this.m_dYAxisData[x10] = binaryReader.ReadDouble();
				}
				break;
			case Constants.DATA_TYPE.Z_SCANNING:
				this.m_dYAxisData = new double[this.m_iXPixels * this.m_iScanningCount];
				strData = binaryReader.ReadString();
				for (int y6 = 0; y6 < this.m_iScanningCount; y6++)
				{
					for (int x11 = 0; x11 < this.m_iXPixels; x11++)
					{
						int iIdx6 = y6 * this.m_iXPixels + x11;
						this.m_dYAxisData[iIdx6] = binaryReader.ReadDouble();
					}
				}
				break;
			}
			binaryReader.Close();
			fileStream.Close();
			string strImgFileName = "";
			if (strFileName.Contains(".ezs"))
			{
				strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".ezs")) + ".bmp";
			}
			else if (strFileName.Contains(".rss"))
			{
				strImgFileName = strFileName.Substring(0, strFileName.IndexOf(".rss")) + ".bmp";
			}
			if (new FileInfo(strImgFileName).Exists)
			{
				using (Image image = Image.FromFile(strImgFileName))
				{
					this.m_bmpOpticalImage = new Bitmap(image);
				}
				double num = (double)this.m_bmpOpticalImage.Width / (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iWidth;
				double num2 = (double)this.m_bmpOpticalImage.Height / (double)this.m_sysParam.m_lens.m_selectedLensInfo.m_iHeight;
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00084850 File Offset: 0x00082A50
		public void ExportData(string strFileName, bool bWithHeader = false)
		{
			MainForm mainForm = Application.OpenForms["MainForm"] as MainForm;
			FileStream fileStream = new FileStream(strFileName, FileMode.Create, FileAccess.Write);
			StreamWriter streamWriter = new StreamWriter(fileStream);
			string strDelimiter = "";
			double[] dYAxisData;
			if (this.m_analysisParam.m_bEnableBackSub)
			{
				if (mainForm.ckb_saveAsRawData.Checked)
				{
					dYAxisData = new double[this.m_dYAxisData.Length];
					Array.Copy(this.m_dYAxisData, dYAxisData, this.m_dYAxisData.Length);
				}
				else
				{
					dYAxisData = new double[this.m_dCorrectedYAxisData.Length];
					Array.Copy(this.m_dCorrectedYAxisData, dYAxisData, this.m_dCorrectedYAxisData.Length);
				}
			}
			else
			{
				dYAxisData = new double[this.m_dYAxisData.Length];
				Array.Copy(this.m_dYAxisData, dYAxisData, this.m_dYAxisData.Length);
			}
			if (strFileName.Contains(".txt"))
			{
				strDelimiter = "\t";
			}
			else if (strFileName.Contains(".csv"))
			{
				strDelimiter = ",";
			}
			if (bWithHeader)
			{
				streamWriter.WriteLine("Date", string.Concat(new string[]
				{
					strDelimiter,
					this.m_acqTime.ToShortDateString(),
					" - ",
					this.m_acqTime.Hour.ToString(),
					"_",
					this.m_acqTime.Minute.ToString(),
					"_",
					this.m_acqTime.Second.ToString()
				}));
				streamWriter.WriteLine("Spectrograph Setup");
				streamWriter.WriteLine("Type" + strDelimiter + this.m_sysParam.m_calibration.m_type.ToString());
				streamWriter.WriteLine("Unit" + strDelimiter + this.m_sysParam.m_calibration.m_unit.ToString());
				streamWriter.WriteLine("Rayleigh" + strDelimiter + this.m_sysParam.m_calibration.m_dCurrentRayleigh.ToString() + "nm");
				streamWriter.WriteLine("Grating" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_strName);
				switch (this.m_sysParam.m_calibration.m_unit)
				{
				case SysParam.Calibration.CALIBRATION_UNIT.WAVELENGTH:
					streamWriter.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString() + "nm");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.RAMAN_SHIFT:
					streamWriter.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString() + "cm-1");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.ELECTRON_VOLT:
					streamWriter.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString() + "eV");
					break;
				case SysParam.Calibration.CALIBRATION_UNIT.INDEX:
					streamWriter.WriteLine("Center" + strDelimiter + this.m_sysParam.m_calibration.m_grating[this.m_sysParam.m_calibration.m_iSelectedGrating].m_dCenterValue[(int)this.m_sysParam.m_calibration.m_unit].ToString() + "px");
					break;
				}
				streamWriter.WriteLine();
				streamWriter.WriteLine("Measuring Condition");
				SysParam.CCD_TYPE ccdType = this.m_sysParam._ccdType;
				if (ccdType != SysParam.CCD_TYPE.ANDOR_IDUS)
				{
					if (ccdType == SysParam.CCD_TYPE.ANDOR_EM)
					{
						streamWriter.WriteLine("Acquisition Mode" + strDelimiter + this.m_sysParam.m_andorEM.m_acquisitionMode.ToString());
						streamWriter.WriteLine("Readout Mode" + strDelimiter + this.m_sysParam.m_andorEM.m_readoutMode.ToString());
						streamWriter.WriteLine("Vertical Shift Speed" + strDelimiter + this.m_sysParam.m_andorEM.m_fVSSpeeds[this.m_sysParam.m_andorEM.m_iVSSpeedIdx].ToString());
						streamWriter.WriteLine("Readout Rate" + strDelimiter + this.m_sysParam.m_andorEM.m_fHSReadoutRates[this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx].ToString() + "kHz at 16-bit");
						streamWriter.WriteLine("Pre-Amplifier Gain" + strDelimiter + this.m_sysParam.m_andorEM.m_fHSPreAmpGains[this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx].ToString());
						streamWriter.WriteLine("Exposure Time" + strDelimiter + this.m_sysParam.m_andorEM.m_fExposureTime.ToString() + "s");
						if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
						{
							streamWriter.WriteLine("EM Gain" + strDelimiter + this.m_sysParam.m_andorEM.m_iEMGain.ToString());
						}
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
						{
							streamWriter.WriteLine("Number of Accumulation" + strDelimiter + this.m_sysParam.m_andorEM.m_iNumOfAccum.ToString());
							streamWriter.WriteLine("Accumulation Cycle" + strDelimiter + this.m_sysParam.m_andorEM.m_fAccumCycle.ToString() + "s");
						}
						if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
						{
							streamWriter.WriteLine("Number of Accumulation" + strDelimiter + this.m_sysParam.m_andorEM.m_iNumOfAccum.ToString());
							streamWriter.WriteLine("Accumulation Cycle" + strDelimiter + this.m_sysParam.m_andorEM.m_fAccumCycle.ToString() + "s");
							streamWriter.WriteLine("Number of Kinetic" + strDelimiter + this.m_sysParam.m_andorEM.m_iNumOfKinetic.ToString());
							streamWriter.WriteLine("Kinetic Cycle" + strDelimiter + this.m_sysParam.m_andorEM.m_fKineticCycle.ToString() + "s");
						}
						if (this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
						{
							streamWriter.WriteLine("Number of Track" + strDelimiter + this.m_sysParam.m_andorEM.m_iNumOfTrack.ToString());
							string str = "";
							for (int i = 0; i < this.m_sysParam.m_andorEM.m_iTracks.Length; i += 2)
							{
								str = str + this.m_sysParam.m_andorEM.m_iTracks[i].ToString() + "-" + this.m_sysParam.m_andorEM.m_iTracks[i + 1].ToString();
							}
							streamWriter.WriteLine("Tracks" + strDelimiter + str);
						}
					}
				}
				else
				{
					streamWriter.WriteLine("Acquisition Mode" + strDelimiter + this.m_sysParam.m_andorIdus.m_acquisitionMode.ToString());
					if (this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.SINGLE_TRACK)
					{
						streamWriter.WriteLine("Readout Mode" + strDelimiter + "FVB");
					}
					else
					{
						streamWriter.WriteLine("Readout Mode" + strDelimiter + this.m_sysParam.m_andorIdus.m_readoutMode.ToString());
					}
					streamWriter.WriteLine("Vertical Shift Speed" + strDelimiter + this.m_sysParam.m_andorIdus.m_fVSSpeeds[this.m_sysParam.m_andorIdus.m_iVSSpeedIdx].ToString());
					streamWriter.WriteLine("Readout Rate" + strDelimiter + this.m_sysParam.m_andorIdus.m_fHSReadoutRates[this.m_sysParam.m_andorIdus.m_iHSReadoutRateIdx].ToString() + "kHz at 16-bit");
					streamWriter.WriteLine("Pre-Amplifier Gain" + strDelimiter + this.m_sysParam.m_andorIdus.m_fHSPreAmpGains[this.m_sysParam.m_andorIdus.m_iHSPreAmpGainIdx].ToString());
					streamWriter.WriteLine("Exposure Time" + strDelimiter + this.m_sysParam.m_andorIdus.m_fExposureTime.ToString() + "s");
					if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.ACCUMULATE)
					{
						streamWriter.WriteLine("Number of Accumulation" + strDelimiter + this.m_sysParam.m_andorIdus.m_iNumOfAccum.ToString());
						streamWriter.WriteLine("Accumulation Cycle" + strDelimiter + this.m_sysParam.m_andorIdus.m_fAccumCycle.ToString() + "s");
					}
					if (this.m_sysParam.m_andorIdus.m_acquisitionMode == SysParam.AndorIdus.ACQUISITION_MODE.KINETIC)
					{
						streamWriter.WriteLine("Number of Accumulation" + strDelimiter + this.m_sysParam.m_andorIdus.m_iNumOfAccum.ToString());
						streamWriter.WriteLine("Accumulation Cycle" + strDelimiter + this.m_sysParam.m_andorIdus.m_fAccumCycle.ToString() + "s");
						streamWriter.WriteLine("Number of Kinetic" + strDelimiter + this.m_sysParam.m_andorIdus.m_iNumOfKinetic.ToString());
						streamWriter.WriteLine("Kinetic Cycle" + strDelimiter + this.m_sysParam.m_andorIdus.m_fKineticCycle.ToString() + "s");
					}
					if (this.m_sysParam.m_andorIdus.m_readoutMode == SysParam.AndorIdus.READOUT_MODE.MULTI_TRACK)
					{
						streamWriter.WriteLine("Number of Track" + strDelimiter + this.m_sysParam.m_andorIdus.m_iNumOfTrack.ToString());
						string str2 = "";
						for (int j = 0; j < this.m_sysParam.m_andorIdus.m_iTracks.Length; j += 2)
						{
							str2 = str2 + this.m_sysParam.m_andorIdus.m_iTracks[j].ToString() + "-" + this.m_sysParam.m_andorIdus.m_iTracks[j + 1].ToString();
						}
						streamWriter.WriteLine("Tracks" + strDelimiter + str2);
					}
				}
				streamWriter.WriteLine("Laser Filter" + strDelimiter + this.m_sysParam.m_motor.m_dCurrentLaserFilter.ToString() + "nm");
				streamWriter.WriteLine("ND FIlter" + strDelimiter + this.m_sysParam.m_motor.m_dCurrentNDFilter.ToString() + "%");
				streamWriter.WriteLine("Pinhole" + strDelimiter + this.m_sysParam.m_motor.m_iCurrentPinHole.ToString() + "um");
				streamWriter.WriteLine("Lens Magnification" + strDelimiter + this.m_sysParam.m_lens.m_selectedLensInfo.m_strLensName.ToString());
				streamWriter.WriteLine(string.Concat(new string[]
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
				if (this.m_dataType == Constants.DATA_TYPE.SPECTRUM_SCANNING || this.m_dataType == Constants.DATA_TYPE.HRS_SCANNING)
				{
					streamWriter.WriteLine(string.Concat(new string[]
					{
						"X Pixels",
						strDelimiter,
						this.m_iXPixels.ToString(),
						strDelimiter,
						"Y Pixels",
						strDelimiter,
						this.m_iYPixels.ToString()
					}));
					streamWriter.WriteLine("Data Count" + strDelimiter + this.m_dXAxisData.ToString());
				}
				else if (this.m_dataType == Constants.DATA_TYPE.Z_SCANNING)
				{
					streamWriter.WriteLine(string.Concat(new string[]
					{
						"X Pixels",
						strDelimiter,
						this.m_iXPixels.ToString(),
						strDelimiter,
						"Y Pixels",
						strDelimiter,
						this.m_iYPixels.ToString()
					}));
					streamWriter.WriteLine(string.Concat(new string[]
					{
						"Scanning Count",
						strDelimiter,
						this.m_iScanningCount.ToString(),
						strDelimiter,
						"Step",
						strDelimiter,
						this.m_dScanningZStep.ToString()
					}));
				}
				else
				{
					streamWriter.WriteLine(string.Concat(new string[]
					{
						"X Pixels",
						strDelimiter,
						this.m_iXPixels.ToString(),
						strDelimiter,
						"Y Pixels",
						strDelimiter,
						this.m_iYPixels.ToString()
					}));
				}
			}
			streamWriter.WriteLine();
			streamWriter.WriteLine("X Axis Data" + strDelimiter + "Y Axis Data");
			switch (this.m_dataType)
			{
			case Constants.DATA_TYPE.SINGLE:
			case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
				for (int x = 0; x < this.m_iXPixels; x++)
				{
					streamWriter.WriteLine(this.m_dXAxisData[x].ToString() + strDelimiter + dYAxisData[x].ToString());
				}
				break;
			case Constants.DATA_TYPE.IMAGE:
				for (int x2 = 0; x2 < this.m_iXPixels; x2++)
				{
					streamWriter.Write(this.m_dXAxisData[x2].ToString() + strDelimiter);
					for (int y = 0; y < this.m_iYPixels; y++)
					{
						int iIdx = y * this.m_iXPixels + x2;
						streamWriter.Write(dYAxisData[iIdx].ToString() + strDelimiter);
					}
					streamWriter.WriteLine();
				}
				break;
			case Constants.DATA_TYPE.MULTI_TRACK:
				for (int x3 = 0; x3 < this.m_iXPixels; x3++)
				{
					streamWriter.Write(this.m_dXAxisData[x3].ToString() + strDelimiter);
					for (int y2 = 0; y2 < this.m_iTrackCount; y2++)
					{
						int iIdx2 = y2 * this.m_iXPixels + x3;
						streamWriter.Write(dYAxisData[iIdx2].ToString() + strDelimiter);
					}
					streamWriter.WriteLine();
				}
				break;
			case Constants.DATA_TYPE.KINETIC_SINGLE:
				for (int x4 = 0; x4 < this.m_iXPixels; x4++)
				{
					streamWriter.Write(this.m_dXAxisData[x4].ToString() + strDelimiter);
					for (int y3 = 0; y3 < this.m_iKineticCount; y3++)
					{
						int iIdx3 = y3 * this.m_iXPixels + x4;
						streamWriter.Write(dYAxisData[iIdx3].ToString() + strDelimiter);
					}
					streamWriter.WriteLine();
				}
				break;
			case Constants.DATA_TYPE.KINETIC_IMAGE:
				for (int x5 = 0; x5 < this.m_iXPixels; x5++)
				{
					streamWriter.Write(this.m_dXAxisData[x5].ToString() + strDelimiter);
					for (int k = 0; k < this.m_iKineticCount; k++)
					{
						for (int y4 = 0; y4 < this.m_iYPixels; y4++)
						{
							int iIdx4 = (k * this.m_iYPixels + y4) * this.m_iXPixels + x5;
							streamWriter.Write(dYAxisData[iIdx4].ToString() + strDelimiter);
						}
					}
					streamWriter.WriteLine();
				}
				break;
			case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
				for (int x6 = 0; x6 < this.m_iXPixels; x6++)
				{
					streamWriter.Write(this.m_dXAxisData[x6].ToString() + strDelimiter);
					for (int l = 0; l < this.m_iKineticCount; l++)
					{
						for (int y5 = 0; y5 < this.m_iTrackCount; y5++)
						{
							int iIdx5 = (l * this.m_iTrackCount + y5) * this.m_iXPixels + x6;
							streamWriter.Write(dYAxisData[iIdx5].ToString() + strDelimiter);
						}
					}
					streamWriter.WriteLine();
				}
				break;
			case Constants.DATA_TYPE.SPECTRUM_SCANNING:
			case Constants.DATA_TYPE.HRS_SCANNING:
				for (int x7 = 0; x7 < this.m_dYAxisData.Length; x7++)
				{
					streamWriter.WriteLine(this.m_dXAxisData[x7].ToString() + strDelimiter + dYAxisData[x7].ToString());
				}
				break;
			case Constants.DATA_TYPE.Z_SCANNING:
				for (int x8 = 0; x8 < this.m_iXPixels; x8++)
				{
					streamWriter.Write(this.m_dXAxisData[x8].ToString() + strDelimiter);
					for (int y6 = 0; y6 < this.m_iScanningCount; y6++)
					{
						int iIdx6 = y6 * this.m_iXPixels + x8;
						streamWriter.Write(dYAxisData[iIdx6].ToString() + strDelimiter);
					}
					streamWriter.WriteLine();
				}
				break;
			}
			streamWriter.Close();
			fileStream.Close();
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000859D0 File Offset: 0x00083BD0
		public void RemoveCosmicray(int iPeakCount)
		{
			for (int x = 0; x < this.m_dYAxisData.Length - 1; x++)
			{
				if (this.m_dYAxisData[x] < this.m_dYAxisData[x + 1])
				{
					int iStartIdx = x;
					int iEndIdx = x;
					int iMaxIdx = x;
					for (int i = iStartIdx; i < this.m_dYAxisData.Length - 1; i++)
					{
						if (this.m_dYAxisData[i] > this.m_dYAxisData[i + 1])
						{
							iMaxIdx = i;
							break;
						}
					}
					for (int j = iMaxIdx; j < this.m_dYAxisData.Length - 1; j++)
					{
						if (this.m_dYAxisData[j] < this.m_dYAxisData[j + 1])
						{
							iEndIdx = j;
							break;
						}
					}
					if (iEndIdx > iMaxIdx)
					{
						double dBase = (this.m_dYAxisData[iStartIdx] < this.m_dYAxisData[iEndIdx]) ? this.m_dYAxisData[iStartIdx] : this.m_dYAxisData[iEndIdx];
						double dHalfMax = (this.m_dYAxisData[iMaxIdx] - dBase) / 2.0;
						int iIdx = 0;
						int iIdx2 = 0;
						for (int k = iStartIdx; k < iMaxIdx; k++)
						{
							if ((dHalfMax - (this.m_dYAxisData[k] - dBase)) * (dHalfMax - (this.m_dYAxisData[k + 1] - dBase)) < 0.0)
							{
								if (this.m_dYAxisData[k] >= this.m_dYAxisData[iMaxIdx] || this.m_dYAxisData[k + 1] >= this.m_dYAxisData[iMaxIdx])
								{
									iIdx = k;
									break;
								}
								if (k < iMaxIdx)
								{
									iIdx = k;
									break;
								}
								if (k < iMaxIdx && k + 1 == iMaxIdx)
								{
									iIdx = k;
									break;
								}
							}
						}
						double num = this.m_dYAxisData[iMaxIdx];
						for (int l = iEndIdx; l > iMaxIdx; l--)
						{
							if ((dHalfMax - (this.m_dYAxisData[l] - dBase)) * (dHalfMax - (this.m_dYAxisData[l - 1] - dBase)) < 0.0)
							{
								if (this.m_dYAxisData[l] >= this.m_dYAxisData[iMaxIdx] || this.m_dYAxisData[l - 1] >= this.m_dYAxisData[iMaxIdx])
								{
									iIdx2 = l;
									break;
								}
								if (l > iMaxIdx)
								{
									iIdx2 = l;
									break;
								}
								if (l > iMaxIdx && l - 1 == iMaxIdx)
								{
									iIdx2 = l;
									break;
								}
							}
						}
						if (iIdx != 0 && iIdx2 != 0 && iIdx2 - iIdx <= iPeakCount)
						{
							double num2 = this.m_dYAxisData[iMaxIdx] / this.m_dYAxisData[iStartIdx];
							double dRightRatio = this.m_dYAxisData[iMaxIdx] / this.m_dYAxisData[iEndIdx];
							if (num2 >= 1.2 || dRightRatio >= 1.2)
							{
								for (int m = iIdx; m < iIdx2; m++)
								{
									this.m_dYAxisData[m] = dBase;
								}
							}
						}
						x = iEndIdx - 1;
					}
				}
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00085C68 File Offset: 0x00083E68
		public void MinToZero()
		{
			switch (this.m_dataType)
			{
			case Constants.DATA_TYPE.SINGLE:
			case Constants.DATA_TYPE.SPECTRUM_SCANNING:
			case Constants.DATA_TYPE.HRS_SCANNING:
			case Constants.DATA_TYPE.MULTI_POINTS_SCANNING:
			{
				double dMin = this.m_dYAxisData.Min();
				for (int x = 0; x < this.m_dYAxisData.Length; x++)
				{
					this.m_dYAxisData[x] -= dMin;
				}
				return;
			}
			case Constants.DATA_TYPE.IMAGE:
				for (int y = 0; y < this.m_iYPixels; y++)
				{
					double[] dYAxisData = new double[this.m_iXPixels];
					Array.Copy(this.m_dYAxisData, this.m_iXPixels * y, dYAxisData, 0, this.m_iXPixels);
					double dMin = dYAxisData.Min();
					for (int x2 = 0; x2 < this.m_iXPixels; x2++)
					{
						dYAxisData[x2] -= dMin;
					}
					Array.Copy(dYAxisData, 0, this.m_dYAxisData, y * this.m_iXPixels, this.m_iXPixels);
				}
				return;
			case Constants.DATA_TYPE.MULTI_TRACK:
				for (int y2 = 0; y2 < this.m_iTrackCount; y2++)
				{
					double[] dYAxisData2 = new double[this.m_iXPixels];
					Array.Copy(this.m_dYAxisData, this.m_iXPixels * y2, dYAxisData2, 0, this.m_iXPixels);
					double dMin = dYAxisData2.Min();
					for (int x3 = 0; x3 < this.m_iXPixels; x3++)
					{
						dYAxisData2[x3] -= dMin;
					}
					Array.Copy(dYAxisData2, 0, this.m_dYAxisData, y2 * this.m_iXPixels, this.m_iXPixels);
				}
				return;
			case Constants.DATA_TYPE.KINETIC_SINGLE:
				for (int y3 = 0; y3 < this.m_iKineticCount; y3++)
				{
					double[] dYAxisData3 = new double[this.m_iXPixels];
					Array.Copy(this.m_dYAxisData, this.m_iXPixels * y3, dYAxisData3, 0, this.m_iXPixels);
					double dMin = dYAxisData3.Min();
					for (int x4 = 0; x4 < this.m_iXPixels; x4++)
					{
						dYAxisData3[x4] -= dMin;
					}
					Array.Copy(dYAxisData3, 0, this.m_dYAxisData, y3 * this.m_iXPixels, this.m_iXPixels);
				}
				return;
			case Constants.DATA_TYPE.KINETIC_IMAGE:
				for (int i = 0; i < this.m_iKineticCount; i++)
				{
					for (int y4 = 0; y4 < this.m_iYPixels; y4++)
					{
						double[] dYAxisData4 = new double[this.m_iXPixels];
						Array.Copy(this.m_dYAxisData, (i * this.m_iYPixels + y4) * this.m_iXPixels, dYAxisData4, 0, this.m_iXPixels);
						double dMin = dYAxisData4.Min();
						for (int x5 = 0; x5 < this.m_iXPixels; x5++)
						{
							dYAxisData4[x5] -= dMin;
						}
						Array.Copy(dYAxisData4, 0, this.m_dYAxisData, (i * this.m_iYPixels + y4) * this.m_iXPixels, this.m_iXPixels);
					}
				}
				return;
			case Constants.DATA_TYPE.KINETIC_MULTI_TRACK:
				for (int j = 0; j < this.m_iKineticCount; j++)
				{
					for (int y5 = 0; y5 < this.m_iTrackCount; y5++)
					{
						double[] dYAxisData5 = new double[this.m_iXPixels];
						Array.Copy(this.m_dYAxisData, (j * this.m_iTrackCount + y5) * this.m_iXPixels, dYAxisData5, 0, this.m_iXPixels);
						double dMin = dYAxisData5.Min();
						for (int x6 = 0; x6 < this.m_iXPixels; x6++)
						{
							dYAxisData5[x6] -= dMin;
						}
						Array.Copy(dYAxisData5, 0, this.m_dYAxisData, (j * this.m_iTrackCount + y5) * this.m_iXPixels, this.m_iXPixels);
					}
				}
				return;
			case Constants.DATA_TYPE.Z_SCANNING:
				for (int y6 = 0; y6 < this.m_iScanningCount; y6++)
				{
					double[] dYAxisData6 = new double[this.m_iXPixels];
					Array.Copy(this.m_dYAxisData, this.m_iXPixels * y6, dYAxisData6, 0, this.m_iXPixels);
					double dMin = dYAxisData6.Min();
					for (int x7 = 0; x7 < this.m_iXPixels; x7++)
					{
						dYAxisData6[x7] -= dMin;
					}
					Array.Copy(dYAxisData6, 0, this.m_dYAxisData, y6 * this.m_iXPixels, this.m_iXPixels);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00086084 File Offset: 0x00084284
		public void FindPeak(double[] dXAxisData, double[] dYAxisData, int iMaxPeakCount, int iPeakInterval, ref List<double> listX, ref List<double> listY)
		{
			listX = new List<double>();
			listY = new List<double>();
			List<int> listIndex = new List<int>();
			List<double> listData = new List<double>();
			for (int i = 1; i < dYAxisData.Length - 1; i++)
			{
				if (dYAxisData[i - 1] < dYAxisData[i] && dYAxisData[i] > dYAxisData[i + 1])
				{
					listIndex.Add(i);
					listData.Add(dYAxisData[i]);
				}
			}
			for (int j = 0; j < listData.Count; j++)
			{
				for (int k = 0; k < listData.Count - 1; k++)
				{
					if (listData[k] < listData[k + 1])
					{
						double dTemp = listData[k];
						listData[k] = listData[k + 1];
						listData[k + 1] = dTemp;
						int iIndex = listIndex[k];
						listIndex[k] = listIndex[k + 1];
						listIndex[k + 1] = iIndex;
					}
				}
			}
			int iPeakCount = 0;
			int l = 0;
			while (l < listIndex.Count && iPeakCount != iMaxPeakCount)
			{
				double dY = 0.0;
				double dPx;
				if (listIndex[l] == 0 || listIndex[l] == dXAxisData.Length - 1 || listIndex[l] - 1 < 0 || listIndex[l] + 2 > dXAxisData.Length - 1 || dYAxisData[listIndex[l]] == dYAxisData[listIndex[l] + 1])
				{
					dPx = dXAxisData[listIndex[l]];
				}
				else
				{
					double dX = dXAxisData[listIndex[l] - 1];
					double dX2 = dXAxisData[listIndex[l]];
					double dX3 = dXAxisData[listIndex[l] + 1];
					double dY2 = dYAxisData[listIndex[l] - 1];
					dY = dYAxisData[listIndex[l]];
					double dY3 = dYAxisData[listIndex[l] + 1];
					if (dYAxisData[listIndex[l] - 1] > dYAxisData[listIndex[l] + 1])
					{
						double dMaxDist = dY - dY3;
						double dRatio = Math.Sqrt(Math.Pow(dX2 - dX, 2.0) + Math.Pow(dY - dY2, 2.0)) / dMaxDist;
						dPx = dX2 - (dX2 - dX) / 2.0 + dRatio * ((dX2 - dX) / 2.0);
					}
					else
					{
						double dMaxDist = dY - dY2;
						double dRatio = Math.Sqrt(Math.Pow(dX2 - dX3, 2.0) + Math.Pow(dY - dY3, 2.0)) / dMaxDist;
						dPx = dX2 + (dX3 - dX2) / 2.0 - dRatio * ((dX3 - dX2) / 2.0);
					}
				}
				bool bIsNear = false;
				for (int m = 0; m < listX.Count; m++)
				{
					if (Math.Abs(listX[m] - dPx) < (double)iPeakInterval)
					{
						bIsNear = true;
						break;
					}
				}
				if (!bIsNear)
				{
					dPx = Math.Round(dPx, 2);
					listX.Add(dPx);
					listY.Add(dY);
					iPeakCount++;
				}
				l++;
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000863E4 File Offset: 0x000845E4
		public object Clone()
		{
			return new SpectrumData
			{
				m_acqTime = this.m_acqTime,
				m_bIsCalibrated = this.m_bIsCalibrated,
				m_dataType = this.m_dataType,
				m_dBackground = this.m_dBackground,
				m_dCorrectedYAxisData = this.m_dCorrectedYAxisData,
				m_dMaxValue = this.m_dMaxValue,
				m_dMinValue = this.m_dMinValue,
				m_dXAxisData = this.m_dXAxisData,
				m_dYAxisData = this.m_dYAxisData,
				m_dRayleighWavelength = this.m_dRayleighWavelength,
				m_dKineticCycleTime = this.m_dKineticCycleTime,
				m_dScanningZStep = this.m_dScanningZStep,
				m_iKineticCount = this.m_iKineticCount,
				m_iPolynomialOrder = this.m_iPolynomialOrder,
				m_iTrackCount = this.m_iTrackCount,
				m_iTracks = this.m_iTracks,
				m_iXPixels = this.m_iXPixels,
				m_iYPixels = this.m_iYPixels,
				m_iScanningCount = this.m_iScanningCount,
				m_xAxisUnit = this.m_xAxisUnit,
				m_listRois = this.m_listRois,
				m_strName = this.m_strName,
				m_sysParam = (SysParam)this.m_sysParam.Clone()
			};
		}

		// Token: 0x04000591 RID: 1425
		public SpectrumData.ArithmeticParam m_arithmeticParam = new SpectrumData.ArithmeticParam();

		// Token: 0x04000592 RID: 1426
		public SpectrumData.AnalysisParam m_analysisParam = new SpectrumData.AnalysisParam();

		// Token: 0x04000593 RID: 1427
		public SysParam m_sysParam;

		// Token: 0x04000594 RID: 1428
		public Constants.DATA_TYPE m_dataType;

		// Token: 0x04000595 RID: 1429
		public List<SpectrumData.ROI> m_listRois = new List<SpectrumData.ROI>();

		// Token: 0x04000596 RID: 1430
		public DateTime m_acqTime;

		// Token: 0x04000597 RID: 1431
		public string m_strName;

		// Token: 0x04000598 RID: 1432
		public string m_strUserComment;

		// Token: 0x04000599 RID: 1433
		public double[] m_dXAxisData;

		// Token: 0x0400059A RID: 1434
		public double[] m_dYAxisData;

		// Token: 0x0400059B RID: 1435
		public double[] m_dCorrectedYAxisData;

		// Token: 0x0400059C RID: 1436
		public double[] m_dSmoothedYAxisData;

		// Token: 0x0400059D RID: 1437
		public double[] m_dBackground;

		// Token: 0x0400059E RID: 1438
		public double[] m_dFileBackground;

		// Token: 0x0400059F RID: 1439
		public double[] m_dCurrentBackground;

		// Token: 0x040005A0 RID: 1440
		public double m_dMaxValue;

		// Token: 0x040005A1 RID: 1441
		public double m_dMinValue;

		// Token: 0x040005A2 RID: 1442
		public double m_dRayleighWavelength;

		// Token: 0x040005A3 RID: 1443
		public double m_dKineticCycleTime;

		// Token: 0x040005A4 RID: 1444
		public double m_dScanningZStep;

		// Token: 0x040005A5 RID: 1445
		public int m_iPolynomialOrder;

		// Token: 0x040005A6 RID: 1446
		public int m_iTrackCount;

		// Token: 0x040005A7 RID: 1447
		public int m_iKineticCount;

		// Token: 0x040005A8 RID: 1448
		public int m_iXPixels;

		// Token: 0x040005A9 RID: 1449
		public int m_iYPixels;

		// Token: 0x040005AA RID: 1450
		public int m_iScanningCount;

		// Token: 0x040005AB RID: 1451
		public Constants.XAXIS_UNIT m_xAxisUnit;

		// Token: 0x040005AC RID: 1452
		public int[] m_iTracks;

		// Token: 0x040005AD RID: 1453
		public bool m_bIsCalibrated;

		// Token: 0x040005AE RID: 1454
		public bool m_bIsBackSub;

		// Token: 0x040005AF RID: 1455
		public Bitmap m_bmpOpticalImage;

		// Token: 0x02000079 RID: 121
		public class ROI
		{
			// Token: 0x040007F3 RID: 2035
			public string m_strRoiName;

			// Token: 0x040007F4 RID: 2036
			public int m_iRoiNumber;

			// Token: 0x040007F5 RID: 2037
			public int m_iStartIdx;

			// Token: 0x040007F6 RID: 2038
			public int m_iEndIdx;

			// Token: 0x040007F7 RID: 2039
			public int m_iMaxIdx;

			// Token: 0x040007F8 RID: 2040
			public double m_dMaxValue;

			// Token: 0x040007F9 RID: 2041
			public double m_dMinValue;

			// Token: 0x040007FA RID: 2042
			public double m_dFwhm;

			// Token: 0x040007FB RID: 2043
			public double m_dIntegral;

			// Token: 0x040007FC RID: 2044
			public double m_dWavelength;

			// Token: 0x040007FD RID: 2045
			public double m_dX1;

			// Token: 0x040007FE RID: 2046
			public double m_dX2;

			// Token: 0x040007FF RID: 2047
			public double[] m_dXAxisData;

			// Token: 0x04000800 RID: 2048
			public double[] m_dYAxisData;

			// Token: 0x04000801 RID: 2049
			public double[] m_dNormYAxisData;
		}

		// Token: 0x0200007A RID: 122
		public class Analysis
		{
			// Token: 0x06000637 RID: 1591 RVA: 0x00090124 File Offset: 0x0008E324
			public static double[] BackSubByPolyFit(int iPolynomialOrder, double[] dXAxisData, double[] dYAxisData, ref double[] dBackground)
			{
				double dPrevStdDev = 0.0;
				int iLength = dXAxisData.Length;
				int iIteration = 0;
				double[] dOrgRamanSignal = new double[iLength];
				Array.Copy(dYAxisData, dOrgRamanSignal, dYAxisData.Length);
				double[] dPolyFitSignal;
				for (;;)
				{
					dPolyFitSignal = new double[iLength];
					double[] dCoeff = Fit.Polynomial(dXAxisData, dYAxisData, iPolynomialOrder, DirectRegressionMethod.QR);
					for (int i = 0; i < iLength; i++)
					{
						double dY = 0.0;
						int iSqr = iPolynomialOrder;
						for (int j = 0; j <= iPolynomialOrder; j++)
						{
							dY += dCoeff[iPolynomialOrder - j] * Math.Pow(dXAxisData[i], (double)iSqr);
							iSqr--;
						}
						dPolyFitSignal[i] = dY;
					}
					double[] dResidualSignal = new double[dOrgRamanSignal.Length];
					for (int k = 0; k < iLength; k++)
					{
						dResidualSignal[k] = dYAxisData[k] - dPolyFitSignal[k];
					}
					double dSqSum = 0.0;
					double dAverage = 0.0;
					for (int l = 0; l < iLength; l++)
					{
						dAverage += dResidualSignal[l];
						dSqSum += Math.Pow(dResidualSignal[l], 2.0);
					}
					dAverage /= (double)iLength;
					double dStdDev = Math.Sqrt((dSqSum - Math.Pow(dAverage, 2.0)) / (double)iLength);
					if (iIteration == 0)
					{
						for (int m = 0; m < iLength; m++)
						{
							if (dOrgRamanSignal[m] > dPolyFitSignal[m])
							{
								dYAxisData[m] = dPolyFitSignal[m];
							}
						}
					}
					for (int n = 0; n < iLength; n++)
					{
						if (dYAxisData[n] >= dPolyFitSignal[n] + dStdDev)
						{
							dYAxisData[n] = dPolyFitSignal[n] - dStdDev;
						}
					}
					if (Math.Abs((dStdDev - dPrevStdDev) / dStdDev) < 0.05)
					{
						break;
					}
					dPrevStdDev = dStdDev;
					iIteration++;
				}
				double[] dPureRamanSpectra = new double[iLength];
				for (int i2 = 0; i2 < iLength; i2++)
				{
					dPureRamanSpectra[i2] = dOrgRamanSignal[i2] - dPolyFitSignal[i2];
				}
				if (dBackground != null)
				{
					dBackground = dPolyFitSignal;
				}
				Array.Copy(dOrgRamanSignal, dYAxisData, iLength);
				double dMin = double.MaxValue;
				for (int i3 = 0; i3 < iLength; i3++)
				{
					if (dMin > dPureRamanSpectra[i3])
					{
						dMin = dPureRamanSpectra[i3];
					}
				}
				if (dMin < 0.0)
				{
					for (int i4 = 0; i4 < iLength; i4++)
					{
						dPureRamanSpectra[i4] -= dMin;
					}
				}
				return dPureRamanSpectra;
			}

			// Token: 0x06000638 RID: 1592 RVA: 0x00090364 File Offset: 0x0008E564
			public static double[] BackSubByMDE(int iWindowSize, double[] dYAxisData, ref double[] dBackground)
			{
				double dPrevStdDev = 0.0;
				int iLength = dYAxisData.Length;
				int iIteration = 0;
				double[] dOrgRamanSignal = new double[iLength];
				double[] dSmoothSignal = new double[iLength];
				Array.Copy(dYAxisData, dOrgRamanSignal, dYAxisData.Length);
				for (;;)
				{
					for (int i = 0; i < dYAxisData.Length; i++)
					{
						dSmoothSignal[i] = dYAxisData[i];
					}
					for (int j = (iWindowSize - 1) / 2; j < dYAxisData.Length - (iWindowSize - 1) / 2; j++)
					{
						double dSum = 0.0;
						for (int k = j - (iWindowSize - 1) / 2; k <= j + (iWindowSize - 1) / 2; k++)
						{
							dSum += dYAxisData[k];
						}
						dSmoothSignal[j] = dSum / (double)iWindowSize;
					}
					for (int l = 0; l < dYAxisData.Length; l++)
					{
						if (dSmoothSignal[l] > dYAxisData[l])
						{
							dSmoothSignal[l] = dYAxisData[l];
						}
					}
					double[] dResidualSignal = new double[dOrgRamanSignal.Length];
					for (int m = 0; m < iLength; m++)
					{
						dResidualSignal[m] = dYAxisData[m] - dSmoothSignal[m];
					}
					double dSqSum = 0.0;
					double dAverage = 0.0;
					for (int n = 0; n < iLength; n++)
					{
						dAverage += dResidualSignal[n];
						dSqSum += Math.Pow(dResidualSignal[n], 2.0);
					}
					dAverage /= (double)iLength;
					double dStdDev = Math.Sqrt((dSqSum - Math.Pow(dAverage, 2.0)) / (double)iLength);
					if (iIteration == 0)
					{
						for (int i2 = 0; i2 < iLength; i2++)
						{
							if (dOrgRamanSignal[i2] > dSmoothSignal[i2])
							{
								dYAxisData[i2] = dSmoothSignal[i2];
							}
						}
					}
					for (int i3 = 0; i3 < iLength; i3++)
					{
						if (dYAxisData[i3] >= dSmoothSignal[i3] + dStdDev)
						{
							dYAxisData[i3] = dSmoothSignal[i3] + dStdDev;
						}
					}
					if (Math.Abs((dStdDev - dPrevStdDev) / dStdDev) < 0.001)
					{
						break;
					}
					dPrevStdDev = dStdDev;
					iIteration++;
				}
				double[] dBaseline = new double[dSmoothSignal.Length];
				for (int iCnt = 0; iCnt < 2; iCnt++)
				{
					int iPeakIdx = 0;
					int iEndIdx = 0;
					int i4 = 0;
					while (i4 < dSmoothSignal.Length - 1)
					{
						if (dSmoothSignal[i4] < dSmoothSignal[i4 + 1])
						{
							int iStartIdx = i4;
							for (int j2 = i4; j2 < dSmoothSignal.Length - 1; j2++)
							{
								if (dSmoothSignal[j2] > dSmoothSignal[j2 + 1])
								{
									iPeakIdx = j2;
									break;
								}
								i4++;
							}
							for (int j3 = iPeakIdx; j3 < dSmoothSignal.Length - 1; j3++)
							{
								if (dSmoothSignal[j3] < dSmoothSignal[j3 + 1])
								{
									iEndIdx = j3;
									break;
								}
								i4++;
							}
							if (iEndIdx - iStartIdx < 100)
							{
								dBaseline[iStartIdx] = dSmoothSignal[iStartIdx];
								dBaseline[iEndIdx] = dSmoothSignal[iEndIdx];
								for (int j4 = iStartIdx; j4 <= iEndIdx; j4++)
								{
									dBaseline[j4] = (dSmoothSignal[iEndIdx] - dSmoothSignal[iStartIdx]) / (double)(iEndIdx - iStartIdx) * (double)(j4 - iStartIdx) + dSmoothSignal[iStartIdx];
									dBaseline[j4] = (dSmoothSignal[j4] + dBaseline[j4]) / 2.0;
								}
							}
							else
							{
								for (int j5 = iStartIdx; j5 <= iEndIdx; j5++)
								{
									dBaseline[j5] = dSmoothSignal[j5];
								}
							}
						}
						else
						{
							dBaseline[i4] = dSmoothSignal[i4];
							i4++;
						}
					}
					for (int i5 = iEndIdx; i5 < dSmoothSignal.Length; i5++)
					{
						dBaseline[i5] = dSmoothSignal[i5];
					}
					for (int i6 = 0; i6 < dSmoothSignal.Length; i6++)
					{
						if (dSmoothSignal[i6] < dBaseline[i6])
						{
							dBaseline[i6] = dSmoothSignal[i6];
						}
					}
					for (int i7 = 0; i7 < dSmoothSignal.Length; i7++)
					{
						dSmoothSignal[i7] = dBaseline[i7];
					}
				}
				double[] dPureRamanSpectra = new double[iLength];
				for (int i8 = 0; i8 < iLength; i8++)
				{
					dPureRamanSpectra[i8] = dOrgRamanSignal[i8] - dBaseline[i8];
				}
				if (dBackground != null)
				{
					dBackground = dBaseline;
				}
				Array.Copy(dOrgRamanSignal, dYAxisData, iLength);
				double dMin = double.MaxValue;
				for (int i9 = 0; i9 < iLength; i9++)
				{
					if (dMin > dPureRamanSpectra[i9])
					{
						dMin = dPureRamanSpectra[i9];
					}
				}
				if (dMin < 0.0)
				{
					for (int i10 = 0; i10 < iLength; i10++)
					{
						dPureRamanSpectra[i10] -= dMin;
					}
				}
				return dPureRamanSpectra;
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x00090778 File Offset: 0x0008E978
			public static double[] BackSubByManual(double[] dXAxisData, double[] dYAxisData, int iPolynomialOrder, List<int> listPeakPos, ref double[] dBackground)
			{
				double[] dCorrectedData = new double[dYAxisData.Length];
				double[] dXValues = new double[listPeakPos[0]];
				double[] dYValues = new double[listPeakPos[0]];
				Array.Copy(dXAxisData, 0, dXValues, 0, listPeakPos[0]);
				Array.Copy(dYAxisData, 0, dYValues, 0, listPeakPos[0]);
				double[] dCoeff = Fit.Polynomial(dXValues, dYValues, iPolynomialOrder, DirectRegressionMethod.QR);
				for (int y = 0; y < listPeakPos[0]; y++)
				{
					double dY = 0.0;
					int iSqr = iPolynomialOrder;
					for (int i = 0; i <= iPolynomialOrder; i++)
					{
						dY += dCoeff[iPolynomialOrder - i] * Math.Pow(dXAxisData[y], (double)iSqr);
						iSqr--;
					}
					dBackground[y] = dY;
				}
				for (int j = 0; j < listPeakPos.Count - 1; j++)
				{
					dXValues = new double[listPeakPos[j + 1] - listPeakPos[j]];
					dYValues = new double[listPeakPos[j + 1] - listPeakPos[j]];
					Array.Copy(dXAxisData, listPeakPos[j], dXValues, 0, listPeakPos[j + 1] - listPeakPos[j]);
					Array.Copy(dYAxisData, listPeakPos[j], dYValues, 0, listPeakPos[j + 1] - listPeakPos[j]);
					dCoeff = Fit.Polynomial(dXValues, dYValues, iPolynomialOrder, DirectRegressionMethod.QR);
					for (int y2 = listPeakPos[j]; y2 <= listPeakPos[j + 1]; y2++)
					{
						double dY2 = 0.0;
						int iSqr2 = iPolynomialOrder;
						for (int k = 0; k <= iPolynomialOrder; k++)
						{
							dY2 += dCoeff[iPolynomialOrder - k] * Math.Pow(dXAxisData[y2], (double)iSqr2);
							iSqr2--;
						}
						dBackground[y2] = dY2;
					}
				}
				dXValues = new double[dYAxisData.Length - listPeakPos[listPeakPos.Count - 1]];
				dYValues = new double[dYAxisData.Length - listPeakPos[listPeakPos.Count - 1]];
				Array.Copy(dXAxisData, listPeakPos[listPeakPos.Count - 1], dXValues, 0, dYAxisData.Length - listPeakPos[listPeakPos.Count - 1]);
				Array.Copy(dYAxisData, listPeakPos[listPeakPos.Count - 1], dYValues, 0, dYAxisData.Length - listPeakPos[listPeakPos.Count - 1]);
				dCoeff = Fit.Polynomial(dXValues, dYValues, iPolynomialOrder, DirectRegressionMethod.QR);
				for (int y3 = listPeakPos[listPeakPos.Count - 1]; y3 < dYAxisData.Length; y3++)
				{
					double dY3 = 0.0;
					int iSqr3 = iPolynomialOrder;
					for (int l = 0; l <= iPolynomialOrder; l++)
					{
						dY3 += dCoeff[iPolynomialOrder - l] * Math.Pow(dXAxisData[y3], (double)iSqr3);
						iSqr3--;
					}
					dBackground[y3] = dY3;
				}
				for (int m = 0; m < dYAxisData.Length; m++)
				{
					dCorrectedData[m] = dYAxisData[m] - dBackground[m];
				}
				double dMin = double.MaxValue;
				for (int n = 0; n < dCorrectedData.Length; n++)
				{
					if (dMin > dCorrectedData[n])
					{
						dMin = dCorrectedData[n];
					}
				}
				if (dMin < 0.0)
				{
					for (int i2 = 0; i2 < dCorrectedData.Length; i2++)
					{
						dCorrectedData[i2] -= dMin;
					}
				}
				return dCorrectedData;
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x00090A98 File Offset: 0x0008EC98
			public static double[] BackSubByManual(double[] dOrgXData, double[] dOrgYData, int iPolynomialOrder, double[] dXAxisData, double[] dYAxisData, ref double[] dBackground)
			{
				double[] dPolyFitData = new double[dOrgYData.Length];
				double[] dCorrectedData = new double[dOrgYData.Length];
				double[] dCoeff = Fit.Polynomial(dXAxisData, dYAxisData, iPolynomialOrder, DirectRegressionMethod.QR);
				for (int i = 0; i < dOrgYData.Length; i++)
				{
					double dY = 0.0;
					int iSqr = iPolynomialOrder;
					for (int j = 0; j <= iPolynomialOrder; j++)
					{
						dY += dCoeff[iPolynomialOrder - j] * Math.Pow(dOrgXData[i], (double)iSqr);
						iSqr--;
					}
					dPolyFitData[i] = dY;
				}
				dBackground = dPolyFitData;
				for (int k = 0; k < dOrgYData.Length; k++)
				{
					dCorrectedData[k] = dOrgYData[k] - dPolyFitData[k];
				}
				double dMin = double.MaxValue;
				for (int l = 0; l < dCorrectedData.Length; l++)
				{
					if (dMin > dCorrectedData[l])
					{
						dMin = dCorrectedData[l];
					}
				}
				if (dMin < 0.0)
				{
					for (int m = 0; m < dCorrectedData.Length; m++)
					{
						dCorrectedData[m] -= dMin;
					}
				}
				return dCorrectedData;
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x00090B8C File Offset: 0x0008ED8C
			public static double[] BackSubByData(double[] dYAxisData, double[] dBackground)
			{
				double[] dCorrectedData = new double[dYAxisData.Length];
				for (int i = 0; i < dYAxisData.Length; i++)
				{
					dCorrectedData[i] = dYAxisData[i] - dBackground[i];
				}
				double dMin = dCorrectedData.Min();
				if (dMin < 0.0)
				{
					for (int j = 0; j < dYAxisData.Length; j++)
					{
						dCorrectedData[j] += Math.Abs(dMin);
					}
				}
				return dCorrectedData;
			}

			// Token: 0x0600063C RID: 1596 RVA: 0x00090BF0 File Offset: 0x0008EDF0
			public static double[] SmoothBySavitzkiGoray(int iPolynomialOrder, int iWindowSize, double[] dYAxisData)
			{
				double[] dSmoothSignal = new double[dYAxisData.Length];
				double[] dSubXData = new double[iWindowSize];
				double[] dSubYData = new double[iWindowSize];
				double[] dPolyFitData = new double[iWindowSize];
				for (int i = 0; i < dYAxisData.Length; i++)
				{
					dSmoothSignal[i] = dYAxisData[i];
				}
				for (int j = (iWindowSize - 1) / 2; j < dYAxisData.Length - (iWindowSize - 1) / 2; j++)
				{
					int iIdx = 0;
					for (int k = j - (iWindowSize - 1) / 2; k <= j + (iWindowSize - 1) / 2; k++)
					{
						dSubYData[iIdx] = dYAxisData[k];
						dSubXData[iIdx] = (double)k;
						iIdx++;
					}
					double[] dCoeff = Fit.Polynomial(dSubXData, dSubYData, iPolynomialOrder, DirectRegressionMethod.QR);
					for (int l = 0; l < iWindowSize; l++)
					{
						double dY = 0.0;
						int iSqr = iPolynomialOrder;
						for (int m = 0; m <= iPolynomialOrder; m++)
						{
							dY += dCoeff[iPolynomialOrder - m] * Math.Pow(dSubXData[l], (double)iSqr);
							iSqr--;
						}
						dPolyFitData[l] = dY;
					}
					dSmoothSignal[j] = dPolyFitData[(iWindowSize - 1) / 2];
				}
				return dSmoothSignal;
			}

			// Token: 0x0600063D RID: 1597 RVA: 0x00090CF8 File Offset: 0x0008EEF8
			public static double[] SmoothByMovingAverage(int iWindowSize, double[] dYAxisData)
			{
				double[] dSmoothSignal = new double[dYAxisData.Length];
				for (int i = 0; i < dYAxisData.Length; i++)
				{
					dSmoothSignal[i] = dYAxisData[i];
				}
				for (int j = (iWindowSize - 1) / 2; j < dYAxisData.Length - (iWindowSize - 1) / 2; j++)
				{
					double dSum = 0.0;
					for (int k = j - (iWindowSize - 1) / 2; k <= j + (iWindowSize - 1) / 2; k++)
					{
						dSum += dYAxisData[k];
					}
					dSmoothSignal[j] = dSum / (double)iWindowSize;
				}
				return dSmoothSignal;
			}

			// Token: 0x0600063E RID: 1598 RVA: 0x00090D70 File Offset: 0x0008EF70
			public static double[] SmoothByMedian(int iWindowSize, double[] dYAxisData)
			{
				double[] dSmoothSignal = new double[dYAxisData.Length];
				double[] dSortedData = new double[iWindowSize];
				for (int i = 0; i < dYAxisData.Length; i++)
				{
					dSmoothSignal[i] = dYAxisData[i];
				}
				for (int j = (iWindowSize - 1) / 2; j < dYAxisData.Length - (iWindowSize - 1) / 2; j++)
				{
					int iIdx = 0;
					for (int k = j - (iWindowSize - 1) / 2; k <= j + (iWindowSize - 1) / 2; k++)
					{
						dSortedData[iIdx] = dYAxisData[k];
						iIdx++;
					}
					Array.Sort<double>(dSortedData);
					dSmoothSignal[j] = dSortedData[(iWindowSize - 1) / 2];
				}
				return dSmoothSignal;
			}

			// Token: 0x0600063F RID: 1599 RVA: 0x00090DF8 File Offset: 0x0008EFF8
			public static double[] Calibration(int iPolynomialOrder, double[] dXAxisData, double[] dPixels, double[] dWavelength)
			{
				double[] dCoeff = Fit.Polynomial(dPixels, dWavelength, iPolynomialOrder, DirectRegressionMethod.QR);
				double[] dCalibratedXAxisData = new double[dXAxisData.Length];
				for (int i = 0; i < dXAxisData.Length; i++)
				{
					double dY = 0.0;
					int iSqr = iPolynomialOrder;
					for (int j = 0; j <= iPolynomialOrder; j++)
					{
						dY += dCoeff[iPolynomialOrder - j] * Math.Pow(dXAxisData[i], (double)iSqr);
						iSqr--;
					}
					dCalibratedXAxisData[i] = Math.Round(dY, 2);
				}
				return dCalibratedXAxisData;
			}

			// Token: 0x06000640 RID: 1600 RVA: 0x00090E6C File Offset: 0x0008F06C
			public static void CalculateROI(ref SpectrumData.ROI roi, double dPeakThreshold = -1.7976931348623157E+308, bool bEnablePolyFit = false)
			{
				double dMin = double.MaxValue;
				double dMax = double.MinValue;
				for (int i = 0; i < roi.m_dYAxisData.Length; i++)
				{
					if (dMin > roi.m_dYAxisData[i])
					{
						dMin = roi.m_dYAxisData[i];
					}
					if (dMax < roi.m_dYAxisData[i])
					{
						dMax = roi.m_dYAxisData[i];
						roi.m_iMaxIdx = i;
					}
				}
				roi.m_dMaxValue = dMax;
				roi.m_dMinValue = dMin;
				roi.m_dWavelength = roi.m_dXAxisData[roi.m_iMaxIdx];
				roi.m_dIntegral = 0.0;
				double[] _dTemp = new double[roi.m_dYAxisData.Length];
				for (int j = 0; j < roi.m_dYAxisData.Length; j++)
				{
					_dTemp[j] = (roi.m_dYAxisData[roi.m_dYAxisData.Length - 1] - roi.m_dYAxisData[0]) / (double)(roi.m_dYAxisData.Length - 1) * (double)j + roi.m_dYAxisData[0];
					roi.m_dIntegral += roi.m_dYAxisData[j] - _dTemp[j];
				}
				for (int k = 0; k < roi.m_dYAxisData.Length; k++)
				{
					roi.m_dNormYAxisData[k] = roi.m_dYAxisData[k] - dMin;
				}
				if (roi.m_dIntegral < 0.0)
				{
					roi.m_dIntegral = 0.0;
				}
				int iIdx = 0;
				int iIdx2 = roi.m_dYAxisData.Length - 1;
				double dHalfMax = (roi.m_dMaxValue - dMin) / 2.0;
				for (int l = 0; l < roi.m_iMaxIdx; l++)
				{
					if ((dHalfMax - roi.m_dNormYAxisData[l]) * (dHalfMax - roi.m_dNormYAxisData[l + 1]) < 0.0)
					{
						if (roi.m_dNormYAxisData[l] > roi.m_dNormYAxisData[roi.m_iMaxIdx] || roi.m_dNormYAxisData[l + 1] > roi.m_dNormYAxisData[roi.m_iMaxIdx])
						{
							break;
						}
						if (l < roi.m_iMaxIdx)
						{
							roi.m_dX1 = roi.m_dXAxisData[l];
							iIdx = l;
							break;
						}
						if (l < roi.m_iMaxIdx && l + 1 == roi.m_iMaxIdx)
						{
							roi.m_dX1 = roi.m_dXAxisData[l];
							iIdx = l;
							break;
						}
					}
				}
				for (int m = roi.m_dYAxisData.Length - 1; m > roi.m_iMaxIdx; m--)
				{
					if ((dHalfMax - roi.m_dNormYAxisData[m]) * (dHalfMax - roi.m_dNormYAxisData[m - 1]) < 0.0)
					{
						if (roi.m_dNormYAxisData[m] > roi.m_dNormYAxisData[roi.m_iMaxIdx] || roi.m_dNormYAxisData[m - 1] > roi.m_dNormYAxisData[roi.m_iMaxIdx])
						{
							break;
						}
						if (m > roi.m_iMaxIdx)
						{
							roi.m_dX2 = roi.m_dXAxisData[m];
							iIdx2 = m;
							break;
						}
						if (m > roi.m_iMaxIdx && m - 1 == roi.m_iMaxIdx)
						{
							roi.m_dX2 = roi.m_dXAxisData[m];
							iIdx2 = m;
							break;
						}
					}
				}
				if (roi.m_dX1 == 0.0 || roi.m_dX2 == 0.0 || iIdx == 0 || iIdx2 == roi.m_dYAxisData.Length - 1)
				{
					roi.m_dX1 = roi.m_dXAxisData[0];
					roi.m_dX2 = roi.m_dXAxisData[roi.m_dXAxisData.Length - 1];
					int num = roi.m_dXAxisData.Length;
				}
				else
				{
					double dRatio = Math.Abs(roi.m_dNormYAxisData[iIdx + 1] - roi.m_dNormYAxisData[iIdx]) / Math.Abs(roi.m_dXAxisData[iIdx + 1] - roi.m_dXAxisData[iIdx]);
					double dX = (Math.Abs(roi.m_dXAxisData[iIdx + 1] - roi.m_dXAxisData[iIdx]) + dHalfMax / dRatio * roi.m_dXAxisData[iIdx]) * (dRatio / dHalfMax);
					roi.m_dX1 = dX;
					dRatio = Math.Abs(roi.m_dNormYAxisData[iIdx2 - 1] - roi.m_dNormYAxisData[iIdx2]) / Math.Abs(roi.m_dXAxisData[iIdx2] - roi.m_dXAxisData[iIdx2 - 1]);
					dX = (Math.Abs(roi.m_dXAxisData[iIdx2] - roi.m_dXAxisData[iIdx2 - 1]) + dHalfMax / dRatio * roi.m_dXAxisData[iIdx2 - 1]) * (dRatio / dHalfMax);
					roi.m_dX2 = dX;
				}
				roi.m_dFwhm = roi.m_dX2 - roi.m_dX1;
				roi.m_dFwhm = Math.Round(roi.m_dFwhm, 2);
				SpectrumData.Analysis.CalculateRealPeakPos(roi.m_dXAxisData, roi.m_dYAxisData, out roi.m_dWavelength);
				if (dMax < dPeakThreshold)
				{
					roi.m_dMaxValue = roi.m_dMinValue;
					roi.m_dIntegral = 0.0;
					roi.m_dFwhm = roi.m_dXAxisData[roi.m_dXAxisData.Length - 1] - roi.m_dXAxisData[0];
					roi.m_iMaxIdx = 0;
					roi.m_dWavelength = roi.m_dXAxisData[0];
				}
			}

			// Token: 0x06000641 RID: 1601 RVA: 0x000913B4 File Offset: 0x0008F5B4
			public static void CalculateRealPeakPos(double[] dXAxisData, double[] dYAxisData, out double dXValue)
			{
				double dMax = double.MinValue;
				int iMaxIdx = 0;
				for (int i = 0; i < dYAxisData.Length; i++)
				{
					if (dMax < dYAxisData[i])
					{
						dMax = dYAxisData[i];
						iMaxIdx = i;
					}
				}
				double dPx;
				if (iMaxIdx == 0 || iMaxIdx == dXAxisData.Length - 1 || iMaxIdx - 1 < 0 || iMaxIdx + 2 > dXAxisData.Length - 1 || dYAxisData[iMaxIdx] == dYAxisData[iMaxIdx + 1])
				{
					dPx = dXAxisData[iMaxIdx];
				}
				else
				{
					double dX = dXAxisData[iMaxIdx - 1];
					double dX2 = dXAxisData[iMaxIdx];
					double dX3 = dXAxisData[iMaxIdx + 1];
					double dY = dYAxisData[iMaxIdx - 1];
					double dY2 = dYAxisData[iMaxIdx];
					double dY3 = dYAxisData[iMaxIdx + 1];
					if (dYAxisData[iMaxIdx - 1] > dYAxisData[iMaxIdx + 1])
					{
						double dMaxDist = dY2 - dY3;
						double dRatio = Math.Sqrt(Math.Pow(dX2 - dX, 2.0) + Math.Pow(dY2 - dY, 2.0)) / dMaxDist;
						dPx = dX2 - (dX2 - dX) / 2.0 + dRatio * ((dX2 - dX) / 2.0);
					}
					else
					{
						double dMaxDist = dY2 - dY;
						double dRatio = Math.Sqrt(Math.Pow(dX2 - dX3, 2.0) + Math.Pow(dY2 - dY3, 2.0)) / dMaxDist;
						dPx = dX2 + (dX3 - dX2) / 2.0 - dRatio * ((dX3 - dX2) / 2.0);
					}
				}
				dPx = Math.Round(dPx, 2);
				dXValue = dPx;
			}
		}

		// Token: 0x0200007B RID: 123
		public class ArithmeticParam
		{
			// Token: 0x04000802 RID: 2050
			public int m_iROICount;

			// Token: 0x04000803 RID: 2051
			public int m_iROI1;

			// Token: 0x04000804 RID: 2052
			public int m_iROI2;

			// Token: 0x04000805 RID: 2053
			public bool m_bIsDisplay;

			// Token: 0x04000806 RID: 2054
			public Constants.OPERATOR m_operator;
		}

		// Token: 0x0200007C RID: 124
		public class AnalysisParam
		{
			// Token: 0x04000807 RID: 2055
			public int m_iMaxPeakCount = 5;

			// Token: 0x04000808 RID: 2056
			public int m_iPeakInterval = 1;

			// Token: 0x04000809 RID: 2057
			public int m_iBackSubPolyOrder = 1;

			// Token: 0x0400080A RID: 2058
			public int m_iBackSubPeakCount = 3;

			// Token: 0x0400080B RID: 2059
			public int m_iBackSubWindowSize = 3;

			// Token: 0x0400080C RID: 2060
			public int m_iSmoothPolyOrder = 1;

			// Token: 0x0400080D RID: 2061
			public int m_iSmoothWindowSize = 3;

			// Token: 0x0400080E RID: 2062
			public List<int> m_listPeakPos;

			// Token: 0x0400080F RID: 2063
			public string m_strBackgroundFilePath;

			// Token: 0x04000810 RID: 2064
			public string m_strBackgroundFileName;

			// Token: 0x04000811 RID: 2065
			public bool m_bEnableFindPeak;

			// Token: 0x04000812 RID: 2066
			public bool m_bEnableBackSub;

			// Token: 0x04000813 RID: 2067
			public bool m_bEnableSmooth;

			// Token: 0x04000814 RID: 2068
			public bool m_bBackSubSetAll;

			// Token: 0x04000815 RID: 2069
			public bool m_bSmoothSetAll;

			// Token: 0x04000816 RID: 2070
			public Constants.BACKSUB_METHOD m_backSubMethod;

			// Token: 0x04000817 RID: 2071
			public Constants.SMOOTH_METHOD m_smoothMethod;
		}
	}
}
