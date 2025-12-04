using System;
using System.Collections.Generic;
using System.Text;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000133 RID: 307
	internal sealed class TypeDefFinder : ITypeDefFinder, IDisposable
	{
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0002E82C File Offset: 0x0002CA2C
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0002E86C File Offset: 0x0002CA6C
		public bool IsCacheEnabled
		{
			get
			{
				this.theLock.EnterReadLock();
				bool isCacheEnabled_NoLock;
				try
				{
					isCacheEnabled_NoLock = this.IsCacheEnabled_NoLock;
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return isCacheEnabled_NoLock;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.IsCacheEnabled_NoLock = value;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0002E8AC File Offset: 0x0002CAAC
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
		private bool IsCacheEnabled_NoLock
		{
			get
			{
				return this.isCacheEnabled;
			}
			set
			{
				if (this.isCacheEnabled == value)
				{
					return;
				}
				if (this.typeEnumerator != null)
				{
					this.typeEnumerator.Dispose();
					this.typeEnumerator = null;
				}
				this.typeRefCache.Clear();
				this.normalNameCache.Clear();
				this.reflectionNameCache.Clear();
				if (value)
				{
					this.InitializeTypeEnumerator();
				}
				this.isCacheEnabled = value;
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0002E916 File Offset: 0x0002CB16
		public TypeDefFinder(IEnumerable<TypeDef> rootTypes) : this(rootTypes, true)
		{
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0002E920 File Offset: 0x0002CB20
		public TypeDefFinder(IEnumerable<TypeDef> rootTypes, bool includeNestedTypes)
		{
			if (rootTypes == null)
			{
				throw new ArgumentNullException("rootTypes");
			}
			this.rootTypes = rootTypes;
			this.includeNestedTypes = includeNestedTypes;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0002E99C File Offset: 0x0002CB9C
		private void InitializeTypeEnumerator()
		{
			if (this.typeEnumerator != null)
			{
				this.typeEnumerator.Dispose();
				this.typeEnumerator = null;
			}
			this.typeEnumerator = (this.includeNestedTypes ? AllTypesHelper.Types(this.rootTypes) : this.rootTypes).GetEnumerator();
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		public void ResetCache()
		{
			this.theLock.EnterWriteLock();
			try
			{
				bool isCacheEnabled_NoLock = this.IsCacheEnabled_NoLock;
				this.IsCacheEnabled_NoLock = false;
				this.IsCacheEnabled_NoLock = isCacheEnabled_NoLock;
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0002EA38 File Offset: 0x0002CC38
		public TypeDef Find(string fullName, bool isReflectionName)
		{
			if (fullName == null)
			{
				return null;
			}
			this.theLock.EnterWriteLock();
			TypeDef result;
			try
			{
				if (this.isCacheEnabled)
				{
					result = (isReflectionName ? this.FindCacheReflection(fullName) : this.FindCacheNormal(fullName));
				}
				else
				{
					result = (isReflectionName ? this.FindSlowReflection(fullName) : this.FindSlowNormal(fullName));
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0002EAA8 File Offset: 0x0002CCA8
		public TypeDef Find(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				return null;
			}
			this.theLock.EnterWriteLock();
			TypeDef result;
			try
			{
				result = (this.isCacheEnabled ? this.FindCache(typeRef) : this.FindSlow(typeRef));
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0002EB00 File Offset: 0x0002CD00
		private TypeDef FindCache(TypeRef typeRef)
		{
			TypeDef nextTypeDefCache;
			if (this.typeRefCache.TryGetValue(typeRef, out nextTypeDefCache))
			{
				return nextTypeDefCache;
			}
			SigComparer sigComparer = new SigComparer(SigComparerOptions.DontCompareTypeScope | SigComparerOptions.TypeRefCanReferenceGlobalType);
			do
			{
				nextTypeDefCache = this.GetNextTypeDefCache();
			}
			while (nextTypeDefCache != null && !sigComparer.Equals(nextTypeDefCache, typeRef));
			return nextTypeDefCache;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0002EB44 File Offset: 0x0002CD44
		private TypeDef FindCacheReflection(string fullName)
		{
			TypeDef nextTypeDefCache;
			if (this.reflectionNameCache.TryGetValue(fullName, out nextTypeDefCache))
			{
				return nextTypeDefCache;
			}
			for (;;)
			{
				nextTypeDefCache = this.GetNextTypeDefCache();
				if (nextTypeDefCache == null)
				{
					break;
				}
				this.sb.Length = 0;
				if (FullNameFactory.FullName(nextTypeDefCache, true, null, this.sb) == fullName)
				{
					return nextTypeDefCache;
				}
			}
			return nextTypeDefCache;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0002EB94 File Offset: 0x0002CD94
		private TypeDef FindCacheNormal(string fullName)
		{
			TypeDef nextTypeDefCache;
			if (this.normalNameCache.TryGetValue(fullName, out nextTypeDefCache))
			{
				return nextTypeDefCache;
			}
			for (;;)
			{
				nextTypeDefCache = this.GetNextTypeDefCache();
				if (nextTypeDefCache == null)
				{
					break;
				}
				this.sb.Length = 0;
				if (FullNameFactory.FullName(nextTypeDefCache, false, null, this.sb) == fullName)
				{
					return nextTypeDefCache;
				}
			}
			return nextTypeDefCache;
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
		private TypeDef FindSlow(TypeRef typeRef)
		{
			this.InitializeTypeEnumerator();
			SigComparer sigComparer = new SigComparer(SigComparerOptions.DontCompareTypeScope | SigComparerOptions.TypeRefCanReferenceGlobalType);
			TypeDef nextTypeDef;
			do
			{
				nextTypeDef = this.GetNextTypeDef();
			}
			while (nextTypeDef != null && !sigComparer.Equals(nextTypeDef, typeRef));
			return nextTypeDef;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0002EC1C File Offset: 0x0002CE1C
		private TypeDef FindSlowReflection(string fullName)
		{
			this.InitializeTypeEnumerator();
			TypeDef nextTypeDef;
			for (;;)
			{
				nextTypeDef = this.GetNextTypeDef();
				if (nextTypeDef == null)
				{
					break;
				}
				this.sb.Length = 0;
				if (FullNameFactory.FullName(nextTypeDef, true, null, this.sb) == fullName)
				{
					return nextTypeDef;
				}
			}
			return nextTypeDef;
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0002EC60 File Offset: 0x0002CE60
		private TypeDef FindSlowNormal(string fullName)
		{
			this.InitializeTypeEnumerator();
			TypeDef nextTypeDef;
			for (;;)
			{
				nextTypeDef = this.GetNextTypeDef();
				if (nextTypeDef == null)
				{
					break;
				}
				this.sb.Length = 0;
				if (FullNameFactory.FullName(nextTypeDef, false, null, this.sb) == fullName)
				{
					return nextTypeDef;
				}
			}
			return nextTypeDef;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0002ECA4 File Offset: 0x0002CEA4
		private TypeDef GetNextTypeDef()
		{
			while (this.typeEnumerator.MoveNext())
			{
				TypeDef typeDef = this.typeEnumerator.Current;
				if (typeDef != null)
				{
					return typeDef;
				}
			}
			return null;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0002ECD4 File Offset: 0x0002CED4
		private TypeDef GetNextTypeDefCache()
		{
			TypeDef nextTypeDef = this.GetNextTypeDef();
			if (nextTypeDef == null)
			{
				return null;
			}
			if (!this.typeRefCache.ContainsKey(nextTypeDef))
			{
				this.typeRefCache[nextTypeDef] = nextTypeDef;
			}
			this.sb.Length = 0;
			string key;
			if (!this.normalNameCache.ContainsKey(key = FullNameFactory.FullName(nextTypeDef, false, null, this.sb)))
			{
				this.normalNameCache[key] = nextTypeDef;
			}
			this.sb.Length = 0;
			if (!this.reflectionNameCache.ContainsKey(key = FullNameFactory.FullName(nextTypeDef, true, null, this.sb)))
			{
				this.reflectionNameCache[key] = nextTypeDef;
			}
			return nextTypeDef;
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0002ED78 File Offset: 0x0002CF78
		public void Dispose()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (this.typeEnumerator != null)
				{
					this.typeEnumerator.Dispose();
				}
				this.typeEnumerator = null;
				this.typeRefCache = null;
				this.normalNameCache = null;
				this.reflectionNameCache = null;
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x04000546 RID: 1350
		private const SigComparerOptions TypeComparerOptions = SigComparerOptions.DontCompareTypeScope | SigComparerOptions.TypeRefCanReferenceGlobalType;

		// Token: 0x04000547 RID: 1351
		private bool isCacheEnabled;

		// Token: 0x04000548 RID: 1352
		private readonly bool includeNestedTypes;

		// Token: 0x04000549 RID: 1353
		private Dictionary<ITypeDefOrRef, TypeDef> typeRefCache = new Dictionary<ITypeDefOrRef, TypeDef>(new TypeEqualityComparer(SigComparerOptions.DontCompareTypeScope | SigComparerOptions.TypeRefCanReferenceGlobalType));

		// Token: 0x0400054A RID: 1354
		private Dictionary<string, TypeDef> normalNameCache = new Dictionary<string, TypeDef>(StringComparer.Ordinal);

		// Token: 0x0400054B RID: 1355
		private Dictionary<string, TypeDef> reflectionNameCache = new Dictionary<string, TypeDef>(StringComparer.Ordinal);

		// Token: 0x0400054C RID: 1356
		private readonly StringBuilder sb = new StringBuilder();

		// Token: 0x0400054D RID: 1357
		private IEnumerator<TypeDef> typeEnumerator;

		// Token: 0x0400054E RID: 1358
		private readonly IEnumerable<TypeDef> rootTypes;

		// Token: 0x0400054F RID: 1359
		private readonly Lock theLock = Lock.Create();
	}
}
