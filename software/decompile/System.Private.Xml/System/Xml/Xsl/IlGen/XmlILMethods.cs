using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000554 RID: 1364
	internal static class XmlILMethods
	{
		// Token: 0x06003767 RID: 14183 RVA: 0x0017643C File Offset: 0x0017503C
		public static MethodInfo GetMethod(Type className, string methName)
		{
			return className.GetMethod(methName);
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x00176454 File Offset: 0x00175054
		public static MethodInfo GetMethod(Type className, string methName, params Type[] args)
		{
			return className.GetMethod(methName, args);
		}

		// Token: 0x04001E2E RID: 7726
		public static readonly MethodInfo AncCreate = XmlILMethods.GetMethod(typeof(AncestorIterator), "Create");

		// Token: 0x04001E2F RID: 7727
		public static readonly MethodInfo AncNext = XmlILMethods.GetMethod(typeof(AncestorIterator), "MoveNext");

		// Token: 0x04001E30 RID: 7728
		public static readonly MethodInfo AncDOCreate = XmlILMethods.GetMethod(typeof(AncestorDocOrderIterator), "Create");

		// Token: 0x04001E31 RID: 7729
		public static readonly MethodInfo AncDONext = XmlILMethods.GetMethod(typeof(AncestorDocOrderIterator), "MoveNext");

		// Token: 0x04001E32 RID: 7730
		public static readonly MethodInfo AttrContentCreate = XmlILMethods.GetMethod(typeof(AttributeContentIterator), "Create");

		// Token: 0x04001E33 RID: 7731
		public static readonly MethodInfo AttrContentNext = XmlILMethods.GetMethod(typeof(AttributeContentIterator), "MoveNext");

		// Token: 0x04001E34 RID: 7732
		public static readonly MethodInfo AttrCreate = XmlILMethods.GetMethod(typeof(AttributeIterator), "Create");

		// Token: 0x04001E35 RID: 7733
		public static readonly MethodInfo AttrNext = XmlILMethods.GetMethod(typeof(AttributeIterator), "MoveNext");

		// Token: 0x04001E36 RID: 7734
		public static readonly MethodInfo ContentCreate = XmlILMethods.GetMethod(typeof(ContentIterator), "Create");

		// Token: 0x04001E37 RID: 7735
		public static readonly MethodInfo ContentNext = XmlILMethods.GetMethod(typeof(ContentIterator), "MoveNext");

		// Token: 0x04001E38 RID: 7736
		public static readonly MethodInfo ContentMergeCreate = XmlILMethods.GetMethod(typeof(ContentMergeIterator), "Create");

		// Token: 0x04001E39 RID: 7737
		public static readonly MethodInfo ContentMergeNext = XmlILMethods.GetMethod(typeof(ContentMergeIterator), "MoveNext");

		// Token: 0x04001E3A RID: 7738
		public static readonly MethodInfo DescCreate = XmlILMethods.GetMethod(typeof(DescendantIterator), "Create");

		// Token: 0x04001E3B RID: 7739
		public static readonly MethodInfo DescNext = XmlILMethods.GetMethod(typeof(DescendantIterator), "MoveNext");

		// Token: 0x04001E3C RID: 7740
		public static readonly MethodInfo DescMergeCreate = XmlILMethods.GetMethod(typeof(DescendantMergeIterator), "Create");

		// Token: 0x04001E3D RID: 7741
		public static readonly MethodInfo DescMergeNext = XmlILMethods.GetMethod(typeof(DescendantMergeIterator), "MoveNext");

		// Token: 0x04001E3E RID: 7742
		public static readonly MethodInfo DiffCreate = XmlILMethods.GetMethod(typeof(DifferenceIterator), "Create");

		// Token: 0x04001E3F RID: 7743
		public static readonly MethodInfo DiffNext = XmlILMethods.GetMethod(typeof(DifferenceIterator), "MoveNext");

		// Token: 0x04001E40 RID: 7744
		public static readonly MethodInfo DodMergeCreate = XmlILMethods.GetMethod(typeof(DodSequenceMerge), "Create");

		// Token: 0x04001E41 RID: 7745
		public static readonly MethodInfo DodMergeAdd = XmlILMethods.GetMethod(typeof(DodSequenceMerge), "AddSequence");

		// Token: 0x04001E42 RID: 7746
		public static readonly MethodInfo DodMergeSeq = XmlILMethods.GetMethod(typeof(DodSequenceMerge), "MergeSequences");

		// Token: 0x04001E43 RID: 7747
		public static readonly MethodInfo ElemContentCreate = XmlILMethods.GetMethod(typeof(ElementContentIterator), "Create");

		// Token: 0x04001E44 RID: 7748
		public static readonly MethodInfo ElemContentNext = XmlILMethods.GetMethod(typeof(ElementContentIterator), "MoveNext");

		// Token: 0x04001E45 RID: 7749
		public static readonly MethodInfo FollSibCreate = XmlILMethods.GetMethod(typeof(FollowingSiblingIterator), "Create");

		// Token: 0x04001E46 RID: 7750
		public static readonly MethodInfo FollSibNext = XmlILMethods.GetMethod(typeof(FollowingSiblingIterator), "MoveNext");

		// Token: 0x04001E47 RID: 7751
		public static readonly MethodInfo FollSibMergeCreate = XmlILMethods.GetMethod(typeof(FollowingSiblingMergeIterator), "Create");

		// Token: 0x04001E48 RID: 7752
		public static readonly MethodInfo FollSibMergeNext = XmlILMethods.GetMethod(typeof(FollowingSiblingMergeIterator), "MoveNext");

		// Token: 0x04001E49 RID: 7753
		public static readonly MethodInfo IdCreate = XmlILMethods.GetMethod(typeof(IdIterator), "Create");

		// Token: 0x04001E4A RID: 7754
		public static readonly MethodInfo IdNext = XmlILMethods.GetMethod(typeof(IdIterator), "MoveNext");

		// Token: 0x04001E4B RID: 7755
		public static readonly MethodInfo InterCreate = XmlILMethods.GetMethod(typeof(IntersectIterator), "Create");

		// Token: 0x04001E4C RID: 7756
		public static readonly MethodInfo InterNext = XmlILMethods.GetMethod(typeof(IntersectIterator), "MoveNext");

		// Token: 0x04001E4D RID: 7757
		public static readonly MethodInfo KindContentCreate = XmlILMethods.GetMethod(typeof(NodeKindContentIterator), "Create");

		// Token: 0x04001E4E RID: 7758
		public static readonly MethodInfo KindContentNext = XmlILMethods.GetMethod(typeof(NodeKindContentIterator), "MoveNext");

		// Token: 0x04001E4F RID: 7759
		public static readonly MethodInfo NmspCreate = XmlILMethods.GetMethod(typeof(NamespaceIterator), "Create");

		// Token: 0x04001E50 RID: 7760
		public static readonly MethodInfo NmspNext = XmlILMethods.GetMethod(typeof(NamespaceIterator), "MoveNext");

		// Token: 0x04001E51 RID: 7761
		public static readonly MethodInfo NodeRangeCreate = XmlILMethods.GetMethod(typeof(NodeRangeIterator), "Create");

		// Token: 0x04001E52 RID: 7762
		public static readonly MethodInfo NodeRangeNext = XmlILMethods.GetMethod(typeof(NodeRangeIterator), "MoveNext");

		// Token: 0x04001E53 RID: 7763
		public static readonly MethodInfo ParentCreate = XmlILMethods.GetMethod(typeof(ParentIterator), "Create");

		// Token: 0x04001E54 RID: 7764
		public static readonly MethodInfo ParentNext = XmlILMethods.GetMethod(typeof(ParentIterator), "MoveNext");

		// Token: 0x04001E55 RID: 7765
		public static readonly MethodInfo PrecCreate = XmlILMethods.GetMethod(typeof(PrecedingIterator), "Create");

		// Token: 0x04001E56 RID: 7766
		public static readonly MethodInfo PrecNext = XmlILMethods.GetMethod(typeof(PrecedingIterator), "MoveNext");

		// Token: 0x04001E57 RID: 7767
		public static readonly MethodInfo PreSibCreate = XmlILMethods.GetMethod(typeof(PrecedingSiblingIterator), "Create");

		// Token: 0x04001E58 RID: 7768
		public static readonly MethodInfo PreSibNext = XmlILMethods.GetMethod(typeof(PrecedingSiblingIterator), "MoveNext");

		// Token: 0x04001E59 RID: 7769
		public static readonly MethodInfo PreSibDOCreate = XmlILMethods.GetMethod(typeof(PrecedingSiblingDocOrderIterator), "Create");

		// Token: 0x04001E5A RID: 7770
		public static readonly MethodInfo PreSibDONext = XmlILMethods.GetMethod(typeof(PrecedingSiblingDocOrderIterator), "MoveNext");

		// Token: 0x04001E5B RID: 7771
		public static readonly MethodInfo SortKeyCreate = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "Create");

		// Token: 0x04001E5C RID: 7772
		public static readonly MethodInfo SortKeyDateTime = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddDateTimeSortKey");

		// Token: 0x04001E5D RID: 7773
		public static readonly MethodInfo SortKeyDecimal = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddDecimalSortKey");

		// Token: 0x04001E5E RID: 7774
		public static readonly MethodInfo SortKeyDouble = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddDoubleSortKey");

		// Token: 0x04001E5F RID: 7775
		public static readonly MethodInfo SortKeyEmpty = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddEmptySortKey");

		// Token: 0x04001E60 RID: 7776
		public static readonly MethodInfo SortKeyFinish = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "FinishSortKeys");

		// Token: 0x04001E61 RID: 7777
		public static readonly MethodInfo SortKeyInt = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddIntSortKey");

		// Token: 0x04001E62 RID: 7778
		public static readonly MethodInfo SortKeyInteger = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddIntegerSortKey");

		// Token: 0x04001E63 RID: 7779
		public static readonly MethodInfo SortKeyKeys = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "get_Keys");

		// Token: 0x04001E64 RID: 7780
		public static readonly MethodInfo SortKeyString = XmlILMethods.GetMethod(typeof(XmlSortKeyAccumulator), "AddStringSortKey");

		// Token: 0x04001E65 RID: 7781
		public static readonly MethodInfo UnionCreate = XmlILMethods.GetMethod(typeof(UnionIterator), "Create");

		// Token: 0x04001E66 RID: 7782
		public static readonly MethodInfo UnionNext = XmlILMethods.GetMethod(typeof(UnionIterator), "MoveNext");

		// Token: 0x04001E67 RID: 7783
		public static readonly MethodInfo XPFollCreate = XmlILMethods.GetMethod(typeof(XPathFollowingIterator), "Create");

		// Token: 0x04001E68 RID: 7784
		public static readonly MethodInfo XPFollNext = XmlILMethods.GetMethod(typeof(XPathFollowingIterator), "MoveNext");

		// Token: 0x04001E69 RID: 7785
		public static readonly MethodInfo XPFollMergeCreate = XmlILMethods.GetMethod(typeof(XPathFollowingMergeIterator), "Create");

		// Token: 0x04001E6A RID: 7786
		public static readonly MethodInfo XPFollMergeNext = XmlILMethods.GetMethod(typeof(XPathFollowingMergeIterator), "MoveNext");

		// Token: 0x04001E6B RID: 7787
		public static readonly MethodInfo XPPrecCreate = XmlILMethods.GetMethod(typeof(XPathPrecedingIterator), "Create");

		// Token: 0x04001E6C RID: 7788
		public static readonly MethodInfo XPPrecNext = XmlILMethods.GetMethod(typeof(XPathPrecedingIterator), "MoveNext");

		// Token: 0x04001E6D RID: 7789
		public static readonly MethodInfo XPPrecDOCreate = XmlILMethods.GetMethod(typeof(XPathPrecedingDocOrderIterator), "Create");

		// Token: 0x04001E6E RID: 7790
		public static readonly MethodInfo XPPrecDONext = XmlILMethods.GetMethod(typeof(XPathPrecedingDocOrderIterator), "MoveNext");

		// Token: 0x04001E6F RID: 7791
		public static readonly MethodInfo XPPrecMergeCreate = XmlILMethods.GetMethod(typeof(XPathPrecedingMergeIterator), "Create");

		// Token: 0x04001E70 RID: 7792
		public static readonly MethodInfo XPPrecMergeNext = XmlILMethods.GetMethod(typeof(XPathPrecedingMergeIterator), "MoveNext");

		// Token: 0x04001E71 RID: 7793
		public static readonly MethodInfo AddNewIndex = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "AddNewIndex");

		// Token: 0x04001E72 RID: 7794
		public static readonly MethodInfo ChangeTypeXsltArg = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ChangeTypeXsltArgument", new Type[]
		{
			typeof(int),
			typeof(object),
			typeof(Type)
		});

		// Token: 0x04001E73 RID: 7795
		public static readonly MethodInfo ChangeTypeXsltResult = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ChangeTypeXsltResult");

		// Token: 0x04001E74 RID: 7796
		public static readonly MethodInfo CompPos = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ComparePosition");

		// Token: 0x04001E75 RID: 7797
		public static readonly MethodInfo Context = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "get_ExternalContext");

		// Token: 0x04001E76 RID: 7798
		public static readonly MethodInfo CreateCollation = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "CreateCollation");

		// Token: 0x04001E77 RID: 7799
		public static readonly MethodInfo DocOrder = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "DocOrderDistinct");

		// Token: 0x04001E78 RID: 7800
		public static readonly MethodInfo EndRtfConstr = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "EndRtfConstruction");

		// Token: 0x04001E79 RID: 7801
		public static readonly MethodInfo EndSeqConstr = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "EndSequenceConstruction");

		// Token: 0x04001E7A RID: 7802
		public static readonly MethodInfo FindIndex = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "FindIndex");

		// Token: 0x04001E7B RID: 7803
		public static readonly MethodInfo GenId = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GenerateId");

		// Token: 0x04001E7C RID: 7804
		public static readonly MethodInfo GetAtomizedName = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetAtomizedName");

		// Token: 0x04001E7D RID: 7805
		public static readonly MethodInfo GetCollation = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetCollation");

		// Token: 0x04001E7E RID: 7806
		public static readonly MethodInfo GetEarly = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetEarlyBoundObject");

		// Token: 0x04001E7F RID: 7807
		public static readonly MethodInfo GetNameFilter = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetNameFilter");

		// Token: 0x04001E80 RID: 7808
		public static readonly MethodInfo GetOutput = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "get_Output");

		// Token: 0x04001E81 RID: 7809
		public static readonly MethodInfo GetGlobalValue = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetGlobalValue");

		// Token: 0x04001E82 RID: 7810
		public static readonly MethodInfo GetTypeFilter = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "GetTypeFilter");

		// Token: 0x04001E83 RID: 7811
		public static readonly MethodInfo GlobalComputed = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "IsGlobalComputed");

		// Token: 0x04001E84 RID: 7812
		public static readonly MethodInfo ItemMatchesCode = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "MatchesXmlType", new Type[]
		{
			typeof(XPathItem),
			typeof(XmlTypeCode)
		});

		// Token: 0x04001E85 RID: 7813
		public static readonly MethodInfo ItemMatchesType = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "MatchesXmlType", new Type[]
		{
			typeof(XPathItem),
			typeof(int)
		});

		// Token: 0x04001E86 RID: 7814
		public static readonly MethodInfo QNameEqualLit = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "IsQNameEqual", new Type[]
		{
			typeof(XPathNavigator),
			typeof(int),
			typeof(int)
		});

		// Token: 0x04001E87 RID: 7815
		public static readonly MethodInfo QNameEqualNav = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "IsQNameEqual", new Type[]
		{
			typeof(XPathNavigator),
			typeof(XPathNavigator)
		});

		// Token: 0x04001E88 RID: 7816
		public static readonly MethodInfo RtfConstr = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "TextRtfConstruction");

		// Token: 0x04001E89 RID: 7817
		public static readonly MethodInfo SendMessage = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "SendMessage");

		// Token: 0x04001E8A RID: 7818
		public static readonly MethodInfo SeqMatchesCode = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "MatchesXmlType", new Type[]
		{
			typeof(IList<XPathItem>),
			typeof(XmlTypeCode)
		});

		// Token: 0x04001E8B RID: 7819
		public static readonly MethodInfo SeqMatchesType = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "MatchesXmlType", new Type[]
		{
			typeof(IList<XPathItem>),
			typeof(int)
		});

		// Token: 0x04001E8C RID: 7820
		public static readonly MethodInfo SetGlobalValue = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "SetGlobalValue");

		// Token: 0x04001E8D RID: 7821
		public static readonly MethodInfo StartRtfConstr = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "StartRtfConstruction");

		// Token: 0x04001E8E RID: 7822
		public static readonly MethodInfo StartSeqConstr = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "StartSequenceConstruction");

		// Token: 0x04001E8F RID: 7823
		public static readonly MethodInfo TagAndMappings = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ParseTagName", new Type[]
		{
			typeof(string),
			typeof(int)
		});

		// Token: 0x04001E90 RID: 7824
		public static readonly MethodInfo TagAndNamespace = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ParseTagName", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001E91 RID: 7825
		public static readonly MethodInfo ThrowException = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "ThrowException");

		// Token: 0x04001E92 RID: 7826
		public static readonly MethodInfo XsltLib = XmlILMethods.GetMethod(typeof(XmlQueryRuntime), "get_XsltFunctions");

		// Token: 0x04001E93 RID: 7827
		public static readonly MethodInfo GetDataSource = XmlILMethods.GetMethod(typeof(XmlQueryContext), "GetDataSource");

		// Token: 0x04001E94 RID: 7828
		public static readonly MethodInfo GetDefaultDataSource = XmlILMethods.GetMethod(typeof(XmlQueryContext), "get_DefaultDataSource");

		// Token: 0x04001E95 RID: 7829
		public static readonly MethodInfo GetParam = XmlILMethods.GetMethod(typeof(XmlQueryContext), "GetParameter");

		// Token: 0x04001E96 RID: 7830
		public static readonly MethodInfo InvokeXsltLate = XmlILMethods.GetMethod(typeof(XmlQueryContext), "InvokeXsltLateBoundFunction");

		// Token: 0x04001E97 RID: 7831
		public static readonly MethodInfo IndexAdd = XmlILMethods.GetMethod(typeof(XmlILIndex), "Add");

		// Token: 0x04001E98 RID: 7832
		public static readonly MethodInfo IndexLookup = XmlILMethods.GetMethod(typeof(XmlILIndex), "Lookup");

		// Token: 0x04001E99 RID: 7833
		public static readonly MethodInfo ItemIsNode = XmlILMethods.GetMethod(typeof(XPathItem), "get_IsNode");

		// Token: 0x04001E9A RID: 7834
		public static readonly MethodInfo Value = XmlILMethods.GetMethod(typeof(XPathItem), "get_Value");

		// Token: 0x04001E9B RID: 7835
		public static readonly MethodInfo ValueAsAny = XmlILMethods.GetMethod(typeof(XPathItem), "ValueAs", new Type[]
		{
			typeof(Type),
			typeof(IXmlNamespaceResolver)
		});

		// Token: 0x04001E9C RID: 7836
		public static readonly MethodInfo NavClone = XmlILMethods.GetMethod(typeof(XPathNavigator), "Clone");

		// Token: 0x04001E9D RID: 7837
		public static readonly MethodInfo NavLocalName = XmlILMethods.GetMethod(typeof(XPathNavigator), "get_LocalName");

		// Token: 0x04001E9E RID: 7838
		public static readonly MethodInfo NavMoveAttr = XmlILMethods.GetMethod(typeof(XPathNavigator), "MoveToAttribute", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001E9F RID: 7839
		public static readonly MethodInfo NavMoveId = XmlILMethods.GetMethod(typeof(XPathNavigator), "MoveToId");

		// Token: 0x04001EA0 RID: 7840
		public static readonly MethodInfo NavMoveParent = XmlILMethods.GetMethod(typeof(XPathNavigator), "MoveToParent");

		// Token: 0x04001EA1 RID: 7841
		public static readonly MethodInfo NavMoveRoot = XmlILMethods.GetMethod(typeof(XPathNavigator), "MoveToRoot");

		// Token: 0x04001EA2 RID: 7842
		public static readonly MethodInfo NavMoveTo = XmlILMethods.GetMethod(typeof(XPathNavigator), "MoveTo");

		// Token: 0x04001EA3 RID: 7843
		public static readonly MethodInfo NavNmsp = XmlILMethods.GetMethod(typeof(XPathNavigator), "get_NamespaceURI");

		// Token: 0x04001EA4 RID: 7844
		public static readonly MethodInfo NavPrefix = XmlILMethods.GetMethod(typeof(XPathNavigator), "get_Prefix");

		// Token: 0x04001EA5 RID: 7845
		public static readonly MethodInfo NavSamePos = XmlILMethods.GetMethod(typeof(XPathNavigator), "IsSamePosition");

		// Token: 0x04001EA6 RID: 7846
		public static readonly MethodInfo NavType = XmlILMethods.GetMethod(typeof(XPathNavigator), "get_NodeType");

		// Token: 0x04001EA7 RID: 7847
		public static readonly MethodInfo StartElemLitName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElement", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EA8 RID: 7848
		public static readonly MethodInfo StartElemLocName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementLocalName", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EA9 RID: 7849
		public static readonly MethodInfo EndElemStackName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndElement");

		// Token: 0x04001EAA RID: 7850
		public static readonly MethodInfo StartAttrLitName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttribute", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EAB RID: 7851
		public static readonly MethodInfo StartAttrLocName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeLocalName", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EAC RID: 7852
		public static readonly MethodInfo EndAttr = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndAttribute");

		// Token: 0x04001EAD RID: 7853
		public static readonly MethodInfo Text = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteString");

		// Token: 0x04001EAE RID: 7854
		public static readonly MethodInfo NoEntText = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteRaw", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EAF RID: 7855
		public static readonly MethodInfo StartTree = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "StartTree");

		// Token: 0x04001EB0 RID: 7856
		public static readonly MethodInfo EndTree = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "EndTree");

		// Token: 0x04001EB1 RID: 7857
		public static readonly MethodInfo StartElemLitNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementUnchecked", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EB2 RID: 7858
		public static readonly MethodInfo StartElemLocNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementUnchecked", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EB3 RID: 7859
		public static readonly MethodInfo StartContentUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "StartElementContentUnchecked");

		// Token: 0x04001EB4 RID: 7860
		public static readonly MethodInfo EndElemLitNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndElementUnchecked", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EB5 RID: 7861
		public static readonly MethodInfo EndElemLocNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndElementUnchecked", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EB6 RID: 7862
		public static readonly MethodInfo StartAttrLitNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeUnchecked", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EB7 RID: 7863
		public static readonly MethodInfo StartAttrLocNameUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeUnchecked", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EB8 RID: 7864
		public static readonly MethodInfo EndAttrUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndAttributeUnchecked");

		// Token: 0x04001EB9 RID: 7865
		public static readonly MethodInfo NamespaceDeclUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteNamespaceDeclarationUnchecked");

		// Token: 0x04001EBA RID: 7866
		public static readonly MethodInfo TextUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStringUnchecked");

		// Token: 0x04001EBB RID: 7867
		public static readonly MethodInfo NoEntTextUn = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteRawUnchecked");

		// Token: 0x04001EBC RID: 7868
		public static readonly MethodInfo StartRoot = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartRoot");

		// Token: 0x04001EBD RID: 7869
		public static readonly MethodInfo EndRoot = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndRoot");

		// Token: 0x04001EBE RID: 7870
		public static readonly MethodInfo StartElemCopyName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementComputed", new Type[]
		{
			typeof(XPathNavigator)
		});

		// Token: 0x04001EBF RID: 7871
		public static readonly MethodInfo StartElemMapName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementComputed", new Type[]
		{
			typeof(string),
			typeof(int)
		});

		// Token: 0x04001EC0 RID: 7872
		public static readonly MethodInfo StartElemNmspName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementComputed", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EC1 RID: 7873
		public static readonly MethodInfo StartElemQName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartElementComputed", new Type[]
		{
			typeof(XmlQualifiedName)
		});

		// Token: 0x04001EC2 RID: 7874
		public static readonly MethodInfo StartAttrCopyName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeComputed", new Type[]
		{
			typeof(XPathNavigator)
		});

		// Token: 0x04001EC3 RID: 7875
		public static readonly MethodInfo StartAttrMapName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeComputed", new Type[]
		{
			typeof(string),
			typeof(int)
		});

		// Token: 0x04001EC4 RID: 7876
		public static readonly MethodInfo StartAttrNmspName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeComputed", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EC5 RID: 7877
		public static readonly MethodInfo StartAttrQName = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartAttributeComputed", new Type[]
		{
			typeof(XmlQualifiedName)
		});

		// Token: 0x04001EC6 RID: 7878
		public static readonly MethodInfo NamespaceDecl = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteNamespaceDeclaration");

		// Token: 0x04001EC7 RID: 7879
		public static readonly MethodInfo StartComment = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartComment");

		// Token: 0x04001EC8 RID: 7880
		public static readonly MethodInfo CommentText = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteCommentString");

		// Token: 0x04001EC9 RID: 7881
		public static readonly MethodInfo EndComment = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndComment");

		// Token: 0x04001ECA RID: 7882
		public static readonly MethodInfo StartPI = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteStartProcessingInstruction");

		// Token: 0x04001ECB RID: 7883
		public static readonly MethodInfo PIText = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteProcessingInstructionString");

		// Token: 0x04001ECC RID: 7884
		public static readonly MethodInfo EndPI = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteEndProcessingInstruction");

		// Token: 0x04001ECD RID: 7885
		public static readonly MethodInfo WriteItem = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "WriteItem");

		// Token: 0x04001ECE RID: 7886
		public static readonly MethodInfo CopyOf = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "XsltCopyOf");

		// Token: 0x04001ECF RID: 7887
		public static readonly MethodInfo StartCopy = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "StartCopy");

		// Token: 0x04001ED0 RID: 7888
		public static readonly MethodInfo EndCopy = XmlILMethods.GetMethod(typeof(XmlQueryOutput), "EndCopy");

		// Token: 0x04001ED1 RID: 7889
		public static readonly MethodInfo DecAdd = XmlILMethods.GetMethod(typeof(decimal), "Add");

		// Token: 0x04001ED2 RID: 7890
		public static readonly MethodInfo DecCmp = XmlILMethods.GetMethod(typeof(decimal), "Compare", new Type[]
		{
			typeof(decimal),
			typeof(decimal)
		});

		// Token: 0x04001ED3 RID: 7891
		public static readonly MethodInfo DecEq = XmlILMethods.GetMethod(typeof(decimal), "Equals", new Type[]
		{
			typeof(decimal),
			typeof(decimal)
		});

		// Token: 0x04001ED4 RID: 7892
		public static readonly MethodInfo DecSub = XmlILMethods.GetMethod(typeof(decimal), "Subtract");

		// Token: 0x04001ED5 RID: 7893
		public static readonly MethodInfo DecMul = XmlILMethods.GetMethod(typeof(decimal), "Multiply");

		// Token: 0x04001ED6 RID: 7894
		public static readonly MethodInfo DecDiv = XmlILMethods.GetMethod(typeof(decimal), "Divide");

		// Token: 0x04001ED7 RID: 7895
		public static readonly MethodInfo DecRem = XmlILMethods.GetMethod(typeof(decimal), "Remainder");

		// Token: 0x04001ED8 RID: 7896
		public static readonly MethodInfo DecNeg = XmlILMethods.GetMethod(typeof(decimal), "Negate");

		// Token: 0x04001ED9 RID: 7897
		public static readonly MethodInfo QNameEq = XmlILMethods.GetMethod(typeof(XmlQualifiedName), "Equals");

		// Token: 0x04001EDA RID: 7898
		public static readonly MethodInfo StrEq = XmlILMethods.GetMethod(typeof(string), "Equals", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EDB RID: 7899
		public static readonly MethodInfo StrCat2 = XmlILMethods.GetMethod(typeof(string), "Concat", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EDC RID: 7900
		public static readonly MethodInfo StrCat3 = XmlILMethods.GetMethod(typeof(string), "Concat", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EDD RID: 7901
		public static readonly MethodInfo StrCat4 = XmlILMethods.GetMethod(typeof(string), "Concat", new Type[]
		{
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EDE RID: 7902
		public static readonly MethodInfo StrCmp = XmlILMethods.GetMethod(typeof(string), "CompareOrdinal", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x04001EDF RID: 7903
		public static readonly MethodInfo StrLen = XmlILMethods.GetMethod(typeof(string), "get_Length");

		// Token: 0x04001EE0 RID: 7904
		public static readonly MethodInfo DblToDec = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDecimal", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001EE1 RID: 7905
		public static readonly MethodInfo DblToInt = XmlILMethods.GetMethod(typeof(XsltConvert), "ToInt", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001EE2 RID: 7906
		public static readonly MethodInfo DblToLng = XmlILMethods.GetMethod(typeof(XsltConvert), "ToLong", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001EE3 RID: 7907
		public static readonly MethodInfo DblToStr = XmlILMethods.GetMethod(typeof(XsltConvert), "ToString", new Type[]
		{
			typeof(double)
		});

		// Token: 0x04001EE4 RID: 7908
		public static readonly MethodInfo DecToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(decimal)
		});

		// Token: 0x04001EE5 RID: 7909
		public static readonly MethodInfo DTToStr = XmlILMethods.GetMethod(typeof(XsltConvert), "ToString", new Type[]
		{
			typeof(DateTime)
		});

		// Token: 0x04001EE6 RID: 7910
		public static readonly MethodInfo IntToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(int)
		});

		// Token: 0x04001EE7 RID: 7911
		public static readonly MethodInfo LngToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(long)
		});

		// Token: 0x04001EE8 RID: 7912
		public static readonly MethodInfo StrToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EE9 RID: 7913
		public static readonly MethodInfo StrToDT = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDateTime", new Type[]
		{
			typeof(string)
		});

		// Token: 0x04001EEA RID: 7914
		public static readonly MethodInfo ItemToBool = XmlILMethods.GetMethod(typeof(XsltConvert), "ToBoolean", new Type[]
		{
			typeof(XPathItem)
		});

		// Token: 0x04001EEB RID: 7915
		public static readonly MethodInfo ItemToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(XPathItem)
		});

		// Token: 0x04001EEC RID: 7916
		public static readonly MethodInfo ItemToStr = XmlILMethods.GetMethod(typeof(XsltConvert), "ToString", new Type[]
		{
			typeof(XPathItem)
		});

		// Token: 0x04001EED RID: 7917
		public static readonly MethodInfo ItemToNode = XmlILMethods.GetMethod(typeof(XsltConvert), "ToNode", new Type[]
		{
			typeof(XPathItem)
		});

		// Token: 0x04001EEE RID: 7918
		public static readonly MethodInfo ItemToNodes = XmlILMethods.GetMethod(typeof(XsltConvert), "ToNodeSet", new Type[]
		{
			typeof(XPathItem)
		});

		// Token: 0x04001EEF RID: 7919
		public static readonly MethodInfo ItemsToBool = XmlILMethods.GetMethod(typeof(XsltConvert), "ToBoolean", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001EF0 RID: 7920
		public static readonly MethodInfo ItemsToDbl = XmlILMethods.GetMethod(typeof(XsltConvert), "ToDouble", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001EF1 RID: 7921
		public static readonly MethodInfo ItemsToNode = XmlILMethods.GetMethod(typeof(XsltConvert), "ToNode", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001EF2 RID: 7922
		public static readonly MethodInfo ItemsToNodes = XmlILMethods.GetMethod(typeof(XsltConvert), "ToNodeSet", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001EF3 RID: 7923
		public static readonly MethodInfo ItemsToStr = XmlILMethods.GetMethod(typeof(XsltConvert), "ToString", new Type[]
		{
			typeof(IList<XPathItem>)
		});

		// Token: 0x04001EF4 RID: 7924
		public static readonly MethodInfo StrCatCat = XmlILMethods.GetMethod(typeof(StringConcat), "Concat");

		// Token: 0x04001EF5 RID: 7925
		public static readonly MethodInfo StrCatClear = XmlILMethods.GetMethod(typeof(StringConcat), "Clear");

		// Token: 0x04001EF6 RID: 7926
		public static readonly MethodInfo StrCatResult = XmlILMethods.GetMethod(typeof(StringConcat), "GetResult");

		// Token: 0x04001EF7 RID: 7927
		public static readonly MethodInfo StrCatDelim = XmlILMethods.GetMethod(typeof(StringConcat), "set_Delimiter");

		// Token: 0x04001EF8 RID: 7928
		public static readonly MethodInfo NavsToItems = XmlILMethods.GetMethod(typeof(XmlILStorageConverter), "NavigatorsToItems");

		// Token: 0x04001EF9 RID: 7929
		public static readonly MethodInfo ItemsToNavs = XmlILMethods.GetMethod(typeof(XmlILStorageConverter), "ItemsToNavigators");

		// Token: 0x04001EFA RID: 7930
		public static readonly MethodInfo SetDod = XmlILMethods.GetMethod(typeof(XmlQueryNodeSequence), "set_IsDocOrderDistinct");

		// Token: 0x04001EFB RID: 7931
		public static readonly MethodInfo GetTypeFromHandle = XmlILMethods.GetMethod(typeof(Type), "GetTypeFromHandle");

		// Token: 0x04001EFC RID: 7932
		public static readonly MethodInfo InitializeArray = XmlILMethods.GetMethod(typeof(RuntimeHelpers), "InitializeArray");

		// Token: 0x04001EFD RID: 7933
		public static readonly Dictionary<Type, XmlILStorageMethods> StorageMethods = new Dictionary<Type, XmlILStorageMethods>(13)
		{
			{
				typeof(string),
				new XmlILStorageMethods(typeof(string))
			},
			{
				typeof(bool),
				new XmlILStorageMethods(typeof(bool))
			},
			{
				typeof(int),
				new XmlILStorageMethods(typeof(int))
			},
			{
				typeof(long),
				new XmlILStorageMethods(typeof(long))
			},
			{
				typeof(decimal),
				new XmlILStorageMethods(typeof(decimal))
			},
			{
				typeof(double),
				new XmlILStorageMethods(typeof(double))
			},
			{
				typeof(float),
				new XmlILStorageMethods(typeof(float))
			},
			{
				typeof(DateTime),
				new XmlILStorageMethods(typeof(DateTime))
			},
			{
				typeof(byte[]),
				new XmlILStorageMethods(typeof(byte[]))
			},
			{
				typeof(XmlQualifiedName),
				new XmlILStorageMethods(typeof(XmlQualifiedName))
			},
			{
				typeof(TimeSpan),
				new XmlILStorageMethods(typeof(TimeSpan))
			},
			{
				typeof(XPathItem),
				new XmlILStorageMethods(typeof(XPathItem))
			},
			{
				typeof(XPathNavigator),
				new XmlILStorageMethods(typeof(XPathNavigator))
			}
		};
	}
}
