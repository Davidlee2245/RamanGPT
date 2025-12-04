using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Windows.Markup;

namespace System.Xaml.Schema
{
	// Token: 0x02000080 RID: 128
	public class XamlTypeInvoker
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0003129E File Offset: 0x0003009E
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000312A6 File Offset: 0x000300A6
		internal MethodInfo EnumeratorMethod { get; set; }

		// Token: 0x0600067B RID: 1659 RVA: 0x0001A070 File Offset: 0x00018E70
		protected XamlTypeInvoker()
		{
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000312AF File Offset: 0x000300AF
		public XamlTypeInvoker(XamlType type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this._xamlType = type;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000312CD File Offset: 0x000300CD
		public static XamlTypeInvoker UnknownInvoker
		{
			get
			{
				if (XamlTypeInvoker.s_Unknown == null)
				{
					XamlTypeInvoker.s_Unknown = new XamlTypeInvoker();
				}
				return XamlTypeInvoker.s_Unknown;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x000312E5 File Offset: 0x000300E5
		public EventHandler<XamlSetMarkupExtensionEventArgs> SetMarkupExtensionHandler
		{
			get
			{
				if (!(this._xamlType != null))
				{
					return null;
				}
				return this._xamlType.SetMarkupExtensionHandler;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00031302 File Offset: 0x00030102
		public EventHandler<XamlSetTypeConverterEventArgs> SetTypeConverterHandler
		{
			get
			{
				if (!(this._xamlType != null))
				{
					return null;
				}
				return this._xamlType.SetTypeConverterHandler;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00031320 File Offset: 0x00030120
		public virtual void AddToCollection(object instance, object item)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			IList list = instance as IList;
			if (list != null)
			{
				list.Add(item);
				return;
			}
			this.ThrowIfUnknown();
			if (!this._xamlType.IsCollection)
			{
				throw new NotSupportedException(SR.Get("OnlySupportedOnCollections"));
			}
			XamlType xamlType;
			if (item != null)
			{
				xamlType = this._xamlType.SchemaContext.GetXamlType(item.GetType());
			}
			else
			{
				xamlType = this._xamlType.ItemType;
			}
			MethodInfo addMethod = this.GetAddMethod(xamlType);
			if (addMethod == null)
			{
				throw new XamlSchemaException(SR.Get("NoAddMethodFound", new object[]
				{
					this._xamlType,
					xamlType
				}));
			}
			SafeReflectionInvoker.InvokeMethod(addMethod, instance, new object[]
			{
				item
			});
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x000313E0 File Offset: 0x000301E0
		public virtual void AddToDictionary(object instance, object key, object item)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			IDictionary dictionary = instance as IDictionary;
			if (dictionary != null)
			{
				dictionary.Add(key, item);
				return;
			}
			this.ThrowIfUnknown();
			if (!this._xamlType.IsDictionary)
			{
				throw new NotSupportedException(SR.Get("OnlySupportedOnDictionaries"));
			}
			XamlType xamlType;
			if (item != null)
			{
				xamlType = this._xamlType.SchemaContext.GetXamlType(item.GetType());
			}
			else
			{
				xamlType = this._xamlType.ItemType;
			}
			MethodInfo addMethod = this.GetAddMethod(xamlType);
			if (addMethod == null)
			{
				throw new XamlSchemaException(SR.Get("NoAddMethodFound", new object[]
				{
					this._xamlType,
					xamlType
				}));
			}
			SafeReflectionInvoker.InvokeMethod(addMethod, instance, new object[]
			{
				key,
				item
			});
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000314A4 File Offset: 0x000302A4
		public virtual object CreateInstance(object[] arguments)
		{
			this.ThrowIfUnknown();
			if (!this._xamlType.UnderlyingType.IsValueType && (arguments == null || arguments.Length == 0))
			{
				object obj = XamlTypeInvoker.DefaultCtorXamlActivator.CreateInstance(this);
				if (obj != null)
				{
					return obj;
				}
			}
			return this.CreateInstanceWithActivator(this._xamlType.UnderlyingType, arguments);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000314F0 File Offset: 0x000302F0
		public virtual MethodInfo GetAddMethod(XamlType contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (this.IsUnknown || this._xamlType.ItemType == null)
			{
				return null;
			}
			if (contentType == this._xamlType.ItemType || (this._xamlType.AllowedContentTypes.Count == 1 && contentType.CanAssignTo(this._xamlType.ItemType)))
			{
				return this._xamlType.AddMethod;
			}
			if (!this._xamlType.IsCollection)
			{
				return null;
			}
			MethodInfo addMethod;
			if (this._addMethods == null)
			{
				Dictionary<XamlType, MethodInfo> dictionary = new Dictionary<XamlType, MethodInfo>();
				dictionary.Add(this._xamlType.ItemType, this._xamlType.AddMethod);
				foreach (XamlType xamlType in this._xamlType.AllowedContentTypes)
				{
					addMethod = CollectionReflector.GetAddMethod(this._xamlType.UnderlyingType, xamlType.UnderlyingType);
					if (addMethod != null)
					{
						dictionary.Add(xamlType, addMethod);
					}
				}
				this._addMethods = dictionary;
			}
			if (this._addMethods.TryGetValue(contentType, out addMethod))
			{
				return addMethod;
			}
			foreach (KeyValuePair<XamlType, MethodInfo> keyValuePair in this._addMethods)
			{
				if (contentType.CanAssignTo(keyValuePair.Key))
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00031688 File Offset: 0x00030488
		public virtual MethodInfo GetEnumeratorMethod()
		{
			return this._xamlType.GetEnumeratorMethod;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00031698 File Offset: 0x00030498
		public virtual IEnumerator GetItems(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			IEnumerable enumerable = instance as IEnumerable;
			if (enumerable != null)
			{
				return enumerable.GetEnumerator();
			}
			this.ThrowIfUnknown();
			if (!this._xamlType.IsCollection && !this._xamlType.IsDictionary)
			{
				throw new NotSupportedException(SR.Get("OnlySupportedOnCollectionsAndDictionaries"));
			}
			return (IEnumerator)SafeReflectionInvoker.InvokeMethod(this.GetEnumeratorMethod(), instance, XamlTypeInvoker.s_emptyObjectArray);
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0003170C File Offset: 0x0003050C
		private bool IsInSystemXaml
		{
			get
			{
				if (this._isInSystemXaml == ThreeValuedBool.NotSet)
				{
					this._isInSystemXaml = (SafeReflectionInvoker.IsInSystemXaml(this._xamlType.UnderlyingType.UnderlyingSystemType) ? ThreeValuedBool.True : ThreeValuedBool.False);
				}
				return this._isInSystemXaml == ThreeValuedBool.True;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00031750 File Offset: 0x00030550
		private bool IsPublic
		{
			get
			{
				if (this._isPublic == ThreeValuedBool.NotSet)
				{
					Type underlyingSystemType = this._xamlType.UnderlyingType.UnderlyingSystemType;
					this._isPublic = (underlyingSystemType.IsVisible ? ThreeValuedBool.True : ThreeValuedBool.False);
				}
				return this._isPublic == ThreeValuedBool.True;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00031791 File Offset: 0x00030591
		private bool IsUnknown
		{
			get
			{
				return this._xamlType == null || this._xamlType.UnderlyingType == null;
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000317B4 File Offset: 0x000305B4
		private object CreateInstanceWithActivator(Type type, object[] arguments)
		{
			return SafeReflectionInvoker.CreateInstance(type, arguments);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000317BD File Offset: 0x000305BD
		private void ThrowIfUnknown()
		{
			if (this.IsUnknown)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownType"));
			}
		}

		// Token: 0x04000380 RID: 896
		private static XamlTypeInvoker s_Unknown;

		// Token: 0x04000381 RID: 897
		private static object[] s_emptyObjectArray = Array.Empty<object>();

		// Token: 0x04000382 RID: 898
		private Dictionary<XamlType, MethodInfo> _addMethods;

		// Token: 0x04000384 RID: 900
		private XamlType _xamlType;

		// Token: 0x04000385 RID: 901
		private Action<object> _constructorDelegate;

		// Token: 0x04000386 RID: 902
		private ThreeValuedBool _isPublic;

		// Token: 0x04000387 RID: 903
		private ThreeValuedBool _isInSystemXaml;

		// Token: 0x02000136 RID: 310
		private static class DefaultCtorXamlActivator
		{
			// Token: 0x06000D49 RID: 3401 RVA: 0x00044EE1 File Offset: 0x00043CE1
			public static object CreateInstance(XamlTypeInvoker type)
			{
				if (!XamlTypeInvoker.DefaultCtorXamlActivator.EnsureConstructorDelegate(type))
				{
					return null;
				}
				return XamlTypeInvoker.DefaultCtorXamlActivator.CallCtorDelegate(type);
			}

			// Token: 0x06000D4A RID: 3402 RVA: 0x00044EF4 File Offset: 0x00043CF4
			private static object CallCtorDelegate(XamlTypeInvoker type)
			{
				object uninitializedObject = FormatterServices.GetUninitializedObject(type._xamlType.UnderlyingType);
				XamlTypeInvoker.DefaultCtorXamlActivator.InvokeDelegate(type._constructorDelegate, uninitializedObject);
				return uninitializedObject;
			}

			// Token: 0x06000D4B RID: 3403 RVA: 0x00044F1F File Offset: 0x00043D1F
			private static void InvokeDelegate(Action<object> action, object argument)
			{
				action(argument);
			}

			// Token: 0x06000D4C RID: 3404 RVA: 0x00044F28 File Offset: 0x00043D28
			private static bool EnsureConstructorDelegate(XamlTypeInvoker type)
			{
				if (type._constructorDelegate != null)
				{
					return true;
				}
				if (!type.IsPublic)
				{
					return false;
				}
				if (XamlTypeInvoker.DefaultCtorXamlActivator.s_securityFailureWithCtorDelegate == ThreeValuedBool.NotSet)
				{
					XamlTypeInvoker.DefaultCtorXamlActivator.s_securityFailureWithCtorDelegate = ThreeValuedBool.False;
				}
				if (XamlTypeInvoker.DefaultCtorXamlActivator.s_securityFailureWithCtorDelegate == ThreeValuedBool.True)
				{
					return false;
				}
				Type underlyingSystemType = type._xamlType.UnderlyingType.UnderlyingSystemType;
				ConstructorInfo constructor = underlyingSystemType.GetConstructor(Type.EmptyTypes);
				if (constructor == null)
				{
					throw new MissingMethodException(SR.Get("NoDefaultConstructor", new object[]
					{
						underlyingSystemType.FullName
					}));
				}
				if ((constructor.IsSecurityCritical && !constructor.IsSecuritySafeCritical) || (constructor.Attributes & MethodAttributes.HasSecurity) == MethodAttributes.HasSecurity || (underlyingSystemType.Attributes & TypeAttributes.HasSecurity) == TypeAttributes.HasSecurity)
				{
					type._isPublic = ThreeValuedBool.False;
					return false;
				}
				IntPtr functionPointer = constructor.MethodHandle.GetFunctionPointer();
				Action<object> constructorDelegate = (Action<object>)XamlTypeInvoker.DefaultCtorXamlActivator.s_actionCtor.Invoke(new object[]
				{
					null,
					functionPointer
				});
				type._constructorDelegate = constructorDelegate;
				return true;
			}

			// Token: 0x040005C0 RID: 1472
			private static ThreeValuedBool s_securityFailureWithCtorDelegate;

			// Token: 0x040005C1 RID: 1473
			private static ConstructorInfo s_actionCtor = typeof(Action<object>).GetConstructor(new Type[]
			{
				typeof(object),
				typeof(IntPtr)
			});
		}

		// Token: 0x02000137 RID: 311
		private class UnknownTypeInvoker : XamlTypeInvoker
		{
			// Token: 0x06000D4E RID: 3406 RVA: 0x00045053 File Offset: 0x00043E53
			public override void AddToCollection(object instance, object item)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownType"));
			}

			// Token: 0x06000D4F RID: 3407 RVA: 0x00045053 File Offset: 0x00043E53
			public override void AddToDictionary(object instance, object key, object item)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownType"));
			}

			// Token: 0x06000D50 RID: 3408 RVA: 0x00045053 File Offset: 0x00043E53
			public override object CreateInstance(object[] arguments)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownType"));
			}

			// Token: 0x06000D51 RID: 3409 RVA: 0x00045053 File Offset: 0x00043E53
			public override IEnumerator GetItems(object instance)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownType"));
			}
		}
	}
}
