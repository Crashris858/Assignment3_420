using Godot;
using System;

public partial class PathFollow2d : PathFollow2D
{
	//varibale float speed
	[Export] public float speed = 100f;
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//increment progress
		ProgressRatio += (speed / 1000);
	
	}
}
