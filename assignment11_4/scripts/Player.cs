using Godot;
using System;
using System.Data.Common;
using System.IO.Pipes;
using System.Security.Cryptography.X509Certificates;

//would like to improve script animations to be smaller. 

public partial class Player : CharacterBody2D
{
	//exported variables 
	[Export] public int Speed { get; set; } = 200;
	// JumpVelocity is a positive magnitude; the actual jump impulse is applied opposite the gravity direction
	[Export] public float JumpVelocity { get; set; } = 200;
	[Export] public float Gravity = 500;
	public Godot.Vector2 GravityDirection = Godot.Vector2.Down;
	//Neccesary children 
	private Area2D _collisonArea;
	private AnimatedSprite2D _animated;
	private PinJoint2D _joint;
	public PonyTail PonyTail; 
	//genral variables
	private bool Dash = false;
	private int DirectionFacing = 0;
	//timer child
	// private float _dashTimer = 0.0f;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//pull animated sprite 2D
		_animated = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_joint = GetNode<PinJoint2D>("PonyToPlayer");
		PonyTail = GetNode<PonyTail>("PonyTail");

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//handle animations
		HandleAnimations();
		// if we are in an upward orientation
		if (GravityDirection == Vector2.Down)
		{
			//do not rotate 
			_animated.Rotation = 0f;
		}
		else if (GravityDirection == Vector2.Up)
		{
			//if upside down 180 degrees
			_animated.Rotation = Mathf.Pi;
		}
		else if (GravityDirection == Vector2.Left)
		{
			//if left wall 90 degrees
			_animated.Rotation = Mathf.Pi / 2f;
		}
		else if (GravityDirection == Vector2.Right)
		{
			//if right wall --90 degrees.
			_animated.Rotation = -Mathf.Pi / 2f;
		}

	}

	//physics process
	public override void _PhysicsProcess(double delta)
	{
		//state flags 
		if (Dash)
		{
			//move and return 
			MoveAndSlide();
			return;
		}
		//movement handler
		platformerMove(delta);
		//dash function
		if (Input.IsActionJustPressed("dash"))
		{
			//dash function 
			DashMove(delta);
		}
		//run gravity change function 
		//case Normal (Down)

		//current gravity change
		if (Input.IsActionJustPressed("GUP"))
		{
			GravityDirection = Godot.Vector2.Up;
		}

		//case right 
		if (Input.IsActionJustPressed("GRIGHT"))
		{
			GravityDirection = Godot.Vector2.Right;
		}
		//case left wall 
		if (Input.IsActionJustPressed("GLEFT"))
		{
			GravityDirection = Godot.Vector2.Left;
		}
		//case right wall 
		if (Input.IsActionJustPressed("GDOWN"))
		{
			GravityDirection = Godot.Vector2.Down;
		}
	}

	//platformer movement Handler
	//platformer movement 
	private void platformerMove(double delta)
	{
		// The player input * speed
		float inputScalar = (Input.GetActionStrength("right") - Input.GetActionStrength("left")) * Speed;
		// perpendicualar vector to the current gravity 
		Vector2 tangent = new Vector2(GravityDirection.Y, -GravityDirection.X).Normalized();
		// compute current speed along gravity and apply gravity acceleration
		float gravitySpeed = Velocity.Dot(GravityDirection);
		gravitySpeed += Gravity * (float)delta;
		//apply jump relative to the current gravity 
		if ((IsOnCeiling() || IsOnFloor() || IsOnWall()) && Input.IsActionJustPressed("jump"))
		{
			gravitySpeed = -JumpVelocity;
		}
		//if gravity up, reverse the input
		if (GravityDirection == Godot.Vector2.Up)
		{
			tangent.X = tangent.X * -1;
		}
		//get final velocuty by finding the product of the x and y aspects
		Velocity = tangent * inputScalar + GravityDirection * gravitySpeed;
		//if gravity direction is upside down, reversex input
		// moving and sliding
		MoveAndSlide();
	}

	//function dash 
	private void DashMove(double delta)
	{
		//set dash boolean to true
		Dash = true;
		//set velocity x to 2* 
		Velocity = Velocity * 2;
		//start timer 

	}

	//function handle animations 
	private void HandleAnimations()
	{

		if (!(IsOnCeiling() || IsOnFloor() || IsOnWall()))
		{
			//play jump 
			_animated.Play("jump");
		}
		//if not moving 
		else if (Velocity.Length() == 0)
		{
			//play idle 
			_animated.Play("idle");
		}
		//else if velocity greater than zero 
		else if (Velocity.Length() > 0)
		{
			//play walk
			_animated.Play("walk");
			//if gravity down 
			if (GravityDirection == Godot.Vector2.Down)
			{
				//if Velocity x less than zero flip
				if (Velocity.X < 0)
				{
					_animated.FlipH = true;
				}
				//else set to false 
				else
				{
					_animated.FlipH = false;
				}
			}
			//if gravity upside down 
			else if (GravityDirection == Godot.Vector2.Up)
			{
				//if Velocity x less than zero flip
				if (Velocity.X < 0)
				{
					_animated.FlipH = false;
				}
				//else set to false 
				else
				{
					_animated.FlipH = true;
				}
			}
			// in wall situations, flip upon y vector.
			else
			{
				//if Velocity y
				if (Velocity.Y < 0)
				{
					_animated.FlipH = false;
				}
				//else set to false 
				else
				{
					_animated.FlipH = true;
				}
			}
		}
	}

}
