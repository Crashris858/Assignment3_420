
using Godot;
using System.Collections.Generic;

public partial class Boid : CharacterBody2D
{
	[Signal] public delegate void HitPlayerEventHandler();
	[Export] public float MaxSpeed = 100f;
	[Export] public float SeparationWeight = 3.5f;
	[Export] public float AlignmentWeight = 1.0f;
	[Export] public float CohesionWeight = 0.5f;
	[Export] public float FollowWeight = 50.0f;
	private List<Boid> _neighbors = new();
	private Area2D _detectionArea;
	private RigidBody2D _target;
	//private for boid position 
	private Vector2 CurrentPosition;
	public override void _Ready()
	{
		//set detection area
		_detectionArea = GetNode<Area2D>("DetectionArea");
		//body enetered and exited methodss
		_detectionArea.BodyEntered += OnBodyEntered;
		_detectionArea.BodyExited += OnBodyExited;
		var randomAngle = GD.Randf() * Mathf.Pi * 2;
		var randomVelocity = new Vector2(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle)) * MaxSpeed;
		Velocity = randomVelocity;
		MoveAndSlide();
		//connect singal to player
		foreach (Node player in GetTree().GetNodesInGroup("player"))
		{
			if (player != null)
			{
				//connect
				Connect(SignalName.HitPlayer, new Callable(player, "take_damage"));
			}
		}
		//set position: a choice for sure
		// Position = _target.GlobalPosition;
		Position = new Vector2(-500, -1500);
		//update current postion
		CurrentPosition = Position;
		//print target name
		GD.Print($"Boid target is: {_target.Name}");
		// Optional: Make boid face its direction of movement
		LookAt(Position + Velocity);
	}
	public void SetTarget(RigidBody2D Target)
	{
		_target = Target;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 separationVector = Separation() * SeparationWeight;
		Vector2 alignmentVector = Alignment() * AlignmentWeight;
		Vector2 cohesionVector = Cohesion() * CohesionWeight;
		Vector2 followVector = Centralization() * FollowWeight;
		//GD.Print($"The value of my variable is: {followVector}");
		Velocity += ((separationVector + alignmentVector + cohesionVector + followVector) * (float)delta);

		// Clamp velocity to prevent boids from moving too fast
		Velocity = Velocity.LimitLength(MaxSpeed);
		//GD.Print($"The value of my variable is: {Velocity}");
		MoveAndSlide();
		//set boid postion for Areabody 2D functions
		CurrentPosition = GlobalPosition;
		// Optional: Make boid face its direction of movement
		LookAt(Position + Velocity);
	}


	private void OnBodyExited(Node2D body)
	{
		if (body is Boid boid && body != this)
		{
			_neighbors.Remove(boid);
		}
	}
	//on body entered
	private void OnBodyEntered(Node2D body)
	{
		if (body is Boid boid && body != this)
		{
			_neighbors.Add(boid);
		}
		//if body is player and in range 
		if (body.IsInGroup("player") && body is Node2D player &&
    	player.GlobalPosition.DistanceTo(CurrentPosition) <= 200.0f)
		{
			//emit signal 
			GD.Print("Boid hit player");
			EmitSignal(SignalName.HitPlayer);
		}
	}

	// Rule 1: Separation—Avoid crowding neighbors
	private Vector2 Separation()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 steer = Vector2.Zero;
		foreach (var neighbor in _neighbors)
		{
			Vector2 diff = Position - neighbor.Position;
			steer += (diff.Normalized() / diff.Length());
		}
		//GD.Print($"The value of my variable is: {steer}");
		return steer.Normalized();
	}

	// Rule 2: Alignment—Steer towards the average heading of neighbors
	private Vector2 Alignment()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 averageVelocity = Vector2.Zero;
		foreach (var neighbor in _neighbors)
		{
			averageVelocity += neighbor.Velocity;
		}
		averageVelocity /= _neighbors.Count;
		return averageVelocity.Normalized();
	}

	// Rule 3: Cohesion—Move towards the average position of neighbors
	private Vector2 Cohesion()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 centerOfMass = Vector2.Zero;
		foreach (var neighbor in _neighbors)
		{
			centerOfMass += neighbor.Position;
		}
		centerOfMass /= _neighbors.Count;

		Vector2 directionToCenter = centerOfMass - Position;
		return directionToCenter.Normalized();
	}

	private Vector2 Centralization()
	{
		//if target is null
		if (_target != null)
		{
			//return path to target
			return (_target.GlobalPosition - GlobalPosition).Normalized();
		}
		//else return nothing
		else
		{
			//null target
			GD.Print("Target is null");
			return Vector2.Zero;
		}

	}
}


