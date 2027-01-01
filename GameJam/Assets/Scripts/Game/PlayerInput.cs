using System;
using System.Collections.Generic;
using MeteorDuel.Core;
using UnityEngine;

namespace MeteorDuel
{
    /// <summary>Where a player's moves come from: a keyboard or the computer.</summary>
    public interface IPlayerInput
    {
        PlayerCommand Read(PlayerController player);
    }

    public sealed class KeyboardInput : IPlayerInput
    {
        private readonly KeyCode left;
        private readonly KeyCode right;
        private readonly KeyCode jump;
        private readonly KeyCode dash;

        private KeyboardInput(KeyCode left, KeyCode right, KeyCode jump, KeyCode dash)
        {
            this.left = left;
            this.right = right;
            this.jump = jump;
            this.dash = dash;
        }

        public static KeyboardInput Wasd() =>
            new KeyboardInput(KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S);

        public static KeyboardInput Arrows() =>
            new KeyboardInput(KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow);

        public PlayerCommand Read(PlayerController player)
        {
            float move = (Input.GetKey(right) ? 1f : 0f) - (Input.GetKey(left) ? 1f : 0f);
            return new PlayerCommand(move, Input.GetKeyDown(jump), Input.GetKeyDown(dash));
        }
    }

    public sealed class ComputerInput : IPlayerInput
    {
        private readonly BotBrain brain;
        private readonly List<Threat> threats = new List<Threat>();

        public ComputerInput(BotLevel level)
        {
            brain = new BotBrain(level, new System.Random());
        }

        public PlayerCommand Read(PlayerController player)
        {
            threats.Clear();
            foreach (Meteor meteor in Meteor.Falling) threats.Add(meteor.AsThreat());

            float x = player.transform.position.x;
            return brain.Decide(Time.time, x, threats, PowerUp.NearestX(x), player.DashCharge >= 1f);
        }
    }
}
