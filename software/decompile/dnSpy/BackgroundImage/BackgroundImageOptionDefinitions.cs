using System;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000747 RID: 1863
	internal static class BackgroundImageOptionDefinitions
	{
		// Token: 0x02000C52 RID: 3154
		[ExportBackgroundImageOptionDefinition(double.PositiveInfinity)]
		private sealed class Default : IBackgroundImageOptionDefinition
		{
			// Token: 0x1700131F RID: 4895
			// (get) Token: 0x06004C22 RID: 19490 RVA: 0x0011365C File Offset: 0x0011185C
			public string Id
			{
				get
				{
					return "Default";
				}
			}

			// Token: 0x17001320 RID: 4896
			// (get) Token: 0x06004C23 RID: 19491 RVA: 0x00113663 File Offset: 0x00111863
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_Default;
				}
			}

			// Token: 0x17001321 RID: 4897
			// (get) Token: 0x06004C24 RID: 19492 RVA: 0x0011366A File Offset: 0x0011186A
			public double UIOrder
			{
				get
				{
					return double.PositiveInfinity;
				}
			}

			// Token: 0x17001322 RID: 4898
			// (get) Token: 0x06004C25 RID: 19493 RVA: 0x00113675 File Offset: 0x00111875
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C26 RID: 19494 RVA: 0x00113678 File Offset: 0x00111878
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C27 RID: 19495 RVA: 0x0011367B File Offset: 0x0011187B
			public bool IsSupported(ITextView textView)
			{
				return true;
			}

			// Token: 0x06004C28 RID: 19496 RVA: 0x0011367E File Offset: 0x0011187E
			public bool IsSupported(HexView hexView)
			{
				return true;
			}
		}

		// Token: 0x02000C53 RID: 3155
		[ExportBackgroundImageOptionDefinition(1001000.0)]
		private sealed class DocumentViewer : IBackgroundImageOptionDefinition
		{
			// Token: 0x17001323 RID: 4899
			// (get) Token: 0x06004C2A RID: 19498 RVA: 0x00113689 File Offset: 0x00111889
			public string Id
			{
				get
				{
					return "DocumentViewer";
				}
			}

			// Token: 0x17001324 RID: 4900
			// (get) Token: 0x06004C2B RID: 19499 RVA: 0x00113690 File Offset: 0x00111890
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_DocumentViewer;
				}
			}

			// Token: 0x17001325 RID: 4901
			// (get) Token: 0x06004C2C RID: 19500 RVA: 0x00113697 File Offset: 0x00111897
			public double UIOrder
			{
				get
				{
					return -1000.0;
				}
			}

			// Token: 0x17001326 RID: 4902
			// (get) Token: 0x06004C2D RID: 19501 RVA: 0x001136A2 File Offset: 0x001118A2
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C2E RID: 19502 RVA: 0x001136A5 File Offset: 0x001118A5
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C2F RID: 19503 RVA: 0x001136A8 File Offset: 0x001118A8
			public bool IsSupported(ITextView textView)
			{
				return textView.Roles.Contains("dnSpy-DocumentViewer");
			}

			// Token: 0x06004C30 RID: 19504 RVA: 0x001136BA File Offset: 0x001118BA
			public bool IsSupported(HexView hexView)
			{
				return false;
			}
		}

		// Token: 0x02000C54 RID: 3156
		[ExportBackgroundImageOptionDefinition(1002000.0)]
		private sealed class Repl : IBackgroundImageOptionDefinition
		{
			// Token: 0x17001327 RID: 4903
			// (get) Token: 0x06004C32 RID: 19506 RVA: 0x001136C5 File Offset: 0x001118C5
			public string Id
			{
				get
				{
					return "REPL";
				}
			}

			// Token: 0x17001328 RID: 4904
			// (get) Token: 0x06004C33 RID: 19507 RVA: 0x001136CC File Offset: 0x001118CC
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_REPL;
				}
			}

			// Token: 0x17001329 RID: 4905
			// (get) Token: 0x06004C34 RID: 19508 RVA: 0x001136D3 File Offset: 0x001118D3
			public double UIOrder
			{
				get
				{
					return 1000.0;
				}
			}

			// Token: 0x1700132A RID: 4906
			// (get) Token: 0x06004C35 RID: 19509 RVA: 0x001136DE File Offset: 0x001118DE
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C36 RID: 19510 RVA: 0x001136E1 File Offset: 0x001118E1
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C37 RID: 19511 RVA: 0x001136E4 File Offset: 0x001118E4
			public bool IsSupported(ITextView textView)
			{
				return textView.Roles.Contains("dnSpy-ReplEditor");
			}

			// Token: 0x06004C38 RID: 19512 RVA: 0x001136F6 File Offset: 0x001118F6
			public bool IsSupported(HexView hexView)
			{
				return false;
			}
		}

		// Token: 0x02000C55 RID: 3157
		[ExportBackgroundImageOptionDefinition(1003000.0)]
		private sealed class CodeEditor : IBackgroundImageOptionDefinition
		{
			// Token: 0x1700132B RID: 4907
			// (get) Token: 0x06004C3A RID: 19514 RVA: 0x00113701 File Offset: 0x00111901
			public string Id
			{
				get
				{
					return "CodeEditor";
				}
			}

			// Token: 0x1700132C RID: 4908
			// (get) Token: 0x06004C3B RID: 19515 RVA: 0x00113708 File Offset: 0x00111908
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_CodeEditor;
				}
			}

			// Token: 0x1700132D RID: 4909
			// (get) Token: 0x06004C3C RID: 19516 RVA: 0x0011370F File Offset: 0x0011190F
			public double UIOrder
			{
				get
				{
					return 2000.0;
				}
			}

			// Token: 0x1700132E RID: 4910
			// (get) Token: 0x06004C3D RID: 19517 RVA: 0x0011371A File Offset: 0x0011191A
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C3E RID: 19518 RVA: 0x0011371D File Offset: 0x0011191D
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C3F RID: 19519 RVA: 0x00113720 File Offset: 0x00111920
			public bool IsSupported(ITextView textView)
			{
				return textView.Roles.Contains("dnSpy-CodeEditor");
			}

			// Token: 0x06004C40 RID: 19520 RVA: 0x00113732 File Offset: 0x00111932
			public bool IsSupported(HexView hexView)
			{
				return false;
			}
		}

		// Token: 0x02000C56 RID: 3158
		[ExportBackgroundImageOptionDefinition(1004000.0)]
		private sealed class Logger : IBackgroundImageOptionDefinition
		{
			// Token: 0x1700132F RID: 4911
			// (get) Token: 0x06004C42 RID: 19522 RVA: 0x0011373D File Offset: 0x0011193D
			public string Id
			{
				get
				{
					return "Logger";
				}
			}

			// Token: 0x17001330 RID: 4912
			// (get) Token: 0x06004C43 RID: 19523 RVA: 0x00113744 File Offset: 0x00111944
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_Logger;
				}
			}

			// Token: 0x17001331 RID: 4913
			// (get) Token: 0x06004C44 RID: 19524 RVA: 0x0011374B File Offset: 0x0011194B
			public double UIOrder
			{
				get
				{
					return 3000.0;
				}
			}

			// Token: 0x17001332 RID: 4914
			// (get) Token: 0x06004C45 RID: 19525 RVA: 0x00113756 File Offset: 0x00111956
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C46 RID: 19526 RVA: 0x00113759 File Offset: 0x00111959
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C47 RID: 19527 RVA: 0x0011375C File Offset: 0x0011195C
			public bool IsSupported(ITextView textView)
			{
				return textView.Roles.Contains("dnSpy-LogEditor");
			}

			// Token: 0x06004C48 RID: 19528 RVA: 0x0011376E File Offset: 0x0011196E
			public bool IsSupported(HexView hexView)
			{
				return false;
			}
		}

		// Token: 0x02000C57 RID: 3159
		[ExportBackgroundImageOptionDefinition(101000000.0)]
		private sealed class HexEditor : IBackgroundImageOptionDefinition
		{
			// Token: 0x17001333 RID: 4915
			// (get) Token: 0x06004C4A RID: 19530 RVA: 0x00113779 File Offset: 0x00111979
			public string Id
			{
				get
				{
					return "Hex Editor";
				}
			}

			// Token: 0x17001334 RID: 4916
			// (get) Token: 0x06004C4B RID: 19531 RVA: 0x00113780 File Offset: 0x00111980
			public string DisplayName
			{
				get
				{
					return dnSpy_Resources.BgImgDisplayName_HexEditor;
				}
			}

			// Token: 0x17001335 RID: 4917
			// (get) Token: 0x06004C4C RID: 19532 RVA: 0x00113787 File Offset: 0x00111987
			public double UIOrder
			{
				get
				{
					return 4000.0;
				}
			}

			// Token: 0x17001336 RID: 4918
			// (get) Token: 0x06004C4D RID: 19533 RVA: 0x00113792 File Offset: 0x00111992
			public bool UserVisible
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06004C4E RID: 19534 RVA: 0x00113795 File Offset: 0x00111995
			public DefaultImageSettings GetDefaultImageSettings()
			{
				return null;
			}

			// Token: 0x06004C4F RID: 19535 RVA: 0x00113798 File Offset: 0x00111998
			public bool IsSupported(ITextView textView)
			{
				return false;
			}

			// Token: 0x06004C50 RID: 19536 RVA: 0x0011379B File Offset: 0x0011199B
			public bool IsSupported(HexView hexView)
			{
				return true;
			}
		}
	}
}
