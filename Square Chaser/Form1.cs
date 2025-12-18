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

namespace Square_Chaser
{
    public partial class Form1 : Form
    {
        Random randGen = new Random();
        //int y = randGen.Next(1, 200);
       // int x = randGen.Next(1, 200);
        Rectangle player1 = new Rectangle(100, 170, 20, 20);
        Rectangle player2 = new Rectangle(500, 170, 20, 20);
       // Rectangle wSquare = new Rectangle(x, y, 10, 10);

        int player1Score = 0;
        int player2Score = 0;

        int playerSpeed = 4;
        int squareXSpeed = -6;
        int squareYSpeed = 6;

        bool wDown = false; //player 1
        bool sUP = false;
        bool aLeft = false;
        bool dRight = false;
        bool upArrowDown = false; //player 2
        bool downArrowDown = false;
        bool leftArrowDown = false;
        bool rightArrowDown = false;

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

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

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