//attempt 1:

// using Godot;
// using System;
// using System.Linq;
// using System.Collections.Generic;
// using System.Data.Common;

// //define class
// public partial class Boid : CharacterBody2D
// {
// 	//signals: could do this more direclty but wanted to
// 	//test c# signals
// 	[Signal] public delegate void HitPlayerEventHandler();
// 	//export required variables
// 	//float maxSpeed
// 	[Export] public float MaxSpeed = 100f;
// 	//seperation radius
// 	[Export] public float SeperationRadius = 50f;
// 	//Alignemnt radius
// 	[Export] public float AlignmentRadius = 50f;
// 	//cohesion radius
// 	[Export] public float CohesionRadius = 50f;
// 	//seperation weight
// 	[Export] public float SeperationWeight = 3.5f;
// 	//Alignemnt weight
// 	[Export] public float AlignmentWeight = 1f;
// 	//cohesion weight
// 	[Export] public float CohesionWeight = 0.5f;
// 	//follow weight
// 	[Export] public float followWeight = 50f;
// 	//list of boids 
// 	public List<Boid> AllBoids = new List<Boid>();
// 	//detection area
// 	private Area2D _detectionArea;
// 	//target 
// 	private Sprite2D _target;
// 	//on ready function
// 	public override void _Ready()
// 	{
// 		//set Velocity to zero
// 		Velocity = Vector2.Zero;
// 		//set position 
// 		Position = _target.Position;
// 		//set detection area
// 		_detectionArea = GetNode<Area2D>("DetectionArea");
// 		//body enetered and exited methodss
// 		_detectionArea.BodyEntered += OnBodyEntered;
// 		_detectionArea.BodyExited += OnBodyExited;
// 		//connect singal to player
// 		foreach (Node player in GetTree().GetNodesInGroup("player"))
// 		{
// 			if (player != null)
// 			{
// 				//connect
// 				Connect(SignalName.HitPlayer, new Callable(player, "take_damage"));
// 			}
// 		}
// 	}
// 	// Called every frame. 'delta' is the elapsed time since the previous frame.
// 	public override void _Process(double delta)
// 	{
// 		//seperation vector
// 		Vector2 seperation = CalculateSeparation();
// 		//alignemnt vector
// 		Vector2 alignemnt = Alignment();
// 		//cohesion vector
// 		Vector2 cohesion = CalculateCohesion();
// 		//follow vector
// 		Vector2 follow = followTarget();
// 		//add vectors together
// 		Velocity = (seperation * SeperationWeight + alignemnt * AlignmentWeight + cohesion * CohesionWeight + follow * followWeight) * (float)delta;

// 		//clamp the velocity
// 		Velocity = Velocity.LimitLength(MaxSpeed);
// 		//move the boid
// 		MoveAndSlide();
// 		//look in direction 
// 		LookAt(Position + Velocity);
// 	}
// 	//seperation  function 
// 	private Vector2 CalculateSeparation()
// 	{
// 		//base vector
// 		Vector2 steer = Vector2.Zero;
// 		//return nothing if no boids
// 		if (AllBoids.Count <= 1)
// 		{
// 			//return 
// 			return Vector2.Zero;
// 		}
// 		//loop through boids
// 		foreach (Boid current in AllBoids)
// 		{
// 			//get distance length between 
// 			float dl = Position.DistanceTo(current.Position);
// 			//check current is not and in seperation radius
// 			if (current != this && dl < SeperationRadius)
// 			{
// 				//get a distance vector
// 				Vector2 difference = (Position - current.Position);
// 				difference = difference.Normalized() / dl;
// 				//add to the steer
// 				steer += difference;
// 			}
// 		}

