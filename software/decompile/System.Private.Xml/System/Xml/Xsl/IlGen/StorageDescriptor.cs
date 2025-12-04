using System;
using System.Reflection;
using System.Reflection.Emit;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000559 RID: 1369
	internal struct StorageDescriptor
	{
		// Token: 0x060037BA RID: 14266 RVA: 0x0017EA0C File Offset: 0x0017D60C
		public static StorageDescriptor None()
		{
			return default(StorageDescriptor);
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0017EA24 File Offset: 0x0017D624
		public static StorageDescriptor Stack(Type itemStorageType, bool isCached)
		{
			return new StorageDescriptor
			{
				_location = ItemLocation.Stack,
				_itemStorageType = itemStorageType,
				_isCached = isCached
			};
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x0017EA54 File Offset: 0x0017D654
		public static StorageDescriptor Parameter(int paramIndex, Type itemStorageType, bool isCached)
		{
			return new StorageDescriptor
			{
				_location = ItemLocation.Parameter,
				_locationObject = paramIndex,
				_itemStorageType = itemStorageType,
				_isCached = isCached
			};
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x0017EA90 File Offset: 0x0017D690
		public static StorageDescriptor Local(LocalBuilder loc, Type itemStorageType, bool isCached)
		{
			return new StorageDescriptor
			{
				_location = ItemLocation.Local,
				_locationObject = loc,
				_itemStorageType = itemStorageType,
				_isCached = isCached
			};
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x0017EAC8 File Offset: 0x0017D6C8
		public static StorageDescriptor Current(LocalBuilder locIter, Type itemStorageType)
		{
			return new StorageDescriptor
			{
				_location = ItemLocation.Current,
				_locationObject = locIter,
				_itemStorageType = itemStorageType
			};
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x0017EAF8 File Offset: 0x0017D6F8
		public static StorageDescriptor Global(MethodInfo methGlobal, Type itemStorageType, bool isCached)
		{
			return new StorageDescriptor
			{
				_location = ItemLocation.Global,
				_locationObject = methGlobal,
				_itemStorageType = itemStorageType,
				_isCached = isCached
			};
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x0017EB2E File Offset: 0x0017D72E
		public StorageDescriptor ToStack()
		{
			return StorageDescriptor.Stack(this._itemStorageType, this._isCached);
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x0017EB41 File Offset: 0x0017D741
		public StorageDescriptor ToLocal(LocalBuilder loc)
		{
			return StorageDescriptor.Local(loc, this._itemStorageType, this._isCached);
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x0017EB58 File Offset: 0x0017D758
		public StorageDescriptor ToStorageType(Type itemStorageType)
		{
			StorageDescriptor result = this;
			result._itemStorageType = itemStorageType;
			return result;
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x0017EB75 File Offset: 0x0017D775
		public ItemLocation Location
		{
			get
			{
				return this._location;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060037C4 RID: 14276 RVA: 0x0017EB7D File Offset: 0x0017D77D
		public int ParameterLocation
		{
			get
			{
				return (int)this._locationObject;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060037C5 RID: 14277 RVA: 0x0017EB8A File Offset: 0x0017D78A
		public LocalBuilder LocalLocation
		{
			get
			{
				return this._locationObject as LocalBuilder;
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060037C6 RID: 14278 RVA: 0x0017EB8A File Offset: 0x0017D78A
		public LocalBuilder CurrentLocation
		{
			get
			{
				return this._locationObject as LocalBuilder;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x0017EB97 File Offset: 0x0017D797
		public MethodInfo GlobalLocation
		{
			get
			{
				return this._locationObject as MethodInfo;
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060037C8 RID: 14280 RVA: 0x0017EBA4 File Offset: 0x0017D7A4
		public bool IsCached
		{
			get
			{
				return this._isCached;
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060037C9 RID: 14281 RVA: 0x0017EBAC File Offset: 0x0017D7AC
		public Type ItemStorageType
		{
			get
			{
				return this._itemStorageType;
			}
		}

		// Token: 0x04001F1C RID: 7964
		private ItemLocation _location;

		// Token: 0x04001F1D RID: 7965
		private object _locationObject;

		// Token: 0x04001F1E RID: 7966
		private Type _itemStorageType;

		// Token: 0x04001F1F RID: 7967
		private bool _isCached;
	}
}
