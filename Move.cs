using Godot;
using System;

public partial class Move : PathFollow2D
{

  [Export] private float Speed { get; set; } = 0.1f;

  public override void _Process(double delta)
  {
    ProgressRatio += Speed * (float)delta;
  }
  
}
