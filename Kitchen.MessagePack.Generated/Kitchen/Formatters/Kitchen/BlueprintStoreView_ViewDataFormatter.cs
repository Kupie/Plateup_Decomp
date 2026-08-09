using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000018 RID: 24
	public sealed class BlueprintStoreView_ViewDataFormatter : IMessagePackFormatter<BlueprintStoreView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600003F RID: 63 RVA: 0x000051E0 File Offset: 0x000033E0
		public void Serialize(ref MessagePackWriter writer, BlueprintStoreView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(9);
			writer.Write(value.InUse);
			writer.Write(value.Appliance);
			writer.Write(value.HasUpgradeEvent);
			writer.Write(value.HasCopyEvent);
			writer.Write(value.IsUpgrading);
			writer.Write(value.IsCopying);
			writer.Write(value.HasMakeFreeEvent);
			writer.Write(value.IsMakingFree);
			writer.Write(value.IsDoubleCopy);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00005264 File Offset: 0x00003464
		public BlueprintStoreView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			BlueprintStoreView.ViewData viewData = default(BlueprintStoreView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.InUse = reader.ReadBoolean();
					break;
				case 1:
					viewData.Appliance = reader.ReadInt32();
					break;
				case 2:
					viewData.HasUpgradeEvent = reader.ReadBoolean();
					break;
				case 3:
					viewData.HasCopyEvent = reader.ReadBoolean();
					break;
				case 4:
					viewData.IsUpgrading = reader.ReadBoolean();
					break;
				case 5:
					viewData.IsCopying = reader.ReadBoolean();
					break;
				case 6:
					viewData.HasMakeFreeEvent = reader.ReadBoolean();
					break;
				case 7:
					viewData.IsMakingFree = reader.ReadBoolean();
					break;
				case 8:
					viewData.IsDoubleCopy = reader.ReadBoolean();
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
