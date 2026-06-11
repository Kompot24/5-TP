using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Objects
{
    internal class RedCircle : BaseObject
    {
        public int size = 10;
        public RedCircle(float x, float y, float angle) : base(x, y, angle)
        {

        }
        public override void Render(Graphics g)
        {
            size += 1;
            g.FillEllipse(new SolidBrush(Color.Red), -size, -size, size*2, size*2);
            g.DrawEllipse(new Pen(Color.Red, 2), -size, -size, size * 2, size * 2);
        }

        public override GraphicsPath GetGraphicsPath()
        {
            var path = base.GetGraphicsPath();
            path.AddEllipse(-size, -size, size * 2, size * 2);

            return path;
        }
    }
}
