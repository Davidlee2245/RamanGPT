using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.Permissions;
using System.Xaml.Schema;

namespace MS.Internal.Xaml.Runtime
{
	// Token: 0x020000BC RID: 188
	internal class PartialTrustTolerantRuntime : XamlRuntime
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x0003664A File Offset: 0x0003544A
		public PartialTrustTolerantRuntime(XamlRuntimeSettings runtimeSettings, XamlAccessLevel accessLevel, XamlSchemaContext schemaContext)
		{
			this._transparentRuntime = new ClrObjectRuntime(runtimeSettings, true);
			this._accessLevel = accessLevel;
			this._schemaContext = schemaContext;
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x0003666D File Offset: 0x0003546D
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0003667A File Offset: 0x0003547A
		public override IAddLineInfo LineInfo
		{
			get
			{
				return this._transparentRuntime.LineInfo;
			}
			set
			{
				this._transparentRuntime.LineInfo = value;
				if (this._elevatedRuntime != null)
				{
					this._elevatedRuntime.LineInfo = value;
				}
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0003669C File Offset: 0x0003549C
		public override void Add(object collection, XamlType collectionType, object value, XamlType valueXamlType)
		{
			this._transparentRuntime.Add(collection, collectionType, value, valueXamlType);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x000366AE File Offset: 0x000354AE
		public override void AddToDictionary(object collection, XamlType dictionaryType, object value, XamlType valueXamlType, object key)
		{
			this._transparentRuntime.AddToDictionary(collection, dictionaryType, value, valueXamlType, key);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000366C2 File Offset: 0x000354C2
		public override object CallProvideValue(MarkupExtension me, IServiceProvider serviceProvider)
		{
			return this._transparentRuntime.CallProvideValue(me, serviceProvider);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000366D4 File Offset: 0x000354D4
		public override object CreateFromValue(ServiceProviderContext serviceContext, XamlValueConverter<TypeConverter> ts, object value, XamlMember property)
		{
			if (!this.MemberAccessPermissionDenied || ts.IsPublic || !PartialTrustTolerantRuntime.IsDefaultConverter<TypeConverter>(ts))
			{
				try
				{
					return this._transparentRuntime.CreateFromValue(serviceContext, ts, value, property);
				}
				catch (MissingMethodException)
				{
					this.EnsureElevatedRuntime();
				}
				catch (MethodAccessException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			return this._elevatedRuntime.CreateFromValue(serviceContext, ts, value, property);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00036750 File Offset: 0x00035550
		public override int AttachedPropertyCount(object instance)
		{
			return this._transparentRuntime.AttachedPropertyCount(instance);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0003675E File Offset: 0x0003555E
		public override KeyValuePair<AttachableMemberIdentifier, object>[] GetAttachedProperties(object instance)
		{
			return this._transparentRuntime.GetAttachedProperties(instance);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0003676C File Offset: 0x0003556C
		public override bool CanConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance)
		{
			return this._transparentRuntime.CanConvertToString(context, serializer, instance);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0003677C File Offset: 0x0003557C
		public override bool CanConvertFrom<T>(ITypeDescriptorContext context, TypeConverter converter)
		{
			return this._transparentRuntime.CanConvertFrom<T>(context, converter);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0003678B File Offset: 0x0003558B
		public override bool CanConvertTo(ITypeDescriptorContext context, TypeConverter converter, Type type)
		{
			return this._transparentRuntime.CanConvertTo(context, converter, type);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0003679B File Offset: 0x0003559B
		public override string ConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance)
		{
			return this._transparentRuntime.ConvertToString(context, serializer, instance);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x000367AB File Offset: 0x000355AB
		public override T ConvertToValue<T>(ITypeDescriptorContext context, TypeConverter converter, object instance)
		{
			return this._transparentRuntime.ConvertToValue<T>(context, converter, instance);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x000367BC File Offset: 0x000355BC
		public override object CreateInstance(XamlType xamlType, object[] args)
		{
			if (!this.MemberAccessPermissionDenied || xamlType.IsPublic || !PartialTrustTolerantRuntime.HasDefaultInvoker(xamlType))
			{
				try
				{
					return this._transparentRuntime.CreateInstance(xamlType, args);
				}
				catch (XamlException ex)
				{
					if (ex.InnerException is MethodAccessException)
					{
						this.MemberAccessPermissionDenied = true;
					}
					else
					{
						if (!(ex.InnerException is MissingMethodException))
						{
							throw;
						}
						this.EnsureElevatedRuntime();
					}
				}
			}
			return this._elevatedRuntime.CreateInstance(xamlType, args);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00036844 File Offset: 0x00035644
		public override object CreateWithFactoryMethod(XamlType xamlType, string methodName, object[] args)
		{
			if (!this.MemberAccessPermissionDenied || xamlType.IsPublic)
			{
				try
				{
					return this._transparentRuntime.CreateWithFactoryMethod(xamlType, methodName, args);
				}
				catch (XamlException ex)
				{
					if (ex.InnerException is MethodAccessException)
					{
						this.MemberAccessPermissionDenied = true;
					}
					else
					{
						if (!(ex.InnerException is MissingMethodException))
						{
							throw;
						}
						this.EnsureElevatedRuntime();
					}
				}
			}
			return this._elevatedRuntime.CreateWithFactoryMethod(xamlType, methodName, args);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000368C4 File Offset: 0x000356C4
		public override object DeferredLoad(ServiceProviderContext serviceContext, XamlValueConverter<XamlDeferringLoader> deferringLoader, XamlReader deferredContent)
		{
			if (!this.MemberAccessPermissionDenied || deferringLoader.IsPublic || !PartialTrustTolerantRuntime.IsDefaultConverter<XamlDeferringLoader>(deferringLoader))
			{
				try
				{
					return this._transparentRuntime.DeferredLoad(serviceContext, deferringLoader, deferredContent);
				}
				catch (XamlException ex)
				{
					if (ex.InnerException is MissingMethodException)
					{
						this.EnsureElevatedRuntime();
					}
					else
					{
						if (!(ex.InnerException is MethodAccessException))
						{
							throw;
						}
						this.MemberAccessPermissionDenied = true;
					}
				}
			}
			return this._elevatedRuntime.DeferredLoad(serviceContext, deferringLoader, deferredContent);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0003694C File Offset: 0x0003574C
		public override XamlReader DeferredSave(IServiceProvider context, XamlValueConverter<XamlDeferringLoader> deferringLoader, object value)
		{
			if (!this.MemberAccessPermissionDenied || deferringLoader.IsPublic || !PartialTrustTolerantRuntime.IsDefaultConverter<XamlDeferringLoader>(deferringLoader))
			{
				try
				{
					return this._transparentRuntime.DeferredSave(context, deferringLoader, value);
				}
				catch (XamlException ex)
				{
					if (ex.InnerException is MissingMethodException)
					{
						this.EnsureElevatedRuntime();
					}
					else
					{
						if (!(ex.InnerException is MethodAccessException))
						{
							throw;
						}
						this.MemberAccessPermissionDenied = true;
					}
				}
				catch (SecurityException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			return this._elevatedRuntime.DeferredSave(context, deferringLoader, value);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000369EC File Offset: 0x000357EC
		public override TConverterBase GetConverterInstance<TConverterBase>(XamlValueConverter<TConverterBase> converter)
		{
			if (!this.MemberAccessPermissionDenied || converter.IsPublic || !PartialTrustTolerantRuntime.IsDefaultConverter<TConverterBase>(converter))
			{
				try
				{
					return this._transparentRuntime.GetConverterInstance<TConverterBase>(converter);
				}
				catch (MissingMethodException)
				{
					this.EnsureElevatedRuntime();
				}
				catch (MethodAccessException)
				{
					this.MemberAccessPermissionDenied = true;
				}
				catch (SecurityException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			return this._elevatedRuntime.GetConverterInstance<TConverterBase>(converter);
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00036A74 File Offset: 0x00035874
		public override object GetValue(object obj, XamlMember property, bool failIfWriteOnly)
		{
			if (!this.MemberAccessPermissionDenied || property.IsReadPublic || !PartialTrustTolerantRuntime.HasDefaultInvoker(property))
			{
				try
				{
					return this._transparentRuntime.GetValue(obj, property, failIfWriteOnly);
				}
				catch (XamlException ex)
				{
					if (!(ex.InnerException is MethodAccessException))
					{
						throw;
					}
					this.MemberAccessPermissionDenied = true;
				}
				catch (SecurityException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			return this._elevatedRuntime.GetValue(obj, property, failIfWriteOnly);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00036AFC File Offset: 0x000358FC
		public override void InitializationGuard(XamlType xamlType, object obj, bool begin)
		{
			this._transparentRuntime.InitializationGuard(xamlType, obj, begin);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00036B0C File Offset: 0x0003590C
		public override void SetConnectionId(object root, int connectionId, object instance)
		{
			this._transparentRuntime.SetConnectionId(root, connectionId, instance);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00036B1C File Offset: 0x0003591C
		public override void SetUriBase(XamlType xamlType, object obj, Uri baseUri)
		{
			this._transparentRuntime.SetUriBase(xamlType, obj, baseUri);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00036B2C File Offset: 0x0003592C
		public override void SetValue(object obj, XamlMember property, object value)
		{
			if (!this.MemberAccessPermissionDenied || property.IsWritePublic || !PartialTrustTolerantRuntime.HasDefaultInvoker(property))
			{
				try
				{
					this._transparentRuntime.SetValue(obj, property, value);
					return;
				}
				catch (XamlException ex)
				{
					if (!(ex.InnerException is MethodAccessException))
					{
						throw;
					}
					this.MemberAccessPermissionDenied = true;
				}
				catch (SecurityException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			this._elevatedRuntime.SetValue(obj, property, value);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00036BB0 File Offset: 0x000359B0
		public override void SetXmlInstance(object inst, XamlMember property, XData xData)
		{
			if (!this.MemberAccessPermissionDenied || property.IsReadPublic)
			{
				try
				{
					this._transparentRuntime.SetXmlInstance(inst, property, xData);
					return;
				}
				catch (XamlException ex)
				{
					if (!(ex.InnerException is MethodAccessException))
					{
						throw;
					}
					this.MemberAccessPermissionDenied = true;
				}
				catch (SecurityException)
				{
					this.MemberAccessPermissionDenied = true;
				}
			}
			this._elevatedRuntime.SetXmlInstance(inst, property, xData);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00036C2C File Offset: 0x00035A2C
		public override ShouldSerializeResult ShouldSerialize(XamlMember member, object instance)
		{
			return this._transparentRuntime.ShouldSerialize(member, instance);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00036C3B File Offset: 0x00035A3B
		public override IList<object> GetCollectionItems(object collection, XamlType collectionType)
		{
			return this._transparentRuntime.GetCollectionItems(collection, collectionType);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00036C4A File Offset: 0x00035A4A
		public override IEnumerable<DictionaryEntry> GetDictionaryItems(object dictionary, XamlType dictionaryType)
		{
			return this._transparentRuntime.GetDictionaryItems(dictionary, dictionaryType);
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00036C59 File Offset: 0x00035A59
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00036C61 File Offset: 0x00035A61
		private bool MemberAccessPermissionDenied
		{
			get
			{
				return this._memberAccessPermissionDenied;
			}
			set
			{
				this._memberAccessPermissionDenied = value;
				if (value)
				{
					this.EnsureElevatedRuntime();
				}
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00036C73 File Offset: 0x00035A73
		private void EnsureElevatedRuntime()
		{
			if (this._elevatedRuntime == null)
			{
				this._elevatedRuntime = new DynamicMethodRuntime(this._transparentRuntime.GetSettings(), this._schemaContext, this._accessLevel);
				this._elevatedRuntime.LineInfo = this.LineInfo;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00036CB0 File Offset: 0x00035AB0
		private static bool HasDefaultInvoker(XamlType xamlType)
		{
			return xamlType.Invoker.GetType() == typeof(XamlTypeInvoker);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00036CCC File Offset: 0x00035ACC
		private static bool HasDefaultInvoker(XamlMember xamlMember)
		{
			return xamlMember.Invoker.GetType() == typeof(XamlMemberInvoker);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00036CE8 File Offset: 0x00035AE8
		private static bool IsDefaultConverter<TConverterBase>(XamlValueConverter<TConverterBase> converter) where TConverterBase : class
		{
			return converter.GetType() == typeof(XamlValueConverter<TConverterBase>);
		}

		// Token: 0x040003EA RID: 1002
		private bool _memberAccessPermissionDenied;

		// Token: 0x040003EB RID: 1003
		private ClrObjectRuntime _transparentRuntime;

		// Token: 0x040003EC RID: 1004
		private ClrObjectRuntime _elevatedRuntime;

		// Token: 0x040003ED RID: 1005
		private XamlAccessLevel _accessLevel;

		// Token: 0x040003EE RID: 1006
		private XamlSchemaContext _schemaContext;
	}
}
