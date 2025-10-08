using Godot;
using GodotPlugins.Game;
using System;

public partial class BoidHandler : Node
{
	//# of boids
	[Export] public int NumberofBoids = 10;
	//boid scnee
	[Export] public PackedScene BoidScene;
	//target scene 
	[Export] public NodePath TargetPath; 
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//return if boid scene not set
		if (BoidScene == null)
		{
			return;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	//functions

	//spawn Boid
	private void SpawnBoid()
	{
		//instantiate
		Boid boid = BoidScene.Instantiate<Boid>();
		//set target in boid
		var targetNode = GetNodeOrNull<RigidBody2D>(TargetPath);
		boid.SetTarget(targetNode);
		//add boid to group 
		boid.AddToGroup("boids");
		//postion set in on ready 
		//add the child
		AddChild(boid);
	}

	//start Boid signal 
	private void on_main_start_boids()
	{
		//else spawn the boids
		for (int i = 0; i < NumberofBoids; i++)
		{
			//debug check
			GD.Print("debubgBoidhandler");
			//spawn boid
			SpawnBoid();
		}
	}
	
}
