using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E9 RID: 233
	public sealed class UnlockSelectPopupView_ViewDataFormatter : IMessagePackFormatter<UnlockSelectPopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x000144B8 File Offset: 0x000126B8
		public void Serialize(ref MessagePackWriter writer, UnlockSelectPopupView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(8);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			resolver.GetFormatterWithVerify<int[]>().Serialize(ref writer, value.Unlocks, options);
			resolver.GetFormatterWithVerify<int[]>().Serialize(ref writer, value.TwitchVotes, options);
			writer.Write(value.VoteComplete);
			writer.Write(value.VoteIsForced);
			writer.Write(value.PollProgress);
			resolver.GetFormatterWithVerify<UnlockRewardType>().Serialize(ref writer, value.Type, options);
			resolver.GetFormatterWithVerify<UnlockSelectPopupView.Actions>().Serialize(ref writer, value.Actions, options);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00014554 File Offset: 0x00012754
		public UnlockSelectPopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UnlockSelectPopupView.ViewData viewData = default(UnlockSelectPopupView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Unlocks = resolver.GetFormatterWithVerify<int[]>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.TwitchVotes = resolver.GetFormatterWithVerify<int[]>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.VoteComplete = reader.ReadBoolean();
					break;
				case 4:
					viewData.VoteIsForced = reader.ReadBoolean();
					break;
				case 5:
					viewData.PollProgress = reader.ReadSingle();
					break;
				case 6:
					viewData.Type = resolver.GetFormatterWithVerify<UnlockRewardType>().Deserialize(ref reader, options);
					break;
				case 7:
					viewData.Actions = resolver.GetFormatterWithVerify<UnlockSelectPopupView.Actions>().Deserialize(ref reader, options);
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
