using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Linq
{
	// Token: 0x0200000F RID: 15
	[Nullable(0)]
	[NullableContext(1)]
	public static class Enumerable
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00009E36 File Offset: 0x00008E36
		public static IEnumerable<TResult> Empty<[Nullable(2)] TResult>()
		{
			return EmptyPartition<TResult>.Instance;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00009E40 File Offset: 0x00008E40
		private static IEnumerable<TSource> SkipIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			IList<TSource> list = source as IList<TSource>;
			if (list == null)
			{
				return new Enumerable.EnumerablePartition<TSource>(source, count, -1);
			}
			return new Enumerable.ListPartition<TSource>(list, count, int.MaxValue);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00009E70 File Offset: 0x00008E70
		private static IEnumerable<TSource> SkipLastEnumerableFactory<TSource>(IEnumerable<TSource> source, int count)
		{
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				int count2 = partition.GetCount(true);
				if (count2 >= 0)
				{
					if (count2 - count <= 0)
					{
						return EmptyPartition<TSource>.Instance;
					}
					return partition.Take(count2 - count);
				}
			}
			else
			{
				IList<TSource> list = source as IList<TSource>;
				if (list != null)
				{
					int count3 = list.Count;
					if (count3 <= count)
					{
						return EmptyPartition<TSource>.Instance;
					}
					return new Enumerable.ListPartition<TSource>(list, 0, count3 - count - 1);
				}
			}
			return Enumerable.SkipLastIterator<TSource>(source, count);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00009EDC File Offset: 0x00008EDC
		private static IEnumerable<TSource> TakeIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				return partition.Take(count);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list == null)
			{
				return new Enumerable.EnumerablePartition<TSource>(source, 0, count - 1);
			}
			return new Enumerable.ListPartition<TSource>(list, 0, count - 1);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00009F20 File Offset: 0x00008F20
		private static IEnumerable<TSource> TakeLastEnumerableFactory<TSource>(IEnumerable<TSource> source, int count)
		{
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				int count2 = partition.GetCount(true);
				if (count2 >= 0)
				{
					if (count2 - count <= 0)
					{
						return partition;
					}
					return partition.Skip(count2 - count);
				}
			}
			else
			{
				IList<TSource> list = source as IList<TSource>;
				if (list != null)
				{
					int count3 = list.Count;
					if (count3 > count)
					{
						return new Enumerable.ListPartition<TSource>(list, count3 - count, count3);
					}
					return new Enumerable.ListPartition<TSource>(list, 0, count3);
				}
			}
			return Enumerable.TakeLastIterator<TSource>(source, count);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00009F88 File Offset: 0x00008F88
		public static TSource Aggregate<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, TSource> func)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (func == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.func);
			}
			TSource result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				TSource tsource = enumerator.Current;
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					tsource = func(tsource, arg);
				}
				result = tsource;
			}
			return result;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00009FFC File Offset: 0x00008FFC
		public static TAccumulate Aggregate<[Nullable(2)] TSource, [Nullable(2)] TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (func == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.func);
			}
			TAccumulate taccumulate = seed;
			foreach (TSource arg in source)
			{
				taccumulate = func(taccumulate, arg);
			}
			return taccumulate;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000A05C File Offset: 0x0000905C
		public static TResult Aggregate<[Nullable(2)] TSource, [Nullable(2)] TAccumulate, [Nullable(2)] TResult>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (func == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.func);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			TAccumulate taccumulate = seed;
			foreach (TSource arg in source)
			{
				taccumulate = func(taccumulate, arg);
			}
			return resultSelector(taccumulate);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000A0CC File Offset: 0x000090CC
		public static bool Any<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			ICollection<TSource> collection = source as ICollection<TSource>;
			if (collection != null)
			{
				return collection.Count != 0;
			}
			IIListProvider<TSource> iilistProvider = source as IIListProvider<TSource>;
			if (iilistProvider != null)
			{
				int count = iilistProvider.GetCount(true);
				if (count >= 0)
				{
					return count != 0;
				}
			}
			else
			{
				ICollection collection2 = source as ICollection;
				if (collection2 != null)
				{
					return collection2.Count != 0;
				}
			}
			bool result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				result = enumerator.MoveNext();
			}
			return result;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000A158 File Offset: 0x00009158
		public static bool Any<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			foreach (TSource arg in source)
			{
				if (predicate(arg))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000A1C0 File Offset: 0x000091C0
		public static bool All<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			foreach (TSource arg in source)
			{
				if (!predicate(arg))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000A228 File Offset: 0x00009228
		public static IEnumerable<TSource> Append<[Nullable(2)] TSource>(this IEnumerable<TSource> source, TSource element)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			Enumerable.AppendPrependIterator<TSource> appendPrependIterator = source as Enumerable.AppendPrependIterator<TSource>;
			if (appendPrependIterator == null)
			{
				return new Enumerable.AppendPrepend1Iterator<TSource>(source, element, true);
			}
			return appendPrependIterator.Append(element);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000A25C File Offset: 0x0000925C
		public static IEnumerable<TSource> Prepend<[Nullable(2)] TSource>(this IEnumerable<TSource> source, TSource element)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			Enumerable.AppendPrependIterator<TSource> appendPrependIterator = source as Enumerable.AppendPrependIterator<TSource>;
			if (appendPrependIterator == null)
			{
				return new Enumerable.AppendPrepend1Iterator<TSource>(source, element, false);
			}
			return appendPrependIterator.Prepend(element);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000A290 File Offset: 0x00009290
		public static double Average(this IEnumerable<int> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double result;
			using (IEnumerator<int> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				long num = (long)enumerator.Current;
				long num2 = 1L;
				checked
				{
					while (enumerator.MoveNext())
					{
						int num3 = enumerator.Current;
						num += unchecked((long)num3);
						num2 += 1L;
					}
					result = (double)num / (double)num2;
				}
			}
			return result;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000A304 File Offset: 0x00009304
		public static double? Average(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			foreach (int? num in source)
			{
				if (num != null)
				{
					long num2 = (long)num.GetValueOrDefault();
					long num3 = 1L;
					checked
					{
						IEnumerator<int?> enumerator;
						while (enumerator.MoveNext())
						{
							num = enumerator.Current;
							if (num != null)
							{
								num2 += unchecked((long)num.GetValueOrDefault());
								num3 += 1L;
							}
						}
						return new double?((double)num2 / (double)num3);
					}
				}
			}
			return null;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000A3AC File Offset: 0x000093AC
		public static double Average(this IEnumerable<long> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			checked
			{
				double result;
				using (IEnumerator<long> enumerator = source.GetEnumerator())
				{
					if (!enumerator.MoveNext())
					{
						ThrowHelper.ThrowNoElementsException();
					}
					long num = enumerator.Current;
					long num2 = 1L;
					while (enumerator.MoveNext())
					{
						long num3 = enumerator.Current;
						num += num3;
						num2 += 1L;
					}
					result = (double)num / (double)num2;
				}
				return result;
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000A41C File Offset: 0x0000941C
		public static double? Average(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			checked
			{
				foreach (long? num in source)
				{
					if (num != null)
					{
						long num2 = num.GetValueOrDefault();
						long num3 = 1L;
						IEnumerator<long?> enumerator;
						while (enumerator.MoveNext())
						{
							num = enumerator.Current;
							if (num != null)
							{
								num2 += num.GetValueOrDefault();
								num3 += 1L;
							}
						}
						return new double?((double)num2 / (double)num3);
					}
				}
				return null;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000A4C0 File Offset: 0x000094C0
		public static float Average(this IEnumerable<float> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			float result;
			using (IEnumerator<float> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				double num = (double)enumerator.Current;
				long num2 = 1L;
				while (enumerator.MoveNext())
				{
					float num3 = enumerator.Current;
					num += (double)num3;
					num2 += 1L;
				}
				result = (float)(num / (double)num2);
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000A534 File Offset: 0x00009534
		public static float? Average(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			foreach (float? num in source)
			{
				if (num != null)
				{
					double num2 = (double)num.GetValueOrDefault();
					long num3 = 1L;
					IEnumerator<float?> enumerator;
					while (enumerator.MoveNext())
					{
						num = enumerator.Current;
						if (num != null)
						{
							num2 += (double)num.GetValueOrDefault();
							checked
							{
								num3 += 1L;
							}
						}
					}
					return new float?((float)(num2 / (double)num3));
				}
			}
			return null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000A5DC File Offset: 0x000095DC
		public static double Average(this IEnumerable<double> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double result;
			using (IEnumerator<double> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				double num = enumerator.Current;
				long num2 = 1L;
				while (enumerator.MoveNext())
				{
					double num3 = enumerator.Current;
					num += num3;
					num2 += 1L;
				}
				result = num / (double)num2;
			}
			return result;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000A64C File Offset: 0x0000964C
		public static double? Average(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			foreach (double? num in source)
			{
				if (num != null)
				{
					double num2 = num.GetValueOrDefault();
					long num3 = 1L;
					IEnumerator<double?> enumerator;
					while (enumerator.MoveNext())
					{
						num = enumerator.Current;
						if (num != null)
						{
							num2 += num.GetValueOrDefault();
							checked
							{
								num3 += 1L;
							}
						}
					}
					return new double?(num2 / (double)num3);
				}
			}
			return null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000A6F0 File Offset: 0x000096F0
		public static decimal Average(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal result;
			using (IEnumerator<decimal> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				decimal d = enumerator.Current;
				long num = 1L;
				while (enumerator.MoveNext())
				{
					decimal d2 = enumerator.Current;
					d += d2;
					num += 1L;
				}
				result = d / num;
			}
			return result;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000A76C File Offset: 0x0000976C
		public static decimal? Average(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			foreach (decimal? num in source)
			{
				if (num != null)
				{
					decimal d = num.GetValueOrDefault();
					long num2 = 1L;
					IEnumerator<decimal?> enumerator;
					while (enumerator.MoveNext())
					{
						num = enumerator.Current;
						if (num != null)
						{
							d += num.GetValueOrDefault();
							num2 += 1L;
						}
					}
					return new decimal?(d / num2);
				}
			}
			return null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000A81C File Offset: 0x0000981C
		public static double Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				long num = (long)selector(enumerator.Current);
				long num2 = 1L;
				checked
				{
					while (enumerator.MoveNext())
					{
						TSource arg = enumerator.Current;
						num += unchecked((long)selector(arg));
						num2 += 1L;
					}
					result = (double)num / (double)num2;
				}
			}
			return result;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000A8A4 File Offset: 0x000098A4
		public static double? Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			foreach (TSource arg in source)
			{
				int? num = selector(arg);
				if (num != null)
				{
					long num2 = (long)num.GetValueOrDefault();
					long num3 = 1L;
					checked
					{
						IEnumerator<TSource> enumerator;
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							num = selector(arg2);
							if (num != null)
							{
								num2 += unchecked((long)num.GetValueOrDefault());
								num3 += 1L;
							}
						}
						return new double?((double)num2 / (double)num3);
					}
				}
			}
			return null;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000A960 File Offset: 0x00009960
		public static double Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			checked
			{
				double result;
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					if (!enumerator.MoveNext())
					{
						ThrowHelper.ThrowNoElementsException();
					}
					long num = selector(enumerator.Current);
					long num2 = 1L;
					while (enumerator.MoveNext())
					{
						TSource arg = enumerator.Current;
						num += selector(arg);
						num2 += 1L;
					}
					result = (double)num / (double)num2;
				}
				return result;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000A9E8 File Offset: 0x000099E8
		public static double? Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			checked
			{
				foreach (TSource arg in source)
				{
					long? num = selector(arg);
					if (num != null)
					{
						long num2 = num.GetValueOrDefault();
						long num3 = 1L;
						IEnumerator<TSource> enumerator;
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							num = selector(arg2);
							if (num != null)
							{
								num2 += num.GetValueOrDefault();
								num3 += 1L;
							}
						}
						return new double?((double)num2 / (double)num3);
					}
				}
				return null;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000AAA4 File Offset: 0x00009AA4
		public static float Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			float result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				double num = (double)selector(enumerator.Current);
				long num2 = 1L;
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					num += (double)selector(arg);
					num2 += 1L;
				}
				result = (float)(num / (double)num2);
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000AB2C File Offset: 0x00009B2C
		public static float? Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			foreach (TSource arg in source)
			{
				float? num = selector(arg);
				if (num != null)
				{
					double num2 = (double)num.GetValueOrDefault();
					long num3 = 1L;
					IEnumerator<TSource> enumerator;
					while (enumerator.MoveNext())
					{
						TSource arg2 = enumerator.Current;
						num = selector(arg2);
						if (num != null)
						{
							num2 += (double)num.GetValueOrDefault();
							checked
							{
								num3 += 1L;
							}
						}
					}
					return new float?((float)(num2 / (double)num3));
				}
			}
			return null;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000ABE8 File Offset: 0x00009BE8
		public static double Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				double num = selector(enumerator.Current);
				long num2 = 1L;
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					num += selector(arg);
					num2 += 1L;
				}
				result = num / (double)num2;
			}
			return result;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000AC70 File Offset: 0x00009C70
		public static double? Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			foreach (TSource arg in source)
			{
				double? num = selector(arg);
				if (num != null)
				{
					double num2 = num.GetValueOrDefault();
					long num3 = 1L;
					IEnumerator<TSource> enumerator;
					while (enumerator.MoveNext())
					{
						TSource arg2 = enumerator.Current;
						num = selector(arg2);
						if (num != null)
						{
							num2 += num.GetValueOrDefault();
							checked
							{
								num3 += 1L;
							}
						}
					}
					return new double?(num2 / (double)num3);
				}
			}
			return null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000AD28 File Offset: 0x00009D28
		public static decimal Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal result;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				decimal d = selector(enumerator.Current);
				long num = 1L;
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					d += selector(arg);
					num += 1L;
				}
				result = d / num;
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000ADBC File Offset: 0x00009DBC
		public static decimal? Average<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			foreach (TSource arg in source)
			{
				decimal? num = selector(arg);
				if (num != null)
				{
					decimal d = num.GetValueOrDefault();
					long num2 = 1L;
					IEnumerator<TSource> enumerator;
					while (enumerator.MoveNext())
					{
						TSource arg2 = enumerator.Current;
						num = selector(arg2);
						if (num != null)
						{
							d += num.GetValueOrDefault();
							num2 += 1L;
						}
					}
					return new decimal?(d / num2);
				}
			}
			return null;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000AE80 File Offset: 0x00009E80
		public static IEnumerable<TResult> OfType<[Nullable(2)] TResult>(this IEnumerable source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return Enumerable.OfTypeIterator<TResult>(source);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000AE92 File Offset: 0x00009E92
		private static IEnumerable<TResult> OfTypeIterator<TResult>(IEnumerable source)
		{
			foreach (object obj in source)
			{
				if (obj is TResult)
				{
					TResult tresult = (TResult)((object)obj);
					yield return tresult;
				}
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000AEA4 File Offset: 0x00009EA4
		[return: Nullable(new byte[]
		{
			1,
			0
		})]
		public static IEnumerable<TResult> Cast<[Nullable(2)] TResult>(this IEnumerable source)
		{
			IEnumerable<TResult> enumerable = source as IEnumerable<TResult>;
			if (enumerable != null)
			{
				return enumerable;
			}
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return Enumerable.CastIterator<TResult>(source);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000AECD File Offset: 0x00009ECD
		private static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source)
		{
			foreach (object obj in source)
			{
				yield return (TResult)((object)obj);
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000AEE0 File Offset: 0x00009EE0
		public static IEnumerable<TSource> Concat<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			Enumerable.ConcatIterator<TSource> concatIterator = first as Enumerable.ConcatIterator<TSource>;
			if (concatIterator == null)
			{
				return new Enumerable.Concat2Iterator<TSource>(first, second);
			}
			return concatIterator.Concat(second);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000AF1C File Offset: 0x00009F1C
		public static bool Contains<[Nullable(2)] TSource>(this IEnumerable<TSource> source, TSource value)
		{
			ICollection<TSource> collection = source as ICollection<TSource>;
			if (collection == null)
			{
				return source.Contains(value, null);
			}
			return collection.Contains(value);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000AF44 File Offset: 0x00009F44
		public static bool Contains<[Nullable(2)] TSource>(this IEnumerable<TSource> source, TSource value, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (comparer == null)
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TSource x = enumerator.Current;
						if (EqualityComparer<TSource>.Default.Equals(x, value))
						{
							return true;
						}
					}
					return false;
				}
			}
			foreach (TSource x2 in source)
			{
				if (comparer.Equals(x2, value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000AFE8 File Offset: 0x00009FE8
		public static int Count<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			ICollection<TSource> collection = source as ICollection<TSource>;
			if (collection != null)
			{
				return collection.Count;
			}
			IIListProvider<TSource> iilistProvider = source as IIListProvider<TSource>;
			if (iilistProvider != null)
			{
				return iilistProvider.GetCount(false);
			}
			ICollection collection2 = source as ICollection;
			if (collection2 != null)
			{
				return collection2.Count;
			}
			int num = 0;
			checked
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000B06C File Offset: 0x0000A06C
		public static int Count<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			int num = 0;
			checked
			{
				foreach (TSource arg in source)
				{
					if (predicate(arg))
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000B0D4 File Offset: 0x0000A0D4
		public static long LongCount<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num = 0L;
			checked
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						num += 1L;
					}
				}
				return num;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000B124 File Offset: 0x0000A124
		public static long LongCount<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			long num = 0L;
			checked
			{
				foreach (TSource arg in source)
				{
					if (predicate(arg))
					{
						num += 1L;
					}
				}
				return num;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000B18C File Offset: 0x0000A18C
		[return: Nullable(new byte[]
		{
			1,
			2
		})]
		public static IEnumerable<TSource> DefaultIfEmpty<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			return source.DefaultIfEmpty(default(TSource));
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000B1A8 File Offset: 0x0000A1A8
		public static IEnumerable<TSource> DefaultIfEmpty<[Nullable(2)] TSource>(this IEnumerable<TSource> source, TSource defaultValue)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return new Enumerable.DefaultIfEmptyIterator<TSource>(source, defaultValue);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000B1BB File Offset: 0x0000A1BB
		public static IEnumerable<TSource> Distinct<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			return source.Distinct(null);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x0000B1C4 File Offset: 0x0000A1C4
		public static IEnumerable<TSource> Distinct<[Nullable(2)] TSource>(this IEnumerable<TSource> source, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return new Enumerable.DistinctIterator<TSource>(source, comparer);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000B1D8 File Offset: 0x0000A1D8
		public static TSource ElementAt<[Nullable(2)] TSource>(this IEnumerable<TSource> source, int index)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				bool flag;
				TSource result = partition.TryGetElementAt(index, out flag);
				if (flag)
				{
					return result;
				}
			}
			else
			{
				IList<TSource> list = source as IList<TSource>;
				if (list != null)
				{
					return list[index];
				}
				if (index >= 0)
				{
					using (IEnumerator<TSource> enumerator = source.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (index == 0)
							{
								return enumerator.Current;
							}
							index--;
						}
					}
				}
			}
			ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
			return default(TSource);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000B278 File Offset: 0x0000A278
		[NullableContext(2)]
		public static TSource ElementAtOrDefault<TSource>([Nullable(1)] this IEnumerable<TSource> source, int index)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				bool flag;
				return partition.TryGetElementAt(index, out flag);
			}
			if (index >= 0)
			{
				IList<TSource> list = source as IList<TSource>;
				if (list != null)
				{
					if (index < list.Count)
					{
						return list[index];
					}
				}
				else
				{
					using (IEnumerator<TSource> enumerator = source.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (index == 0)
							{
								return enumerator.Current;
							}
							index--;
						}
					}
				}
			}
			return default(TSource);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000B310 File Offset: 0x0000A310
		public static IEnumerable<TSource> AsEnumerable<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			return source;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000B313 File Offset: 0x0000A313
		public static IEnumerable<TSource> Except<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			return Enumerable.ExceptIterator<TSource>(first, second, null);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000B330 File Offset: 0x0000A330
		public static IEnumerable<TSource> Except<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			return Enumerable.ExceptIterator<TSource>(first, second, comparer);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000B34D File Offset: 0x0000A34D
		private static IEnumerable<TSource> ExceptIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			Set<TSource> set = new Set<TSource>(comparer);
			set.UnionWith(second);
			foreach (TSource tsource in first)
			{
				if (set.Add(tsource))
				{
					yield return tsource;
				}
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000B36C File Offset: 0x0000A36C
		public static TSource First<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			bool flag;
			TSource result = source.TryGetFirst(out flag);
			if (!flag)
			{
				ThrowHelper.ThrowNoElementsException();
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000B38C File Offset: 0x0000A38C
		public static TSource First<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			bool flag;
			TSource result = source.TryGetFirst(predicate, out flag);
			if (!flag)
			{
				ThrowHelper.ThrowNoMatchException();
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000B3AC File Offset: 0x0000A3AC
		[NullableContext(2)]
		public static TSource FirstOrDefault<TSource>([Nullable(1)] this IEnumerable<TSource> source)
		{
			bool flag;
			return source.TryGetFirst(out flag);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000B3C4 File Offset: 0x0000A3C4
		[return: Nullable(2)]
		public static TSource FirstOrDefault<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			bool flag;
			return source.TryGetFirst(predicate, out flag);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000B3DC File Offset: 0x0000A3DC
		private static TSource TryGetFirst<TSource>(this IEnumerable<TSource> source, out bool found)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				return partition.TryGetFirst(out found);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list != null)
			{
				if (list.Count > 0)
				{
					found = true;
					return list[0];
				}
			}
			else
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						found = true;
						return enumerator.Current;
					}
				}
			}
			found = false;
			return default(TSource);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000B46C File Offset: 0x0000A46C
		private static TSource TryGetFirst<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate, out bool found)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					found = true;
					return tsource;
				}
			}
			found = false;
			return default(TSource);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000B4E0 File Offset: 0x0000A4E0
		public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return new GroupedEnumerable<TSource, TKey>(source, keySelector, null);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000B4EA File Offset: 0x0000A4EA
		public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			return new GroupedEnumerable<TSource, TKey>(source, keySelector, comparer);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000B4F4 File Offset: 0x0000A4F4
		public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
		{
			return new GroupedEnumerable<TSource, TKey, TElement>(source, keySelector, elementSelector, null);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000B4FF File Offset: 0x0000A4FF
		public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			return new GroupedEnumerable<TSource, TKey, TElement>(source, keySelector, elementSelector, comparer);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000B50A File Offset: 0x0000A50A
		public static IEnumerable<TResult> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TKey, IEnumerable<TSource>, TResult> resultSelector)
		{
			return new GroupedResultEnumerable<TSource, TKey, TResult>(source, keySelector, resultSelector, null);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000B515 File Offset: 0x0000A515
		public static IEnumerable<TResult> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
		{
			return new GroupedResultEnumerable<TSource, TKey, TElement, TResult>(source, keySelector, elementSelector, resultSelector, null);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000B521 File Offset: 0x0000A521
		public static IEnumerable<TResult> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TKey, IEnumerable<TSource>, TResult> resultSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			return new GroupedResultEnumerable<TSource, TKey, TResult>(source, keySelector, resultSelector, comparer);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000B52C File Offset: 0x0000A52C
		public static IEnumerable<TResult> GroupBy<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			return new GroupedResultEnumerable<TSource, TKey, TElement, TResult>(source, keySelector, elementSelector, resultSelector, comparer);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000B539 File Offset: 0x0000A539
		public static IEnumerable<TResult> GroupJoin<[Nullable(2)] TOuter, [Nullable(2)] TInner, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
		{
			if (outer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outer);
			}
			if (inner == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.inner);
			}
			if (outerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outerKeySelector);
			}
			if (innerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.innerKeySelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.GroupJoinIterator<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, null);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000B578 File Offset: 0x0000A578
		public static IEnumerable<TResult> GroupJoin<[Nullable(2)] TOuter, [Nullable(2)] TInner, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (outer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outer);
			}
			if (inner == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.inner);
			}
			if (outerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outerKeySelector);
			}
			if (innerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.innerKeySelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.GroupJoinIterator<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000B5B8 File Offset: 0x0000A5B8
		private static IEnumerable<TResult> GroupJoinIterator<TOuter, TInner, TKey, TResult>(IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, IEqualityComparer<TKey> comparer)
		{
			using (IEnumerator<TOuter> e = outer.GetEnumerator())
			{
				if (e.MoveNext())
				{
					Lookup<TKey, TInner> lookup = Lookup<TKey, TInner>.CreateForJoin(inner, innerKeySelector, comparer);
					do
					{
						TOuter touter = e.Current;
						yield return resultSelector(touter, lookup[outerKeySelector(touter)]);
					}
					while (e.MoveNext());
					lookup = null;
				}
			}
			IEnumerator<TOuter> e = null;
			yield break;
			yield break;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000B5ED File Offset: 0x0000A5ED
		public static IEnumerable<TSource> Intersect<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			return Enumerable.IntersectIterator<TSource>(first, second, null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000B60A File Offset: 0x0000A60A
		public static IEnumerable<TSource> Intersect<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			return Enumerable.IntersectIterator<TSource>(first, second, comparer);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000B627 File Offset: 0x0000A627
		private static IEnumerable<TSource> IntersectIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
		{
			Set<TSource> set = new Set<TSource>(comparer);
			set.UnionWith(second);
			foreach (TSource tsource in first)
			{
				if (set.Remove(tsource))
				{
					yield return tsource;
				}
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000B645 File Offset: 0x0000A645
		public static IEnumerable<TResult> Join<[Nullable(2)] TOuter, [Nullable(2)] TInner, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector)
		{
			if (outer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outer);
			}
			if (inner == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.inner);
			}
			if (outerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outerKeySelector);
			}
			if (innerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.innerKeySelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.JoinIterator<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, null);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000B684 File Offset: 0x0000A684
		public static IEnumerable<TResult> Join<[Nullable(2)] TOuter, [Nullable(2)] TInner, [Nullable(2)] TKey, [Nullable(2)] TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (outer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outer);
			}
			if (inner == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.inner);
			}
			if (outerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.outerKeySelector);
			}
			if (innerKeySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.innerKeySelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.JoinIterator<TOuter, TInner, TKey, TResult>(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000B6C4 File Offset: 0x0000A6C4
		private static IEnumerable<TResult> JoinIterator<TOuter, TInner, TKey, TResult>(IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey> comparer)
		{
			using (IEnumerator<TOuter> e = outer.GetEnumerator())
			{
				if (e.MoveNext())
				{
					Lookup<TKey, TInner> lookup = Lookup<TKey, TInner>.CreateForJoin(inner, innerKeySelector, comparer);
					if (lookup.Count != 0)
					{
						do
						{
							TOuter item = e.Current;
							Grouping<TKey, TInner> grouping = lookup.GetGrouping(outerKeySelector(item), false);
							if (grouping != null)
							{
								int count = grouping._count;
								TInner[] elements = grouping._elements;
								int num;
								for (int i = 0; i != count; i = num)
								{
									yield return resultSelector(item, elements[i]);
									num = i + 1;
								}
								elements = null;
							}
							item = default(TOuter);
						}
						while (e.MoveNext());
					}
					lookup = null;
				}
			}
			IEnumerator<TOuter> e = null;
			yield break;
			yield break;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000B6FC File Offset: 0x0000A6FC
		public static TSource Last<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			bool flag;
			TSource result = source.TryGetLast(out flag);
			if (!flag)
			{
				ThrowHelper.ThrowNoElementsException();
			}
			return result;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B71C File Offset: 0x0000A71C
		public static TSource Last<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			bool flag;
			TSource result = source.TryGetLast(predicate, out flag);
			if (!flag)
			{
				ThrowHelper.ThrowNoMatchException();
			}
			return result;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000B73C File Offset: 0x0000A73C
		[NullableContext(2)]
		public static TSource LastOrDefault<TSource>([Nullable(1)] this IEnumerable<TSource> source)
		{
			bool flag;
			return source.TryGetLast(out flag);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000B754 File Offset: 0x0000A754
		[return: Nullable(2)]
		public static TSource LastOrDefault<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			bool flag;
			return source.TryGetLast(predicate, out flag);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000B76C File Offset: 0x0000A76C
		private static TSource TryGetLast<TSource>(this IEnumerable<TSource> source, out bool found)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IPartition<TSource> partition = source as IPartition<TSource>;
			if (partition != null)
			{
				return partition.TryGetLast(out found);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list != null)
			{
				int count = list.Count;
				if (count > 0)
				{
					found = true;
					return list[count - 1];
				}
			}
			else
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						TSource result;
						do
						{
							result = enumerator.Current;
						}
						while (enumerator.MoveNext());
						found = true;
						return result;
					}
				}
			}
			found = false;
			return default(TSource);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000B80C File Offset: 0x0000A80C
		private static TSource TryGetLast<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate, out bool found)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			OrderedEnumerable<TSource> orderedEnumerable = source as OrderedEnumerable<TSource>;
			if (orderedEnumerable != null)
			{
				return orderedEnumerable.TryGetLast(predicate, out found);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list != null)
			{
				for (int i = list.Count - 1; i >= 0; i--)
				{
					TSource tsource = list[i];
					if (predicate(tsource))
					{
						found = true;
						return tsource;
					}
				}
			}
			else
			{
				foreach (TSource tsource2 in source)
				{
					if (predicate(tsource2))
					{
						IEnumerator<TSource> enumerator;
						while (enumerator.MoveNext())
						{
							TSource tsource3 = enumerator.Current;
							if (predicate(tsource3))
							{
								tsource2 = tsource3;
							}
						}
						found = true;
						return tsource2;
					}
				}
			}
			found = false;
			return default(TSource);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000B8F4 File Offset: 0x0000A8F4
		public static ILookup<TKey, TSource> ToLookup<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return source.ToLookup(keySelector, null);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000B8FE File Offset: 0x0000A8FE
		public static ILookup<TKey, TSource> ToLookup<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			return Lookup<TKey, TSource>.Create(source, keySelector, comparer);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000B91C File Offset: 0x0000A91C
		public static ILookup<TKey, TElement> ToLookup<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
		{
			return source.ToLookup(keySelector, elementSelector, null);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000B927 File Offset: 0x0000A927
		public static ILookup<TKey, TElement> ToLookup<[Nullable(2)] TSource, [Nullable(2)] TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			if (elementSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.elementSelector);
			}
			return Lookup<TKey, TElement>.Create<TSource>(source, keySelector, elementSelector, comparer);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000B950 File Offset: 0x0000A950
		public static int Max(this IEnumerable<int> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int num;
			using (IEnumerator<int> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					int num2 = enumerator.Current;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000B9B8 File Offset: 0x0000A9B8
		public static int? Max(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int? result = null;
			using (IEnumerator<int?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						int num = result.GetValueOrDefault();
						if (num >= 0)
						{
							while (enumerator.MoveNext())
							{
								int? num2 = enumerator.Current;
								int valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault > num)
								{
									num = valueOrDefault;
									result = num2;
								}
							}
							return result;
						}
						while (enumerator.MoveNext())
						{
							int? num3 = enumerator.Current;
							int valueOrDefault2 = num3.GetValueOrDefault();
							if (num3 != null & valueOrDefault2 > num)
							{
								num = valueOrDefault2;
								result = num3;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000BA80 File Offset: 0x0000AA80
		public static long Max(this IEnumerable<long> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num;
			using (IEnumerator<long> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					long num2 = enumerator.Current;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000BAE8 File Offset: 0x0000AAE8
		public static long? Max(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long? result = null;
			using (IEnumerator<long?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						long num = result.GetValueOrDefault();
						if (num >= 0L)
						{
							while (enumerator.MoveNext())
							{
								long? num2 = enumerator.Current;
								long valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault > num)
								{
									num = valueOrDefault;
									result = num2;
								}
							}
							return result;
						}
						while (enumerator.MoveNext())
						{
							long? num3 = enumerator.Current;
							long valueOrDefault2 = num3.GetValueOrDefault();
							if (num3 != null & valueOrDefault2 > num)
							{
								num = valueOrDefault2;
								result = num3;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000BBB0 File Offset: 0x0000ABB0
		public static double Max(this IEnumerable<double> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num;
			using (IEnumerator<double> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (double.IsNaN(num))
				{
					if (!enumerator.MoveNext())
					{
						return num;
					}
					num = enumerator.Current;
				}
				while (enumerator.MoveNext())
				{
					double num2 = enumerator.Current;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000BC38 File Offset: 0x0000AC38
		public static double? Max(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double? result = null;
			using (IEnumerator<double?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						double num = result.GetValueOrDefault();
						while (double.IsNaN(num))
						{
							if (!enumerator.MoveNext())
							{
								return result;
							}
							double? num2 = enumerator.Current;
							if (num2 != null)
							{
								double? num3;
								result = (num3 = num2);
								num = num3.GetValueOrDefault();
							}
						}
						while (enumerator.MoveNext())
						{
							double? num4 = enumerator.Current;
							double valueOrDefault = num4.GetValueOrDefault();
							if (num4 != null & valueOrDefault > num)
							{
								num = valueOrDefault;
								result = num4;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000BD0C File Offset: 0x0000AD0C
		public static float Max(this IEnumerable<float> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			float num;
			using (IEnumerator<float> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (float.IsNaN(num))
				{
					if (!enumerator.MoveNext())
					{
						return num;
					}
					num = enumerator.Current;
				}
				while (enumerator.MoveNext())
				{
					float num2 = enumerator.Current;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000BD94 File Offset: 0x0000AD94
		public static float? Max(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			float? result = null;
			using (IEnumerator<float?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						float num = result.GetValueOrDefault();
						while (float.IsNaN(num))
						{
							if (!enumerator.MoveNext())
							{
								return result;
							}
							float? num2 = enumerator.Current;
							if (num2 != null)
							{
								float? num3;
								result = (num3 = num2);
								num = num3.GetValueOrDefault();
							}
						}
						while (enumerator.MoveNext())
						{
							float? num4 = enumerator.Current;
							float valueOrDefault = num4.GetValueOrDefault();
							if (num4 != null & valueOrDefault > num)
							{
								num = valueOrDefault;
								result = num4;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000BE68 File Offset: 0x0000AE68
		public static decimal Max(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal num;
			using (IEnumerator<decimal> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					decimal num2 = enumerator.Current;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000BED4 File Offset: 0x0000AED4
		public static decimal? Max(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal? result = null;
			using (IEnumerator<decimal?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						decimal d = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							decimal? num = enumerator.Current;
							decimal valueOrDefault = num.GetValueOrDefault();
							if (num != null && valueOrDefault > d)
							{
								d = valueOrDefault;
								result = num;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000BF74 File Offset: 0x0000AF74
		[NullableContext(2)]
		public static TSource Max<TSource>([Nullable(1)] this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			Comparer<TSource> @default = Comparer<TSource>.Default;
			TSource tsource = default(TSource);
			if (tsource == null)
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						tsource = enumerator.Current;
						if (tsource != null)
						{
							while (enumerator.MoveNext())
							{
								TSource tsource2 = enumerator.Current;
								if (tsource2 != null && @default.Compare(tsource2, tsource) > 0)
								{
									tsource = tsource2;
								}
							}
							return tsource;
						}
					}
					return tsource;
				}
			}
			using (IEnumerator<TSource> enumerator2 = source.GetEnumerator())
			{
				if (!enumerator2.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				tsource = enumerator2.Current;
				while (enumerator2.MoveNext())
				{
					TSource tsource3 = enumerator2.Current;
					if (@default.Compare(tsource3, tsource) > 0)
					{
						tsource = tsource3;
					}
				}
			}
			return tsource;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000C06C File Offset: 0x0000B06C
		public static int Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					int num2 = selector(arg);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000C0E8 File Offset: 0x0000B0E8
		public static int? Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						int num = result.GetValueOrDefault();
						if (num >= 0)
						{
							while (enumerator.MoveNext())
							{
								TSource arg2 = enumerator.Current;
								int? num2 = selector(arg2);
								int valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault > num)
								{
									num = valueOrDefault;
									result = num2;
								}
							}
							return result;
						}
						while (enumerator.MoveNext())
						{
							TSource arg3 = enumerator.Current;
							int? num3 = selector(arg3);
							int valueOrDefault2 = num3.GetValueOrDefault();
							if (num3 != null & valueOrDefault2 > num)
							{
								num = valueOrDefault2;
								result = num3;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000C1CC File Offset: 0x0000B1CC
		public static long Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			long num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					long num2 = selector(arg);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000C248 File Offset: 0x0000B248
		public static long? Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			long? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						long num = result.GetValueOrDefault();
						if (num >= 0L)
						{
							while (enumerator.MoveNext())
							{
								TSource arg2 = enumerator.Current;
								long? num2 = selector(arg2);
								long valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault > num)
								{
									num = valueOrDefault;
									result = num2;
								}
							}
							return result;
						}
						while (enumerator.MoveNext())
						{
							TSource arg3 = enumerator.Current;
							long? num3 = selector(arg3);
							long valueOrDefault2 = num3.GetValueOrDefault();
							if (num3 != null & valueOrDefault2 > num)
							{
								num = valueOrDefault2;
								result = num3;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000C32C File Offset: 0x0000B32C
		public static float Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			float num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (float.IsNaN(num))
				{
					if (!enumerator.MoveNext())
					{
						return num;
					}
					num = selector(enumerator.Current);
				}
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					float num2 = selector(arg);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000C3D0 File Offset: 0x0000B3D0
		public static float? Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			float? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						float num = result.GetValueOrDefault();
						while (float.IsNaN(num))
						{
							if (!enumerator.MoveNext())
							{
								return result;
							}
							float? num2 = selector(enumerator.Current);
							if (num2 != null)
							{
								float? num3;
								result = (num3 = num2);
								num = num3.GetValueOrDefault();
							}
						}
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							float? num4 = selector(arg2);
							float valueOrDefault = num4.GetValueOrDefault();
							if (num4 != null & valueOrDefault > num)
							{
								num = valueOrDefault;
								result = num4;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000C4C0 File Offset: 0x0000B4C0
		public static double Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (double.IsNaN(num))
				{
					if (!enumerator.MoveNext())
					{
						return num;
					}
					num = selector(enumerator.Current);
				}
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					double num2 = selector(arg);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000C564 File Offset: 0x0000B564
		public static double? Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						double num = result.GetValueOrDefault();
						while (double.IsNaN(num))
						{
							if (!enumerator.MoveNext())
							{
								return result;
							}
							double? num2 = selector(enumerator.Current);
							if (num2 != null)
							{
								double? num3;
								result = (num3 = num2);
								num = num3.GetValueOrDefault();
							}
						}
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							double? num4 = selector(arg2);
							double valueOrDefault = num4.GetValueOrDefault();
							if (num4 != null & valueOrDefault > num)
							{
								num = valueOrDefault;
								result = num4;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000C654 File Offset: 0x0000B654
		public static decimal Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					decimal num2 = selector(arg);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000C6D8 File Offset: 0x0000B6D8
		public static decimal? Max<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						decimal d = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							decimal? num = selector(arg2);
							decimal valueOrDefault = num.GetValueOrDefault();
							if (num != null && valueOrDefault > d)
							{
								d = valueOrDefault;
								result = num;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000C78C File Offset: 0x0000B78C
		[NullableContext(2)]
		public static TResult Max<TSource, TResult>([Nullable(1)] this IEnumerable<TSource> source, [Nullable(1)] Func<TSource, TResult> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			Comparer<TResult> @default = Comparer<TResult>.Default;
			TResult tresult = default(TResult);
			if (tresult == null)
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TSource arg = enumerator.Current;
						tresult = selector(arg);
						if (tresult != null)
						{
							while (enumerator.MoveNext())
							{
								TSource arg2 = enumerator.Current;
								TResult tresult2 = selector(arg2);
								if (tresult2 != null && @default.Compare(tresult2, tresult) > 0)
								{
									tresult = tresult2;
								}
							}
							return tresult;
						}
					}
					return tresult;
				}
			}
			using (IEnumerator<TSource> enumerator2 = source.GetEnumerator())
			{
				if (!enumerator2.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				tresult = selector(enumerator2.Current);
				while (enumerator2.MoveNext())
				{
					TSource arg3 = enumerator2.Current;
					TResult tresult3 = selector(arg3);
					if (@default.Compare(tresult3, tresult) > 0)
					{
						tresult = tresult3;
					}
				}
			}
			return tresult;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000C8A4 File Offset: 0x0000B8A4
		public static int Min(this IEnumerable<int> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int num;
			using (IEnumerator<int> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					int num2 = enumerator.Current;
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000C90C File Offset: 0x0000B90C
		public static int? Min(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int? result = null;
			using (IEnumerator<int?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						int num = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							int? num2 = enumerator.Current;
							int valueOrDefault = num2.GetValueOrDefault();
							if (num2 != null & valueOrDefault < num)
							{
								num = valueOrDefault;
								result = num2;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000C9A8 File Offset: 0x0000B9A8
		public static long Min(this IEnumerable<long> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num;
			using (IEnumerator<long> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					long num2 = enumerator.Current;
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000CA10 File Offset: 0x0000BA10
		public static long? Min(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long? result = null;
			using (IEnumerator<long?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						long num = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							long? num2 = enumerator.Current;
							long valueOrDefault = num2.GetValueOrDefault();
							if (num2 != null & valueOrDefault < num)
							{
								num = valueOrDefault;
								result = num2;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000CAAC File Offset: 0x0000BAAC
		public static float Min(this IEnumerable<float> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			float num;
			using (IEnumerator<float> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				if (float.IsNaN(num))
				{
					return num;
				}
				while (enumerator.MoveNext())
				{
					float num2 = enumerator.Current;
					if (num2 < num)
					{
						num = num2;
					}
					else if (float.IsNaN(num2))
					{
						return num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000CB2C File Offset: 0x0000BB2C
		public static float? Min(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			float? result = null;
			using (IEnumerator<float?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						float num = result.GetValueOrDefault();
						if (float.IsNaN(num))
						{
							return result;
						}
						while (enumerator.MoveNext())
						{
							float? num2 = enumerator.Current;
							if (num2 != null)
							{
								float valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault < num)
								{
									num = valueOrDefault;
									result = num2;
								}
								else if (float.IsNaN(valueOrDefault))
								{
									return num2;
								}
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000CBE0 File Offset: 0x0000BBE0
		public static double Min(this IEnumerable<double> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num;
			using (IEnumerator<double> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				if (double.IsNaN(num))
				{
					return num;
				}
				while (enumerator.MoveNext())
				{
					double num2 = enumerator.Current;
					if (num2 < num)
					{
						num = num2;
					}
					else if (double.IsNaN(num2))
					{
						return num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000CC60 File Offset: 0x0000BC60
		public static double? Min(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double? result = null;
			using (IEnumerator<double?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						double num = result.GetValueOrDefault();
						if (double.IsNaN(num))
						{
							return result;
						}
						while (enumerator.MoveNext())
						{
							double? num2 = enumerator.Current;
							if (num2 != null)
							{
								double valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault < num)
								{
									num = valueOrDefault;
									result = num2;
								}
								else if (double.IsNaN(valueOrDefault))
								{
									return num2;
								}
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000CD14 File Offset: 0x0000BD14
		public static decimal Min(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal num;
			using (IEnumerator<decimal> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = enumerator.Current;
				while (enumerator.MoveNext())
				{
					decimal num2 = enumerator.Current;
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000CD80 File Offset: 0x0000BD80
		public static decimal? Min(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal? result = null;
			using (IEnumerator<decimal?> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					result = enumerator.Current;
					if (result != null)
					{
						decimal d = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							decimal? num = enumerator.Current;
							decimal valueOrDefault = num.GetValueOrDefault();
							if (num != null && valueOrDefault < d)
							{
								d = valueOrDefault;
								result = num;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000CE20 File Offset: 0x0000BE20
		[NullableContext(2)]
		public static TSource Min<TSource>([Nullable(1)] this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			Comparer<TSource> @default = Comparer<TSource>.Default;
			TSource tsource = default(TSource);
			if (tsource == null)
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						tsource = enumerator.Current;
						if (tsource != null)
						{
							while (enumerator.MoveNext())
							{
								TSource tsource2 = enumerator.Current;
								if (tsource2 != null && @default.Compare(tsource2, tsource) < 0)
								{
									tsource = tsource2;
								}
							}
							return tsource;
						}
					}
					return tsource;
				}
			}
			using (IEnumerator<TSource> enumerator2 = source.GetEnumerator())
			{
				if (!enumerator2.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				tsource = enumerator2.Current;
				while (enumerator2.MoveNext())
				{
					TSource tsource3 = enumerator2.Current;
					if (@default.Compare(tsource3, tsource) < 0)
					{
						tsource = tsource3;
					}
				}
			}
			return tsource;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000CF18 File Offset: 0x0000BF18
		public static int Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					int num2 = selector(arg);
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000CF94 File Offset: 0x0000BF94
		public static int? Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						int num = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							int? num2 = selector(arg2);
							int valueOrDefault = num2.GetValueOrDefault();
							if (num2 != null & valueOrDefault < num)
							{
								num = valueOrDefault;
								result = num2;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000D044 File Offset: 0x0000C044
		public static long Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			long num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					long num2 = selector(arg);
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000D0C0 File Offset: 0x0000C0C0
		public static long? Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			long? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						long num = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							long? num2 = selector(arg2);
							long valueOrDefault = num2.GetValueOrDefault();
							if (num2 != null & valueOrDefault < num)
							{
								num = valueOrDefault;
								result = num2;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000D170 File Offset: 0x0000C170
		public static float Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			float num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				if (float.IsNaN(num))
				{
					return num;
				}
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					float num2 = selector(arg);
					if (num2 < num)
					{
						num = num2;
					}
					else if (float.IsNaN(num2))
					{
						return num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000D208 File Offset: 0x0000C208
		public static float? Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			float? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						float num = result.GetValueOrDefault();
						if (float.IsNaN(num))
						{
							return result;
						}
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							float? num2 = selector(arg2);
							if (num2 != null)
							{
								float valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault < num)
								{
									num = valueOrDefault;
									result = num2;
								}
								else if (float.IsNaN(valueOrDefault))
								{
									return num2;
								}
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000D2D0 File Offset: 0x0000C2D0
		public static double Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				if (double.IsNaN(num))
				{
					return num;
				}
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					double num2 = selector(arg);
					if (num2 < num)
					{
						num = num2;
					}
					else if (double.IsNaN(num2))
					{
						return num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000D368 File Offset: 0x0000C368
		public static double? Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						double num = result.GetValueOrDefault();
						if (double.IsNaN(num))
						{
							return result;
						}
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							double? num2 = selector(arg2);
							if (num2 != null)
							{
								double valueOrDefault = num2.GetValueOrDefault();
								if (valueOrDefault < num)
								{
									num = valueOrDefault;
									result = num2;
								}
								else if (double.IsNaN(valueOrDefault))
								{
									return num2;
								}
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000D430 File Offset: 0x0000C430
		public static decimal Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal num;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				num = selector(enumerator.Current);
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					decimal num2 = selector(arg);
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000D4B4 File Offset: 0x0000C4B4
		public static decimal? Min<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal? result = null;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					TSource arg = enumerator.Current;
					result = selector(arg);
					if (result != null)
					{
						decimal d = result.GetValueOrDefault();
						while (enumerator.MoveNext())
						{
							TSource arg2 = enumerator.Current;
							decimal? num = selector(arg2);
							decimal valueOrDefault = num.GetValueOrDefault();
							if (num != null && valueOrDefault < d)
							{
								d = valueOrDefault;
								result = num;
							}
						}
						return result;
					}
				}
				return result;
			}
			return result;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000D568 File Offset: 0x0000C568
		[NullableContext(2)]
		public static TResult Min<TSource, TResult>([Nullable(1)] this IEnumerable<TSource> source, [Nullable(1)] Func<TSource, TResult> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			Comparer<TResult> @default = Comparer<TResult>.Default;
			TResult tresult = default(TResult);
			if (tresult == null)
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TSource arg = enumerator.Current;
						tresult = selector(arg);
						if (tresult != null)
						{
							while (enumerator.MoveNext())
							{
								TSource arg2 = enumerator.Current;
								TResult tresult2 = selector(arg2);
								if (tresult2 != null && @default.Compare(tresult2, tresult) < 0)
								{
									tresult = tresult2;
								}
							}
							return tresult;
						}
					}
					return tresult;
				}
			}
			using (IEnumerator<TSource> enumerator2 = source.GetEnumerator())
			{
				if (!enumerator2.MoveNext())
				{
					ThrowHelper.ThrowNoElementsException();
				}
				tresult = selector(enumerator2.Current);
				while (enumerator2.MoveNext())
				{
					TSource arg3 = enumerator2.Current;
					TResult tresult3 = selector(arg3);
					if (@default.Compare(tresult3, tresult) < 0)
					{
						tresult = tresult3;
					}
				}
			}
			return tresult;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000D680 File Offset: 0x0000C680
		public static IOrderedEnumerable<TSource> OrderBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return new OrderedEnumerable<TSource, TKey>(source, keySelector, null, false, null);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000D68C File Offset: 0x0000C68C
		public static IOrderedEnumerable<TSource> OrderBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IComparer<TKey> comparer)
		{
			return new OrderedEnumerable<TSource, TKey>(source, keySelector, comparer, false, null);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000D698 File Offset: 0x0000C698
		public static IOrderedEnumerable<TSource> OrderByDescending<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return new OrderedEnumerable<TSource, TKey>(source, keySelector, null, true, null);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000D6A4 File Offset: 0x0000C6A4
		public static IOrderedEnumerable<TSource> OrderByDescending<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IComparer<TKey> comparer)
		{
			return new OrderedEnumerable<TSource, TKey>(source, keySelector, comparer, true, null);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000D6B0 File Offset: 0x0000C6B0
		public static IOrderedEnumerable<TSource> ThenBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return source.CreateOrderedEnumerable<TKey>(keySelector, null, false);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000D6C5 File Offset: 0x0000C6C5
		public static IOrderedEnumerable<TSource> ThenBy<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return source.CreateOrderedEnumerable<TKey>(keySelector, comparer, false);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000D6DA File Offset: 0x0000C6DA
		public static IOrderedEnumerable<TSource> ThenByDescending<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return source.CreateOrderedEnumerable<TKey>(keySelector, null, true);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000D6EF File Offset: 0x0000C6EF
		public static IOrderedEnumerable<TSource> ThenByDescending<[Nullable(2)] TSource, [Nullable(2)] TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return source.CreateOrderedEnumerable<TKey>(keySelector, comparer, true);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000D704 File Offset: 0x0000C704
		public static IEnumerable<int> Range(int start, int count)
		{
			long num = (long)start + (long)count - 1L;
			if (count < 0 || num > 2147483647L)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count);
			}
			if (count == 0)
			{
				return Enumerable.Empty<int>();
			}
			return new Enumerable.RangeIterator(start, count);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000D73D File Offset: 0x0000C73D
		public static IEnumerable<TResult> Repeat<[Nullable(2)] TResult>(TResult element, int count)
		{
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.count);
			}
			if (count == 0)
			{
				return Enumerable.Empty<TResult>();
			}
			return new Enumerable.RepeatIterator<TResult>(element, count);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000D759 File Offset: 0x0000C759
		public static IEnumerable<TSource> Reverse<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return new Enumerable.ReverseIterator<TSource>(source);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000D76C File Offset: 0x0000C76C
		public static IEnumerable<TResult> Select<[Nullable(2)] TSource, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			Enumerable.Iterator<TSource> iterator = source as Enumerable.Iterator<TSource>;
			if (iterator != null)
			{
				return iterator.Select<TResult>(selector);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list == null)
			{
				IPartition<TSource> partition = source as IPartition<TSource>;
				if (partition != null)
				{
					IEnumerable<TResult> enumerable = null;
					Enumerable.CreateSelectIPartitionIterator<TResult, TSource>(selector, partition, ref enumerable);
					if (enumerable != null)
					{
						return enumerable;
					}
				}
				return new Enumerable.SelectEnumerableIterator<TSource, TResult>(source, selector);
			}
			TSource[] array = source as TSource[];
			if (array != null)
			{
				if (array.Length != 0)
				{
					return new Enumerable.SelectArrayIterator<TSource, TResult>(array, selector);
				}
				return Enumerable.Empty<TResult>();
			}
			else
			{
				List<TSource> list2 = source as List<TSource>;
				if (list2 != null)
				{
					return new Enumerable.SelectListIterator<TSource, TResult>(list2, selector);
				}
				return new Enumerable.SelectIListIterator<TSource, TResult>(list, selector);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000D80C File Offset: 0x0000C80C
		private static void CreateSelectIPartitionIterator<TResult, TSource>(Func<TSource, TResult> selector, IPartition<TSource> partition, [NotNull] ref IEnumerable<TResult> result)
		{
			IEnumerable<TResult> enumerable;
			if (!(partition is EmptyPartition<TSource>))
			{
				IPartition<TResult> partition2 = new Enumerable.SelectIPartitionIterator<TSource, TResult>(partition, selector);
				enumerable = partition2;
			}
			else
			{
				enumerable = EmptyPartition<TResult>.Instance;
			}
			result = enumerable;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000D833 File Offset: 0x0000C833
		public static IEnumerable<TResult> Select<[Nullable(2)] TSource, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			return Enumerable.SelectIterator<TSource, TResult>(source, selector);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000D850 File Offset: 0x0000C850
		private static IEnumerable<TResult> SelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
		{
			int index = -1;
			foreach (TSource arg in source)
			{
				int num = index;
				index = checked(num + 1);
				yield return selector(arg, index);
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000D867 File Offset: 0x0000C867
		public static IEnumerable<TResult> SelectMany<[Nullable(2)] TSource, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			return new Enumerable.SelectManySingleSelectorIterator<TSource, TResult>(source, selector);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000D884 File Offset: 0x0000C884
		public static IEnumerable<TResult> SelectMany<[Nullable(2)] TSource, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TResult>> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			return Enumerable.SelectManyIterator<TSource, TResult>(source, selector);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000D8A1 File Offset: 0x0000C8A1
		private static IEnumerable<TResult> SelectManyIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TResult>> selector)
		{
			int index = -1;
			foreach (TSource arg in source)
			{
				int num = index;
				index = checked(num + 1);
				foreach (TResult tresult in selector(arg, index))
				{
					yield return tresult;
				}
				IEnumerator<TResult> enumerator2 = null;
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000D8B8 File Offset: 0x0000C8B8
		public static IEnumerable<TResult> SelectMany<[Nullable(2)] TSource, [Nullable(2)] TCollection, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (collectionSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collectionSelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.SelectManyIterator<TSource, TCollection, TResult>(source, collectionSelector, resultSelector);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000D8DF File Offset: 0x0000C8DF
		private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			int index = -1;
			foreach (TSource element in source)
			{
				int num = index;
				index = checked(num + 1);
				foreach (TCollection arg in collectionSelector(element, index))
				{
					yield return resultSelector(element, arg);
				}
				IEnumerator<TCollection> enumerator2 = null;
				element = default(TSource);
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000D8FD File Offset: 0x0000C8FD
		public static IEnumerable<TResult> SelectMany<[Nullable(2)] TSource, [Nullable(2)] TCollection, [Nullable(2)] TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (collectionSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.collectionSelector);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.SelectManyIterator<TSource, TCollection, TResult>(source, collectionSelector, resultSelector);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000D924 File Offset: 0x0000C924
		private static IEnumerable<TResult> SelectManyIterator<TSource, TCollection, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
		{
			foreach (TSource element in source)
			{
				foreach (TCollection arg in collectionSelector(element))
				{
					yield return resultSelector(element, arg);
				}
				IEnumerator<TCollection> enumerator2 = null;
				element = default(TSource);
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000D942 File Offset: 0x0000C942
		public static bool SequenceEqual<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			return first.SequenceEqual(second, null);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000D94C File Offset: 0x0000C94C
		public static bool SequenceEqual<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (comparer == null)
			{
				comparer = EqualityComparer<TSource>.Default;
			}
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			ICollection<TSource> collection = first as ICollection<TSource>;
			if (collection != null)
			{
				ICollection<TSource> collection2 = second as ICollection<TSource>;
				if (collection2 != null)
				{
					if (collection.Count != collection2.Count)
					{
						return false;
					}
					IList<TSource> list = collection as IList<TSource>;
					if (list != null)
					{
						IList<TSource> list2 = collection2 as IList<TSource>;
						if (list2 != null)
						{
							int count = collection.Count;
							for (int i = 0; i < count; i++)
							{
								if (!comparer.Equals(list[i], list2[i]))
								{
									return false;
								}
							}
							return true;
						}
					}
				}
			}
			bool result;
			using (IEnumerator<TSource> enumerator = first.GetEnumerator())
			{
				using (IEnumerator<TSource> enumerator2 = second.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator2.MoveNext() || !comparer.Equals(enumerator.Current, enumerator2.Current))
						{
							return false;
						}
					}
					result = !enumerator2.MoveNext();
				}
			}
			return result;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000DA68 File Offset: 0x0000CA68
		public static TSource Single<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list != null)
			{
				int count = list.Count;
				if (count == 0)
				{
					ThrowHelper.ThrowNoElementsException();
					return default(TSource);
				}
				if (count == 1)
				{
					return list[0];
				}
			}
			else
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					if (!enumerator.MoveNext())
					{
						ThrowHelper.ThrowNoElementsException();
					}
					TSource result = enumerator.Current;
					if (!enumerator.MoveNext())
					{
						return result;
					}
				}
			}
			ThrowHelper.ThrowMoreThanOneElementException();
			return default(TSource);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000DB08 File Offset: 0x0000CB08
		public static TSource Single<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					IEnumerator<TSource> enumerator;
					while (enumerator.MoveNext())
					{
						if (predicate(enumerator.Current))
						{
							ThrowHelper.ThrowMoreThanOneMatchException();
						}
					}
					return tsource;
				}
			}
			ThrowHelper.ThrowNoMatchException();
			return default(TSource);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000DB98 File Offset: 0x0000CB98
		[NullableContext(2)]
		public static TSource SingleOrDefault<TSource>([Nullable(1)] this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IList<TSource> list = source as IList<TSource>;
			if (list != null)
			{
				int count = list.Count;
				if (count == 0)
				{
					TSource result = default(TSource);
					return result;
				}
				if (count == 1)
				{
					return list[0];
				}
			}
			else
			{
				using (IEnumerator<TSource> enumerator = source.GetEnumerator())
				{
					if (!enumerator.MoveNext())
					{
						TSource result = default(TSource);
						return result;
					}
					TSource result2 = enumerator.Current;
					if (!enumerator.MoveNext())
					{
						return result2;
					}
				}
			}
			ThrowHelper.ThrowMoreThanOneElementException();
			return default(TSource);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000DC38 File Offset: 0x0000CC38
		[return: Nullable(2)]
		public static TSource SingleOrDefault<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					IEnumerator<TSource> enumerator;
					while (enumerator.MoveNext())
					{
						if (predicate(enumerator.Current))
						{
							ThrowHelper.ThrowMoreThanOneMatchException();
						}
					}
					return tsource;
				}
			}
			return default(TSource);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000DCC4 File Offset: 0x0000CCC4
		public static IEnumerable<TSource> Skip<[Nullable(2)] TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (count <= 0)
			{
				if (source is Enumerable.Iterator<TSource> || source is IPartition<TSource>)
				{
					return source;
				}
				count = 0;
			}
			else
			{
				IPartition<TSource> partition = source as IPartition<TSource>;
				if (partition != null)
				{
					return partition.Skip(count);
				}
			}
			return Enumerable.SkipIterator<TSource>(source, count);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000DD0F File Offset: 0x0000CD0F
		public static IEnumerable<TSource> SkipWhile<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			return Enumerable.SkipWhileIterator<TSource>(source, predicate);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000DD2C File Offset: 0x0000CD2C
		private static IEnumerable<TSource> SkipWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			IEnumerator<TSource> e;
			foreach (TSource tsource in source)
			{
				if (!predicate(tsource))
				{
					yield return tsource;
					while (e.MoveNext())
					{
						!0 ! = e.Current;
						yield return !;
					}
					yield break;
				}
			}
			e = null;
			yield break;
			yield break;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000DD43 File Offset: 0x0000CD43
		public static IEnumerable<TSource> SkipWhile<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			return Enumerable.SkipWhileIterator<TSource>(source, predicate);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000DD60 File Offset: 0x0000CD60
		private static IEnumerable<TSource> SkipWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			checked
			{
				using (IEnumerator<TSource> e = source.GetEnumerator())
				{
					int num = -1;
					while (e.MoveNext())
					{
						num++;
						TSource tsource = e.Current;
						if (!predicate(tsource, num))
						{
							yield return tsource;
							while (e.MoveNext())
							{
								!0 ! = e.Current;
								yield return !;
							}
							yield break;
						}
					}
				}
				IEnumerator<TSource> e = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000DD77 File Offset: 0x0000CD77
		public static IEnumerable<TSource> SkipLast<[Nullable(2)] TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (count > 0)
			{
				return Enumerable.SkipLastEnumerableFactory<TSource>(source, count);
			}
			return source.Skip(0);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000DD96 File Offset: 0x0000CD96
		private static IEnumerable<TSource> SkipLastIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			Queue<TSource> queue = new Queue<TSource>();
			using (IEnumerator<TSource> e = source.GetEnumerator())
			{
				while (e.MoveNext())
				{
					if (queue.Count == count)
					{
						do
						{
							yield return queue.Dequeue();
							queue.Enqueue(e.Current);
						}
						while (e.MoveNext());
						break;
					}
					queue.Enqueue(e.Current);
				}
			}
			IEnumerator<TSource> e = null;
			yield break;
			yield break;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000DDB0 File Offset: 0x0000CDB0
		public static int Sum(this IEnumerable<int> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int num = 0;
			checked
			{
				foreach (int num2 in source)
				{
					num += num2;
				}
				return num;
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000DE04 File Offset: 0x0000CE04
		public static int? Sum(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			int num = 0;
			checked
			{
				foreach (int? num2 in source)
				{
					if (num2 != null)
					{
						num += num2.GetValueOrDefault();
					}
				}
				return new int?(num);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000DE6C File Offset: 0x0000CE6C
		public static long Sum(this IEnumerable<long> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num = 0L;
			checked
			{
				foreach (long num2 in source)
				{
					num += num2;
				}
				return num;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000DEC0 File Offset: 0x0000CEC0
		public static long? Sum(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num = 0L;
			checked
			{
				foreach (long? num2 in source)
				{
					if (num2 != null)
					{
						num += num2.GetValueOrDefault();
					}
				}
				return new long?(num);
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000DF28 File Offset: 0x0000CF28
		public static float Sum(this IEnumerable<float> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num = 0.0;
			foreach (float num2 in source)
			{
				num += (double)num2;
			}
			return (float)num;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000DF84 File Offset: 0x0000CF84
		public static float? Sum(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num = 0.0;
			foreach (float? num2 in source)
			{
				if (num2 != null)
				{
					num += (double)num2.GetValueOrDefault();
				}
			}
			return new float?((float)num);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000DFF4 File Offset: 0x0000CFF4
		public static double Sum(this IEnumerable<double> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num = 0.0;
			foreach (double num2 in source)
			{
				num += num2;
			}
			return num;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000E050 File Offset: 0x0000D050
		public static double? Sum(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			double num = 0.0;
			foreach (double? num2 in source)
			{
				if (num2 != null)
				{
					num += num2.GetValueOrDefault();
				}
			}
			return new double?(num);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000E0C0 File Offset: 0x0000D0C0
		public static decimal Sum(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal num = 0m;
			foreach (decimal d in source)
			{
				num += d;
			}
			return num;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000E11C File Offset: 0x0000D11C
		public static decimal? Sum(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			decimal num = 0m;
			foreach (decimal? num2 in source)
			{
				if (num2 != null)
				{
					num += num2.GetValueOrDefault();
				}
			}
			return new decimal?(num);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000E18C File Offset: 0x0000D18C
		public static int Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int num = 0;
			checked
			{
				foreach (TSource arg in source)
				{
					num += selector(arg);
				}
				return num;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000E1F0 File Offset: 0x0000D1F0
		public static int? Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			int num = 0;
			checked
			{
				foreach (TSource arg in source)
				{
					int? num2 = selector(arg);
					if (num2 != null)
					{
						num += num2.GetValueOrDefault();
					}
				}
				return new int?(num);
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000E268 File Offset: 0x0000D268
		public static long Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
		{
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			long num = 0L;
			checked
			{
				foreach (TSource arg in source)
				{
					num += selector(arg);
				}
				return num;
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E2CC File Offset: 0x0000D2CC
		public static long? Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			long num = 0L;
			checked
			{
				foreach (TSource arg in source)
				{
					long? num2 = selector(arg);
					if (num2 != null)
					{
						num += num2.GetValueOrDefault();
					}
				}
				return new long?(num);
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E348 File Offset: 0x0000D348
		public static float Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num = 0.0;
			foreach (TSource arg in source)
			{
				num += (double)selector(arg);
			}
			return (float)num;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E3B4 File Offset: 0x0000D3B4
		public static float? Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num = 0.0;
			foreach (TSource arg in source)
			{
				float? num2 = selector(arg);
				if (num2 != null)
				{
					num += (double)num2.GetValueOrDefault();
				}
			}
			return new float?((float)num);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000E438 File Offset: 0x0000D438
		public static double Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num = 0.0;
			foreach (TSource arg in source)
			{
				num += selector(arg);
			}
			return num;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000E4A4 File Offset: 0x0000D4A4
		public static double? Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			double num = 0.0;
			foreach (TSource arg in source)
			{
				double? num2 = selector(arg);
				if (num2 != null)
				{
					num += num2.GetValueOrDefault();
				}
			}
			return new double?(num);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000E524 File Offset: 0x0000D524
		public static decimal Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal num = 0m;
			foreach (TSource arg in source)
			{
				num += selector(arg);
			}
			return num;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000E590 File Offset: 0x0000D590
		public static decimal? Sum<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (selector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.selector);
			}
			decimal num = 0m;
			foreach (TSource arg in source)
			{
				decimal? num2 = selector(arg);
				if (num2 != null)
				{
					num += num2.GetValueOrDefault();
				}
			}
			return new decimal?(num);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000E614 File Offset: 0x0000D614
		public static IEnumerable<TSource> Take<[Nullable(2)] TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (count > 0)
			{
				return Enumerable.TakeIterator<TSource>(source, count);
			}
			return Enumerable.Empty<TSource>();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000E631 File Offset: 0x0000D631
		public static IEnumerable<TSource> TakeWhile<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			return Enumerable.TakeWhileIterator<TSource>(source, predicate);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000E64E File Offset: 0x0000D64E
		private static IEnumerable<TSource> TakeWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			foreach (TSource tsource in source)
			{
				if (!predicate(tsource))
				{
					break;
				}
				yield return tsource;
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000E665 File Offset: 0x0000D665
		public static IEnumerable<TSource> TakeWhile<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			return Enumerable.TakeWhileIterator<TSource>(source, predicate);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000E682 File Offset: 0x0000D682
		private static IEnumerable<TSource> TakeWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			int index = -1;
			foreach (TSource tsource in source)
			{
				int num = index;
				index = checked(num + 1);
				if (!predicate(tsource, index))
				{
					break;
				}
				yield return tsource;
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000E69C File Offset: 0x0000D69C
		public static IEnumerable<TSource> TakeLast<[Nullable(2)] TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (count > 0)
			{
				return Enumerable.TakeLastEnumerableFactory<TSource>(source, count);
			}
			return Enumerable.Empty<TSource>();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000E6C6 File Offset: 0x0000D6C6
		private static IEnumerable<TSource> TakeLastIterator<TSource>(IEnumerable<TSource> source, int count)
		{
			Queue<TSource> queue;
			using (IEnumerator<TSource> enumerator = source.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					yield break;
				}
				queue = new Queue<TSource>();
				queue.Enqueue(enumerator.Current);
				while (enumerator.MoveNext())
				{
					if (queue.Count >= count)
					{
						do
						{
							queue.Dequeue();
							queue.Enqueue(enumerator.Current);
						}
						while (enumerator.MoveNext());
						break;
					}
					queue.Enqueue(enumerator.Current);
				}
			}
			do
			{
				yield return queue.Dequeue();
			}
			while (queue.Count > 0);
			yield break;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000E6E0 File Offset: 0x0000D6E0
		public static TSource[] ToArray<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IIListProvider<TSource> iilistProvider = source as IIListProvider<TSource>;
			if (iilistProvider == null)
			{
				return EnumerableHelpers.ToArray<TSource>(source);
			}
			return iilistProvider.ToArray();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000E710 File Offset: 0x0000D710
		public static List<TSource> ToList<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			IIListProvider<TSource> iilistProvider = source as IIListProvider<TSource>;
			if (iilistProvider == null)
			{
				return new List<TSource>(source);
			}
			return iilistProvider.ToList();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000E73E File Offset: 0x0000D73E
		public static Dictionary<TKey, TSource> ToDictionary<[Nullable(2)] TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
		{
			return source.ToDictionary(keySelector, null);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000E748 File Offset: 0x0000D748
		public static Dictionary<TKey, TSource> ToDictionary<[Nullable(2)] TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			int num = 0;
			ICollection<TSource> collection = source as ICollection<TSource>;
			if (collection != null)
			{
				num = collection.Count;
				if (num == 0)
				{
					return new Dictionary<TKey, TSource>(comparer);
				}
				TSource[] array = collection as TSource[];
				if (array != null)
				{
					return Enumerable.ToDictionary<TSource, TKey>(array, keySelector, comparer);
				}
				List<TSource> list = collection as List<TSource>;
				if (list != null)
				{
					return Enumerable.ToDictionary<TSource, TKey>(list, keySelector, comparer);
				}
			}
			Dictionary<TKey, TSource> dictionary = new Dictionary<TKey, TSource>(num, comparer);
			foreach (TSource tsource in source)
			{
				dictionary.Add(keySelector(tsource), tsource);
			}
			return dictionary;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000E804 File Offset: 0x0000D804
		private static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(TSource[] source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Dictionary<TKey, TSource> dictionary = new Dictionary<TKey, TSource>(source.Length, comparer);
			for (int i = 0; i < source.Length; i++)
			{
				dictionary.Add(keySelector(source[i]), source[i]);
			}
			return dictionary;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000E844 File Offset: 0x0000D844
		private static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(List<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			Dictionary<TKey, TSource> dictionary = new Dictionary<TKey, TSource>(source.Count, comparer);
			foreach (TSource tsource in source)
			{
				dictionary.Add(keySelector(tsource), tsource);
			}
			return dictionary;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000E8A8 File Offset: 0x0000D8A8
		public static Dictionary<TKey, TElement> ToDictionary<[Nullable(2)] TSource, TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
		{
			return source.ToDictionary(keySelector, elementSelector, null);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000E8B4 File Offset: 0x0000D8B4
		public static Dictionary<TKey, TElement> ToDictionary<[Nullable(2)] TSource, TKey, [Nullable(2)] TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (keySelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.keySelector);
			}
			if (elementSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.elementSelector);
			}
			int num = 0;
			ICollection<TSource> collection = source as ICollection<TSource>;
			if (collection != null)
			{
				num = collection.Count;
				if (num == 0)
				{
					return new Dictionary<TKey, TElement>(comparer);
				}
				TSource[] array = collection as TSource[];
				if (array != null)
				{
					return Enumerable.ToDictionary<TSource, TKey, TElement>(array, keySelector, elementSelector, comparer);
				}
				List<TSource> list = collection as List<TSource>;
				if (list != null)
				{
					return Enumerable.ToDictionary<TSource, TKey, TElement>(list, keySelector, elementSelector, comparer);
				}
			}
			Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(num, comparer);
			foreach (TSource arg in source)
			{
				dictionary.Add(keySelector(arg), elementSelector(arg));
			}
			return dictionary;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000E980 File Offset: 0x0000D980
		private static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(TSource[] source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(source.Length, comparer);
			for (int i = 0; i < source.Length; i++)
			{
				dictionary.Add(keySelector(source[i]), elementSelector(source[i]));
			}
			return dictionary;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000E9C8 File Offset: 0x0000D9C8
		private static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(List<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(source.Count, comparer);
			foreach (TSource arg in source)
			{
				dictionary.Add(keySelector(arg), elementSelector(arg));
			}
			return dictionary;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000EA34 File Offset: 0x0000DA34
		public static HashSet<TSource> ToHashSet<[Nullable(2)] TSource>(this IEnumerable<TSource> source)
		{
			return source.ToHashSet(null);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000EA3D File Offset: 0x0000DA3D
		public static HashSet<TSource> ToHashSet<[Nullable(2)] TSource>(this IEnumerable<TSource> source, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			return new HashSet<TSource>(source, comparer);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000EA50 File Offset: 0x0000DA50
		public static IEnumerable<TSource> Union<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			return first.Union(second, null);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000EA5C File Offset: 0x0000DA5C
		public static IEnumerable<TSource> Union<[Nullable(2)] TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, [Nullable(new byte[]
		{
			2,
			1
		})] IEqualityComparer<TSource> comparer)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			Enumerable.UnionIterator<TSource> unionIterator = first as Enumerable.UnionIterator<TSource>;
			if (unionIterator == null || !Utilities.AreEqualityComparersEqual<TSource>(comparer, unionIterator._comparer))
			{
				return new Enumerable.UnionIterator2<TSource>(first, second, comparer);
			}
			return unionIterator.Union(second);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000EAA4 File Offset: 0x0000DAA4
		public static IEnumerable<TSource> Where<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			Enumerable.Iterator<TSource> iterator = source as Enumerable.Iterator<TSource>;
			if (iterator != null)
			{
				return iterator.Where(predicate);
			}
			TSource[] array = source as TSource[];
			if (array != null)
			{
				if (array.Length != 0)
				{
					return new Enumerable.WhereArrayIterator<TSource>(array, predicate);
				}
				return Enumerable.Empty<TSource>();
			}
			else
			{
				List<TSource> list = source as List<TSource>;
				if (list != null)
				{
					return new Enumerable.WhereListIterator<TSource>(list, predicate);
				}
				return new Enumerable.WhereEnumerableIterator<TSource>(source, predicate);
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000EB0E File Offset: 0x0000DB0E
		public static IEnumerable<TSource> Where<[Nullable(2)] TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.source);
			}
			if (predicate == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.predicate);
			}
			return Enumerable.WhereIterator<TSource>(source, predicate);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000EB2B File Offset: 0x0000DB2B
		private static IEnumerable<TSource> WhereIterator<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
		{
			int index = -1;
			foreach (TSource tsource in source)
			{
				int num = index;
				index = checked(num + 1);
				if (predicate(tsource, index))
				{
					yield return tsource;
				}
			}
			IEnumerator<TSource> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000EB42 File Offset: 0x0000DB42
		public static IEnumerable<TResult> Zip<[Nullable(2)] TFirst, [Nullable(2)] TSecond, [Nullable(2)] TResult>(this IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			if (resultSelector == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.resultSelector);
			}
			return Enumerable.ZipIterator<TFirst, TSecond, TResult>(first, second, resultSelector);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000EB69 File Offset: 0x0000DB69
		[return: Nullable(new byte[]
		{
			1,
			0,
			1,
			1
		})]
		[return: TupleElementNames(new string[]
		{
			"First",
			"Second"
		})]
		public static IEnumerable<ValueTuple<TFirst, TSecond>> Zip<[Nullable(2)] TFirst, [Nullable(2)] TSecond>(this IEnumerable<TFirst> first, IEnumerable<TSecond> second)
		{
			if (first == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.first);
			}
			if (second == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.second);
			}
			return Enumerable.ZipIterator<TFirst, TSecond>(first, second);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000EB85 File Offset: 0x0000DB85
		[return: TupleElementNames(new string[]
		{
			"First",
			"Second"
		})]
		private static IEnumerable<ValueTuple<TFirst, TSecond>> ZipIterator<TFirst, TSecond>(IEnumerable<TFirst> first, IEnumerable<TSecond> second)
		{
			using (IEnumerator<TFirst> e = first.GetEnumerator())
			{
				using (IEnumerator<TSecond> e2 = second.GetEnumerator())
				{
					while (e.MoveNext() && e2.MoveNext())
					{
						yield return new ValueTuple<TFirst, TSecond>(e.Current, e2.Current);
					}
				}
				IEnumerator<TSecond> e2 = null;
			}
			IEnumerator<TFirst> e = null;
			yield break;
			yield break;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000EB9C File Offset: 0x0000DB9C
		private static IEnumerable<TResult> ZipIterator<TFirst, TSecond, TResult>(IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
		{
			using (IEnumerator<TFirst> e = first.GetEnumerator())
			{
				using (IEnumerator<TSecond> e2 = second.GetEnumerator())
				{
					while (e.MoveNext() && e2.MoveNext())
					{
						yield return resultSelector(e.Current, e2.Current);
					}
				}
				IEnumerator<TSecond> e2 = null;
			}
			IEnumerator<TFirst> e = null;
			yield break;
			yield break;
		}

		// Token: 0x02000010 RID: 16
		private abstract class AppendPrependIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000113 RID: 275
			public abstract TSource[] ToArray();

			// Token: 0x06000114 RID: 276
			public abstract List<TSource> ToList();

			// Token: 0x06000115 RID: 277
			public abstract int GetCount(bool onlyIfCheap);

			// Token: 0x06000116 RID: 278 RVA: 0x0000EBBA File Offset: 0x0000DBBA
			protected AppendPrependIterator(IEnumerable<TSource> source)
			{
				this._source = source;
			}

			// Token: 0x06000117 RID: 279 RVA: 0x0000EBC9 File Offset: 0x0000DBC9
			protected void GetSourceEnumerator()
			{
				this._enumerator = this._source.GetEnumerator();
			}

			// Token: 0x06000118 RID: 280
			public abstract Enumerable.AppendPrependIterator<TSource> Append(TSource item);

			// Token: 0x06000119 RID: 281
			public abstract Enumerable.AppendPrependIterator<TSource> Prepend(TSource item);

			// Token: 0x0600011A RID: 282 RVA: 0x0000EBDC File Offset: 0x0000DBDC
			protected bool LoadFromEnumerator()
			{
				if (this._enumerator.MoveNext())
				{
					this._current = this._enumerator.Current;
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x0600011B RID: 283 RVA: 0x0000EC05 File Offset: 0x0000DC05
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x04000018 RID: 24
			protected readonly IEnumerable<TSource> _source;

			// Token: 0x04000019 RID: 25
			protected IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000011 RID: 17
		private class AppendPrepend1Iterator<TSource> : Enumerable.AppendPrependIterator<TSource>
		{
			// Token: 0x0600011C RID: 284 RVA: 0x0000EC28 File Offset: 0x0000DC28
			private TSource[] LazyToArray()
			{
				LargeArrayBuilder<TSource> largeArrayBuilder = new LargeArrayBuilder<TSource>(true);
				if (!this._appending)
				{
					largeArrayBuilder.SlowAdd(this._item);
				}
				largeArrayBuilder.AddRange(this._source);
				if (this._appending)
				{
					largeArrayBuilder.SlowAdd(this._item);
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x0600011D RID: 285 RVA: 0x0000EC7C File Offset: 0x0000DC7C
			public override TSource[] ToArray()
			{
				int count = this.GetCount(true);
				if (count == -1)
				{
					return this.LazyToArray();
				}
				TSource[] array = new TSource[count];
				int arrayIndex;
				if (this._appending)
				{
					arrayIndex = 0;
				}
				else
				{
					array[0] = this._item;
					arrayIndex = 1;
				}
				EnumerableHelpers.Copy<TSource>(this._source, array, arrayIndex, count - 1);
				if (this._appending)
				{
					array[array.Length - 1] = this._item;
				}
				return array;
			}

			// Token: 0x0600011E RID: 286 RVA: 0x0000ECE8 File Offset: 0x0000DCE8
			public override List<TSource> ToList()
			{
				int count = this.GetCount(true);
				List<TSource> list = (count == -1) ? new List<TSource>() : new List<TSource>(count);
				if (!this._appending)
				{
					list.Add(this._item);
				}
				list.AddRange(this._source);
				if (this._appending)
				{
					list.Add(this._item);
				}
				return list;
			}

			// Token: 0x0600011F RID: 287 RVA: 0x0000ED44 File Offset: 0x0000DD44
			public override int GetCount(bool onlyIfCheap)
			{
				IIListProvider<TSource> iilistProvider = this._source as IIListProvider<TSource>;
				if (iilistProvider != null)
				{
					int count = iilistProvider.GetCount(onlyIfCheap);
					if (count != -1)
					{
						return count + 1;
					}
					return -1;
				}
				else
				{
					if (onlyIfCheap && !(this._source is ICollection<TSource>))
					{
						return -1;
					}
					return this._source.Count<TSource>() + 1;
				}
			}

			// Token: 0x06000120 RID: 288 RVA: 0x0000ED91 File Offset: 0x0000DD91
			public AppendPrepend1Iterator(IEnumerable<TSource> source, TSource item, bool appending) : base(source)
			{
				this._item = item;
				this._appending = appending;
			}

			// Token: 0x06000121 RID: 289 RVA: 0x0000EDA8 File Offset: 0x0000DDA8
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.AppendPrepend1Iterator<TSource>(this._source, this._item, this._appending);
			}

			// Token: 0x06000122 RID: 290 RVA: 0x0000EDC4 File Offset: 0x0000DDC4
			public override bool MoveNext()
			{
				switch (this._state)
				{
				case 1:
					this._state = 2;
					if (!this._appending)
					{
						this._current = this._item;
						return true;
					}
					break;
				case 2:
					break;
				case 3:
					goto IL_47;
				default:
					goto IL_67;
				}
				base.GetSourceEnumerator();
				this._state = 3;
				IL_47:
				if (base.LoadFromEnumerator())
				{
					return true;
				}
				if (this._appending)
				{
					this._current = this._item;
					return true;
				}
				IL_67:
				this.Dispose();
				return false;
			}

			// Token: 0x06000123 RID: 291 RVA: 0x0000EE40 File Offset: 0x0000DE40
			public override Enumerable.AppendPrependIterator<TSource> Append(TSource item)
			{
				if (this._appending)
				{
					return new Enumerable.AppendPrependN<TSource>(this._source, null, new SingleLinkedNode<TSource>(this._item).Add(item), 0, 2);
				}
				return new Enumerable.AppendPrependN<TSource>(this._source, new SingleLinkedNode<TSource>(this._item), new SingleLinkedNode<TSource>(item), 1, 1);
			}

			// Token: 0x06000124 RID: 292 RVA: 0x0000EE94 File Offset: 0x0000DE94
			public override Enumerable.AppendPrependIterator<TSource> Prepend(TSource item)
			{
				if (this._appending)
				{
					return new Enumerable.AppendPrependN<TSource>(this._source, new SingleLinkedNode<TSource>(item), new SingleLinkedNode<TSource>(this._item), 1, 1);
				}
				return new Enumerable.AppendPrependN<TSource>(this._source, new SingleLinkedNode<TSource>(this._item).Add(item), null, 2, 0);
			}

			// Token: 0x0400001A RID: 26
			private readonly TSource _item;

			// Token: 0x0400001B RID: 27
			private readonly bool _appending;
		}

		// Token: 0x02000012 RID: 18
		private class AppendPrependN<TSource> : Enumerable.AppendPrependIterator<TSource>
		{
			// Token: 0x06000125 RID: 293 RVA: 0x0000EEE8 File Offset: 0x0000DEE8
			private TSource[] LazyToArray()
			{
				SparseArrayBuilder<TSource> sparseArrayBuilder = new SparseArrayBuilder<TSource>(true);
				if (this._prepended != null)
				{
					sparseArrayBuilder.Reserve(this._prependCount);
				}
				sparseArrayBuilder.AddRange(this._source);
				if (this._appended != null)
				{
					sparseArrayBuilder.Reserve(this._appendCount);
				}
				TSource[] array = sparseArrayBuilder.ToArray();
				int num = 0;
				for (SingleLinkedNode<TSource> singleLinkedNode = this._prepended; singleLinkedNode != null; singleLinkedNode = singleLinkedNode.Linked)
				{
					array[num++] = singleLinkedNode.Item;
				}
				num = array.Length - 1;
				for (SingleLinkedNode<TSource> singleLinkedNode2 = this._appended; singleLinkedNode2 != null; singleLinkedNode2 = singleLinkedNode2.Linked)
				{
					array[num--] = singleLinkedNode2.Item;
				}
				return array;
			}

			// Token: 0x06000126 RID: 294 RVA: 0x0000EF94 File Offset: 0x0000DF94
			public override TSource[] ToArray()
			{
				int count = this.GetCount(true);
				if (count == -1)
				{
					return this.LazyToArray();
				}
				TSource[] array = new TSource[count];
				int num = 0;
				for (SingleLinkedNode<TSource> singleLinkedNode = this._prepended; singleLinkedNode != null; singleLinkedNode = singleLinkedNode.Linked)
				{
					array[num] = singleLinkedNode.Item;
					num++;
				}
				ICollection<TSource> collection = this._source as ICollection<TSource>;
				if (collection != null)
				{
					collection.CopyTo(array, num);
				}
				else
				{
					foreach (TSource tsource in this._source)
					{
						array[num] = tsource;
						num++;
					}
				}
				num = array.Length;
				for (SingleLinkedNode<TSource> singleLinkedNode2 = this._appended; singleLinkedNode2 != null; singleLinkedNode2 = singleLinkedNode2.Linked)
				{
					num--;
					array[num] = singleLinkedNode2.Item;
				}
				return array;
			}

			// Token: 0x06000127 RID: 295 RVA: 0x0000F07C File Offset: 0x0000E07C
			public override List<TSource> ToList()
			{
				int count = this.GetCount(true);
				List<TSource> list = (count == -1) ? new List<TSource>() : new List<TSource>(count);
				for (SingleLinkedNode<TSource> singleLinkedNode = this._prepended; singleLinkedNode != null; singleLinkedNode = singleLinkedNode.Linked)
				{
					list.Add(singleLinkedNode.Item);
				}
				list.AddRange(this._source);
				if (this._appended != null)
				{
					list.AddRange(this._appended.ToArray(this._appendCount));
				}
				return list;
			}

			// Token: 0x06000128 RID: 296 RVA: 0x0000F0F0 File Offset: 0x0000E0F0
			public override int GetCount(bool onlyIfCheap)
			{
				IIListProvider<TSource> iilistProvider = this._source as IIListProvider<TSource>;
				if (iilistProvider != null)
				{
					int count = iilistProvider.GetCount(onlyIfCheap);
					if (count != -1)
					{
						return count + this._appendCount + this._prependCount;
					}
					return -1;
				}
				else
				{
					if (onlyIfCheap && !(this._source is ICollection<TSource>))
					{
						return -1;
					}
					return this._source.Count<TSource>() + this._appendCount + this._prependCount;
				}
			}

			// Token: 0x06000129 RID: 297 RVA: 0x0000F155 File Offset: 0x0000E155
			public AppendPrependN(IEnumerable<TSource> source, SingleLinkedNode<TSource> prepended, SingleLinkedNode<TSource> appended, int prependCount, int appendCount) : base(source)
			{
				this._prepended = prepended;
				this._appended = appended;
				this._prependCount = prependCount;
				this._appendCount = appendCount;
			}

			// Token: 0x0600012A RID: 298 RVA: 0x0000F17C File Offset: 0x0000E17C
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.AppendPrependN<TSource>(this._source, this._prepended, this._appended, this._prependCount, this._appendCount);
			}

			// Token: 0x0600012B RID: 299 RVA: 0x0000F1A4 File Offset: 0x0000E1A4
			public override bool MoveNext()
			{
				switch (this._state)
				{
				case 1:
					this._node = this._prepended;
					this._state = 2;
					break;
				case 2:
					break;
				case 3:
					goto IL_70;
				case 4:
					goto IL_A7;
				default:
					this.Dispose();
					return false;
				}
				if (this._node != null)
				{
					this._current = this._node.Item;
					this._node = this._node.Linked;
					return true;
				}
				base.GetSourceEnumerator();
				this._state = 3;
				IL_70:
				if (base.LoadFromEnumerator())
				{
					return true;
				}
				if (this._appended == null)
				{
					return false;
				}
				this._enumerator = this._appended.ToArray(this._appendCount).GetEnumerator();
				this._state = 4;
				IL_A7:
				return base.LoadFromEnumerator();
			}

			// Token: 0x0600012C RID: 300 RVA: 0x0000F268 File Offset: 0x0000E268
			public override Enumerable.AppendPrependIterator<TSource> Append(TSource item)
			{
				SingleLinkedNode<TSource> appended = (this._appended != null) ? this._appended.Add(item) : new SingleLinkedNode<TSource>(item);
				return new Enumerable.AppendPrependN<TSource>(this._source, this._prepended, appended, this._prependCount, this._appendCount + 1);
			}

			// Token: 0x0600012D RID: 301 RVA: 0x0000F2B4 File Offset: 0x0000E2B4
			public override Enumerable.AppendPrependIterator<TSource> Prepend(TSource item)
			{
				SingleLinkedNode<TSource> prepended = (this._prepended != null) ? this._prepended.Add(item) : new SingleLinkedNode<TSource>(item);
				return new Enumerable.AppendPrependN<TSource>(this._source, prepended, this._appended, this._prependCount + 1, this._appendCount);
			}

			// Token: 0x0400001C RID: 28
			private readonly SingleLinkedNode<TSource> _prepended;

			// Token: 0x0400001D RID: 29
			private readonly SingleLinkedNode<TSource> _appended;

			// Token: 0x0400001E RID: 30
			private readonly int _prependCount;

			// Token: 0x0400001F RID: 31
			private readonly int _appendCount;

			// Token: 0x04000020 RID: 32
			private SingleLinkedNode<TSource> _node;
		}

		// Token: 0x02000013 RID: 19
		private sealed class Concat2Iterator<TSource> : Enumerable.ConcatIterator<TSource>
		{
			// Token: 0x0600012E RID: 302 RVA: 0x0000F300 File Offset: 0x0000E300
			public override int GetCount(bool onlyIfCheap)
			{
				int num;
				if (!EnumerableHelpers.TryGetCount<TSource>(this._first, out num))
				{
					if (onlyIfCheap)
					{
						return -1;
					}
					num = this._first.Count<TSource>();
				}
				int num2;
				if (!EnumerableHelpers.TryGetCount<TSource>(this._second, out num2))
				{
					if (onlyIfCheap)
					{
						return -1;
					}
					num2 = this._second.Count<TSource>();
				}
				return checked(num + num2);
			}

			// Token: 0x0600012F RID: 303 RVA: 0x0000F350 File Offset: 0x0000E350
			public override TSource[] ToArray()
			{
				SparseArrayBuilder<TSource> sparseArrayBuilder = new SparseArrayBuilder<TSource>(true);
				bool flag = sparseArrayBuilder.ReserveOrAdd(this._first);
				bool flag2 = sparseArrayBuilder.ReserveOrAdd(this._second);
				TSource[] array = sparseArrayBuilder.ToArray();
				if (flag)
				{
					Marker marker = sparseArrayBuilder.Markers.First();
					EnumerableHelpers.Copy<TSource>(this._first, array, 0, marker.Count);
				}
				if (flag2)
				{
					Marker marker2 = sparseArrayBuilder.Markers.Last();
					EnumerableHelpers.Copy<TSource>(this._second, array, marker2.Index, marker2.Count);
				}
				return array;
			}

			// Token: 0x06000130 RID: 304 RVA: 0x0000F3E2 File Offset: 0x0000E3E2
			internal Concat2Iterator(IEnumerable<TSource> first, IEnumerable<TSource> second)
			{
				this._first = first;
				this._second = second;
			}

			// Token: 0x06000131 RID: 305 RVA: 0x0000F3F8 File Offset: 0x0000E3F8
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.Concat2Iterator<TSource>(this._first, this._second);
			}

			// Token: 0x06000132 RID: 306 RVA: 0x0000F40C File Offset: 0x0000E40C
			internal override Enumerable.ConcatIterator<TSource> Concat(IEnumerable<TSource> next)
			{
				bool hasOnlyCollections = next is ICollection<TSource> && this._first is ICollection<TSource> && this._second is ICollection<TSource>;
				return new Enumerable.ConcatNIterator<TSource>(this, next, 2, hasOnlyCollections);
			}

			// Token: 0x06000133 RID: 307 RVA: 0x0000F44C File Offset: 0x0000E44C
			internal override IEnumerable<TSource> GetEnumerable(int index)
			{
				IEnumerable<TSource> result;
				if (index != 0)
				{
					if (index != 1)
					{
						result = null;
					}
					else
					{
						result = this._second;
					}
				}
				else
				{
					result = this._first;
				}
				return result;
			}

			// Token: 0x04000021 RID: 33
			internal readonly IEnumerable<TSource> _first;

			// Token: 0x04000022 RID: 34
			internal readonly IEnumerable<TSource> _second;
		}

		// Token: 0x02000014 RID: 20
		private sealed class ConcatNIterator<TSource> : Enumerable.ConcatIterator<TSource>
		{
			// Token: 0x06000134 RID: 308 RVA: 0x0000F478 File Offset: 0x0000E478
			public override int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap && !this._hasOnlyCollections)
				{
					return -1;
				}
				int num = 0;
				Enumerable.ConcatNIterator<TSource> concatNIterator = this;
				checked
				{
					Enumerable.ConcatNIterator<TSource> concatNIterator2;
					do
					{
						concatNIterator2 = concatNIterator;
						IEnumerable<TSource> head = concatNIterator2._head;
						ICollection<TSource> collection = head as ICollection<TSource>;
						int num2 = (collection != null) ? collection.Count : head.Count<TSource>();
						num += num2;
					}
					while ((concatNIterator = concatNIterator2.PreviousN) != null);
					return num + concatNIterator2._tail.GetCount(onlyIfCheap);
				}
			}

			// Token: 0x06000135 RID: 309 RVA: 0x0000F4D9 File Offset: 0x0000E4D9
			public override TSource[] ToArray()
			{
				if (!this._hasOnlyCollections)
				{
					return this.LazyToArray();
				}
				return this.PreallocatingToArray();
			}

			// Token: 0x06000136 RID: 310 RVA: 0x0000F4F0 File Offset: 0x0000E4F0
			private TSource[] LazyToArray()
			{
				SparseArrayBuilder<TSource> sparseArrayBuilder = new SparseArrayBuilder<TSource>(true);
				ArrayBuilder<int> arrayBuilder = default(ArrayBuilder<int>);
				int num = 0;
				for (;;)
				{
					IEnumerable<TSource> enumerable = this.GetEnumerable(num);
					if (enumerable == null)
					{
						break;
					}
					if (sparseArrayBuilder.ReserveOrAdd(enumerable))
					{
						arrayBuilder.Add(num);
					}
					num++;
				}
				TSource[] array = sparseArrayBuilder.ToArray();
				ArrayBuilder<Marker> markers = sparseArrayBuilder.Markers;
				for (int i = 0; i < markers.Count; i++)
				{
					Marker marker = markers[i];
					IEnumerable<TSource> enumerable2 = this.GetEnumerable(arrayBuilder[i]);
					EnumerableHelpers.Copy<TSource>(enumerable2, array, marker.Index, marker.Count);
				}
				return array;
			}

			// Token: 0x06000137 RID: 311 RVA: 0x0000F594 File Offset: 0x0000E594
			private TSource[] PreallocatingToArray()
			{
				int count = this.GetCount(true);
				if (count == 0)
				{
					return Array.Empty<TSource>();
				}
				TSource[] array = new TSource[count];
				int num = array.Length;
				Enumerable.ConcatNIterator<TSource> concatNIterator = this;
				checked
				{
					Enumerable.ConcatNIterator<TSource> concatNIterator2;
					do
					{
						concatNIterator2 = concatNIterator;
						ICollection<TSource> collection = (ICollection<TSource>)concatNIterator2._head;
						int count2 = collection.Count;
						if (count2 > 0)
						{
							num -= count2;
							collection.CopyTo(array, num);
						}
					}
					while ((concatNIterator = concatNIterator2.PreviousN) != null);
					Enumerable.Concat2Iterator<TSource> concat2Iterator = (Enumerable.Concat2Iterator<TSource>)concatNIterator2._tail;
					ICollection<TSource> collection2 = (ICollection<TSource>)concat2Iterator._second;
					int count3 = collection2.Count;
					if (count3 > 0)
					{
						collection2.CopyTo(array, num - count3);
					}
					if (num > count3)
					{
						ICollection<TSource> collection3 = (ICollection<TSource>)concat2Iterator._first;
						collection3.CopyTo(array, 0);
					}
					return array;
				}
			}

			// Token: 0x06000138 RID: 312 RVA: 0x0000F649 File Offset: 0x0000E649
			internal ConcatNIterator(Enumerable.ConcatIterator<TSource> tail, IEnumerable<TSource> head, int headIndex, bool hasOnlyCollections)
			{
				this._tail = tail;
				this._head = head;
				this._headIndex = headIndex;
				this._hasOnlyCollections = hasOnlyCollections;
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000139 RID: 313 RVA: 0x0000F66E File Offset: 0x0000E66E
			private Enumerable.ConcatNIterator<TSource> PreviousN
			{
				get
				{
					return this._tail as Enumerable.ConcatNIterator<TSource>;
				}
			}

			// Token: 0x0600013A RID: 314 RVA: 0x0000F67B File Offset: 0x0000E67B
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.ConcatNIterator<TSource>(this._tail, this._head, this._headIndex, this._hasOnlyCollections);
			}

			// Token: 0x0600013B RID: 315 RVA: 0x0000F69C File Offset: 0x0000E69C
			internal override Enumerable.ConcatIterator<TSource> Concat(IEnumerable<TSource> next)
			{
				if (this._headIndex == 2147483645)
				{
					return new Enumerable.Concat2Iterator<TSource>(this, next);
				}
				bool hasOnlyCollections = this._hasOnlyCollections && next is ICollection<TSource>;
				return new Enumerable.ConcatNIterator<TSource>(this, next, this._headIndex + 1, hasOnlyCollections);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x0000F6E4 File Offset: 0x0000E6E4
			internal override IEnumerable<TSource> GetEnumerable(int index)
			{
				if (index > this._headIndex)
				{
					return null;
				}
				Enumerable.ConcatNIterator<TSource> concatNIterator = this;
				Enumerable.ConcatNIterator<TSource> concatNIterator2;
				for (;;)
				{
					concatNIterator2 = concatNIterator;
					if (index == concatNIterator2._headIndex)
					{
						break;
					}
					if ((concatNIterator = concatNIterator2.PreviousN) == null)
					{
						goto Block_3;
					}
				}
				return concatNIterator2._head;
				Block_3:
				return concatNIterator2._tail.GetEnumerable(index);
			}

			// Token: 0x04000023 RID: 35
			private readonly Enumerable.ConcatIterator<TSource> _tail;

			// Token: 0x04000024 RID: 36
			private readonly IEnumerable<TSource> _head;

			// Token: 0x04000025 RID: 37
			private readonly int _headIndex;

			// Token: 0x04000026 RID: 38
			private readonly bool _hasOnlyCollections;
		}

		// Token: 0x02000015 RID: 21
		private abstract class ConcatIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x0600013D RID: 317
			public abstract int GetCount(bool onlyIfCheap);

			// Token: 0x0600013E RID: 318
			public abstract TSource[] ToArray();

			// Token: 0x0600013F RID: 319 RVA: 0x0000F728 File Offset: 0x0000E728
			public List<TSource> ToList()
			{
				int count = this.GetCount(true);
				List<TSource> list = (count != -1) ? new List<TSource>(count) : new List<TSource>();
				int num = 0;
				for (;;)
				{
					IEnumerable<TSource> enumerable = this.GetEnumerable(num);
					if (enumerable == null)
					{
						break;
					}
					list.AddRange(enumerable);
					num++;
				}
				return list;
			}

			// Token: 0x06000140 RID: 320 RVA: 0x0000F76A File Offset: 0x0000E76A
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x06000141 RID: 321
			internal abstract IEnumerable<TSource> GetEnumerable(int index);

			// Token: 0x06000142 RID: 322
			internal abstract Enumerable.ConcatIterator<TSource> Concat(IEnumerable<TSource> next);

			// Token: 0x06000143 RID: 323 RVA: 0x0000F78C File Offset: 0x0000E78C
			public override bool MoveNext()
			{
				if (this._state == 1)
				{
					this._enumerator = this.GetEnumerable(0).GetEnumerator();
					this._state = 2;
				}
				if (this._state > 1)
				{
					while (!this._enumerator.MoveNext())
					{
						int state = this._state;
						this._state = state + 1;
						IEnumerable<TSource> enumerable = this.GetEnumerable(state - 1);
						if (enumerable == null)
						{
							this.Dispose();
							return false;
						}
						this._enumerator.Dispose();
						this._enumerator = enumerable.GetEnumerator();
					}
					this._current = this._enumerator.Current;
					return true;
				}
				return false;
			}

			// Token: 0x04000027 RID: 39
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000016 RID: 22
		private sealed class DefaultIfEmptyIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000145 RID: 325 RVA: 0x0000F82C File Offset: 0x0000E82C
			public TSource[] ToArray()
			{
				TSource[] array = this._source.ToArray<TSource>();
				if (array.Length != 0)
				{
					return array;
				}
				return new TSource[]
				{
					this._default
				};
			}

			// Token: 0x06000146 RID: 326 RVA: 0x0000F860 File Offset: 0x0000E860
			public List<TSource> ToList()
			{
				List<TSource> list = this._source.ToList<TSource>();
				if (list.Count == 0)
				{
					list.Add(this._default);
				}
				return list;
			}

			// Token: 0x06000147 RID: 327 RVA: 0x0000F890 File Offset: 0x0000E890
			public int GetCount(bool onlyIfCheap)
			{
				int num;
				if (!onlyIfCheap || this._source is ICollection<TSource> || this._source is ICollection)
				{
					num = this._source.Count<TSource>();
				}
				else
				{
					IIListProvider<TSource> iilistProvider = this._source as IIListProvider<TSource>;
					num = ((iilistProvider != null) ? iilistProvider.GetCount(true) : -1);
				}
				if (num != 0)
				{
					return num;
				}
				return 1;
			}

			// Token: 0x06000148 RID: 328 RVA: 0x0000F8E8 File Offset: 0x0000E8E8
			public DefaultIfEmptyIterator(IEnumerable<TSource> source, TSource defaultValue)
			{
				this._source = source;
				this._default = defaultValue;
			}

			// Token: 0x06000149 RID: 329 RVA: 0x0000F8FE File Offset: 0x0000E8FE
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.DefaultIfEmptyIterator<TSource>(this._source, this._default);
			}

			// Token: 0x0600014A RID: 330 RVA: 0x0000F914 File Offset: 0x0000E914
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state == 2)
					{
						if (this._enumerator.MoveNext())
						{
							this._current = this._enumerator.Current;
							return true;
						}
					}
					this.Dispose();
					return false;
				}
				this._enumerator = this._source.GetEnumerator();
				if (this._enumerator.MoveNext())
				{
					this._current = this._enumerator.Current;
					this._state = 2;
				}
				else
				{
					this._current = this._default;
					this._state = -1;
				}
				return true;
			}

			// Token: 0x0600014B RID: 331 RVA: 0x0000F9A6 File Offset: 0x0000E9A6
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x04000028 RID: 40
			private readonly IEnumerable<TSource> _source;

			// Token: 0x04000029 RID: 41
			private readonly TSource _default;

			// Token: 0x0400002A RID: 42
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000017 RID: 23
		private sealed class DistinctIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x0600014C RID: 332 RVA: 0x0000F9C8 File Offset: 0x0000E9C8
			private Set<TSource> FillSet()
			{
				Set<TSource> set = new Set<TSource>(this._comparer);
				set.UnionWith(this._source);
				return set;
			}

			// Token: 0x0600014D RID: 333 RVA: 0x0000F9EE File Offset: 0x0000E9EE
			public TSource[] ToArray()
			{
				return this.FillSet().ToArray();
			}

			// Token: 0x0600014E RID: 334 RVA: 0x0000F9FB File Offset: 0x0000E9FB
			public List<TSource> ToList()
			{
				return this.FillSet().ToList();
			}

			// Token: 0x0600014F RID: 335 RVA: 0x0000FA08 File Offset: 0x0000EA08
			public int GetCount(bool onlyIfCheap)
			{
				if (!onlyIfCheap)
				{
					return this.FillSet().Count;
				}
				return -1;
			}

			// Token: 0x06000150 RID: 336 RVA: 0x0000FA1A File Offset: 0x0000EA1A
			public DistinctIterator(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer)
			{
				this._source = source;
				this._comparer = comparer;
			}

			// Token: 0x06000151 RID: 337 RVA: 0x0000FA30 File Offset: 0x0000EA30
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.DistinctIterator<TSource>(this._source, this._comparer);
			}

			// Token: 0x06000152 RID: 338 RVA: 0x0000FA44 File Offset: 0x0000EA44
			public override bool MoveNext()
			{
				int state = this._state;
				TSource tsource;
				if (state != 1)
				{
					if (state == 2)
					{
						while (this._enumerator.MoveNext())
						{
							tsource = this._enumerator.Current;
							if (this._set.Add(tsource))
							{
								this._current = tsource;
								return true;
							}
						}
					}
					this.Dispose();
					return false;
				}
				this._enumerator = this._source.GetEnumerator();
				if (!this._enumerator.MoveNext())
				{
					this.Dispose();
					return false;
				}
				tsource = this._enumerator.Current;
				this._set = new Set<TSource>(this._comparer);
				this._set.Add(tsource);
				this._current = tsource;
				this._state = 2;
				return true;
			}

			// Token: 0x06000153 RID: 339 RVA: 0x0000FAFF File Offset: 0x0000EAFF
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
					this._set = null;
				}
				base.Dispose();
			}

			// Token: 0x0400002B RID: 43
			private readonly IEnumerable<TSource> _source;

			// Token: 0x0400002C RID: 44
			private readonly IEqualityComparer<TSource> _comparer;

			// Token: 0x0400002D RID: 45
			private Set<TSource> _set;

			// Token: 0x0400002E RID: 46
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000018 RID: 24
		[DebuggerDisplay("Count = {Count}")]
		private sealed class ListPartition<TSource> : Enumerable.Iterator<TSource>, IPartition<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000154 RID: 340 RVA: 0x0000FB28 File Offset: 0x0000EB28
			public ListPartition(IList<TSource> source, int minIndexInclusive, int maxIndexInclusive)
			{
				this._source = source;
				this._minIndexInclusive = minIndexInclusive;
				this._maxIndexInclusive = maxIndexInclusive;
			}

			// Token: 0x06000155 RID: 341 RVA: 0x0000FB45 File Offset: 0x0000EB45
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.ListPartition<TSource>(this._source, this._minIndexInclusive, this._maxIndexInclusive);
			}

			// Token: 0x06000156 RID: 342 RVA: 0x0000FB60 File Offset: 0x0000EB60
			public override bool MoveNext()
			{
				int num = this._state - 1;
				if (num <= this._maxIndexInclusive - this._minIndexInclusive && num < this._source.Count - this._minIndexInclusive)
				{
					this._current = this._source[this._minIndexInclusive + num];
					this._state++;
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000157 RID: 343 RVA: 0x0000FBCB File Offset: 0x0000EBCB
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, selector, this._minIndexInclusive, this._maxIndexInclusive);
			}

			// Token: 0x06000158 RID: 344 RVA: 0x0000FBE8 File Offset: 0x0000EBE8
			public IPartition<TSource> Skip(int count)
			{
				int num = this._minIndexInclusive + count;
				if (num <= this._maxIndexInclusive)
				{
					return new Enumerable.ListPartition<TSource>(this._source, num, this._maxIndexInclusive);
				}
				return EmptyPartition<TSource>.Instance;
			}

			// Token: 0x06000159 RID: 345 RVA: 0x0000FC24 File Offset: 0x0000EC24
			public IPartition<TSource> Take(int count)
			{
				int num = this._minIndexInclusive + count - 1;
				if (num < this._maxIndexInclusive)
				{
					return new Enumerable.ListPartition<TSource>(this._source, this._minIndexInclusive, num);
				}
				return this;
			}

			// Token: 0x0600015A RID: 346 RVA: 0x0000FC5C File Offset: 0x0000EC5C
			public TSource TryGetElementAt(int index, out bool found)
			{
				if (index <= this._maxIndexInclusive - this._minIndexInclusive && index < this._source.Count - this._minIndexInclusive)
				{
					found = true;
					return this._source[this._minIndexInclusive + index];
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x0600015B RID: 347 RVA: 0x0000FCB4 File Offset: 0x0000ECB4
			public TSource TryGetFirst(out bool found)
			{
				if (this._source.Count > this._minIndexInclusive)
				{
					found = true;
					return this._source[this._minIndexInclusive];
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x0600015C RID: 348 RVA: 0x0000FCF8 File Offset: 0x0000ECF8
			public TSource TryGetLast(out bool found)
			{
				int num = this._source.Count - 1;
				if (num >= this._minIndexInclusive)
				{
					found = true;
					return this._source[Math.Min(num, this._maxIndexInclusive)];
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600015D RID: 349 RVA: 0x0000FD44 File Offset: 0x0000ED44
			private int Count
			{
				get
				{
					int count = this._source.Count;
					if (count <= this._minIndexInclusive)
					{
						return 0;
					}
					return Math.Min(count - 1, this._maxIndexInclusive) - this._minIndexInclusive + 1;
				}
			}

			// Token: 0x0600015E RID: 350 RVA: 0x0000FD80 File Offset: 0x0000ED80
			public TSource[] ToArray()
			{
				int count = this.Count;
				if (count == 0)
				{
					return Array.Empty<TSource>();
				}
				TSource[] array = new TSource[count];
				int num = 0;
				int num2 = this._minIndexInclusive;
				while (num != array.Length)
				{
					array[num] = this._source[num2];
					num++;
					num2++;
				}
				return array;
			}

			// Token: 0x0600015F RID: 351 RVA: 0x0000FDD4 File Offset: 0x0000EDD4
			public List<TSource> ToList()
			{
				int count = this.Count;
				if (count == 0)
				{
					return new List<TSource>();
				}
				List<TSource> list = new List<TSource>(count);
				int num = this._minIndexInclusive + count;
				for (int num2 = this._minIndexInclusive; num2 != num; num2++)
				{
					list.Add(this._source[num2]);
				}
				return list;
			}

			// Token: 0x06000160 RID: 352 RVA: 0x0000FE25 File Offset: 0x0000EE25
			public int GetCount(bool onlyIfCheap)
			{
				return this.Count;
			}

			// Token: 0x0400002F RID: 47
			private readonly IList<TSource> _source;

			// Token: 0x04000030 RID: 48
			private readonly int _minIndexInclusive;

			// Token: 0x04000031 RID: 49
			private readonly int _maxIndexInclusive;
		}

		// Token: 0x02000019 RID: 25
		private sealed class EnumerablePartition<TSource> : Enumerable.Iterator<TSource>, IPartition<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000161 RID: 353 RVA: 0x0000FE2D File Offset: 0x0000EE2D
			internal EnumerablePartition(IEnumerable<TSource> source, int minIndexInclusive, int maxIndexInclusive)
			{
				this._source = source;
				this._minIndexInclusive = minIndexInclusive;
				this._maxIndexInclusive = maxIndexInclusive;
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000162 RID: 354 RVA: 0x0000FE4A File Offset: 0x0000EE4A
			private bool HasLimit
			{
				get
				{
					return this._maxIndexInclusive != -1;
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0000FE58 File Offset: 0x0000EE58
			private int Limit
			{
				get
				{
					return this._maxIndexInclusive + 1 - this._minIndexInclusive;
				}
			}

			// Token: 0x06000164 RID: 356 RVA: 0x0000FE69 File Offset: 0x0000EE69
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.EnumerablePartition<TSource>(this._source, this._minIndexInclusive, this._maxIndexInclusive);
			}

			// Token: 0x06000165 RID: 357 RVA: 0x0000FE82 File Offset: 0x0000EE82
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x06000166 RID: 358 RVA: 0x0000FEA4 File Offset: 0x0000EEA4
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				if (!this.HasLimit)
				{
					return Math.Max(this._source.Count<TSource>() - this._minIndexInclusive, 0);
				}
				int result;
				using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
				{
					uint num = Enumerable.EnumerablePartition<TSource>.SkipAndCount((uint)(this._maxIndexInclusive + 1), enumerator);
					result = Math.Max((int)(num - (uint)this._minIndexInclusive), 0);
				}
				return result;
			}

			// Token: 0x06000167 RID: 359 RVA: 0x0000FF20 File Offset: 0x0000EF20
			public override bool MoveNext()
			{
				int num = this._state - 3;
				if (num < -2)
				{
					this.Dispose();
					return false;
				}
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						goto IL_54;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				if (!this.SkipBeforeFirst(this._enumerator))
				{
					goto IL_9B;
				}
				this._state = 3;
				IL_54:
				if ((!this.HasLimit || num < this.Limit) && this._enumerator.MoveNext())
				{
					if (this.HasLimit)
					{
						this._state++;
					}
					this._current = this._enumerator.Current;
					return true;
				}
				IL_9B:
				this.Dispose();
				return false;
			}

			// Token: 0x06000168 RID: 360 RVA: 0x0000FFCF File Offset: 0x0000EFCF
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.SelectIPartitionIterator<TSource, TResult>(this, selector);
			}

			// Token: 0x06000169 RID: 361 RVA: 0x0000FFD8 File Offset: 0x0000EFD8
			public IPartition<TSource> Skip(int count)
			{
				int num = this._minIndexInclusive + count;
				if (!this.HasLimit)
				{
					if (num < 0)
					{
						return new Enumerable.EnumerablePartition<TSource>(this, count, -1);
					}
				}
				else if (num > this._maxIndexInclusive)
				{
					return EmptyPartition<TSource>.Instance;
				}
				return new Enumerable.EnumerablePartition<TSource>(this._source, num, this._maxIndexInclusive);
			}

			// Token: 0x0600016A RID: 362 RVA: 0x00010024 File Offset: 0x0000F024
			public IPartition<TSource> Take(int count)
			{
				int num = this._minIndexInclusive + count - 1;
				if (!this.HasLimit)
				{
					if (num < 0)
					{
						return new Enumerable.EnumerablePartition<TSource>(this, 0, count - 1);
					}
				}
				else if (num >= this._maxIndexInclusive)
				{
					return this;
				}
				return new Enumerable.EnumerablePartition<TSource>(this._source, this._minIndexInclusive, num);
			}

			// Token: 0x0600016B RID: 363 RVA: 0x00010070 File Offset: 0x0000F070
			public TSource TryGetElementAt(int index, out bool found)
			{
				if (index >= 0 && (!this.HasLimit || index < this.Limit))
				{
					using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
					{
						if (Enumerable.EnumerablePartition<TSource>.SkipBefore(this._minIndexInclusive + index, enumerator) && enumerator.MoveNext())
						{
							found = true;
							return enumerator.Current;
						}
					}
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x0600016C RID: 364 RVA: 0x000100EC File Offset: 0x0000F0EC
			public TSource TryGetFirst(out bool found)
			{
				using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
				{
					if (this.SkipBeforeFirst(enumerator) && enumerator.MoveNext())
					{
						found = true;
						return enumerator.Current;
					}
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x0600016D RID: 365 RVA: 0x0001014C File Offset: 0x0000F14C
			public TSource TryGetLast(out bool found)
			{
				using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
				{
					if (this.SkipBeforeFirst(enumerator) && enumerator.MoveNext())
					{
						int num = this.Limit - 1;
						int num2 = this.HasLimit ? 0 : int.MinValue;
						TSource result;
						do
						{
							num--;
							result = enumerator.Current;
						}
						while (num >= num2 && enumerator.MoveNext());
						found = true;
						return result;
					}
				}
				found = false;
				return default(TSource);
			}

			// Token: 0x0600016E RID: 366 RVA: 0x000101DC File Offset: 0x0000F1DC
			public TSource[] ToArray()
			{
				using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
				{
					if (this.SkipBeforeFirst(enumerator) && enumerator.MoveNext())
					{
						int num = this.Limit - 1;
						int num2 = this.HasLimit ? 0 : int.MinValue;
						int maxCapacity = this.HasLimit ? this.Limit : int.MaxValue;
						LargeArrayBuilder<TSource> largeArrayBuilder = new LargeArrayBuilder<TSource>(maxCapacity);
						do
						{
							num--;
							largeArrayBuilder.Add(enumerator.Current);
						}
						while (num >= num2 && enumerator.MoveNext());
						return largeArrayBuilder.ToArray();
					}
				}
				return Array.Empty<TSource>();
			}

			// Token: 0x0600016F RID: 367 RVA: 0x0001028C File Offset: 0x0000F28C
			public List<TSource> ToList()
			{
				List<TSource> list = new List<TSource>();
				using (IEnumerator<TSource> enumerator = this._source.GetEnumerator())
				{
					if (this.SkipBeforeFirst(enumerator) && enumerator.MoveNext())
					{
						int num = this.Limit - 1;
						int num2 = this.HasLimit ? 0 : int.MinValue;
						do
						{
							num--;
							list.Add(enumerator.Current);
						}
						while (num >= num2 && enumerator.MoveNext());
					}
				}
				return list;
			}

			// Token: 0x06000170 RID: 368 RVA: 0x00010310 File Offset: 0x0000F310
			private bool SkipBeforeFirst(IEnumerator<TSource> en)
			{
				return Enumerable.EnumerablePartition<TSource>.SkipBefore(this._minIndexInclusive, en);
			}

			// Token: 0x06000171 RID: 369 RVA: 0x0001031E File Offset: 0x0000F31E
			private static bool SkipBefore(int index, IEnumerator<TSource> en)
			{
				return Enumerable.EnumerablePartition<TSource>.SkipAndCount(index, en) == index;
			}

			// Token: 0x06000172 RID: 370 RVA: 0x0001032A File Offset: 0x0000F32A
			private static int SkipAndCount(int index, IEnumerator<TSource> en)
			{
				return (int)Enumerable.EnumerablePartition<TSource>.SkipAndCount((uint)index, en);
			}

			// Token: 0x06000173 RID: 371 RVA: 0x00010334 File Offset: 0x0000F334
			private static uint SkipAndCount(uint index, IEnumerator<TSource> en)
			{
				for (uint num = 0U; num < index; num += 1U)
				{
					if (!en.MoveNext())
					{
						return num;
					}
				}
				return index;
			}

			// Token: 0x04000032 RID: 50
			private readonly IEnumerable<TSource> _source;

			// Token: 0x04000033 RID: 51
			private readonly int _minIndexInclusive;

			// Token: 0x04000034 RID: 52
			private readonly int _maxIndexInclusive;

			// Token: 0x04000035 RID: 53
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x0200001A RID: 26
		[DebuggerDisplay("Count = {CountForDebugger}")]
		private sealed class RangeIterator : Enumerable.Iterator<int>, IPartition<int>, IIListProvider<int>, IEnumerable<int>, IEnumerable
		{
			// Token: 0x06000174 RID: 372 RVA: 0x00010358 File Offset: 0x0000F358
			public override IEnumerable<TResult> Select<TResult>(Func<int, TResult> selector)
			{
				return new Enumerable.SelectRangeIterator<TResult>(this._start, this._end, selector);
			}

			// Token: 0x06000175 RID: 373 RVA: 0x0001036C File Offset: 0x0000F36C
			public int[] ToArray()
			{
				int[] array = new int[this._end - this._start];
				int num = this._start;
				for (int num2 = 0; num2 != array.Length; num2++)
				{
					array[num2] = num;
					num++;
				}
				return array;
			}

			// Token: 0x06000176 RID: 374 RVA: 0x000103AC File Offset: 0x0000F3AC
			public List<int> ToList()
			{
				List<int> list = new List<int>(this._end - this._start);
				for (int num = this._start; num != this._end; num++)
				{
					list.Add(num);
				}
				return list;
			}

			// Token: 0x06000177 RID: 375 RVA: 0x000103EA File Offset: 0x0000F3EA
			public int GetCount(bool onlyIfCheap)
			{
				return this._end - this._start;
			}

			// Token: 0x06000178 RID: 376 RVA: 0x000103F9 File Offset: 0x0000F3F9
			public IPartition<int> Skip(int count)
			{
				if (count >= this._end - this._start)
				{
					return EmptyPartition<int>.Instance;
				}
				return new Enumerable.RangeIterator(this._start + count, this._end - this._start - count);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00010430 File Offset: 0x0000F430
			public IPartition<int> Take(int count)
			{
				int num = this._end - this._start;
				if (count >= num)
				{
					return this;
				}
				return new Enumerable.RangeIterator(this._start, count);
			}

			// Token: 0x0600017A RID: 378 RVA: 0x0001045D File Offset: 0x0000F45D
			public int TryGetElementAt(int index, out bool found)
			{
				if (index < this._end - this._start)
				{
					found = true;
					return this._start + index;
				}
				found = false;
				return 0;
			}

			// Token: 0x0600017B RID: 379 RVA: 0x0001047F File Offset: 0x0000F47F
			public int TryGetFirst(out bool found)
			{
				found = true;
				return this._start;
			}

			// Token: 0x0600017C RID: 380 RVA: 0x0001048A File Offset: 0x0000F48A
			public int TryGetLast(out bool found)
			{
				found = true;
				return this._end - 1;
			}

			// Token: 0x0600017D RID: 381 RVA: 0x00010497 File Offset: 0x0000F497
			public RangeIterator(int start, int count)
			{
				this._start = start;
				this._end = start + count;
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600017E RID: 382 RVA: 0x000103EA File Offset: 0x0000F3EA
			private int CountForDebugger
			{
				get
				{
					return this._end - this._start;
				}
			}

			// Token: 0x0600017F RID: 383 RVA: 0x000104AF File Offset: 0x0000F4AF
			public override Enumerable.Iterator<int> Clone()
			{
				return new Enumerable.RangeIterator(this._start, this._end - this._start);
			}

			// Token: 0x06000180 RID: 384 RVA: 0x000104CC File Offset: 0x0000F4CC
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state == 2)
					{
						int num = this._current + 1;
						this._current = num;
						if (num != this._end)
						{
							return true;
						}
					}
					this._state = -1;
					return false;
				}
				this._current = this._start;
				this._state = 2;
				return true;
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00010522 File Offset: 0x0000F522
			public override void Dispose()
			{
				this._state = -1;
			}

			// Token: 0x04000036 RID: 54
			private readonly int _start;

			// Token: 0x04000037 RID: 55
			private readonly int _end;
		}

		// Token: 0x0200001B RID: 27
		[DebuggerDisplay("Count = {_count}")]
		private sealed class RepeatIterator<TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000182 RID: 386 RVA: 0x0000FFCF File Offset: 0x0000EFCF
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectIPartitionIterator<TResult, TResult2>(this, selector);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x0001052C File Offset: 0x0000F52C
			public TResult[] ToArray()
			{
				TResult[] array = new TResult[this._count];
				if (this._current != null)
				{
					Array.Fill<TResult>(array, this._current);
				}
				return array;
			}

			// Token: 0x06000184 RID: 388 RVA: 0x00010560 File Offset: 0x0000F560
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>(this._count);
				for (int num = 0; num != this._count; num++)
				{
					list.Add(this._current);
				}
				return list;
			}

			// Token: 0x06000185 RID: 389 RVA: 0x00010597 File Offset: 0x0000F597
			public int GetCount(bool onlyIfCheap)
			{
				return this._count;
			}

			// Token: 0x06000186 RID: 390 RVA: 0x0001059F File Offset: 0x0000F59F
			public IPartition<TResult> Skip(int count)
			{
				if (count >= this._count)
				{
					return EmptyPartition<TResult>.Instance;
				}
				return new Enumerable.RepeatIterator<TResult>(this._current, this._count - count);
			}

			// Token: 0x06000187 RID: 391 RVA: 0x000105C3 File Offset: 0x0000F5C3
			public IPartition<TResult> Take(int count)
			{
				if (count >= this._count)
				{
					return this;
				}
				return new Enumerable.RepeatIterator<TResult>(this._current, count);
			}

			// Token: 0x06000188 RID: 392 RVA: 0x000105DC File Offset: 0x0000F5DC
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index < this._count)
				{
					found = true;
					return this._current;
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x06000189 RID: 393 RVA: 0x00010608 File Offset: 0x0000F608
			public TResult TryGetFirst(out bool found)
			{
				found = true;
				return this._current;
			}

			// Token: 0x0600018A RID: 394 RVA: 0x00010608 File Offset: 0x0000F608
			public TResult TryGetLast(out bool found)
			{
				found = true;
				return this._current;
			}

			// Token: 0x0600018B RID: 395 RVA: 0x00010613 File Offset: 0x0000F613
			public RepeatIterator(TResult element, int count)
			{
				this._current = element;
				this._count = count;
			}

			// Token: 0x0600018C RID: 396 RVA: 0x00010629 File Offset: 0x0000F629
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.RepeatIterator<TResult>(this._current, this._count);
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0001063C File Offset: 0x0000F63C
			public override void Dispose()
			{
				this._state = -1;
			}

			// Token: 0x0600018E RID: 398 RVA: 0x00010648 File Offset: 0x0000F648
			public override bool MoveNext()
			{
				int num = this._state - 1;
				if (num >= 0 && num != this._count)
				{
					this._state++;
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x04000038 RID: 56
			private readonly int _count;
		}

		// Token: 0x0200001C RID: 28
		private sealed class ReverseIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x0600018F RID: 399 RVA: 0x00010684 File Offset: 0x0000F684
			public TSource[] ToArray()
			{
				TSource[] array = this._source.ToArray<TSource>();
				Array.Reverse<TSource>(array);
				return array;
			}

			// Token: 0x06000190 RID: 400 RVA: 0x000106A4 File Offset: 0x0000F6A4
			public List<TSource> ToList()
			{
				List<TSource> list = this._source.ToList<TSource>();
				list.Reverse();
				return list;
			}

			// Token: 0x06000191 RID: 401 RVA: 0x000106C4 File Offset: 0x0000F6C4
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					IEnumerable<TSource> source = this._source;
					IIListProvider<TSource> iilistProvider = source as IIListProvider<TSource>;
					int result;
					if (iilistProvider == null)
					{
						ICollection<TSource> collection = source as ICollection<TSource>;
						if (collection == null)
						{
							ICollection collection2 = source as ICollection;
							if (collection2 == null)
							{
								result = -1;
							}
							else
							{
								result = collection2.Count;
							}
						}
						else
						{
							result = collection.Count;
						}
					}
					else
					{
						result = iilistProvider.GetCount(true);
					}
					return result;
				}
				return this._source.Count<TSource>();
			}

			// Token: 0x06000192 RID: 402 RVA: 0x0001072A File Offset: 0x0000F72A
			public ReverseIterator(IEnumerable<TSource> source)
			{
				this._source = source;
			}

			// Token: 0x06000193 RID: 403 RVA: 0x00010739 File Offset: 0x0000F739
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.ReverseIterator<TSource>(this._source);
			}

			// Token: 0x06000194 RID: 404 RVA: 0x00010748 File Offset: 0x0000F748
			public override bool MoveNext()
			{
				if (this._state - 2 <= -2)
				{
					this.Dispose();
					return false;
				}
				int state = this._state;
				if (state == 1)
				{
					Buffer<TSource> buffer = new Buffer<TSource>(this._source);
					this._buffer = buffer._items;
					this._state = buffer._count + 2;
				}
				int num = this._state - 3;
				if (num != -1)
				{
					this._current = this._buffer[num];
					this._state--;
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000195 RID: 405 RVA: 0x000107D1 File Offset: 0x0000F7D1
			public override void Dispose()
			{
				this._buffer = null;
				base.Dispose();
			}

			// Token: 0x04000039 RID: 57
			private readonly IEnumerable<TSource> _source;

			// Token: 0x0400003A RID: 58
			private TSource[] _buffer;
		}

		// Token: 0x0200001D RID: 29
		private sealed class SelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x06000196 RID: 406 RVA: 0x000107E0 File Offset: 0x0000F7E0
			public TResult[] ToArray()
			{
				LargeArrayBuilder<TResult> largeArrayBuilder = new LargeArrayBuilder<TResult>(true);
				foreach (TSource arg in this._source)
				{
					largeArrayBuilder.Add(this._selector(arg));
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x06000197 RID: 407 RVA: 0x00010848 File Offset: 0x0000F848
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>();
				foreach (TSource arg in this._source)
				{
					list.Add(this._selector(arg));
				}
				return list;
			}

			// Token: 0x06000198 RID: 408 RVA: 0x000108A8 File Offset: 0x0000F8A8
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						this._selector(arg);
						num++;
					}
					return num;
				}
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00010908 File Offset: 0x0000F908
			public SelectEnumerableIterator(IEnumerable<TSource> source, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x0600019A RID: 410 RVA: 0x0001091E File Offset: 0x0000F91E
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectEnumerableIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x0600019B RID: 411 RVA: 0x00010931 File Offset: 0x0000F931
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00010954 File Offset: 0x0000F954
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				if (this._enumerator.MoveNext())
				{
					this._current = this._selector(this._enumerator.Current);
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x000109BC File Offset: 0x0000F9BC
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectEnumerableIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x0400003B RID: 59
			private readonly IEnumerable<TSource> _source;

			// Token: 0x0400003C RID: 60
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x0400003D RID: 61
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x0200001E RID: 30
		[DebuggerDisplay("Count = {CountForDebugger}")]
		private sealed class SelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x0600019E RID: 414 RVA: 0x000109D8 File Offset: 0x0000F9D8
			public TResult[] ToArray()
			{
				TResult[] array = new TResult[this._source.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this._selector(this._source[i]);
				}
				return array;
			}

			// Token: 0x0600019F RID: 415 RVA: 0x00010A20 File Offset: 0x0000FA20
			public List<TResult> ToList()
			{
				TSource[] source = this._source;
				List<TResult> list = new List<TResult>(source.Length);
				for (int i = 0; i < source.Length; i++)
				{
					list.Add(this._selector(source[i]));
				}
				return list;
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x00010A64 File Offset: 0x0000FA64
			public int GetCount(bool onlyIfCheap)
			{
				if (!onlyIfCheap)
				{
					foreach (TSource arg in this._source)
					{
						this._selector(arg);
					}
				}
				return this._source.Length;
			}

			// Token: 0x060001A1 RID: 417 RVA: 0x00010AA6 File Offset: 0x0000FAA6
			public IPartition<TResult> Skip(int count)
			{
				if (count >= this._source.Length)
				{
					return EmptyPartition<TResult>.Instance;
				}
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, count, int.MaxValue);
			}

			// Token: 0x060001A2 RID: 418 RVA: 0x00010AD0 File Offset: 0x0000FAD0
			public IPartition<TResult> Take(int count)
			{
				if (count < this._source.Length)
				{
					return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, 0, count - 1);
				}
				return this;
			}

			// Token: 0x060001A3 RID: 419 RVA: 0x00010B04 File Offset: 0x0000FB04
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index < this._source.Length)
				{
					found = true;
					return this._selector(this._source[index]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001A4 RID: 420 RVA: 0x00010B43 File Offset: 0x0000FB43
			public TResult TryGetFirst(out bool found)
			{
				found = true;
				return this._selector(this._source[0]);
			}

			// Token: 0x060001A5 RID: 421 RVA: 0x00010B5F File Offset: 0x0000FB5F
			public TResult TryGetLast(out bool found)
			{
				found = true;
				return this._selector(this._source[this._source.Length - 1]);
			}

			// Token: 0x060001A6 RID: 422 RVA: 0x00010B84 File Offset: 0x0000FB84
			public SelectArrayIterator(TSource[] source, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x00010B9A File Offset: 0x0000FB9A
			private int CountForDebugger
			{
				get
				{
					return this._source.Length;
				}
			}

			// Token: 0x060001A8 RID: 424 RVA: 0x00010BA4 File Offset: 0x0000FBA4
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectArrayIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x060001A9 RID: 425 RVA: 0x00010BB8 File Offset: 0x0000FBB8
			public override bool MoveNext()
			{
				if (this._state < 1 | this._state == this._source.Length + 1)
				{
					this.Dispose();
					return false;
				}
				int state = this._state;
				this._state = state + 1;
				int num = state - 1;
				this._current = this._selector(this._source[num]);
				return true;
			}

			// Token: 0x060001AA RID: 426 RVA: 0x00010C1D File Offset: 0x0000FC1D
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectArrayIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x0400003E RID: 62
			private readonly TSource[] _source;

			// Token: 0x0400003F RID: 63
			private readonly Func<TSource, TResult> _selector;
		}

		// Token: 0x0200001F RID: 31
		private sealed class SelectRangeIterator<TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060001AB RID: 427 RVA: 0x00010C36 File Offset: 0x0000FC36
			public SelectRangeIterator(int start, int end, Func<int, TResult> selector)
			{
				this._start = start;
				this._end = end;
				this._selector = selector;
			}

			// Token: 0x060001AC RID: 428 RVA: 0x00010C53 File Offset: 0x0000FC53
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectRangeIterator<TResult>(this._start, this._end, this._selector);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x00010C6C File Offset: 0x0000FC6C
			public override bool MoveNext()
			{
				if (this._state < 1 || this._state == this._end - this._start + 1)
				{
					this.Dispose();
					return false;
				}
				int state = this._state;
				this._state = state + 1;
				int num = state - 1;
				this._current = this._selector(this._start + num);
				return true;
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00010CCF File Offset: 0x0000FCCF
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectRangeIterator<TResult2>(this._start, this._end, Utilities.CombineSelectors<int, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x060001AF RID: 431 RVA: 0x00010CF0 File Offset: 0x0000FCF0
			public TResult[] ToArray()
			{
				TResult[] array = new TResult[this._end - this._start];
				int start = this._start;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this._selector(start++);
				}
				return array;
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00010D40 File Offset: 0x0000FD40
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>(this._end - this._start);
				for (int num = this._start; num != this._end; num++)
				{
					list.Add(this._selector(num));
				}
				return list;
			}

			// Token: 0x060001B1 RID: 433 RVA: 0x00010D8C File Offset: 0x0000FD8C
			public int GetCount(bool onlyIfCheap)
			{
				if (!onlyIfCheap)
				{
					for (int num = this._start; num != this._end; num++)
					{
						this._selector(num);
					}
				}
				return this._end - this._start;
			}

			// Token: 0x060001B2 RID: 434 RVA: 0x00010DCC File Offset: 0x0000FDCC
			public IPartition<TResult> Skip(int count)
			{
				if (count >= this._end - this._start)
				{
					return EmptyPartition<TResult>.Instance;
				}
				return new Enumerable.SelectRangeIterator<TResult>(this._start + count, this._end, this._selector);
			}

			// Token: 0x060001B3 RID: 435 RVA: 0x00010DFD File Offset: 0x0000FDFD
			public IPartition<TResult> Take(int count)
			{
				if (count >= this._end - this._start)
				{
					return this;
				}
				return new Enumerable.SelectRangeIterator<TResult>(this._start, this._start + count, this._selector);
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00010E2C File Offset: 0x0000FE2C
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index < this._end - this._start)
				{
					found = true;
					return this._selector(this._start + index);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x00010E6C File Offset: 0x0000FE6C
			public TResult TryGetFirst(out bool found)
			{
				found = true;
				return this._selector(this._start);
			}

			// Token: 0x060001B6 RID: 438 RVA: 0x00010E82 File Offset: 0x0000FE82
			public TResult TryGetLast(out bool found)
			{
				found = true;
				return this._selector(this._end - 1);
			}

			// Token: 0x04000040 RID: 64
			private readonly int _start;

			// Token: 0x04000041 RID: 65
			private readonly int _end;

			// Token: 0x04000042 RID: 66
			private readonly Func<int, TResult> _selector;
		}

		// Token: 0x02000020 RID: 32
		[DebuggerDisplay("Count = {CountForDebugger}")]
		private sealed class SelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x060001B7 RID: 439 RVA: 0x00010E9C File Offset: 0x0000FE9C
			public TResult[] ToArray()
			{
				int count = this._source.Count;
				if (count == 0)
				{
					return Array.Empty<TResult>();
				}
				TResult[] array = new TResult[count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this._selector(this._source[i]);
				}
				return array;
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x00010EF4 File Offset: 0x0000FEF4
			public List<TResult> ToList()
			{
				int count = this._source.Count;
				List<TResult> list = new List<TResult>(count);
				for (int i = 0; i < count; i++)
				{
					list.Add(this._selector(this._source[i]));
				}
				return list;
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x00010F40 File Offset: 0x0000FF40
			public int GetCount(bool onlyIfCheap)
			{
				int count = this._source.Count;
				if (!onlyIfCheap)
				{
					for (int i = 0; i < count; i++)
					{
						this._selector(this._source[i]);
					}
				}
				return count;
			}

			// Token: 0x060001BA RID: 442 RVA: 0x00010F81 File Offset: 0x0000FF81
			public IPartition<TResult> Skip(int count)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, count, int.MaxValue);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x00010F9A File Offset: 0x0000FF9A
			public IPartition<TResult> Take(int count)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, 0, count - 1);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00010FB4 File Offset: 0x0000FFB4
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index < this._source.Count)
				{
					found = true;
					return this._selector(this._source[index]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001BD RID: 445 RVA: 0x00010FF8 File Offset: 0x0000FFF8
			public TResult TryGetFirst(out bool found)
			{
				if (this._source.Count != 0)
				{
					found = true;
					return this._selector(this._source[0]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001BE RID: 446 RVA: 0x0001103C File Offset: 0x0001003C
			public TResult TryGetLast(out bool found)
			{
				int count = this._source.Count;
				if (count != 0)
				{
					found = true;
					return this._selector(this._source[count - 1]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001BF RID: 447 RVA: 0x00011081 File Offset: 0x00010081
			public SelectListIterator(List<TSource> source, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x060001C0 RID: 448 RVA: 0x00011097 File Offset: 0x00010097
			private int CountForDebugger
			{
				get
				{
					return this._source.Count;
				}
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x000110A4 File Offset: 0x000100A4
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectListIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x060001C2 RID: 450 RVA: 0x000110B8 File Offset: 0x000100B8
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				if (this._enumerator.MoveNext())
				{
					this._current = this._selector(this._enumerator.Current);
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00011120 File Offset: 0x00010120
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectListIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x04000043 RID: 67
			private readonly List<TSource> _source;

			// Token: 0x04000044 RID: 68
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x04000045 RID: 69
			private List<TSource>.Enumerator _enumerator;
		}

		// Token: 0x02000021 RID: 33
		[DebuggerDisplay("Count = {CountForDebugger}")]
		private sealed class SelectIListIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x060001C4 RID: 452 RVA: 0x0001113C File Offset: 0x0001013C
			public TResult[] ToArray()
			{
				int count = this._source.Count;
				if (count == 0)
				{
					return Array.Empty<TResult>();
				}
				TResult[] array = new TResult[count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this._selector(this._source[i]);
				}
				return array;
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x00011194 File Offset: 0x00010194
			public List<TResult> ToList()
			{
				int count = this._source.Count;
				List<TResult> list = new List<TResult>(count);
				for (int i = 0; i < count; i++)
				{
					list.Add(this._selector(this._source[i]));
				}
				return list;
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x000111E0 File Offset: 0x000101E0
			public int GetCount(bool onlyIfCheap)
			{
				int count = this._source.Count;
				if (!onlyIfCheap)
				{
					for (int i = 0; i < count; i++)
					{
						this._selector(this._source[i]);
					}
				}
				return count;
			}

			// Token: 0x060001C7 RID: 455 RVA: 0x00011221 File Offset: 0x00010221
			public IPartition<TResult> Skip(int count)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, count, int.MaxValue);
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x0001123A File Offset: 0x0001023A
			public IPartition<TResult> Take(int count)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, 0, count - 1);
			}

			// Token: 0x060001C9 RID: 457 RVA: 0x00011254 File Offset: 0x00010254
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index < this._source.Count)
				{
					found = true;
					return this._selector(this._source[index]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00011298 File Offset: 0x00010298
			public TResult TryGetFirst(out bool found)
			{
				if (this._source.Count != 0)
				{
					found = true;
					return this._selector(this._source[0]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001CB RID: 459 RVA: 0x000112DC File Offset: 0x000102DC
			public TResult TryGetLast(out bool found)
			{
				int count = this._source.Count;
				if (count != 0)
				{
					found = true;
					return this._selector(this._source[count - 1]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00011321 File Offset: 0x00010321
			public SelectIListIterator(IList<TSource> source, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x060001CD RID: 461 RVA: 0x00011337 File Offset: 0x00010337
			private int CountForDebugger
			{
				get
				{
					return this._source.Count;
				}
			}

			// Token: 0x060001CE RID: 462 RVA: 0x00011344 File Offset: 0x00010344
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectIListIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x060001CF RID: 463 RVA: 0x00011358 File Offset: 0x00010358
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				if (this._enumerator.MoveNext())
				{
					this._current = this._selector(this._enumerator.Current);
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x060001D0 RID: 464 RVA: 0x000113C0 File Offset: 0x000103C0
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x060001D1 RID: 465 RVA: 0x000113E2 File Offset: 0x000103E2
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectIListIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x04000046 RID: 70
			private readonly IList<TSource> _source;

			// Token: 0x04000047 RID: 71
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x04000048 RID: 72
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000022 RID: 34
		private sealed class SelectIPartitionIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<TResult>, IEnumerable
		{
			// Token: 0x060001D2 RID: 466 RVA: 0x000113FB File Offset: 0x000103FB
			public SelectIPartitionIterator(IPartition<TSource> source, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x00011411 File Offset: 0x00010411
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectIPartitionIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x00011424 File Offset: 0x00010424
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				if (this._enumerator.MoveNext())
				{
					this._current = this._selector(this._enumerator.Current);
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x0001148C File Offset: 0x0001048C
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x060001D6 RID: 470 RVA: 0x000114AE File Offset: 0x000104AE
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectIPartitionIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x060001D7 RID: 471 RVA: 0x000114C7 File Offset: 0x000104C7
			public IPartition<TResult> Skip(int count)
			{
				return new Enumerable.SelectIPartitionIterator<TSource, TResult>(this._source.Skip(count), this._selector);
			}

			// Token: 0x060001D8 RID: 472 RVA: 0x000114E0 File Offset: 0x000104E0
			public IPartition<TResult> Take(int count)
			{
				return new Enumerable.SelectIPartitionIterator<TSource, TResult>(this._source.Take(count), this._selector);
			}

			// Token: 0x060001D9 RID: 473 RVA: 0x000114FC File Offset: 0x000104FC
			public TResult TryGetElementAt(int index, out bool found)
			{
				bool flag;
				TSource arg = this._source.TryGetElementAt(index, out flag);
				found = flag;
				if (!flag)
				{
					return default(TResult);
				}
				return this._selector(arg);
			}

			// Token: 0x060001DA RID: 474 RVA: 0x00011534 File Offset: 0x00010534
			public TResult TryGetFirst(out bool found)
			{
				bool flag;
				TSource arg = this._source.TryGetFirst(out flag);
				found = flag;
				if (!flag)
				{
					return default(TResult);
				}
				return this._selector(arg);
			}

			// Token: 0x060001DB RID: 475 RVA: 0x0001156C File Offset: 0x0001056C
			public TResult TryGetLast(out bool found)
			{
				bool flag;
				TSource arg = this._source.TryGetLast(out flag);
				found = flag;
				if (!flag)
				{
					return default(TResult);
				}
				return this._selector(arg);
			}

			// Token: 0x060001DC RID: 476 RVA: 0x000115A4 File Offset: 0x000105A4
			private TResult[] LazyToArray()
			{
				LargeArrayBuilder<TResult> largeArrayBuilder = new LargeArrayBuilder<TResult>(true);
				foreach (TSource arg in this._source)
				{
					largeArrayBuilder.Add(this._selector(arg));
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x060001DD RID: 477 RVA: 0x0001160C File Offset: 0x0001060C
			private TResult[] PreallocatingToArray(int count)
			{
				TResult[] array = new TResult[count];
				int num = 0;
				foreach (TSource arg in this._source)
				{
					array[num] = this._selector(arg);
					num++;
				}
				return array;
			}

			// Token: 0x060001DE RID: 478 RVA: 0x00011674 File Offset: 0x00010674
			public TResult[] ToArray()
			{
				int count = this._source.GetCount(true);
				TResult[] result;
				if (count != -1)
				{
					if (count != 0)
					{
						result = this.PreallocatingToArray(count);
					}
					else
					{
						result = Array.Empty<TResult>();
					}
				}
				else
				{
					result = this.LazyToArray();
				}
				return result;
			}

			// Token: 0x060001DF RID: 479 RVA: 0x000116B4 File Offset: 0x000106B4
			public List<TResult> ToList()
			{
				int count = this._source.GetCount(true);
				List<TResult> list;
				if (count != -1)
				{
					if (count == 0)
					{
						return new List<TResult>();
					}
					list = new List<TResult>(count);
				}
				else
				{
					list = new List<TResult>();
				}
				foreach (TSource arg in this._source)
				{
					list.Add(this._selector(arg));
				}
				return list;
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x00011738 File Offset: 0x00010738
			public int GetCount(bool onlyIfCheap)
			{
				checked
				{
					if (!onlyIfCheap)
					{
						int num = 0;
						foreach (TSource arg in this._source)
						{
							this._selector(arg);
							num++;
						}
						return num;
					}
					return this._source.GetCount(onlyIfCheap);
				}
			}

			// Token: 0x04000049 RID: 73
			private readonly IPartition<TSource> _source;

			// Token: 0x0400004A RID: 74
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x0400004B RID: 75
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000023 RID: 35
		[DebuggerDisplay("Count = {Count}")]
		private sealed class SelectListPartitionIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IPartition<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x060001E1 RID: 481 RVA: 0x000117A4 File Offset: 0x000107A4
			public SelectListPartitionIterator(IList<TSource> source, Func<TSource, TResult> selector, int minIndexInclusive, int maxIndexInclusive)
			{
				this._source = source;
				this._selector = selector;
				this._minIndexInclusive = minIndexInclusive;
				this._maxIndexInclusive = maxIndexInclusive;
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x000117C9 File Offset: 0x000107C9
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, this._minIndexInclusive, this._maxIndexInclusive);
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x000117E8 File Offset: 0x000107E8
			public override bool MoveNext()
			{
				int num = this._state - 1;
				if (num <= this._maxIndexInclusive - this._minIndexInclusive && num < this._source.Count - this._minIndexInclusive)
				{
					this._current = this._selector(this._source[this._minIndexInclusive + num]);
					this._state++;
					return true;
				}
				this.Dispose();
				return false;
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0001185E File Offset: 0x0001085E
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.SelectListPartitionIterator<TSource, TResult2>(this._source, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector), this._minIndexInclusive, this._maxIndexInclusive);
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x00011884 File Offset: 0x00010884
			public IPartition<TResult> Skip(int count)
			{
				int num = this._minIndexInclusive + count;
				if (num <= this._maxIndexInclusive)
				{
					return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, num, this._maxIndexInclusive);
				}
				return EmptyPartition<TResult>.Instance;
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x000118C4 File Offset: 0x000108C4
			public IPartition<TResult> Take(int count)
			{
				int num = this._minIndexInclusive + count - 1;
				if (num < this._maxIndexInclusive)
				{
					return new Enumerable.SelectListPartitionIterator<TSource, TResult>(this._source, this._selector, this._minIndexInclusive, num);
				}
				return this;
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x00011900 File Offset: 0x00010900
			public TResult TryGetElementAt(int index, out bool found)
			{
				if (index <= this._maxIndexInclusive - this._minIndexInclusive && index < this._source.Count - this._minIndexInclusive)
				{
					found = true;
					return this._selector(this._source[this._minIndexInclusive + index]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x00011960 File Offset: 0x00010960
			public TResult TryGetFirst(out bool found)
			{
				if (this._source.Count > this._minIndexInclusive)
				{
					found = true;
					return this._selector(this._source[this._minIndexInclusive]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x000119AC File Offset: 0x000109AC
			public TResult TryGetLast(out bool found)
			{
				int num = this._source.Count - 1;
				if (num >= this._minIndexInclusive)
				{
					found = true;
					return this._selector(this._source[Math.Min(num, this._maxIndexInclusive)]);
				}
				found = false;
				return default(TResult);
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x060001EA RID: 490 RVA: 0x00011A04 File Offset: 0x00010A04
			private int Count
			{
				get
				{
					int count = this._source.Count;
					if (count <= this._minIndexInclusive)
					{
						return 0;
					}
					return Math.Min(count - 1, this._maxIndexInclusive) - this._minIndexInclusive + 1;
				}
			}

			// Token: 0x060001EB RID: 491 RVA: 0x00011A40 File Offset: 0x00010A40
			public TResult[] ToArray()
			{
				int count = this.Count;
				if (count == 0)
				{
					return Array.Empty<TResult>();
				}
				TResult[] array = new TResult[count];
				int num = 0;
				int num2 = this._minIndexInclusive;
				while (num != array.Length)
				{
					array[num] = this._selector(this._source[num2]);
					num++;
					num2++;
				}
				return array;
			}

			// Token: 0x060001EC RID: 492 RVA: 0x00011A9C File Offset: 0x00010A9C
			public List<TResult> ToList()
			{
				int count = this.Count;
				if (count == 0)
				{
					return new List<TResult>();
				}
				List<TResult> list = new List<TResult>(count);
				int num = this._minIndexInclusive + count;
				for (int num2 = this._minIndexInclusive; num2 != num; num2++)
				{
					list.Add(this._selector(this._source[num2]));
				}
				return list;
			}

			// Token: 0x060001ED RID: 493 RVA: 0x00011AF8 File Offset: 0x00010AF8
			public int GetCount(bool onlyIfCheap)
			{
				int count = this.Count;
				if (!onlyIfCheap)
				{
					int num = this._minIndexInclusive + count;
					for (int num2 = this._minIndexInclusive; num2 != num; num2++)
					{
						this._selector(this._source[num2]);
					}
				}
				return count;
			}

			// Token: 0x0400004C RID: 76
			private readonly IList<TSource> _source;

			// Token: 0x0400004D RID: 77
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x0400004E RID: 78
			private readonly int _minIndexInclusive;

			// Token: 0x0400004F RID: 79
			private readonly int _maxIndexInclusive;
		}

		// Token: 0x02000024 RID: 36
		private sealed class SelectManySingleSelectorIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x060001EE RID: 494 RVA: 0x00011B44 File Offset: 0x00010B44
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						num += this._selector(arg).Count<TResult>();
					}
					return num;
				}
			}

			// Token: 0x060001EF RID: 495 RVA: 0x00011BA8 File Offset: 0x00010BA8
			public TResult[] ToArray()
			{
				SparseArrayBuilder<TResult> sparseArrayBuilder = new SparseArrayBuilder<TResult>(true);
				ArrayBuilder<IEnumerable<TResult>> arrayBuilder = default(ArrayBuilder<IEnumerable<TResult>>);
				foreach (TSource arg in this._source)
				{
					IEnumerable<TResult> enumerable = this._selector(arg);
					if (sparseArrayBuilder.ReserveOrAdd(enumerable))
					{
						arrayBuilder.Add(enumerable);
					}
				}
				TResult[] array = sparseArrayBuilder.ToArray();
				ArrayBuilder<Marker> markers = sparseArrayBuilder.Markers;
				for (int i = 0; i < markers.Count; i++)
				{
					Marker marker = markers[i];
					IEnumerable<TResult> source = arrayBuilder[i];
					EnumerableHelpers.Copy<TResult>(source, array, marker.Index, marker.Count);
				}
				return array;
			}

			// Token: 0x060001F0 RID: 496 RVA: 0x00011C7C File Offset: 0x00010C7C
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>();
				foreach (TSource arg in this._source)
				{
					list.AddRange(this._selector(arg));
				}
				return list;
			}

			// Token: 0x060001F1 RID: 497 RVA: 0x00011CDC File Offset: 0x00010CDC
			internal SelectManySingleSelectorIterator(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
			{
				this._source = source;
				this._selector = selector;
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x00011CF2 File Offset: 0x00010CF2
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.SelectManySingleSelectorIterator<TSource, TResult>(this._source, this._selector);
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x00011D05 File Offset: 0x00010D05
			public override void Dispose()
			{
				if (this._subEnumerator != null)
				{
					this._subEnumerator.Dispose();
					this._subEnumerator = null;
				}
				if (this._sourceEnumerator != null)
				{
					this._sourceEnumerator.Dispose();
					this._sourceEnumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x060001F4 RID: 500 RVA: 0x00011D44 File Offset: 0x00010D44
			public override bool MoveNext()
			{
				switch (this._state)
				{
				case 1:
					this._sourceEnumerator = this._source.GetEnumerator();
					this._state = 2;
					break;
				case 2:
					break;
				case 3:
					goto IL_6F;
				default:
					goto IL_AA;
				}
				IL_38:
				if (!this._sourceEnumerator.MoveNext())
				{
					goto IL_AA;
				}
				TSource arg = this._sourceEnumerator.Current;
				this._subEnumerator = this._selector(arg).GetEnumerator();
				this._state = 3;
				IL_6F:
				if (!this._subEnumerator.MoveNext())
				{
					this._subEnumerator.Dispose();
					this._subEnumerator = null;
					this._state = 2;
					goto IL_38;
				}
				this._current = this._subEnumerator.Current;
				return true;
				IL_AA:
				this.Dispose();
				return false;
			}

			// Token: 0x04000050 RID: 80
			private readonly IEnumerable<TSource> _source;

			// Token: 0x04000051 RID: 81
			private readonly Func<TSource, IEnumerable<TResult>> _selector;

			// Token: 0x04000052 RID: 82
			private IEnumerator<TSource> _sourceEnumerator;

			// Token: 0x04000053 RID: 83
			private IEnumerator<TResult> _subEnumerator;
		}

		// Token: 0x02000025 RID: 37
		private abstract class UnionIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x060001F5 RID: 501 RVA: 0x00011E04 File Offset: 0x00010E04
			private Set<TSource> FillSet()
			{
				Set<TSource> set = new Set<TSource>(this._comparer);
				int num = 0;
				for (;;)
				{
					IEnumerable<TSource> enumerable = this.GetEnumerable(num);
					if (enumerable == null)
					{
						break;
					}
					set.UnionWith(enumerable);
					num++;
				}
				return set;
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x00011E38 File Offset: 0x00010E38
			public TSource[] ToArray()
			{
				return this.FillSet().ToArray();
			}

			// Token: 0x060001F7 RID: 503 RVA: 0x00011E45 File Offset: 0x00010E45
			public List<TSource> ToList()
			{
				return this.FillSet().ToList();
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x00011E52 File Offset: 0x00010E52
			public int GetCount(bool onlyIfCheap)
			{
				if (!onlyIfCheap)
				{
					return this.FillSet().Count;
				}
				return -1;
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x00011E64 File Offset: 0x00010E64
			protected UnionIterator(IEqualityComparer<TSource> comparer)
			{
				this._comparer = comparer;
			}

			// Token: 0x060001FA RID: 506 RVA: 0x00011E73 File Offset: 0x00010E73
			public sealed override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
					this._set = null;
				}
				base.Dispose();
			}

			// Token: 0x060001FB RID: 507
			internal abstract IEnumerable<TSource> GetEnumerable(int index);

			// Token: 0x060001FC RID: 508
			internal abstract Enumerable.UnionIterator<TSource> Union(IEnumerable<TSource> next);

			// Token: 0x060001FD RID: 509 RVA: 0x00011E9C File Offset: 0x00010E9C
			private void SetEnumerator(IEnumerator<TSource> enumerator)
			{
				IEnumerator<TSource> enumerator2 = this._enumerator;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				this._enumerator = enumerator;
			}

			// Token: 0x060001FE RID: 510 RVA: 0x00011EB8 File Offset: 0x00010EB8
			private void StoreFirst()
			{
				Set<TSource> set = new Set<TSource>(this._comparer);
				TSource tsource = this._enumerator.Current;
				set.Add(tsource);
				this._current = tsource;
				this._set = set;
			}

			// Token: 0x060001FF RID: 511 RVA: 0x00011EF4 File Offset: 0x00010EF4
			private bool GetNext()
			{
				Set<TSource> set = this._set;
				while (this._enumerator.MoveNext())
				{
					TSource tsource = this._enumerator.Current;
					if (set.Add(tsource))
					{
						this._current = tsource;
						return true;
					}
				}
				return false;
			}

			// Token: 0x06000200 RID: 512 RVA: 0x00011F38 File Offset: 0x00010F38
			public sealed override bool MoveNext()
			{
				if (this._state == 1)
				{
					for (IEnumerable<TSource> enumerable = this.GetEnumerable(0); enumerable != null; enumerable = this.GetEnumerable(this._state - 1))
					{
						IEnumerator<TSource> enumerator = enumerable.GetEnumerator();
						this.SetEnumerator(enumerator);
						this._state++;
						if (enumerator.MoveNext())
						{
							this.StoreFirst();
							return true;
						}
					}
				}
				else if (this._state > 0)
				{
					while (!this.GetNext())
					{
						IEnumerable<TSource> enumerable2 = this.GetEnumerable(this._state - 1);
						if (enumerable2 == null)
						{
							goto IL_94;
						}
						this.SetEnumerator(enumerable2.GetEnumerator());
						this._state++;
					}
					return true;
				}
				IL_94:
				this.Dispose();
				return false;
			}

			// Token: 0x04000054 RID: 84
			internal readonly IEqualityComparer<TSource> _comparer;

			// Token: 0x04000055 RID: 85
			private IEnumerator<TSource> _enumerator;

			// Token: 0x04000056 RID: 86
			private Set<TSource> _set;
		}

		// Token: 0x02000026 RID: 38
		private sealed class WhereEnumerableIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000201 RID: 513 RVA: 0x00011FE0 File Offset: 0x00010FE0
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						if (this._predicate(arg))
						{
							num++;
						}
					}
					return num;
				}
			}

			// Token: 0x06000202 RID: 514 RVA: 0x00012040 File Offset: 0x00011040
			public TSource[] ToArray()
			{
				LargeArrayBuilder<TSource> largeArrayBuilder = new LargeArrayBuilder<TSource>(true);
				foreach (TSource tsource in this._source)
				{
					if (this._predicate(tsource))
					{
						largeArrayBuilder.Add(tsource);
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x06000203 RID: 515 RVA: 0x000120AC File Offset: 0x000110AC
			public List<TSource> ToList()
			{
				List<TSource> list = new List<TSource>();
				foreach (TSource tsource in this._source)
				{
					if (this._predicate(tsource))
					{
						list.Add(tsource);
					}
				}
				return list;
			}

			// Token: 0x06000204 RID: 516 RVA: 0x00012110 File Offset: 0x00011110
			public WhereEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate)
			{
				this._source = source;
				this._predicate = predicate;
			}

			// Token: 0x06000205 RID: 517 RVA: 0x00012126 File Offset: 0x00011126
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.WhereEnumerableIterator<TSource>(this._source, this._predicate);
			}

			// Token: 0x06000206 RID: 518 RVA: 0x00012139 File Offset: 0x00011139
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x06000207 RID: 519 RVA: 0x0001215C File Offset: 0x0001115C
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				while (this._enumerator.MoveNext())
				{
					TSource tsource = this._enumerator.Current;
					if (this._predicate(tsource))
					{
						this._current = tsource;
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000208 RID: 520 RVA: 0x000121CB File Offset: 0x000111CB
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.WhereSelectEnumerableIterator<TSource, TResult>(this._source, this._predicate, selector);
			}

			// Token: 0x06000209 RID: 521 RVA: 0x000121DF File Offset: 0x000111DF
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return new Enumerable.WhereEnumerableIterator<TSource>(this._source, Utilities.CombinePredicates<TSource>(this._predicate, predicate));
			}

			// Token: 0x04000057 RID: 87
			private readonly IEnumerable<TSource> _source;

			// Token: 0x04000058 RID: 88
			private readonly Func<TSource, bool> _predicate;

			// Token: 0x04000059 RID: 89
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x02000027 RID: 39
		internal sealed class WhereArrayIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x0600020A RID: 522 RVA: 0x000121F8 File Offset: 0x000111F8
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						if (this._predicate(arg))
						{
							num++;
						}
					}
					return num;
				}
			}

			// Token: 0x0600020B RID: 523 RVA: 0x0001223C File Offset: 0x0001123C
			public TSource[] ToArray()
			{
				LargeArrayBuilder<TSource> largeArrayBuilder = new LargeArrayBuilder<TSource>(this._source.Length);
				foreach (TSource tsource in this._source)
				{
					if (this._predicate(tsource))
					{
						largeArrayBuilder.Add(tsource);
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x0600020C RID: 524 RVA: 0x00012294 File Offset: 0x00011294
			public List<TSource> ToList()
			{
				List<TSource> list = new List<TSource>();
				foreach (TSource tsource in this._source)
				{
					if (this._predicate(tsource))
					{
						list.Add(tsource);
					}
				}
				return list;
			}

			// Token: 0x0600020D RID: 525 RVA: 0x000122DA File Offset: 0x000112DA
			public WhereArrayIterator(TSource[] source, Func<TSource, bool> predicate)
			{
				this._source = source;
				this._predicate = predicate;
			}

			// Token: 0x0600020E RID: 526 RVA: 0x000122F0 File Offset: 0x000112F0
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.WhereArrayIterator<TSource>(this._source, this._predicate);
			}

			// Token: 0x0600020F RID: 527 RVA: 0x00012304 File Offset: 0x00011304
			public override bool MoveNext()
			{
				int i = this._state - 1;
				TSource[] source = this._source;
				while (i < source.Length)
				{
					TSource tsource = source[i];
					int state = this._state;
					this._state = state + 1;
					i = state;
					if (this._predicate(tsource))
					{
						this._current = tsource;
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000210 RID: 528 RVA: 0x00012361 File Offset: 0x00011361
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.WhereSelectArrayIterator<TSource, TResult>(this._source, this._predicate, selector);
			}

			// Token: 0x06000211 RID: 529 RVA: 0x00012375 File Offset: 0x00011375
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return new Enumerable.WhereArrayIterator<TSource>(this._source, Utilities.CombinePredicates<TSource>(this._predicate, predicate));
			}

			// Token: 0x0400005A RID: 90
			private readonly TSource[] _source;

			// Token: 0x0400005B RID: 91
			private readonly Func<TSource, bool> _predicate;
		}

		// Token: 0x02000028 RID: 40
		private sealed class WhereListIterator<TSource> : Enumerable.Iterator<TSource>, IIListProvider<TSource>, IEnumerable<!0>, IEnumerable
		{
			// Token: 0x06000212 RID: 530 RVA: 0x00012390 File Offset: 0x00011390
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource arg = this._source[i];
					checked
					{
						if (this._predicate(arg))
						{
							num++;
						}
					}
				}
				return num;
			}

			// Token: 0x06000213 RID: 531 RVA: 0x000123DC File Offset: 0x000113DC
			public TSource[] ToArray()
			{
				LargeArrayBuilder<TSource> largeArrayBuilder = new LargeArrayBuilder<TSource>(this._source.Count);
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource tsource = this._source[i];
					if (this._predicate(tsource))
					{
						largeArrayBuilder.Add(tsource);
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0001243C File Offset: 0x0001143C
			public List<TSource> ToList()
			{
				List<TSource> list = new List<TSource>();
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource tsource = this._source[i];
					if (this._predicate(tsource))
					{
						list.Add(tsource);
					}
				}
				return list;
			}

			// Token: 0x06000215 RID: 533 RVA: 0x00012488 File Offset: 0x00011488
			public WhereListIterator(List<TSource> source, Func<TSource, bool> predicate)
			{
				this._source = source;
				this._predicate = predicate;
			}

			// Token: 0x06000216 RID: 534 RVA: 0x0001249E File Offset: 0x0001149E
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.WhereListIterator<TSource>(this._source, this._predicate);
			}

			// Token: 0x06000217 RID: 535 RVA: 0x000124B4 File Offset: 0x000114B4
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				while (this._enumerator.MoveNext())
				{
					TSource tsource = this._enumerator.Current;
					if (this._predicate(tsource))
					{
						this._current = tsource;
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000218 RID: 536 RVA: 0x00012523 File Offset: 0x00011523
			public override IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.WhereSelectListIterator<TSource, TResult>(this._source, this._predicate, selector);
			}

			// Token: 0x06000219 RID: 537 RVA: 0x00012537 File Offset: 0x00011537
			public override IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return new Enumerable.WhereListIterator<TSource>(this._source, Utilities.CombinePredicates<TSource>(this._predicate, predicate));
			}

			// Token: 0x0400005C RID: 92
			private readonly List<TSource> _source;

			// Token: 0x0400005D RID: 93
			private readonly Func<TSource, bool> _predicate;

			// Token: 0x0400005E RID: 94
			private List<TSource>.Enumerator _enumerator;
		}

		// Token: 0x02000029 RID: 41
		private sealed class WhereSelectArrayIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x0600021A RID: 538 RVA: 0x00012550 File Offset: 0x00011550
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						if (this._predicate(arg))
						{
							this._selector(arg);
							num++;
						}
					}
					return num;
				}
			}

			// Token: 0x0600021B RID: 539 RVA: 0x000125A4 File Offset: 0x000115A4
			public TResult[] ToArray()
			{
				LargeArrayBuilder<TResult> largeArrayBuilder = new LargeArrayBuilder<TResult>(this._source.Length);
				foreach (TSource arg in this._source)
				{
					if (this._predicate(arg))
					{
						largeArrayBuilder.Add(this._selector(arg));
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x0600021C RID: 540 RVA: 0x00012608 File Offset: 0x00011608
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>();
				foreach (TSource arg in this._source)
				{
					if (this._predicate(arg))
					{
						list.Add(this._selector(arg));
					}
				}
				return list;
			}

			// Token: 0x0600021D RID: 541 RVA: 0x00012659 File Offset: 0x00011659
			public WhereSelectArrayIterator(TSource[] source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._predicate = predicate;
				this._selector = selector;
			}

			// Token: 0x0600021E RID: 542 RVA: 0x00012676 File Offset: 0x00011676
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.WhereSelectArrayIterator<TSource, TResult>(this._source, this._predicate, this._selector);
			}

			// Token: 0x0600021F RID: 543 RVA: 0x00012690 File Offset: 0x00011690
			public override bool MoveNext()
			{
				int i = this._state - 1;
				TSource[] source = this._source;
				while (i < source.Length)
				{
					TSource arg = source[i];
					int state = this._state;
					this._state = state + 1;
					i = state;
					if (this._predicate(arg))
					{
						this._current = this._selector(arg);
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000220 RID: 544 RVA: 0x000126F8 File Offset: 0x000116F8
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.WhereSelectArrayIterator<TSource, TResult2>(this._source, this._predicate, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x0400005F RID: 95
			private readonly TSource[] _source;

			// Token: 0x04000060 RID: 96
			private readonly Func<TSource, bool> _predicate;

			// Token: 0x04000061 RID: 97
			private readonly Func<TSource, TResult> _selector;
		}

		// Token: 0x0200002A RID: 42
		private sealed class WhereSelectListIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x06000221 RID: 545 RVA: 0x00012718 File Offset: 0x00011718
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource arg = this._source[i];
					checked
					{
						if (this._predicate(arg))
						{
							this._selector(arg);
							num++;
						}
					}
				}
				return num;
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00012770 File Offset: 0x00011770
			public TResult[] ToArray()
			{
				LargeArrayBuilder<TResult> largeArrayBuilder = new LargeArrayBuilder<TResult>(this._source.Count);
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource arg = this._source[i];
					if (this._predicate(arg))
					{
						largeArrayBuilder.Add(this._selector(arg));
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x06000223 RID: 547 RVA: 0x000127DC File Offset: 0x000117DC
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>();
				for (int i = 0; i < this._source.Count; i++)
				{
					TSource arg = this._source[i];
					if (this._predicate(arg))
					{
						list.Add(this._selector(arg));
					}
				}
				return list;
			}

			// Token: 0x06000224 RID: 548 RVA: 0x00012833 File Offset: 0x00011833
			public WhereSelectListIterator(List<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._predicate = predicate;
				this._selector = selector;
			}

			// Token: 0x06000225 RID: 549 RVA: 0x00012850 File Offset: 0x00011850
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.WhereSelectListIterator<TSource, TResult>(this._source, this._predicate, this._selector);
			}

			// Token: 0x06000226 RID: 550 RVA: 0x0001286C File Offset: 0x0001186C
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				while (this._enumerator.MoveNext())
				{
					TSource arg = this._enumerator.Current;
					if (this._predicate(arg))
					{
						this._current = this._selector(arg);
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x06000227 RID: 551 RVA: 0x000128E6 File Offset: 0x000118E6
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.WhereSelectListIterator<TSource, TResult2>(this._source, this._predicate, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x04000062 RID: 98
			private readonly List<TSource> _source;

			// Token: 0x04000063 RID: 99
			private readonly Func<TSource, bool> _predicate;

			// Token: 0x04000064 RID: 100
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x04000065 RID: 101
			private List<TSource>.Enumerator _enumerator;
		}

		// Token: 0x0200002B RID: 43
		private sealed class WhereSelectEnumerableIterator<TSource, TResult> : Enumerable.Iterator<TResult>, IIListProvider<TResult>, IEnumerable<!1>, IEnumerable
		{
			// Token: 0x06000228 RID: 552 RVA: 0x00012908 File Offset: 0x00011908
			public int GetCount(bool onlyIfCheap)
			{
				if (onlyIfCheap)
				{
					return -1;
				}
				int num = 0;
				checked
				{
					foreach (TSource arg in this._source)
					{
						if (this._predicate(arg))
						{
							this._selector(arg);
							num++;
						}
					}
					return num;
				}
			}

			// Token: 0x06000229 RID: 553 RVA: 0x00012978 File Offset: 0x00011978
			public TResult[] ToArray()
			{
				LargeArrayBuilder<TResult> largeArrayBuilder = new LargeArrayBuilder<TResult>(true);
				foreach (TSource arg in this._source)
				{
					if (this._predicate(arg))
					{
						largeArrayBuilder.Add(this._selector(arg));
					}
				}
				return largeArrayBuilder.ToArray();
			}

			// Token: 0x0600022A RID: 554 RVA: 0x000129F0 File Offset: 0x000119F0
			public List<TResult> ToList()
			{
				List<TResult> list = new List<TResult>();
				foreach (TSource arg in this._source)
				{
					if (this._predicate(arg))
					{
						list.Add(this._selector(arg));
					}
				}
				return list;
			}

			// Token: 0x0600022B RID: 555 RVA: 0x00012A60 File Offset: 0x00011A60
			public WhereSelectEnumerableIterator(IEnumerable<TSource> source, Func<TSource, bool> predicate, Func<TSource, TResult> selector)
			{
				this._source = source;
				this._predicate = predicate;
				this._selector = selector;
			}

			// Token: 0x0600022C RID: 556 RVA: 0x00012A7D File Offset: 0x00011A7D
			public override Enumerable.Iterator<TResult> Clone()
			{
				return new Enumerable.WhereSelectEnumerableIterator<TSource, TResult>(this._source, this._predicate, this._selector);
			}

			// Token: 0x0600022D RID: 557 RVA: 0x00012A96 File Offset: 0x00011A96
			public override void Dispose()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Dispose();
					this._enumerator = null;
				}
				base.Dispose();
			}

			// Token: 0x0600022E RID: 558 RVA: 0x00012AB8 File Offset: 0x00011AB8
			public override bool MoveNext()
			{
				int state = this._state;
				if (state != 1)
				{
					if (state != 2)
					{
						return false;
					}
				}
				else
				{
					this._enumerator = this._source.GetEnumerator();
					this._state = 2;
				}
				while (this._enumerator.MoveNext())
				{
					TSource arg = this._enumerator.Current;
					if (this._predicate(arg))
					{
						this._current = this._selector(arg);
						return true;
					}
				}
				this.Dispose();
				return false;
			}

			// Token: 0x0600022F RID: 559 RVA: 0x00012B32 File Offset: 0x00011B32
			public override IEnumerable<TResult2> Select<TResult2>(Func<TResult, TResult2> selector)
			{
				return new Enumerable.WhereSelectEnumerableIterator<TSource, TResult2>(this._source, this._predicate, Utilities.CombineSelectors<TSource, TResult, TResult2>(this._selector, selector));
			}

			// Token: 0x04000066 RID: 102
			private readonly IEnumerable<TSource> _source;

			// Token: 0x04000067 RID: 103
			private readonly Func<TSource, bool> _predicate;

			// Token: 0x04000068 RID: 104
			private readonly Func<TSource, TResult> _selector;

			// Token: 0x04000069 RID: 105
			private IEnumerator<TSource> _enumerator;
		}

		// Token: 0x0200002C RID: 44
		internal abstract class Iterator<TSource> : IEnumerable<!0>, IEnumerable, IEnumerator<!0>, IEnumerator, IDisposable
		{
			// Token: 0x06000230 RID: 560 RVA: 0x00012B51 File Offset: 0x00011B51
			protected Iterator()
			{
				this._threadId = Environment.CurrentManagedThreadId;
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000231 RID: 561 RVA: 0x00012B64 File Offset: 0x00011B64
			public TSource Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x06000232 RID: 562
			public abstract Enumerable.Iterator<TSource> Clone();

			// Token: 0x06000233 RID: 563 RVA: 0x00012B6C File Offset: 0x00011B6C
			public virtual void Dispose()
			{
				this._current = default(TSource);
				this._state = -1;
			}

			// Token: 0x06000234 RID: 564 RVA: 0x00012B84 File Offset: 0x00011B84
			public IEnumerator<TSource> GetEnumerator()
			{
				Enumerable.Iterator<TSource> iterator = (this._state == 0 && this._threadId == Environment.CurrentManagedThreadId) ? this : this.Clone();
				iterator._state = 1;
				return iterator;
			}

			// Token: 0x06000235 RID: 565
			public abstract bool MoveNext();

			// Token: 0x06000236 RID: 566 RVA: 0x00012BB8 File Offset: 0x00011BB8
			public virtual IEnumerable<TResult> Select<TResult>(Func<TSource, TResult> selector)
			{
				return new Enumerable.SelectEnumerableIterator<TSource, TResult>(this, selector);
			}

			// Token: 0x06000237 RID: 567 RVA: 0x00012BC1 File Offset: 0x00011BC1
			public virtual IEnumerable<TSource> Where(Func<TSource, bool> predicate)
			{
				return new Enumerable.WhereEnumerableIterator<TSource>(this, predicate);
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000238 RID: 568 RVA: 0x00012BCA File Offset: 0x00011BCA
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000239 RID: 569 RVA: 0x00012BD7 File Offset: 0x00011BD7
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0600023A RID: 570 RVA: 0x00012BDF File Offset: 0x00011BDF
			void IEnumerator.Reset()
			{
				ThrowHelper.ThrowNotSupportedException();
			}

			// Token: 0x0400006A RID: 106
			private readonly int _threadId;

			// Token: 0x0400006B RID: 107
			internal int _state;

			// Token: 0x0400006C RID: 108
			internal TSource _current;
		}

		// Token: 0x0200002D RID: 45
		private sealed class UnionIterator2<TSource> : Enumerable.UnionIterator<TSource>
		{
			// Token: 0x0600023B RID: 571 RVA: 0x00012BE6 File Offset: 0x00011BE6
			public UnionIterator2(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) : base(comparer)
			{
				this._first = first;
				this._second = second;
			}

			// Token: 0x0600023C RID: 572 RVA: 0x00012BFD File Offset: 0x00011BFD
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.UnionIterator2<TSource>(this._first, this._second, this._comparer);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x00012C18 File Offset: 0x00011C18
			internal override IEnumerable<TSource> GetEnumerable(int index)
			{
				IEnumerable<TSource> result;
				if (index != 0)
				{
					if (index != 1)
					{
						result = null;
					}
					else
					{
						result = this._second;
					}
				}
				else
				{
					result = this._first;
				}
				return result;
			}

			// Token: 0x0600023E RID: 574 RVA: 0x00012C44 File Offset: 0x00011C44
			internal override Enumerable.UnionIterator<TSource> Union(IEnumerable<TSource> next)
			{
				SingleLinkedNode<IEnumerable<TSource>> sources = new SingleLinkedNode<IEnumerable<TSource>>(this._first).Add(this._second).Add(next);
				return new Enumerable.UnionIteratorN<TSource>(sources, 2, this._comparer);
			}

			// Token: 0x0400006D RID: 109
			private readonly IEnumerable<TSource> _first;

			// Token: 0x0400006E RID: 110
			private readonly IEnumerable<TSource> _second;
		}

		// Token: 0x0200002E RID: 46
		private sealed class UnionIteratorN<TSource> : Enumerable.UnionIterator<TSource>
		{
			// Token: 0x0600023F RID: 575 RVA: 0x00012C7B File Offset: 0x00011C7B
			public UnionIteratorN(SingleLinkedNode<IEnumerable<TSource>> sources, int headIndex, IEqualityComparer<TSource> comparer) : base(comparer)
			{
				this._sources = sources;
				this._headIndex = headIndex;
			}

			// Token: 0x06000240 RID: 576 RVA: 0x00012C92 File Offset: 0x00011C92
			public override Enumerable.Iterator<TSource> Clone()
			{
				return new Enumerable.UnionIteratorN<TSource>(this._sources, this._headIndex, this._comparer);
			}

			// Token: 0x06000241 RID: 577 RVA: 0x00012CAB File Offset: 0x00011CAB
			internal override IEnumerable<TSource> GetEnumerable(int index)
			{
				if (index <= this._headIndex)
				{
					return this._sources.GetNode(this._headIndex - index).Item;
				}
				return null;
			}

			// Token: 0x06000242 RID: 578 RVA: 0x00012CD0 File Offset: 0x00011CD0
			internal override Enumerable.UnionIterator<TSource> Union(IEnumerable<TSource> next)
			{
				if (this._headIndex == 2147483645)
				{
					return new Enumerable.UnionIterator2<TSource>(this, next, this._comparer);
				}
				return new Enumerable.UnionIteratorN<TSource>(this._sources.Add(next), this._headIndex + 1, this._comparer);
			}

			// Token: 0x0400006F RID: 111
			private readonly SingleLinkedNode<IEnumerable<TSource>> _sources;

			// Token: 0x04000070 RID: 112
			private readonly int _headIndex;
		}
	}
}
