using System;
using System.Collections;
using System.Collections.Generic;
using System.Xaml;
using MS.Internal.Xaml.Context;
using MS.Internal.Xaml.Parser;

namespace MS.Internal.Xaml
{
	// Token: 0x020000B8 RID: 184
	internal class NodeStreamSorter : IEnumerator<XamlNode>, IEnumerator, IDisposable
	{
		// Token: 0x060007BD RID: 1981 RVA: 0x00034094 File Offset: 0x00032E94
		private void InitializeObjectFrameStack()
		{
			if (this._seenStack.Count == 0)
			{
				this._seenStack.Add(new NodeStreamSorter.SeenCtorDirectiveFlags());
			}
			this._seenStack[0].SeenInstancingProperty = false;
			this._seenStack[0].SeenOutOfOrderCtorDirective = false;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000340E4 File Offset: 0x00032EE4
		private void StartObjectFrame()
		{
			this._startObjectDepth++;
			if (this._seenStack.Count <= this._startObjectDepth)
			{
				this._seenStack.Add(new NodeStreamSorter.SeenCtorDirectiveFlags());
			}
			this._seenStack[this._startObjectDepth].SeenInstancingProperty = false;
			this._seenStack[this._startObjectDepth].SeenOutOfOrderCtorDirective = false;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00034150 File Offset: 0x00032F50
		private void EndObjectFrame()
		{
			this._startObjectDepth--;
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00034160 File Offset: 0x00032F60
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00034178 File Offset: 0x00032F78
		private bool HaveSeenInstancingProperty
		{
			get
			{
				return this._seenStack[this._startObjectDepth].SeenInstancingProperty;
			}
			set
			{
				this._seenStack[this._startObjectDepth].SeenInstancingProperty = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00034191 File Offset: 0x00032F91
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x000341A9 File Offset: 0x00032FA9
		private bool HaveSeenOutOfOrderCtorDirective
		{
			get
			{
				return this._seenStack[this._startObjectDepth].SeenOutOfOrderCtorDirective;
			}
			set
			{
				this._seenStack[this._startObjectDepth].SeenOutOfOrderCtorDirective = value;
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000341C4 File Offset: 0x00032FC4
		public NodeStreamSorter(XamlParserContext context, XamlPullParser parser, XamlXmlReaderSettings settings, Dictionary<string, string> xmlnsDictionary)
		{
			this._context = context;
			this._settings = settings;
			this._source = parser.Parse().GetEnumerator();
			this._xmlnsDictionary = xmlnsDictionary;
			this._buffer = new Queue<XamlNode>();
			this._sortingInfoArray = null;
			this.StartNewNodeStreamWithSettingsPreamble();
			this.ReadAheadAndSortCtorProperties();
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00034227 File Offset: 0x00033027
		public XamlNode Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0003422F File Offset: 0x0003302F
		object IEnumerator.Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0003423C File Offset: 0x0003303C
		public bool MoveNext()
		{
			for (;;)
			{
				if (this._buffer.Count > 0)
				{
					this._current = this._buffer.Dequeue();
				}
				else
				{
					if (!this._source.MoveNext())
					{
						break;
					}
					this._current = this._source.Current;
					if (this._current.NodeType == XamlNodeType.StartObject)
					{
						this._buffer.Enqueue(this._current);
						this.ReadAheadAndSortCtorProperties();
						this._current = this._buffer.Dequeue();
					}
				}
				if (!this._current.IsEndOfAttributes)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0001F206 File Offset: 0x0001E006
		public void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000342D1 File Offset: 0x000330D1
		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000342DC File Offset: 0x000330DC
		private void StartNewNodeStreamWithSettingsPreamble()
		{
			bool flag = false;
			while (!flag)
			{
				this._source.MoveNext();
				XamlNode item = this._source.Current;
				XamlNodeType nodeType = item.NodeType;
				if (nodeType != XamlNodeType.None)
				{
					if (nodeType != XamlNodeType.StartObject)
					{
						if (nodeType == XamlNodeType.NamespaceDeclaration)
						{
							this._buffer.Enqueue(item);
						}
					}
					else
					{
						flag = true;
						this.EnqueueInitialExtraXmlNses();
						this._buffer.Enqueue(item);
						this.EnqueueInitialXmlState();
					}
				}
				else if (item.IsLineInfo)
				{
					this._buffer.Enqueue(item);
				}
			}
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0003435C File Offset: 0x0003315C
		private void EnqueueInitialExtraXmlNses()
		{
			if (this._xmlnsDictionary != null)
			{
				foreach (string text in this._xmlnsDictionary.Keys)
				{
					if (this._context.FindNamespaceByPrefixInParseStack(text) == null)
					{
						string ns = this._xmlnsDictionary[text];
						XamlNode item = new XamlNode(XamlNodeType.NamespaceDeclaration, new NamespaceDeclaration(ns, text));
						this._buffer.Enqueue(item);
					}
				}
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000343EC File Offset: 0x000331EC
		private void EnqueueInitialXmlState()
		{
			this._context.FindNamespaceByPrefix("xml");
			XamlSchemaContext schemaContext = this._context.SchemaContext;
			if (this._settings.XmlSpacePreserve)
			{
				this.EnqueueOneXmlDirectiveProperty(XamlLanguage.Space, "preserve");
			}
			if (!string.IsNullOrEmpty(this._settings.XmlLang))
			{
				this.EnqueueOneXmlDirectiveProperty(XamlLanguage.Lang, this._settings.XmlLang);
			}
			if (this._settings.BaseUri != null)
			{
				this.EnqueueOneXmlDirectiveProperty(XamlLanguage.Base, this._settings.BaseUri.ToString());
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0003448C File Offset: 0x0003328C
		private void EnqueueOneXmlDirectiveProperty(XamlMember xmlDirectiveProperty, string textValue)
		{
			XamlNode item = new XamlNode(XamlNodeType.StartMember, xmlDirectiveProperty);
			this._buffer.Enqueue(item);
			XamlNode item2 = new XamlNode(XamlNodeType.Value, textValue);
			this._buffer.Enqueue(item2);
			this._buffer.Enqueue(new XamlNode(XamlNodeType.EndMember));
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x000344D4 File Offset: 0x000332D4
		private void ReadAheadAndSortCtorProperties()
		{
			this.InitializeObjectFrameStack();
			this._moveList = null;
			this.ReadAheadToEndObjectOrFirstPropertyElement();
			if (this._moveList != null)
			{
				this.SortContentsOfReadAheadBuffer();
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x000344F7 File Offset: 0x000332F7
		private void ReadAheadToEndObjectOrFirstPropertyElement()
		{
			this.ReadAheadToEndOfAttributes();
			this.ReadAheadToFirstInstancingProperty();
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00034508 File Offset: 0x00033308
		private void ReadAheadToEndOfAttributes()
		{
			int num = 0;
			bool flag = false;
			while (this._source.MoveNext())
			{
				XamlNode xamlNode = this._source.Current;
				switch (xamlNode.NodeType)
				{
				case XamlNodeType.None:
					if (xamlNode.IsEndOfAttributes && num == 0)
					{
						flag = true;
					}
					break;
				case XamlNodeType.StartObject:
					this.StartObjectFrame();
					break;
				case XamlNodeType.EndObject:
					this.EndObjectFrame();
					if (num == 0)
					{
						flag = true;
					}
					break;
				case XamlNodeType.StartMember:
					num++;
					if (!this.HaveSeenOutOfOrderCtorDirective)
					{
						this.CheckForOutOfOrderCtorDirectives(xamlNode);
					}
					break;
				case XamlNodeType.EndMember:
					num--;
					break;
				}
				this._buffer.Enqueue(xamlNode);
				if (flag)
				{
					return;
				}
			}
			throw new InvalidOperationException("premature end of stream before EoA");
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000345B8 File Offset: 0x000333B8
		private void ReadAheadToFirstInstancingProperty()
		{
			int num = 0;
			bool flag = false;
			while (this._source.MoveNext())
			{
				XamlNode xamlNode = this._source.Current;
				switch (xamlNode.NodeType)
				{
				case XamlNodeType.EndObject:
					if (num == 0)
					{
						flag = true;
					}
					break;
				case XamlNodeType.StartMember:
					num++;
					if (this.CheckForOutOfOrderCtorDirectives(xamlNode) && num == 1)
					{
						flag = true;
					}
					break;
				case XamlNodeType.EndMember:
					num--;
					break;
				}
				this._buffer.Enqueue(xamlNode);
				if (flag)
				{
					return;
				}
			}
			throw new InvalidOperationException("premature end of stream after EoA");
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x0003463C File Offset: 0x0003343C
		private bool CheckForOutOfOrderCtorDirectives(XamlNode node)
		{
			XamlMember member = node.Member;
			bool result = false;
			if (this.IsCtorDirective(member))
			{
				if (this.HaveSeenInstancingProperty)
				{
					this.HaveSeenOutOfOrderCtorDirective = true;
					if (this._moveList == null)
					{
						this._moveList = new List<int>();
					}
					this._moveList.Add(this._buffer.Count);
				}
			}
			else if (!member.IsDirective || !(member == XamlLanguage.Key))
			{
				this.HaveSeenInstancingProperty = true;
				result = true;
			}
			return result;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x000346B8 File Offset: 0x000334B8
		private bool IsCtorDirective(XamlMember member)
		{
			return member.IsDirective && (member == XamlLanguage.Initialization || member == XamlLanguage.PositionalParameters || member == XamlLanguage.FactoryMethod || member == XamlLanguage.Arguments || member == XamlLanguage.TypeArguments || member == XamlLanguage.Base);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00034720 File Offset: 0x00033520
		private bool IsInstancingMember(XamlMember member)
		{
			return !this.IsCtorDirective(member) && (!member.IsDirective || !(member == XamlLanguage.Key));
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00034745 File Offset: 0x00033545
		private void SortContentsOfReadAheadBuffer()
		{
			this.BuildSortingBuffer();
			this.MoveList_Process();
			this.ReloadSortedBuffer();
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0003475C File Offset: 0x0003355C
		private void BuildSortingBuffer()
		{
			this._originalNodesInOrder = this._buffer.ToArray();
			this._buffer.Clear();
			this._sortingInfoArray = new NodeStreamSorter.ReorderInfo[this._originalNodesInOrder.Length];
			int num = 0;
			NodeStreamSorter.ReorderInfo reorderInfo = default(NodeStreamSorter.ReorderInfo);
			for (int i = 0; i < this._originalNodesInOrder.Length; i++)
			{
				reorderInfo.Depth = num;
				reorderInfo.OriginalOrderIndex = i;
				reorderInfo.XamlNodeType = this._originalNodesInOrder[i].NodeType;
				switch (reorderInfo.XamlNodeType)
				{
				case XamlNodeType.StartObject:
				case XamlNodeType.GetObject:
					num = (reorderInfo.Depth = num + 1);
					break;
				case XamlNodeType.EndObject:
					reorderInfo.Depth = num--;
					break;
				}
				this._sortingInfoArray[i] = reorderInfo;
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00034838 File Offset: 0x00033638
		private void ReloadSortedBuffer()
		{
			for (int i = 0; i < this._sortingInfoArray.Length; i++)
			{
				int originalOrderIndex = this._sortingInfoArray[i].OriginalOrderIndex;
				this._buffer.Enqueue(this._originalNodesInOrder[originalOrderIndex]);
			}
			this._sortingInfoArray = null;
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x00034888 File Offset: 0x00033688
		private void MoveList_Process()
		{
			int start;
			int searchDepth;
			while (this.MoveList_RemoveStartMemberIndexWithGreatestDepth(out start, out searchDepth))
			{
				int start2;
				int start3;
				if (this.BackupTo(start, XamlNodeType.StartObject, searchDepth, out start2) && this.AdvanceTo(start2, XamlNodeType.StartMember, searchDepth, out start3))
				{
					this.SortMembers(start3);
				}
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000348C4 File Offset: 0x000336C4
		private bool MoveList_RemoveStartMemberIndexWithGreatestDepth(out int deepestCtorIdx, out int deepestDepth)
		{
			deepestDepth = -1;
			deepestCtorIdx = -1;
			int index = -1;
			if (this._moveList.Count == 0)
			{
				return false;
			}
			for (int i = 0; i < this._moveList.Count; i++)
			{
				int num = this._moveList[i];
				if (this._sortingInfoArray[num].Depth > deepestDepth)
				{
					deepestDepth = this._sortingInfoArray[num].Depth;
					deepestCtorIdx = num;
					index = i;
				}
			}
			this._moveList.RemoveAt(index);
			return true;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00034948 File Offset: 0x00033748
		private void SortMembers(int start)
		{
			int depth = this._sortingInfoArray[start].Depth;
			int num = start;
			int num2;
			int num3;
			while (num < this._sortingInfoArray.Length && this._sortingInfoArray[num].XamlNodeType == XamlNodeType.StartMember && this.AdvanceToNextInstancingMember(num, depth, out num2) && this.AdvanceToNextCtorDirective(num2, depth, out num3))
			{
				int num4 = this.AdvanceOverNoninstancingDirectives(num3, depth);
				this.SwapRanges(num2, num3, num3 + num4);
				num = num3 + num4;
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000349C0 File Offset: 0x000337C0
		private bool AdvanceToNextInstancingMember(int current, int depth, out int end)
		{
			end = current;
			int originalOrderIndex = this._sortingInfoArray[current].OriginalOrderIndex;
			XamlMember member = this._originalNodesInOrder[originalOrderIndex].Member;
			while (!this.IsInstancingMember(member))
			{
				if (!this.AdvanceTo(current, XamlNodeType.StartMember, depth, out end))
				{
					return false;
				}
				current = end;
				originalOrderIndex = this._sortingInfoArray[current].OriginalOrderIndex;
				member = this._originalNodesInOrder[originalOrderIndex].Member;
			}
			return true;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00034A38 File Offset: 0x00033838
		private bool AdvanceToNextCtorDirective(int current, int depth, out int end)
		{
			end = current;
			int originalOrderIndex = this._sortingInfoArray[current].OriginalOrderIndex;
			XamlMember member = this._originalNodesInOrder[originalOrderIndex].Member;
			while (!this.IsCtorDirective(member))
			{
				if (!this.AdvanceTo(current, XamlNodeType.StartMember, depth, out end))
				{
					return false;
				}
				current = end;
				originalOrderIndex = this._sortingInfoArray[current].OriginalOrderIndex;
				member = this._originalNodesInOrder[originalOrderIndex].Member;
			}
			return true;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00034AB0 File Offset: 0x000338B0
		private int AdvanceOverNoninstancingDirectives(int start, int depth)
		{
			int num = start;
			int num2 = num;
			int originalOrderIndex = this._sortingInfoArray[num].OriginalOrderIndex;
			XamlMember member = this._originalNodesInOrder[originalOrderIndex].Member;
			while (!this.IsInstancingMember(member))
			{
				if (!this.AdvanceTo(num, XamlNodeType.StartMember, depth, out num2) && this.AdvanceTo(num, XamlNodeType.EndObject, depth, out num2))
				{
					return num2 - start;
				}
				num = num2;
				originalOrderIndex = this._sortingInfoArray[num].OriginalOrderIndex;
				member = this._originalNodesInOrder[originalOrderIndex].Member;
			}
			return num2 - start;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00034B38 File Offset: 0x00033938
		private void SwapRanges(int beginning, int middle, int end)
		{
			int num = middle - beginning;
			int num2 = end - middle;
			NodeStreamSorter.ReorderInfo[] array = new NodeStreamSorter.ReorderInfo[num];
			Array.Copy(this._sortingInfoArray, beginning, array, 0, num);
			Array.Copy(this._sortingInfoArray, middle, this._sortingInfoArray, beginning, num2);
			Array.Copy(array, 0, this._sortingInfoArray, beginning + num2, num);
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00034B88 File Offset: 0x00033988
		private bool AdvanceTo(int start, XamlNodeType nodeType, int searchDepth, out int end)
		{
			for (int i = start + 1; i < this._sortingInfoArray.Length; i++)
			{
				XamlNodeType xamlNodeType = this._sortingInfoArray[i].XamlNodeType;
				int depth = this._sortingInfoArray[i].Depth;
				if (depth == searchDepth)
				{
					if (xamlNodeType == nodeType)
					{
						end = i;
						return true;
					}
				}
				else if (depth < searchDepth)
				{
					end = i;
					return false;
				}
			}
			end = this._sortingInfoArray.Length;
			return false;
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00034BF4 File Offset: 0x000339F4
		private bool BackupTo(int start, XamlNodeType nodeType, int searchDepth, out int end)
		{
			for (int i = start - 1; i >= 0; i--)
			{
				XamlNodeType xamlNodeType = this._sortingInfoArray[i].XamlNodeType;
				int depth = this._sortingInfoArray[i].Depth;
				if (depth == searchDepth)
				{
					if (xamlNodeType == nodeType)
					{
						end = i;
						return true;
					}
					if (depth < searchDepth)
					{
						end = i;
						return false;
					}
				}
			}
			end = 0;
			return false;
		}

		// Token: 0x040003CE RID: 974
		private XamlParserContext _context;

		// Token: 0x040003CF RID: 975
		private XamlXmlReaderSettings _settings;

		// Token: 0x040003D0 RID: 976
		private IEnumerator<XamlNode> _source;

		// Token: 0x040003D1 RID: 977
		private Queue<XamlNode> _buffer;

		// Token: 0x040003D2 RID: 978
		private XamlNode _current;

		// Token: 0x040003D3 RID: 979
		private NodeStreamSorter.ReorderInfo[] _sortingInfoArray;

		// Token: 0x040003D4 RID: 980
		private XamlNode[] _originalNodesInOrder;

		// Token: 0x040003D5 RID: 981
		private Dictionary<string, string> _xmlnsDictionary;

		// Token: 0x040003D6 RID: 982
		private List<NodeStreamSorter.SeenCtorDirectiveFlags> _seenStack = new List<NodeStreamSorter.SeenCtorDirectiveFlags>();

		// Token: 0x040003D7 RID: 983
		private int _startObjectDepth;

		// Token: 0x040003D8 RID: 984
		private List<int> _moveList;

		// Token: 0x02000138 RID: 312
		private class SeenCtorDirectiveFlags
		{
			// Token: 0x040005C2 RID: 1474
			public bool SeenInstancingProperty;

			// Token: 0x040005C3 RID: 1475
			public bool SeenOutOfOrderCtorDirective;
		}

		// Token: 0x02000139 RID: 313
		private struct ReorderInfo
		{
			// Token: 0x17000398 RID: 920
			// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0004506C File Offset: 0x00043E6C
			// (set) Token: 0x06000D55 RID: 3413 RVA: 0x00045074 File Offset: 0x00043E74
			public int Depth { readonly get; set; }

			// Token: 0x17000399 RID: 921
			// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0004507D File Offset: 0x00043E7D
			// (set) Token: 0x06000D57 RID: 3415 RVA: 0x00045085 File Offset: 0x00043E85
			public int OriginalOrderIndex { readonly get; set; }

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0004508E File Offset: 0x00043E8E
			// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00045096 File Offset: 0x00043E96
			public XamlNodeType XamlNodeType { readonly get; set; }
		}
	}
}
