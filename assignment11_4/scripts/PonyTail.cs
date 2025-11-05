using Godot;
using System.Collections.Generic;
using System.IO;
public partial class PonyTail : Node2D
{
	[Export] public int ChainSegments = 5;
	[Export] public float SegmentDistance = 30f;
	[Export] public PackedScene SegmentScene;
	//parent
	[Export] private Node2D Parent;
	[Signal]public delegate void GameOverEventHandler();
	private List<RigidBody2D> _segments = new List<RigidBody2D>();
	private List<Joint2D> _joints = new List<Joint2D>();
	public override void _Ready()
	{
		CreateChain();
	}
	private void CreateChain()
	{
		// TODO: Create chain segments
		// track previous parent as previous node
		Node2D Previous = Parent;
		//loop for each chain 
		for (int i = 0; i < ChainSegments; i++)
		{
			//new pony segment 
			RigidBody2D current = (RigidBody2D)SegmentScene.Instantiate();
			//add as child 
			AddChild(current);
			// TODO: Position them appropriately
			//place on last joints lower left most segement
			current.Position = Previous.Position + new Vector2(0, SegmentDistance);
			//add to segments list
			_segments.Add(current);
			// TODO: Connect them with joints
			//create new pin joint 
			PinJoint2D currentJoint = new PinJoint2D();
			AddChild(currentJoint);
			//set joints a and b nodes 
			currentJoint.NodeA = Previous.GetPath();
			currentJoint.NodeB = current.GetPath();
			//set it's postion to near the tip of the ponytail 
			currentJoint.Position = Previous.Position + new Vector2(0, SegmentDistance * .75f);
			// TODO: Configure joint properties (softness, bias, damping)
			currentJoint.Softness = 1.0f;
			currentJoint.Bias = 0.2f;
			current.LinearDamp = 0.2f;
			current.AngularDamp = 0.2f;
			current.GravityScale = 0.5f;
			//add joint 
			_joints.Add(currentJoint);
			//make child Previous
			Previous = current;
		}
	}
	
	// TODO: Add method to apply force to chain
	//use a signal to connect it to a player jump 
	public void ApplyForceToSegment(int segmentIndex, Vector2 force)
	{
		// Apply impulse or force to specific segment
	}
	
	//remove ponytail 
	public void RemoveLastPonyTail()
	{
		GD.Print("removedLast");
		//if there are still segements
		if (_segments.Count != 0)
		{
			//get the last link 
			RigidBody2D Segment = _segments[_segments.Count - 1];
			//remove from list 
			_segments.RemoveAt(_segments.Count - 1);
			//free
			Segment.QueueFree();
		}
		//if segment is zero, swap to game over scene. 
		if(_segments.Count==0)
		{
			//restart main scene
			EmitSignal(SignalName.GameOver);
        }
    }

}
