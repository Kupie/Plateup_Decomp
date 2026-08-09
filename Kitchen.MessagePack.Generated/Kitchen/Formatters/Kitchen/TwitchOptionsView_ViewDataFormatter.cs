using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E4 RID: 228
	public sealed class TwitchOptionsView_ViewDataFormatter : IMessagePackFormatter<TwitchOptionsView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x000142D1 File Offset: 0x000124D1
		public void Serialize(ref MessagePackWriter writer, TwitchOptionsView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.ItemID);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.ItemComponents, options);
			writer.Write(value.Index);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0001430C File Offset: 0x0001250C
		public TwitchOptionsView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			TwitchOptionsView.ViewData viewData = default(TwitchOptionsView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ItemID = reader.ReadInt32();
					break;
				case 1:
					viewData.ItemComponents = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Index = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
