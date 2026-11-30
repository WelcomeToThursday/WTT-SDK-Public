[global::System.Serializable]
public class Val
{
	public global::Val.Source From;
	public global::Target To;
	public global::ComponentType Component;
	public float Intensity;

	public enum Source
	{
		MouseXVel = 0,
		MouseXAcc = 1,
		MouseYVel = 2,
		MouseYAcc = 3,
		MoveXVel = 4,
		MoveYVel = 5,
		MoveZVel = 6,
		MoveXAcc = 7,
		MoveYAcc = 8,
		MoveZAcc = 9,
	}
}
