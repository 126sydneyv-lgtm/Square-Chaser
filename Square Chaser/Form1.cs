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

        //movement
        bool wDown, aDown, sDown, dDown;
        bool upDown, leftDown, downDown, rightDown;

        //speeds
        int p1Speed = 5;
        int p2Speed = 5;

        //scores
        int p1Score = 0;
        int p2Score = 0;
        //int y = randGen.Next(1, 200);
       // int x = randGen.Next(1, 200);
        Rectangle player1 = new Rectangle(100, 170, 20, 20);
        Rectangle player2 = new Rectangle(500, 170, 20, 20);
       // Rectangle wSquare = new Rectangle(x, y, 10, 10);



        SolidBrush blueBrush = new SolidBrush(Color.Blue);
        SolidBrush redBrush = new SolidBrush(Color.Red);
        SolidBrush yellowBrush = new SolidBrush(Color.Yellow);
        SolidBrush whiteBrush = new SolidBrush(Color.White);
        public Form1()
        {
            InitializeComponent();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            //player 1 movement
            if (wDown) player1.Y -= p1Speed;
            if (sDown) player1.Y += p1Speed;
            if (aDown) player1.X -= p1Speed;
            if (dDown) player1.X += p1Speed;

            //player 2 movement
            if (upDown) player2.Y -= p2Speed;
            if (downDown) player2.Y += p2Speed;
            if (leftDown) player2.X -= p2Speed;
            if (rightDown) player2.X += p2Speed;

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode ==  Keys.W) wDown = true;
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
            g.FillRectangle(blueBrush, player1);
            g.FillRectangle(redBrush, player2);
           // g.FillRectangle(whiteBrush, wSquare);
           //g.FillEllipse(yellowBrush, )
        }
    }
}
