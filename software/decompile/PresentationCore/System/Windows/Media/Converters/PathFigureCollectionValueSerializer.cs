using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000862 RID: 2146
	public class PathFigureCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06005447 RID: 21575 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005448 RID: 21576 RVA: 0x0019B3F3 File Offset: 0x001999F3
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is PathFigureCollection && ((PathFigureCollection)value).CanSerializeToString();
		}

		// Token: 0x06005449 RID: 21577 RVA: 0x0019B40A File Offset: 0x00199A0A
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return PathFigureCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600544A RID: 21578 RVA: 0x0019B420 File Offset: 0x00199A20
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is PathFigureCollection))
			{
				return base.ConvertToString(value, context);
			}
			PathFigureCollection pathFigureCollection = (PathFigureCollection)value;
			if (!pathFigureCollection.CanSerializeToString())
			{
				return base.ConvertToString(value, context);
			}
			return pathFigureCollection.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
		}
	}
}
