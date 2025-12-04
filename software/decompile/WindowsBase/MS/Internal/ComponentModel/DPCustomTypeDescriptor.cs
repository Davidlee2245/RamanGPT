using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Markup;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000AC RID: 172
	internal struct DPCustomTypeDescriptor : ICustomTypeDescriptor
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x00037887 File Offset: 0x00035E87
		internal DPCustomTypeDescriptor(ICustomTypeDescriptor parent, Type objectType, object instance)
		{
			this._parent = parent;
			this._objectType = objectType;
			this._instance = instance;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x000378A0 File Offset: 0x00035EA0
		public string GetComponentName()
		{
			if (this._instance != null)
			{
				RuntimeNamePropertyAttribute runtimeNamePropertyAttribute = this.GetAttributes()[typeof(RuntimeNamePropertyAttribute)] as RuntimeNamePropertyAttribute;
				if (runtimeNamePropertyAttribute != null && runtimeNamePropertyAttribute.Name != null)
				{
					PropertyDescriptor propertyDescriptor = this.GetProperties()[runtimeNamePropertyAttribute.Name];
					if (propertyDescriptor != null)
					{
						return propertyDescriptor.GetValue(this._instance) as string;
					}
				}
			}
			return this._parent.GetComponentName();
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0003790D File Offset: 0x00035F0D
		public PropertyDescriptorCollection GetProperties()
		{
			return this.GetProperties(null);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00037918 File Offset: 0x00035F18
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
			if (propertyFilterOptions == PropertyFilterOptions.None || propertyFilterOptions == PropertyFilterOptions.Invalid)
			{
				return PropertyDescriptorCollection.Empty;
			}
			DependencyObject component;
			if (propertyFilterOptions == PropertyFilterOptions.SetValues)
			{
				if (this._instance == null)
				{
					return PropertyDescriptorCollection.Empty;
				}
				component = (DependencyObject)TypeDescriptor.GetAssociation(this._objectType, this._instance);
			}
			else
			{
				component = null;
			}
			PropertyDescriptorCollection propertyDescriptorCollection = (PropertyDescriptorCollection)DPCustomTypeDescriptor._typeProperties[this._objectType];
			if (propertyDescriptorCollection == null)
			{
				propertyDescriptorCollection = this.CreateProperties();
				Hashtable typeProperties = DPCustomTypeDescriptor._typeProperties;
				lock (typeProperties)
				{
					DPCustomTypeDescriptor._typeProperties[this._objectType] = propertyDescriptorCollection;
				}
			}
			if ((propertyFilterOptions & (PropertyFilterOptions.SetValues | PropertyFilterOptions.UnsetValues)) == (PropertyFilterOptions.SetValues | PropertyFilterOptions.UnsetValues) || (propertyFilterOptions & PropertyFilterOptions.Valid) == PropertyFilterOptions.Valid)
			{
				return propertyDescriptorCollection;
			}
			List<PropertyDescriptor> list = null;
			int count = propertyDescriptorCollection.Count;
			for (int j = 0; j < count; j++)
			{
				PropertyDescriptor propertyDescriptor = propertyDescriptorCollection[j];
				if (!(propertyDescriptor.ShouldSerializeValue(component) ^ (propertyFilterOptions & (PropertyFilterOptions.SetValues | PropertyFilterOptions.UnsetValues)) == PropertyFilterOptions.UnsetValues))
				{
					if (list == null)
					{
						list = new List<PropertyDescriptor>(count);
						for (int k = 0; k < j; k++)
						{
							list.Add(propertyDescriptorCollection[k]);
						}
					}
				}
				else if (list != null)
				{
					list.Add(propertyDescriptor);
				}
			}
			if (list != null)
			{
				propertyDescriptorCollection = new PropertyDescriptorCollection(list.ToArray(), true);
			}
			return propertyDescriptorCollection;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00037A84 File Offset: 0x00036084
		public AttributeCollection GetAttributes()
		{
			return this._parent.GetAttributes();
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00037A91 File Offset: 0x00036091
		public string GetClassName()
		{
			return this._parent.GetClassName();
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00037AA0 File Offset: 0x000360A0
		public TypeConverter GetConverter()
		{
			TypeConverter converter = this._parent.GetConverter();
			if (converter.GetType().IsPublic)
			{
				return converter;
			}
			return new TypeConverter();
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00037ACD File Offset: 0x000360CD
		public EventDescriptor GetDefaultEvent()
		{
			return this._parent.GetDefaultEvent();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00037ADA File Offset: 0x000360DA
		public PropertyDescriptor GetDefaultProperty()
		{
			return this._parent.GetDefaultProperty();
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00037AE7 File Offset: 0x000360E7
		public object GetEditor(Type editorBaseType)
		{
			return this._parent.GetEditor(editorBaseType);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00037AF5 File Offset: 0x000360F5
		public EventDescriptorCollection GetEvents()
		{
			return this._parent.GetEvents();
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00037B02 File Offset: 0x00036102
		public EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return this._parent.GetEvents(attributes);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00037B10 File Offset: 0x00036110
		public object GetPropertyOwner(PropertyDescriptor property)
		{
			return this._parent.GetPropertyOwner(property);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00037B20 File Offset: 0x00036120
		internal static void ClearCache()
		{
			Dictionary<PropertyDescriptor, DependencyObjectPropertyDescriptor> propertyMap = DPCustomTypeDescriptor._propertyMap;
			lock (propertyMap)
			{
				DPCustomTypeDescriptor._propertyMap.Clear();
			}
			Hashtable typeProperties = DPCustomTypeDescriptor._typeProperties;
			lock (typeProperties)
			{
				DPCustomTypeDescriptor._typeProperties.Clear();
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00037B98 File Offset: 0x00036198
		private PropertyDescriptorCollection CreateProperties()
		{
			PropertyDescriptorCollection properties = this._parent.GetProperties();
			List<PropertyDescriptor> list = new List<PropertyDescriptor>(properties.Count);
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor = properties[i];
				DependencyProperty dependencyProperty = null;
				Dictionary<PropertyDescriptor, DependencyObjectPropertyDescriptor> propertyMap = DPCustomTypeDescriptor._propertyMap;
				DependencyObjectPropertyDescriptor dependencyObjectPropertyDescriptor;
				bool flag2;
				lock (propertyMap)
				{
					flag2 = DPCustomTypeDescriptor._propertyMap.TryGetValue(propertyDescriptor, out dependencyObjectPropertyDescriptor);
				}
				if (flag2 && dependencyObjectPropertyDescriptor != null)
				{
					dependencyProperty = DependencyProperty.FromName(propertyDescriptor.Name, this._objectType);
					if (dependencyProperty != dependencyObjectPropertyDescriptor.DependencyProperty)
					{
						dependencyObjectPropertyDescriptor = null;
					}
					else if (dependencyObjectPropertyDescriptor.Metadata != dependencyProperty.GetMetadata(this._objectType))
					{
						dependencyObjectPropertyDescriptor = null;
					}
				}
				if (dependencyObjectPropertyDescriptor == null)
				{
					if (dependencyProperty != null || typeof(DependencyObject).IsAssignableFrom(propertyDescriptor.ComponentType))
					{
						if (dependencyProperty == null)
						{
							dependencyProperty = DependencyProperty.FromName(propertyDescriptor.Name, this._objectType);
						}
						if (dependencyProperty != null)
						{
							dependencyObjectPropertyDescriptor = new DependencyObjectPropertyDescriptor(propertyDescriptor, dependencyProperty, this._objectType);
						}
					}
					if (!flag2)
					{
						propertyMap = DPCustomTypeDescriptor._propertyMap;
						lock (propertyMap)
						{
							DPCustomTypeDescriptor._propertyMap[propertyDescriptor] = dependencyObjectPropertyDescriptor;
						}
					}
				}
				if (dependencyObjectPropertyDescriptor != null)
				{
					propertyDescriptor = dependencyObjectPropertyDescriptor;
				}
				list.Add(propertyDescriptor);
			}
			return new PropertyDescriptorCollection(list.ToArray(), true);
		}

		// Token: 0x04000C06 RID: 3078
		private ICustomTypeDescriptor _parent;

		// Token: 0x04000C07 RID: 3079
		private Type _objectType;

		// Token: 0x04000C08 RID: 3080
		private object _instance;

		// Token: 0x04000C09 RID: 3081
		private static Dictionary<PropertyDescriptor, DependencyObjectPropertyDescriptor> _propertyMap = new Dictionary<PropertyDescriptor, DependencyObjectPropertyDescriptor>(new PropertyDescriptorComparer());

		// Token: 0x04000C0A RID: 3082
		private static Hashtable _typeProperties = new Hashtable();

		// Token: 0x04000C0B RID: 3083
		private const PropertyFilterOptions _anySet = PropertyFilterOptions.SetValues | PropertyFilterOptions.UnsetValues;

		// Token: 0x04000C0C RID: 3084
		private const PropertyFilterOptions _anyValid = PropertyFilterOptions.Valid;
	}
}
