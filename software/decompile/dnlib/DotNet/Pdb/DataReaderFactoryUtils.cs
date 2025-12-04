using System;
using System.IO;
using System.Security;
using dnlib.IO;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001C7 RID: 455
	internal static class DataReaderFactoryUtils
	{
		// Token: 0x06001872 RID: 6258 RVA: 0x0004D6D8 File Offset: 0x0004B8D8
		public static DataReaderFactory TryCreateDataReaderFactory(string filename)
		{
			try
			{
				if (!File.Exists(filename))
				{
					return null;
				}
				return ByteArrayDataReaderFactory.Create(File.ReadAllBytes(filename), filename);
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (SecurityException)
			{
			}
			return null;
		}
	}
}