// 		//divide steer by number of boids
// 		steer /= AllBoids.Count;
// 		//normalize and find speed
// 		//subtraction to correct for current Velocity
// 		steer = steer.Normalized();
// 		//limit force
// 		steer = steer.LimitLength(MaxSpeed);
// 		//return
// 		return steer;
// 	}
// 	//alignemnt function
// 	private Vector2 Alignment()
// 	{
// 		//get base vector and count
// 		Vector2 AverageVelocity = Vector2.Zero;
// 		//return nothing if no boids
// 		if (AllBoids.Count ==0)
// 		{
// 			//return 
// 			return AverageVelocity;
// 		}
// 		//loop each boid
// 		foreach (Boid current in AllBoids)
// 		{
// 			//get distance length
// 			float dl = Position.DistanceTo(current.Position);
// 			//check if in radius and not self
// 			if (current != this && dl < AlignmentRadius)
// 			{
// 				//add Velocity to current Velocity
// 				AverageVelocity += current.Velocity;
// 			}
// 		}
// 		//divide by count
// 		AverageVelocity /= AllBoids.Count;
// 		//normalize
// 		AverageVelocity= AverageVelocity.Normalized();
// 		// MAYBE USEFUL
// 		// * MaxSpeed - Velocity;
// 		// //clamp
// 		AverageVelocity = AverageVelocity.LimitLength(MaxSpeed);
// 		// //return Average Velocity 
// 		return AverageVelocity;
// 	}
// 	//cohesion  function
// 	private Vector2 CalculateCohesion()
// 	{
// 		//get base and count
// 		Vector2 AveragePosition = Vector2.Zero;
// 		//loop through each boid
// 		foreach (Boid current in AllBoids)
// 		{
// 			//get distance 
// 			float dl = Position.DistanceTo(current.Position);
// 			//if not self and in range
// 			if (current != this && dl < CohesionRadius)
// 			{
// 				//add position to average 
// 				AveragePosition += current.Position;
// 			}
// 		}
// 		//divide by count
// 		AveragePosition /= AllBoids.Count;
// 		//find the difference in postion 
// 		//speed and normalized
// 		Vector2 steer = (AveragePosition - Position).Normalized();
		
// 	// 	 * MaxSpeed;
// 	// 	//account for velocity
// 	// 	Vector2 steer = desired - Velocity;
// 	// 	//limit length 
// 		steer.LimitLength(MaxSpeed);
// 		return steer;
// 	 }

// 	//follow target FUnction 
// 	private Vector2 followTarget()
// 	{
// 		//if target is null
// 		if (_target != null)
// 		{
// 			//return path to target
// 			return ((_target.Position - Position).Normalized());
// 		}
// 		//else return nothing
// 		else
// 		{
// 			return Vector2.Zero;
// 		}
// 	}

// 	//set target function 
// 	public void SetTarget(Sprite2D Target)
// 	{
// 		_target = Target;
// 	}

// 	//on body entered
// 	private void OnBodyEntered(Node2D body)
// 	{
// 		//if body is boid
// 		if (body is Boid boid && body != this)
// 		{
// 			//add to list
// 			AllBoids.Add(boid);
// 		}
// 		//if body is player
// 		if (body.IsInGroup("player"))
// 		{
// 			//emit signal 
// 			EmitSignal(SignalName.HitPlayer);
// 		}
// 	}

// 	//onbodyexited
// 	private void OnBodyExited(Node2D body)
// 	{
// 		//if body is boid
// 		if (body is Boid boid && body != this)
// 		{
// 			//remove
// 			AllBoids.Remove(boid);
// 		}
// 	}
// }
