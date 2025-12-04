using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.Schema;

namespace MS.Internal.Xaml.Runtime
{
	// Token: 0x020000BF RID: 191
	internal abstract class XamlRuntime
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000854 RID: 2132
		// (set) Token: 0x06000855 RID: 2133
		public abstract IAddLineInfo LineInfo { get; set; }

		// Token: 0x06000856 RID: 2134
		public abstract object CreateInstance(XamlType xamlType, object[] args);

		// Token: 0x06000857 RID: 2135
		public abstract object CreateWithFactoryMethod(XamlType xamlType, string methodName, object[] args);

		// Token: 0x06000858 RID: 2136
		public abstract object CreateFromValue(ServiceProviderContext serviceContext, XamlValueConverter<TypeConverter> ts, object value, XamlMember property);

		// Token: 0x06000859 RID: 2137
		public abstract bool CanConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance);

		// Token: 0x0600085A RID: 2138
		public abstract bool CanConvertFrom<T>(ITypeDescriptorContext context, TypeConverter converter);

		// Token: 0x0600085B RID: 2139
		public abstract bool CanConvertTo(ITypeDescriptorContext context, TypeConverter converter, Type type);

		// Token: 0x0600085C RID: 2140
		public abstract string ConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance);

		// Token: 0x0600085D RID: 2141
		public abstract T ConvertToValue<T>(ITypeDescriptorContext context, TypeConverter converter, object instance);

		// Token: 0x0600085E RID: 2142
		public abstract object DeferredLoad(ServiceProviderContext serviceContext, XamlValueConverter<XamlDeferringLoader> deferringLoader, XamlReader deferredContent);

		// Token: 0x0600085F RID: 2143
		public abstract XamlReader DeferredSave(IServiceProvider context, XamlValueConverter<XamlDeferringLoader> deferringLoader, object value);

		// Token: 0x06000860 RID: 2144 RVA: 0x00036D10 File Offset: 0x00035B10
		public object GetValue(object obj, XamlMember property)
		{
			return this.GetValue(obj, property, true);
		}

		// Token: 0x06000861 RID: 2145
		public abstract object GetValue(object obj, XamlMember property, bool failIfWriteOnly);

		// Token: 0x06000862 RID: 2146
		public abstract void SetValue(object obj, XamlMember property, object value);

		// Token: 0x06000863 RID: 2147
		public abstract void SetUriBase(XamlType xamlType, object obj, Uri baseUri);

		// Token: 0x06000864 RID: 2148
		public abstract void SetXmlInstance(object inst, XamlMember property, XData xData);

		// Token: 0x06000865 RID: 2149
		public abstract void Add(object collection, XamlType collectionType, object value, XamlType valueXamlType);

		// Token: 0x06000866 RID: 2150
		public abstract void AddToDictionary(object collection, XamlType dictionaryType, object value, XamlType valueXamlType, object key);

		// Token: 0x06000867 RID: 2151
		public abstract IList<object> GetCollectionItems(object collection, XamlType collectionType);

		// Token: 0x06000868 RID: 2152
		public abstract IEnumerable<DictionaryEntry> GetDictionaryItems(object dictionary, XamlType dictionaryType);

		// Token: 0x06000869 RID: 2153
		public abstract int AttachedPropertyCount(object instance);

		// Token: 0x0600086A RID: 2154
		public abstract KeyValuePair<AttachableMemberIdentifier, object>[] GetAttachedProperties(object instance);

		// Token: 0x0600086B RID: 2155
		public abstract void SetConnectionId(object root, int connectionId, object instance);

		// Token: 0x0600086C RID: 2156
		public abstract void InitializationGuard(XamlType xamlType, object obj, bool begin);

		// Token: 0x0600086D RID: 2157
		public abstract object CallProvideValue(MarkupExtension me, IServiceProvider serviceProvider);

		// Token: 0x0600086E RID: 2158
		public abstract ShouldSerializeResult ShouldSerialize(XamlMember member, object instance);

		// Token: 0x0600086F RID: 2159
		public abstract TConverterBase GetConverterInstance<TConverterBase>(XamlValueConverter<TConverterBase> converter) where TConverterBase : class;
	}
}
