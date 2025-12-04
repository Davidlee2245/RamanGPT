using System;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x0200024F RID: 591
	internal sealed class SymbolDocumentImpl : SymbolDocument
	{
		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x00057D50 File Offset: 0x00055F50
		public ISymUnmanagedDocument SymUnmanagedDocument
		{
			get
			{
				return this.document;
			}
		}

		// Token: 0x06001CE5 RID: 7397 RVA: 0x00057D58 File Offset: 0x00055F58
		public SymbolDocumentImpl(ISymUnmanagedDocument document)
		{
			this.document = document;
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x00057D68 File Offset: 0x00055F68
		public override Guid CheckSumAlgorithmId
		{
			get
			{
				Guid result;
				this.document.GetCheckSumAlgorithmId(out result);
				return result;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x00057D84 File Offset: 0x00055F84
		public override Guid DocumentType
		{
			get
			{
				Guid result;
				this.document.GetDocumentType(out result);
				return result;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x00057DA0 File Offset: 0x00055FA0
		public override Guid Language
		{
			get
			{
				Guid result;
				this.document.GetLanguage(out result);
				return result;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001CE9 RID: 7401 RVA: 0x00057DBC File Offset: 0x00055FBC
		public override Guid LanguageVendor
		{
			get
			{
				Guid result;
				this.document.GetLanguageVendor(out result);
				return result;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x00057DD8 File Offset: 0x00055FD8
		public override string URL
		{
			get
			{
				uint num;
				this.document.GetURL(0U, out num, null);
				char[] array = new char[num];
				this.document.GetURL((uint)array.Length, out num, array);
				if (array.Length == 0)
				{
					return string.Empty;
				}
				return new string(array, 0, array.Length - 1);
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x00057E24 File Offset: 0x00056024
		public override byte[] CheckSum
		{
			get
			{
				uint num;
				this.document.GetCheckSum(0U, out num, null);
				byte[] array = new byte[num];
				this.document.GetCheckSum((uint)array.Length, out num, array);
				return array;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x00057E5C File Offset: 0x0005605C
		private byte[] SourceCode
		{
			get
			{
				int num;
				if (this.document.GetSourceLength(out num) < 0)
				{
					return null;
				}
				if (num <= 0)
				{
					return null;
				}
				byte[] array = new byte[num];
				int num2;
				if (this.document.GetSourceRange(0U, 0U, 2147483647U, 2147483647U, num, out num2, array) < 0)
				{
					return null;
				}
				if (num2 <= 0)
				{
					return null;
				}
				if (num2 != array.Length)
				{
					Array.Resize<byte>(ref array, num2);
				}
				return array;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x00057EC0 File Offset: 0x000560C0
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					byte[] sourceCode = this.SourceCode;
					if (sourceCode != null)
					{
						this.customDebugInfos = new PdbCustomDebugInfo[]
						{
							new PdbEmbeddedSourceCustomDebugInfo(sourceCode)
						};
					}
					else
					{
						this.customDebugInfos = Array2.Empty<PdbCustomDebugInfo>();
					}
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x04000AF3 RID: 2803
		private readonly ISymUnmanagedDocument document;

		// Token: 0x04000AF4 RID: 2804
		private PdbCustomDebugInfo[] customDebugInfos;
	}
}
