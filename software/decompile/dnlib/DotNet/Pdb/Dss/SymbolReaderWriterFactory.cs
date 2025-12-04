using System;
using System.IO;
using System.Runtime.InteropServices;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.DotNet.Pdb.WindowsPdb;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000254 RID: 596
	internal static class SymbolReaderWriterFactory
	{
		// Token: 0x06001D0B RID: 7435
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.x86.dll", EntryPoint = "CreateSymReader")]
		private static extern void CreateSymReader_x86(ref Guid id, [MarshalAs(UnmanagedType.IUnknown)] out object symReader);

		// Token: 0x06001D0C RID: 7436
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.amd64.dll", EntryPoint = "CreateSymReader")]
		private static extern void CreateSymReader_x64(ref Guid id, [MarshalAs(UnmanagedType.IUnknown)] out object symReader);

		// Token: 0x06001D0D RID: 7437
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.arm.dll", EntryPoint = "CreateSymReader")]
		private static extern void CreateSymReader_arm(ref Guid id, [MarshalAs(UnmanagedType.IUnknown)] out object symReader);

		// Token: 0x06001D0E RID: 7438
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.x86.dll", EntryPoint = "CreateSymWriter")]
		private static extern void CreateSymWriter_x86(ref Guid guid, [MarshalAs(UnmanagedType.IUnknown)] out object symWriter);

		// Token: 0x06001D0F RID: 7439
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.amd64.dll", EntryPoint = "CreateSymWriter")]
		private static extern void CreateSymWriter_x64(ref Guid guid, [MarshalAs(UnmanagedType.IUnknown)] out object symWriter);

		// Token: 0x06001D10 RID: 7440
		[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories | DllImportSearchPath.AssemblyDirectory)]
		[DllImport("Microsoft.DiaSymReader.Native.arm.dll", EntryPoint = "CreateSymWriter")]
		private static extern void CreateSymWriter_arm(ref Guid guid, [MarshalAs(UnmanagedType.IUnknown)] out object symWriter);

		// Token: 0x06001D11 RID: 7441 RVA: 0x00058618 File Offset: 0x00056818
		public static SymbolReader Create(PdbReaderContext pdbContext, dnlib.DotNet.MD.Metadata metadata, DataReaderFactory pdbStream)
		{
			ISymUnmanagedReader symUnmanagedReader = null;
			SymbolReaderImpl symbolReaderImpl = null;
			ReaderMetaDataImport readerMetaDataImport = null;
			DataReaderIStream dataReaderIStream = null;
			bool flag = true;
			try
			{
				if (pdbStream == null)
				{
					return null;
				}
				ImageDebugDirectory codeViewDebugDirectory = pdbContext.CodeViewDebugDirectory;
				if (codeViewDebugDirectory == null)
				{
					return null;
				}
				Guid pdbId;
				uint age;
				if (!pdbContext.TryGetCodeViewData(out pdbId, out age))
				{
					return null;
				}
				symUnmanagedReader = SymbolReaderWriterFactory.CreateSymUnmanagedReader(pdbContext.Options);
				if (symUnmanagedReader == null)
				{
					return null;
				}
				readerMetaDataImport = new ReaderMetaDataImport(metadata);
				dataReaderIStream = new DataReaderIStream(pdbStream);
				if (symUnmanagedReader.Initialize(readerMetaDataImport, null, null, dataReaderIStream) < 0)
				{
					return null;
				}
				symbolReaderImpl = new SymbolReaderImpl(symUnmanagedReader, new object[]
				{
					pdbStream,
					readerMetaDataImport,
					dataReaderIStream
				});
				if (!symbolReaderImpl.MatchesModule(pdbId, codeViewDebugDirectory.TimeDateStamp, age))
				{
					return null;
				}
				flag = false;
				return symbolReaderImpl;
			}
			catch (IOException)
			{
			}
			catch (InvalidCastException)
			{
			}
			catch (COMException)
			{
			}
			finally
			{
				if (flag)
				{
					if (pdbStream != null)
					{
						pdbStream.Dispose();
					}
					if (symbolReaderImpl != null)
					{
						symbolReaderImpl.Dispose();
					}
					if (readerMetaDataImport != null)
					{
						readerMetaDataImport.Dispose();
					}
					if (dataReaderIStream != null)
					{
						dataReaderIStream.Dispose();
					}
					ISymUnmanagedDispose symUnmanagedDispose = symUnmanagedReader as ISymUnmanagedDispose;
					if (symUnmanagedDispose != null)
					{
						symUnmanagedDispose.Destroy();
					}
				}
			}
			return null;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x00058754 File Offset: 0x00056954
		private static ISymUnmanagedReader CreateSymUnmanagedReader(PdbReaderOptions options)
		{
			bool flag = (options & PdbReaderOptions.NoDiaSymReader) == PdbReaderOptions.None;
			bool flag2 = (options & PdbReaderOptions.NoOldDiaSymReader) == PdbReaderOptions.None;
			if (flag && SymbolReaderWriterFactory.canTry_Microsoft_DiaSymReader_Native)
			{
				try
				{
					Guid clsid_CorSymReader_SxS = SymbolReaderWriterFactory.CLSID_CorSymReader_SxS;
					Machine processCpuArchitecture = ProcessorArchUtils.GetProcessCpuArchitecture();
					object obj;
					if (processCpuArchitecture != Machine.I386)
					{
						if (processCpuArchitecture != Machine.ARMNT)
						{
							if (processCpuArchitecture == Machine.AMD64)
							{
								SymbolReaderWriterFactory.CreateSymReader_x64(ref clsid_CorSymReader_SxS, out obj);
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							SymbolReaderWriterFactory.CreateSymReader_arm(ref clsid_CorSymReader_SxS, out obj);
						}
					}
					else
					{
						SymbolReaderWriterFactory.CreateSymReader_x86(ref clsid_CorSymReader_SxS, out obj);
					}
					ISymUnmanagedReader symUnmanagedReader = obj as ISymUnmanagedReader;
					if (symUnmanagedReader != null)
					{
						return symUnmanagedReader;
					}
				}
				catch (DllNotFoundException)
				{
				}
				catch
				{
				}
				SymbolReaderWriterFactory.canTry_Microsoft_DiaSymReader_Native = false;
			}
			if (flag2)
			{
				Type type;
				if ((type = SymbolReaderWriterFactory.CorSymReader_Type) == null)
				{
					type = (SymbolReaderWriterFactory.CorSymReader_Type = Type.GetTypeFromCLSID(SymbolReaderWriterFactory.CLSID_CorSymReader_SxS));
				}
				return (ISymUnmanagedReader)Activator.CreateInstance(type);
			}
			return null;
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0005882C File Offset: 0x00056A2C
		private static ISymUnmanagedWriter2 CreateSymUnmanagedWriter2(PdbWriterOptions options)
		{
			bool flag = (options & PdbWriterOptions.NoDiaSymReader) == PdbWriterOptions.None;
			bool flag2 = (options & PdbWriterOptions.NoOldDiaSymReader) == PdbWriterOptions.None;
			if (flag && SymbolReaderWriterFactory.canTry_Microsoft_DiaSymReader_Native)
			{
				try
				{
					Guid clsid_CorSymWriter_SxS = SymbolReaderWriterFactory.CLSID_CorSymWriter_SxS;
					Machine processCpuArchitecture = ProcessorArchUtils.GetProcessCpuArchitecture();
					object obj;
					if (processCpuArchitecture != Machine.I386)
					{
						if (processCpuArchitecture != Machine.ARMNT)
						{
							if (processCpuArchitecture == Machine.AMD64)
							{
								SymbolReaderWriterFactory.CreateSymWriter_x64(ref clsid_CorSymWriter_SxS, out obj);
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							SymbolReaderWriterFactory.CreateSymWriter_arm(ref clsid_CorSymWriter_SxS, out obj);
						}
					}
					else
					{
						SymbolReaderWriterFactory.CreateSymWriter_x86(ref clsid_CorSymWriter_SxS, out obj);
					}
					ISymUnmanagedWriter2 symUnmanagedWriter = obj as ISymUnmanagedWriter2;
					if (symUnmanagedWriter != null)
					{
						return symUnmanagedWriter;
					}
				}
				catch (DllNotFoundException)
				{
				}
				catch
				{
				}
				SymbolReaderWriterFactory.canTry_Microsoft_DiaSymReader_Native = false;
			}
			if (flag2)
			{
				Type type;
				if ((type = SymbolReaderWriterFactory.CorSymWriterType) == null)
				{
					type = (SymbolReaderWriterFactory.CorSymWriterType = Type.GetTypeFromCLSID(SymbolReaderWriterFactory.CLSID_CorSymWriter_SxS));
				}
				return (ISymUnmanagedWriter2)Activator.CreateInstance(type);
			}
			return null;
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x00058904 File Offset: 0x00056B04
		public static SymbolWriter Create(PdbWriterOptions options, string pdbFileName)
		{
			if (File.Exists(pdbFileName))
			{
				File.Delete(pdbFileName);
			}
			return new SymbolWriterImpl(SymbolReaderWriterFactory.CreateSymUnmanagedWriter2(options), pdbFileName, File.Create(pdbFileName), options, true);
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x00058928 File Offset: 0x00056B28
		public static SymbolWriter Create(PdbWriterOptions options, Stream pdbStream, string pdbFileName)
		{
			return new SymbolWriterImpl(SymbolReaderWriterFactory.CreateSymUnmanagedWriter2(options), pdbFileName, pdbStream, options, false);
		}

		// Token: 0x04000B02 RID: 2818
		private static readonly Guid CLSID_CorSymReader_SxS = new Guid("0A3976C5-4529-4ef8-B0B0-42EED37082CD");

		// Token: 0x04000B03 RID: 2819
		private static Type CorSymReader_Type;

		// Token: 0x04000B04 RID: 2820
		private static readonly Guid CLSID_CorSymWriter_SxS = new Guid(182640304U, 63745, 18315, 187, 159, 136, 30, 232, 6, 103, 136);

		// Token: 0x04000B05 RID: 2821
		private static Type CorSymWriterType;

		// Token: 0x04000B06 RID: 2822
		private static volatile bool canTry_Microsoft_DiaSymReader_Native = true;
	}
}
