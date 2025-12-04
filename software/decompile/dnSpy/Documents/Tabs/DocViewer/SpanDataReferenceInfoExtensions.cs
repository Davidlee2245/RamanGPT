using System;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000636 RID: 1590
	internal static class SpanDataReferenceInfoExtensions
	{
		// Token: 0x06003075 RID: 12405 RVA: 0x000C3A80 File Offset: 0x000C1C80
		public static bool CompareReferences(ReferenceInfo refInfoA, ReferenceInfo refInfoB)
		{
			if (refInfoA.Reference == null || refInfoB.Reference == null)
			{
				return false;
			}
			if (refInfoA.Reference.Equals(refInfoB.Reference))
			{
				return true;
			}
			IMemberRef mra = refInfoA.Reference as IMemberRef;
			IMemberRef mrb = refInfoB.Reference as IMemberRef;
			if (mra == null || mrb == null)
			{
				return false;
			}
			if (mra.Name != mrb.Name)
			{
				return false;
			}
			ITypeDefOrRef dta = mra.DeclaringType;
			ITypeDefOrRef dtb = mrb.DeclaringType;
			if (dta != null)
			{
				if (dtb == null)
				{
					return false;
				}
				if (dta.Name != dtb.Name)
				{
					return false;
				}
				if (dta.Namespace != dtb.Namespace)
				{
					return false;
				}
			}
			else if (dtb != null)
			{
				return false;
			}
			if (mra is IType)
			{
				if (!(mrb is IType))
				{
					return false;
				}
			}
			else if (mra.IsMethod)
			{
				if (!mrb.IsMethod)
				{
					return false;
				}
			}
			else
			{
				if (!mra.IsField)
				{
					return false;
				}
				if (!mrb.IsField)
				{
					return false;
				}
			}
			mra = (SpanDataReferenceInfoExtensions.Resolve(mra) ?? mra);
			mrb = (SpanDataReferenceInfoExtensions.Resolve(mrb) ?? mrb);
			return new SigComparer(SigComparerOptions.CompareMethodFieldDeclaringType | SigComparerOptions.ComparePropertyDeclaringType | SigComparerOptions.CompareEventDeclaringType | SigComparerOptions.PrivateScopeFieldIsComparable | SigComparerOptions.PrivateScopeMethodIsComparable).Equals(mra, mrb);
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x000C3BA0 File Offset: 0x000C1DA0
		private static IMemberRef Resolve(IMemberRef memberRef)
		{
			if (memberRef is ITypeDefOrRef)
			{
				return ((ITypeDefOrRef)memberRef).ResolveTypeDef();
			}
			if (memberRef is IMethod && ((IMethod)memberRef).IsMethod)
			{
				return ((IMethod)memberRef).ResolveMethodDef();
			}
			if (memberRef is IField)
			{
				return ((IField)memberRef).ResolveFieldDef();
			}
			return null;
		}
	}
}
