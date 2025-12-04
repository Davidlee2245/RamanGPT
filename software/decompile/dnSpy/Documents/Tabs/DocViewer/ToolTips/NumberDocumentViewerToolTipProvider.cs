using System;
using System.Runtime.CompilerServices;
using System.Text;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000648 RID: 1608
	[ExportDocumentViewerToolTipProvider]
	internal sealed class NumberDocumentViewerToolTipProvider : IDocumentViewerToolTipProvider
	{
		// Token: 0x060030E7 RID: 12519 RVA: 0x000C64A0 File Offset: 0x000C46A0
		public object Create(IDocumentViewerToolTipProviderContext context, object @ref)
		{
			if (@ref is sbyte)
			{
				sbyte value = (sbyte)@ref;
				return this.CreateSByte(context, value);
			}
			if (@ref is byte)
			{
				byte value2 = (byte)@ref;
				return this.CreateByte(context, value2);
			}
			if (@ref is short)
			{
				short value3 = (short)@ref;
				return this.CreateInt16(context, value3);
			}
			if (@ref is ushort)
			{
				ushort value4 = (ushort)@ref;
				return this.CreateUInt16(context, value4);
			}
			if (@ref is int)
			{
				int value5 = (int)@ref;
				return this.CreateInt32(context, value5);
			}
			if (@ref is uint)
			{
				uint value6 = (uint)@ref;
				return this.CreateUInt32(context, value6);
			}
			if (@ref is long)
			{
				long value7 = (long)@ref;
				return this.CreateInt64(context, value7);
			}
			if (@ref is ulong)
			{
				ulong value8 = (ulong)@ref;
				return this.CreateUInt64(context, value8);
			}
			if (@ref is float)
			{
				float value9 = (float)@ref;
				return this.CreateSingle(context, value9);
			}
			if (@ref is double)
			{
				double value10 = (double)@ref;
				return this.CreateDouble(context, value10);
			}
			return null;
		}

		// Token: 0x060030E8 RID: 12520 RVA: 0x000C65CC File Offset: 0x000C47CC
		private object Create(IDocumentViewerToolTipProviderContext context, Func<StringBuilder, int, string> toBase)
		{
			ICodeToolTipProvider provider = context.Create();
			provider.Image = new ImageReference?(DsImages.ConstantPublic);
			bool needNewline = false;
			StringBuilder sb = new StringBuilder();
			foreach (ValueTuple<int, int> info in NumberDocumentViewerToolTipProvider.numberBases)
			{
				if (needNewline)
				{
					provider.Output.WriteLine<ICodeToolTipWriter>();
				}
				needNewline = true;
				provider.Output.Write(BoxedTextColor.Text, string.Format(dnSpy_Resources.NumberBaseFormatString, info.Item1));
				provider.Output.Write(BoxedTextColor.Text, " ");
				string numStr = toBase(sb, info.Item1);
				if (info.Item2 != 0)
				{
					numStr = NumberUtils.AddDigitSeparators(sb, numStr, info.Item2, "_");
				}
				provider.Output.Write(BoxedTextColor.Number, numStr);
			}
			return provider.Create();
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000C66B4 File Offset: 0x000C48B4
		private object CreateSByte(IDocumentViewerToolTipProviderContext context, sbyte value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)value));
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000C66E4 File Offset: 0x000C48E4
		private object CreateByte(IDocumentViewerToolTipProviderContext context, byte value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)((ulong)value)));
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000C6714 File Offset: 0x000C4914
		private object CreateInt16(IDocumentViewerToolTipProviderContext context, short value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)value));
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000C6744 File Offset: 0x000C4944
		private object CreateUInt16(IDocumentViewerToolTipProviderContext context, ushort value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)((ulong)value)));
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000C6774 File Offset: 0x000C4974
		private object CreateInt32(IDocumentViewerToolTipProviderContext context, int value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)value));
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x000C67A4 File Offset: 0x000C49A4
		private object CreateUInt32(IDocumentViewerToolTipProviderContext context, uint value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, (long)((ulong)value)));
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000C67D4 File Offset: 0x000C49D4
		private object CreateInt64(IDocumentViewerToolTipProviderContext context, long value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, value));
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x000C6804 File Offset: 0x000C4A04
		private object CreateUInt64(IDocumentViewerToolTipProviderContext context, ulong value)
		{
			return this.Create(context, (StringBuilder sb, int n) => NumberUtils.ToString(sb, n, value));
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x000C6834 File Offset: 0x000C4A34
		private object CreateFloat(IDocumentViewerToolTipProviderContext context, string valueStr, string serializedFormatStr, string serializedValueStr, Func<string> getRawValue)
		{
			ICodeToolTipProvider codeToolTipProvider = context.Create();
			codeToolTipProvider.Image = new ImageReference?(DsImages.ConstantPublic);
			StringBuilder sb = new StringBuilder();
			codeToolTipProvider.Output.Write(BoxedTextColor.Number, valueStr);
			codeToolTipProvider.Output.WriteLine<ICodeToolTipWriter>();
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, serializedFormatStr);
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, ": ");
			codeToolTipProvider.Output.Write(BoxedTextColor.Number, serializedValueStr);
			codeToolTipProvider.Output.WriteLine<ICodeToolTipWriter>();
			string rawValueStr = getRawValue();
			rawValueStr = "0x" + NumberUtils.AddDigitSeparators(sb, rawValueStr, 4, "_");
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, dnSpy_Resources.RawValue);
			codeToolTipProvider.Output.Write(BoxedTextColor.Text, " ");
			codeToolTipProvider.Output.Write(BoxedTextColor.Number, rawValueStr);
			return codeToolTipProvider.Create();
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x000C6920 File Offset: 0x000C4B20
		private object CreateSingle(IDocumentViewerToolTipProviderContext context, float value)
		{
			uint rawValue = BitConverter.ToUInt32(BitConverter.GetBytes(value), 0);
			return this.CreateFloat(context, value.ToString(), "G9", value.ToString("G9"), () => rawValue.ToString("X8"));
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000C6970 File Offset: 0x000C4B70
		private object CreateDouble(IDocumentViewerToolTipProviderContext context, double value)
		{
			ulong rawValue = BitConverter.ToUInt64(BitConverter.GetBytes(value), 0);
			return this.CreateFloat(context, value.ToString(), "G17", value.ToString("G17"), () => rawValue.ToString("X16"));
		}

		// Token: 0x040012C8 RID: 4808
		[TupleElementNames(new string[]
		{
			"base",
			"groupSize"
		})]
		private static readonly ValueTuple<int, int>[] numberBases = new ValueTuple<int, int>[]
		{
			new ValueTuple<int, int>(2, 4),
			new ValueTuple<int, int>(8, 4),
			new ValueTuple<int, int>(10, 3),
			new ValueTuple<int, int>(16, 4)
		};
	}
}
