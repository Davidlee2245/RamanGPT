using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000552 RID: 1362
	internal class XmlILStorageMethods
	{
		// Token: 0x06003763 RID: 14179 RVA: 0x0017BA0C File Offset: 0x0017A60C
		public XmlILStorageMethods(Type storageType)
		{
			if (storageType == typeof(int) || storageType == typeof(long) || storageType == typeof(decimal) || storageType == typeof(double))
			{
				string typeName = "System.Xml.Xsl.Runtime." + storageType.Name + "Aggregator";
				Type type = Type.GetType(typeName);
				this.AggAvg = XmlILMethods.GetMethod(type, "Average");
				this.AggAvgResult = XmlILMethods.GetMethod(type, "get_AverageResult");
				this.AggCreate = XmlILMethods.GetMethod(type, "Create");
				this.AggIsEmpty = XmlILMethods.GetMethod(type, "get_IsEmpty");
				this.AggMax = XmlILMethods.GetMethod(type, "Maximum");
				this.AggMaxResult = XmlILMethods.GetMethod(type, "get_MaximumResult");
				this.AggMin = XmlILMethods.GetMethod(type, "Minimum");
				this.AggMinResult = XmlILMethods.GetMethod(type, "get_MinimumResult");
				this.AggSum = XmlILMethods.GetMethod(type, "Sum");
				this.AggSumResult = XmlILMethods.GetMethod(type, "get_SumResult");
			}
			if (storageType == typeof(XPathNavigator))
			{
				this.SeqType = typeof(XmlQueryNodeSequence);
				this.SeqAdd = XmlILMethods.GetMethod(this.SeqType, "AddClone");
			}
			else if (storageType == typeof(XPathItem))
			{
				this.SeqType = typeof(XmlQueryItemSequence);
				this.SeqAdd = XmlILMethods.GetMethod(this.SeqType, "AddClone");
			}
			else
			{
				this.SeqType = typeof(XmlQuerySequence<>).MakeGenericType(new Type[]
				{
					storageType
				});
				this.SeqAdd = XmlILMethods.GetMethod(this.SeqType, "Add");
			}
			FieldInfo field = this.SeqType.GetField("Empty");
			this.SeqEmpty = field;
			this.SeqReuse = XmlILMethods.GetMethod(this.SeqType, "CreateOrReuse", new Type[]
			{
				this.SeqType
			});
			this.SeqReuseSgl = XmlILMethods.GetMethod(this.SeqType, "CreateOrReuse", new Type[]
			{
				this.SeqType,
				storageType
			});
			this.SeqSortByKeys = XmlILMethods.GetMethod(this.SeqType, "SortByKeys");
			this.IListType = typeof(IList<>).MakeGenericType(new Type[]
			{
				storageType
			});
			this.IListItem = XmlILMethods.GetMethod(this.IListType, "get_Item");
			this.IListCount = XmlILMethods.GetMethod(typeof(ICollection<>).MakeGenericType(new Type[]
			{
				storageType
			}), "get_Count");
			if (storageType == typeof(string))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_Value");
			}
			else if (storageType == typeof(int))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_ValueAsInt");
			}
			else if (storageType == typeof(long))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_ValueAsLong");
			}
			else if (storageType == typeof(DateTime))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_ValueAsDateTime");
			}
			else if (storageType == typeof(double))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_ValueAsDouble");
			}
			else if (storageType == typeof(bool))
			{
				this.ValueAs = XmlILMethods.GetMethod(typeof(XPathItem), "get_ValueAsBoolean");
			}
			if (storageType == typeof(byte[]))
			{
				this.ToAtomicValue = XmlILMethods.GetMethod(typeof(XmlILStorageConverter), "BytesToAtomicValue");
				return;
			}
			if (storageType != typeof(XPathItem) && storageType != typeof(XPathNavigator))
			{
				this.ToAtomicValue = XmlILMethods.GetMethod(typeof(XmlILStorageConverter), storageType.Name + "ToAtomicValue");
			}
		}

		// Token: 0x04001E11 RID: 7697
		public MethodInfo AggAvg;

		// Token: 0x04001E12 RID: 7698
		public MethodInfo AggAvgResult;

		// Token: 0x04001E13 RID: 7699
		public MethodInfo AggCreate;

		// Token: 0x04001E14 RID: 7700
		public MethodInfo AggIsEmpty;

		// Token: 0x04001E15 RID: 7701
		public MethodInfo AggMax;

		// Token: 0x04001E16 RID: 7702
		public MethodInfo AggMaxResult;

		// Token: 0x04001E17 RID: 7703
		public MethodInfo AggMin;

		// Token: 0x04001E18 RID: 7704
		public MethodInfo AggMinResult;

		// Token: 0x04001E19 RID: 7705
		public MethodInfo AggSum;

		// Token: 0x04001E1A RID: 7706
		public MethodInfo AggSumResult;

		// Token: 0x04001E1B RID: 7707
		public Type SeqType;

		// Token: 0x04001E1C RID: 7708
		public FieldInfo SeqEmpty;

		// Token: 0x04001E1D RID: 7709
		public MethodInfo SeqReuse;

		// Token: 0x04001E1E RID: 7710
		public MethodInfo SeqReuseSgl;

		// Token: 0x04001E1F RID: 7711
		public MethodInfo SeqAdd;

		// Token: 0x04001E20 RID: 7712
		public MethodInfo SeqSortByKeys;

		// Token: 0x04001E21 RID: 7713
		public Type IListType;

		// Token: 0x04001E22 RID: 7714
		public MethodInfo IListCount;

		// Token: 0x04001E23 RID: 7715
		public MethodInfo IListItem;

		// Token: 0x04001E24 RID: 7716
		public MethodInfo ValueAs;

		// Token: 0x04001E25 RID: 7717
		public MethodInfo ToAtomicValue;
	}
}
