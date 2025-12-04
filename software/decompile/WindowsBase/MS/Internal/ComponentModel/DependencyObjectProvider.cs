using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000A9 RID: 169
	internal sealed class DependencyObjectProvider : TypeDescriptionProvider
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x00037386 File Offset: 0x00035986
		public DependencyObjectProvider() : base(TypeDescriptor.GetProvider(typeof(DependencyObject)))
		{
			TypeDescriptor.Refreshed += delegate(RefreshEventArgs args)
			{
				if (args.TypeChanged != null && typeof(DependencyObject).IsAssignableFrom(args.TypeChanged))
				{
					DependencyObjectProvider.ClearCache();
					DependencyObjectPropertyDescriptor.ClearCache();
					DPCustomTypeDescriptor.ClearCache();
					DependencyPropertyDescriptor.ClearCache();
				}
			};
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000373C1 File Offset: 0x000359C1
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return new DPCustomTypeDescriptor(base.GetTypeDescriptor(objectType, instance), objectType, instance);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000373D8 File Offset: 0x000359D8
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			ICustomTypeDescriptor customTypeDescriptor = base.GetExtendedTypeDescriptor(instance);
			if (instance != null && !(instance is Type))
			{
				customTypeDescriptor = new APCustomTypeDescriptor(customTypeDescriptor, instance);
			}
			return customTypeDescriptor;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00037408 File Offset: 0x00035A08
		public override IDictionary GetCache(object instance)
		{
			DependencyObject dependencyObject = instance as DependencyObject;
			if (dependencyObject == null)
			{
				return base.GetCache(instance);
			}
			IDictionary dictionary = DependencyObjectProvider._cacheSlot.GetValue(dependencyObject);
			if (dictionary == null && !dependencyObject.IsSealed)
			{
				dictionary = new Hashtable();
				DependencyObjectProvider._cacheSlot.SetValue(dependencyObject, dictionary);
			}
			return dictionary;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00037454 File Offset: 0x00035A54
		private static void ClearCache()
		{
			Dictionary<PropertyKey, DependencyObjectPropertyDescriptor> propertyMap = DependencyObjectProvider._propertyMap;
			lock (propertyMap)
			{
				DependencyObjectProvider._propertyMap.Clear();
			}
			Dictionary<PropertyKey, DependencyPropertyKind> propertyKindMap = DependencyObjectProvider._propertyKindMap;
			lock (propertyKindMap)
			{
				DependencyObjectProvider._propertyKindMap.Clear();
			}
			Hashtable attachInfoMap = DependencyObjectProvider._attachInfoMap;
			lock (attachInfoMap)
			{
				DependencyObjectProvider._attachInfoMap.Clear();
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000374FC File Offset: 0x00035AFC
		internal static AttachInfo GetAttachInfo(DependencyProperty dp)
		{
			AttachInfo attachInfo = (AttachInfo)DependencyObjectProvider._attachInfoMap[dp];
			if (attachInfo == null)
			{
				attachInfo = new AttachInfo(dp);
				Hashtable attachInfoMap = DependencyObjectProvider._attachInfoMap;
				lock (attachInfoMap)
				{
					DependencyObjectProvider._attachInfoMap[dp] = attachInfo;
				}
			}
			return attachInfo;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00037560 File Offset: 0x00035B60
		internal static DependencyObjectPropertyDescriptor GetAttachedPropertyDescriptor(DependencyProperty dp, Type targetType)
		{
			PropertyKey key = new PropertyKey(targetType, dp);
			Dictionary<PropertyKey, DependencyObjectPropertyDescriptor> propertyMap = DependencyObjectProvider._propertyMap;
			DependencyObjectPropertyDescriptor dependencyObjectPropertyDescriptor;
			lock (propertyMap)
			{
				if (!DependencyObjectProvider._propertyMap.TryGetValue(key, out dependencyObjectPropertyDescriptor))
				{
					dependencyObjectPropertyDescriptor = new DependencyObjectPropertyDescriptor(dp, targetType);
					DependencyObjectProvider._propertyMap[key] = dependencyObjectPropertyDescriptor;
				}
			}
			return dependencyObjectPropertyDescriptor;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000375C8 File Offset: 0x00035BC8
		internal static DependencyPropertyKind GetDependencyPropertyKind(DependencyProperty dp, Type targetType)
		{
			PropertyKey key = new PropertyKey(targetType, dp);
			Dictionary<PropertyKey, DependencyPropertyKind> propertyKindMap = DependencyObjectProvider._propertyKindMap;
			DependencyPropertyKind dependencyPropertyKind;
			lock (propertyKindMap)
			{
				if (!DependencyObjectProvider._propertyKindMap.TryGetValue(key, out dependencyPropertyKind))
				{
					dependencyPropertyKind = new DependencyPropertyKind(dp, targetType);
					DependencyObjectProvider._propertyKindMap[key] = dependencyPropertyKind;
				}
			}
			return dependencyPropertyKind;
		}

		// Token: 0x04000BF8 RID: 3064
		private static readonly UncommonField<IDictionary> _cacheSlot = new UncommonField<IDictionary>(null);

		// Token: 0x04000BF9 RID: 3065
		private static Dictionary<PropertyKey, DependencyObjectPropertyDescriptor> _propertyMap = new Dictionary<PropertyKey, DependencyObjectPropertyDescriptor>();

		// Token: 0x04000BFA RID: 3066
		private static Dictionary<PropertyKey, DependencyPropertyKind> _propertyKindMap = new Dictionary<PropertyKey, DependencyPropertyKind>();

		// Token: 0x04000BFB RID: 3067
		private static Hashtable _attachInfoMap = new Hashtable();
	}
}
