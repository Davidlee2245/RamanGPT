using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005E6 RID: 1510
	internal sealed class BlockStructureCollection
	{
		// Token: 0x06002ED0 RID: 11984 RVA: 0x000BD4F8 File Offset: 0x000BB6F8
		public BlockStructureCollection(CodeBracesRange[] ranges)
		{
			if (ranges.Length == 0)
			{
				this.coll = SpanDataCollection<CodeBracesRange[]>.Empty;
				return;
			}
			BlockStructureCollection.Builder builder = new BlockStructureCollection.Builder(ranges);
			this.coll = new SpanDataCollection<CodeBracesRange[]>(builder.Build());
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000BD538 File Offset: 0x000BB738
		public void GetData(SnapshotSpan lineExtent, List<BlockStructureData> list)
		{
			foreach (SpanData<CodeBracesRange[]> spanData in this.coll.Find(lineExtent.Span))
			{
				if (spanData.Span.End != lineExtent.Start.Position)
				{
					foreach (CodeBracesRange info in spanData.Data)
					{
						BlockStructureData? data = this.CreateBlockStructureData(info, lineExtent.Snapshot);
						if (data != null)
						{
							list.Add(data.Value);
						}
					}
				}
			}
		}

		// Token: 0x06002ED2 RID: 11986 RVA: 0x000BD5F8 File Offset: 0x000BB7F8
		private BlockStructureData? CreateBlockStructureData(CodeBracesRange info, ITextSnapshot snapshot)
		{
			BlockStructureKind blockKind = BlockStructureCollection.GetBlockKind(info.Flags);
			if (blockKind == BlockStructureKind.None)
			{
				return null;
			}
			if (info.Right.End > snapshot.Length)
			{
				return null;
			}
			if (info.Left.End > info.Right.Start)
			{
				return null;
			}
			SnapshotSpan blockTop = new SnapshotSpan(snapshot, info.Left.Start, info.Left.Length);
			SnapshotSpan bottom = new SnapshotSpan(snapshot, info.Right.Start, info.Right.Length);
			return new BlockStructureData?(new BlockStructureData(blockTop, bottom, blockKind));
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000BD6C0 File Offset: 0x000BB8C0
		private static BlockStructureKind GetBlockKind(CodeBracesRangeFlags flags)
		{
			CodeBracesRangeFlags codeBracesRangeFlags = flags.ToBlockKind();
			if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Property)
			{
				if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Accessor)
				{
					if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Module)
					{
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Namespace)
						{
							return BlockStructureKind.Namespace;
						}
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Type)
						{
							return BlockStructureKind.Type;
						}
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Module)
						{
							return BlockStructureKind.Module;
						}
					}
					else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Interface)
					{
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_ValueType)
						{
							return BlockStructureKind.ValueType;
						}
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Interface)
						{
							return BlockStructureKind.Interface;
						}
					}
					else
					{
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Method)
						{
							return BlockStructureKind.Method;
						}
						if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Accessor)
						{
							return BlockStructureKind.Accessor;
						}
					}
				}
				else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Destructor)
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_AnonymousMethod)
					{
						return BlockStructureKind.AnonymousMethod;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Constructor)
					{
						return BlockStructureKind.Constructor;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Destructor)
					{
						return BlockStructureKind.Destructor;
					}
				}
				else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Conditional)
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Operator)
					{
						return BlockStructureKind.Operator;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Conditional)
					{
						return BlockStructureKind.Conditional;
					}
				}
				else
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Loop)
					{
						return BlockStructureKind.Loop;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Property)
					{
						return BlockStructureKind.Property;
					}
				}
			}
			else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Lock)
			{
				if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Catch)
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Event)
					{
						return BlockStructureKind.Event;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Try)
					{
						return BlockStructureKind.Try;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Catch)
					{
						return BlockStructureKind.Catch;
					}
				}
				else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Finally)
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Filter)
					{
						return BlockStructureKind.Filter;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Finally)
					{
						return BlockStructureKind.Finally;
					}
				}
				else
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Fault)
					{
						return BlockStructureKind.Fault;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Lock)
					{
						return BlockStructureKind.Lock;
					}
				}
			}
			else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Case)
			{
				if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Fixed)
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Using)
					{
						return BlockStructureKind.Using;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Fixed)
					{
						return BlockStructureKind.Fixed;
					}
				}
				else
				{
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Switch)
					{
						return BlockStructureKind.Switch;
					}
					if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Case)
					{
						return BlockStructureKind.Case;
					}
				}
			}
			else if (codeBracesRangeFlags <= CodeBracesRangeFlags.BlockKind_Other)
			{
				if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_LocalFunction)
				{
					return BlockStructureKind.LocalFunction;
				}
				if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Other)
				{
					return BlockStructureKind.Other;
				}
			}
			else
			{
				if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Xml)
				{
					return BlockStructureKind.Xml;
				}
				if (codeBracesRangeFlags == CodeBracesRangeFlags.BlockKind_Xaml)
				{
					return BlockStructureKind.Xaml;
				}
			}
			return BlockStructureKind.None;
		}

		// Token: 0x040011EC RID: 4588
		public static readonly BlockStructureCollection Empty = new BlockStructureCollection(Array.Empty<CodeBracesRange>());

		// Token: 0x040011ED RID: 4589
		private readonly SpanDataCollection<CodeBracesRange[]> coll;

		// Token: 0x02000BA0 RID: 2976
		private readonly struct Builder
		{
			// Token: 0x0600491E RID: 18718 RVA: 0x0010BE90 File Offset: 0x0010A090
			public Builder(CodeBracesRange[] ranges)
			{
				this.infos = new List<SpanData<CodeBracesRange[]>>();
				this.list = new List<CodeBracesRange>();
				this.listStack = new Stack<CodeBracesRange[]>();
				Array.Sort<CodeBracesRange>(ranges, BlockStructureCollection.Builder.Sorter.Instance);
				foreach (CodeBracesRange curr in ranges)
				{
					if (curr.Flags.IsBlock())
					{
						this.Close(curr.Left.Start);
						this.Add(curr);
					}
				}
				this.Close(int.MaxValue);
				int write = 0;
				for (int read = 0; read < this.infos.Count; read++)
				{
					SpanData<CodeBracesRange[]> info = this.infos[read];
					if (info.Span.Length != 0)
					{
						if (read != write)
						{
							this.infos[write] = info;
						}
						write++;
					}
				}
				if (write != this.infos.Count)
				{
					this.infos.RemoveRange(write, this.infos.Count - write);
				}
			}

			// Token: 0x0600491F RID: 18719 RVA: 0x0010BF90 File Offset: 0x0010A190
			private void Add(CodeBracesRange curr)
			{
				this.list.Add(curr);
				this.listStack.Push(this.list.ToArray());
				this.infos.Add(new SpanData<CodeBracesRange[]>(new Span(curr.Left.Start, 0), this.listStack.Peek()));
			}

			// Token: 0x06004920 RID: 18720 RVA: 0x0010BFF0 File Offset: 0x0010A1F0
			private void Close(int pos)
			{
				while (this.list.Count > 0)
				{
					int index = this.list.Count - 1;
					CodeBracesRange last = this.list[index];
					if (last.Right.End > pos)
					{
						SpanData<CodeBracesRange[]> tmp = this.infos[this.infos.Count - 1];
						this.infos[this.infos.Count - 1] = new SpanData<CodeBracesRange[]>(Span.FromBounds(tmp.Span.Start, Math.Min(pos, last.Right.End)), tmp.Data);
						return;
					}
					SpanData<CodeBracesRange[]> tmp2 = this.infos[this.infos.Count - 1];
					this.infos[this.infos.Count - 1] = new SpanData<CodeBracesRange[]>(Span.FromBounds(tmp2.Span.Start, last.Right.End), tmp2.Data);
					this.list.RemoveAt(index);
					this.listStack.Pop();
					if (this.list.Count > 0)
					{
						this.infos.Add(new SpanData<CodeBracesRange[]>(new Span(last.Right.End, 0), this.listStack.Peek()));
					}
				}
			}

			// Token: 0x06004921 RID: 18721 RVA: 0x0010C168 File Offset: 0x0010A368
			public SpanData<CodeBracesRange[]>[] Build()
			{
				return this.infos.ToArray();
			}

			// Token: 0x040021BC RID: 8636
			private readonly List<SpanData<CodeBracesRange[]>> infos;

			// Token: 0x040021BD RID: 8637
			private readonly List<CodeBracesRange> list;

			// Token: 0x040021BE RID: 8638
			private readonly Stack<CodeBracesRange[]> listStack;

			// Token: 0x02000C9A RID: 3226
			private sealed class Sorter : IComparer<CodeBracesRange>
			{
				// Token: 0x06004D79 RID: 19833 RVA: 0x00116364 File Offset: 0x00114564
				public int Compare([AllowNull] CodeBracesRange x, [AllowNull] CodeBracesRange y)
				{
					int c = x.Left.Start - y.Left.Start;
					if (c != 0)
					{
						return c;
					}
					return y.Left.End - x.Left.End;
				}

				// Token: 0x04002490 RID: 9360
				public static readonly BlockStructureCollection.Builder.Sorter Instance = new BlockStructureCollection.Builder.Sorter();
			}
		}
	}
}
