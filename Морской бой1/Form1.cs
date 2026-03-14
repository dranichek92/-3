using System;
using System.Drawing;
using System.Windows.Forms;

namespace Морской_бой1
{
    public partial class Form1 : Form
    {

        PictureBox[,] player = new PictureBox[10, 10];
        PictureBox[,] enemy = new PictureBox[10, 10];

        int[,] playerShips = new int[10, 10];
        int[,] enemyShips = new int[10, 10];
        int[,] enemyId = new int[10, 10];

        int[] ships = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };

        int shipCount = 0;
        bool horizontal = true;

        PictureBox cur;
        int r;
        int c;

        bool playerTurn = true;
        bool ready = false;

        Random rnd = new Random();
        int shipIndex = 1;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DrawPlayer();
            DrawEnemy();
            EnemyShips();
        }

        void DrawPlayer()
        {
            int x = 50;
            int y = 10;

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    PictureBox p = new PictureBox();
                    p.BackColor = Color.HotPink;
                    p.Size = new Size(30, 30);
                    p.Location = new Point(x, y);
                    p.Tag = i + "" + j;

                    p.Click += SetShip;
                    p.MouseHover += Hover;
                    p.MouseLeave += Leave;

                    Controls.Add(p);

                    player[i, j] = p;

                    x += 40;
                }

                y += 40;
                x = 50;
            }
        }

        void DrawEnemy()
        {
            int x = 500;
            int y = 10;

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    PictureBox p = new PictureBox();
                    p.BackColor = Color.HotPink;
                    p.Size = new Size(30, 30);
                    p.Location = new Point(x, y);
                    p.Tag = i + "" + j;

                    p.Click += Shoot;

                    Controls.Add(p);

                    enemy[i, j] = p;

                    x += 40;
                }

                y += 40;
                x = 500;
            }
        }

        void SetShip(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;

            int r = p.Tag.ToString()[0] - '0';
            int c = p.Tag.ToString()[1] - '0';

            if (shipCount >= 10) return;

            int size = ships[shipCount];

            if (horizontal)
            {
                if (c + size > 10) return;

                for (int i = 0; i < size; i++)
                {
                    if (playerShips[r, c + i] == 1) return;
                    if (!CheckNeighbour(r, c + i)) return;
                }

                for (int i = 0; i < size; i++)
                {
                    playerShips[r, c + i] = 1;
                    player[r, c + i].BackColor = Color.Blue;
                }
            }
            else
            {
                if (r + size > 10) return;

                for (int i = 0; i < size; i++)
                {
                    if (playerShips[r + i, c] == 1) return;
                    if (!CheckNeighbour(r + i, c)) return;
                }

                for (int i = 0; i < size; i++)
                {
                    playerShips[r + i, c] = 1;
                    player[r + i, c].BackColor = Color.Blue;
                }
            }

            shipCount++;

            if (shipCount == 10)
            {
                ready = true;
                MessageBox.Show("Все корабли расставлены");
            }
        }

        void Hover(object sender, EventArgs e)
        {
            if (shipCount >= 10) return;

            cur = (PictureBox)sender;

            r = cur.Tag.ToString()[0] - '0';
            c = cur.Tag.ToString()[1] - '0';

            int size = ships[shipCount];

            if (horizontal)
            {
                for (int i = 0; i < size; i++)
                {
                    if (c + i < 10 && playerShips[r, c + i] == 0)
                        player[r, c + i].BackColor = Color.White;
                }
            }
            else
            {
                for (int i = 0; i < size; i++)
                {
                    if (r + i < 10 && playerShips[r + i, c] == 0)
                        player[r + i, c].BackColor = Color.White;
                }
            }
        }

        void Leave(object sender, EventArgs e)
        {
            if (shipCount >= 10) return;

            int size = ships[shipCount];

            if (horizontal)
            {
                for (int i = 0; i < size; i++)
                {
                    if (c + i < 10 && playerShips[r, c + i] == 0)
                        player[r, c + i].BackColor = Color.HotPink;
                }
            }
            else
            {
                for (int i = 0; i < size; i++)
                {
                    if (r + i < 10 && playerShips[r + i, c] == 0)
                        player[r + i, c].BackColor = Color.HotPink;
                }
            }
        }

        void EnemyShips()
        {
            foreach (int size in ships)
            {
                bool ok = false;

                while (!ok)
                {
                    int r = rnd.Next(10);
                    int c = rnd.Next(10);
                    bool h = rnd.Next(2) == 0;

                    if (h && c + size <= 10)
                    {
                        bool free = true;

                        for (int i = 0; i < size; i++)
                            if (enemyShips[r, c + i] == 1) free = false;

                        if (free)
                        {
                            for (int i = 0; i < size; i++)
                            {
                                enemyShips[r, c + i] = 1;
                                enemyId[r, c + i] = shipIndex;
                            }

                            shipIndex++;
                            ok = true;
                        }
                    }

                    if (!h && r + size <= 10)
                    {
                        bool free = true;

                        for (int i = 0; i < size; i++)
                            if (enemyShips[r + i, c] == 1) free = false;

                        if (free)
                        {
                            for (int i = 0; i < size; i++)
                            {
                                enemyShips[r + i, c] = 1;
                                enemyId[r + i, c] = shipIndex;
                            }

                            shipIndex++;
                            ok = true;
                        }
                    }
                }
            }
        }

        void Shoot(object sender, EventArgs e)
        {
            if (!playerTurn || !ready) return;

            PictureBox p = (PictureBox)sender;

            int r = p.Tag.ToString()[0] - '0';
            int c = p.Tag.ToString()[1] - '0';

            if (enemyShips[r, c] == 0)
            {
                p.BackColor = Color.Gray;
                playerTurn = false;
                EnemyShoot();
            }
            else if (enemyShips[r, c] == 1)
            {
                p.BackColor = Color.Yellow;
                enemyShips[r, c] = 2;
            }
        }

        void EnemyShoot()
        {
            int r = rnd.Next(10);
            int c = rnd.Next(10);

            if (playerShips[r, c] == 0)
            {
                player[r, c].BackColor = Color.Gray;
                playerTurn = true;
            }
            else if (playerShips[r, c] == 1)
            {
                player[r, c].BackColor = Color.Yellow;
                playerShips[r, c] = 2;
                EnemyShoot();
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.E)
            {
                horizontal = !horizontal;
                MessageBox.Show("Направление изменено");
            }
        }

        bool CheckNeighbour(int r, int c)
        {
            for (int i = r - 1; i <= r + 1; i++)
            {
                for (int j = c - 1; j <= c + 1; j++)
                {
                    if (i >= 0 && i < 10 && j >= 0 && j < 10)
                    {
                        if (playerShips[i, j] == 1)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
    }
}