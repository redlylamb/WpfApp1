using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Random _random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnRedCircle_Click(object sender, RoutedEventArgs e)
        {
            ShapeFactory redFactory = new RedShapeFactory();
            Shape circle = redFactory.CreateCircle();
            AddShapeToCanvas(circle);
        }

        private void BtnBlueRectangle_Click(object sender, RoutedEventArgs e)
        {
            ShapeFactory blueFactory = new BlueShapeFactory();
            Shape rectangle = blueFactory.CreateRectangle();
            AddShapeToCanvas(rectangle);
        }

        private void BtnGreenTriangle_Click(object sender, RoutedEventArgs e)
        {
            ShapeFactory greenFactory = new GreenShapeFactory();
            Shape triangle = greenFactory.CreateTriangle();
            AddShapeToCanvas(triangle);
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
        }

        private void AddShapeToCanvas(Shape shape)
        {
            double canvasWidth = DrawingCanvas.ActualWidth;
            double canvasHeight = DrawingCanvas.ActualHeight;

            if (canvasWidth <= 10) canvasWidth = 780;
            if (canvasHeight <= 10) canvasHeight = 380;

            double left = _random.Next(10, (int)(canvasWidth - shape.Width - 10));
            double top = _random.Next(10, (int)(canvasHeight - shape.Height - 10));

            Canvas.SetLeft(shape, left);
            Canvas.SetTop(shape, top);
            DrawingCanvas.Children.Add(shape);
        }
    }


}
