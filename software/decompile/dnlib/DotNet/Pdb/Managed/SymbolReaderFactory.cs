using System;
using System.IO;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x0200022B RID: 555
	internal static class SymbolReaderFactory
	{
		// Token: 0x06001B35 RID: 6965 RVA: 0x00056DC4 File Offset: 0x00054FC4
		public static SymbolReader Create(PdbReaderContext pdbContext, DataReaderFactory pdbStream)
		{
			if (pdbStream == null)
			{
				return null;
			}
			try
			{
				if (pdbContext.CodeViewDebugDirectory == null)
				{
					return null;
				}
				Guid expectedGuid;
				uint expectedAge;
				if (!pdbContext.TryGetCodeViewData(out expectedGuid, out expectedAge))
				{
					return null;
				}
				PdbReader pdbReader = new PdbReader(expectedGuid, expectedAge);
				pdbReader.Read(pdbStream.CreateReader());
				if (pdbReader.MatchesModule)
				{
					return pdbReader;
				}
				return null;
			}
			catch (PdbException)
			{
			}
			catch (IOException)
			{
			}
			finally
			{
				if (pdbStream != null)
				{
					pdbStream.Dispose();
				}
			}
			return null;
		}
	}
}
