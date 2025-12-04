using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using MS.Internal.ComponentModel;

namespace System.ComponentModel
{
	// Token: 0x02000128 RID: 296
	public sealed class DependencyPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x06000A24 RID: 2596 RVA: 0x00048AB9 File Offset: 0x000470B9
		private DependencyPropertyDescriptor(PropertyDescriptor property, string name, Type componentType, DependencyProperty dp, bool isAttached) : base(name, null)
		{
			this._property = property;
			this._componentType = componentType;
			this._dp = dp;
			this._isAttached = isAttached;
			this._metadata = this._dp.GetMetadata(componentType);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00048AF4 File Offset: 0x000470F4
		public static DependencyPropertyDescriptor FromProperty(PropertyDescriptor property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			Dictionary<object, DependencyPropertyDescriptor> cache = DependencyPropertyDescriptor._cache;
			DependencyPropertyDescriptor dependencyPropertyDescriptor;
			bool flag2;
			lock (cache)
			{
				flag2 = DependencyPropertyDescriptor._cache.TryGetValue(property, out dependencyPropertyDescriptor);
			}
			if (flag2)
			{
				return dependencyPropertyDescriptor;
			}
			DependencyProperty dependencyProperty = null;
			bool isAttached = false;
			DependencyObjectPropertyDescriptor dependencyObjectPropertyDescriptor = property as DependencyObjectPropertyDescriptor;
			if (dependencyObjectPropertyDescriptor != null)
			{
				dependencyProperty = dependencyObjectPropertyDescriptor.DependencyProperty;
				isAttached = dependencyObjectPropertyDescriptor.IsAttached;
			}
			else
			{
				DependencyPropertyAttribute dependencyPropertyAttribute = property.Attributes[typeof(DependencyPropertyAttribute)] as DependencyPropertyAttribute;
				if (dependencyPropertyAttribute != null)
				{
					dependencyProperty = dependencyPropertyAttribute.DependencyProperty;
					isAttached = dependencyPropertyAttribute.IsAttached;
				}
			}
			if (dependencyProperty != null)
			{
				dependencyPropertyDescriptor = new DependencyPropertyDescriptor(property, property.Name, property.ComponentType, dependencyProperty, isAttached);
				cache = DependencyPropertyDescriptor._cache;
				lock (cache)
				{
					DependencyPropertyDescriptor._cache[property] = dependencyPropertyDescriptor;
				}
			}
			return dependencyPropertyDescriptor;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00048BF8 File Offset: 0x000471F8
		internal static DependencyPropertyDescriptor FromProperty(DependencyProperty dependencyProperty, Type ownerType, Type targetType, bool ignorePropertyType)
		{
			if (dependencyProperty == null)
			{
				throw new ArgumentNullException("dependencyProperty");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			DependencyPropertyDescriptor dependencyPropertyDescriptor = null;
			if (ownerType.GetProperty(dependencyProperty.Name) != null)
			{
				Dictionary<object, DependencyPropertyDescriptor> ignorePropertyTypeCache = DependencyPropertyDescriptor._ignorePropertyTypeCache;
				lock (ignorePropertyTypeCache)
				{
					DependencyPropertyDescriptor._ignorePropertyTypeCache.TryGetValue(dependencyProperty, out dependencyPropertyDescriptor);
				}
				if (dependencyPropertyDescriptor != null)
				{
					return dependencyPropertyDescriptor;
				}
				dependencyPropertyDescriptor = new DependencyPropertyDescriptor(null, dependencyProperty.Name, targetType, dependencyProperty, false);
				ignorePropertyTypeCache = DependencyPropertyDescriptor._ignorePropertyTypeCache;
				lock (ignorePropertyTypeCache)
				{
					DependencyPropertyDescriptor._ignorePropertyTypeCache[dependencyProperty] = dependencyPropertyDescriptor;
					return dependencyPropertyDescriptor;
				}
			}
			if (ownerType.GetMethod("Get" + dependencyProperty.Name) == null && ownerType.GetMethod("Set" + dependencyProperty.Name) == null)
			{
				return null;
			}
			PropertyDescriptor attachedPropertyDescriptor = DependencyObjectProvider.GetAttachedPropertyDescriptor(dependencyProperty, targetType);
			if (attachedPropertyDescriptor != null)
			{
				dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(attachedPropertyDescriptor);
			}
			return dependencyPropertyDescriptor;
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00048D14 File Offset: 0x00047314
		public static DependencyPropertyDescriptor FromProperty(DependencyProperty dependencyProperty, Type targetType)
		{
			if (dependencyProperty == null)
			{
				throw new ArgumentNullException("dependencyProperty");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			DependencyPropertyDescriptor dependencyPropertyDescriptor = null;
			DependencyPropertyKind dependencyPropertyKind = DependencyObjectProvider.GetDependencyPropertyKind(dependencyProperty, targetType);
			if (dependencyPropertyKind.IsDirect)
			{
				Dictionary<object, DependencyPropertyDescriptor> cache = DependencyPropertyDescriptor._cache;
				lock (cache)
				{
					DependencyPropertyDescriptor._cache.TryGetValue(dependencyProperty, out dependencyPropertyDescriptor);
				}
				if (dependencyPropertyDescriptor != null)
				{
					return dependencyPropertyDescriptor;
				}
				dependencyPropertyDescriptor = new DependencyPropertyDescriptor(null, dependencyProperty.Name, targetType, dependencyProperty, false);
				cache = DependencyPropertyDescriptor._cache;
				lock (cache)
				{
					DependencyPropertyDescriptor._cache[dependencyProperty] = dependencyPropertyDescriptor;
					return dependencyPropertyDescriptor;
				}
			}
			if (!dependencyPropertyKind.IsInternal)
			{
				PropertyDescriptor attachedPropertyDescriptor = DependencyObjectProvider.GetAttachedPropertyDescriptor(dependencyProperty, targetType);
				if (attachedPropertyDescriptor != null)
				{
					dependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(attachedPropertyDescriptor);
				}
			}
			return dependencyPropertyDescriptor;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00048DF4 File Offset: 0x000473F4
		public static DependencyPropertyDescriptor FromName(string name, Type ownerType, Type targetType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			DependencyProperty dependencyProperty = DependencyProperty.FromName(name, ownerType);
			if (dependencyProperty != null)
			{
				return DependencyPropertyDescriptor.FromProperty(dependencyProperty, targetType);
			}
			return null;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00048E4C File Offset: 0x0004744C
		public static DependencyPropertyDescriptor FromName(string name, Type ownerType, Type targetType, bool ignorePropertyType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			DependencyProperty dependencyProperty = DependencyProperty.FromName(name, ownerType);
			if (dependencyProperty != null)
			{
				if (ignorePropertyType)
				{
					try
					{
						return DependencyPropertyDescriptor.FromProperty(dependencyProperty, ownerType, targetType, ignorePropertyType);
					}
					catch (AmbiguousMatchException)
					{
						return DependencyPropertyDescriptor.FromProperty(dependencyProperty, targetType);
					}
				}
				return DependencyPropertyDescriptor.FromProperty(dependencyProperty, targetType);
			}
			return null;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00048ED0 File Offset: 0x000474D0
		public override bool Equals(object obj)
		{
			DependencyPropertyDescriptor dependencyPropertyDescriptor = obj as DependencyPropertyDescriptor;
			return dependencyPropertyDescriptor != null && dependencyPropertyDescriptor._dp == this._dp && dependencyPropertyDescriptor._componentType == this._componentType;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00048F0B File Offset: 0x0004750B
		public override int GetHashCode()
		{
			return this._dp.GetHashCode() ^ this._componentType.GetHashCode();
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00048F24 File Offset: 0x00047524
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00048F2C File Offset: 0x0004752C
		public override bool CanResetValue(object component)
		{
			return this.Property.CanResetValue(component);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00048F3A File Offset: 0x0004753A
		public override object GetValue(object component)
		{
			return this.Property.GetValue(component);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00048F48 File Offset: 0x00047548
		public override void ResetValue(object component)
		{
			this.Property.ResetValue(component);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00048F56 File Offset: 0x00047556
		public override void SetValue(object component, object value)
		{
			this.Property.SetValue(component, value);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00048F65 File Offset: 0x00047565
		public override bool ShouldSerializeValue(object component)
		{
			return this.Property.ShouldSerializeValue(component);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00048F73 File Offset: 0x00047573
		public override void AddValueChanged(object component, EventHandler handler)
		{
			this.Property.AddValueChanged(component, handler);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00048F82 File Offset: 0x00047582
		public override void RemoveValueChanged(object component, EventHandler handler)
		{
			this.Property.RemoveValueChanged(component, handler);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00048F91 File Offset: 0x00047591
		public override PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
		{
			return this.Property.GetChildProperties(instance, filter);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00048FA0 File Offset: 0x000475A0
		public override object GetEditor(Type editorBaseType)
		{
			return this.Property.GetEditor(editorBaseType);
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00048FAE File Offset: 0x000475AE
		public DependencyProperty DependencyProperty
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00048FB6 File Offset: 0x000475B6
		public bool IsAttached
		{
			get
			{
				return this._isAttached;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00048FBE File Offset: 0x000475BE
		public PropertyMetadata Metadata
		{
			get
			{
				return this._metadata;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00048FC6 File Offset: 0x000475C6
		public override Type ComponentType
		{
			get
			{
				return this._componentType;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00048FCE File Offset: 0x000475CE
		public override bool IsReadOnly
		{
			get
			{
				return this.Property.IsReadOnly;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00048FDB File Offset: 0x000475DB
		public override Type PropertyType
		{
			get
			{
				return this._dp.PropertyType;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00048FE8 File Offset: 0x000475E8
		public override AttributeCollection Attributes
		{
			get
			{
				return this.Property.Attributes;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00048FF5 File Offset: 0x000475F5
		public override string Category
		{
			get
			{
				return this.Property.Category;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00049002 File Offset: 0x00047602
		public override string Description
		{
			get
			{
				return this.Property.Description;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0004900F File Offset: 0x0004760F
		public override bool DesignTimeOnly
		{
			get
			{
				return this.Property.DesignTimeOnly;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0004901C File Offset: 0x0004761C
		public override string DisplayName
		{
			get
			{
				return this.Property.DisplayName;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0004902C File Offset: 0x0004762C
		public override TypeConverter Converter
		{
			get
			{
				TypeConverter converter = this.Property.Converter;
				if (converter.GetType().IsPublic)
				{
					return converter;
				}
				return null;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x00049055 File Offset: 0x00047655
		public override bool IsBrowsable
		{
			get
			{
				return this.Property.IsBrowsable;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00049062 File Offset: 0x00047662
		public override bool IsLocalizable
		{
			get
			{
				return this.Property.IsLocalizable;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0004906F File Offset: 0x0004766F
		public override bool SupportsChangeEvents
		{
			get
			{
				return this.Property.SupportsChangeEvents;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0004907C File Offset: 0x0004767C
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x00049089 File Offset: 0x00047689
		public CoerceValueCallback DesignerCoerceValueCallback
		{
			get
			{
				return this.DependencyProperty.DesignerCoerceValueCallback;
			}
			set
			{
				this.DependencyProperty.DesignerCoerceValueCallback = value;
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00049098 File Offset: 0x00047698
		internal static void ClearCache()
		{
			Dictionary<object, DependencyPropertyDescriptor> cache = DependencyPropertyDescriptor._cache;
			lock (cache)
			{
				DependencyPropertyDescriptor._cache.Clear();
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000490DC File Offset: 0x000476DC
		private PropertyDescriptor Property
		{
			get
			{
				if (this._property == null)
				{
					this._property = TypeDescriptor.GetProperties(this._componentType)[this.Name];
					if (this._property == null)
					{
						this._property = TypeDescriptor.CreateProperty(this._componentType, this.Name, this._dp.PropertyType, Array.Empty<Attribute>());
					}
				}
				return this._property;
			}
		}

		// Token: 0x0400113A RID: 4410
		private PropertyDescriptor _property;

		// Token: 0x0400113B RID: 4411
		private Type _componentType;

		// Token: 0x0400113C RID: 4412
		private DependencyProperty _dp;

		// Token: 0x0400113D RID: 4413
		private bool _isAttached;

		// Token: 0x0400113E RID: 4414
		private PropertyMetadata _metadata;

		// Token: 0x0400113F RID: 4415
		private static Dictionary<object, DependencyPropertyDescriptor> _cache = new Dictionary<object, DependencyPropertyDescriptor>(ReferenceEqualityComparer.Instance);

		// Token: 0x04001140 RID: 4416
		private static Dictionary<object, DependencyPropertyDescriptor> _ignorePropertyTypeCache = new Dictionary<object, DependencyPropertyDescriptor>(ReferenceEqualityComparer.Instance);
	}
}
