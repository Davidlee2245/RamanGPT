using System;
using System.Collections.Generic;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000070 RID: 112
	public class CustomAttributeCollection : LazyList<CustomAttribute, object>
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x0000D069 File Offset: 0x0000B269
		public CustomAttributeCollection()
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000D071 File Offset: 0x0000B271
		public CustomAttributeCollection(int length, object context, Func<object, int, CustomAttribute> readOriginalValue) : base(length, context, readOriginalValue)
		{
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000D07C File Offset: 0x0000B27C
		public bool IsDefined(string fullName)
		{
			return this.Find(fullName) != null;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000D08C File Offset: 0x0000B28C
		public void RemoveAll(string fullName)
		{
			for (int i = base.Count - 1; i >= 0; i--)
			{
				if (base[i].TypeFullName == fullName)
				{
					base.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
		public CustomAttribute Find(string fullName)
		{
			foreach (CustomAttribute customAttribute in this)
			{
				if (customAttribute != null && customAttribute.TypeFullName == fullName)
				{
					return customAttribute;
				}
			}
			return null;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000D128 File Offset: 0x0000B328
		public IEnumerable<CustomAttribute> FindAll(string fullName)
		{
			foreach (CustomAttribute customAttribute in this)
			{
				if (customAttribute != null && customAttribute.TypeFullName == fullName)
				{
					yield return customAttribute;
				}
			}
			LazyList<CustomAttribute>.Enumerator enumerator = default(LazyList<CustomAttribute>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0000D13F File Offset: 0x0000B33F
		public CustomAttribute Find(IType attrType)
		{
			return this.Find(attrType, (SigComparerOptions)0U);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0000D14C File Offset: 0x0000B34C
		public CustomAttribute Find(IType attrType, SigComparerOptions options)
		{
			SigComparer sigComparer = new SigComparer(options);
			foreach (CustomAttribute customAttribute in this)
			{
				if (sigComparer.Equals(customAttribute.AttributeType, attrType))
				{
					return customAttribute;
				}
			}
			return null;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0000D1B4 File Offset: 0x0000B3B4
		public IEnumerable<CustomAttribute> FindAll(IType attrType)
		{
			return this.FindAll(attrType, (SigComparerOptions)0U);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0000D1BE File Offset: 0x0000B3BE
		public IEnumerable<CustomAttribute> FindAll(IType attrType, SigComparerOptions options)
		{
			SigComparer comparer = new SigComparer(options);
			foreach (CustomAttribute customAttribute in this)
			{
				if (comparer.Equals(customAttribute.AttributeType, attrType))
				{
					yield return customAttribute;
				}
			}
			LazyList<CustomAttribute>.Enumerator enumerator = default(LazyList<CustomAttribute>.Enumerator);
			yield break;
			yield break;
		}
	}
}
