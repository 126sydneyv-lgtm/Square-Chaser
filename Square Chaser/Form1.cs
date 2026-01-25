using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


// Square Chaser 
// Programmer: Sydney Valliere
// Course: ICS3U
// Assignment: Square Chaser Game

namespace Square_Chaser
{
    public partial class Form1 : Form
    {
        Random randGen = new Random();

        //player positions
        int p1X = 100, p1Y = 100;
        int p2X = 400, p2Y = 300;

        //square positions
        int targetX, targetY;
        int boostX, boostY;

        //sizes
        int playerSize = 30;
        int squareSize = 25;

        //speeds
        int p1Speed = 5;
        int p2Speed = 5;

        //scores
        int p1Score = 0;
        int p2Score = 0;

        //movement
        bool wDown, aDown, sDown, dDown;
        bool upDown, leftDown, downDown, rightDown;

        private void Form1_Load(object sender, EventArgs e)
        {

            gameTimer.Start();


            Point t = RandomPosition(squareSize);
            targetX = t.X;
            targetY = t.Y;

            Point b = RandomPosition(squareSize);
            boostX = b.X;
            boostY = b.Y;
        }


        public Form1()
        {
            InitializeComponent();
        }

        private Point RandomPosition(int size)
        {
            int x = randGen.Next(0, this.ClientSize.Width - size);
            int y = randGen.Next(0, this.ClientSize.Height - size);
            return new Point(x, y);
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            //player 1 movement
            if (wDown) p1Y -= p1Speed;
            if (sDown) p1Y += p1Speed;
            if (aDown) p1X -= p1Speed;
            if (dDown) p1X += p1Speed;

            //player 2 movement
            if (upDown) p2Y -= p2Speed;
            if (downDown) p2Y += p2Speed;
            if (leftDown) p2X -= p2Speed;
            if (rightDown) p2X += p2Speed;

            //keep players within bounds
            KeepInBounds(ref p1X, ref p1Y, playerSize);
            KeepInBounds(ref p2X, ref p2Y, playerSize);

            CheckCollisions();
            Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wDown = true;
            if (e.KeyCode == Keys.A) aDown = true;
            if (e.KeyCode == Keys.S) sDown = true;
            if (e.KeyCode == Keys.D) dDown = true;

            if (e.KeyCode == Keys.Up) upDown = true;
            if (e.KeyCode == Keys.Left) leftDown = true;
            if (e.KeyCode == Keys.Down) downDown = true;
            if (e.KeyCode == Keys.Right) rightDown = true;
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) wDown = false;
            if (e.KeyCode == Keys.A) aDown = false;
            if (e.KeyCode == Keys.S) sDown = false;
            if (e.KeyCode == Keys.D) dDown = false;

            if (e.KeyCode == Keys.Up) upDown = false;
            if (e.KeyCode == Keys.Left) leftDown = false;
            if (e.KeyCode == Keys.Down) downDown = false;
            if (e.KeyCode == Keys.Right) rightDown = false;

        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.Clear(Color.Black);

            //player 1
            g.FillRectangle(Brushes.Blue, p1X, p1Y, playerSize, playerSize);

            //player 2
            g.FillRectangle(Brushes.Red, p2X, p2Y, playerSize, playerSize);

            //target square
            g.FillRectangle(Brushes.White, targetX, targetY, squareSize, squareSize);

            //boost square
            g.FillEllipse(Brushes.Yellow, boostX, boostY, squareSize, squareSize);
        }

        private void KeepInBounds(ref int x, ref int y, int size)
        {
            if (x < 0) x = 0;
            if (y < 0) y = 0;

            if (x > this.ClientSize.Width - size) x = this.ClientSize.Width - size;
            if (y > this.ClientSize.Height - size) y = this.ClientSize.Height - size;
        }
        private void CheckCollisions()
        {
            Rectangle p1 = new Rectangle(p1X, p1Y, playerSize, playerSize);
            Rectangle p2 = new Rectangle(p2X, p2Y, playerSize, playerSize);
            Rectangle target = new Rectangle(targetX, targetY, squareSize, squareSize);
            Rectangle boost = new Rectangle(boostX, boostY, squareSize, squareSize);

            if (p1.IntersectsWith(target))
            {
                p1Score++;
                Point t = RandomPosition(squareSize);
                targetX = t.X;
                targetY = t.Y;
                ScoreLabel.Text = $"Player 1: {p1Score}" + "\n" + $" Player 2: {p2Score}";
            }

            if (p2.IntersectsWith(target))
            {
                p2Score++;
                Point t = RandomPosition(squareSize);
                targetX = t.X;
                targetY = t.Y;
                ScoreLabel.Text = $"Player 1: {p1Score}" + "\n" + $" Player 2: {p2Score}";
            }

            if (p1.IntersectsWith(boost))
            {
                p1Speed++;
                Point b = RandomPosition(squareSize);
                boostX = b.X;
                boostY = b.Y;
            }

            if (p2.IntersectsWith(boost))
            {
                p2Speed++;
                Point b = RandomPosition(squareSize);
                boostX = b.X;
                boostY = b.Y;
            }


            CheckWinner();
        }

        private void CheckWinner()
        {
            if (p1Score >= 5)
            {
                winnerLabel.Text = "Player 1 Wins!";
                gameTimer.Stop();
            }

            if (p2Score >= 5)
            {
                winnerLabel.Text = "Player 2 Wins!";
                gameTimer.Stop();
            }
        }
    }
}
