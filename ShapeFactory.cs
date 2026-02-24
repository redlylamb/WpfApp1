using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace WpfApp1
{
    public abstract class ShapeFactory
    {
        // Три метода для создания разных фигур
        public abstract Shape CreateCircle();
        public abstract Shape CreateRectangle();
        public abstract Shape CreateTriangle();
    }
}
