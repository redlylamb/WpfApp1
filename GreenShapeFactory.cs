using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows;

namespace WpfApp1
{
    public class GreenShapeFactory : ShapeFactory
    {
        public override Shape CreateCircle()
        {
            return new Ellipse
            {
                Width = 80,
                Height = 80,
                Fill = Brushes.Green,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
        }

        public override Shape CreateRectangle()
        {
            return new Rectangle
            {
                Width = 100,
                Height = 60,
                Fill = Brushes.Green,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
        }

        public override Shape CreateTriangle()
        {
            return new Polygon
            {
                Points = new PointCollection
            {
                new Point(40, 0),
                new Point(0, 80),
                new Point(80, 80)
            },
                Fill = Brushes.Green,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Width = 80,
                Height = 80,
                Stretch = Stretch.Fill
            };
        }
    }
}
