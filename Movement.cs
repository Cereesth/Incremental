using Godot;
using System;

public partial class Movement : Node2D
{

  #region Properties
  [Export] private float Speed { get; set; } = 5.0f;
  #endregion

  #region Methods
  //public override void _Process(double delta)
  //{
  //  Vector2 newVelocity;
  //  Vector2 direction = new Vector2(1, 0);

  //  newVelocity = direction * Speed * (float)delta;

  //  Translate(newVelocity);
  //}
  #endregion

  #region Events

  #endregion

}
