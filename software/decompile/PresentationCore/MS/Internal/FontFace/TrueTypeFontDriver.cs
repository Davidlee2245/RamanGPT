using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;

namespace MS.Internal.FontFace
{
	// Token: 0x020002BE RID: 702
	internal class TrueTypeFontDriver
	{
		// Token: 0x06001E29 RID: 7721 RVA: 0x000E3738 File Offset: 0x000E1D38
		private unsafe static ushort ReadOpenTypeUShort(CheckedPointer pointer)
		{
			byte* ptr = (byte*)pointer.Probe(0, 2);
			return (ushort)(((int)(*ptr) << 8) + (int)ptr[1]);
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000E375C File Offset: 0x000E1D5C
		private unsafe static int ReadOpenTypeLong(CheckedPointer pointer)
		{
			byte* ptr = (byte*)pointer.Probe(0, 4);
			return ((((int)(*ptr) << 8) + (int)ptr[1] << 8) + (int)ptr[2] << 8) + (int)ptr[3];
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000E378C File Offset: 0x000E1D8C
		internal TrueTypeFontDriver(UnmanagedMemoryStream unmanagedMemoryStream, Uri sourceUri)
		{
			this._sourceUri = sourceUri;
			this._unmanagedMemoryStream = unmanagedMemoryStream;
			this._fileStream = new CheckedPointer(unmanagedMemoryStream);
			try
			{
				CheckedPointer checkedPointer = this._fileStream;
				TrueTypeFontDriver.TrueTypeTags trueTypeTags = (TrueTypeFontDriver.TrueTypeTags)TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
				checkedPointer += 4;
				if (trueTypeTags == TrueTypeFontDriver.TrueTypeTags.TTC_TTCF)
				{
					this._technology = FontTechnology.TrueTypeCollection;
					checkedPointer += 4;
					this._numFaces = TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
				}
				else if (trueTypeTags == TrueTypeFontDriver.TrueTypeTags.OTTO)
				{
					this._technology = FontTechnology.PostscriptOpenType;
					this._numFaces = 1;
				}
				else
				{
					this._technology = FontTechnology.TrueType;
					this._numFaces = 1;
				}
			}
			catch (ArgumentOutOfRangeException innerException)
			{
				throw new FileFormatException(this.SourceUri, innerException);
			}
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x000E383C File Offset: 0x000E1E3C
		internal void SetFace(int faceIndex)
		{
			if (this._technology == FontTechnology.TrueTypeCollection)
			{
				if (faceIndex < 0 || faceIndex >= this._numFaces)
				{
					throw new ArgumentOutOfRangeException("faceIndex");
				}
			}
			else if (faceIndex != 0)
			{
				throw new ArgumentOutOfRangeException("faceIndex", SR.Get("FaceIndexValidOnlyForTTC"));
			}
			try
			{
				CheckedPointer checkedPointer = this._fileStream + 4;
				if (this._technology == FontTechnology.TrueTypeCollection)
				{
					checkedPointer += 8 + 4 * faceIndex;
					this._directoryOffset = TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
					checkedPointer = this._fileStream + (this._directoryOffset + 4);
				}
				this._faceIndex = faceIndex;
				int num = (int)TrueTypeFontDriver.ReadOpenTypeUShort(checkedPointer);
				checkedPointer += 2;
				long num2 = (long)(12 + num * 20);
				if ((long)this._fileStream.Size < num2)
				{
					throw new FileFormatException(this.SourceUri);
				}
				this._tableDirectory = new TrueTypeFontDriver.DirectoryEntry[num];
				checkedPointer += 6;
				for (int i = 0; i < this._tableDirectory.Length; i++)
				{
					this._tableDirectory[i].tag = (TrueTypeFontDriver.TrueTypeTags)TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
					checkedPointer += 8;
					int offset = TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
					checkedPointer += 4;
					int length = TrueTypeFontDriver.ReadOpenTypeLong(checkedPointer);
					checkedPointer += 4;
					this._tableDirectory[i].pointer = this._fileStream.CheckedProbe(offset, length);
				}
			}
			catch (ArgumentOutOfRangeException innerException)
			{
				throw new FileFormatException(this.SourceUri, innerException);
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000E39B4 File Offset: 0x000E1FB4
		internal int NumFaces
		{
			get
			{
				return this._numFaces;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000E39BC File Offset: 0x000E1FBC
		private Uri SourceUri
		{
			get
			{
				return this._sourceUri;
			}
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000E39C4 File Offset: 0x000E1FC4
		internal unsafe byte[] ComputeFontSubset(ICollection<ushort> glyphs)
		{
			int size = this._fileStream.Size;
			void* ptr = this._fileStream.Probe(0, size);
			if (this._technology == FontTechnology.PostscriptOpenType)
			{
				byte[] array = new byte[size];
				Marshal.Copy((IntPtr)ptr, array, 0, size);
				return array;
			}
			ushort[] array2;
			if (glyphs == null || glyphs.Count == 0)
			{
				array2 = null;
			}
			else
			{
				array2 = new ushort[glyphs.Count];
				glyphs.CopyTo(array2, 0);
			}
			return TrueTypeSubsetter.ComputeSubset(ptr, size, this.SourceUri, this._directoryOffset, array2);
		}

		// Token: 0x0400145D RID: 5213
		private CheckedPointer _fileStream;

		// Token: 0x0400145E RID: 5214
		private UnmanagedMemoryStream _unmanagedMemoryStream;

		// Token: 0x0400145F RID: 5215
		private Uri _sourceUri;

		// Token: 0x04001460 RID: 5216
		private int _numFaces;

		// Token: 0x04001461 RID: 5217
		private FontTechnology _technology;

		// Token: 0x04001462 RID: 5218
		private int _faceIndex;

		// Token: 0x04001463 RID: 5219
		private int _directoryOffset;

		// Token: 0x04001464 RID: 5220
		private TrueTypeFontDriver.DirectoryEntry[] _tableDirectory;

		// Token: 0x020002BF RID: 703
		private struct DirectoryEntry
		{
			// Token: 0x04001465 RID: 5221
			internal TrueTypeFontDriver.TrueTypeTags tag;

			// Token: 0x04001466 RID: 5222
			internal CheckedPointer pointer;
		}

		// Token: 0x020002C0 RID: 704
		private enum TrueTypeTags
		{
			// Token: 0x04001468 RID: 5224
			CharToIndexMap = 1668112752,
			// Token: 0x04001469 RID: 5225
			ControlValue = 1668707360,
			// Token: 0x0400146A RID: 5226
			BitmapData = 1161970772,
			// Token: 0x0400146B RID: 5227
			BitmapLocation = 1161972803,
			// Token: 0x0400146C RID: 5228
			BitmapScale = 1161974595,
			// Token: 0x0400146D RID: 5229
			Editor0 = 1701082160,
			// Token: 0x0400146E RID: 5230
			Editor1,
			// Token: 0x0400146F RID: 5231
			Encryption = 1668446576,
			// Token: 0x04001470 RID: 5232
			FontHeader = 1751474532,
			// Token: 0x04001471 RID: 5233
			FontProgram = 1718642541,
			// Token: 0x04001472 RID: 5234
			GridfitAndScanProc = 1734439792,
			// Token: 0x04001473 RID: 5235
			GlyphDirectory = 1734633842,
			// Token: 0x04001474 RID: 5236
			GlyphData = 1735162214,
			// Token: 0x04001475 RID: 5237
			HoriDeviceMetrics = 1751412088,
			// Token: 0x04001476 RID: 5238
			HoriHeader = 1751672161,
			// Token: 0x04001477 RID: 5239
			HorizontalMetrics = 1752003704,
			// Token: 0x04001478 RID: 5240
			IndexToLoc = 1819239265,
			// Token: 0x04001479 RID: 5241
			Kerning = 1801810542,
			// Token: 0x0400147A RID: 5242
			LinearThreshold = 1280594760,
			// Token: 0x0400147B RID: 5243
			MaxProfile = 1835104368,
			// Token: 0x0400147C RID: 5244
			NamingTable = 1851878757,
			// Token: 0x0400147D RID: 5245
			OS_2 = 1330851634,
			// Token: 0x0400147E RID: 5246
			Postscript = 1886352244,
			// Token: 0x0400147F RID: 5247
			PreProgram = 1886545264,
			// Token: 0x04001480 RID: 5248
			VertDeviceMetrics = 1447316824,
			// Token: 0x04001481 RID: 5249
			VertHeader = 1986553185,
			// Token: 0x04001482 RID: 5250
			VerticalMetrics = 1986884728,
			// Token: 0x04001483 RID: 5251
			PCLT = 1346587732,
			// Token: 0x04001484 RID: 5252
			TTO_GSUB = 1196643650,
			// Token: 0x04001485 RID: 5253
			TTO_GPOS = 1196445523,
			// Token: 0x04001486 RID: 5254
			TTO_GDEF = 1195656518,
			// Token: 0x04001487 RID: 5255
			TTO_BASE = 1111577413,
			// Token: 0x04001488 RID: 5256
			TTO_JSTF = 1246975046,
			// Token: 0x04001489 RID: 5257
			OTTO = 1330926671,
			// Token: 0x0400148A RID: 5258
			TTC_TTCF = 1953784678
		}
	}
}
