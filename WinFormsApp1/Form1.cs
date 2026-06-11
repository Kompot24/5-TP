using System.Media;
using WinFormsApp1.Objects;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        List<BaseObject> objects = new();
        Player player;
        Marker marker;
        public Random rnd = new Random();
        int result = 0;
        public Form1()
        {
            InitializeComponent();

            player = new Player(pictureBox1.Width / 2, pictureBox1.Height / 2, 0);

            player.OnOverlap += (p, obj) =>
            {
                richTextBox1.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj}\n" + richTextBox1.Text;
                if (obj is GreenCircle)
                {
                    objects.Remove(obj);
                    result++;
                    textBox1.Text = $"Счётчик: {result}";
                    richTextBox1.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj} + 1 очко\n" + richTextBox1.Text;
                    createGreenCircle();
                }
                if(obj is RedCircle)
                {
                    objects.Remove(obj);
                    result--;
                    textBox1.Text = $"Счётчик: {result}";
                    richTextBox1.Text = $"[{DateTime.Now:HH:mm:ss:ff}] Игрок пересекся с {obj} - 1 очко\n" + richTextBox1.Text;
                    createRedCircle();
                }

            };

            player.OnMarkerOverlap += (m) =>
            {
                objects.Remove(m);
                marker = null;
            };

            marker = new Marker(pictureBox1.Width / 2 + 50, pictureBox1.Height / 2 + 50, 0);

            objects.Add(marker);

            objects.Add(player);

            objects.Add(new MyRectangle(50, 50, 0));
            objects.Add(new MyRectangle(100, 100, 45));
            for (int i = 0; i < 3; i++)
            {
                createGreenCircle();
            }
            createRedCircle();
        }

        private void createGreenCircle()
        {
            GreenCircle circle = new GreenCircle(rnd.Next(50, pictureBox1.Width - 50), rnd.Next(50, pictureBox1.Height - 50), 0);
            objects.Add(circle);
        }

        private void createRedCircle()
        {
            RedCircle circle = new RedCircle(rnd.Next(50, pictureBox1.Width - 50), rnd.Next(50, pictureBox1.Height - 50), 0);
            objects.Add(circle);
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            updatePlayer();

            foreach (var obj in objects.ToList())
            {
                if (obj != player && player.Overlaps(obj, g))
                {
                    player.Overlap(obj);
                    obj.Overlap(player);
                }
            }

            foreach (var obj in objects)
            {
                g.Transform = obj.GetTransform();
                obj.Render(g);
            }
        }

        private void updatePlayer()
        {
            if (marker != null)
            {
                float dx = marker.X - player.X;
                float dy = marker.Y - player.Y;
                float length = MathF.Sqrt(dx * dx + dy * dy);
                dx /= length;
                dy /= length;

                player.vX += dx * 0.5f;
                player.vY += dy * 0.5f;

                player.Angle = 90 - MathF.Atan2(player.vX, player.vY) * 180 / MathF.PI;
            }

            player.vX += -player.vX * 0.1f;
            player.vY += -player.vY * 0.1f;

            player.X += player.vX;
            player.Y += player.vY;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (marker == null)
            {
                marker = new Marker(0, 0, 0);
                objects.Add(marker);
            }

            marker.X = e.X;
            marker.Y = e.Y;
        }
    }
}
