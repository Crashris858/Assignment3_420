 using Godot;
using System;

public partial class Particles : GpuParticles2D
{
	private ShaderMaterial _shaderMaterial;
	public override void _Ready()
	{
		// TODO: Load and apply custom shader
		Shader LaserShader = GD.Load<Shader>("res://scripts/laser.gdshader");
		_shaderMaterial = new ShaderMaterial();
		_shaderMaterial.Shader = LaserShader;
		// TODO: Configure particle properties (Amount, Lifetime, Speed, etc.)
		Amount = 150;
		Lifetime = 5;
		SpeedScale = 5.5;
		// TODO: Set process material propertie
		//set gravity equal to rotation to get proper orientation
		var line = GetParent().GetNodeOrNull<Line2D>("Line2D");
		if (line.Points.Length>=2)
		{
            //calcualte directions
            Vector2 start = line.Points[0];
            Vector2 end = line.Points[1];
			Vector2 direction = (end - start).Normalized();
			//Rotate by the direcction 
			Rotation = direction.Angle(); 
			
        }
		// Hint: Use a new ShaderMaterial with your custom shader
	}
	public override void _Process(double delta)
	{
		// TODO: Update shader parameters over time
		// Hint: Use shader parameters to create animated effects
	}
}

