using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.DotNet.Pdb.WindowsPdb;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000253 RID: 595
	internal sealed class SymbolReaderImpl : SymbolReader
	{
		// Token: 0x06001CFC RID: 7420 RVA: 0x00058276 File Offset: 0x00056476
		public SymbolReaderImpl(ISymUnmanagedReader reader, object[] objsToKeepAlive)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.reader = reader;
			if (objsToKeepAlive == null)
			{
				throw new ArgumentNullException("objsToKeepAlive");
			}
			this.objsToKeepAlive = objsToKeepAlive;
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x000582AC File Offset: 0x000564AC
		~SymbolReaderImpl()
		{
			this.Dispose(false);
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x000582DC File Offset: 0x000564DC
		public override PdbFileKind PdbFileKind
		{
			get
			{
				return PdbFileKind.WindowsPDB;
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001CFF RID: 7423 RVA: 0x000582E0 File Offset: 0x000564E0
		public override int UserEntryPoint
		{
			get
			{
				uint result;
				int userEntryPoint = this.reader.GetUserEntryPoint(out result);
				if (userEntryPoint == -2147467259)
				{
					result = 0U;
				}
				else
				{
					Marshal.ThrowExceptionForHR(userEntryPoint);
				}
				return (int)result;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x00058310 File Offset: 0x00056510
		public override IList<SymbolDocument> Documents
		{
			get
			{
				if (this.documents == null)
				{
					uint num;
					this.reader.GetDocuments(0U, out num, null);
					ISymUnmanagedDocument[] array = new ISymUnmanagedDocument[num];
					this.reader.GetDocuments((uint)array.Length, out num, array);
					SymbolDocument[] array2 = new SymbolDocument[num];
					for (uint num2 = 0U; num2 < num; num2 += 1U)
					{
						array2[(int)num2] = new SymbolDocumentImpl(array[(int)num2]);
					}
					this.documents = array2;
				}
				return this.documents;
			}
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x0005837D File Offset: 0x0005657D
		public override void Initialize(ModuleDef module)
		{
			this.module = module;
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00058388 File Offset: 0x00056588
		public override SymbolMethod GetMethod(MethodDef method, int version)
		{
			ISymUnmanagedMethod symUnmanagedMethod;
			int methodByVersion = this.reader.GetMethodByVersion(method.MDToken.Raw, version, out symUnmanagedMethod);
			if (methodByVersion == -2147467259)
			{
				return null;
			}
			Marshal.ThrowExceptionForHR(methodByVersion);
			if (symUnmanagedMethod != null)
			{
				return new SymbolMethodImpl(this, symUnmanagedMethod);
			}
			return null;
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x000583D0 File Offset: 0x000565D0
		internal void GetCustomDebugInfos(SymbolMethodImpl symMethod, MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			PdbAsyncMethodCustomDebugInfo pdbAsyncMethodCustomDebugInfo = PseudoCustomDebugInfoFactory.TryCreateAsyncMethod(method.Module, method, body, symMethod.AsyncKickoffMethod, symMethod.AsyncStepInfos, symMethod.AsyncCatchHandlerILOffset);
			if (pdbAsyncMethodCustomDebugInfo != null)
			{
				result.Add(pdbAsyncMethodCustomDebugInfo);
			}
			uint num;
			this.reader.GetSymAttribute(method.MDToken.Raw, "MD2", 0U, out num, null);
			if (num == 0U)
			{
				return;
			}
			byte[] array = new byte[num];
			this.reader.GetSymAttribute(method.MDToken.Raw, "MD2", (uint)array.Length, out num, array);
			PdbCustomDebugInfoReader.Read(method, body, result, array);
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x00058463 File Offset: 0x00056663
		public override void GetCustomDebugInfos(int token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result)
		{
			if (token == 1)
			{
				this.GetCustomDebugInfos_ModuleDef(result);
			}
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x00058470 File Offset: 0x00056670
		private void GetCustomDebugInfos_ModuleDef(IList<PdbCustomDebugInfo> result)
		{
			byte[] sourceLinkData = this.GetSourceLinkData();
			if (sourceLinkData != null)
			{
				result.Add(new PdbSourceLinkCustomDebugInfo(sourceLinkData));
			}
			byte[] sourceServerData = this.GetSourceServerData();
			if (sourceServerData != null)
			{
				result.Add(new PdbSourceServerCustomDebugInfo(sourceServerData));
			}
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x000584AC File Offset: 0x000566AC
		private byte[] GetSourceLinkData()
		{
			ISymUnmanagedReader4 symUnmanagedReader = this.reader as ISymUnmanagedReader4;
			IntPtr source;
			int num;
			if (symUnmanagedReader == null || symUnmanagedReader.GetSourceServerData(out source, out num) != 0)
			{
				return null;
			}
			if (num == 0)
			{
				return Array2.Empty<byte>();
			}
			byte[] array = new byte[num];
			Marshal.Copy(source, array, 0, array.Length);
			return array;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x000584F4 File Offset: 0x000566F4
		private byte[] GetSourceServerData()
		{
			ISymUnmanagedSourceServerModule symUnmanagedSourceServerModule = this.reader as ISymUnmanagedSourceServerModule;
			if (symUnmanagedSourceServerModule != null)
			{
				IntPtr zero = IntPtr.Zero;
				try
				{
					int num;
					if (symUnmanagedSourceServerModule.GetSourceServerData(out num, out zero) == 0)
					{
						if (num == 0)
						{
							return Array2.Empty<byte>();
						}
						byte[] array = new byte[num];
						Marshal.Copy(zero, array, 0, array.Length);
						return array;
					}
				}
				finally
				{
					if (zero != IntPtr.Zero)
					{
						Marshal.FreeCoTaskMem(zero);
					}
				}
			}
			return null;
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00058570 File Offset: 0x00056770
		public override void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00058580 File Offset: 0x00056780
		private void Dispose(bool disposing)
		{
			ISymUnmanagedDispose symUnmanagedDispose = this.reader as ISymUnmanagedDispose;
			if (symUnmanagedDispose != null)
			{
				symUnmanagedDispose.Destroy();
			}
			object[] array = this.objsToKeepAlive;
			if (array != null)
			{
				object[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					IDisposable disposable = array2[i] as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			this.module = null;
			this.reader = null;
			this.objsToKeepAlive = null;
		}

		// Token: 0x06001D0A RID: 7434 RVA: 0x000585E8 File Offset: 0x000567E8
		public bool MatchesModule(Guid pdbId, uint stamp, uint age)
		{
			ISymUnmanagedReader4 symUnmanagedReader = this.reader as ISymUnmanagedReader4;
			bool flag;
			return symUnmanagedReader == null || (symUnmanagedReader.MatchesModule(pdbId, stamp, age, out flag) >= 0 && flag);
		}

		// Token: 0x04000AFD RID: 2813
		private ModuleDef module;

		// Token: 0x04000AFE RID: 2814
		private ISymUnmanagedReader reader;

		// Token: 0x04000AFF RID: 2815
		private object[] objsToKeepAlive;

		// Token: 0x04000B00 RID: 2816
		private const int E_FAIL = -2147467259;

		// Token: 0x04000B01 RID: 2817
		private volatile SymbolDocument[] documents;
	}
}
