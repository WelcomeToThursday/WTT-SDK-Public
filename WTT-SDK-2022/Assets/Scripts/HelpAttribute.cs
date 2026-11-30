using UnityEngine;

[global::System.AttributeUsage(global::System.AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class HelpAttribute : PropertyAttribute
{
	public HelpAttribute(string text)
	{
		this.Text = text;
	}

	public readonly string Text;

	public readonly float Height;
}
