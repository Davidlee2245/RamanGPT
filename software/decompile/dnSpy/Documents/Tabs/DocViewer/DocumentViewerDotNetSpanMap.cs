using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000614 RID: 1556
	internal sealed class DocumentViewerDotNetSpanMap : IDotNetSpanMap
	{
		// Token: 0x06002FD0 RID: 12240 RVA: 0x000C176C File Offset: 0x000BF96C
		public DocumentViewerDotNetSpanMap(IModuleIdProvider moduleIdProvider, IReadOnlyList<MethodDebugInfo> methodDebugInfos, SpanDataCollection<ReferenceInfo> references)
		{
			if (moduleIdProvider == null)
			{
				throw new ArgumentNullException("moduleIdProvider");
			}
			this.moduleIdProvider = moduleIdProvider;
			if (methodDebugInfos == null)
			{
				throw new ArgumentNullException("methodDebugInfos");
			}
			this.methodDebugInfos = methodDebugInfos;
			if (references == null)
			{
				throw new ArgumentNullException("references");
			}
			this.references = references;
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000C17C4 File Offset: 0x000BF9C4
		Span? IDotNetSpanMap.ToSpan(ModuleId module, uint token, uint ilOffset)
		{
			if (this.toMethodDebugInfo == null)
			{
				this.toMethodDebugInfo = new Dictionary<ModuleTokenId, MethodDebugInfo>(this.methodDebugInfos.Count);
				foreach (MethodDebugInfo info in this.methodDebugInfos)
				{
					ModuleTokenId tokenId = new ModuleTokenId(this.moduleIdProvider.Create(info.Method.Module), info.Method.MDToken);
					MethodDebugInfo otherInfo;
					if (!this.toMethodDebugInfo.TryGetValue(tokenId, out otherInfo) || info.Statements.Length >= otherInfo.Statements.Length)
					{
						this.toMethodDebugInfo[tokenId] = info;
					}
				}
			}
			MethodDebugInfo info2;
			if (!this.toMethodDebugInfo.TryGetValue(new ModuleTokenId(module, token), out info2))
			{
				return null;
			}
			SourceStatement? statement = info2.GetSourceStatementByCodeOffset(ilOffset);
			if (statement == null)
			{
				return null;
			}
			TextSpan textSpan = statement.Value.TextSpan;
			return new Span?(new Span(textSpan.Start, textSpan.Length));
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000C18F0 File Offset: 0x000BFAF0
		Span? IDotNetSpanMap.ToSpan(ModuleId module, uint token)
		{
			if (this.toTokenInfo == null)
			{
				this.toTokenInfo = new Dictionary<ModuleTokenId, Span>();
				foreach (SpanData<ReferenceInfo> data in ((IEnumerable<SpanData<ReferenceInfo>>)this.references))
				{
					if (data.Data.IsDefinition)
					{
						IMemberDef def = data.Data.Reference as IMemberDef;
						if (def != null)
						{
							ModuleTokenId tokenId = new ModuleTokenId(this.moduleIdProvider.Create(def.Module), def.MDToken);
							this.toTokenInfo[tokenId] = data.Span;
						}
					}
				}
			}
			Span span;
			if (!this.toTokenInfo.TryGetValue(new ModuleTokenId(module, token), out span))
			{
				return null;
			}
			return new Span?(span);
		}

		// Token: 0x04001241 RID: 4673
		private readonly IModuleIdProvider moduleIdProvider;

		// Token: 0x04001242 RID: 4674
		private readonly IReadOnlyList<MethodDebugInfo> methodDebugInfos;

		// Token: 0x04001243 RID: 4675
		private readonly SpanDataCollection<ReferenceInfo> references;

		// Token: 0x04001244 RID: 4676
		private Dictionary<ModuleTokenId, MethodDebugInfo> toMethodDebugInfo;

		// Token: 0x04001245 RID: 4677
		private Dictionary<ModuleTokenId, Span> toTokenInfo;
	}
}
