using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000A8 RID: 168
	internal sealed class DependencyObjectPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x00036917 File Offset: 0x00034F17
		internal DependencyObjectPropertyDescriptor(PropertyDescriptor property, DependencyProperty dp, Type objectType) : base(dp.Name, null)
		{
			this._property = property;
			this._dp = dp;
			this._componentType = property.ComponentType;
			this._metadata = this._dp.GetMetadata(objectType);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00036954 File Offset: 0x00034F54
		internal DependencyObjectPropertyDescriptor(DependencyProperty dp, Type ownerType) : base(dp.OwnerType.Name + "." + dp.Name, null)
		{
			this._dp = dp;
			this._componentType = ownerType;
			this._metadata = this._dp.GetMetadata(ownerType);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000369A3 File Offset: 0x00034FA3
		public override bool CanResetValue(object component)
		{
			return this.ShouldSerializeValue(component);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000369AC File Offset: 0x00034FAC
		public override object GetValue(object component)
		{
			return DependencyObjectPropertyDescriptor.FromObj(component).GetValue(this._dp);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000369C0 File Offset: 0x00034FC0
		public override void ResetValue(object component)
		{
			if (!this._queriedResetMethod)
			{
				this._resetMethod = this.GetSpecialMethod("Reset");
				this._queriedResetMethod = true;
			}
			DependencyObject dependencyObject = DependencyObjectPropertyDescriptor.FromObj(component);
			if (!(this._resetMethod != null))
			{
				dependencyObject.ClearValue(this._dp);
				return;
			}
			if (this._property == null)
			{
				this._resetMethod.Invoke(null, new object[]
				{
					dependencyObject
				});
				return;
			}
			this._resetMethod.Invoke(dependencyObject, null);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00036A3D File Offset: 0x0003503D
		public override void SetValue(object component, object value)
		{
			DependencyObjectPropertyDescriptor.FromObj(component).SetValue(this._dp, value);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00036A54 File Offset: 0x00035054
		public override bool ShouldSerializeValue(object component)
		{
			DependencyObject dependencyObject = DependencyObjectPropertyDescriptor.FromObj(component);
			bool flag = dependencyObject.ShouldSerializeProperty(this._dp);
			if (flag)
			{
				if (!this._queriedShouldSerializeMethod)
				{
					MethodInfo specialMethod = this.GetSpecialMethod("ShouldSerialize");
					if (specialMethod != null && specialMethod.ReturnType == DependencyObjectPropertyDescriptor.BoolType)
					{
						this._shouldSerializeMethod = specialMethod;
					}
					this._queriedShouldSerializeMethod = true;
				}
				if (this._shouldSerializeMethod != null)
				{
					if (this._property == null)
					{
						flag = (bool)this._shouldSerializeMethod.Invoke(null, new object[]
						{
							dependencyObject
						});
					}
					else
					{
						flag = (bool)this._shouldSerializeMethod.Invoke(dependencyObject, null);
					}
				}
			}
			return flag;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00036B00 File Offset: 0x00035100
		public override void AddValueChanged(object component, EventHandler handler)
		{
			DependencyObject dependencyObject = DependencyObjectPropertyDescriptor.FromObj(component);
			if (this._trackers == null)
			{
				this._trackers = new Dictionary<DependencyObject, PropertyChangeTracker>();
			}
			PropertyChangeTracker propertyChangeTracker;
			if (!this._trackers.TryGetValue(dependencyObject, out propertyChangeTracker))
			{
				propertyChangeTracker = new PropertyChangeTracker(dependencyObject, this._dp);
				this._trackers.Add(dependencyObject, propertyChangeTracker);
			}
			PropertyChangeTracker propertyChangeTracker2 = propertyChangeTracker;
			propertyChangeTracker2.Changed = (EventHandler)Delegate.Combine(propertyChangeTracker2.Changed, handler);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00036B68 File Offset: 0x00035168
		public override void RemoveValueChanged(object component, EventHandler handler)
		{
			if (this._trackers == null)
			{
				return;
			}
			DependencyObject key = DependencyObjectPropertyDescriptor.FromObj(component);
			PropertyChangeTracker propertyChangeTracker;
			if (this._trackers.TryGetValue(key, out propertyChangeTracker))
			{
				PropertyChangeTracker propertyChangeTracker2 = propertyChangeTracker;
				propertyChangeTracker2.Changed = (EventHandler)Delegate.Remove(propertyChangeTracker2.Changed, handler);
				if (propertyChangeTracker.CanClose)
				{
					propertyChangeTracker.Close();
					this._trackers.Remove(key);
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00036BC8 File Offset: 0x000351C8
		public override AttributeCollection Attributes
		{
			get
			{
				AttributeCollection attributes = base.Attributes;
				if (attributes == null)
				{
					object attributeSyncLock = DependencyObjectPropertyDescriptor._attributeSyncLock;
					lock (attributeSyncLock)
					{
						attributes = base.Attributes;
					}
				}
				return attributes;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00036C14 File Offset: 0x00035214
		public override Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00036C1C File Offset: 0x0003521C
		public override bool IsReadOnly
		{
			get
			{
				bool flag = this._dp.ReadOnly;
				if (!flag)
				{
					flag = this.Attributes.Contains(ReadOnlyAttribute.Yes);
				}
				return flag;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00036C4A File Offset: 0x0003524A
		public override Type PropertyType
		{
			get
			{
				return this._dp.PropertyType;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool SupportsChangeEvents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00036C57 File Offset: 0x00035257
		internal DependencyProperty DependencyProperty
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00036C5F File Offset: 0x0003525F
		internal bool IsAttached
		{
			get
			{
				return this._property == null;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00036C6A File Offset: 0x0003526A
		internal PropertyMetadata Metadata
		{
			get
			{
				return this._metadata;
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00036C74 File Offset: 0x00035274
		internal static void ClearCache()
		{
			Hashtable obj = DependencyObjectPropertyDescriptor._getMethodCache;
			lock (obj)
			{
				DependencyObjectPropertyDescriptor._getMethodCache.Clear();
			}
			obj = DependencyObjectPropertyDescriptor._setMethodCache;
			lock (obj)
			{
				DependencyObjectPropertyDescriptor._setMethodCache.Clear();
			}
			DependencyObjectPropertyDescriptor._dpType = null;
			DependencyObjectPropertyDescriptor._boolType = null;
			DependencyObjectPropertyDescriptor._attributeType = null;
			DependencyObjectPropertyDescriptor._attachedPropertyBrowsableType = null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00036D04 File Offset: 0x00035304
		internal static MethodInfo GetAttachedPropertyMethod(DependencyProperty dp)
		{
			Type reflectionType = TypeDescriptor.GetReflectionType(dp.OwnerType);
			object obj = DependencyObjectPropertyDescriptor._getMethodCache[dp];
			MethodInfo methodInfo = obj as MethodInfo;
			if (obj == null || (methodInfo != null && methodInfo.DeclaringType != reflectionType))
			{
				BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public;
				string name = "Get" + dp.Name;
				methodInfo = reflectionType.GetMethod(name, bindingAttr, DependencyObjectPropertyDescriptor._dpBinder, DependencyObjectPropertyDescriptor.DpType, null);
				Hashtable getMethodCache = DependencyObjectPropertyDescriptor._getMethodCache;
				lock (getMethodCache)
				{
					DependencyObjectPropertyDescriptor._getMethodCache[dp] = ((methodInfo == null) ? DependencyObjectPropertyDescriptor._nullMethodSentinel : methodInfo);
				}
			}
			return methodInfo;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00036DBC File Offset: 0x000353BC
		protected override AttributeCollection CreateAttributeCollection()
		{
			this.MergeAttributes();
			return base.CreateAttributeCollection();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0003650C File Offset: 0x00034B0C
		private static DependencyObject FromObj(object value)
		{
			return (DependencyObject)TypeDescriptor.GetAssociation(typeof(DependencyObject), value);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00036DCC File Offset: 0x000353CC
		private AttributeCollection GetAttachedPropertyAttributes()
		{
			MethodInfo attachedPropertyMethod = DependencyObjectPropertyDescriptor.GetAttachedPropertyMethod(this._dp);
			if (attachedPropertyMethod != null)
			{
				Type attributeType = DependencyObjectPropertyDescriptor.AttributeType;
				Attribute[] array = (Attribute[])attachedPropertyMethod.GetCustomAttributes(attributeType, true);
				Attribute[] array2 = (Attribute[])TypeDescriptor.GetReflectionType(this._dp.PropertyType).GetCustomAttributes(attributeType, true);
				if (array2 != null && array2.Length != 0)
				{
					Attribute[] array3 = new Attribute[array.Length + array2.Length];
					Array.Copy(array, array3, array.Length);
					Array.Copy(array2, 0, array3, array.Length, array2.Length);
					array = array3;
				}
				Attribute[] array4 = null;
				Attribute[] array5 = array;
				for (int i = 0; i < array5.Length; i++)
				{
					AttributeProviderAttribute attributeProviderAttribute = array5[i] as AttributeProviderAttribute;
					if (attributeProviderAttribute != null)
					{
						Type type = Type.GetType(attributeProviderAttribute.TypeName);
						if (type != null)
						{
							Attribute[] array6 = null;
							if (!string.IsNullOrEmpty(attributeProviderAttribute.PropertyName))
							{
								MemberInfo[] member = type.GetMember(attributeProviderAttribute.PropertyName);
								if (member.Length != 0 && member[0] != null)
								{
									array6 = (Attribute[])member[0].GetCustomAttributes(typeof(Attribute), true);
								}
							}
							else
							{
								array6 = (Attribute[])type.GetCustomAttributes(typeof(Attribute), true);
							}
							if (array6 != null)
							{
								if (array4 == null)
								{
									array4 = array6;
								}
								else
								{
									Attribute[] array7 = new Attribute[array4.Length + array6.Length];
									array4.CopyTo(array7, 0);
									array6.CopyTo(array7, array4.Length);
									array4 = array7;
								}
							}
						}
					}
				}
				if (array4 != null)
				{
					Attribute[] array8 = new Attribute[array4.Length + array.Length];
					array.CopyTo(array8, 0);
					array4.CopyTo(array8, array.Length);
					array = array8;
				}
				return new AttributeCollection(array);
			}
			return AttributeCollection.Empty;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00036F7C File Offset: 0x0003557C
		private static MethodInfo GetAttachedPropertySetMethod(DependencyProperty dp)
		{
			Type reflectionType = TypeDescriptor.GetReflectionType(dp.OwnerType);
			object obj = DependencyObjectPropertyDescriptor._setMethodCache[dp];
			MethodInfo methodInfo = obj as MethodInfo;
			if (obj == null || (methodInfo != null && methodInfo.DeclaringType != reflectionType))
			{
				BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public;
				string name = "Set" + dp.Name;
				Type[] types = new Type[]
				{
					DependencyObjectPropertyDescriptor.DpType[0],
					TypeDescriptor.GetReflectionType(dp.PropertyType)
				};
				methodInfo = reflectionType.GetMethod(name, bindingAttr, DependencyObjectPropertyDescriptor._dpBinder, types, null);
				Hashtable setMethodCache = DependencyObjectPropertyDescriptor._setMethodCache;
				lock (setMethodCache)
				{
					DependencyObjectPropertyDescriptor._setMethodCache[dp] = ((methodInfo == null) ? DependencyObjectPropertyDescriptor._nullMethodSentinel : methodInfo);
				}
			}
			return methodInfo;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00037054 File Offset: 0x00035654
		private MethodInfo GetSpecialMethod(string methodPrefix)
		{
			BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.NonPublic;
			Type[] types;
			Type reflectionType;
			if (this._property == null)
			{
				types = DependencyObjectPropertyDescriptor.DpType;
				bindingFlags |= BindingFlags.Static;
				reflectionType = TypeDescriptor.GetReflectionType(this._dp.OwnerType);
			}
			else
			{
				types = Type.EmptyTypes;
				bindingFlags |= BindingFlags.Instance;
				reflectionType = TypeDescriptor.GetReflectionType(this._property.ComponentType);
			}
			string name = methodPrefix + this._dp.Name;
			MethodInfo method = reflectionType.GetMethod(name, bindingFlags, DependencyObjectPropertyDescriptor._dpBinder, types, null);
			if (method != null && !method.IsPublic)
			{
				throw new InvalidOperationException(SR.Get("SpecialMethodMustBePublic", new object[]
				{
					method.Name
				}));
			}
			return method;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000370FC File Offset: 0x000356FC
		private void MergeAttributes()
		{
			AttributeCollection attributeCollection;
			if (this._property != null)
			{
				attributeCollection = this._property.Attributes;
			}
			else
			{
				attributeCollection = this.GetAttachedPropertyAttributes();
			}
			List<Attribute> list = new List<Attribute>(attributeCollection.Count + 1);
			bool flag = false;
			foreach (object obj in attributeCollection)
			{
				Attribute attribute = (Attribute)obj;
				Attribute attribute2 = attribute;
				if (attribute is DefaultValueAttribute)
				{
					attribute2 = null;
				}
				else
				{
					ReadOnlyAttribute readOnlyAttribute = attribute as ReadOnlyAttribute;
					if (readOnlyAttribute != null)
					{
						flag = readOnlyAttribute.IsReadOnly;
						attribute2 = null;
					}
				}
				if (attribute2 != null)
				{
					list.Add(attribute2);
				}
			}
			flag |= this._dp.ReadOnly;
			if (this._property == null && !flag && DependencyObjectPropertyDescriptor.GetAttachedPropertySetMethod(this._dp) == null)
			{
				flag = true;
			}
			DependencyPropertyAttribute item = new DependencyPropertyAttribute(this._dp, this._property == null);
			list.Add(item);
			if (this._metadata.DefaultValue != DependencyProperty.UnsetValue)
			{
				list.Add(new DefaultValueAttribute(this._metadata.DefaultValue));
			}
			if (flag)
			{
				list.Add(new ReadOnlyAttribute(true));
			}
			Attribute[] array = list.ToArray();
			for (int i = 0; i < array.Length / 2; i++)
			{
				int num = array.Length - i - 1;
				Attribute attribute3 = array[i];
				array[i] = array[num];
				array[num] = attribute3;
			}
			this.AttributeArray = array;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00037280 File Offset: 0x00035880
		internal static Type AttachedPropertyBrowsableAttributeType
		{
			get
			{
				Type type = DependencyObjectPropertyDescriptor._attachedPropertyBrowsableType;
				if (type == null)
				{
					type = TypeDescriptor.GetReflectionType(typeof(AttachedPropertyBrowsableAttribute));
					DependencyObjectPropertyDescriptor._attachedPropertyBrowsableType = type;
				}
				return type;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x000372B4 File Offset: 0x000358B4
		private static Type AttributeType
		{
			get
			{
				Type type = DependencyObjectPropertyDescriptor._attributeType;
				if (type == null)
				{
					type = TypeDescriptor.GetReflectionType(typeof(Attribute));
					DependencyObjectPropertyDescriptor._attributeType = type;
				}
				return type;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x000372E8 File Offset: 0x000358E8
		private static Type BoolType
		{
			get
			{
				Type type = DependencyObjectPropertyDescriptor._boolType;
				if (type == null)
				{
					type = TypeDescriptor.GetReflectionType(typeof(bool));
					DependencyObjectPropertyDescriptor._boolType = type;
				}
				return type;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0003731C File Offset: 0x0003591C
		private static Type[] DpType
		{
			get
			{
				Type[] array = DependencyObjectPropertyDescriptor._dpType;
				if (array == null)
				{
					array = new Type[]
					{
						TypeDescriptor.GetReflectionType(typeof(DependencyObject))
					};
					DependencyObjectPropertyDescriptor._dpType = array;
				}
				return array;
			}
		}

		// Token: 0x04000BE6 RID: 3046
		private static Binder _dpBinder = new AttachedPropertyMethodSelector();

		// Token: 0x04000BE7 RID: 3047
		private static object _nullMethodSentinel = new object();

		// Token: 0x04000BE8 RID: 3048
		private static Hashtable _getMethodCache = new Hashtable();

		// Token: 0x04000BE9 RID: 3049
		private static Hashtable _setMethodCache = new Hashtable();

		// Token: 0x04000BEA RID: 3050
		private static object _attributeSyncLock = new object();

		// Token: 0x04000BEB RID: 3051
		private PropertyDescriptor _property;

		// Token: 0x04000BEC RID: 3052
		private DependencyProperty _dp;

		// Token: 0x04000BED RID: 3053
		private Type _componentType;

		// Token: 0x04000BEE RID: 3054
		private PropertyMetadata _metadata;

		// Token: 0x04000BEF RID: 3055
		private bool _queriedShouldSerializeMethod;

		// Token: 0x04000BF0 RID: 3056
		private bool _queriedResetMethod;

		// Token: 0x04000BF1 RID: 3057
		private Dictionary<DependencyObject, PropertyChangeTracker> _trackers;

		// Token: 0x04000BF2 RID: 3058
		private MethodInfo _shouldSerializeMethod;

		// Token: 0x04000BF3 RID: 3059
		private MethodInfo _resetMethod;

		// Token: 0x04000BF4 RID: 3060
		private static Type[] _dpType;

		// Token: 0x04000BF5 RID: 3061
		private static Type _boolType;

		// Token: 0x04000BF6 RID: 3062
		private static Type _attributeType;

		// Token: 0x04000BF7 RID: 3063
		private static Type _attachedPropertyBrowsableType;
	}
}
