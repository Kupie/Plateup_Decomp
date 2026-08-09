using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000058 RID: 88
	public sealed class FranchiseCardSetView_ViewDataFormatter : IMessagePackFormatter<FranchiseCardSetView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000FF RID: 255 RVA: 0x000085E0 File Offset: 0x000067E0
		public void Serialize(ref MessagePackWriter writer, FranchiseCardSetView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cards, options);
			writer.Write(value.FranchiseIndex);
			writer.Write(value.FranchiseCount);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00008638 File Offset: 0x00006838
		public FranchiseCardSetView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FranchiseCardSetView.ViewData viewData = default(FranchiseCardSetView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Name = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Cards = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.FranchiseIndex = reader.ReadInt32();
					break;
				case 3:
					viewData.FranchiseCount = reader.ReadInt32();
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
