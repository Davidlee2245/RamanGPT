using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000A5 RID: 165
	internal struct APCustomTypeDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x00036284 File Offset: 0x00034884
		internal APCustomTypeDescriptor(ICustomTypeDescriptor parent, object instance)
		{
			this._parent = parent;
			this._instance = APCustomTypeDescriptor.FromObj(instance);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00036299 File Offset: 0x00034899
		public PropertyDescriptorCollection GetProperties()
		{
			return this.GetProperties(null);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000362A4 File Offset: 0x000348A4
		public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			PropertyFilterOptions propertyFilterOptions = PropertyFilterOptions.SetValues | PropertyFilterOptions.Valid;
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Length; i++)
				{
					PropertyFilterAttribute propertyFilterAttribute = attributes[i] as PropertyFilterAttribute;
					if (propertyFilterAttribute != null)
					{
						propertyFilterOptions = propertyFilterAttribute.Filter;
						break;
					}
				}
			}
			if (propertyFilterOptions == PropertyFilterOptions.None)
			{
				return PropertyDescriptorCollection.Empty;
			}
			DependencyProperty[] registeredProperties = this.GetRegisteredProperties();
			Type type = this._instance.GetType();
			List<PropertyDescriptor> list;
			if (propertyFilterOptions == PropertyFilterOptions.SetValues)
			{
				LocalValueEnumerator localValueEnumerator = this._instance.GetLocalValueEnumerator();
				list = new List<PropertyDescriptor>(localValueEnumerator.Count);
				while (localValueEnumerator.MoveNext())
				{
					LocalValueEntry localValueEntry = localValueEnumerator.Current;
					DependencyProperty property = localValueEntry.Property;
					DependencyPropertyKind dependencyPropertyKind = DependencyObjectProvider.GetDependencyPropertyKind(property, type);
					if (!dependencyPropertyKind.IsDirect && !dependencyPropertyKind.IsInternal)
					{
						DependencyObjectPropertyDescriptor attachedPropertyDescriptor = DependencyObjectProvider.GetAttachedPropertyDescriptor(property, type);
						list.Add(attachedPropertyDescriptor);
					}
				}
			}
			else
			{
				list = new List<PropertyDescriptor>(registeredProperties.Length);
				foreach (DependencyProperty dp in registeredProperties)
				{
					bool flag = false;
					DependencyPropertyKind dependencyPropertyKind2 = DependencyObjectProvider.GetDependencyPropertyKind(dp, type);
					if (dependencyPropertyKind2.IsAttached)
					{
						PropertyFilterOptions propertyFilterOptions2 = PropertyFilterOptions.SetValues | PropertyFilterOptions.UnsetValues;
						PropertyFilterOptions propertyFilterOptions3 = PropertyFilterOptions.Invalid | PropertyFilterOptions.Valid;
						if ((propertyFilterOptions & propertyFilterOptions2) == propertyFilterOptions2 || (propertyFilterOptions & propertyFilterOptions3) == propertyFilterOptions3)
						{
							flag = true;
						}
						if (!flag && (propertyFilterOptions & propertyFilterOptions3) != PropertyFilterOptions.None)
						{
							flag = (this.CanAttachProperty(dp, this._instance) ^ (propertyFilterOptions & propertyFilterOptions3) == PropertyFilterOptions.Invalid);
						}
						if (!flag && (propertyFilterOptions & propertyFilterOptions2) != PropertyFilterOptions.None)
						{
							flag = (this._instance.ContainsValue(dp) ^ (propertyFilterOptions & propertyFilterOptions2) == PropertyFilterOptions.UnsetValues);
						}
					}
					else if ((propertyFilterOptions & PropertyFilterOptions.SetValues) != PropertyFilterOptions.None && this._instance.ContainsValue(dp) && !dependencyPropertyKind2.IsDirect && !dependencyPropertyKind2.IsInternal)
					{
						flag = true;
					}
					if (flag)
					{
						DependencyObjectPropertyDescriptor attachedPropertyDescriptor2 = DependencyObjectProvider.GetAttachedPropertyDescriptor(dp, type);
						list.Add(attachedPropertyDescriptor2);
					}
				}
			}
			return new PropertyDescriptorCollection(list.ToArray(), true);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0003645D File Offset: 0x00034A5D
		public AttributeCollection GetAttributes()
		{
			return this._parent.GetAttributes();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0003646A File Offset: 0x00034A6A
		public string GetClassName()
		{
			return this._parent.GetClassName();
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00036477 File Offset: 0x00034A77
		public string GetComponentName()
		{
			return this._parent.GetComponentName();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00036484 File Offset: 0x00034A84
		public TypeConverter GetConverter()
		{
			TypeConverter converter = this._parent.GetConverter();
			if (converter.GetType().IsPublic)
			{
				return converter;
			}
			return null;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000364AD File Offset: 0x00034AAD
		public EventDescriptor GetDefaultEvent()
		{
			return this._parent.GetDefaultEvent();
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000364BA File Offset: 0x00034ABA
		public PropertyDescriptor GetDefaultProperty()
		{
			return this._parent.GetDefaultProperty();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000364C7 File Offset: 0x00034AC7
		public object GetEditor(Type editorBaseType)
		{
			return this._parent.GetEditor(editorBaseType);
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x000364D5 File Offset: 0x00034AD5
		public EventDescriptorCollection GetEvents()
		{
			return this._parent.GetEvents();
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x000364E2 File Offset: 0x00034AE2
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return this._parent.GetEvents(attributes);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000364F0 File Offset: 0x00034AF0
		public object GetPropertyOwner(PropertyDescriptor property)
		{
			return this._parent.GetPropertyOwner(property);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000364FE File Offset: 0x00034AFE
		private bool CanAttachProperty(DependencyProperty dp, DependencyObject instance)
		{
			return DependencyObjectProvider.GetAttachInfo(dp).CanAttach(instance);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0003650C File Offset: 0x00034B0C
		private static DependencyObject FromObj(object value)
		{
			return (DependencyObject)TypeDescriptor.GetAssociation(typeof(DependencyObject), value);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00036524 File Offset: 0x00034B24
		private DependencyProperty[] GetRegisteredProperties()
		{
			object syncLock = APCustomTypeDescriptor._syncLock;
			DependencyProperty[] dpCacheArray;
			lock (syncLock)
			{
				int dpCacheCount = APCustomTypeDescriptor._dpCacheCount;
				int registeredPropertyCount = DependencyProperty.RegisteredPropertyCount;
				if (APCustomTypeDescriptor._dpCacheArray == null || dpCacheCount != registeredPropertyCount)
				{
					List<DependencyProperty> list = new List<DependencyProperty>(registeredPropertyCount);
					object synchronized = DependencyProperty.Synchronized;
					lock (synchronized)
					{
						foreach (object obj in DependencyProperty.RegisteredProperties)
						{
							DependencyProperty item = (DependencyProperty)obj;
							list.Add(item);
						}
						APCustomTypeDescriptor._dpCacheCount = DependencyProperty.RegisteredPropertyCount;
						APCustomTypeDescriptor._dpCacheArray = list.ToArray();
					}
				}
				dpCacheArray = APCustomTypeDescriptor._dpCacheArray;
			}
			return dpCacheArray;
		}

		// Token: 0x04000BDA RID: 3034
		private ICustomTypeDescriptor _parent;

		// Token: 0x04000BDB RID: 3035
		private DependencyObject _instance;

		// Token: 0x04000BDC RID: 3036
		private static object _syncLock = new object();

		// Token: 0x04000BDD RID: 3037
		private static int _dpCacheCount = 0;

		// Token: 0x04000BDE RID: 3038
		private static DependencyProperty[] _dpCacheArray;
	}
}
