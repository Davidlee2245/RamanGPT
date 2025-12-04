using System;
using System.Collections.Generic;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000146 RID: 326
	public class DependencyObjectType
	{
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0004D330 File Offset: 0x0004B930
		public static DependencyObjectType FromSystemType(Type systemType)
		{
			if (systemType == null)
			{
				throw new ArgumentNullException("systemType");
			}
			if (!typeof(DependencyObject).IsAssignableFrom(systemType))
			{
				throw new ArgumentException(SR.Get("DTypeNotSupportForSystemType", new object[]
				{
					systemType.Name
				}));
			}
			return DependencyObjectType.FromSystemTypeInternal(systemType);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0004D388 File Offset: 0x0004B988
		[FriendAccessAllowed]
		internal static DependencyObjectType FromSystemTypeInternal(Type systemType)
		{
			object @lock = DependencyObjectType._lock;
			DependencyObjectType result;
			lock (@lock)
			{
				result = DependencyObjectType.FromSystemTypeRecursive(systemType);
			}
			return result;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0004D3CC File Offset: 0x0004B9CC
		private static DependencyObjectType FromSystemTypeRecursive(Type systemType)
		{
			DependencyObjectType dependencyObjectType;
			if (!DependencyObjectType.DTypeFromCLRType.TryGetValue(systemType, out dependencyObjectType))
			{
				dependencyObjectType = new DependencyObjectType();
				dependencyObjectType._systemType = systemType;
				DependencyObjectType.DTypeFromCLRType[systemType] = dependencyObjectType;
				if (systemType != typeof(DependencyObject))
				{
					dependencyObjectType._baseDType = DependencyObjectType.FromSystemTypeRecursive(systemType.BaseType);
				}
				dependencyObjectType._id = DependencyObjectType.DTypeCount++;
			}
			return dependencyObjectType;
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0004D438 File Offset: 0x0004BA38
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0004D440 File Offset: 0x0004BA40
		public Type SystemType
		{
			get
			{
				return this._systemType;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0004D448 File Offset: 0x0004BA48
		public DependencyObjectType BaseType
		{
			get
			{
				return this._baseDType;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0004D450 File Offset: 0x0004BA50
		public string Name
		{
			get
			{
				return this.SystemType.Name;
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0004D460 File Offset: 0x0004BA60
		public bool IsInstanceOfType(DependencyObject dependencyObject)
		{
			if (dependencyObject != null)
			{
				DependencyObjectType dependencyObjectType = dependencyObject.DependencyObjectType;
				while (dependencyObjectType.Id != this.Id)
				{
					dependencyObjectType = dependencyObjectType._baseDType;
					if (dependencyObjectType == null)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0004D494 File Offset: 0x0004BA94
		public bool IsSubclassOf(DependencyObjectType dependencyObjectType)
		{
			if (dependencyObjectType != null)
			{
				for (DependencyObjectType baseDType = this._baseDType; baseDType != null; baseDType = baseDType._baseDType)
				{
					if (baseDType.Id == dependencyObjectType.Id)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0004D438 File Offset: 0x0004BA38
		public override int GetHashCode()
		{
			return this._id;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00022FCE File Offset: 0x000215CE
		private DependencyObjectType()
		{
		}

		// Token: 0x04001194 RID: 4500
		private int _id;

		// Token: 0x04001195 RID: 4501
		private Type _systemType;

		// Token: 0x04001196 RID: 4502
		private DependencyObjectType _baseDType;

		// Token: 0x04001197 RID: 4503
		private static Dictionary<Type, DependencyObjectType> DTypeFromCLRType = new Dictionary<Type, DependencyObjectType>();

		// Token: 0x04001198 RID: 4504
		private static int DTypeCount = 0;

		// Token: 0x04001199 RID: 4505
		private static object _lock = new object();
	}
}
