using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp5.Properties;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        enum enPlayer
        {
            Player1,
            Player2
        }
        enum enWinner
        {
            Player1,
            Player2,
            Draw,
            GameInProgress
        }
        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public short PlayCount;
        }
        stGameStatus GameStatus;
        enPlayer PlayerTurn = enPlayer.Player1;

        void EndGame()
        {
            labTurn.Text = "Game Over";
            switch (GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player1";
                    break;
                case enWinner.Player2:
                    lblWinner.Text = "Player2";
                    break;
                default:
                    lblWinner.Text = "Draw";
                    break;
            }
            MessageBox.Show("GameOver", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        public bool CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if(btn1.Tag.ToString()!="?"&&btn1.Tag.ToString()== btn2.Tag.ToString()&& btn1.Tag.ToString()== btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player1;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    GameStatus.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            GameStatus.GameOver = false;
            return false;
        }
        public void CheckWinner()
        {
            if (CheckValues(button1, button2, button3))
                return;

            if (CheckValues(button4, button5, button6))
                return;

            if (CheckValues(button7, button8, button9))
                return;

            if (CheckValues(button1, button4, button7))
                return;

            if (CheckValues(button2, button5, button8))
                return;

            if (CheckValues(button3, button6, button9))
                return;

          
            if (CheckValues(button1, button5, button9))
                return;

            if (CheckValues(button3, button5, button7))
                return;

        }
        public void ChangeImage(Button btn) 
        {
            if (GameStatus.GameOver)
                return;

            if (btn.Tag.ToString() == "?")
            {
                switch (PlayerTurn)
                {
                    case enPlayer.Player1:
                        btn.Image = Resources.X;
                        PlayerTurn = enPlayer.Player2;
                        GameStatus.PlayCount++;
                        labTurn.Text = "Player2";
                        btn.Tag = "X";
                        CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.Image = Resources.O;
                        PlayerTurn = enPlayer.Player1;
                        GameStatus.PlayCount++;
                        labTurn.Text = "Player1";
                        btn.Tag = "O";
                        CheckWinner();
                        break;
                }

            }
            else
            {
                MessageBox.Show("Wrong Choice", "Worng", MessageBoxButtons.OK, MessageBoxIcon.Error);
     
            }

            if (GameStatus.PlayCount == 9 && !GameStatus.GameOver)
            {
                GameStatus.GameOver = true;
                GameStatus.Winner = enWinner.Draw;
                EndGame();
            }
        }
        public void RestButton(Button btn)
        {
            btn.Tag = "?";
            btn.Image = Resources.question_mark_96;
            btn.BackColor = Color.Transparent;
        }
        private void RestartGame()
        {
            RestButton(button1);
            RestButton(button2);
            RestButton(button3);
            RestButton(button4);
            RestButton(button5);
            RestButton(button6);
            RestButton(button7);
            RestButton(button8);
            RestButton(button9);
            PlayerTurn = enPlayer.Player1;
            labTurn.Text = "Player1";
            GameStatus.PlayCount = 0;
            GameStatus.GameOver = false;
            GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";
        }

        public Form1()
        {
            InitializeComponent();
           
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.White;

            Pen pen = new Pen(white);
            pen.Width = 10;

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 500, 100, 500, 400);
            e.Graphics.DrawLine(pen, 650, 100, 650, 400);
            e.Graphics.DrawLine(pen, 400, 190, 750, 190);
            e.Graphics.DrawLine(pen, 400, 310, 750, 310);



        }
    
        private void label1_Click(object sender, EventArgs e)
        {

        }

      

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeImage(button5);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button1);

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button2);

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button3);

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button4);

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button6);

        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button7);

        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button8);

        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            ChangeImage(button9);

        }

        private void butRestart_Click(object sender, EventArgs e)
        {
            RestartGame();

        }
    }
}
