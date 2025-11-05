using Godot;
using System;

public partial class Main : Node2D
{
	//node path for ponytail 
	private PonyTail _activePonyTail;
	private CharacterBody2D _player; 
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player = GetNode<CharacterBody2D>("player");
		_activePonyTail = _player.GetNode<PonyTail>("PonyTail");
		//connect to game over signal 
		_activePonyTail.GameOver += GameOverReset;
	}

	//gameover reset 
	public void GameOverReset()
    {
        GetTree().ReloadCurrentScene();
    }

}
