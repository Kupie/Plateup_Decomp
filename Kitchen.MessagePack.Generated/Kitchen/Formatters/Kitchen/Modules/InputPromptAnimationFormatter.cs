using System;
using Kitchen.Modules;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Modules
{
	// Token: 0x020000FA RID: 250
	public sealed class InputPromptAnimationFormatter : IMessagePackFormatter<InputPromptAnimation>, IMessagePackFormatter
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00014FC2 File Offset: 0x000131C2
		public void Serialize(ref MessagePackWriter writer, InputPromptAnimation value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00014FCB File Offset: 0x000131CB
		public InputPromptAnimation Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (InputPromptAnimation)reader.ReadInt32();
		}
	}
}
