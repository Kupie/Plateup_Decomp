using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005A RID: 90
	public sealed class GameInfoTransferView_ViewDataFormatter : IMessagePackFormatter<GameInfoTransferView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000105 RID: 261 RVA: 0x000087D8 File Offset: 0x000069D8
		public void Serialize(ref MessagePackWriter writer, GameInfoTransferView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Unlocks, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Upgrades, options);
			resolver.GetFormatterWithVerify<SceneType>().Serialize(ref writer, value.CurrentScene, options);
			resolver.GetFormatterWithVerify<Bounds>().Serialize(ref writer, value.CurrentGameplayBounds, options);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00008840 File Offset: 0x00006A40
		public GameInfoTransferView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GameInfoTransferView.ViewData viewData = default(GameInfoTransferView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Unlocks = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Upgrades = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.CurrentScene = resolver.GetFormatterWithVerify<SceneType>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.CurrentGameplayBounds = resolver.GetFormatterWithVerify<Bounds>().Deserialize(ref reader, options);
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
