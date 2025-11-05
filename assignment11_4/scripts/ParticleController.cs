 using Godot;
using System;

public partial class ParticleController : GpuParticles2D
{
	//refernce to shader material 
	private ShaderMaterial _shaderMaterial;

	//wave intesnity 
	[Export] public float WaveIntensity= 0.1f;

	//start color 
	[Export] public Color StartColor= new Color(1f, 0.5f, 0f, 1f);
    
	//End Color
    [Export]public Color EndColor = new Color(1f, 0f, 0.5f, 1f);

    public override void _Ready()
    {
        // Load and apply custom shader
        _shaderMaterial = new ShaderMaterial
        {
            Shader = GD.Load<Shader>("res://scripts/laser.gdshader")
        };
        
        // Set initial shader parameters
        _shaderMaterial.SetShaderParameter("wave_intensity", WaveIntensity);
        _shaderMaterial.SetShaderParameter("color_start", StartColor);
        _shaderMaterial.SetShaderParameter("color_end", EndColor);
        
        // Apply shader material
        Material = _shaderMaterial;
        
        // Configure particle properties
        Amount = 150;
        Lifetime = 0.5f;
        SpeedScale = 1.0f;
        
        // Set process material properties
        var material = new ParticleProcessMaterial
		{
			Direction = Vector3.Right,
			Gravity = Vector3.Zero,
			Scale = new Vector2(0.3f, 0.3f),
			ScaleMin = 0.3f,
			ScaleMax = 0.7f,

			//box to stay on laser
			EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
			EmissionBoxExtents = new Vector3(1f, 1f, 1f)

		};
        
        ProcessMaterial = material;
    }

    public override void _Process(double delta)
    {
        
        // Update particle system based on laser line
        var line = GetParent().GetNodeOrNull<Line2D>("Line2D");
        if (line.Points.Length >= 2)
		{
			//get the line 
            Vector2 start = line.Points[0];
            Vector2 end = line.Points[1];
            Vector2 direction = (end - start).Normalized();
            float length = (end - start).Length();
            
            // Update 
            if (ProcessMaterial is ParticleProcessMaterial material)
            {
                // Set direction 
                material.Direction = new Vector3(direction.X, direction.Y, 0);
                
                // set the box boundaries
                material.EmissionBoxExtents = new Vector3(length * 0.5f, 2f, 1f);
                
                // put them where the laser line is 
                Position = (start + end) * 0.5f;
                Rotation = direction.Angle();
            }
        }
    }
}

