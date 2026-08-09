using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000078 RID: 120
	public sealed class ItemCollectionView_ItemDataFormatter : IMessagePackFormatter<ItemCollectionView.ItemData>, IMessagePackFormatter
	{
		// Token: 0x0600015F RID: 351 RVA: 0x0000E910 File Offset: 0x0000CB10
		public void Serialize(ref MessagePackWriter writer, ItemCollectionView.ItemData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(9);
			writer.Write(value.IsComplete);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.SeatPosition, options);
			writer.Write(value.ItemID);
			writer.Write(value.IsSide);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.Components, options);
			resolver.GetFormatterWithVerify<Vector3>().Serialize(ref writer, value.TablePosition, options);
			writer.Write(value.ShowExtra);
			writer.Write(value.ExtraID);
			writer.Write(value.IsSatisfiedBySharer);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000E9AC File Offset: 0x0000CBAC
		public ItemCollectionView.ItemData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemCollectionView.ItemData itemData = default(ItemCollectionView.ItemData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					itemData.IsComplete = reader.ReadBoolean();
					break;
				case 1:
					itemData.SeatPosition = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 2:
					itemData.ItemID = reader.ReadInt32();
					break;
				case 3:
					itemData.IsSide = reader.ReadBoolean();
					break;
				case 4:
					itemData.Components = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 5:
					itemData.TablePosition = resolver.GetFormatterWithVerify<Vector3>().Deserialize(ref reader, options);
					break;
				case 6:
					itemData.ShowExtra = reader.ReadBoolean();
					break;
				case 7:
					itemData.ExtraID = reader.ReadInt32();
					break;
				case 8:
					itemData.IsSatisfiedBySharer = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return itemData;
		}
	}
}
