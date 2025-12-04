using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Metadata;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Decompiler
{
	// Token: 0x020006AE RID: 1710
	internal sealed class MethodDebugService : IMethodDebugService
	{
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060033E5 RID: 13285 RVA: 0x000CF89A File Offset: 0x000CDA9A
		public int Count
		{
			get
			{
				return this.dict.Count;
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000CF8A8 File Offset: 0x000CDAA8
		public MethodDebugService(IReadOnlyList<MethodDebugInfo> methodDebugInfos, ITextSnapshot snapshot, IModuleIdProvider moduleIdProvider)
		{
			if (methodDebugInfos == null)
			{
				throw new ArgumentNullException("methodDebugInfos");
			}
			this.dict = new Dictionary<ModuleTokenId, MethodDebugInfo>(methodDebugInfos.Count);
			if (snapshot == null)
			{
				throw new ArgumentNullException("snapshot");
			}
			this.snapshot = snapshot;
			if (moduleIdProvider == null)
			{
				throw new ArgumentNullException("moduleIdProvider");
			}
			this.moduleIdProvider = moduleIdProvider;
			Dictionary<ModuleDef, ModuleId> modIdDict = new Dictionary<ModuleDef, ModuleId>();
			foreach (MethodDebugInfo info in methodDebugInfos)
			{
				ModuleDef module = info.Method.Module;
				if (module != null)
				{
					ModuleId moduleId;
					if (!modIdDict.TryGetValue(module, out moduleId))
					{
						moduleId = moduleIdProvider.Create(module);
						modIdDict.Add(module, moduleId);
					}
					ModuleTokenId key = new ModuleTokenId(moduleId, info.Method.MDToken);
					MethodDebugInfo oldDebugInfo;
					if (!this.dict.TryGetValue(key, out oldDebugInfo) || info.Statements.Length >= oldDebugInfo.Statements.Length)
					{
						this.dict[key] = info;
					}
				}
			}
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x000CF9B8 File Offset: 0x000CDBB8
		public IList<MethodSourceStatement> FindByTextPosition(int textPosition, FindByTextPositionOptions options)
		{
			if (this.resultFindByTextPosition.Item1 == null || this.resultFindByTextPosition.Item2 != textPosition || this.resultFindByTextPosition.Item3 != options)
			{
				this.resultFindByTextPosition = new ValueTuple<IList<MethodSourceStatement>, int, FindByTextPositionOptions>(this.FindByTextPositionCore(textPosition, options), textPosition, options);
			}
			return this.resultFindByTextPosition.Item1;
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x000CFA10 File Offset: 0x000CDC10
		private IList<MethodSourceStatement> FindByTextPositionCore(int textPosition, FindByTextPositionOptions options)
		{
			if (textPosition < 0)
			{
				throw new ArgumentOutOfRangeException("textPosition");
			}
			if (this.dict.Count == 0)
			{
				return Array.Empty<MethodSourceStatement>();
			}
			if (textPosition > this.snapshot.Length)
			{
				return Array.Empty<MethodSourceStatement>();
			}
			TextSpan outermostSpan;
			if ((options & FindByTextPositionOptions.OuterMostStatement) != FindByTextPositionOptions.None && this.TryGetOuterMostSpan(textPosition, out outermostSpan))
			{
				textPosition = outermostSpan.Start;
			}
			ITextSnapshotLine lineFromPosition = this.snapshot.GetLineFromPosition(textPosition);
			TextSpan scopeSpan = this.GetScopeSpan(textPosition);
			int lineStartPos = Math.Max(lineFromPosition.Start.Position, scopeSpan.Start);
			int lineEndPos = Math.Min(lineFromPosition.End.Position, scopeSpan.End);
			if (lineStartPos >= lineEndPos)
			{
				return Array.Empty<MethodSourceStatement>();
			}
			List<MethodSourceStatement> methodStatements = this.FindByLineAndTextOffset(scopeSpan, lineStartPos, lineEndPos, textPosition);
			if (methodStatements == null && lineStartPos != textPosition)
			{
				methodStatements = this.FindByLineAndTextOffset(scopeSpan, lineStartPos, lineEndPos, lineStartPos);
			}
			if (methodStatements != null && methodStatements.Count > 1)
			{
				List<MethodSourceStatement> exact = (from a in methodStatements
				where a.Statement.TextSpan != scopeSpan && a.Statement.TextSpan.Contains(textPosition)
				select a).ToList<MethodSourceStatement>();
				if (exact.Count != 0)
				{
					methodStatements = exact;
				}
				else
				{
					methodStatements = null;
				}
			}
			if (methodStatements == null)
			{
				methodStatements = this.GetClosest(lineStartPos, lineEndPos, textPosition);
			}
			methodStatements = this.Filter(methodStatements, textPosition);
			if (methodStatements != null && ((options & FindByTextPositionOptions.SameMethod) == FindByTextPositionOptions.None || this.IsSameMethod(methodStatements, textPosition)))
			{
				return methodStatements;
			}
			return Array.Empty<MethodSourceStatement>();
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x000CFBAC File Offset: 0x000CDDAC
		private TextSpan GetScopeSpan(int textPosition)
		{
			int stmtIndex = this.GetScopeSpanStartIndex(textPosition);
			if (stmtIndex >= 0)
			{
				TextSpan scopeSpan = this.sortedStatements[stmtIndex].Statement.TextSpan;
				if (scopeSpan.Contains(textPosition))
				{
					return scopeSpan;
				}
			}
			return new TextSpan(0, this.snapshot.Length);
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x000CFBFC File Offset: 0x000CDDFC
		private List<MethodSourceStatement> Filter(List<MethodSourceStatement> methodStatements, int textPosition)
		{
			if (methodStatements == null || methodStatements.Count <= 1)
			{
				return methodStatements;
			}
			List<MethodSourceStatement> res = new List<MethodSourceStatement>();
			foreach (MethodSourceStatement info in methodStatements)
			{
				if (info.Statement.TextSpan.Contains(textPosition))
				{
					if (res.Count == 0)
					{
						res.Add(info);
					}
					else
					{
						MethodSourceStatement other = res[0];
						if (other.Statement.TextSpan == info.Statement.TextSpan)
						{
							res.Add(info);
						}
						else if (info.Statement.TextSpan.Length < other.Statement.TextSpan.Length)
						{
							res.Clear();
							res.Add(info);
						}
					}
				}
			}
			if (res.Count != 0)
			{
				return res;
			}
			return methodStatements;
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x000CFD10 File Offset: 0x000CDF10
		private bool IsSameMethod(List<MethodSourceStatement> methodStatements, int textPosition)
		{
			if (methodStatements.Count == 0)
			{
				return false;
			}
			MethodDebugInfo methodInfo = this.TryGetMethodDebugInfo(methodStatements[0].Method);
			if (methodInfo == null)
			{
				return false;
			}
			if (methodInfo.Span.Contains(textPosition))
			{
				return true;
			}
			if (methodInfo.Method.IsConstructor)
			{
				foreach (SourceStatement statement in methodInfo.Statements)
				{
					if (statement.TextSpan.Intersects(textPosition))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x000CFD9C File Offset: 0x000CDF9C
		private List<MethodSourceStatement> FindByLineAndTextOffset(TextSpan scopeSpan, int lineStart, int lineEnd, int textPosition)
		{
			List<MethodSourceStatement> list = null;
			foreach (KeyValuePair<ModuleTokenId, MethodDebugInfo> kv in this.dict)
			{
				MethodDebugInfo info = kv.Value;
				SourceStatement? sourceStatement = info.GetSourceStatementByTextOffset(lineStart, lineEnd, textPosition);
				if (sourceStatement != null && sourceStatement.Value.TextSpan.Start >= scopeSpan.Start && sourceStatement.Value.TextSpan.End <= scopeSpan.End)
				{
					if (list == null)
					{
						list = new List<MethodSourceStatement>();
					}
					list.Add(new MethodSourceStatement(info.Method, sourceStatement.Value));
				}
			}
			return list;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x000CFE74 File Offset: 0x000CE074
		private List<MethodSourceStatement> GetClosest(int lineStart, int lineEnd, int textPosition)
		{
			List<MethodSourceStatement> list = new List<MethodSourceStatement>();
			foreach (KeyValuePair<ModuleTokenId, MethodDebugInfo> kv in this.dict)
			{
				MethodDebugInfo info = kv.Value;
				MethodSourceStatement? methodSourceStatement = null;
				foreach (SourceStatement sourceStatement in info.Statements)
				{
					if (lineStart < sourceStatement.TextSpan.End)
					{
						if (methodSourceStatement == null)
						{
							methodSourceStatement = new MethodSourceStatement?(new MethodSourceStatement(info.Method, sourceStatement));
						}
						else
						{
							int d = MethodDebugService.GetDist(sourceStatement.TextSpan, textPosition);
							int d2 = MethodDebugService.GetDist(methodSourceStatement.Value.Statement.TextSpan, textPosition);
							if (d < d2 || (d == d2 && sourceStatement.TextSpan.Start < methodSourceStatement.Value.Statement.TextSpan.Start))
							{
								methodSourceStatement = new MethodSourceStatement?(new MethodSourceStatement(info.Method, sourceStatement));
							}
						}
					}
				}
				if (methodSourceStatement != null)
				{
					if (list.Count == 0)
					{
						list.Add(methodSourceStatement.Value);
					}
					else if (methodSourceStatement.Value.Statement.TextSpan.Start == list[0].Statement.TextSpan.Start)
					{
						list.Add(methodSourceStatement.Value);
					}
					else if (MethodDebugService.GetDist(methodSourceStatement.Value.Statement.TextSpan, textPosition) < MethodDebugService.GetDist(list[0].Statement.TextSpan, textPosition))
					{
						list.Clear();
						list.Add(methodSourceStatement.Value);
					}
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000D00AC File Offset: 0x000CE2AC
		private static int GetDist(TextSpan span, int textPosition)
		{
			int val = Math.Abs(span.Start - textPosition);
			int b = Math.Abs(span.End - textPosition);
			return Math.Min(val, b);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000D00DC File Offset: 0x000CE2DC
		public MethodSourceStatement? FindByCodeOffset(MethodDef method, uint codeOffset)
		{
			return this.FindByCodeOffset(new ModuleTokenId(this.moduleIdProvider.Create(method.Module), method.MDToken), codeOffset);
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000D0104 File Offset: 0x000CE304
		public MethodSourceStatement? FindByCodeOffset(ModuleTokenId token, uint codeOffset)
		{
			MethodDebugInfo info;
			if (!this.dict.TryGetValue(token, out info))
			{
				return null;
			}
			foreach (SourceStatement sourceStatement in info.Statements)
			{
				if (sourceStatement.ILSpan.Start <= codeOffset && codeOffset < sourceStatement.ILSpan.End)
				{
					return new MethodSourceStatement?(new MethodSourceStatement(info.Method, sourceStatement));
				}
			}
			return null;
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000D018B File Offset: 0x000CE38B
		public MethodDebugInfo TryGetMethodDebugInfo(MethodDef method)
		{
			return this.TryGetMethodDebugInfo(new ModuleTokenId(this.moduleIdProvider.Create(method.Module), method.MDToken));
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000D01B0 File Offset: 0x000CE3B0
		public MethodDebugInfo TryGetMethodDebugInfo(ModuleTokenId token)
		{
			MethodDebugInfo info;
			this.dict.TryGetValue(token, out info);
			return info;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x000D01CD File Offset: 0x000CE3CD
		public IEnumerable<MethodSourceStatement> GetStatementsByTextSpan(Span span)
		{
			int position = span.Start;
			int end = span.End;
			int index = this.GetStartIndex(position);
			if (index < 0)
			{
				yield break;
			}
			MethodSourceStatement[] array = this.sortedStatements;
			while (index < array.Length)
			{
				MethodSourceStatement[] array2 = array;
				int num = index;
				index = num + 1;
				MethodSourceStatement mss = array2[num];
				if (end < mss.Statement.TextSpan.Start)
				{
					break;
				}
				if (mss.Statement.TextSpan.End >= position)
				{
					yield return mss;
				}
			}
			yield break;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000D01E4 File Offset: 0x000CE3E4
		private int GetStartIndex(int position)
		{
			if (this.sortedStatements == null)
			{
				this.InitializeSortedStatements();
			}
			return this.GetStartIndexCore(position);
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000D01FC File Offset: 0x000CE3FC
		private bool TryGetOuterMostSpan(int position, out TextSpan outermostSpan)
		{
			outermostSpan = default(TextSpan);
			TextSpan span = default(TextSpan);
			foreach (KeyValuePair<ModuleTokenId, MethodDebugInfo> kv in this.dict)
			{
				foreach (SourceStatement s in kv.Value.Statements)
				{
					if (s.TextSpan.Contains(position) && s.TextSpan.Length > span.Length)
					{
						span = s.TextSpan;
					}
				}
			}
			outermostSpan = span;
			return span.Length > 0;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000D02C8 File Offset: 0x000CE4C8
		private int GetScopeSpanStartIndex(int position)
		{
			if (this.sortedStatements == null)
			{
				this.InitializeSortedStatements();
			}
			int index = this.GetStartIndexCore(position);
			MethodSourceStatement[] array = this.sortedStatements;
			if (index >= array.Length)
			{
				return -1;
			}
			while (index < array.Length && !array[index].Statement.TextSpan.Contains(position))
			{
				index--;
			}
			if (index >= array.Length)
			{
				return -1;
			}
			while (index < array.Length && array[index].Statement.TextSpan.Contains(position))
			{
				index++;
			}
			index--;
			TextSpan span = array[index].Statement.TextSpan;
			if (!span.Contains(position))
			{
				return -1;
			}
			while (index - 1 >= 0 && array[index - 1].Statement.TextSpan == span)
			{
				index--;
			}
			return index;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000D03A4 File Offset: 0x000CE5A4
		private int GetStartIndexCore(int position)
		{
			MethodSourceStatement[] array = this.sortedStatements;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				MethodSourceStatement mss = array[index];
				if (position < mss.Statement.TextSpan.Start)
				{
					hi = index - 1;
				}
				else if (position >= mss.Statement.TextSpan.End)
				{
					lo = index + 1;
				}
				else
				{
					if (index > 0 && array[index - 1].Statement.TextSpan.End == position)
					{
						return index - 1;
					}
					return index;
				}
			}
			if (hi < array.Length && array[hi].Statement.TextSpan.End == position)
			{
				return hi;
			}
			if (lo >= array.Length)
			{
				return -1;
			}
			return lo;
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000D0480 File Offset: 0x000CE680
		private void InitializeSortedStatements()
		{
			if (this.sortedStatements != null)
			{
				return;
			}
			List<MethodSourceStatement> list = new List<MethodSourceStatement>();
			foreach (KeyValuePair<ModuleTokenId, MethodDebugInfo> kv in this.dict)
			{
				MethodDebugInfo info = kv.Value;
				foreach (SourceStatement s in info.Statements)
				{
					list.Add(new MethodSourceStatement(info.Method, s));
				}
			}
			list.Sort(MethodDebugService.MethodSourceStatementComparer.Instance);
			this.sortedStatements = list.ToArray();
		}

		// Token: 0x0400142D RID: 5165
		private readonly Dictionary<ModuleTokenId, MethodDebugInfo> dict;

		// Token: 0x0400142E RID: 5166
		private readonly ITextSnapshot snapshot;

		// Token: 0x0400142F RID: 5167
		private readonly IModuleIdProvider moduleIdProvider;

		// Token: 0x04001430 RID: 5168
		private MethodSourceStatement[] sortedStatements;

		// Token: 0x04001431 RID: 5169
		[TupleElementNames(new string[]
		{
			"result",
			"textPosition",
			"options"
		})]
		private ValueTuple<IList<MethodSourceStatement>, int, FindByTextPositionOptions> resultFindByTextPosition;

		// Token: 0x02000C05 RID: 3077
		private sealed class MethodSourceStatementComparer : IComparer<MethodSourceStatement>
		{
			// Token: 0x06004ABA RID: 19130 RVA: 0x00110948 File Offset: 0x0010EB48
			public int Compare([AllowNull] MethodSourceStatement x, [AllowNull] MethodSourceStatement y)
			{
				TextSpan tsx = x.Statement.TextSpan;
				TextSpan tsy = y.Statement.TextSpan;
				int c = tsx.Start - tsy.Start;
				if (c != 0)
				{
					return c;
				}
				return tsx.End - tsy.End;
			}

			// Token: 0x040022F9 RID: 8953
			public static readonly MethodDebugService.MethodSourceStatementComparer Instance = new MethodDebugService.MethodSourceStatementComparer();
		}
	}
}
