using Godot;
using System;

public partial class GlobalVariables : Node
{
    public static GlobalVariables Instance { get; private set; }

	//gravity direction 
	[Export] public float Gravity = 800;
	//
    

    public override void _Ready()
    {
        Instance = this;
    }
}