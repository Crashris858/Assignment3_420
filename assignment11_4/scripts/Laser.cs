using Godot;
public partial class Laser: Node2D
{
	[Export] public float LaserLength = 500f;
	[Export] public Color LaserColorNormal = Colors.Green;
	[Export] public Color LaserColorAlert = Colors.Red;
	[Export] public NodePath PlayerPath;
	private RayCast2D _rayCast;
	private Line2D _laserBeam;
	private Node2D _player;
	//collison point
	private Vector2 CollisonPoint; 
	//player node path 
	private bool _isAlarmActive = false;
	private Timer _alarmTimer;
	private Timer _PlayerHit;
	public override void _Ready()
	{
		_rayCast = GetNode<RayCast2D>("RayCast2D");
		_laserBeam = GetNode<Line2D>("Line2D");
		_PlayerHit = GetNode<Timer>("PlayerHit");
		// TODO: Get player reference
		//if player path is not null 
		if (PlayerPath != null)
		{
			//assign player
			_player = GetNode<Player>(PlayerPath);
		}
		// TODO: Setup alarm timer
		//set laser color to normal 
		_laserBeam.DefaultColor = LaserColorNormal;
		//set length to desired length 
		_rayCast.TargetPosition = Vector2.Down * LaserLength;
		//link signal 
		
	}
	public override void _PhysicsProcess(double delta)
	{
		// TODO: Force raycast update
		_rayCast.ForceRaycastUpdate();
		// TODO: Check if raycast is colliding
		if(_rayCast.IsColliding())
		{
			// TODO: Get collision point
			CollisonPoint = _rayCast.GetCollisionPoint();
			//check if player and handle alarm
			if (_rayCast.GetCollider() is Player)
			{
				TriggerAlarm();
			}
			//else disable alarm
			else
            {
				ResetAlarm(); 
            }
        }
		
		UpdateLaserBeam();
	}
	private void UpdateLaserBeam()
	{
		//clear laser points 
		_laserBeam.ClearPoints();
		//add origin
		_laserBeam.AddPoint(Vector2.Zero);
		// if ray case it colliding 
		if (_rayCast.IsColliding())
		{

			//add the local collison point 
			_laserBeam.AddPoint(ToLocal(CollisonPoint));
		}
		else
		{	
			//in all other situations, second point is target position. 
			_laserBeam.AddPoint(_rayCast.TargetPosition);
		}
	}
	private void TriggerAlarm()
	{

		_laserBeam.DefaultColor = LaserColorAlert;
		_isAlarmActive = true;
		if (_PlayerHit.IsStopped())
		{
			//start
			_PlayerHit.Start(0.3f);
			//get node and then run remove last pony tail 
			var Collider = (Player)_rayCast.GetCollider();
			if(Collider is Player player)
            {
             	player.PonyTail.RemoveLastPonyTail();
            }
        }
	}
	private void ResetAlarm()
	{
		_laserBeam.DefaultColor = LaserColorNormal;
		_isAlarmActive = false;
	}
}