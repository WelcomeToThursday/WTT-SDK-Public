using System;

[Serializable]
public class Chain
{
	public EPhraseTrigger Event = global::EPhraseTrigger.PhraseNone;

	public int Probability;

	public Chain.ESpeaker Who;

	public enum ESpeaker
	{
		Self,
		Group,
		Other
	}
}
